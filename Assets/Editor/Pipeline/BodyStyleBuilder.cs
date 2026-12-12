using System;
using System.Collections.Generic;
using System.Linq;
using UMA;
using UMA.CharacterSystem;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Body style: the race's base skin takes each character's body shape through DNA, the way face style does for faces.
    // Every character on a shared body is skinned on the race skeleton (as UMA draws it); each base skin vertex is mapped to
    // the closest point of the character's own skin (per-vertex skin as in BodySkinUnion), vertices under its cloth follow
    // their neighbours. The differences become PCA blendshapes "BodyStyleK_pos/_neg" on the base skin slots, driven by DNA
    // "BodyStyleK" (0.5 = base character) through a BlendshapeDNAConverterPlugin on the race. The outfit cut
    // (ClothedBodyBuilder.CutOutfit) compares against the base skin morphed to the character, so its skin is the race's.
    // Output in Assets/UMA_Content/BodyStyle/<race>: DNA asset, converter and the presets (a FaceStyleSet).
    public static class BodyStyleBuilder
    {
        public const string Root = "Assets/UMA_Content/BodyStyle";
        public const string DnaPrefix = "BodyStyle";
        public const float SkinTolerance = 0.12f;   // BodySkinUnion / repack_plan colour tolerance
        const float Reach = 0.03f;                  // farthest own-skin point a base vertex maps to
        const float MinFacing = 0.3f;               // normals must agree (no snapping to the other side of a finger)
        const float OnSurface = 0.0005f;            // closer than this a point is on the surface, whatever the normals
        // A body within this of the base everywhere is the base shape: above seam noise (SD Unity-chan 1.0mm at the neck back,
        // under the hair), below the smallest real body difference (Yuji 3.2mm).
        const float SameShape = 0.002f;

        public static string Folder(string race) => Root + "/" + race;
        static string DnaPath(string race) => Folder(race) + "/" + race + "_BodyStyleDNA.asset";
        static string ConverterPath(string race) => Folder(race) + "/" + race + "_BodyStyleConverter.asset";
        public static string SetPath(string race) => Folder(race) + "/" + race + "_BodyStyleSet.asset";

        // Race builders call this so a rebuilt race keeps its body style converter and DNA.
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
                recipe.SetRace(race);
                if (recipe.GetDna(conv.DNAAsset.dnaTypeHash) == null)
                {
                    recipe.AddDna(new DynamicUMADna(conv.DNAAsset.dnaTypeHash) { dnaAsset = conv.DNAAsset });
                    text.Save(recipe);
                    EditorUtility.SetDirty(text);
                }
            }
        }

        // ---------- shared helpers (also used by the outfit cut) ----------

        // The body mesh baked with its human bones at the race's rest pose: where UMA draws it on the race skeleton
        // (non-human bones that rest differently are renamed by the head builder and keep their own pose).
        internal static Vector3[] BakeOnRace(SkinnedMeshRenderer smr, UmaTPose raceTPose, HashSet<string> human)
        {
            Action restore = PoseOnRace(smr.transform.root, raceTPose, human);
            try
            {
                var baked = new Mesh();
                smr.BakeMesh(baked, true);
                Matrix4x4 l2w = smr.transform.localToWorldMatrix;
                Vector3[] v = baked.vertices.Select(p => l2w.MultiplyPoint3x4(p)).ToArray();
                UnityEngine.Object.DestroyImmediate(baked);
                return v;
            }
            finally { restore(); }
        }

        // Puts the human bones and the frame above them at the race's rest pose; returns the action that restores the rig.
        internal static Action PoseOnRace(Transform root, UmaTPose raceTPose, HashSet<string> human)
        {
            raceTPose.DeSerialize();
            var rest = new Dictionary<string, SkeletonBone>();
            foreach (SkeletonBone sb in raceTPose.boneInfo) if (!rest.ContainsKey(sb.name)) rest[sb.name] = sb;
            var all = root.GetComponentsInChildren<Transform>(true);
            var saved = all.Select(t => (t, t.localPosition, t.localRotation, t.localScale)).ToList();
            // The frame above the human bones is the race's too (SD Unity-chan rotates its Hips where Utc rotates its Reference).
            var frame = new HashSet<Transform>();
            foreach (Transform t in all)
                if (human.Contains(t.name))
                    for (Transform p = t.parent; p != null && !human.Contains(p.name); p = p.parent) frame.Add(p);
            foreach (Transform t in all)
                if ((human.Contains(t.name) || frame.Contains(t)) && rest.TryGetValue(t.name, out SkeletonBone sb))
                { t.localPosition = sb.position; t.localRotation = sb.rotation; t.localScale = sb.scale; }
            return () => { foreach (var (t, p, r, s) in saved) { t.localPosition = p; t.localRotation = r; t.localScale = s; } };
        }

        // Per vertex: skin, classified as in BodySkinUnion (a "skin" material, else the most common hand colour).
        internal static bool[] SkinVertices(CharacterCatalog.Character c, List<string> log)
        {
            // The original's materials, as the avatar is built and compared with (ModelRaceBuilder.MaterialMap).
            var r = BodySkinUnion.Analyze(c.SourcePath, c.model, ModelRaceBuilder.MaterialMap(c), SkinTolerance);
            if (r == null) { log.Add($"WARNING: {c.model}: no body mesh for skin classification"); return null; }
            log.Add($"  {c.model}: skin by {r.info.skinSource} ({r.info.learnedColor}), {r.info.skinVerts}/{r.info.bodyVerts} vertices");
            return r.skin;
        }

        internal static int[] AllSkinTriangles(int[] tris, bool[] skin)
        {
            var o = new List<int>();
            for (int t = 0; t < tris.Length; t += 3)
                if (skin[tris[t]] && skin[tris[t + 1]] && skin[tris[t + 2]]) o.AddRange(new[] { tris[t], tris[t + 1], tris[t + 2] });
            return o.ToArray();
        }

        // Closest-point queries on a triangle set (uniform grid of triangle bounds).
        internal class Surface
        {
            const float Cell = 0.01f;
            readonly Vector3[] pos;
            readonly int[] tris;
            readonly Dictionary<Vector3Int, List<int>> grid = new Dictionary<Vector3Int, List<int>>();
            public int Count => tris.Length / 3;

            public Surface(Vector3[] pos, int[] tris)
            {
                this.pos = pos; this.tris = tris;
                for (int t = 0; t < tris.Length / 3; t++)
                {
                    Vector3 a = pos[tris[t * 3]], b = pos[tris[t * 3 + 1]], c = pos[tris[t * 3 + 2]];
                    Vector3Int lo = Vector3Int.FloorToInt(Vector3.Min(a, Vector3.Min(b, c)) / Cell), hi = Vector3Int.FloorToInt(Vector3.Max(a, Vector3.Max(b, c)) / Cell);
                    for (int x = lo.x; x <= hi.x; x++)
                        for (int y = lo.y; y <= hi.y; y++)
                            for (int z = lo.z; z <= hi.z; z++)
                            {
                                var k = new Vector3Int(x, y, z);
                                if (!grid.TryGetValue(k, out var l)) grid[k] = l = new List<int>();
                                l.Add(t);
                            }
                }
            }

            // Closest point within reach; facing: only triangles whose normal agrees with it (zero: any).
            public bool Closest(Vector3 p, float reach, Vector3 facing, out Vector3 point, out float dist) => Closest(p, reach, facing, out point, out dist, out _);

            public bool Closest(Vector3 p, float reach, Vector3 facing, out Vector3 point, out float dist, out int tri)
            {
                point = p; dist = float.MaxValue; tri = -1;
                int r = Mathf.CeilToInt(reach / Cell);
                Vector3Int c0 = Vector3Int.FloorToInt(p / Cell);
                var seen = new HashSet<int>();
                for (int x = -r; x <= r; x++)
                    for (int y = -r; y <= r; y++)
                        for (int z = -r; z <= r; z++)
                        {
                            if (!grid.TryGetValue(c0 + new Vector3Int(x, y, z), out var l)) continue;
                            foreach (int t in l)
                            {
                                if (!seen.Add(t)) continue;
                                Vector3 a = pos[tris[t * 3]], b = pos[tris[t * 3 + 1]], c = pos[tris[t * 3 + 2]];
                                if (facing != Vector3.zero)
                                {
                                    Vector3 n = Vector3.Cross(b - a, c - a);
                                    if (n.sqrMagnitude < 1e-16f || Vector3.Dot(n.normalized, facing) < MinFacing) continue;
                                }
                                Vector3 w = FaceStyleBuilder.ClosestBary(p, a, b, c);
                                Vector3 q = a * w.x + b * w.y + c * w.z;
                                float d = (q - p).magnitude;
                                if (d < dist) { dist = d; point = q; tri = t; }
                            }
                        }
                return dist <= reach;
            }
        }

        // Base skin slots of the race (its base recipe's BaseSkin slots).
        internal static List<SlotDataAsset> BaseSkinSlots(RaceData race)
        {
            var recipe = new UMAData.UMARecipe();
            (race.baseRaceRecipe as UMATextRecipe)?.Load(recipe, race);
            return recipe.slotDataList.Where(s => s != null && s.asset != null && s.asset.slotGroup == HeadTintMaskBuilder.BaseSkinGroup).Select(s => s.asset).ToList();
        }

        // A base skin slot's vertices with a character's body style applied (the preset's DNA through the slot's blendshapes).
        internal static Vector3[] Morphed(SlotDataAsset slot, string race, string model, List<string> log)
        {
            UMAMeshData md = slot.meshData;
            var v = (Vector3[])md.vertices.Clone();
            var set = AssetDatabase.LoadAssetAtPath<FaceStyleSet>(SetPath(race));
            if (set == null) return v;   // no body style: every body is the base shape
            FaceStyleSet.Preset preset = set.Find(model);
            if (preset == null) { log?.Add($"WARNING: no body style preset for {model} (run body_style_build), base skin unmorphed"); return v; }
            for (int k = 0; k < set.dnaNames.Length; k++)
            {
                float w = (preset.dna[k] - 0.5f) * 2f;
                string name = set.dnaNames[k] + (w >= 0f ? "_pos" : "_neg");
                UMABlendShape shape = md.blendShapes?.FirstOrDefault(s => s.shapeName == name);
                if (shape == null) { log?.Add($"WARNING: {slot.slotName} has no blendshape {name}"); continue; }
                Vector3[] dv = shape.frames[0].deltaVertices;
                for (int i = 0; i < v.Length; i++) v[i] += dv[i] * Mathf.Abs(w);
            }
            return v;
        }

        // Area-weighted normals, coincident vertices (UV seams) sharing one normal.
        static Vector3[] Normals(Vector3[] pos, int[] tris)
        {
            var key = pos.Select(p => Vector3Int.RoundToInt(p * 1e5f)).ToArray();
            var acc = new Dictionary<Vector3Int, Vector3>();
            for (int t = 0; t < tris.Length; t += 3)
            {
                Vector3 n = Vector3.Cross(pos[tris[t + 1]] - pos[tris[t]], pos[tris[t + 2]] - pos[tris[t]]);
                for (int k = 0; k < 3; k++) { var c = key[tris[t + k]]; acc[c] = (acc.TryGetValue(c, out var s) ? s : Vector3.zero) + n; }
            }
            return key.Select(c => acc.TryGetValue(c, out var n) ? n.normalized : Vector3.up).ToArray();
        }

        // ---------- build ----------

        public static string Build(string race)
        {
            var log = new List<string>();
            try { BuildRace(race, log); }
            catch (Exception e) { log.Add($"EXCEPTION: {e.GetType().Name}: {e.Message}\n{e.StackTrace}"); }
            return string.Join("\n", log);
        }

        static void BuildRace(string raceName, List<string> log)
        {
            var cat = CharacterCatalog.Instance;
            CharacterCatalog.SharedBody body = cat.Bodies.FirstOrDefault(b => b.race == raceName);
            if (body == null) { log.Add("ERROR: no shared body with race " + raceName); return; }
            RaceData race = AssetDatabase.LoadAssetAtPath<RaceData>(body.folder + "/" + raceName + ".asset");
            var tpose = AssetDatabase.LoadAssetAtPath<UmaTPose>(body.folder + "/" + raceName + "_TPose.asset");
            if (race == null || tpose == null) { log.Add("ERROR: race or T-pose missing in " + body.folder); return; }
            List<SlotDataAsset> slots = BaseSkinSlots(race);
            if (slots.Count == 0) { log.Add("ERROR: no BaseSkin slot in the base recipe of " + raceName); return; }

            // Base skin of all slots as one vertex list.
            var offset = new List<int>();
            var basePos = new List<Vector3>();
            var baseTris = new List<int>();
            foreach (var s in slots)
            {
                offset.Add(basePos.Count);
                baseTris.AddRange(s.meshData.submeshes[0].GetBaseTriangles().Select(i => i + basePos.Count));
                basePos.AddRange(s.meshData.vertices);
            }
            Vector3[] b0 = basePos.ToArray();
            int[] bt = baseTris.ToArray();
            int nv = b0.Length;
            Vector3[] bn = Normals(b0, bt);
            log.Add($"race {raceName}: base skin {string.Join(", ", slots.Select(s => s.slotName))}, {nv} vertices");

            // Neighbours over the base topology, coincident vertices joined.
            var key = b0.Select(p => Vector3Int.RoundToInt(p * 1e5f)).ToArray();
            var nbr = Enumerable.Range(0, nv).Select(_ => new HashSet<int>()).ToArray();
            var byKey = Enumerable.Range(0, nv).GroupBy(i => key[i]).ToDictionary(g => g.Key, g => g.ToList());
            for (int t = 0; t < bt.Length; t += 3)
                for (int e = 0; e < 3; e++) { int a = bt[t + e], c = bt[t + (e + 1) % 3]; nbr[a].Add(c); nbr[c].Add(a); }
            foreach (var g in byKey.Values) foreach (int i in g) foreach (int j in g) if (i != j) nbr[i].UnionWith(nbr[j]);

            CharacterCatalog.Character baseChar = cat.BaseOf(body);
            var chars = cat.characters.Where(c => c.head && c.race == raceName).ToList();
            int bi = chars.IndexOf(baseChar);
            if (bi < 0) { log.Add("ERROR: base character " + body.sceneName + " not in the catalog"); return; }
            int n = chars.Count;
            var target = new Vector3[n][];
            for (int j = 0; j < n; j++)
            {
                if (j == bi) { target[j] = b0; continue; }
                target[j] = Target(chars[j], cat, tpose, b0, bn, bt, nbr, log);
                if (target[j] == null) return;
                float dev = Enumerable.Range(0, nv).Max(v => (target[j][v] - b0[v]).magnitude);
                if (dev < SameShape) { log.Add($"  {chars[j].model}: within {dev * 1000:0.0}mm of the base everywhere, base shape"); target[j] = b0; }
            }

            // PCA over the characters' offsets from the base (as face style).
            int dim = nv * 3;
            var D = new double[n][];
            for (int j = 0; j < n; j++)
            {
                D[j] = new double[dim];
                for (int v = 0; v < nv; v++) { Vector3 d = target[j][v] - b0[v]; D[j][v * 3] = d.x; D[j][v * 3 + 1] = d.y; D[j][v * 3 + 2] = d.z; }
            }
            var mean = new double[dim];
            foreach (var d in D) for (int k = 0; k < dim; k++) mean[k] += d[k] / n;
            var gram = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = i; j < n; j++)
                {
                    double s = 0;
                    for (int k = 0; k < dim; k++) s += (D[i][k] - mean[k]) * (D[j][k] - mean[k]);
                    gram[i, j] = gram[j, i] = s;
                }
            FaceStyleAnalyzer.Jacobi(gram, n, out double[] eval, out double[,] evec);
            double total = Math.Max(eval.Where(e => e > 0).Sum(), 1e-20);
            var order = Enumerable.Range(0, n).OrderByDescending(i => eval[i]).Where(i => eval[i] > total * 1e-6).ToArray();
            int m = order.Length;
            if (m == 0) { Remove(race, raceName, slots, log); return; }
            var A = new double[n, m];
            for (int k = 0; k < m; k++)
            {
                double sd = Math.Sqrt(eval[order[k]]);
                for (int j = 0; j < n; j++) A[j, k] = evec[j, order[k]] * sd - evec[bi, order[k]] * sd;
            }
            var range = new float[m];
            for (int k = 0; k < m; k++) range[k] = (float)Enumerable.Range(0, n).Max(j => Math.Abs(A[j, k]));
            // Least squares: component k at weight 1 (= range[k]) as a per-vertex offset.
            var ata = new double[m, m];
            for (int a = 0; a < m; a++) for (int c = 0; c < m; c++) for (int j = 0; j < n; j++) ata[a, c] += A[j, a] * A[j, c];
            double[,] inv = Invert(ata, m);
            string[] dnaNames = Enumerable.Range(1, m).Select(k => DnaPrefix + k).ToArray();
            var comp = new Vector3[m][];
            for (int k = 0; k < m; k++)
            {
                comp[k] = new Vector3[nv];
                for (int j = 0; j < n; j++)
                {
                    double w = 0;
                    for (int c = 0; c < m; c++) w += inv[k, c] * A[j, c];
                    w *= range[k];
                    if (w == 0) continue;
                    for (int v = 0; v < nv; v++) comp[k][v] += (target[j][v] - b0[v]) * (float)w;
                }
            }
            log.Add($"{m} body style component(s): " + string.Join(" ", Enumerable.Range(0, m).Select(k => $"{dnaNames[k]}={eval[order[k]] / total * 100:0.0}%")));
            for (int j = 0; j < n; j++)
            {
                float worst = 0f;
                for (int v = 0; v < nv; v++)
                {
                    Vector3 r = b0[v];
                    for (int k = 0; k < m; k++) r += comp[k][v] * (float)(A[j, k] / range[k]);
                    worst = Mathf.Max(worst, (r - target[j][v]).magnitude);
                }
                log.Add($"  {chars[j].model,-12} DNA " + string.Join(" ", Enumerable.Range(0, m).Select(k => $"{0.5 + A[j, k] / (2 * range[k]):0.000}")) + $"  rebuild error max {worst * 1000:0.000}mm");
            }

            // Blendshapes on the base skin slots (normals: change of the area-weighted normal).
            for (int si = 0; si < slots.Count; si++)
            {
                SlotDataAsset slot = slots[si];
                UMAMeshData md = slot.meshData;
                int off = offset[si], cnt = md.vertices.Length;
                var shapes = (md.blendShapes ?? new UMABlendShape[0]).Where(s => !s.shapeName.StartsWith(DnaPrefix)).ToList();
                for (int k = 0; k < m; k++)
                {
                    var moved = b0.Select((p, v) => p + comp[k][v]).ToArray();
                    Vector3[] mn = Normals(moved, bt);
                    foreach (float sign in new[] { 1f, -1f })
                    {
                        var f = new UMABlendFrame(cnt, true, false);
                        Vector3[] sn = sign > 0 ? mn : Normals(b0.Select((p, v) => p - comp[k][v]).ToArray(), bt);
                        for (int i = 0; i < cnt; i++)
                        {
                            f.deltaVertices[i] = comp[k][off + i] * sign;
                            f.deltaNormals[i] = sn[off + i] - bn[off + i];
                        }
                        shapes.Add(new UMABlendShape { shapeName = dnaNames[k] + (sign > 0 ? "_pos" : "_neg"), frames = new[] { f } });
                    }
                }
                md.blendShapes = shapes.ToArray();
                EditorUtility.SetDirty(slot);
                log.Add($"slot {slot.slotName}: {shapes.Count} blendshape(s)");
            }

            // DNA (kept across builds so the type hash stays stable), converter, race, presets.
            string folder = Folder(raceName);
            AssetUtil.EnsureFolder(folder);
            var dna = AssetDatabase.LoadAssetAtPath<DynamicUMADnaAsset>(DnaPath(raceName));
            if (dna == null)
            {
                dna = ScriptableObject.CreateInstance<DynamicUMADnaAsset>();
                dna.name = raceName + "_BodyStyleDNA";
                AssetDatabase.CreateAsset(dna, DnaPath(raceName));
            }
            dna.Names = dnaNames;
            EditorUtility.SetDirty(dna);
            UMAAssetIndexer.Instance.EvilAddAsset(typeof(DynamicUMADnaAsset), dna);
            DynamicUMADnaBase.DefineDynamicDNAType(dna);

            var conv = ScriptableObject.CreateInstance<DynamicDNAConverterController>();
            conv.name = raceName + "_BodyStyleConverter";
            AssetUtil.Save(conv, folder, conv.name + ".asset");
            conv.DNAAsset = dna;
            var plugin = (BlendshapeDNAConverterPlugin)conv.AddPlugin(typeof(BlendshapeDNAConverterPlugin));
            var up = new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(0.5f, 0f, 0f, 2f), new Keyframe(1f, 1f, 2f, 2f));
            var down = new AnimationCurve(new Keyframe(0f, 1f, -2f, -2f), new Keyframe(0.5f, 0f, -2f, 0f), new Keyframe(1f, 0f, 0f, 0f));
            plugin.blendshapeDNAConverters = new List<BlendshapeDNAConverterPlugin.BlendshapeDNAConverter>();
            foreach (string d in dnaNames)
            {
                plugin.blendshapeDNAConverters.Add(new BlendshapeDNAConverterPlugin.BlendshapeDNAConverter(d + "_pos", 0f,
                    new List<DNAEvaluator> { new DNAEvaluator(d, new DNAEvaluationGraph("BodyStyleUp", up)) }));
                plugin.blendshapeDNAConverters.Add(new BlendshapeDNAConverterPlugin.BlendshapeDNAConverter(d + "_neg", 0f,
                    new List<DNAEvaluator> { new DNAEvaluator(d, new DNAEvaluationGraph("BodyStyleDown", down)) }));
            }
            EditorUtility.SetDirty(plugin);
            EditorUtility.SetDirty(conv);
            AttachTo(race, raceName);

            var set = ScriptableObject.CreateInstance<FaceStyleSet>();
            set.name = raceName + "_BodyStyleSet";
            set.race = raceName; set.baseModel = baseChar.model; set.dnaNames = dnaNames; set.range = range;
            for (int j = 0; j < n; j++)
                set.presets.Add(new FaceStyleSet.Preset { model = chars[j].model, prefix = chars[j].prefix, dna = Enumerable.Range(0, m).Select(k => (float)(0.5 + A[j, k] / (2 * range[k]))).ToArray() });
            AssetUtil.Save(set, folder, set.name + ".asset");

            AssetDatabase.SaveAssets();
            UMAAssetIndexer indexer = UMAAssetIndexer.Instance;
            foreach (var s in slots) indexer.EvilAddAsset(typeof(SlotDataAsset), s);
            indexer.ForceSave();
            AssetDatabase.SaveAssets();
            log.Add($"race {raceName}: converter {conv.name} attached, DNA {string.Join(",", dnaNames)}; next: model_build for every character on it");
        }

        // All bodies are the base shape: blendshapes, converter, DNA and presets of an earlier build go.
        static void Remove(RaceData race, string raceName, List<SlotDataAsset> slots, List<string> log)
        {
            foreach (var slot in slots)
            {
                var md = slot.meshData;
                if (md.blendShapes == null || !md.blendShapes.Any(s => s.shapeName.StartsWith(DnaPrefix))) continue;
                md.blendShapes = md.blendShapes.Where(s => !s.shapeName.StartsWith(DnaPrefix)).ToArray();
                EditorUtility.SetDirty(slot);
                UMAAssetIndexer.Instance.EvilAddAsset(typeof(SlotDataAsset), slot);
            }
            var conv = AssetDatabase.LoadAssetAtPath<DynamicDNAConverterController>(ConverterPath(raceName));
            var dna = AssetDatabase.LoadAssetAtPath<DynamicUMADnaAsset>(DnaPath(raceName));
            if (race.dnaConverterList != null && conv != null)
            {
                race.dnaConverterList = race.dnaConverterList.Where(x => x != null && x != conv).ToArray();
                EditorUtility.SetDirty(race);
            }
            if (dna != null && race.baseRaceRecipe is UMATextRecipe text)
            {
                var recipe = new UMAData.UMARecipe();
                text.Load(recipe, race);
                recipe.SetRace(race);
                if (recipe.GetDna(dna.dnaTypeHash) != null) { recipe.RemoveDna(dna.dnaTypeHash); text.Save(recipe); EditorUtility.SetDirty(text); }
            }
            AssetDatabase.SaveAssets();
            if (AssetDatabase.IsValidFolder(Folder(raceName)))
            {
                // Only the DNA asset is indexed (see the build path).
                if (dna != null && UMAAssetIndexer.Instance.HasAsset<DynamicUMADnaAsset>(dna.name)) UMAAssetIndexer.Instance.RemoveAsset(typeof(DynamicUMADnaAsset), dna.name);
                foreach (string p in new[] { SetPath(raceName), ConverterPath(raceName), DnaPath(raceName) }) AssetDatabase.DeleteAsset(p);
                AssetDatabase.DeleteAsset(Folder(raceName));
            }
            UMAAssetIndexer.Instance.ForceSave();
            AssetDatabase.SaveAssets();
            log.Add($"race {raceName}: every body is the base shape; no body style (earlier blendshapes, converter, DNA and presets removed)");
        }

        // Each base skin vertex on the character's own skin (skinned on the race skeleton); unmatched vertices (under its
        // cloth) take the average offset of their neighbours.
        static Vector3[] Target(CharacterCatalog.Character c, CharacterCatalog cat, UmaTPose tpose, Vector3[] b0, Vector3[] bn, int[] bt, HashSet<int>[] nbr, List<string> log)
        {
            var importer = AssetImporter.GetAtPath(c.SourcePath) as ModelImporter;
            if (c.source == null || importer == null) { log.Add("ERROR: cannot load " + c.SourcePath); return null; }
            HumanDescription hd = importer.humanDescription;
            GameObject rig = ModelRaceBuilder.RigCopy(c.source, hd, out _, out _);
            if (rig == null) { log.Add("ERROR: no skeleton under " + c.SourcePath); return null; }
            try
            {
                string bodyName = cat.BodyRendererOf(c);
                SkinnedMeshRenderer smr = rig.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(s => s.sharedMesh != null && s.name == bodyName)
                    ?? rig.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(s => s.sharedMesh != null && s.name.ToLowerInvariant().Contains("body")).OrderByDescending(s => s.sharedMesh.vertexCount).FirstOrDefault();
                if (smr == null) { log.Add($"ERROR: {c.model}: no body renderer"); return null; }
                bool[] skin = SkinVertices(c, log);
                if (skin == null || skin.Length != smr.sharedMesh.vertexCount) { log.Add($"ERROR: {c.model}: skin classification does not match {smr.name}"); return null; }
                var human = new HashSet<string>(hd.human.Select(h => h.boneName));
                Vector3[] pos = BakeOnRace(smr, tpose, human);
                // Whole body: a base vertex whose closest point is cloth lies under the cloth and follows its neighbours.
                int[] tris = smr.sharedMesh.triangles;
                var surf = new Surface(pos, tris);
                var skinTri = new bool[tris.Length / 3];
                for (int t = 0; t < skinTri.Length; t++) skinTri[t] = skin[tris[t * 3]] && skin[tris[t * 3 + 1]] && skin[tris[t * 3 + 2]];

                int nv = b0.Length;
                // Only base skin the character shows (the outfit cut's hide rule): union skin of another character lies under its cloth.
                var ownSkin = new Surface(pos, AllSkinTriangles(tris, skin));
                var shown = new bool[nv];
                for (int t = 0; t < bt.Length; t += 3)
                    if (Enumerable.Range(0, 3).All(k => ownSkin.Closest(b0[bt[t + k]], ClothedBodyBuilder.Radius, Vector3.zero, out _, out _)))
                        for (int k = 0; k < 3; k++) shown[bt[t + k]] = true;
                var off = new Vector3[nv];
                var known = new bool[nv];
                int matched = 0;
                float sum = 0f, max = 0f;
                for (int v = 0; v < nv; v++)
                {
                    if (!shown[v]) continue;
                    if (!surf.Closest(b0[v], OnSurface, Vector3.zero, out Vector3 q, out float d, out int t)
                        && !surf.Closest(b0[v], Reach, bn[v], out q, out d, out t)) continue;
                    if (!skinTri[t]) continue;
                    off[v] = q - b0[v]; known[v] = true; matched++;
                    sum += d; max = Mathf.Max(max, d);
                }
                // Harmonic fill of the unmatched vertices from their neighbours.
                for (int it = 0; it < 200; it++)
                {
                    bool changed = false;
                    var next = (Vector3[])off.Clone();
                    for (int v = 0; v < nv; v++)
                    {
                        if (known[v] || nbr[v].Count == 0) continue;
                        Vector3 s = Vector3.zero;
                        foreach (int u in nbr[v]) s += off[u];
                        Vector3 a = s / nbr[v].Count;
                        if ((a - off[v]).sqrMagnitude > 1e-14f) changed = true;
                        next[v] = a;
                    }
                    off = next;
                    if (!changed) break;
                }
                log.Add($"  {c.model}: {matched}/{nv} base skin vertices on its skin (mean {sum / Mathf.Max(matched, 1) * 1000:0.0}mm, max {max * 1000:0.0}mm), {skinTri.Count(x => x)} skin triangles");
                return b0.Select((p, v) => p + off[v]).ToArray();
            }
            finally { UnityEngine.Object.DestroyImmediate(rig); }
        }

        static double[,] Invert(double[,] a, int m)
        {
            var r = new double[m, 2 * m];
            for (int i = 0; i < m; i++) { for (int j = 0; j < m; j++) r[i, j] = a[i, j]; r[i, m + i] = 1; }
            for (int c = 0; c < m; c++)
            {
                int p = c;
                for (int i = c + 1; i < m; i++) if (Math.Abs(r[i, c]) > Math.Abs(r[p, c])) p = i;
                for (int j = 0; j < 2 * m; j++) (r[c, j], r[p, j]) = (r[p, j], r[c, j]);
                double d = r[c, c];
                if (Math.Abs(d) < 1e-30) continue;
                for (int j = 0; j < 2 * m; j++) r[c, j] /= d;
                for (int i = 0; i < m; i++)
                {
                    if (i == c) continue;
                    double f = r[i, c];
                    for (int j = 0; j < 2 * m; j++) r[i, j] -= f * r[c, j];
                }
            }
            var o = new double[m, m];
            for (int i = 0; i < m; i++) for (int j = 0; j < m; j++) o[i, j] = r[i, m + j];
            return o;
        }
    }
}
