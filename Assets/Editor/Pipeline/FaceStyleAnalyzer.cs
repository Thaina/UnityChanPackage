using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UMA;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Face style, step 1: measures how the head characters' faces differ (shape, expressions, texture) and which
    // parameters would describe them: per-axis scale/offset (DNA candidates) and PCA components (style blendshapes).
    // Read-only apart from the report file.
    public static class FaceStyleAnalyzer
    {
        public const string ReportPath = "Assets/UMA_Content/FaceStyle/FaceStyleAnalysis.txt";
        const int TexSize = 128;
        const float UvMatchDistance = 0.01f;
        const float UvLayoutShared = 0.9f;

        class Face
        {
            public string name, race;
            public Vector3[] pos, posNorm;
            public Vector2[] uv;
            public Color[] vertexColor;
            public Color[] image = new Color[TexSize * TexSize];
            public bool[] imageMask = new bool[TexSize * TexSize];
            public readonly Dictionary<string, Vector3[]> shapes = new Dictionary<string, Vector3[]>();
            public Vector3 center, size;
        }

        class Pair
        {
            public int[] map;
            public float uvShared, residual;
            public bool byUv;
        }

        public static string Run()
        {
            var cat = CharacterCatalog.Instance;
            var faces = new List<Face>();
            var sb = new StringBuilder();
            foreach (var c in cat.characters.Where(c => c.head))
            {
                Face f = Load(c, out string error);
                if (f != null) faces.Add(f);
                else sb.AppendLine("SKIP " + c.model + ": " + error);
            }
            sb.AppendLine("Face style analysis, " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            sb.AppendLine("Units: mm for raw shapes; % of face size for normalized shapes.");
            foreach (var group in faces.GroupBy(f => f.race))
                Analyze(group.ToList(), false, "GROUP " + group.Key, sb);
            if (faces.Select(f => f.race).Distinct().Count() > 1)
            {
                var pcs = Analyze(faces, true, "ALL FACES (normalized: centred and scaled to unit face size)", sb);
                GroupSeparation(faces, pcs, sb);
            }

            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
            File.WriteAllText(ReportPath, sb.ToString());
            AssetDatabase.ImportAsset(ReportPath);
            return sb.ToString();
        }

        // ---------- loading ----------

        static Face Load(CharacterCatalog.Character c, out string error)
        {
            error = null;
            var pattern = new Regex("^" + Regex.Escape(c.prefix) + @"_Face(_(\d+))?_Slot$");
            var slots = AssetDatabase.FindAssets("t:SlotDataAsset " + c.prefix + "_Face", new[] { c.folder })
                .Select(g => AssetDatabase.LoadAssetAtPath<SlotDataAsset>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(s => s != null && s.meshData != null && pattern.IsMatch(s.name))
                .OrderBy(s => s.name).ToList();
            if (slots.Count == 0) { error = "no face slot in " + c.folder; return null; }

            Renderer faceRenderer = c.source != null
                ? c.source.GetComponentsInChildren<Renderer>(true).FirstOrDefault(r => r.name.ToLowerInvariant().EndsWith("_face"))
                : null;
            // The FBX's embedded materials have no textures; use the materials the builder used for this mesh.
            Material[] faceMaterials = faceRenderer != null ? faceRenderer.sharedMaterials : new Material[0];
            Mesh faceMesh = (faceRenderer as SkinnedMeshRenderer)?.sharedMesh ?? faceRenderer?.GetComponent<MeshFilter>()?.sharedMesh;
            if (faceMesh != null && ModelRaceBuilder.MaterialMap(c).TryGetValue(BodyShapeComparer.MeshKey(faceMesh), out var mapped)) faceMaterials = mapped;

            var f = new Face { name = c.model, race = c.race };
            var pos = new List<Vector3>(); var uv = new List<Vector2>(); var col = new List<Color>();
            var shapeParts = new List<(int offset, UMAMeshData md)>();
            foreach (var s in slots)
            {
                UMAMeshData md = s.meshData;
                int sub = 0;
                var m = pattern.Match(s.name);
                if (m.Groups[2].Success) sub = int.Parse(m.Groups[2].Value);
                Texture tex = null;
                if (sub < faceMaterials.Length) tex = MainTexture(faceMaterials[sub]);
                Color32[] px = null; int w = 0, h = 0;
                if (tex != null) px = TextureSampling.ReadPixels(tex, out w, out h);

                shapeParts.Add((pos.Count, md));
                for (int i = 0; i < md.vertices.Length; i++)
                {
                    pos.Add(md.vertices[i]);
                    Vector2 t = md.uv != null && i < md.uv.Length ? md.uv[i] : Vector2.zero;
                    uv.Add(t);
                    col.Add(px != null ? Sample(px, w, h, t) : Color.clear);
                }

                // Face-UV image: this slot's islands, coloured by its own texture.
                int[] tris = md.submeshes[0].GetBaseTriangles();
                bool[] mask = TextureSampling.Rasterize(new List<(Vector2[], int[])> { (md.uv, tris) }, TexSize, TexSize);
                for (int i = 0; i < mask.Length; i++)
                {
                    if (!mask[i] || f.imageMask[i]) continue;
                    f.imageMask[i] = true;
                    var p = new Vector2((i % TexSize + 0.5f) / TexSize, (i / TexSize + 0.5f) / TexSize);
                    f.image[i] = px != null ? Sample(px, w, h, p) : Color.clear;
                }
            }
            f.pos = pos.ToArray(); f.uv = uv.ToArray(); f.vertexColor = col.ToArray();

            foreach (var (offset, md) in shapeParts)
            {
                if (md.blendShapes == null) continue;
                foreach (var bs in md.blendShapes)
                {
                    if (bs?.frames == null || bs.frames.Length == 0) continue;
                    var d = bs.frames[bs.frames.Length - 1].deltaVertices;
                    if (d == null) continue;
                    // Some FBX meshes prefix shape names with the mesh name ("face.EYE_blk").
                    string shapeName = bs.shapeName.Substring(bs.shapeName.LastIndexOf('.') + 1);
                    if (!f.shapes.TryGetValue(shapeName, out var all)) f.shapes[shapeName] = all = new Vector3[f.pos.Length];
                    for (int i = 0; i < d.Length && offset + i < all.Length; i++) all[offset + i] = d[i];
                }
            }

            var b = new Bounds(f.pos[0], Vector3.zero);
            foreach (var p in f.pos) b.Encapsulate(p);
            f.center = b.center; f.size = b.size;
            float scale = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
            f.posNorm = f.pos.Select(p => (p - b.center) / scale).ToArray();
            if (faceRenderer == null) error = "no *_face renderer in the source (texture not sampled)";
            return f;
        }

        static Texture MainTexture(Material m)
        {
            if (m == null) return null;
            if (m.mainTexture != null) return m.mainTexture;
            foreach (string p in new[] { "_MainTex", "_BaseMap", "_BaseColorMap" })
                if (m.HasProperty(p) && m.GetTexture(p) != null) return m.GetTexture(p);
            return null;
        }

        static Color Sample(Color32[] px, int w, int h, Vector2 uv)
        {
            int x = Mathf.Clamp(Mathf.FloorToInt(Mathf.Repeat(uv.x, 1f) * w), 0, w - 1);
            int y = Mathf.Clamp(Mathf.FloorToInt(Mathf.Repeat(uv.y, 1f) * h), 0, h - 1);
            return px[y * w + x];
        }

        // ---------- analysis ----------

        // Returns the shape PCA coordinates (faces x components) for the group-separation check.
        static double[,] Analyze(List<Face> faces, bool normalized, string title, StringBuilder sb)
        {
            int n = faces.Count;
            float unit = normalized ? 100f : 1000f;
            string u = normalized ? "%" : "mm";
            Vector3[] P(Face f) => normalized ? f.posNorm : f.pos;

            sb.AppendLine().AppendLine("==================== " + title + " ====================");
            if (n < 2) { sb.AppendLine("only one face: nothing to compare"); return null; }
            foreach (var f in faces)
                sb.AppendLine($"  {f.name,-12} verts={f.pos.Length,5} shapes={f.shapes.Count,3} size=({f.size.x * 1000:0.0}, {f.size.y * 1000:0.0}, {f.size.z * 1000:0.0})mm center=({f.center.x * 1000:0.0}, {f.center.y * 1000:0.0}, {f.center.z * 1000:0.0})mm");

            // Correspondence: nearest vertex by UV when the UV layouts agree, else nearest by position.
            var pairs = new Pair[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    if (i != j) pairs[i, j] = MatchPair(faces[i], faces[j], P(faces[i]), P(faces[j]));

            sb.AppendLine().AppendLine("Correspondence (row -> column): shared UV layout % / mean shape distance " + u + " [U = matched by UV, P = by position]");
            sb.Append("  ".PadRight(14)); foreach (var f in faces) sb.Append(f.name.PadRight(16)); sb.AppendLine();
            for (int i = 0; i < n; i++)
            {
                sb.Append("  " + faces[i].name.PadRight(12));
                for (int j = 0; j < n; j++)
                    sb.Append((i == j ? "-" : $"{pairs[i, j].uvShared * 100:0}%/{pairs[i, j].residual * unit:0.0}{(pairs[i, j].byUv ? "U" : "P")}").PadRight(16));
                sb.AppendLine();
            }

            int baseIndex = Enumerable.Range(0, n).OrderBy(i => Enumerable.Range(0, n).Where(j => j != i).Sum(j => pairs[i, j].residual)).First();
            Face bf = faces[baseIndex];
            sb.AppendLine().AppendLine($"Base face (smallest total distance to the others): {bf.name}");

            // Delta of every face from the base, on the base's vertices.
            int nv = bf.pos.Length;
            var deltas = new double[n][];
            var residualDeltas = new double[n][];
            sb.AppendLine().AppendLine("Per-axis scale/offset fit (DNA candidates) and what is left for blendshapes:");
            for (int j = 0; j < n; j++)
            {
                deltas[j] = new double[nv * 3];
                residualDeltas[j] = new double[nv * 3];
                Vector3[] a = P(bf);
                Vector3[] mapped = j == baseIndex ? a : pairs[baseIndex, j].map.Select(k => P(faces[j])[k]).ToArray();
                Vector3 s = Vector3.one, t = Vector3.zero;
                for (int axis = 0; axis < 3; axis++) { FitAxis(a, mapped, axis, out float sa, out float ta); s[axis] = sa; t[axis] = ta; }
                double before = 0, after = 0;
                for (int v = 0; v < nv; v++)
                {
                    Vector3 d = mapped[v] - a[v];
                    Vector3 fit = Vector3.Scale(a[v], s) + t;
                    Vector3 r = mapped[v] - fit;
                    for (int k = 0; k < 3; k++) { deltas[j][v * 3 + k] = d[k]; residualDeltas[j][v * 3 + k] = r[k]; }
                    before += d.sqrMagnitude; after += r.sqrMagnitude;
                }
                sb.AppendLine($"  {faces[j].name,-12} scale=({s.x:0.000}, {s.y:0.000}, {s.z:0.000}) offset=({t.x * unit:0.0}, {t.y * unit:0.0}, {t.z * unit:0.0}){u}  rms {Math.Sqrt(before / nv) * unit:0.00} -> {Math.Sqrt(after / nv) * unit:0.00}{u} after fit");
            }

            sb.AppendLine().AppendLine("Shape PCA, full difference (components = face style blendshapes):");
            double[,] coords = Pca(faces, deltas, nv, bf, normalized, sb);
            sb.AppendLine().AppendLine("Shape PCA after the scale/offset fit (blendshapes needed on top of DNA):");
            Pca(faces, residualDeltas, nv, bf, normalized, sb);

            Expressions(faces, pairs, baseIndex, sb);
            Texture(faces, pairs, baseIndex, sb);
            return coords;
        }

        static Pair MatchPair(Face a, Face b, Vector3[] pa, Vector3[] pb)
        {
            int[] uvMap = NearestUvSameSide(a, b, out float[] uvDist);
            float shared = uvDist.Count(d => d < UvMatchDistance * UvMatchDistance) / (float)uvDist.Length;
            bool byUv = shared >= UvLayoutShared;
            int[] map = byUv ? uvMap : Nearest(pa, pb, (x, y) => (x - y).sqrMagnitude, out _);
            float residual = 0;
            for (int i = 0; i < map.Length; i++) residual += (pb[map[i]] - pa[i]).magnitude;
            return new Pair { map = map, uvShared = shared, residual = residual / map.Length, byUv = byUv };
        }

        // Face UVs are mirrored (both halves share texels), so a vertex only matches vertices on its own side (x sign, raw space).
        static int[] NearestUvSameSide(Face a, Face b, out float[] best)
        {
            const float mid = 0.002f;
            var map = new int[a.pos.Length];
            best = new float[a.pos.Length];
            for (int i = 0; i < a.pos.Length; i++)
            {
                float side = Mathf.Abs(a.pos[i].x) < mid ? 0f : Mathf.Sign(a.pos[i].x);
                float bd = float.MaxValue; int bi = 0;
                for (int j = 0; j < b.pos.Length; j++)
                {
                    if (side != 0f && b.pos[j].x * side < -mid) continue;
                    float d = (a.uv[i] - b.uv[j]).sqrMagnitude;
                    if (d < bd) { bd = d; bi = j; }
                }
                map[i] = bi; best[i] = bd;
            }
            return map;
        }

        static int[] Nearest<T>(T[] a, T[] b, Func<T, T, float> dist2, out float[] best)
        {
            var map = new int[a.Length];
            best = new float[a.Length];
            for (int i = 0; i < a.Length; i++)
            {
                float bd = float.MaxValue; int bi = 0;
                for (int j = 0; j < b.Length; j++)
                {
                    float d = dist2(a[i], b[j]);
                    if (d < bd) { bd = d; bi = j; }
                }
                map[i] = bi; best[i] = bd;
            }
            return map;
        }

        // Least squares b = s * a + t on one axis.
        static void FitAxis(Vector3[] a, Vector3[] b, int axis, out float s, out float t)
        {
            double ma = a.Average(v => v[axis]), mb = b.Average(v => v[axis]);
            double cov = 0, var = 0;
            for (int i = 0; i < a.Length; i++) { cov += (a[i][axis] - ma) * (b[i][axis] - mb); var += (a[i][axis] - ma) * (a[i][axis] - ma); }
            s = var > 1e-12 ? (float)(cov / var) : 1f;
            t = (float)(mb - s * ma);
        }

        // PCA over the faces' difference vectors via the small Gram matrix (faces x faces).
        static double[,] Pca(List<Face> faces, double[][] data, int nv, Face bf, bool normalized, StringBuilder sb, bool shape = true)
        {
            int n = data.Length, dim = data[0].Length;
            var mean = new double[dim];
            foreach (var d in data) for (int k = 0; k < dim; k++) mean[k] += d[k] / n;
            var centred = data.Select(d => d.Select((x, k) => x - mean[k]).ToArray()).ToArray();
            var gram = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = i; j < n; j++)
                {
                    double s = 0;
                    for (int k = 0; k < dim; k++) s += centred[i][k] * centred[j][k];
                    gram[i, j] = gram[j, i] = s;
                }
            Jacobi(gram, n, out double[] eval, out double[,] evec);
            var order = Enumerable.Range(0, n).OrderByDescending(i => eval[i]).ToArray();
            double total = Math.Max(eval.Where(e => e > 0).Sum(), 1e-20);
            var coords = new double[n, n];
            double cumulative = 0;
            int needed = -1;
            float unit = normalized ? 100f : 1000f;
            string u = normalized ? "%" : "mm";
            for (int c = 0; c < n; c++)
            {
                int k = order[c];
                if (eval[k] <= total * 1e-6) break;
                cumulative += eval[k] / total;
                if (needed < 0 && cumulative >= 0.95) needed = c + 1;
                double sd = Math.Sqrt(eval[k]);
                for (int i = 0; i < n; i++) coords[i, c] = evec[i, k] * sd;
                string extra = "";
                if (shape)
                {
                    // Component direction in vertex space: where on the face it moves most.
                    var comp = new double[dim];
                    for (int i = 0; i < n; i++) for (int x = 0; x < dim; x++) comp[x] += evec[i, k] * centred[i][x] / sd;
                    var mags = Enumerable.Range(0, nv).Select(v => Math.Sqrt(comp[v * 3] * comp[v * 3] + comp[v * 3 + 1] * comp[v * 3 + 1] + comp[v * 3 + 2] * comp[v * 3 + 2])).ToArray();
                    var top = Enumerable.Range(0, nv).OrderByDescending(v => mags[v]).Take(Math.Max(1, nv / 10)).ToList();
                    Vector3 where = Vector3.zero;
                    foreach (int v in top) where += normalized ? bf.posNorm[v] : bf.pos[v] - bf.center;
                    where /= top.Count;
                    extra = $" max move {mags.Max() * sd * unit:0.0}{u} near {Region(where, normalized ? Vector3.one : bf.size)}";
                }
                sb.AppendLine($"  PC{c + 1}: {eval[k] / total * 100,5:0.0}% (cum {cumulative * 100,5:0.0}%){extra}  coords: " +
                    string.Join(" ", faces.Select((f, i) => $"{f.name}={coords[i, c]:+0.000;-0.000}")));
            }
            sb.AppendLine($"  -> {(needed > 0 ? needed : n - 1)} component(s) cover 95%");
            return coords;
        }

        static string Region(Vector3 p, Vector3 size)
        {
            float x = p.x / Mathf.Max(size.x, 1e-6f), y = p.y / Mathf.Max(size.y, 1e-6f), z = p.z / Mathf.Max(size.z, 1e-6f);
            string v = y > 0.15f ? "upper" : y < -0.15f ? "lower" : "middle";
            string h = Mathf.Abs(x) < 0.12f ? "centre" : "sides";
            string d = z > 0.1f ? "front" : z < -0.1f ? "back" : "mid-depth";
            return $"{v}/{h}/{d}";
        }

        static void Expressions(List<Face> faces, Pair[,] pairs, int baseIndex, StringBuilder sb)
        {
            Face bf = faces[baseIndex];
            var common = bf.shapes.Keys.Where(k => faces.All(f => f.shapes.ContainsKey(k))).OrderBy(k => k).ToList();
            var missing = faces.SelectMany(f => f.shapes.Keys).Distinct().Except(common).ToList();
            sb.AppendLine().AppendLine($"Expressions: {common.Count} shared" + (missing.Count > 0 ? ", not on every face: " + string.Join(", ", missing) : ""));
            sb.AppendLine("  corrective size = |face's expression - base's expression| / |base's expression| (on base vertices)");
            var perFace = new double[faces.Count];
            foreach (string name in common)
            {
                Vector3[] baseDelta = bf.shapes[name];
                double baseNorm = Math.Sqrt(baseDelta.Sum(d => (double)d.sqrMagnitude));
                var parts = new List<string>();
                for (int j = 0; j < faces.Count; j++)
                {
                    if (j == baseIndex) continue;
                    var other = faces[j].shapes[name];
                    int[] map = pairs[baseIndex, j].map;
                    // Raw deltas in the face's own scale; the base scale is close enough for a size estimate.
                    double diff = 0;
                    for (int v = 0; v < map.Length; v++) diff += (other[map[v]] - baseDelta[v]).sqrMagnitude;
                    double rel = baseNorm > 1e-9 ? Math.Sqrt(diff) / baseNorm : 0;
                    perFace[j] += rel / common.Count;
                    parts.Add($"{faces[j].name}={rel * 100:0}%");
                }
                sb.AppendLine($"  {name,-24} base {baseNorm * 1000:0.0}mm  " + string.Join(" ", parts));
            }
            sb.AppendLine("  average corrective: " + string.Join(" ", faces.Select((f, j) => j == baseIndex ? null : $"{f.name}={perFace[j] * 100:0}%").Where(s => s != null)));
        }

        static void Texture(List<Face> faces, Pair[,] pairs, int baseIndex, StringBuilder sb)
        {
            int n = faces.Count;
            bool sharedLayout = Enumerable.Range(0, n).All(i => Enumerable.Range(0, n).All(j => i == j || pairs[i, j].byUv));
            sb.AppendLine().AppendLine("Texture: " + (sharedLayout
                ? "all faces share a UV layout -> PCA over the face-UV image (pixels inside every face's islands)"
                : "UV layouts differ -> PCA over texture colours sampled at corresponding vertices"));
            double[][] data;
            if (sharedLayout)
            {
                var common = Enumerable.Range(0, TexSize * TexSize).Where(i => faces.All(f => f.imageMask[i])).ToArray();
                sb.AppendLine($"  {common.Length} shared texels of {TexSize}x{TexSize}");
                data = faces.Select(f => common.SelectMany(i => new double[] { f.image[i].r, f.image[i].g, f.image[i].b }).ToArray()).ToArray();
            }
            else
            {
                Face bf = faces[baseIndex];
                data = faces.Select((f, j) =>
                {
                    int[] map = j == baseIndex ? Enumerable.Range(0, bf.pos.Length).ToArray() : pairs[baseIndex, j].map;
                    return map.SelectMany(v => new double[] { f.vertexColor[v].r, f.vertexColor[v].g, f.vertexColor[v].b }).ToArray();
                }).ToArray();
            }
            if (data[0].Length == 0) { sb.AppendLine("  nothing to compare"); return; }
            sb.AppendLine("  mean colour: " + string.Join(" ", faces.Select((f, i) =>
                $"{f.name}=#{ColorUtility.ToHtmlStringRGB(new Color((float)Enumerable.Range(0, data[i].Length / 3).Average(k => data[i][k * 3]), (float)Enumerable.Range(0, data[i].Length / 3).Average(k => data[i][k * 3 + 1]), (float)Enumerable.Range(0, data[i].Length / 3).Average(k => data[i][k * 3 + 2])))}")));
            Pca(faces, data, 0, faces[baseIndex], false, sb, shape: false);
        }

        static void GroupSeparation(List<Face> faces, double[,] coords, StringBuilder sb)
        {
            if (coords == null) return;
            var races = faces.Select(f => f.race).Distinct().ToList();
            sb.AppendLine().AppendLine("Group separation (can female and male share one face set?):");
            for (int c = 0; c < Math.Min(3, faces.Count); c++)
            {
                var means = races.Select(r => faces.Select((f, i) => (f, i)).Where(x => x.f.race == r).Average(x => coords[x.i, c])).ToList();
                double between = races.Sum(r => faces.Count(f => f.race == r) * Math.Pow(means[races.IndexOf(r)], 2));
                double totalVar = Enumerable.Range(0, faces.Count).Sum(i => coords[i, c] * coords[i, c]);
                var signs = races.Select(r =>
                {
                    var vals = faces.Select((f, i) => (f, i)).Where(x => x.f.race == r).Select(x => coords[x.i, c]).ToList();
                    return vals.All(v => v > 0) ? 1 : vals.All(v => v < 0) ? -1 : 0;
                }).ToList();
                bool separates = signs.All(s => s != 0) && signs.Distinct().Count() == signs.Count;
                sb.AppendLine($"  PC{c + 1}: {(totalVar > 0 ? between / totalVar * 100 : 0):0}% of it is between groups; " +
                    (separates ? "splits the groups cleanly (a 'gender' parameter candidate)" : "mixes the groups") +
                    "  group means: " + string.Join(" ", races.Select((r, k) => $"{r}={means[k]:+0.000;-0.000}")));
            }
        }

        // Eigen decomposition of a small symmetric matrix (cyclic Jacobi).
        internal static void Jacobi(double[,] a0, int n, out double[] eval, out double[,] evec)
        {
            var a = (double[,])a0.Clone();
            evec = new double[n, n];
            for (int i = 0; i < n; i++) evec[i, i] = 1;
            for (int sweep = 0; sweep < 100; sweep++)
            {
                double off = 0;
                for (int p = 0; p < n; p++) for (int q = p + 1; q < n; q++) off += a[p, q] * a[p, q];
                if (off < 1e-30) break;
                for (int p = 0; p < n; p++)
                    for (int q = p + 1; q < n; q++)
                    {
                        if (Math.Abs(a[p, q]) < 1e-300) continue;
                        double theta = (a[q, q] - a[p, p]) / (2 * a[p, q]);
                        double t = Math.Sign(theta) / (Math.Abs(theta) + Math.Sqrt(theta * theta + 1));
                        if (theta == 0) t = 1;
                        double c = 1 / Math.Sqrt(t * t + 1), s = t * c;
                        for (int k = 0; k < n; k++)
                        {
                            double akp = a[k, p], akq = a[k, q];
                            a[k, p] = c * akp - s * akq; a[k, q] = s * akp + c * akq;
                        }
                        for (int k = 0; k < n; k++)
                        {
                            double apk = a[p, k], aqk = a[q, k];
                            a[p, k] = c * apk - s * aqk; a[q, k] = s * apk + c * aqk;
                        }
                        for (int k = 0; k < n; k++)
                        {
                            double vkp = evec[k, p], vkq = evec[k, q];
                            evec[k, p] = c * vkp - s * vkq; evec[k, q] = s * vkp + c * vkq;
                        }
                    }
            }
            eval = new double[n];
            for (int i = 0; i < n; i++) eval[i] = a[i, i];
        }
    }
}
