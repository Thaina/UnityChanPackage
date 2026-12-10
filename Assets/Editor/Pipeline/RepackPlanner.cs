using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Dry run of the repack: base body = union of visible skin, per-model hide masks, cloth islands, other meshes and textures.
    // Writes nothing. Used to check the decomposition before any UMA asset is created.
    public static class RepackPlanner
    {
        [Serializable]
        public class ModelPlan
        {
            public string name;
            public int bodyTris;
            public int skinTris;
            public int mixedTris;
            public int clothTris;
            public int clothIslands;
            public string clothIslandSizes;
            public int contributedToBase;
            public int baseVisibleTris;
            public int baseHiddenTris;
            public float ownSkinArea;
            public float visibleBaseArea;
            public float areaRatio;
            public float vertexCoveragePercent;
            public string bodyMaterials;
            public string otherMeshes;
        }

        [Serializable]
        public class Plan
        {
            public string baseModel;
            public float radius;
            public int baseOwnTris;
            public int unionTris;
            public int unionVerts;
            public List<string> contributors = new List<string>();
            public List<ModelPlan> models = new List<ModelPlan>();
            public List<string> notes = new List<string>();
        }

        private struct Tri
        {
            public BodySkinUnion.SkinResult src;
            public int t;
        }

        private static string F(float v) => v.ToString("F4", CultureInfo.InvariantCulture);

        private static float Area(BodySkinUnion.SkinResult r, int t)
        {
            Vector3 a = r.points[r.triangles[t * 3]], b = r.points[r.triangles[t * 3 + 1]], c = r.points[r.triangles[t * 3 + 2]];
            return Vector3.Cross(b - a, c - a).magnitude * 0.5f;
        }

        private static int SkinCount(BodySkinUnion.SkinResult r, int t)
        {
            int n = 0;
            for (int k = 0; k < 3; k++) if (r.skin[r.triangles[t * 3 + k]]) n++;
            return n;
        }

        private static bool Near(Vector3 p, List<Vector3> set, float r2)
        {
            for (int i = 0; i < set.Count; i++)
                if ((p - set[i]).sqrMagnitude <= r2) return true;
            return false;
        }

        private static string Describe(Material m)
        {
            if (m == null) return "null";
            var tex = new List<string>();
            foreach (string p in m.GetTexturePropertyNames())
            {
                Texture t = m.GetTexture(p);
                if (t != null) tex.Add(p + "=" + t.name);
            }
            return $"{m.name}[{m.shader.name}|{string.Join(",", tex)}]";
        }

        private static List<int> ClothIslands(BodySkinUnion.SkinResult r, List<int> triangles)
        {
            var parent = new Dictionary<long, long>();
            long Key(Vector3 p) => ((long)Mathf.RoundToInt(p.x * 1000f) * 73856093L) ^ ((long)Mathf.RoundToInt(p.y * 1000f) * 19349663L) ^ ((long)Mathf.RoundToInt(p.z * 1000f) * 83492791L);
            long Find(long k) { while (parent[k] != k) { parent[k] = parent[parent[k]]; k = parent[k]; } return k; }
            foreach (int t in triangles)
            {
                long k0 = Key(r.points[r.triangles[t * 3]]), k1 = Key(r.points[r.triangles[t * 3 + 1]]), k2 = Key(r.points[r.triangles[t * 3 + 2]]);
                foreach (long k in new[] { k0, k1, k2 }) if (!parent.ContainsKey(k)) parent[k] = k;
                parent[Find(k0)] = Find(k1);
                parent[Find(k1)] = Find(k2);
            }
            var sizes = new Dictionary<long, int>();
            foreach (int t in triangles)
            {
                long root = Find(Key(r.points[r.triangles[t * 3]]));
                sizes.TryGetValue(root, out int c);
                sizes[root] = c + 1;
            }
            return sizes.Values.OrderByDescending(x => x).ToList();
        }

        public static string Run(string baseName, float radius, string exclude)
        {
            float r2 = radius * radius;
            var plan = new Plan { baseModel = baseName, radius = radius };
            var excluded = new HashSet<string>((exclude ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()), StringComparer.OrdinalIgnoreCase);
            List<BodySkinUnion.SkinResult> all = BodySkinUnion.LoadAll(0.12f, excluded, plan.notes);
            if (all.Count == 0) return JsonUtility.ToJson(plan);

            BodySkinUnion.SkinResult baseR = all.FirstOrDefault(r => r.info.name == baseName) ?? all[0];
            plan.baseModel = baseR.info.name;

            var union = new List<Tri>();
            var unionPts = new List<Vector3>();
            for (int t = 0; t < baseR.triangles.Length / 3; t++)
            {
                if (SkinCount(baseR, t) != 3) continue;
                union.Add(new Tri { src = baseR, t = t });
                for (int k = 0; k < 3; k++) unionPts.Add(baseR.points[baseR.triangles[t * 3 + k]]);
            }
            plan.baseOwnTris = union.Count;

            var contributed = new Dictionary<BodySkinUnion.SkinResult, int>();
            foreach (BodySkinUnion.SkinResult r in all.Where(x => x != baseR).OrderBy(x => x.info.name))
            {
                List<Vector3> snapshot = new List<Vector3>(unionPts);
                var isNew = new bool[r.points.Length];
                for (int v = 0; v < r.points.Length; v++)
                    if (r.skin[v]) isNew[v] = !Near(r.points[v], snapshot, r2);
                int added = 0;
                for (int t = 0; t < r.triangles.Length / 3; t++)
                {
                    if (SkinCount(r, t) != 3) continue;
                    bool any = isNew[r.triangles[t * 3]] || isNew[r.triangles[t * 3 + 1]] || isNew[r.triangles[t * 3 + 2]];
                    if (!any) continue;
                    union.Add(new Tri { src = r, t = t });
                    for (int k = 0; k < 3; k++) unionPts.Add(r.points[r.triangles[t * 3 + k]]);
                    added++;
                }
                contributed[r] = added;
                if (added > 0) plan.contributors.Add($"{r.info.name}:{added}");
            }
            plan.unionTris = union.Count;
            plan.unionVerts = unionPts.Count;

            foreach (BodySkinUnion.SkinResult r in all.OrderBy(x => x.info.name))
            {
                var mp = new ModelPlan { name = r.info.name, bodyTris = r.triangles.Length / 3 };
                var cloth = new List<int>();
                var skinTris = new List<int>();
                for (int t = 0; t < mp.bodyTris; t++)
                {
                    int s = SkinCount(r, t);
                    if (s == 3) { mp.skinTris++; skinTris.Add(t); }
                    else if (s == 0) { mp.clothTris++; cloth.Add(t); }
                    else { mp.mixedTris++; cloth.Add(t); }
                }
                List<int> sizes = ClothIslands(r, cloth);
                mp.clothIslands = sizes.Count;
                mp.clothIslandSizes = string.Join(",", sizes.Take(10)) + (sizes.Count > 10 ? ",..." : "");
                mp.contributedToBase = contributed.TryGetValue(r, out int cb) ? cb : (r == baseR ? plan.baseOwnTris : 0);

                var ownSkinPts = new List<Vector3>();
                for (int v = 0; v < r.points.Length; v++) if (r.skin[v]) ownSkinPts.Add(r.points[v]);

                var visibleVerts = new List<Vector3>();
                foreach (Tri u in union)
                {
                    bool visible = true;
                    for (int k = 0; k < 3 && visible; k++)
                        if (!Near(u.src.points[u.src.triangles[u.t * 3 + k]], ownSkinPts, r2)) visible = false;
                    if (visible)
                    {
                        mp.baseVisibleTris++;
                        mp.visibleBaseArea += Area(u.src, u.t);
                        for (int k = 0; k < 3; k++) visibleVerts.Add(u.src.points[u.src.triangles[u.t * 3 + k]]);
                    }
                }
                mp.baseHiddenTris = union.Count - mp.baseVisibleTris;
                foreach (int t in skinTris) mp.ownSkinArea += Area(r, t);
                mp.areaRatio = mp.ownSkinArea > 0f ? mp.visibleBaseArea / mp.ownSkinArea : 0f;

                int covered = 0;
                foreach (Vector3 p in ownSkinPts) if (Near(p, visibleVerts, r2)) covered++;
                mp.vertexCoveragePercent = ownSkinPts.Count > 0 ? 100f * covered / ownSkinPts.Count : 0f;

                var matMap = BodyShapeComparer.BuildMaterialMap();
                Material[] mats = matMap.TryGetValue(BodyShapeComparer.MeshKey(r.mesh), out Material[] bodyPrefabMats) ? bodyPrefabMats : r.body.sharedMaterials;
                mp.bodyMaterials = string.Join(" | ", mats.Select(Describe));

                var others = new List<string>();
                GameObject root = r.body.transform.root.gameObject;
                foreach (SkinnedMeshRenderer smr in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    if (smr == r.body || smr.sharedMesh == null) continue;
                    Material[] m = matMap.TryGetValue(BodyShapeComparer.MeshKey(smr.sharedMesh), out Material[] pm) ? pm : smr.sharedMaterials;
                    others.Add($"{smr.name}({smr.sharedMesh.vertexCount}v) {string.Join("+", m.Select(Describe))}");
                }
                mp.otherMeshes = string.Join(" || ", others);
                plan.models.Add(mp);
            }

            return JsonUtility.ToJson(plan);
        }
    }
}
