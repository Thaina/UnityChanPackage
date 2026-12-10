using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Compares the skin geometry and rig of every SD model so we can tell which bodies are really the same shape.
    public static class BodyShapeComparer
    {
        [Serializable]
        public class ModelInfo
        {
            public string name;
            public string bodyMesh;
            public string skinSource;
            public int skinVerts;
            public string regions;
            public int bonesMatched;
            public string boneMaxDev;
        }

        [Serializable]
        public class Report
        {
            public string unit = "milli-units (1 unit = 1000)";
            public string reference;
            public float thresholdMilli;
            public float radius;
            public string matrixCell = "shapeDistance/overlapPercent, '-' = fewer than 50 matched vertices";
            public List<ModelInfo> models = new List<ModelInfo>();
            public List<string> matrix = new List<string>();
            public List<string> families = new List<string>();
            public List<string> vsReference = new List<string>();
            public List<string> notes = new List<string>();
        }

        private class Sample
        {
            public string name;
            public string bodyMesh;
            public string skinSource;
            public string materialNames;
            public Vector3[] points;
            public string[] regionOf;
            public Dictionary<string, Vector3> bones = new Dictionary<string, Vector3>();
        }

        private static string F(float v) => v.ToString("F1", CultureInfo.InvariantCulture);

        internal static string MeshKey(Mesh m) => AssetDatabase.GetAssetPath(m) + "|" + m.name;

        internal static string RegionOf(string bone)
        {
            string n = bone.ToLowerInvariant();
            if (n.Contains("hand") || n.Contains("finger") || n.Contains("thumb")) return "hand";
            if (n.Contains("foot") || n.Contains("toe")) return "foot";
            if (n.Contains("leg") || n.Contains("knee") || n.Contains("thigh") || n.Contains("calf")) return "leg";
            if (n.Contains("arm") || n.Contains("shoulder") || n.Contains("elbow")) return "arm";
            if (n.Contains("neck") || n.Contains("head")) return "neck";
            if (n.Contains("spine") || n.Contains("hips") || n.Contains("chest") || n.Contains("pelvis")) return "torso";
            return "other";
        }

        // Material names live on the prefabs (the FBX importer is set to import no materials).
        internal static Dictionary<string, Material[]> BuildMaterialMap()
        {
            var map = new Dictionary<string, Material[]>();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/UnityChan" }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab == null) continue;
                foreach (var smr in prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    if (smr.sharedMesh == null) continue;
                    string key = MeshKey(smr.sharedMesh);
                    if (!map.ContainsKey(key)) map[key] = smr.sharedMaterials;
                }
            }
            return map;
        }

        private static Sample Load(string path, string name, Dictionary<string, Material[]> materialMap)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go == null) return null;

            var body = go.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                .Where(s => s.sharedMesh != null && s.name.ToLowerInvariant().Contains("body"))
                .OrderByDescending(s => s.sharedMesh.vertexCount)
                .FirstOrDefault();
            if (body == null) return null;

            Mesh mesh = body.sharedMesh;
            Material[] mats = body.sharedMaterials;
            string source = "fbx";
            if (materialMap.TryGetValue(MeshKey(mesh), out var prefabMats))
            {
                mats = prefabMats;
                source = "prefab";
            }

            var skinSubmeshes = new List<int>();
            for (int i = 0; i < mesh.subMeshCount && i < mats.Length; i++)
            {
                if (mats[i] != null && mats[i].name.ToLowerInvariant().Contains("skin")) skinSubmeshes.Add(i);
            }
            if (skinSubmeshes.Count == 0)
            {
                source += "-noSkinMaterial";
                skinSubmeshes.AddRange(Enumerable.Range(0, mesh.subMeshCount));
            }

            var used = new HashSet<int>();
            foreach (int sub in skinSubmeshes)
                foreach (int idx in mesh.GetTriangles(sub)) used.Add(idx);

            Matrix4x4 toRoot = go.transform.worldToLocalMatrix * body.transform.localToWorldMatrix;
            Vector3[] vertices = mesh.vertices;
            BoneWeight[] weights = mesh.boneWeights;
            Transform[] bones = body.bones;

            var order = used.OrderBy(i => i).ToArray();
            var sample = new Sample
            {
                name = name,
                bodyMesh = mesh.name,
                skinSource = source,
                materialNames = string.Join(",", mats.Select((m, i) => $"{i}={(m != null ? m.name : "null")}")),
                points = new Vector3[order.Length],
                regionOf = new string[order.Length]
            };

            for (int k = 0; k < order.Length; k++)
            {
                int v = order[k];
                sample.points[k] = toRoot.MultiplyPoint3x4(vertices[v]);

                string region = "other";
                if (weights != null && weights.Length > v)
                {
                    BoneWeight w = weights[v];
                    int bi = w.boneIndex0;
                    float best = w.weight0;
                    if (w.weight1 > best) { best = w.weight1; bi = w.boneIndex1; }
                    if (w.weight2 > best) { best = w.weight2; bi = w.boneIndex2; }
                    if (w.weight3 > best) { bi = w.boneIndex3; }
                    if (bi >= 0 && bi < bones.Length && bones[bi] != null) region = RegionOf(bones[bi].name);
                }
                sample.regionOf[k] = region;
            }

            foreach (var b in bones)
            {
                if (b == null || sample.bones.ContainsKey(b.name)) continue;
                sample.bones[b.name] = go.transform.InverseTransformPoint(b.position);
            }
            return sample;
        }

        // Nearest-neighbour distances from a to b, counting only points that have a match within r2.
        private static int Directed(Vector3[] a, Vector3[] b, float r2, ref float sum)
        {
            int matched = 0;
            for (int i = 0; i < a.Length; i++)
            {
                float best = float.MaxValue;
                Vector3 p = a[i];
                for (int j = 0; j < b.Length; j++)
                {
                    float d = (p - b[j]).sqrMagnitude;
                    if (d < best) best = d;
                }
                if (best <= r2)
                {
                    matched++;
                    sum += Mathf.Sqrt(best);
                }
            }
            return matched;
        }

        public static string Run(string reference, float thresholdMilli, float radius)
        {
            float r2 = radius * radius;
            var materialMap = BuildMaterialMap();
            var samples = new List<Sample>();
            var report = new Report { thresholdMilli = thresholdMilli, radius = radius };

            foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { "Assets/UnityChan" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string name = Path.GetFileNameWithoutExtension(path);
                if (name.Contains("motion") || name.Contains("Target") || path.Contains("Animations")) continue;
                var s = Load(path, name, materialMap);
                if (s == null) report.notes.Add($"{name}: no body mesh found, skipped");
                else samples.Add(s);
            }
            if (samples.Count == 0) return JsonUtility.ToJson(report);

            Sample refSample = samples.FirstOrDefault(s => s.name == reference) ?? samples[0];
            report.reference = refSample.name;

            foreach (var s in samples)
            {
                var info = new ModelInfo
                {
                    name = s.name,
                    bodyMesh = s.bodyMesh,
                    skinSource = s.skinSource,
                    skinVerts = s.points.Length,
                    regions = string.Join(" ", s.regionOf.GroupBy(r => r).OrderBy(g => g.Key).Select(g => $"{g.Key}:{g.Count()}"))
                };

                float maxDev = 0f;
                string maxName = "-";
                foreach (var kv in s.bones)
                {
                    if (!refSample.bones.TryGetValue(kv.Key, out Vector3 rp)) continue;
                    info.bonesMatched++;
                    float dev = (kv.Value - rp).magnitude;
                    if (dev > maxDev) { maxDev = dev; maxName = kv.Key; }
                }
                info.boneMaxDev = $"{F(maxDev * 1000f)} ({maxName})";
                report.models.Add(info);

                if (s.skinSource.Contains("noSkinMaterial"))
                    report.notes.Add($"{s.name}: no material named *skin* found, compared the whole body mesh including clothes. materials: {s.materialNames}");
            }

            int n = samples.Count;
            var shape = new float[n, n];
            var comparable = new bool[n, n];
            var overlap = new float[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = i; j < n; j++)
                {
                    float sum = 0f;
                    int m = Directed(samples[i].points, samples[j].points, r2, ref sum);
                    if (i != j) m += Directed(samples[j].points, samples[i].points, r2, ref sum);
                    else m *= 2;
                    int total = samples[i].points.Length + samples[j].points.Length;
                    bool ok = m >= 50;
                    float d = m > 0 ? sum / (i == j ? m / 2 : m) : 0f;
                    if (i == j) d = 0f;
                    shape[i, j] = shape[j, i] = d;
                    comparable[i, j] = comparable[j, i] = ok;
                    overlap[i, j] = overlap[j, i] = total > 0 ? (float)m / total : 0f;
                }
            }

            for (int i = 0; i < n; i++)
            {
                var cells = new List<string>();
                for (int j = 0; j < n; j++)
                {
                    cells.Add(comparable[i, j] ? $"{F(shape[i, j] * 1000f)}/{Mathf.RoundToInt(overlap[i, j] * 100f)}" : "-");
                }
                report.matrix.Add($"{i} {samples[i].name}: {string.Join(" ", cells)}");
            }

            // Families: models linked when comparable and within the threshold.
            int[] parent = Enumerable.Range(0, n).ToArray();
            int Find(int x) { while (parent[x] != x) { parent[x] = parent[parent[x]]; x = parent[x]; } return x; }
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                    if (comparable[i, j] && shape[i, j] * 1000f <= thresholdMilli)
                        parent[Find(i)] = Find(j);

            foreach (var group in Enumerable.Range(0, n).GroupBy(Find))
            {
                var ids = group.ToList();
                float worst = 0f;
                foreach (int a in ids)
                    foreach (int b in ids)
                        if (a < b && comparable[a, b]) worst = Mathf.Max(worst, shape[a, b]);
                report.families.Add($"[{string.Join(", ", ids.Select(i => samples[i].name))}] worstInternal={F(worst * 1000f)}");
            }

            // Per-region distance of each model's skin to the reference skin.
            foreach (var s in samples)
            {
                if (s == refSample) continue;
                var stats = new Dictionary<string, (int n, int matched, float sum, float max)>();
                for (int k = 0; k < s.points.Length; k++)
                {
                    float best = float.MaxValue;
                    foreach (var q in refSample.points)
                    {
                        float d = (s.points[k] - q).sqrMagnitude;
                        if (d < best) best = d;
                    }
                    string r = s.regionOf[k];
                    stats.TryGetValue(r, out var st);
                    st.n++;
                    if (best <= r2)
                    {
                        float dist = Mathf.Sqrt(best);
                        st.matched++;
                        st.sum += dist;
                        st.max = Mathf.Max(st.max, dist);
                    }
                    stats[r] = st;
                }
                var parts = stats.OrderBy(kv => kv.Key).Select(kv =>
                    $"{kv.Key} n={kv.Value.n} matched={kv.Value.matched} mean={F(kv.Value.matched > 0 ? kv.Value.sum / kv.Value.matched * 1000f : 0f)} max={F(kv.Value.max * 1000f)}");
                report.vsReference.Add($"{s.name}: {string.Join("; ", parts)}");
            }

            return JsonUtility.ToJson(report);
        }
    }
}
