using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    public static class MeshTopologyProfiler
    {
        [Serializable]
        public class MeshProfileReport
        {
            public string fbxPath;
            public string meshName;
            public int totalVertices;
            public int totalTriangles;
            public int submeshCount;
            public List<IslandInfo> islands = new List<IslandInfo>();
            public List<MaterialSeamLoopInfo> materialSeams = new List<MaterialSeamLoopInfo>();
        }

        [Serializable]
        public class IslandInfo
        {
            public int islandId;
            public int submeshIndex;
            public string materialName;
            public int triangleCount;
            public int vertexCount;
            public float[] boundsMin = new float[3];
            public float[] boundsMax = new float[3];
            public float[] center = new float[3];
            public float[] size = new float[3];
            public string suggestedCategory;
            public List<BoneInfluence> topBones = new List<BoneInfluence>();
        }

        [Serializable]
        public class BoneInfluence
        {
            public string boneName;
            public float percentage;
        }

        [Serializable]
        public class MaterialSeamLoopInfo
        {
            public int loopId;
            public int edgeCount;
            public float[] center = new float[3];
            public string submeshA;
            public string submeshB;
        }

        private struct IntVector3 : IEquatable<IntVector3>
        {
            public int x, y, z;
            public IntVector3(int x, int y, int z) { this.x = x; this.y = y; this.z = z; }
            public bool Equals(IntVector3 other) => x == other.x && y == other.y && z == other.z;
            public override bool Equals(object obj) => obj is IntVector3 other && Equals(other);
            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = 17;
                    hash = hash * 31 + x;
                    hash = hash * 31 + y;
                    hash = hash * 31 + z;
                    return hash;
                }
            }
        }

        private class UnionFind
        {
            private readonly int[] parent;
            public UnionFind(int count)
            {
                parent = new int[count];
                for (int i = 0; i < count; i++) parent[i] = i;
            }
            public int Find(int i)
            {
                if (parent[i] == i) return i;
                return parent[i] = Find(parent[i]);
            }
            public void Union(int i, int j)
            {
                int rootI = Find(i);
                int rootJ = Find(j);
                if (rootI != rootJ) parent[rootI] = rootJ;
            }
        }

        private struct CanonicalEdge : IEquatable<CanonicalEdge>
        {
            public int a, b;
            public CanonicalEdge(int p1, int p2)
            {
                if (p1 < p2) { a = p1; b = p2; }
                else { a = p2; b = p1; }
            }
            public bool Equals(CanonicalEdge other) => a == other.a && b == other.b;
            public override bool Equals(object obj) => obj is CanonicalEdge o && Equals(o);
            public override int GetHashCode() => unchecked(a * 397 ^ b);
        }

        public static MeshProfileReport Profile(string fbxPath, string targetMeshName = "_body", float tolerance = 0.0005f)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (go == null)
            {
                throw new ArgumentException($"Could not load GameObject asset at: {fbxPath}");
            }

            SkinnedMeshRenderer targetSmr = null;
            var smrs = go.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (var smr in smrs)
            {
                if (smr.sharedMesh != null && (smr.sharedMesh.name.Equals(targetMeshName, StringComparison.OrdinalIgnoreCase) ||
                                               smr.name.Equals(targetMeshName, StringComparison.OrdinalIgnoreCase)))
                {
                    targetSmr = smr;
                    break;
                }
            }

            if (targetSmr == null && smrs.Length > 0)
            {
                targetSmr = smrs[0]; // Fallback to first available SkinnedMeshRenderer
            }

            if (targetSmr == null || targetSmr.sharedMesh == null)
            {
                throw new InvalidOperationException($"No SkinnedMeshRenderer with mesh '{targetMeshName}' found in {fbxPath}.");
            }

            Mesh mesh = targetSmr.sharedMesh;
            Vector3[] vertices = mesh.vertices;
            BoneWeight[] boneWeights = mesh.boneWeights;
            Transform[] bones = targetSmr.bones;
            Material[] materials = targetSmr.sharedMaterials;
            int submeshCount = mesh.subMeshCount;

            // 1. Spatial hashing to map coincident vertices (weld UV/normal seams for topology check)
            int vertexCount = vertices.Length;
            int[] canonicalVertexMap = new int[vertexCount];
            var spatialGrid = new Dictionary<IntVector3, List<int>>();
            float tolSq = tolerance * tolerance;

            for (int i = 0; i < vertexCount; i++)
            {
                Vector3 p = vertices[i];
                var cell = new IntVector3(
                    Mathf.FloorToInt(p.x / tolerance),
                    Mathf.FloorToInt(p.y / tolerance),
                    Mathf.FloorToInt(p.z / tolerance)
                );

                int matchedIndex = -1;
                for (int dx = -1; dx <= 1 && matchedIndex == -1; dx++)
                {
                    for (int dy = -1; dy <= 1 && matchedIndex == -1; dy++)
                    {
                        for (int dz = -1; dz <= 1 && matchedIndex == -1; dz++)
                        {
                            var neighborCell = new IntVector3(cell.x + dx, cell.y + dy, cell.z + dz);
                            if (spatialGrid.TryGetValue(neighborCell, out var cellVertices))
                            {
                                for (int k = 0; k < cellVertices.Count; k++)
                                {
                                    int otherIdx = cellVertices[k];
                                    if ((vertices[otherIdx] - p).sqrMagnitude <= tolSq)
                                    {
                                        matchedIndex = canonicalVertexMap[otherIdx];
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }

                if (matchedIndex == -1)
                {
                    matchedIndex = i;
                    if (!spatialGrid.TryGetValue(cell, out var list))
                    {
                        list = new List<int>();
                        spatialGrid[cell] = list;
                    }
                    list.Add(i);
                }

                canonicalVertexMap[i] = matchedIndex;
            }

            // 2. Identify Dual-Graph Islands per submesh and find Material Seams
            var edgeToTriangles = new Dictionary<CanonicalEdge, List<(int submesh, int triIndex)>>();
            int totalTriCount = 0;

            for (int s = 0; s < submeshCount; s++)
            {
                int[] triangles = mesh.GetTriangles(s);
                int triCount = triangles.Length / 3;
                totalTriCount += triCount;

                for (int t = 0; t < triCount; t++)
                {
                    int v0 = canonicalVertexMap[triangles[t * 3 + 0]];
                    int v1 = canonicalVertexMap[triangles[t * 3 + 1]];
                    int v2 = canonicalVertexMap[triangles[t * 3 + 2]];

                    var e0 = new CanonicalEdge(v0, v1);
                    var e1 = new CanonicalEdge(v1, v2);
                    var e2 = new CanonicalEdge(v2, v0);

                    RegisterEdge(edgeToTriangles, e0, s, t);
                    RegisterEdge(edgeToTriangles, e1, s, t);
                    RegisterEdge(edgeToTriangles, e2, s, t);
                }
            }

            // Union triangles in the same submesh sharing an edge
            var submeshUF = new List<UnionFind>();
            var submeshTriCounts = new List<int>();
            for (int s = 0; s < submeshCount; s++)
            {
                int count = mesh.GetTriangles(s).Length / 3;
                submeshUF.Add(new UnionFind(count));
                submeshTriCounts.Add(count);
            }

            var materialSeamEdges = new List<(CanonicalEdge edge, int submeshA, int submeshB)>();

            foreach (var kvp in edgeToTriangles)
            {
                var triList = kvp.Value;
                for (int i = 0; i < triList.Count; i++)
                {
                    for (int j = i + 1; j < triList.Count; j++)
                    {
                        var tA = triList[i];
                        var tB = triList[j];
                        if (tA.submesh == tB.submesh)
                        {
                            submeshUF[tA.submesh].Union(tA.triIndex, tB.triIndex);
                        }
                        else
                        {
                            materialSeamEdges.Add((kvp.Key, tA.submesh, tB.submesh));
                        }
                    }
                }
            }

            // 3. Collect Islands
            var report = new MeshProfileReport
            {
                fbxPath = fbxPath,
                meshName = mesh.name,
                totalVertices = vertexCount,
                totalTriangles = totalTriCount,
                submeshCount = submeshCount
            };

            int nextIslandId = 0;
            for (int s = 0; s < submeshCount; s++)
            {
                int[] triangles = mesh.GetTriangles(s);
                int triCount = triangles.Length / 3;
                var uf = submeshUF[s];
                string matName = s < materials.Length && materials[s] != null ? materials[s].name : $"Submesh_{s}";

                // Group triangles by island root
                var islandGroups = new Dictionary<int, List<int>>();
                for (int t = 0; t < triCount; t++)
                {
                    int root = uf.Find(t);
                    if (!islandGroups.TryGetValue(root, out var list))
                    {
                        list = new List<int>();
                        islandGroups[root] = list;
                    }
                    list.Add(t);
                }

                // Analyze each island
                foreach (var group in islandGroups.Values.OrderByDescending(g => g.Count))
                {
                    var islandVertIndices = new HashSet<int>();
                    var islandTriCount = group.Count;
                    foreach (int t in group)
                    {
                        islandVertIndices.Add(triangles[t * 3 + 0]);
                        islandVertIndices.Add(triangles[t * 3 + 1]);
                        islandVertIndices.Add(triangles[t * 3 + 2]);
                    }

                    // Bounds
                    Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
                    Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
                    var boneWeightAccumulator = new Dictionary<int, float>();

                    foreach (int vIdx in islandVertIndices)
                    {
                        Vector3 pos = vertices[vIdx];
                        min = Vector3.Min(min, pos);
                        max = Vector3.Max(max, pos);

                        if (boneWeights != null && boneWeights.Length > vIdx)
                        {
                            BoneWeight bw = boneWeights[vIdx];
                            AddWeight(boneWeightAccumulator, bw.boneIndex0, bw.weight0);
                            AddWeight(boneWeightAccumulator, bw.boneIndex1, bw.weight1);
                            AddWeight(boneWeightAccumulator, bw.boneIndex2, bw.weight2);
                            AddWeight(boneWeightAccumulator, bw.boneIndex3, bw.weight3);
                        }
                    }

                    Vector3 center = (min + max) * 0.5f;
                    Vector3 size = max - min;

                    // Top bones
                    float totalWeight = boneWeightAccumulator.Values.Sum();
                    var topBones = new List<BoneInfluence>();
                    if (totalWeight > 0.0001f)
                    {
                        foreach (var kvp in boneWeightAccumulator.OrderByDescending(k => k.Value).Take(3))
                        {
                            string bName = kvp.Key >= 0 && kvp.Key < bones.Length && bones[kvp.Key] != null
                                ? bones[kvp.Key].name
                                : $"Bone_{kvp.Key}";
                            topBones.Add(new BoneInfluence
                            {
                                boneName = bName,
                                percentage = Mathf.Round((kvp.Value / totalWeight) * 1000f) / 10f // e.g. 84.5%
                            });
                        }
                    }

                    string category = SuggestCategory(topBones, center, size, matName);

                    var islandInfo = new IslandInfo
                    {
                        islandId = nextIslandId++,
                        submeshIndex = s,
                        materialName = matName,
                        triangleCount = islandTriCount,
                        vertexCount = islandVertIndices.Count,
                        boundsMin = new float[] { Round(min.x), Round(min.y), Round(min.z) },
                        boundsMax = new float[] { Round(max.x), Round(max.y), Round(max.z) },
                        center = new float[] { Round(center.x), Round(center.y), Round(center.z) },
                        size = new float[] { Round(size.x), Round(size.y), Round(size.z) },
                        suggestedCategory = category,
                        topBones = topBones
                    };

                    report.islands.Add(islandInfo);
                }
            }

            // 4. Summarize Material Seams
            if (materialSeamEdges.Count > 0)
            {
                var seamPairs = materialSeamEdges.GroupBy(e => (Mathf.Min(e.submeshA, e.submeshB), Mathf.Max(e.submeshA, e.submeshB)));
                int loopId = 0;
                foreach (var pair in seamPairs)
                {
                    int subA = pair.Key.Item1;
                    int subB = pair.Key.Item2;
                    string nameA = subA < materials.Length && materials[subA] != null ? materials[subA].name : $"Sub_{subA}";
                    string nameB = subB < materials.Length && materials[subB] != null ? materials[subB].name : $"Sub_{subB}";

                    Vector3 center = Vector3.zero;
                    int count = 0;
                    foreach (var edge in pair)
                    {
                        center += vertices[edge.edge.a];
                        center += vertices[edge.edge.b];
                        count += 2;
                    }
                    if (count > 0) center /= count;

                    report.materialSeams.Add(new MaterialSeamLoopInfo
                    {
                        loopId = loopId++,
                        edgeCount = pair.Count(),
                        center = new float[] { Round(center.x), Round(center.y), Round(center.z) },
                        submeshA = nameA,
                        submeshB = nameB
                    });
                }
            }

            return report;
        }

        private static void RegisterEdge(Dictionary<CanonicalEdge, List<(int, int)>> dict, CanonicalEdge edge, int submesh, int triIndex)
        {
            if (!dict.TryGetValue(edge, out var list))
            {
                list = new List<(int, int)>();
                dict[edge] = list;
            }
            list.Add((submesh, triIndex));
        }

        private static void AddWeight(Dictionary<int, float> dict, int boneIdx, float weight)
        {
            if (weight <= 0.001f || boneIdx < 0) return;
            if (!dict.TryGetValue(boneIdx, out float current)) current = 0f;
            dict[boneIdx] = current + weight;
        }

        private static float Round(float val) => Mathf.Round(val * 1000f) / 1000f;

        private static string SuggestCategory(List<BoneInfluence> topBones, Vector3 center, Vector3 size, string matName)
        {
            string allBoneNames = string.Join(" ", topBones.Select(b => b.boneName.ToLowerInvariant()));

            if (allBoneNames.Contains("foot") || allBoneNames.Contains("toe"))
                return "Footwear";
            if (allBoneNames.Contains("hand") || allBoneNames.Contains("finger") || allBoneNames.Contains("thumb"))
                return "Hands";
            if (allBoneNames.Contains("head") || allBoneNames.Contains("eye") || allBoneNames.Contains("neck") || allBoneNames.Contains("face"))
                return "Head";
            if (allBoneNames.Contains("leg") || allBoneNames.Contains("knee") || allBoneNames.Contains("calf") || allBoneNames.Contains("thigh"))
            {
                if (center.y < 0.45f) return "LowerLegs_Socks";
                return "Legs_Bottom";
            }
            if (allBoneNames.Contains("arm") || allBoneNames.Contains("elbow") || allBoneNames.Contains("shoulder") || allBoneNames.Contains("wrist"))
                return "Arms_Sleeves";
            if (allBoneNames.Contains("spine") || allBoneNames.Contains("chest") || allBoneNames.Contains("hips"))
            {
                if (matName.ToLowerInvariant().Contains("skin")) return "Torso_Base_Skin";
                if (center.y < 0.75f) return "Waist_Skirt";
                return "Torso_Shirt";
            }

            return "Accessory_Or_Decal";
        }
    }
}
