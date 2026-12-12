using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Isolates the exposed skin of each model's body mesh and unions it onto a chosen base model.
    // Read-only analysis: nothing is extrapolated and no assets are written.
    public static class BodySkinUnion
    {
        [Serializable]
        public class ModelSkin
        {
            public string name;
            public string skinSource;
            public string learnedColor;
            public int handSamples;
            public int bodyVerts;
            public int skinVerts;
            public string skinByRegion;
            public float textureAgreementPercent = -1f;
            public int newVsBase;
            public int addedToUnion;
        }

        [Serializable]
        public class Band
        {
            public string range;
            public int baseSkin;
            public int unionSkin;
        }

        [Serializable]
        public class Report
        {
            public string baseModel;
            public float colorTolerance;
            public float matchRadius;
            public int upAxis;
            public string unionByRegion;
            public List<ModelSkin> models = new List<ModelSkin>();
            public List<Band> bands = new List<Band>();
            public List<string> notes = new List<string>();
        }

        internal class SkinResult
        {
            public ModelSkin info = new ModelSkin();
            public Vector3[] points;
            public string[] region;
            public bool[] skin;
            public Mesh mesh;
            public SkinnedMeshRenderer body;
            public Matrix4x4 toRoot;
            public Vector3[] normals;
            public Vector2[] uvs;
            public BoneWeight[] weights;
            public Transform[] bones;
            public int[] triangles;
        }

        internal static List<SkinResult> LoadAll(float tolerance, HashSet<string> excluded, List<string> notes)
        {
            var materialMap = BodyShapeComparer.BuildMaterialMap();
            var list = new List<SkinResult>();
            foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { "Assets/UnityChan" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string name = Path.GetFileNameWithoutExtension(path);
                if (name.Contains("motion") || name.Contains("Target") || path.Contains("Animations")) continue;
                if (excluded.Contains(name)) { notes.Add($"{name}: excluded"); continue; }
                SkinResult r = Analyze(path, name, materialMap, tolerance);
                if (r == null) notes.Add($"{name}: no body mesh, skipped");
                else list.Add(r);
            }
            return list;
        }

        private static string F(float v) => v.ToString("F3", CultureInfo.InvariantCulture);

        private static Texture2D ReadableCopy(Texture2D src)
        {
            RenderTexture rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(src, rt);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = rt;
            var copy = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
            copy.Apply();
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(rt);
            copy.wrapMode = TextureWrapMode.Repeat;
            return copy;
        }

        private static int Quantize(float v) => Mathf.Clamp((int)(v * 16f), 0, 15);

        // The most common colour among the hand vertices, which are known to be skin.
        private static bool LearnSkin(List<Color> samples, out Color learned)
        {
            learned = Color.white;
            if (samples.Count < 20) return false;
            var bins = new Dictionary<int, List<Color>>();
            foreach (Color c in samples)
            {
                int key = (Quantize(c.r) << 8) | (Quantize(c.g) << 4) | Quantize(c.b);
                if (!bins.TryGetValue(key, out var list)) { list = new List<Color>(); bins[key] = list; }
                list.Add(c);
            }
            List<Color> best = bins.Values.OrderByDescending(l => l.Count).First();
            float r = 0f, g = 0f, b = 0f;
            foreach (Color c in best) { r += c.r; g += c.g; b += c.b; }
            learned = new Color(r / best.Count, g / best.Count, b / best.Count, 1f);
            return true;
        }

        private static float ColorDistance(Color a, Color b)
        {
            return new Vector3(a.r - b.r, a.g - b.g, a.b - b.b).magnitude;
        }

        internal static SkinResult Analyze(string path, string name, Dictionary<string, Material[]> materialMap, float tolerance)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go == null) return null;

            SkinnedMeshRenderer body = go.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                .Where(s => s.sharedMesh != null && s.name.ToLowerInvariant().Contains("body"))
                .OrderByDescending(s => s.sharedMesh.vertexCount)
                .FirstOrDefault();
            if (body == null) return null;

            Mesh mesh = body.sharedMesh;
            Material[] mats = body.sharedMaterials;
            if (materialMap.TryGetValue(BodyShapeComparer.MeshKey(mesh), out Material[] prefabMats)) mats = prefabMats;

            Vector3[] verts = mesh.vertices;
            Vector2[] uvs = mesh.uv;
            BoneWeight[] weights = mesh.boneWeights;
            Transform[] bones = body.bones;
            int n = verts.Length;

            var sub = new int[n];
            for (int i = 0; i < n; i++) sub[i] = -1;
            for (int s = 0; s < mesh.subMeshCount; s++)
                foreach (int idx in mesh.GetTriangles(s))
                    if (sub[idx] < 0) sub[idx] = s;

            bool hasTruth = false;
            var skinMaterial = new bool[mesh.subMeshCount];
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                skinMaterial[s] = s < mats.Length && mats[s] != null && mats[s].name.ToLowerInvariant().Contains("skin");
                hasTruth |= skinMaterial[s];
            }

            var copies = new Dictionary<Texture, Texture2D>();
            var textureBySub = new Texture2D[mesh.subMeshCount];
            for (int s = 0; s < mesh.subMeshCount && s < mats.Length; s++)
            {
                Material m = mats[s];
                if (m == null) continue;
                Texture t = null;
                if (m.HasProperty("_MainTex")) t = m.GetTexture("_MainTex");
                if (t == null && m.HasProperty("_BaseMap")) t = m.GetTexture("_BaseMap");
                var src = t as Texture2D;
                if (src == null) continue;
                if (!copies.TryGetValue(src, out Texture2D copy)) { copy = ReadableCopy(src); copies[src] = copy; }
                textureBySub[s] = copy;
            }

            var colors = new Color[n];
            var hasColor = new bool[n];
            if (uvs != null && uvs.Length == n)
            {
                for (int v = 0; v < n; v++)
                {
                    int s = sub[v];
                    if (s < 0 || textureBySub[s] == null) continue;
                    colors[v] = textureBySub[s].GetPixelBilinear(uvs[v].x, uvs[v].y);
                    hasColor[v] = true;
                }
            }

            var region = new string[n];
            for (int v = 0; v < n; v++)
            {
                region[v] = "other";
                if (weights == null || weights.Length <= v) continue;
                BoneWeight w = weights[v];
                int bi = w.boneIndex0;
                float best = w.weight0;
                if (w.weight1 > best) { best = w.weight1; bi = w.boneIndex1; }
                if (w.weight2 > best) { best = w.weight2; bi = w.boneIndex2; }
                if (w.weight3 > best) { bi = w.boneIndex3; }
                if (bi >= 0 && bi < bones.Length && bones[bi] != null) region[v] = BodyShapeComparer.RegionOf(bones[bi].name);
            }

            var handColors = new List<Color>();
            for (int v = 0; v < n; v++)
                if (hasColor[v] && region[v] == "hand") handColors.Add(colors[v]);
            bool learnedOk = LearnSkin(handColors, out Color learned);

            var textureSkin = new bool[n];
            if (learnedOk)
                for (int v = 0; v < n; v++)
                    if (hasColor[v]) textureSkin[v] = ColorDistance(colors[v], learned) <= tolerance;
            if (learnedOk)
            {
                IslandMajority(mesh.triangles, n, textureSkin);
                // Toon skin is painted lit and shaded: the palette is every colour on the hand's skin islands.
                var palette = Enumerable.Range(0, n).Where(v => hasColor[v] && textureSkin[v] && region[v] == "hand").Select(v => colors[v]).ToList();
                if (palette.Count > 0)
                {
                    for (int v = 0; v < n; v++)
                        textureSkin[v] = hasColor[v] && palette.Any(p => ColorDistance(colors[v], p) <= tolerance);
                    IslandMajority(mesh.triangles, n, textureSkin);
                }
            }

            var result = new SkinResult { region = region };
            result.info.name = name;
            result.info.bodyVerts = n;
            result.info.handSamples = handColors.Count;
            result.info.learnedColor = learnedOk ? "#" + ColorUtility.ToHtmlStringRGB(learned) : "none";

            // A vertex of any skin-material triangle is skin (SD Unity-chan's skin_mat shares its border vertices with the cloth).
            var truth = new bool[n];
            if (hasTruth)
                for (int s = 0; s < mesh.subMeshCount; s++)
                    if (skinMaterial[s]) foreach (int idx in mesh.GetTriangles(s)) truth[idx] = true;

            if (hasTruth && learnedOk)
            {
                int same = 0, total = 0;
                for (int v = 0; v < n; v++)
                {
                    if (!hasColor[v]) continue;
                    total++;
                    if (textureSkin[v] == truth[v]) same++;
                }
                if (total > 0) result.info.textureAgreementPercent = 100f * same / total;
            }

            result.skin = hasTruth ? truth : textureSkin;
            result.info.skinSource = hasTruth ? "material" : (learnedOk ? "texture" : "none");
            result.info.skinVerts = result.skin.Count(x => x);
            result.info.skinByRegion = string.Join(" ", Enumerable.Range(0, n)
                .Where(v => result.skin[v]).GroupBy(v => region[v]).OrderBy(g => g.Key).Select(g => $"{g.Key}:{g.Count()}"));

            Matrix4x4 toRoot = go.transform.worldToLocalMatrix * body.transform.localToWorldMatrix;
            result.points = new Vector3[n];
            for (int v = 0; v < n; v++) result.points[v] = toRoot.MultiplyPoint3x4(verts[v]);
            result.mesh = mesh;
            result.body = body;
            result.toRoot = toRoot;
            result.normals = mesh.normals;
            result.uvs = uvs;
            result.weights = weights;
            result.bones = bones;
            result.triangles = mesh.triangles;

            foreach (Texture2D c in copies.Values) UnityEngine.Object.DestroyImmediate(c);
            return result;
        }

        // Skin is a painted texture island, shading included: every UV island (triangles connected by shared vertices,
        // which Unity splits at UV seams) whose vertices are mostly skin coloured becomes skin as a whole, any other loses it.
        private static void IslandMajority(int[] tris, int n, bool[] skin)
        {
            var parent = new int[n];
            for (int i = 0; i < n; i++) parent[i] = i;
            int Find(int x) { while (parent[x] != x) { parent[x] = parent[parent[x]]; x = parent[x]; } return x; }
            for (int t = 0; t < tris.Length; t += 3)
            {
                int a = Find(tris[t]);
                for (int k = 1; k < 3; k++) { int b = Find(tris[t + k]); if (a != b) parent[b] = a; }
            }
            var count = new Dictionary<int, int>(); var skinCount = new Dictionary<int, int>();
            for (int v = 0; v < n; v++)
            {
                int r = Find(v);
                count.TryGetValue(r, out int c); count[r] = c + 1;
                if (skin[v]) { skinCount.TryGetValue(r, out int s); skinCount[r] = s + 1; }
            }
            for (int v = 0; v < n; v++)
            {
                int r = Find(v);
                skinCount.TryGetValue(r, out int s);
                skin[v] = s * 2 > count[r];
            }
        }

        private static bool NearAny(Vector3 p, List<Vector3> set, float r2)
        {
            for (int i = 0; i < set.Count; i++)
                if ((p - set[i]).sqrMagnitude <= r2) return true;
            return false;
        }

        public static string Run(string baseName, float tolerance, float radius, string exclude, float bandSize, int axisOverride = 1)
        {
            float r2 = radius * radius;
            var excluded = new HashSet<string>((exclude ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()), StringComparer.OrdinalIgnoreCase);
            var materialMap = BodyShapeComparer.BuildMaterialMap();
            var report = new Report { baseModel = baseName, colorTolerance = tolerance, matchRadius = radius };

            var results = new List<SkinResult>();
            foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { "Assets/UnityChan" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string name = Path.GetFileNameWithoutExtension(path);
                if (name.Contains("motion") || name.Contains("Target") || path.Contains("Animations")) continue;
                if (excluded.Contains(name)) { report.notes.Add($"{name}: excluded"); continue; }
                SkinResult r = Analyze(path, name, materialMap, tolerance);
                if (r == null) report.notes.Add($"{name}: no body mesh, skipped");
                else results.Add(r);
            }
            if (results.Count == 0) return JsonUtility.ToJson(report);

            SkinResult baseResult = results.FirstOrDefault(r => r.info.name == baseName);
            if (baseResult == null)
            {
                baseResult = results[0];
                report.notes.Add($"base '{baseName}' not found, using '{baseResult.info.name}'");
                report.baseModel = baseResult.info.name;
            }

            var basePts = new List<Vector3>();
            var baseReg = new List<string>();
            for (int v = 0; v < baseResult.points.Length; v++)
            {
                if (!baseResult.skin[v]) continue;
                basePts.Add(baseResult.points[v]);
                baseReg.Add(baseResult.region[v]);
            }
            var unionPts = new List<Vector3>(basePts);
            var unionReg = new List<string>(baseReg);

            foreach (SkinResult r in results.OrderBy(x => x.info.name))
            {
                if (r != baseResult)
                {
                    for (int v = 0; v < r.points.Length; v++)
                    {
                        if (!r.skin[v]) continue;
                        Vector3 p = r.points[v];
                        if (!NearAny(p, basePts, r2)) r.info.newVsBase++;
                        if (!NearAny(p, unionPts, r2))
                        {
                            unionPts.Add(p);
                            unionReg.Add(r.region[v]);
                            r.info.addedToUnion++;
                        }
                    }
                }
                report.models.Add(r.info);
            }

            Vector3 min = basePts.Count > 0 ? basePts[0] : Vector3.zero, max = min;
            foreach (Vector3 p in unionPts) { min = Vector3.Min(min, p); max = Vector3.Max(max, p); }
            Vector3 ext = max - min;
            int axis = axisOverride >= 0 ? axisOverride : (ext.x >= ext.y && ext.x >= ext.z ? 0 : (ext.y >= ext.z ? 1 : 2));
            report.upAxis = axis;
            report.notes.Add($"axis 0/1/2 = x/y/z in model root space, bands run along axis {axis}" + (axisOverride >= 0 ? " (set by argument)" : " (largest extent, unreliable: arm span can exceed height)") + $". skin extent=({F(ext.x)},{F(ext.y)},{F(ext.z)})");

            float lo = min[axis], hi = max[axis];
            bandSize = Mathf.Max(0.005f, bandSize);
            int bands = Mathf.Max(1, Mathf.CeilToInt((hi - lo) / bandSize));
            var baseCount = new int[bands];
            var unionCount = new int[bands];
            foreach (Vector3 p in basePts) baseCount[Mathf.Min((int)((p[axis] - lo) / bandSize), bands - 1)]++;
            foreach (Vector3 p in unionPts) unionCount[Mathf.Min((int)((p[axis] - lo) / bandSize), bands - 1)]++;
            for (int b = 0; b < bands; b++)
                report.bands.Add(new Band { range = $"{F(lo + b * bandSize)}..{F(lo + (b + 1) * bandSize)}", baseSkin = baseCount[b], unionSkin = unionCount[b] });

            var baseByRegion = baseReg.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
            var unionByRegion = unionReg.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
            report.unionByRegion = string.Join(" ", unionByRegion.Keys.OrderBy(k => k).Select(k =>
                $"{k}:{(baseByRegion.TryGetValue(k, out int bc) ? bc : 0)}->{unionByRegion[k]}"));

            return JsonUtility.ToJson(report);
        }
    }
}
