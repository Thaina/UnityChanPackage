using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UMA;
using UMA.CharacterSystem;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Face style, step 2: one merged face per race. The base character's face mesh (topology, UVs, skinning) is kept whole; every
    // other face of the race is mapped onto it and the differences become blendshapes:
    //  - style shapes "FaceStyleK_pos" / "FaceStyleK_neg": PCA components of the shape difference, driven by UMA DNA "FaceStyleK"
    //    (0.5 = base face) through a BlendshapeDNAConverterPlugin on the race. All components are kept, so each character's DNA
    //    preset reproduces its face exactly (on the base topology).
    //  - expression correctives "<expression>@FaceStyleK": how the expression changes per unit of component K, driven at runtime
    //    by FaceStyleCorrectives (weight = expression weight * component).
    // Correspondence: a base vertex is projected into the other face's UV triangles on the same side of the face (the face UVs are
    // mirrored) when the two share a UV layout, otherwise onto the closest point of its surface. Textures: a shared UV layout reuses
    // the character's overlay; a different one is re-baked onto the base UVs through the same correspondence.
    // Output per race in Assets/UMA_Content/FaceStyle/<race>: merged slots, DNA asset, converter, FaceStyleSet and one
    // "<prefix>_StyleFace" wardrobe recipe per character (merged face with its textures plus its own eyes).
    public static class FaceStyleBuilder
    {
        public const string Root = "Assets/UMA_Content/FaceStyle";
        public const string DnaPrefix = "FaceStyle";
        // Female: Utc's face is the most complete (step 1 found no separate accessory islands on the others, only deformation).
        // Male: Jack, the step 1 analysis pick (smallest distance to the other face).
        static readonly Dictionary<string, string> BaseModel = new Dictionary<string, string> { { "SD_Female_Pilot", "Utc" }, { "SD_Male", "Jack" } };
        const float UvHit = 0.01f;            // UV distance for a vertex to count as matched by UV
        const float UvLayoutShared = 0.9f;    // fraction of matched vertices for a pair to use the UV correspondence
        const float UvMatchReach = 0.015f;    // different layouts: a UV match farther than this from the vertex is not trusted
        const float SideBand = 0.002f;        // |x| below this is the face's centre line, matched to both sides
        const float MinCorrective = 0.0001f;  // correctives moving no vertex more than 0.1 mm are dropped

        public static string Folder(string race) => Root + "/" + race;
        static string DnaPath(string race) => Folder(race) + "/" + race + "_FaceStyleDNA.asset";
        static string ConverterPath(string race) => Folder(race) + "/" + race + "_FaceStyleConverter.asset";
        public static string SetPath(string race) => Folder(race) + "/" + race + "_FaceStyleSet.asset";
        public static string RecipePath(CharacterCatalog.Character c) => Folder(c.race) + "/" + c.prefix + "_StyleFace.asset";

        // Race builders call this so a rebuilt race keeps its face style converter.
        // The style DNA also goes into the race's base recipe, as stock UMA races carry their DNA: UMA applies an avatar's
        // predefined DNA before the generator adds missing race DNA, so DNA absent from the recipe would drop the preset.
        public static void AttachTo(RaceData race, string raceName)
        {
            var conv = AssetDatabase.LoadAssetAtPath<DynamicDNAConverterController>(ConverterPath(raceName));
            if (race == null || conv == null || conv.DNAAsset == null) return;
            var list = (race.dnaConverterList ?? new DynamicDNAConverterController[0]).Where(x => x != null && x.name != conv.name).ToList();
            list.Add(conv);
            race.dnaConverterList = list.ToArray();
            EditorUtility.SetDirty(race);

            if (race.baseRaceRecipe is UMATextRecipe text)
            {
                var recipe = new UMAData.UMARecipe();
                text.Load(recipe, race);
                // UMA packs a recipe's DNA only when the recipe has a race.
                recipe.SetRace(race);
                if (recipe.GetDna(conv.DNAAsset.dnaTypeHash) == null)
                {
                    recipe.AddDna(new DynamicUMADna(conv.DNAAsset.dnaTypeHash) { dnaAsset = conv.DNAAsset });
                    text.Save(recipe);
                    EditorUtility.SetDirty(text);
                }
            }
        }

        class Part
        {
            public SlotDataAsset slot;
            public OverlayDataAsset overlay;
            public int offset, count;
        }

        class Src
        {
            public CharacterCatalog.Character c;
            public readonly List<Part> face = new List<Part>();
            public readonly List<(SlotDataAsset slot, List<OverlayDataAsset> overlays)> others = new List<(SlotDataAsset, List<OverlayDataAsset>)>();
            public Vector3[] pos, nrm;
            public Vector2[] uv;
            public int[] tris, triPart;
            public float[] triSide;
            public readonly Dictionary<string, (Vector3[] dv, Vector3[] dn)> shapes = new Dictionary<string, (Vector3[], Vector3[])>();
        }

        struct Hit
        {
            public int tri;
            public Vector3 bary;
        }

        class Pair
        {
            public Hit[] hits;
            // Vertices moved off the other face's features onto their own island's match (skin over its lips or eye socket).
            public bool[] retargeted;
            public bool byUv;
            public float uvShared, uvUsed;
        }

        public static string Build(string race = "")
        {
            var log = new List<string>();
            var cat = CharacterCatalog.Instance;
            foreach (var group in cat.characters.Where(c => c.head && (string.IsNullOrEmpty(race) || c.race == race)).GroupBy(c => c.race))
            {
                try { BuildGroup(group.ToList(), log); }
                catch (Exception e) { log.Add($"EXCEPTION in {group.Key}: {e.GetType().Name}: {e.Message}\n{e.StackTrace}"); }
            }
            if (log.Count == 0) log.Add("no head characters" + (string.IsNullOrEmpty(race) ? "" : " for race " + race));
            return string.Join("\n", log);
        }

        // ---------- loading ----------

        static Src Load(CharacterCatalog.Character c, out string error)
        {
            error = null;
            var recipe = AssetDatabase.LoadAssetAtPath<UMAWardrobeRecipe>(c.folder + "/" + c.prefix + "_Face.asset");
            if (recipe == null) { error = "no face recipe " + c.prefix + "_Face (run model_build)"; return null; }
            var packed = JsonUtility.FromJson<UMAPackedRecipeBase.UMAPackRecipe>(recipe.recipeString);
            var slots = packed?.slotsV3;
            if (slots == null) { error = "face recipe has no version 3 slot list"; return null; }
            var indexer = UMAAssetIndexer.Instance;
            var facePattern = new Regex("^" + Regex.Escape(c.prefix) + @"_Face(_\d+)?$");
            var s = new Src { c = c };
            var pos = new List<Vector3>(); var nrm = new List<Vector3>(); var uv = new List<Vector2>();
            var tris = new List<int>(); var triPart = new List<int>();
            var partShapes = new List<(string name, int offset, Vector3[] dv, Vector3[] dn)>();
            foreach (var ps in slots)
            {
                if (ps == null || string.IsNullOrEmpty(ps.id)) continue;
                var slot = indexer.GetAsset<SlotDataAsset>(ps.id);
                if (slot == null) { error = "slot " + ps.id + " not in the UMA index"; return null; }
                // Slots sharing an overlay list are packed with copyIdx pointing at the slot that holds it.
                var packedOverlays = ps.copyIdx >= 0 && ps.copyIdx < slots.Length ? slots[ps.copyIdx].overlays : ps.overlays;
                packedOverlays = packedOverlays ?? new UMAPackedRecipeBase.PackedOverlayDataV3[0];
                var overlays = packedOverlays.Select(o => o != null ? FindOverlay(o.id, c) : null).Where(o => o != null).ToList();
                if (overlays.Count < packedOverlays.Length) { error = "overlay of " + ps.id + " not found: " + string.Join(",", packedOverlays.Select(o => o?.id)); return null; }
                if (!facePattern.IsMatch(ps.id)) { s.others.Add((slot, overlays)); continue; }
                UMAMeshData md = slot.meshData;
                var part = new Part { slot = slot, overlay = overlays.FirstOrDefault(), offset = pos.Count, count = md.vertices.Length };
                int pi = s.face.Count;
                s.face.Add(part);
                pos.AddRange(md.vertices);
                for (int i = 0; i < md.vertices.Length; i++)
                {
                    nrm.Add(md.normals != null && i < md.normals.Length ? md.normals[i] : Vector3.zero);
                    uv.Add(md.uv != null && i < md.uv.Length ? md.uv[i] : Vector2.zero);
                }
                foreach (int t in md.submeshes[0].GetBaseTriangles()) tris.Add(part.offset + t);
                while (triPart.Count < tris.Count / 3) triPart.Add(pi);
                if (md.blendShapes == null) continue;
                foreach (var bs in md.blendShapes)
                {
                    if (bs?.frames == null || bs.frames.Length == 0) continue;
                    var f = bs.frames[bs.frames.Length - 1];
                    if (f.deltaVertices == null) continue;
                    partShapes.Add((Strip(bs.shapeName), part.offset, f.deltaVertices, f.HasNormals() ? f.deltaNormals : null));
                }
            }
            if (s.face.Count == 0) { error = "no face slot in " + recipe.name; return null; }
            s.pos = pos.ToArray(); s.nrm = nrm.ToArray(); s.uv = uv.ToArray();
            s.tris = tris.ToArray(); s.triPart = triPart.ToArray();
            s.triSide = new float[s.tris.Length / 3];
            for (int t = 0; t < s.triSide.Length; t++)
            {
                float x = (s.pos[s.tris[t * 3]].x + s.pos[s.tris[t * 3 + 1]].x + s.pos[s.tris[t * 3 + 2]].x) / 3f;
                s.triSide[t] = Mathf.Abs(x) < SideBand ? 0f : Mathf.Sign(x);
            }
            // A shape missing on one part leaves that part's vertices at zero.
            foreach (var (name, offset, dv, dn) in partShapes)
            {
                if (!s.shapes.TryGetValue(name, out var all)) s.shapes[name] = all = (new Vector3[s.pos.Length], new Vector3[s.pos.Length]);
                for (int i = 0; i < dv.Length && offset + i < all.dv.Length; i++) all.dv[offset + i] = dv[i];
                if (dn != null) for (int i = 0; i < dn.Length && offset + i < all.dn.Length; i++) all.dn[offset + i] = dn[i];
            }
            return s;
        }

        // Packed recipes name overlays by overlayName; look in the character's and its body's folders when the index has no entry.
        static OverlayDataAsset FindOverlay(string id, CharacterCatalog.Character c)
        {
            var o = UMAAssetIndexer.Instance.GetAsset<OverlayDataAsset>(id);
            if (o != null) return o;
            var body = CharacterCatalog.Instance.BodyFor(c);
            var folders = body != null ? new[] { c.folder, body.folder } : new[] { c.folder };
            return AssetDatabase.FindAssets("t:OverlayDataAsset", folders)
                .Select(g => AssetDatabase.LoadAssetAtPath<OverlayDataAsset>(AssetDatabase.GUIDToAssetPath(g)))
                .FirstOrDefault(x => x != null && (x.overlayName == id || x.name == id));
        }

        // Some FBX meshes prefix shape names with the mesh name ("face.EYE_blk").
        static string Strip(string shapeName) => shapeName.Substring(shapeName.LastIndexOf('.') + 1);

        // ---------- correspondence ----------

        static Pair Correspond(Src b, Src j)
        {
            int nv = b.pos.Length, nt = j.tris.Length / 3;
            var hits = new Hit[nv];
            var uvDist = new float[nv];
            for (int v = 0; v < nv; v++)
            {
                float side = Side(b.pos[v].x);
                float bestUv = float.MaxValue, best3 = float.MaxValue;
                for (int t = 0; t < nt; t++)
                {
                    if (!SameSide(side, j.triSide[t])) continue;
                    Vector2 a = j.uv[j.tris[t * 3]], bb = j.uv[j.tris[t * 3 + 1]], c = j.uv[j.tris[t * 3 + 2]];
                    Vector3 bary = ClosestBary(b.uv[v], a, bb, c);
                    Vector2 q = a * bary.x + bb * bary.y + c * bary.z;
                    float du = (q - b.uv[v]).sqrMagnitude;
                    if (du > bestUv + 1e-10f) continue;
                    // Inside several islands (overlapping UVs): the nearer surface point wins.
                    float d3 = (Interp(j.pos, j.tris, t, bary) - b.pos[v]).sqrMagnitude;
                    if (du < bestUv - 1e-10f || d3 < best3) { bestUv = du; best3 = d3; hits[v] = new Hit { tri = t, bary = bary }; }
                }
                uvDist[v] = Mathf.Sqrt(bestUv);
            }
            float shared = uvDist.Count(d => d < UvHit) / (float)nv;
            bool byUv = shared >= UvLayoutShared;
            int used = 0;
            var kept = new bool[nv];
            // A UV match keeps features on features (eye corner to eye corner). Where the layouts differ a UV match can land
            // anywhere, so it is kept only near the vertex; the rest take the closest surface point.
            for (int v = 0; v < nv; v++)
            {
                bool keep = uvDist[v] < UvHit && (byUv || (Interp(j.pos, j.tris, hits[v].tri, hits[v].bary) - b.pos[v]).magnitude < UvMatchReach);
                if (!keep) hits[v] = Closest3D(b.pos[v], j);
                else used++;
                kept[v] = keep;
            }
            // Vertices at one position (UV seams, the seam between face slots) share one hit, a UV match if any, or the style opens a crack.
            int[] weld = Weld(b.pos);
            var rep = new Dictionary<int, int>();
            for (int v = 0; v < nv; v++)
                if (!rep.TryGetValue(weld[v], out int r) || (!kept[r] && kept[v])) rep[weld[v]] = v;
            for (int v = 0; v < nv; v++) hits[v] = hits[rep[weld[v]]];
            return new Pair { hits = hits, retargeted = new bool[nv], byUv = byUv, uvShared = shared, uvUsed = used / (float)nv };
        }

        static float Side(float x) => Mathf.Abs(x) < SideBand ? 0f : Mathf.Sign(x);
        static bool SameSide(float a, float b) => a == 0f || b == 0f || a == b;

        static Hit Closest3D(Vector3 p, Src j, Func<int, bool> ok = null)
        {
            float side = Side(p.x), best = float.MaxValue;
            var hit = new Hit();
            for (int t = 0; t < j.tris.Length / 3; t++)
            {
                if (!SameSide(side, j.triSide[t]) || (ok != null && !ok(t))) continue;
                Vector3 bary = ClosestBary(p, j.pos[j.tris[t * 3]], j.pos[j.tris[t * 3 + 1]], j.pos[j.tris[t * 3 + 2]]);
                float d = (Interp(j.pos, j.tris, t, bary) - p).sqrMagnitude;
                if (d < best) { best = d; hit = new Hit { tri = t, bary = bary }; }
            }
            return hit;
        }

        // Representative vertex per position, so split (UV seam) vertices share one smooth normal.
        static int[] Weld(Vector3[] pos)
        {
            var first = new Dictionary<Vector3Int, int>();
            var r = new int[pos.Length];
            for (int v = 0; v < pos.Length; v++)
            {
                var key = Vector3Int.RoundToInt(pos[v] * 1e5f);
                if (!first.TryGetValue(key, out r[v])) first[key] = r[v] = v;
            }
            return r;
        }

        // Slot-local triangles of face part `pi` whose island passes `keep`, in their original order.
        static int[] PartTriangles(Src s, int pi, int[] isl, Func<int, bool> keep)
        {
            var r = new List<int>();
            int offset = s.face[pi].offset;
            for (int t = 0; t < s.triPart.Length; t++)
                if (s.triPart[t] == pi && keep(isl[t]))
                    for (int k = 0; k < 3; k++) r.Add(s.tris[t * 3 + k] - offset);
            return r.ToArray();
        }

        class IslandMatch
        {
            public int island, tris, verts;
            public List<(int island, int count)> targets;
            public float ratio, move;
            public bool differentLayout;
            public string text;
            // A feature built differently on the other face (brows, eye sockets): kept per character, not merged.
            // A shared UV layout is the same topology, so its features always merge.
            public bool Mismatch => differentLayout && (ratio < 0.8f || ratio > 1.25f || (targets[0].count < verts * 0.8f && move > 0.004f));
        }

        // Per base UV island: the other face's islands its vertices land on, their sizes and how far the island moves.
        static List<IslandMatch> MatchIslands(Src b, int[] bi, Src j, int[] ji, Pair p)
        {
            Bounds Box(Src s, int[] isl, int id)
            {
                Bounds? bx = null;
                for (int t = 0; t < isl.Length; t++)
                    if (isl[t] == id)
                        for (int k = 0; k < 3; k++) { var q = s.pos[s.tris[t * 3 + k]]; if (bx == null) bx = new Bounds(q, Vector3.zero); else { var x = bx.Value; x.Encapsulate(q); bx = x; } }
                return bx ?? new Bounds();
            }
            var list = new List<IslandMatch>();
            foreach (var g in Enumerable.Range(0, bi.Length).GroupBy(t => bi[t]).OrderByDescending(g => g.Count()))
            {
                var verts = g.SelectMany(t => new[] { b.tris[t * 3], b.tris[t * 3 + 1], b.tris[t * 3 + 2] }).Distinct().ToList();
                var targets = verts.GroupBy(v => ji[p.hits[v].tri]).Select(x => (x.Key, x.Count())).OrderByDescending(x => x.Item2).ToList();
                Bounds bb = Box(b, bi, g.Key), jb = Box(j, ji, targets[0].Key);
                var r = new IslandMatch
                {
                    island = g.Key, tris = g.Count(), verts = verts.Count, targets = targets, differentLayout = !p.byUv,
                    ratio = jb.size.magnitude / Mathf.Max(bb.size.magnitude, 1e-6f),
                    move = verts.Average(v => (Interp(j.pos, j.tris, p.hits[v].tri, p.hits[v].bary) - b.pos[v]).magnitude),
                };
                Vector2 uvc = verts.Aggregate(Vector2.zero, (a, v) => a + b.uv[v]) / verts.Count;
                r.text = $"island {g.Key,5}: {r.tris,4} tris, center {bb.center.ToString("F3")} size {bb.size.magnitude * 1000:0}mm uv {uvc.ToString("F2")} -> {targets[0].Key} ({targets[0].Item2 * 100 / verts.Count}% of verts, {targets.Count} islands) size {jb.size.magnitude * 1000:0}mm ratio {r.ratio:0.00} move {r.move * 1000:0.0}mm"
                    + (r.Mismatch ? "  MISMATCH" : "");
                list.Add(r);
            }
            return list;
        }

        // Area-weighted vertex normals of a mesh; zero for vertices on no triangle.
        static Vector3[] TopoNormals(Vector3[] pos, int[] tris, int[] weld)
        {
            var acc = new Vector3[pos.Length];
            for (int t = 0; t < tris.Length / 3; t++)
            {
                int a = tris[t * 3], b = tris[t * 3 + 1], c = tris[t * 3 + 2];
                Vector3 fn = Vector3.Cross(pos[b] - pos[a], pos[c] - pos[a]);
                acc[weld[a]] += fn; acc[weld[b]] += fn; acc[weld[c]] += fn;
            }
            var r = new Vector3[pos.Length];
            for (int v = 0; v < pos.Length; v++) r[v] = acc[weld[v]].sqrMagnitude > 0f ? acc[weld[v]].normalized : Vector3.zero;
            return r;
        }

        static Vector3 Interp(Vector3[] a, int[] tris, int t, Vector3 bary) =>
            a[tris[t * 3]] * bary.x + a[tris[t * 3 + 1]] * bary.y + a[tris[t * 3 + 2]] * bary.z;
        static Vector2 Interp(Vector2[] a, int[] tris, int t, Vector3 bary) =>
            a[tris[t * 3]] * bary.x + a[tris[t * 3 + 1]] * bary.y + a[tris[t * 3 + 2]] * bary.z;

        // Barycentric coordinates of the point of triangle abc closest to p (Ericson, Real-Time Collision Detection 5.1.5).
        internal static Vector3 ClosestBary(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 ab = b - a, ac = c - a, ap = p - a;
            float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap);
            if (d1 <= 0f && d2 <= 0f) return new Vector3(1, 0, 0);
            Vector3 bp = p - b;
            float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp);
            if (d3 >= 0f && d4 <= d3) return new Vector3(0, 1, 0);
            float vc = d1 * d4 - d3 * d2;
            if (vc <= 0f && d1 >= 0f && d3 <= 0f) { float w = d1 / (d1 - d3); return new Vector3(1 - w, w, 0); }
            Vector3 cp = p - c;
            float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp);
            if (d6 >= 0f && d5 <= d6) return new Vector3(0, 0, 1);
            float vb = d5 * d2 - d1 * d6;
            if (vb <= 0f && d2 >= 0f && d6 <= 0f) { float w = d2 / (d2 - d6); return new Vector3(1 - w, 0, w); }
            float va = d3 * d6 - d5 * d4;
            if (va <= 0f && (d4 - d3) >= 0f && (d5 - d6) >= 0f) { float w = (d4 - d3) / ((d4 - d3) + (d5 - d6)); return new Vector3(0, 1 - w, w); }
            float denom = 1f / (va + vb + vc);
            float vv = vb * denom, ww = vc * denom;
            if (float.IsNaN(vv) || float.IsNaN(ww)) return new Vector3(1, 0, 0); // degenerate triangle
            return new Vector3(1 - vv - ww, vv, ww);
        }

        static Vector3 ClosestBary(Vector2 p, Vector2 a, Vector2 b, Vector2 c) => ClosestBary((Vector3)p, (Vector3)a, (Vector3)b, (Vector3)c);

        // ---------- build ----------

        static void BuildGroup(List<CharacterCatalog.Character> chars, List<string> log)
        {
            string race = chars[0].race;
            log.Add($"==================== {race} ====================");
            var srcs = new List<Src>();
            foreach (var c in chars)
            {
                Src s = Load(c, out string error);
                if (s != null) srcs.Add(s); else log.Add($"SKIP {c.model}: {error}");
            }
            string baseName = BaseModel.TryGetValue(race, out string bn) ? bn : srcs.FirstOrDefault()?.c.model;
            int bi = srcs.FindIndex(s => s.c.model == baseName);
            if (bi < 0) { log.Add("ERROR: base face " + baseName + " not loaded"); return; }
            if (srcs.Count < 2) { log.Add("only one face: nothing to merge"); return; }
            Src b = srcs[bi];
            int n = srcs.Count, nv = b.pos.Length;
            log.Add($"base face {b.c.model}: {nv} verts in {b.face.Count} slot(s): {string.Join(", ", b.face.Select(p => p.slot.name))}");

            // Correspondence and every per-face signal sampled on the base vertices.
            var pairs = new Pair[n];
            var posOn = new Vector3[n][];
            var nrmOn = new Vector3[n][];
            // Normals of a style follow its shape on the base topology (the base's own normals turned by how the shape
            // turns them), not the other face's normals: those belong to whatever feature a vertex landed on.
            int[] weld = Weld(b.pos);
            Vector3[] baseTopo = TopoNormals(b.pos, b.tris, weld);
            var isl = srcs.Select(TriIslands).ToArray();
            var matches = new List<IslandMatch>[n];
            for (int j = 0; j < n; j++)
            {
                if (j == bi) continue;
                Pair p = pairs[j] = Correspond(b, srcs[j]);
                log.Add($"  {srcs[j].c.model,-12} {(p.byUv ? "shared" : "different")} UV layout ({p.uvShared * 100:0}% matched, {p.uvUsed * 100:0}% of vertices placed by UV, rest by closest surface point)");
                matches[j] = MatchIslands(b, isl[bi], srcs[j], isl[j], p);
                foreach (var r in matches[j]) log.Add("    " + r.text);
            }

            // Features built differently on some face are not merged: every character wears its own (by island).
            // With a different layout only the skin (the base's largest island) merges; every other island of either face is its own.
            var feat = new HashSet<int>[n];
            int skin = isl[bi].GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;
            bool anyDifferent = Enumerable.Range(0, n).Any(j => j != bi && !pairs[j].byUv);
            feat[bi] = new HashSet<int>(anyDifferent ? isl[bi].Where(x => x != skin)
                : Enumerable.Range(0, n).Where(j => j != bi).SelectMany(j => matches[j].Where(r => r.Mismatch).Select(r => r.island)));
            for (int j = 0; j < n; j++)
            {
                if (j == bi) continue;
                var merged = new HashSet<int>(matches[j].Where(r => !feat[bi].Contains(r.island)).Select(r => r.targets[0].island));
                feat[j] = new HashSet<int>(!pairs[j].byUv ? isl[j].Where(x => !merged.Contains(x))
                    : matches[j].Where(r => feat[bi].Contains(r.island)).SelectMany(r => r.targets.Where(x => x.count >= r.verts * 0.1f).Select(x => x.island)).Where(x => !merged.Contains(x)));
            }
            if (feat[bi].Count > 0)
                log.Add("  own features (not merged): " + string.Join(", ", Enumerable.Range(0, n).Select(j =>
                    $"{srcs[j].c.model} {isl[j].Count(x => feat[j].Contains(x))} tris in {feat[j].Count} island(s)")));

            for (int j = 0; j < n; j++)
            {
                if (j == bi) { posOn[j] = b.pos; nrmOn[j] = b.nrm; continue; }
                Pair p = pairs[j];
                Src sj = srcs[j];
                // With a different layout, a merged vertex landing on an island its own island does not mainly map to (skin on the
                // other face's lips or eye socket) opens or folds the skin: it takes the closest point on its own island's targets.
                int moved = 0;
                if (!p.byUv)
                {
                    var allowed = matches[j].Where(r => !feat[bi].Contains(r.island)).ToDictionary(r => r.island,
                        r => new HashSet<int>(r.targets.Where(x => x.count >= r.verts * 0.15f && !feat[j].Contains(x.island)).Select(x => x.island)));
                    var vIsl = new int[nv];
                    for (int t = 0; t < isl[bi].Length; t++) for (int k = 0; k < 3; k++) vIsl[b.tris[t * 3 + k]] = isl[bi][t];
                    bool Stray(int v) => allowed.TryGetValue(vIsl[v], out var ok) && ok.Count > 0 && !ok.Contains(isl[j][p.hits[v].tri]);
                    for (int v = 0; v < nv; v++)
                    {
                        if (!Stray(v)) continue;
                        var ok = allowed[vIsl[v]];
                        p.hits[v] = Closest3D(b.pos[v], sj, t => ok.Contains(isl[j][t]));
                        p.retargeted[v] = true;
                        moved++;
                    }
                    var rep = new Dictionary<int, int>();
                    for (int v = 0; v < nv; v++)
                        if (!rep.TryGetValue(weld[v], out int r) || (Stray(r) && !Stray(v))) rep[weld[v]] = v;
                    for (int v = 0; v < nv; v++) { p.hits[v] = p.hits[rep[weld[v]]]; p.retargeted[v] |= p.retargeted[rep[weld[v]]]; }
                }
                posOn[j] = new Vector3[nv]; nrmOn[j] = new Vector3[nv];
                for (int v = 0; v < nv; v++)
                    posOn[j][v] = Interp(sj.pos, sj.tris, p.hits[v].tri, p.hits[v].bary);
                Vector3[] topo = TopoNormals(posOn[j], b.tris, weld);
                for (int v = 0; v < nv; v++)
                    nrmOn[j][v] = baseTopo[v] == Vector3.zero || topo[v] == Vector3.zero ? b.nrm[v]
                        : (Quaternion.FromToRotation(baseTopo[v], topo[v]) * b.nrm[v]).normalized;
                double mean = Enumerable.Range(0, nv).Average(v => (double)(posOn[j][v] - b.pos[v]).magnitude);
                log.Add($"  {sj.c.model,-12} mean move {mean * 1000:0.0}mm" + (moved > 0 ? $", {moved} vertices re-targeted onto their island's match" : ""));
            }

            // PCA of the shape difference (Gram matrix over faces), coordinates relative to the base face.
            var D = new double[n][];
            for (int j = 0; j < n; j++)
            {
                D[j] = new double[nv * 3];
                for (int v = 0; v < nv; v++) { Vector3 d = posOn[j][v] - b.pos[v]; D[j][v * 3] = d.x; D[j][v * 3 + 1] = d.y; D[j][v * 3 + 2] = d.z; }
            }
            int dim = nv * 3;
            var mean0 = new double[dim];
            foreach (var d in D) for (int k = 0; k < dim; k++) mean0[k] += d[k] / n;
            var gram = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = i; j < n; j++)
                {
                    double s = 0;
                    for (int k = 0; k < dim; k++) s += (D[i][k] - mean0[k]) * (D[j][k] - mean0[k]);
                    gram[i, j] = gram[j, i] = s;
                }
            FaceStyleAnalyzer.Jacobi(gram, n, out double[] eval, out double[,] evec);
            double total = Math.Max(eval.Where(e => e > 0).Sum(), 1e-20);
            var order = Enumerable.Range(0, n).OrderByDescending(i => eval[i]).Where(i => eval[i] > total * 1e-6).ToArray();
            int m = order.Length;
            if (m == 0) { log.Add("faces are identical: no style component"); return; }
            var A = new double[n, m];
            for (int k = 0; k < m; k++)
            {
                double sd = Math.Sqrt(eval[order[k]]);
                for (int j = 0; j < n; j++) A[j, k] = evec[j, order[k]] * sd - evec[bi, order[k]] * sd;
            }
            var range = new float[m];
            for (int k = 0; k < m; k++) range[k] = (float)Enumerable.Range(0, n).Max(j => Math.Abs(A[j, k]));
            double[,] P = PseudoInverse(A, n, m);
            string[] dnaNames = Enumerable.Range(1, m).Select(k => DnaPrefix + k).ToArray();
            log.Add($"{m} style component(s): " + string.Join(" ", Enumerable.Range(0, m).Select(k => $"{dnaNames[k]}={eval[order[k]] / total * 100:0.0}%")));

            // Component k at weight 1 = range[k] coordinate units.
            Vector3[][] Solve(Func<int, Vector3[]> signal)
            {
                Vector3[] y0 = signal(bi);
                var g = new Vector3[m][];
                for (int k = 0; k < m; k++) g[k] = new Vector3[nv];
                for (int j = 0; j < n; j++)
                {
                    if (j == bi) continue;
                    Vector3[] yj = signal(j);
                    for (int k = 0; k < m; k++)
                    {
                        float w = (float)(P[k, j] * range[k]);
                        if (w == 0f) continue;
                        for (int v = 0; v < nv; v++) g[k][v] += (yj[v] - y0[v]) * w;
                    }
                }
                return g;
            }
            Vector3[][] stylePos = Solve(j => posOn[j]);
            Vector3[][] styleNrm = Solve(j => nrmOn[j]);

            // Check: each face rebuilt from its DNA preset.
            for (int j = 0; j < n; j++)
            {
                float worst = 0f;
                for (int v = 0; v < nv; v++)
                {
                    Vector3 r = b.pos[v];
                    for (int k = 0; k < m; k++) r += stylePos[k][v] * (float)(A[j, k] / range[k]);
                    worst = Mathf.Max(worst, (r - posOn[j][v]).magnitude);
                }
                log.Add($"  {srcs[j].c.model,-12} DNA " + string.Join(" ", Enumerable.Range(0, m).Select(k => $"{0.5 + A[j, k] / (2 * range[k]):0.000}")) + $"  rebuild error max {worst * 1000:0.000}mm");
            }

            // Expression correctives.
            var correctives = new List<(string name, Vector3[] dv, Vector3[] dn)>();
            var exprNames = b.shapes.Keys.OrderBy(x => x).ToList();
            var notOnBase = srcs.SelectMany(s => s.shapes.Keys).Distinct().Except(exprNames).ToList();
            if (notOnBase.Count > 0) log.Add("  expressions not on the base face (not merged): " + string.Join(", ", notOnBase));
            foreach (string e in exprNames)
            {
                Vector3[] On(int j, bool normals)
                {
                    var (bdv, bdn) = b.shapes[e];
                    if (j == bi || !srcs[j].shapes.TryGetValue(e, out var sh)) return normals ? bdn : bdv;
                    var arr = normals ? sh.dn : sh.dv;
                    var hits = pairs[j].hits;
                    var r = new Vector3[nv];
                    for (int v = 0; v < nv; v++) r[v] = Interp(arr, srcs[j].tris, hits[v].tri, hits[v].bary);
                    return r;
                }
                Vector3[][] cdv = Solve(j => On(j, false));
                Vector3[][] cdn = Solve(j => On(j, true));
                for (int k = 0; k < m; k++)
                {
                    float size = cdv[k].Max(d => d.magnitude);
                    if (size < MinCorrective) continue;
                    correctives.Add((e + FaceStyleCorrectives.Separator + dnaNames[k], cdv[k], cdn[k]));
                }
            }
            log.Add($"  {correctives.Count} expression corrective(s) of {exprNames.Count * m} possible (dropped those under {MinCorrective * 1000:0.0}mm)");

            // Assets.
            string folder = Folder(race);
            AssetUtil.EnsureFolder(folder);
            var body = CharacterCatalog.Instance.BodyFor(chars[0]);
            RaceData raceData = AssetDatabase.LoadAssetAtPath<RaceData>(body.folder + "/" + race + ".asset");
            if (raceData == null) { log.Add("ERROR: race asset missing in " + body.folder); return; }

            var mergedSlots = new List<SlotDataAsset>();
            for (int pi = 0; pi < b.face.Count; pi++)
            {
                Part part = b.face[pi];
                string slotName = race + "_StyleFace" + (b.face.Count > 1 ? "_" + pi : "");
                string path = folder + "/" + slotName + "_Slot.asset";
                var slot = UnityEngine.Object.Instantiate(part.slot);
                if (AssetDatabase.LoadAssetAtPath<SlotDataAsset>(path) != null) AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(slot, path);
                slot.PrepareForAssetPath(path, slotName);
                UMAMeshData md = slot.meshData;
                if (feat[bi].Count > 0) md.submeshes[0] = new SubMeshTriangles(PartTriangles(b, pi, isl[bi], t => !feat[bi].Contains(t)));
                bool hasN = md.blendShapes != null && md.blendShapes.Any(s => s.frames.Any(f => f.HasNormals()));
                bool hasT = md.blendShapes != null && md.blendShapes.Any(s => s.frames.Any(f => f.HasTangents()));
                var shapes = (md.blendShapes ?? new UMABlendShape[0]).ToList();
                UMABlendShape Shape(string name, Vector3[] dv, Vector3[] dn, float sign)
                {
                    var f = new UMABlendFrame(part.count, hasN, hasT);
                    for (int i = 0; i < part.count; i++)
                    {
                        f.deltaVertices[i] = dv[part.offset + i] * sign;
                        if (hasN) f.deltaNormals[i] = dn[part.offset + i] * sign;
                    }
                    return new UMABlendShape { shapeName = name, frames = new[] { f } };
                }
                for (int k = 0; k < m; k++)
                {
                    shapes.Add(Shape(dnaNames[k] + "_pos", stylePos[k], styleNrm[k], 1f));
                    shapes.Add(Shape(dnaNames[k] + "_neg", stylePos[k], styleNrm[k], -1f));
                }
                foreach (var (name, dv, dn) in correctives) shapes.Add(Shape(name, dv, dn, 1f));
                md.blendShapes = shapes.ToArray();
                EditorUtility.SetDirty(slot);
                mergedSlots.Add(slot);
                log.Add($"slot {slotName}: verts={part.count} blendShapes={shapes.Count} (from {part.slot.name})");
            }

            // DNA asset (kept across builds so the DNA type hash stays stable), converter, race.
            var dna = AssetDatabase.LoadAssetAtPath<DynamicUMADnaAsset>(DnaPath(race));
            if (dna == null)
            {
                dna = ScriptableObject.CreateInstance<DynamicUMADnaAsset>();
                dna.name = race + "_FaceStyleDNA";
                AssetDatabase.CreateAsset(dna, DnaPath(race));
            }
            dna.Names = dnaNames;
            EditorUtility.SetDirty(dna);
            // Recipes name their DNA asset; UMA resolves the name through the asset index.
            UMAAssetIndexer.Instance.EvilAddAsset(typeof(DynamicUMADnaAsset), dna);
            DynamicUMADnaBase.DefineDynamicDNAType(dna);

            var conv = ScriptableObject.CreateInstance<DynamicDNAConverterController>();
            conv.name = race + "_FaceStyleConverter";
            AssetUtil.Save(conv, folder, conv.name + ".asset");
            conv.DNAAsset = dna;
            var plugin = (BlendshapeDNAConverterPlugin)conv.AddPlugin(typeof(BlendshapeDNAConverterPlugin));
            var up = new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(0.5f, 0f, 0f, 2f), new Keyframe(1f, 1f, 2f, 2f));
            var down = new AnimationCurve(new Keyframe(0f, 1f, -2f, -2f), new Keyframe(0.5f, 0f, -2f, 0f), new Keyframe(1f, 0f, 0f, 0f));
            plugin.blendshapeDNAConverters = new List<BlendshapeDNAConverterPlugin.BlendshapeDNAConverter>();
            foreach (string d in dnaNames)
            {
                plugin.blendshapeDNAConverters.Add(new BlendshapeDNAConverterPlugin.BlendshapeDNAConverter(d + "_pos", 0f,
                    new List<DNAEvaluator> { new DNAEvaluator(d, new DNAEvaluationGraph("FaceStyleUp", up)) }));
                plugin.blendshapeDNAConverters.Add(new BlendshapeDNAConverterPlugin.BlendshapeDNAConverter(d + "_neg", 0f,
                    new List<DNAEvaluator> { new DNAEvaluator(d, new DNAEvaluationGraph("FaceStyleDown", down)) }));
            }
            EditorUtility.SetDirty(plugin);
            EditorUtility.SetDirty(conv);
            AttachTo(raceData, race);
            var baseCheck = new UMAData.UMARecipe();
            (raceData.baseRaceRecipe as UMATextRecipe)?.Load(baseCheck, raceData);
            log.Add($"race {race}: converter {conv.name} attached ({raceData.dnaConverterList.Length} converter(s)), DNA {string.Join(",", dnaNames)}" +
                $", in base recipe {raceData.baseRaceRecipe?.name}: {(baseCheck.GetDna(dna.dnaTypeHash) != null ? "yes" : "NO")}");

            // Per character: merged face with its own textures, plus its other face-recipe slots (eyes).
            var set = ScriptableObject.CreateInstance<FaceStyleSet>();
            set.name = race + "_FaceStyleSet";
            set.race = race; set.baseModel = b.c.model; set.dnaNames = dnaNames; set.range = range;
            var umaMats = new Dictionary<string, UMAMaterial>();
            var overlays = new Dictionary<string, OverlayDataAsset>();
            var recipes = new List<UMAWardrobeRecipe>();
            var featureSlots = new List<SlotDataAsset>();
            for (int j = 0; j < n; j++)
            {
                Src s = srcs[j];
                set.presets.Add(new FaceStyleSet.Preset
                {
                    model = s.c.model, prefix = s.c.prefix,
                    dna = Enumerable.Range(0, m).Select(k => (float)(0.5 + A[j, k] / (2 * range[k]))).ToArray()
                });
                var wr = new UMAData.UMARecipe();
                wr.ClearDna();
                wr.SetRace(raceData);
                int idx = 0;
                var used = new List<string>();
                for (int pi = 0; pi < b.face.Count; pi++)
                {
                    OverlayDataAsset ov = j == bi ? b.face[pi].overlay : OverlayFor(b, b.face[pi], s, pairs[j], folder, umaMats, overlays, log);
                    if (ov == null) { log.Add($"WARNING: {s.c.model} has no overlay for {mergedSlots[pi].name}"); continue; }
                    var sd = new SlotData(mergedSlots[pi]);
                    sd.AddOverlay(new OverlayData(ov));
                    wr.SetSlot(idx++, sd);
                    used.Add(ov.name);
                }
                for (int pi = 0; pi < s.face.Count; pi++)
                {
                    int[] ft = PartTriangles(s, pi, isl[j], t => feat[j].Contains(t));
                    if (ft.Length == 0 || s.face[pi].overlay == null) continue;
                    string fname = s.c.prefix + "_StyleFeatures" + (s.face.Count > 1 ? "_" + pi : "");
                    string fpath = folder + "/" + fname + "_Slot.asset";
                    var fslot = UnityEngine.Object.Instantiate(s.face[pi].slot);
                    if (AssetDatabase.LoadAssetAtPath<SlotDataAsset>(fpath) != null) AssetDatabase.DeleteAsset(fpath);
                    AssetDatabase.CreateAsset(fslot, fpath);
                    fslot.PrepareForAssetPath(fpath, fname);
                    fslot.meshData.submeshes[0] = new SubMeshTriangles(ft);
                    EditorUtility.SetDirty(fslot);
                    featureSlots.Add(fslot);
                    var sd = new SlotData(fslot);
                    sd.AddOverlay(new OverlayData(s.face[pi].overlay));
                    wr.SetSlot(idx++, sd);
                    used.Add($"{fname} ({ft.Length / 3} own feature tris, {s.face[pi].overlay.name})");
                }
                foreach (var (slot, ovs) in s.others)
                {
                    var sd = new SlotData(slot);
                    foreach (var o in ovs) sd.AddOverlay(new OverlayData(o));
                    wr.SetSlot(idx++, sd);
                }
                var recipe = ScriptableObject.CreateInstance<UMAWardrobeRecipe>();
                recipe.name = s.c.prefix + "_StyleFace";
                recipe.recipeType = "Wardrobe";
                recipe.DisplayValue = recipe.name;
                recipe.wardrobeSlot = "Face";
                recipe.compatibleRaces = new List<string> { raceData.raceName };
                recipe.Save(wr);
                AssetUtil.Save(recipe, folder, recipe.name + ".asset");
                recipes.Add(recipe);
                log.Add($"wardrobe {recipe.name}: overlays {string.Join(", ", used)} + {s.others.Count} own slot(s) ({string.Join(", ", s.others.Select(o => o.slot.name))})");
            }
            AssetUtil.Save(set, folder, set.name + ".asset");

            AssetDatabase.SaveAssets();
            UMAAssetIndexer indexer = UMAAssetIndexer.Instance;
            var current = new HashSet<string>(featureSlots.Select(AssetDatabase.GetAssetPath));
            foreach (string g in AssetDatabase.FindAssets("_StyleFeatures t:SlotDataAsset", new[] { folder }))
            {
                string stale = AssetDatabase.GUIDToAssetPath(g);
                if (current.Contains(stale)) continue;
                var sa = AssetDatabase.LoadAssetAtPath<SlotDataAsset>(stale);
                if (sa != null) indexer.RemoveAsset(typeof(SlotDataAsset), sa.slotName, false);
                AssetDatabase.DeleteAsset(stale);
                log.Add("removed stale " + stale);
            }
            foreach (var sl in mergedSlots.Concat(featureSlots)) indexer.EvilAddAsset(typeof(SlotDataAsset), sl);
            foreach (var um in umaMats.Values) indexer.EvilAddAsset(typeof(UMAMaterial), um);
            foreach (var o in overlays.Values) indexer.EvilAddAsset(typeof(OverlayDataAsset), o);
            foreach (var r in recipes) indexer.EvilAddAsset(typeof(UMAWardrobeRecipe), r);
            indexer.ForceSave();
            AssetDatabase.SaveAssets();
            log.Add("indexed merged slots, overlays, recipes");
        }

        // The character's overlay for one merged slot: the overlay of the character's slot most of the part's vertices map to.
        // A shared UV layout draws that overlay as is; otherwise its textures are re-baked onto the base UVs.
        static OverlayDataAsset OverlayFor(Src b, Part part, Src j, Pair pair, string folder, Dictionary<string, UMAMaterial> umaMats, Dictionary<string, OverlayDataAsset> overlays, List<string> log)
        {
            int jp = Enumerable.Range(part.offset, part.count).GroupBy(v => j.triPart[pair.hits[v].tri]).OrderByDescending(g => g.Count()).First().Key;
            OverlayDataAsset src = j.face[jp].overlay;
            if (src == null || pair.byUv) return src;
            Material mat = src.material != null ? src.material.material : null;
            if (mat == null) { log.Add($"WARNING: {src.name} has no material, drawn unbaked"); return src; }
            Material baked = Rebake(b, part, j, pair, mat, folder, log);
            return ModelRaceBuilder.Overlay(baked, folder, umaMats, overlays);
        }

        // ---------- texture re-bake ----------

        static Material Rebake(Src b, Part part, Src j, Pair pair, Material src, string folder, List<string> log)
        {
            var mat = new Material(src) { name = j.c.prefix + "_StyleFace_" + src.name };
            var done = new Dictionary<Texture, Texture2D>();
            var baked = new List<string>();
            foreach (string prop in src.GetTexturePropertyNames())
            {
                Texture tex = src.GetTexture(prop);
                if (tex == null) continue;
                if (!done.TryGetValue(tex, out Texture2D result))
                {
                    result = done[tex] = RebakeTexture(b, part, j, pair, tex, folder + "/" + j.c.prefix + "_StyleFace_" + tex.name + ".png");
                    baked.Add(tex.name);
                }
                mat.SetTexture(prop, result);
            }
            AssetUtil.Save(mat, folder, mat.name + ".mat");
            log.Add($"  re-baked {src.name} of {j.c.model} onto {b.c.model}'s UVs: {string.Join(", ", baked)}");
            return mat;
        }

        // Texels inside src's UV triangles.
        static bool[] UvCoverage(int w, int h, Src src)
        {
            var covered = new bool[w * h];
            int[] t = src.tris;
            for (int i = 0; i + 2 < t.Length; i += 3)
            {
                Vector2 a = Vector2.Scale(src.uv[t[i]], new Vector2(w, h)), b = Vector2.Scale(src.uv[t[i + 1]], new Vector2(w, h)), c = Vector2.Scale(src.uv[t[i + 2]], new Vector2(w, h));
                float area = (b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y);
                if (Mathf.Abs(area) < 1e-8f) continue;
                int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)))), x1 = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)))), y1 = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        var q = new Vector2(x + 0.5f, y + 0.5f);
                        float l1 = ((c.x - q.x) * (a.y - q.y) - (a.x - q.x) * (c.y - q.y)) / area;
                        float l2 = ((a.x - q.x) * (b.y - q.y) - (b.x - q.x) * (a.y - q.y)) / area;
                        if (l1 >= -0.01f && l2 >= -0.01f && 1f - l1 - l2 >= -0.01f) covered[y * w + x] = true;
                    }
            }
            return covered;
        }

        // Copy of px with the texels outside the covered ones filled from the nearest covered texel, up to `steps` texels out.
        static Color32[] PadOutsideIslands(Color32[] px, int w, int h, bool[] covered, int steps)
        {
            var o = (Color32[])px.Clone();
            for (int step = 0; step < steps; step++)
            {
                var next = (bool[])covered.Clone();
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        int i = y * w + x;
                        if (covered[i]) continue;
                        for (int k = 0; k < 4; k++)
                        {
                            int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0);
                            if (nx < 0 || ny < 0 || nx >= w || ny >= h || !covered[ny * w + nx]) continue;
                            o[i] = o[ny * w + nx]; next[i] = true; break;
                        }
                    }
                covered = next;
            }
            return o;
        }

        static Texture2D RebakeTexture(Src b, Part part, Src j, Pair pair, Texture tex, string path)
        {
            Color32[] px = TextureSampling.ReadPixels(tex, out int w, out int h);
            var outPx = (Color32[])px.Clone();
            // Samples landing just past the edge of the other face's UV islands (its mirror seam) must not read
            // the unpainted texels there: a tint mask is black outside the islands, which would leave untinted strips.
            bool[] jCovered = UvCoverage(w, h, j);
            px = PadOutsideIslands(px, w, h, jCovered, 8);
            var filled = new bool[w * h];
            var sameUv = new bool[w * h];
            var hole = new bool[w * h];
            // Corresponding surface points of the base vertices on the other face.
            var on = new Vector3[b.pos.Length];
            var uvOn = new Vector2[b.pos.Length];
            for (int v = part.offset; v < part.offset + part.count; v++)
            {
                on[v] = Interp(j.pos, j.tris, pair.hits[v].tri, pair.hits[v].bary);
                uvOn[v] = Interp(j.uv, j.tris, pair.hits[v].tri, pair.hits[v].bary);
            }
            var grid = new TriGrid(j);
            var uvGrid = new UvGrid(j);
            int[] bt = b.tris;
            int partIdx = b.face.IndexOf(part);
            // UV-to-surface scale of the other face, to tell triangles whose corners land in different UV islands.
            var ratios = new List<float>();
            for (int t = 0; t < bt.Length / 3; t++)
            {
                if (b.triPart[t] != partIdx) continue;
                for (int e = 0; e < 3; e++)
                {
                    int u0 = bt[t * 3 + e], u1 = bt[t * 3 + (e + 1) % 3];
                    float d = (on[u0] - on[u1]).magnitude;
                    if (d > 1e-6f) ratios.Add((uvOn[u0] - uvOn[u1]).magnitude / d);
                }
            }
            ratios.Sort();
            float seamRatio = ratios.Count > 0 ? ratios[ratios.Count / 2] * 3f : float.MaxValue;
            // Each base UV island samples only the other face's islands most of its vertices land on: skin from skin,
            // never the eye white or teeth the other face has where the base face has skin.
            int[] bIsland = TriIslands(b), jIsland = TriIslands(j);
            var counts = new Dictionary<int, Dictionary<int, int>>();
            for (int t = 0; t < bt.Length / 3; t++)
            {
                if (b.triPart[t] != partIdx) continue;
                if (!counts.TryGetValue(bIsland[t], out var cnt)) counts[bIsland[t]] = cnt = new Dictionary<int, int>();
                for (int k = 0; k < 3; k++)
                {
                    int ji = jIsland[pair.hits[bt[t * 3 + k]].tri];
                    cnt[ji] = cnt.TryGetValue(ji, out int n) ? n + 1 : 1;
                }
            }
            var allowed = counts.ToDictionary(kv => kv.Key, kv => { int max = kv.Value.Values.Max(); return new HashSet<int>(kv.Value.Where(e => e.Value >= max * 0.15f).Select(e => e.Key)); });
            for (int t = 0; t < bt.Length / 3; t++)
            {
                if (b.triPart[t] != partIdx) continue;
                int i0 = bt[t * 3], i1 = bt[t * 3 + 1], i2 = bt[t * 3 + 2];
                // Corners within one UV island: interpolate their UVs (continuous strokes). Across a seam: closest surface point.
                bool seam = false;
                for (int e = 0; e < 3 && !seam; e++)
                {
                    int u0 = bt[t * 3 + e], u1 = bt[t * 3 + (e + 1) % 3];
                    float d = (on[u0] - on[u1]).magnitude, du = (uvOn[u0] - uvOn[u1]).magnitude;
                    seam = d > 1e-6f ? du / d > seamRatio : du > 1e-3f;
                }
                HashSet<int> allow = allowed[bIsland[t]];
                bool foreign = !allow.Contains(jIsland[pair.hits[i0].tri]) || !allow.Contains(jIsland[pair.hits[i1].tri]) || !allow.Contains(jIsland[pair.hits[i2].tri]);
                Func<int, bool> ok = jt => allow.Contains(jIsland[jt]);
                bool overFeature = pair.retargeted[i0] && pair.retargeted[i1] && pair.retargeted[i2];
                Vector2 a = Vector2.Scale(b.uv[i0], new Vector2(w, h)), bb = Vector2.Scale(b.uv[i1], new Vector2(w, h)), c = Vector2.Scale(b.uv[i2], new Vector2(w, h));
                float area = (bb.x - a.x) * (c.y - a.y) - (c.x - a.x) * (bb.y - a.y);
                if (Mathf.Abs(area) < 1e-8f) continue;
                // Facing of this triangle on the other face; texels only take surface that faces the same way
                // (not the inner mouth behind the lips, not the back of an eyelid).
                Vector3 facing = Vector3.Cross(on[i1] - on[i0], on[i2] - on[i0]);
                int[] fallback = new[] { pair.hits[i0].tri, pair.hits[i1].tri, pair.hits[i2].tri }.Distinct().ToArray();
                int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(bb.x, c.x)))), x1 = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(bb.x, c.x))));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(bb.y, c.y)))), y1 = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(bb.y, c.y))));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        var q = new Vector2(x + 0.5f, y + 0.5f);
                        float l1 = ((c.x - q.x) * (a.y - q.y) - (a.x - q.x) * (c.y - q.y)) / area;
                        float l2 = ((a.x - q.x) * (bb.y - q.y) - (bb.x - q.x) * (a.y - q.y)) / area;
                        float l0 = 1f - l1 - l2;
                        if (l0 < -0.02f || l1 < -0.02f || l2 < -0.02f) continue;
                        Vector3 p = on[i0] * l0 + on[i1] * l1 + on[i2] * l2;
                        // A layout the other face shares here: its surface at this same UV lies near the target point.
                        // Sampling there keeps skin as skin where a few corresponding points snapped onto brow or inner-mouth geometry.
                        Vector2 own = new Vector2(q.x / w, q.y / h);
                        // Hidden geometry (inner mouth, eye socket) may reuse skin UVs; it never overwrites a same-UV texel.
                        // Only inside its UV islands: just past an island edge (its mirror seam) the texture is unpainted.
                        bool same = jCovered[y * w + x] && uvGrid.Near(own, p, SameUvTolerance);
                        if (!same && sameUv[y * w + x]) continue;
                        // Over a hole in the other face's matching surface (its lip opening): no colour of its own, inpainted from the skin around.
                        if (!same && (overFeature || grid.Distance(p, ok) > HoleGap)) { if (!filled[y * w + x]) hole[y * w + x] = true; continue; }
                        sameUv[y * w + x] |= same;
                        Vector2 uv = same ? own
                            : !seam && !foreign ? uvOn[i0] * l0 + uvOn[i1] * l1 + uvOn[i2] * l2
                            : grid.ClosestUv(p, facing, fallback, ok);
                        int sx = Mathf.Clamp(Mathf.FloorToInt(Mathf.Repeat(uv.x, 1f) * w), 0, w - 1);
                        int sy = Mathf.Clamp(Mathf.FloorToInt(Mathf.Repeat(uv.y, 1f) * h), 0, h - 1);
                        outPx[y * w + x] = px[sy * w + sx];
                        filled[y * w + x] = true;
                        hole[y * w + x] = false;
                    }
            }
            int holes = 0;
            for (int step = 0; step < 256; step++)
            {
                var done = new List<int>();
                for (int i = 0; i < hole.Length; i++)
                {
                    if (!hole[i] || filled[i]) continue;
                    int x = i % w, y = i / w, cnt = 0; int r = 0, g = 0, bl = 0, al = 0;
                    for (int k = 0; k < 4; k++)
                    {
                        int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0);
                        if (nx < 0 || ny < 0 || nx >= w || ny >= h || !filled[ny * w + nx]) continue;
                        Color32 c0 = outPx[ny * w + nx]; r += c0.r; g += c0.g; bl += c0.b; al += c0.a; cnt++;
                    }
                    if (cnt == 0) continue;
                    outPx[i] = new Color32((byte)(r / cnt), (byte)(g / cnt), (byte)(bl / cnt), (byte)(al / cnt));
                    done.Add(i);
                }
                if (done.Count == 0) break;
                foreach (int i in done) filled[i] = true;
                holes += done.Count;
            }
            if (holes > 0) Debug.Log($"{Path.GetFileName(path)}: inpainted {holes} texels over holes in {j.c.model}'s surface");
            // Pad the islands so mip levels and bilinear filtering do not pull in the old layout.
            for (int step = 0; step < 4; step++)
            {
                var next = (bool[])filled.Clone();
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        int i = y * w + x;
                        if (filled[i]) continue;
                        for (int k = 0; k < 4; k++)
                        {
                            int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0);
                            if (nx < 0 || ny < 0 || nx >= w || ny >= h || !filled[ny * w + nx]) continue;
                            outPx[i] = outPx[ny * w + nx]; next[i] = true; break;
                        }
                    }
                filled = next;
            }
            var t2 = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t2.SetPixels32(outPx);
            File.WriteAllBytes(path, t2.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(t2);
            AssetDatabase.ImportAsset(path);
            var si = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(tex)) as TextureImporter;
            var di = AssetImporter.GetAtPath(path) as TextureImporter;
            if (si != null && di != null)
            {
                di.textureType = si.textureType;
                di.sRGBTexture = si.sRGBTexture;
                di.alphaSource = si.alphaSource;
                di.alphaIsTransparency = si.alphaIsTransparency;
                di.mipmapEnabled = si.mipmapEnabled;
                di.wrapMode = si.wrapMode;
                di.filterMode = si.filterMode;
                di.isReadable = si.isReadable;
                di.maxTextureSize = Math.Max(si.maxTextureSize, Math.Max(w, h));
                di.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        const float SameUvTolerance = 0.01f;
        const float HoleGap = 0.0015f;

        // UV island of each triangle: triangles joined through vertices that share position and UV.
        static int[] TriIslands(Src s)
        {
            var parent = Enumerable.Range(0, s.pos.Length).ToArray();
            int Find(int i) { while (parent[i] != i) i = parent[i] = parent[parent[i]]; return i; }
            var weld = new Dictionary<(Vector3Int, Vector2Int), int>();
            for (int v = 0; v < s.pos.Length; v++)
            {
                var key = (Vector3Int.RoundToInt(s.pos[v] * 1e5f), Vector2Int.RoundToInt(s.uv[v] * 1e5f));
                if (weld.TryGetValue(key, out int o)) parent[Find(v)] = Find(o); else weld[key] = v;
            }
            for (int t = 0; t < s.tris.Length / 3; t++)
            {
                parent[Find(s.tris[t * 3 + 1])] = Find(s.tris[t * 3]);
                parent[Find(s.tris[t * 3 + 2])] = Find(s.tris[t * 3]);
            }
            var isl = new int[s.tris.Length / 3];
            for (int t = 0; t < isl.Length; t++) isl[t] = Find(s.tris[t * 3]);
            return isl;
        }

        // Triangles of a face binned by UV, to find the surface point a face puts at a given UV.
        class UvGrid
        {
            const int N = 128;
            readonly Src s;
            readonly List<int>[] cells = new List<int>[N * N];

            public UvGrid(Src s)
            {
                this.s = s;
                for (int t = 0; t < s.tris.Length / 3; t++)
                {
                    Vector2 a = s.uv[s.tris[t * 3]], b = s.uv[s.tris[t * 3 + 1]], c = s.uv[s.tris[t * 3 + 2]];
                    int x0 = Cl(Mathf.Min(a.x, Mathf.Min(b.x, c.x))), x1 = Cl(Mathf.Max(a.x, Mathf.Max(b.x, c.x)));
                    int y0 = Cl(Mathf.Min(a.y, Mathf.Min(b.y, c.y))), y1 = Cl(Mathf.Max(a.y, Mathf.Max(b.y, c.y)));
                    for (int y = y0; y <= y1; y++)
                        for (int x = x0; x <= x1; x++)
                            (cells[y * N + x] ??= new List<int>()).Add(t);
                }
            }

            static int Cl(float v) => Mathf.Clamp(Mathf.FloorToInt(v * N), 0, N - 1);

            // Whether a triangle at (or within UvSlack of) `uv` has its surface point there within `tol` of `p`.
            // The slack covers small holes (a lip opening) the texture paints as skin.
            public bool Near(Vector2 uv, Vector3 p, float tol) => Dist(uv, p) < tol;

            const float UvSlack = 0.04f;

            public float Dist(Vector2 uv, Vector3 p)
            {
                float best = float.PositiveInfinity;
                int r = Mathf.CeilToInt(UvSlack * N), cx = Cl(uv.x), cy = Cl(uv.y);
                var seen = new HashSet<int>();
                for (int y = Mathf.Max(0, cy - r); y <= Mathf.Min(N - 1, cy + r); y++)
                    for (int x = Mathf.Max(0, cx - r); x <= Mathf.Min(N - 1, cx + r); x++)
                    {
                        var l = cells[y * N + x];
                        if (l == null) continue;
                        foreach (int t in l)
                        {
                            if (!seen.Add(t)) continue;
                            Vector3 bary = ClosestBary(uv, s.uv[s.tris[t * 3]], s.uv[s.tris[t * 3 + 1]], s.uv[s.tris[t * 3 + 2]]);
                            if ((Interp(s.uv, s.tris, t, bary) - uv).sqrMagnitude > UvSlack * UvSlack) continue;
                            best = Mathf.Min(best, (Interp(s.pos, s.tris, t, bary) - p).magnitude);
                        }
                    }
                return best;
            }
        }

        // Triangles of a face binned in a uniform grid, for closest-point lookups near a point.
        class TriGrid
        {
            const float Cell = 0.01f;
            readonly Src s;
            readonly Vector3[] normal;
            readonly Dictionary<Vector3Int, List<int>> cells = new Dictionary<Vector3Int, List<int>>();

            public TriGrid(Src s)
            {
                this.s = s;
                int nt = s.tris.Length / 3;
                normal = new Vector3[nt];
                for (int t = 0; t < nt; t++)
                {
                    Vector3 a = s.pos[s.tris[t * 3]], b = s.pos[s.tris[t * 3 + 1]], c = s.pos[s.tris[t * 3 + 2]];
                    normal[t] = Vector3.Cross(b - a, c - a);
                    Vector3Int lo = Key(Vector3.Min(a, Vector3.Min(b, c))), hi = Key(Vector3.Max(a, Vector3.Max(b, c)));
                    for (int x = lo.x; x <= hi.x; x++)
                        for (int y = lo.y; y <= hi.y; y++)
                            for (int z = lo.z; z <= hi.z; z++)
                            {
                                var k = new Vector3Int(x, y, z);
                                if (!cells.TryGetValue(k, out var l)) cells[k] = l = new List<int>();
                                l.Add(t);
                            }
                }
            }

            static Vector3Int Key(Vector3 p) => new Vector3Int(Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell), Mathf.FloorToInt(p.z / Cell));

            // UV of the closest surface point facing like `facing`; the fallback triangles when none is within a cell.
            // Distance to the closest surface point on triangles passing `ok` (up to 3 cells out; infinity when none).
            public float Distance(Vector3 p, Func<int, bool> ok)
            {
                Vector3Int k = Key(p);
                float best = float.PositiveInfinity;
                for (int r = 1; r <= 3 && float.IsPositiveInfinity(best); r += 2)
                    for (int x = -r; x <= r; x++)
                        for (int y = -r; y <= r; y++)
                            for (int z = -r; z <= r; z++)
                            {
                                if (!cells.TryGetValue(new Vector3Int(k.x + x, k.y + y, k.z + z), out var l)) continue;
                                foreach (int t in l)
                                {
                                    if (!ok(t)) continue;
                                    Vector3 bary = ClosestBary(p, s.pos[s.tris[t * 3]], s.pos[s.tris[t * 3 + 1]], s.pos[s.tris[t * 3 + 2]]);
                                    best = Mathf.Min(best, (Interp(s.pos, s.tris, t, bary) - p).magnitude);
                                }
                            }
                return best;
            }

            // Only triangles passing `ok` are taken (searching up to 3 cells out) before falling back.
            public Vector2 ClosestUv(Vector3 p, Vector3 facing, int[] fallback, Func<int, bool> ok)
            {
                Vector3Int k = Key(p);
                float best = float.MaxValue; int bt = -1; Vector3 bb = Vector3.zero;
                for (int r = 1; r <= 3 && bt < 0; r += 2)
                    for (int x = -r; x <= r; x++)
                        for (int y = -r; y <= r; y++)
                            for (int z = -r; z <= r; z++)
                            {
                                if (!cells.TryGetValue(new Vector3Int(k.x + x, k.y + y, k.z + z), out var l)) continue;
                                foreach (int t in l) Try(t, true, true);
                            }
                if (bt < 0) foreach (int t in fallback) Try(t, false, false);
                return Interp(s.uv, s.tris, bt, bb);

                void Try(int t, bool checkFacing, bool checkOk)
                {
                    if (checkOk && !ok(t)) return;
                    if (checkFacing && Vector3.Dot(normal[t], facing) <= 0f) return;
                    Vector3 bary = ClosestBary(p, s.pos[s.tris[t * 3]], s.pos[s.tris[t * 3 + 1]], s.pos[s.tris[t * 3 + 2]]);
                    float d = (Interp(s.pos, s.tris, t, bary) - p).sqrMagnitude;
                    if (d < best) { best = d; bt = t; bb = bary; }
                }
            }
        }

        // (A^T A)^-1 A^T for an n x m matrix of full column rank.
        static double[,] PseudoInverse(double[,] A, int n, int m)
        {
            var ata = new double[m, 2 * m];
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < m; j++) { double s = 0; for (int r = 0; r < n; r++) s += A[r, i] * A[r, j]; ata[i, j] = s; }
                ata[i, m + i] = 1;
            }
            for (int col = 0; col < m; col++)
            {
                int piv = col;
                for (int r = col + 1; r < m; r++) if (Math.Abs(ata[r, col]) > Math.Abs(ata[piv, col])) piv = r;
                for (int k = 0; k < 2 * m; k++) { double tmp = ata[col, k]; ata[col, k] = ata[piv, k]; ata[piv, k] = tmp; }
                double d = ata[col, col];
                for (int k = 0; k < 2 * m; k++) ata[col, k] /= d;
                for (int r = 0; r < m; r++)
                {
                    if (r == col) continue;
                    double f = ata[r, col];
                    for (int k = 0; k < 2 * m; k++) ata[r, k] -= f * ata[col, k];
                }
            }
            var P = new double[m, n];
            for (int i = 0; i < m; i++)
                for (int r = 0; r < n; r++)
                {
                    double s = 0;
                    for (int k = 0; k < m; k++) s += ata[i, m + k] * A[r, k];
                    P[i, r] = s;
                }
            return P;
        }
    }
}
