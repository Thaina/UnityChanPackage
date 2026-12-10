using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UMA;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    public static class MeshExtractor
    {
        [Serializable]
        public class ExtractionItem
        {
            public string slotName;
            public string category;
            public int[] islandIds;
        }

        [Serializable]
        public class ExtractionRecipe
        {
            public string fbxPath;
            public string meshName = "_body";
            public string outputFolder = "Assets/UMA_Content/ExtractedSlots";
            public List<ExtractionItem> extractions = new List<ExtractionItem>();
        }

        [Serializable]
        public class ExtractionResult
        {
            public bool success;
            public string message;
            public List<ExtractedSlotSummary> slots = new List<ExtractedSlotSummary>();
        }

        [Serializable]
        public class ExtractedSlotSummary
        {
            public string slotName;
            public string category;
            public string meshAssetPath;
            public string slotAssetPath;
            public int vertexCount;
            public int triangleCount;
        }

        public static ExtractionResult Extract(ExtractionRecipe recipe)
        {
            var result = new ExtractionResult();

            if (string.IsNullOrEmpty(recipe.fbxPath))
            {
                result.success = false;
                result.message = "fbxPath is required.";
                return result;
            }

            if (!Directory.Exists(recipe.outputFolder))
            {
                Directory.CreateDirectory(recipe.outputFolder);
                AssetDatabase.Refresh();
            }

            var go = AssetDatabase.LoadAssetAtPath<GameObject>(recipe.fbxPath);
            if (go == null)
            {
                result.success = false;
                result.message = $"Could not load FBX at: {recipe.fbxPath}";
                return result;
            }

            SkinnedMeshRenderer srcSmr = null;
            var smrs = go.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (var smr in smrs)
            {
                if (smr.sharedMesh != null && (smr.sharedMesh.name.Equals(recipe.meshName, StringComparison.OrdinalIgnoreCase) ||
                                               smr.name.Equals(recipe.meshName, StringComparison.OrdinalIgnoreCase)))
                {
                    srcSmr = smr;
                    break;
                }
            }

            if (srcSmr == null && smrs.Length > 0)
            {
                srcSmr = smrs[0];
            }

            if (srcSmr == null || srcSmr.sharedMesh == null)
            {
                result.success = false;
                result.message = $"Target SkinnedMeshRenderer '{recipe.meshName}' not found in {recipe.fbxPath}";
                return result;
            }

            // Run topology profiling to obtain exact island triangle groupings
            var profile = MeshTopologyProfiler.Profile(recipe.fbxPath, srcSmr.sharedMesh.name);
            Mesh srcMesh = srcSmr.sharedMesh;
            Vector3[] srcVertices = srcMesh.vertices;
            Vector3[] srcNormals = srcMesh.normals;
            Vector4[] srcTangents = srcMesh.tangents;
            Vector2[] srcUv = srcMesh.uv;
            Vector2[] srcUv2 = srcMesh.uv2;
            BoneWeight[] srcBoneWeights = srcMesh.boneWeights;
            Matrix4x4[] srcBindposes = srcMesh.bindposes;

            // Map each island ID to its corresponding triangles and submesh
            // Note: Profile() groups triangles per submesh and iterates them deterministically.
            // Let's build a map from islandId -> list of global triangle triples (v0, v1, v2)
            var islandTriangles = CollectIslandTriangles(srcMesh, 0.0005f);

            // Create temporary rig holder in scene
            var tempRoot = new GameObject("__Temp_Extraction_Root__");
            var tempSmrGo = new GameObject("__Temp_Extractor_SMR__");
            tempSmrGo.transform.SetParent(tempRoot.transform, false);
            var tempSmr = tempSmrGo.AddComponent<SkinnedMeshRenderer>();
            tempSmr.bones = srcSmr.bones;
            tempSmr.rootBone = srcSmr.rootBone;

            string rootBoneName = srcSmr.rootBone != null ? srcSmr.rootBone.name : (srcSmr.bones.Length > 0 && srcSmr.bones[0] != null ? srcSmr.bones[0].name : "Hips");

            try
            {
                foreach (var item in recipe.extractions)
                {
                    if (item.islandIds == null || item.islandIds.Length == 0) continue;

                    var combinedTriangles = new List<int>();
                    var uniqueOldVertices = new HashSet<int>();

                    foreach (int islandId in item.islandIds)
                    {
                        if (islandTriangles.TryGetValue(islandId, out var triList))
                        {
                            foreach (int vIdx in triList)
                            {
                                uniqueOldVertices.Add(vIdx);
                                combinedTriangles.Add(vIdx);
                            }
                        }
                    }

                    if (uniqueOldVertices.Count == 0) continue;

                    // Remap vertex indices to new sequential 0-based buffer
                    var oldToNewMap = new Dictionary<int, int>();
                    var newVertices = new List<Vector3>(uniqueOldVertices.Count);
                    var newNormals = srcNormals != null && srcNormals.Length > 0 ? new List<Vector3>(uniqueOldVertices.Count) : null;
                    var newTangents = srcTangents != null && srcTangents.Length > 0 ? new List<Vector4>(uniqueOldVertices.Count) : null;
                    var newUv = srcUv != null && srcUv.Length > 0 ? new List<Vector2>(uniqueOldVertices.Count) : null;
                    var newUv2 = srcUv2 != null && srcUv2.Length > 0 ? new List<Vector2>(uniqueOldVertices.Count) : null;
                    var newBoneWeights = srcBoneWeights != null && srcBoneWeights.Length > 0 ? new List<BoneWeight>(uniqueOldVertices.Count) : null;

                    int newIdx = 0;
                    foreach (int oldIdx in uniqueOldVertices.OrderBy(x => x))
                    {
                        oldToNewMap[oldIdx] = newIdx++;
                        newVertices.Add(srcVertices[oldIdx]);
                        if (newNormals != null && srcNormals.Length > oldIdx) newNormals.Add(srcNormals[oldIdx]);
                        if (newTangents != null && srcTangents.Length > oldIdx) newTangents.Add(srcTangents[oldIdx]);
                        if (newUv != null && srcUv.Length > oldIdx) newUv.Add(srcUv[oldIdx]);
                        if (newUv2 != null && srcUv2.Length > oldIdx) newUv2.Add(srcUv2[oldIdx]);
                        if (newBoneWeights != null && srcBoneWeights.Length > oldIdx) newBoneWeights.Add(srcBoneWeights[oldIdx]);
                    }

                    int[] newTriangles = new int[combinedTriangles.Count];
                    for (int i = 0; i < combinedTriangles.Count; i++)
                    {
                        newTriangles[i] = oldToNewMap[combinedTriangles[i]];
                    }

                    // Construct new Mesh
                    var extractedMesh = new Mesh
                    {
                        name = item.slotName + "_Mesh"
                    };
                    extractedMesh.SetVertices(newVertices);
                    if (newNormals != null) extractedMesh.SetNormals(newNormals);
                    if (newTangents != null) extractedMesh.SetTangents(newTangents);
                    if (newUv != null) extractedMesh.SetUVs(0, newUv);
                    if (newUv2 != null) extractedMesh.SetUVs(1, newUv2);
                    if (newBoneWeights != null) extractedMesh.boneWeights = newBoneWeights.ToArray();
                    if (srcBindposes != null) extractedMesh.bindposes = srcBindposes;
                    extractedMesh.SetTriangles(newTriangles, 0);
                    SlotSpace.ToRootSpace(extractedMesh, go.transform.worldToLocalMatrix * srcSmr.transform.localToWorldMatrix);

                    // Save Mesh Asset
                    string meshPath = Path.Combine(recipe.outputFolder, item.slotName + "_Mesh.asset").Replace("\\", "/");
                    AssetDatabase.CreateAsset(extractedMesh, meshPath);

                    // Update temporary SMR with new mesh
                    tempSmr.sharedMesh = extractedMesh;

                    // Create or load SlotDataAsset
                    string slotPath = Path.Combine(recipe.outputFolder, item.slotName + "_Slot.asset").Replace("\\", "/");
                    SlotDataAsset slot = AssetDatabase.LoadAssetAtPath<SlotDataAsset>(slotPath);
                    if (slot == null)
                    {
                        slot = ScriptableObject.CreateInstance<SlotDataAsset>();
                        AssetDatabase.CreateAsset(slot, slotPath);
                    }

                    slot.slotGroup = item.category ?? "General";
                    slot.PrepareForAssetPath(slotPath, item.slotName);
                    slot.UpdateMeshData(tempSmr, rootBoneName, false, 0, false, false);
                    EditorUtility.SetDirty(slot);

                    result.slots.Add(new ExtractedSlotSummary
                    {
                        slotName = item.slotName,
                        category = item.category,
                        meshAssetPath = meshPath,
                        slotAssetPath = slotPath,
                        vertexCount = newVertices.Count,
                        triangleCount = newTriangles.Length / 3
                    });
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                result.success = true;
                result.message = $"Successfully extracted {result.slots.Count} slots to {recipe.outputFolder}.";
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(tempRoot);
            }

            return result;
        }

        private static Dictionary<int, List<int>> CollectIslandTriangles(Mesh mesh, float tolerance)
        {
            int submeshCount = mesh.subMeshCount;
            Vector3[] vertices = mesh.vertices;
            int vertexCount = vertices.Length;

            // Spatial welding for UV seams
            int[] canonical = new int[vertexCount];
            var spatialGrid = new Dictionary<(int, int, int), List<int>>();
            float tolSq = tolerance * tolerance;

            for (int i = 0; i < vertexCount; i++)
            {
                Vector3 p = vertices[i];
                var cell = (Mathf.FloorToInt(p.x / tolerance), Mathf.FloorToInt(p.y / tolerance), Mathf.FloorToInt(p.z / tolerance));
                int matched = -1;

                for (int dx = -1; dx <= 1 && matched == -1; dx++)
                {
                    for (int dy = -1; dy <= 1 && matched == -1; dy++)
                    {
                        for (int dz = -1; dz <= 1 && matched == -1; dz++)
                        {
                            var neighbor = (cell.Item1 + dx, cell.Item2 + dy, cell.Item3 + dz);
                            if (spatialGrid.TryGetValue(neighbor, out var list))
                            {
                                for (int k = 0; k < list.Count; k++)
                                {
                                    if ((vertices[list[k]] - p).sqrMagnitude <= tolSq)
                                    {
                                        matched = canonical[list[k]];
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }

                if (matched == -1)
                {
                    matched = i;
                    if (!spatialGrid.TryGetValue(cell, out var l))
                    {
                        l = new List<int>();
                        spatialGrid[cell] = l;
                    }
                    l.Add(i);
                }
                canonical[i] = matched;
            }

            // Dual graph connectivity
            var islandMap = new Dictionary<int, List<int>>();
            int nextIslandId = 0;

            for (int s = 0; s < submeshCount; s++)
            {
                int[] triangles = mesh.GetTriangles(s);
                int triCount = triangles.Length / 3;

                int[] parent = new int[triCount];
                for (int i = 0; i < triCount; i++) parent[i] = i;
                int Find(int i) { if (parent[i] == i) return i; return parent[i] = Find(parent[i]); }
                void Union(int i, int j) { int rI = Find(i); int rJ = Find(j); if (rI != rJ) parent[rI] = rJ; }

                var edgeMap = new Dictionary<(int, int), int>();
                for (int t = 0; t < triCount; t++)
                {
                    int v0 = canonical[triangles[t * 3 + 0]];
                    int v1 = canonical[triangles[t * 3 + 1]];
                    int v2 = canonical[triangles[t * 3 + 2]];

                    void LinkEdge(int a, int b)
                    {
                        var e = a < b ? (a, b) : (b, a);
                        if (edgeMap.TryGetValue(e, out int otherTri)) Union(t, otherTri);
                        else edgeMap[e] = t;
                    }
                    LinkEdge(v0, v1);
                    LinkEdge(v1, v2);
                    LinkEdge(v2, v0);
                }

                var groups = new Dictionary<int, List<int>>();
                for (int t = 0; t < triCount; t++)
                {
                    int root = Find(t);
                    if (!groups.TryGetValue(root, out var list))
                    {
                        list = new List<int>();
                        groups[root] = list;
                    }
                    list.Add(t);
                }

                foreach (var g in groups.Values.OrderByDescending(x => x.Count))
                {
                    var allIndices = new List<int>(g.Count * 3);
                    foreach (int t in g)
                    {
                        allIndices.Add(triangles[t * 3 + 0]);
                        allIndices.Add(triangles[t * 3 + 1]);
                        allIndices.Add(triangles[t * 3 + 2]);
                    }
                    islandMap[nextIslandId++] = allIndices;
                }
            }

            return islandMap;
        }
    }
}
