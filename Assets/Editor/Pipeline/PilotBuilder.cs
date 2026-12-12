using System;
using System.Collections.Generic;
using System.Linq;
using UMA;
using UMA.CharacterSystem;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Pilot: Utc summer body -> UMA race, skin slots, one cloth slot, toon materials used as-is.
    public static class PilotBuilder
    {
        // Shared body settings come from CharacterCatalog.body.
        static CharacterCatalog.SharedBody Body => CharacterCatalog.Instance.body;
        public static string Folder => Body.folder;
        public static string FbxPath => Body.SourcePath;
        public static string RaceName => Body.race;
        public static string DressRecipeName => Body.dressRecipe;

        private class Part
        {
            public string name;
            public string materialKey;
            public List<int> triangles = new List<int>();
        }

        private static string Region(string boneName)
        {
            string n = boneName.ToLowerInvariant();
            if (n.Contains("hand") || n.Contains("arm") || n.Contains("shoulder") || n.Contains("elbow")) return "arms";
            if (n.Contains("leg") || n.Contains("knee") || n.Contains("foot") || n.Contains("toe")) return "legs";
            return "neck";
        }

        private static UMAMaterial MakeUmaMaterial(string name, Material source)
        {
            var um = ScriptableObject.CreateInstance<UMAMaterial>();
            um.name = name;
            um.material = source;
            um.materialType = UMAMaterial.MaterialType.UseExistingMaterial;
            um.channels = new UMAMaterial.MaterialChannel[0];
            return AssetUtil.Save(um, Folder, name + ".asset");
        }

        private static OverlayDataAsset MakeOverlay(string name, UMAMaterial um)
        {
            var o = ScriptableObject.CreateInstance<OverlayDataAsset>();
            o.name = name;
            o.material = um;
            o.materialName = um.name;
            o.textureList = new Texture[0];
            o.textureNames = new string[0];
            o.overlayBlend = new OverlayDataAsset.OverlayBlend[0];
            return AssetUtil.Save(o, Folder, name + ".asset");
        }

        // Temp copy of the model with Global/Position roots added above the rig. Source FBX is not touched.
        private static GameObject MakeRigCopy(out SkinnedMeshRenderer body)
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
            GameObject copy = UnityEngine.Object.Instantiate(src);
            copy.name = "PilotRigCopy";
            Transform reference = copy.transform.Find("Character1_Reference");
            var global = new GameObject("Global").transform;
            var position = new GameObject("Position").transform;
            global.SetParent(copy.transform, false);
            position.SetParent(global, false);
            reference.SetParent(position, true);
            body = copy.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(s => s.name.StartsWith("_body"));
            return copy;
        }

        // Sets the human bones and the frame above them to their stored (T-pose) local transform. Helper bones below a
        // human bone keep the FBX rest the mesh is bound to: a stored entry may come from another avatar's hierarchy
        // (Marie/Toko store Utc's J_L_knee, parented under LeftLeg there but under LeftUpLeg in their FBX).
        internal static void PoseRig(GameObject root, HumanDescription hd)
        {
            var human = new HashSet<string>(hd.human.Select(h => h.boneName));
            var map = root.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
            foreach (SkeletonBone sb in hd.skeleton)
            {
                if (!map.TryGetValue(sb.name, out Transform t) || t == root.transform) continue;
                if (!human.Contains(t.name) && HasHumanAncestor(t, human)) continue;
                t.localPosition = sb.position; t.localRotation = sb.rotation; t.localScale = sb.scale;
            }
        }

        static bool HasHumanAncestor(Transform t, HashSet<string> human)
        {
            for (Transform p = t.parent; p != null; p = p.parent) if (human.Contains(p.name)) return true;
            return false;
        }

        private static Mesh BuildMesh(Mesh src, List<int> tris, string name, Matrix4x4[] bindposes)
        {
            var map = new Dictionary<int, int>();
            var verts = new List<Vector3>();
            var norms = new List<Vector3>();
            var tans = new List<Vector4>();
            var uv = new List<Vector2>();
            var uv2 = new List<Vector2>();
            var bw = new List<BoneWeight>();
            Vector3[] sv = src.vertices; Vector3[] sn = src.normals; Vector4[] st = src.tangents;
            Vector2[] su = src.uv; Vector2[] su2 = src.uv2; BoneWeight[] sb = src.boneWeights;
            var idx = new int[tris.Count];
            for (int i = 0; i < tris.Count; i++)
            {
                int v = tris[i];
                if (!map.TryGetValue(v, out int n))
                {
                    n = verts.Count; map[v] = n;
                    verts.Add(sv[v]);
                    if (sn.Length > v) norms.Add(sn[v]);
                    if (st.Length > v) tans.Add(st[v]);
                    if (su.Length > v) uv.Add(su[v]);
                    if (su2.Length > v) uv2.Add(su2[v]);
                    bw.Add(sb[v]);
                }
                idx[i] = n;
            }
            var m = new Mesh { name = name };
            m.SetVertices(verts);
            if (norms.Count == verts.Count) m.SetNormals(norms);
            if (tans.Count == verts.Count) m.SetTangents(tans);
            if (uv.Count == verts.Count) m.SetUVs(0, uv);
            if (uv2.Count == verts.Count) m.SetUVs(1, uv2);
            m.boneWeights = bw.ToArray();
            m.bindposes = bindposes;
            m.SetTriangles(idx, 0);
            m.RecalculateBounds();
            return m;
        }

        public static string Build()
        {
            var log = new List<string>();
            AssetUtil.EnsureFolder(Folder);

            // Materials come from the prefab; the FBX imports none.
            Material skinMat = Body.skinMaterial;
            Material clothMat = Body.clothMaterial;
            if (skinMat == null || clothMat == null) return "ERROR: shared body skin / cloth material not set in " + CharacterCatalog.DefaultPath;

            UMAMaterial umaSkin = MakeUmaMaterial("UMAMat_" + skinMat.name, skinMat);
            UMAMaterial umaCloth = MakeUmaMaterial("UMAMat_" + clothMat.name, clothMat);
            OverlayDataAsset ovSkin = MakeOverlay("Overlay_" + skinMat.name, umaSkin);
            OverlayDataAsset ovCloth = MakeOverlay("Overlay_" + clothMat.name, umaCloth);

            GameObject rig = MakeRigCopy(out SkinnedMeshRenderer body);
            var parts = new Dictionary<string, Part>();
            try
            {
                var importerForBones = AssetImporter.GetAtPath(FbxPath) as ModelImporter;

                // UMA puts the skeleton in the race T-pose, but this FBX is skinned at a different rest pose (arms ~37 degrees apart).
                // Pose the rig to the T-pose, bake the mesh there and re-bind, so slots are T-pose meshes. Skinning is unchanged in any pose.
                PoseRig(rig, importerForBones.humanDescription);
                var bakedPose = new Mesh();
                body.BakeMesh(bakedPose, true);
                Mesh src = UnityEngine.Object.Instantiate(body.sharedMesh);
                src.vertices = bakedPose.vertices;
                src.normals = bakedPose.normals;
                src.tangents = bakedPose.tangents;
                UnityEngine.Object.DestroyImmediate(bakedPose);
                Transform[] bones = body.bones;

                // Human-mapped bones the body mesh does not skin to (toes, eyes) would be dropped as unused leaves,
                // which breaks UMA's Mecanim avatar. Keep them as unweighted extra bones.
                var boneList = new List<Transform>(bones);
                var bindList = new List<Matrix4x4>();
                var present = new HashSet<string>(bones.Where(b => b != null).Select(b => b.name));
                foreach (HumanBone hb in importerForBones.humanDescription.human)
                {
                    if (present.Contains(hb.boneName)) continue;
                    Transform extra = rig.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == hb.boneName);
                    if (extra == null) { log.Add("WARNING: human bone not in hierarchy: " + hb.boneName); continue; }
                    boneList.Add(extra);
                    present.Add(hb.boneName);
                    log.Add("extra bone kept: " + hb.boneName);
                }
                boneList.AddRange(ColliderHelperBones.Add(rig, SpringBoneStep.RaceSetupPath(Folder, RaceName), Body.sceneName, log));
                Transform[] allBones = boneList.ToArray();
                Matrix4x4[] allBinds = allBones.Select(b => b.worldToLocalMatrix * body.transform.localToWorldMatrix).ToArray();
                BoneWeight[] bw = src.boneWeights;
                Vector3[] v = src.vertices;

                // Submesh 0 and 1 are cloth (SB_Clothes); submesh 2 is skin (SB_Skin), split into connected islands.
                var cloth = new Part { name = DressRecipeName, materialKey = "cloth" };
                cloth.triangles.AddRange(src.GetTriangles(0));
                cloth.triangles.AddRange(src.GetTriangles(1));
                parts[cloth.name] = cloth;

                int[] skinTris = src.GetTriangles(2);
                var parent = new Dictionary<long, long>();
                Func<int, long> key = i => ((long)Mathf.RoundToInt(v[i].x * 2000f) * 73856093L) ^ ((long)Mathf.RoundToInt(v[i].y * 2000f) * 19349663L) ^ ((long)Mathf.RoundToInt(v[i].z * 2000f) * 83492791L);
                Func<long, long> find = null;
                find = k => { while (parent[k] != k) { parent[k] = parent[parent[k]]; k = parent[k]; } return k; };
                for (int t = 0; t < skinTris.Length / 3; t++)
                {
                    long a = key(skinTris[t * 3]), b = key(skinTris[t * 3 + 1]), c = key(skinTris[t * 3 + 2]);
                    foreach (long k in new[] { a, b, c }) if (!parent.ContainsKey(k)) parent[k] = k;
                    parent[find(a)] = find(b); parent[find(b)] = find(c);
                }
                var islands = new Dictionary<long, List<int>>();
                for (int t = 0; t < skinTris.Length / 3; t++)
                {
                    long root = find(key(skinTris[t * 3]));
                    if (!islands.TryGetValue(root, out var list)) { list = new List<int>(); islands[root] = list; }
                    list.AddRange(new[] { skinTris[t * 3], skinTris[t * 3 + 1], skinTris[t * 3 + 2] });
                }
                foreach (var island in islands.Values)
                {
                    var weight = new Dictionary<string, float>();
                    foreach (int vi in island)
                    {
                        BoneWeight w = bw[vi];
                        float[] ws = { w.weight0, w.weight1, w.weight2, w.weight3 };
                        int[] bi = { w.boneIndex0, w.boneIndex1, w.boneIndex2, w.boneIndex3 };
                        for (int k = 0; k < 4; k++)
                            if (ws[k] > 0f && bi[k] < bones.Length && bones[bi[k]] != null)
                            {
                                string r = Region(bones[bi[k]].name);
                                weight.TryGetValue(r, out float cur); weight[r] = cur + ws[k];
                            }
                    }
                    string region = weight.OrderByDescending(kv => kv.Value).First().Key;
                    string pname = "SD_Skin_" + region;
                    if (!parts.TryGetValue(pname, out Part part)) { part = new Part { name = pname, materialKey = "skin" }; parts[pname] = part; }
                    part.triangles.AddRange(island);
                }

                var slotAssets = new Dictionary<string, SlotDataAsset>();
                foreach (Part part in parts.Values.OrderBy(p => p.name))
                {
                    Mesh mesh = BuildMesh(src, part.triangles, part.name + "_Mesh", allBinds);
                    Transform global = rig.transform.Find("Global");
                    SlotSpace.ToRootSpace(mesh, global.worldToLocalMatrix * body.transform.localToWorldMatrix);
                    var tmp = new GameObject("tmp_" + part.name);
                    tmp.transform.SetParent(rig.transform, false);
                    var smr = tmp.AddComponent<SkinnedMeshRenderer>();
                    smr.sharedMesh = mesh;
                    smr.bones = allBones;
                    smr.rootBone = global;

                    var slot = ScriptableObject.CreateInstance<SlotDataAsset>();
                    slot.name = part.name + "_Slot";
                    string slotPath = Folder + "/" + part.name + "_Slot.asset";
                    if (AssetDatabase.LoadAssetAtPath<SlotDataAsset>(slotPath) != null) AssetDatabase.DeleteAsset(slotPath);
                    AssetDatabase.CreateAsset(slot, slotPath);
                    slot.PrepareForAssetPath(slotPath, part.name);
                    slot.slotGroup = part.materialKey == "skin" ? "BaseSkin" : "Outfit";
                    slot.UpdateMeshData(smr, "Global", false, 0, false, false);
                    EditorUtility.SetDirty(slot);
                    slotAssets[part.name] = slot;
                    log.Add($"slot {part.name}: tris={part.triangles.Count / 3} verts={mesh.vertexCount} material={(part.materialKey == "skin" ? skinMat.name : clothMat.name)}");
                    UnityEngine.Object.DestroyImmediate(tmp);
                    UnityEngine.Object.DestroyImmediate(mesh);
                }

                // Base race recipe = the skin slots.
                var baseRecipe = new UMAData.UMARecipe();
                baseRecipe.ClearDna();
                int index = 0;
                foreach (var kv in slotAssets.Where(k => k.Key.StartsWith("SD_Skin_")).OrderBy(k => k.Key))
                {
                    var sd = new SlotData(kv.Value);
                    sd.AddOverlay(new OverlayData(ovSkin));
                    baseRecipe.SetSlot(index++, sd);
                }
                var baseText = ScriptableObject.CreateInstance<UMATextRecipe>();
                baseText.name = RaceName + "_BaseRecipe";
                baseText.Save(baseRecipe);
                AssetUtil.Save(baseText, Folder, baseText.name + ".asset");

                var race = ScriptableObject.CreateInstance<RaceData>();
                race.name = RaceName;
                race._oldRaceName = RaceName;
                race.baseRaceRecipe = baseText;
                race.wardrobeSlots = new List<string> { "None", "Chest" };
                race.useNewDNA = false;
                // The rig already carries its own 270 degree rotation on Character1_Reference; UMA's Blender fix-up would apply it twice.
                race.FixupRotations = false;

                // T-pose from the FBX's humanoid description (same steps as UMA's own extractor).
                var importer = AssetImporter.GetAtPath(FbxPath) as ModelImporter;
                var tpose = ScriptableObject.CreateInstance<UmaTPose>();
                // Mirror the rig copy: insert Global and Position above Character1_Reference in the skeleton list.
                HumanDescription description = importer.humanDescription;
                var skeleton = new List<SkeletonBone>(description.skeleton);
                int refIndex = skeleton.FindIndex(s => s.name == "Character1_Reference");
                if (refIndex < 0) { log.Add("ERROR: Character1_Reference not in the humanoid skeleton"); return string.Join("\n", log); }
                skeleton.Insert(refIndex, new SkeletonBone { name = "Position", position = Vector3.zero, rotation = Quaternion.identity, scale = Vector3.one });
                skeleton.Insert(refIndex, new SkeletonBone { name = "Global", position = Vector3.zero, rotation = Quaternion.identity, scale = Vector3.one });
                description.skeleton = skeleton.ToArray();
                tpose.ReadFromHumanDescription(description);
                var fbxRoot = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
                var animator = fbxRoot != null ? fbxRoot.GetComponentInChildren<Animator>() : null;
                // No extracted human pose: the slots are now T-pose meshes, so the skeleton's T-pose is the correct rest state.
                tpose.name = RaceName + "_TPose";
                AssetUtil.Save(tpose, Folder, tpose.name + ".asset");
                race.TPose = tpose;
                race.umaTarget = RaceData.UMATarget.Humanoid;
                FaceStyleBuilder.AttachTo(race, RaceName);
                BodyStyleBuilder.AttachTo(race, RaceName);
                log.Add($"tpose: humanBones={description.human.Length} skeletonBones={description.skeleton.Length} (Global+Position inserted at {refIndex}) animator={(animator != null)}");
                AssetUtil.Save(race, Folder, RaceName + ".asset");

                // Wardrobe: the dress as one item in Chest.
                var wr = new UMAData.UMARecipe();
                wr.ClearDna();
                wr.SetRace(race);
                var dressSlot = new SlotData(slotAssets[DressRecipeName]);
                dressSlot.AddOverlay(new OverlayData(ovCloth));
                wr.SetSlot(0, dressSlot);
                var wardrobe = ScriptableObject.CreateInstance<UMAWardrobeRecipe>();
                wardrobe.name = DressRecipeName;
                wardrobe.recipeType = "Wardrobe";
                wardrobe.DisplayValue = DressRecipeName;
                wardrobe.wardrobeSlot = "Chest";
                wardrobe.compatibleRaces = new List<string> { RaceName };
                wardrobe.Save(wr);
                AssetUtil.Save(wardrobe, Folder, DressRecipeName + ".asset");

                AssetDatabase.SaveAssets();

                UMAAssetIndexer indexer = UMAAssetIndexer.Instance;
                foreach (var s in slotAssets.Values) indexer.EvilAddAsset(typeof(SlotDataAsset), s);
                indexer.EvilAddAsset(typeof(UMAMaterial), umaSkin);
                indexer.EvilAddAsset(typeof(UMAMaterial), umaCloth);
                indexer.EvilAddAsset(typeof(OverlayDataAsset), ovSkin);
                indexer.EvilAddAsset(typeof(OverlayDataAsset), ovCloth);
                indexer.EvilAddAsset(typeof(UMATextRecipe), baseText);
                indexer.EvilAddAsset(typeof(RaceData), race);
                indexer.EvilAddAsset(typeof(UMAWardrobeRecipe), wardrobe);
                indexer.ForceSave();
                AssetDatabase.SaveAssets();
                log.Add("indexed race, recipes, slots, overlays, materials");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(rig);
            }
            return string.Join("\n", log);
        }

        private static GameObject PosedOriginal()
        {
            GameObject original = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath));
            PoseRig(original, (AssetImporter.GetAtPath(FbxPath) as ModelImporter).humanDescription);
            return original;
        }

        private static Vector3[] BakeWorld(SkinnedMeshRenderer r, out int[][] tris, out int subCount)
        {
            var baked = new Mesh();
            r.BakeMesh(baked, true);
            Matrix4x4 m = r.transform.localToWorldMatrix;
            Vector3[] v = baked.vertices;
            for (int i = 0; i < v.Length; i++) v[i] = m.MultiplyPoint3x4(v[i]);
            subCount = baked.subMeshCount;
            tris = new int[subCount][];
            for (int s = 0; s < subCount; s++) tris[s] = baked.GetTriangles(s);
            UnityEngine.Object.DestroyImmediate(baked);
            return v;
        }

        private static Vector3[] BakeLocal(SkinnedMeshRenderer r)
        {
            var baked = new Mesh();
            r.BakeMesh(baked, true);
            Vector3[] v = baked.vertices;
            UnityEngine.Object.DestroyImmediate(baked);
            return v;
        }

        private static string Bounds(Vector3[] v)
        {
            Vector3 min = v[0], max = v[0];
            foreach (Vector3 p in v) { min = Vector3.Min(min, p); max = Vector3.Max(max, p); }
            Vector3 c = (min + max) * 0.5f, s = max - min;
            return $"center=({c.x:F3},{c.y:F3},{c.z:F3}) size=({s.x:F3},{s.y:F3},{s.z:F3})";
        }

        private static (float mean, float max) NearestStats(Vector3[] a, Vector3[] b)
        {
            float sum = 0f, max = 0f;
            foreach (Vector3 p in a)
            {
                float best = float.MaxValue;
                foreach (Vector3 q in b) { float d = (p - q).sqrMagnitude; if (d < best) best = d; }
                best = Mathf.Sqrt(best);
                sum += best; if (best > max) max = best;
            }
            return (sum / a.Length, max);
        }

        public static string Compare()
        {
            var log = new List<string>();
            RaceData race = AssetDatabase.LoadAssetAtPath<RaceData>(Folder + "/" + RaceName + ".asset");
            if (race == null) return "ERROR: race asset missing, run pilot_build first";
            GameObject go = null, original = null;
            DynamicCharacterAvatar avatar = null;
            try
            {
                go = new GameObject("PilotAvatar");
                avatar = go.AddComponent<DynamicCharacterAvatar>();
                avatar.editorTimeGeneration = true;
                avatar.activeRace.name = race.raceName;
                avatar.activeRace.data = race;
                avatar.SetSlot("Chest", DressRecipeName);
                avatar.GenerateNow();
                SkinnedMeshRenderer gen = avatar.umaData.GetRenderers()[0];

                original = PosedOriginal();
                SkinnedMeshRenderer orig = original.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(s => s.name.StartsWith("_body"));

                Vector3[] gv = BakeWorld(gen, out int[][] gt, out int gs);
                Vector3[] ov = BakeWorld(orig, out int[][] ot, out int os);
                log.Add($"generated: verts={gv.Length} subs={gs} tris/sub=[{string.Join(",", gt.Select(t => t.Length / 3))}] mats={string.Join("+", gen.sharedMaterials.Select(m => m.name))}");
                log.Add($"original : verts={ov.Length} subs={os} tris/sub=[{string.Join(",", ot.Select(t => t.Length / 3))}]");
                log.Add("generated world " + Bounds(gv));
                log.Add("original  world " + Bounds(ov));
                var g2o = NearestStats(gv, ov);
                var o2g = NearestStats(ov, gv);
                log.Add($"nearest distance generated->original: mean={g2o.mean * 1000f:F2} max={g2o.max * 1000f:F2} (milli-units)");
                log.Add($"nearest distance original->generated: mean={o2g.mean * 1000f:F2} max={o2g.max * 1000f:F2} (milli-units)");
                // Distribution of generated->original nearest distances, and where the worst vertices are.
                var dist = new float[gv.Length];
                for (int i = 0; i < gv.Length; i++)
                {
                    float best = float.MaxValue;
                    foreach (Vector3 q in ov) { float d = (gv[i] - q).sqrMagnitude; if (d < best) best = d; }
                    dist[i] = Mathf.Sqrt(best) * 1000f;
                }
                log.Add($"generated vertices by distance to nearest original vertex: <=0.01mm {dist.Count(d => d <= 0.01f)}, <=1mm {dist.Count(d => d <= 1f)}, >1mm {dist.Count(d => d > 1f)}, >5mm {dist.Count(d => d > 5f)}, >10mm {dist.Count(d => d > 10f)} of {dist.Length}");
                foreach (int i in Enumerable.Range(0, dist.Length).OrderByDescending(i => dist[i]).Take(5))
                    log.Add($"  worst vertex {i}: {dist[i]:F1}mm at world ({gv[i].x:F3},{gv[i].y:F3},{gv[i].z:F3})");
                var sceneVerts = new HashSet<string>(ov.Select(p => $"{Mathf.Round(p.x * 10000)},{Mathf.Round(p.y * 10000)},{Mathf.Round(p.z * 10000)}"));
                int exact = gv.Count(p => sceneVerts.Contains($"{Mathf.Round(p.x * 10000)},{Mathf.Round(p.y * 10000)},{Mathf.Round(p.z * 10000)}"));
                log.Add($"generated vertices at exactly an original vertex position (0.1mm grid): {exact} of {gv.Length}; originals with an exact generated match: {ov.Count(p => gv.Any(q => (p - q).sqrMagnitude < 1e-8f))} of {ov.Length}");
                // Same comparison in each renderer's own local space (skip the localToWorld step).
                Vector3[] gl = BakeLocal(gen), ol = BakeLocal(orig);
                log.Add("generated local " + Bounds(gl));
                log.Add("original  local " + Bounds(ol));
                var lg = NearestStats(gl, ol); var lo = NearestStats(ol, gl);
                log.Add($"LOCAL nearest generated->original: mean={lg.mean * 1000f:F2} max={lg.max * 1000f:F2} | original->generated: mean={lo.mean * 1000f:F2} max={lo.max * 1000f:F2} (milli-units)");
                log.Add($"generated renderer: localEuler={gen.transform.localEulerAngles} parent={(gen.transform.parent != null ? gen.transform.parent.name : "none")} rootBone={(gen.rootBone != null ? gen.rootBone.name : "null")}");
                log.Add($"original renderer : localEuler={orig.transform.localEulerAngles} rootBone={(orig.rootBone != null ? orig.rootBone.name : "null")}");
                Transform gh = gen.bones.FirstOrDefault(b => b != null && b.name == "Character1_Hips"), oh = orig.bones.FirstOrDefault(b => b != null && b.name == "Character1_Hips");
                if (gh != null && oh != null) log.Add($"Hips world: generated={gh.position.ToString("F3")} rot={gh.rotation.eulerAngles.ToString("F1")} | original={oh.position.ToString("F3")} rot={oh.rotation.eulerAngles.ToString("F1")}");
                log.Add($"avatar root rotation={go.transform.rotation.eulerAngles} umaRoot={(avatar.umaData.umaRoot != null ? avatar.umaData.umaRoot.transform.localEulerAngles.ToString() : "null")}");
                log.Add($"race.FixupRotations={race.FixupRotations}");
            }
            catch (Exception e) { log.Add("EXCEPTION " + e.GetType().Name + ": " + e.Message + "\n" + e.StackTrace); }
            finally
            {
                if (avatar != null) { try { avatar.CleanupGeneratedData(); } catch { } }
                if (go != null) UnityEngine.Object.DestroyImmediate(go);
                if (original != null) UnityEngine.Object.DestroyImmediate(original);
            }
            return string.Join("\n", log);
        }

        private static string Key(Vector3 p, Vector2 uv) =>
            $"{Mathf.Round(p.x * 10000)},{Mathf.Round(p.y * 10000)},{Mathf.Round(p.z * 10000)}|{Mathf.Round(uv.x * 1000)},{Mathf.Round(uv.y * 1000)}";

        private static List<(string bone, float w)> Weights(BoneWeight b, Transform[] bones)
        {
            var l = new List<(string, float)>();
            void Add(int i, float w) { if (w > 0.0005f && i >= 0 && i < bones.Length && bones[i] != null) l.Add((bones[i].name, w)); }
            Add(b.boneIndex0, b.weight0); Add(b.boneIndex1, b.weight1); Add(b.boneIndex2, b.weight2); Add(b.boneIndex3, b.weight3);
            return l;
        }

        public static string Diagnose()
        {
            var log = new List<string>();
            RaceData race = AssetDatabase.LoadAssetAtPath<RaceData>(Folder + "/" + RaceName + ".asset");
            if (race == null) return "ERROR: race asset missing, run pilot_build first";
            GameObject go = null, original = null;
            DynamicCharacterAvatar avatar = null;
            try
            {
                go = new GameObject("PilotAvatar");
                avatar = go.AddComponent<DynamicCharacterAvatar>();
                avatar.editorTimeGeneration = true;
                avatar.activeRace.name = race.raceName;
                avatar.activeRace.data = race;
                avatar.SetSlot("Chest", DressRecipeName);
                avatar.GenerateNow();
                SkinnedMeshRenderer gen = avatar.umaData.GetRenderers()[0];
                original = PosedOriginal();
                SkinnedMeshRenderer orig = original.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(s => s.name.StartsWith("_body"));

                // 1) Bone positions: every bone name present in both rigs, in world space.
                var og = orig.bones.Where(b => b != null).GroupBy(b => b.name).ToDictionary(g => g.Key, g => g.First());
                var gg = gen.bones.Where(b => b != null).GroupBy(b => b.name).ToDictionary(g => g.Key, g => g.First());
                log.Add($"bones: original={og.Count} generated={gg.Count} onlyInOriginal=[{string.Join(",", og.Keys.Except(gg.Keys))}] onlyInGenerated=[{string.Join(",", gg.Keys.Except(og.Keys))}]");
                var moved = new List<(string n, float d)>();
                foreach (var kv in og) if (gg.TryGetValue(kv.Key, out Transform t)) moved.Add((kv.Key, (t.position - kv.Value.position).magnitude * 1000f));
                log.Add($"bones with world position differing >0.1mm: {moved.Count(m => m.d > 0.1f)} of {moved.Count}");
                foreach (var m in moved.OrderByDescending(m => m.d).Take(8)) log.Add($"  bone {m.n}: {m.d:F2}mm");

                // 2) Bind poses by bone name.
                Matrix4x4[] ob = orig.sharedMesh.bindposes, gb = gen.sharedMesh.bindposes;
                var obn = new Dictionary<string, Matrix4x4>(); for (int i = 0; i < orig.bones.Length; i++) if (orig.bones[i] != null && !obn.ContainsKey(orig.bones[i].name)) obn[orig.bones[i].name] = ob[i];
                int bpDiff = 0; string bpWorst = ""; float bpMax = 0f;
                for (int i = 0; i < gen.bones.Length; i++)
                {
                    if (gen.bones[i] == null || !obn.TryGetValue(gen.bones[i].name, out Matrix4x4 o)) continue;
                    float d = (gb[i].GetColumn(3) - o.GetColumn(3)).magnitude * 1000f;
                    if (d > 0.1f) bpDiff++; if (d > bpMax) { bpMax = d; bpWorst = gen.bones[i].name; }
                }
                log.Add($"bindposes whose translation differs >0.1mm: {bpDiff}; worst {bpWorst} {bpMax:F2}mm");

                // 3) Vertex weights by (position,uv) key: unskinned positions are identical when the slot split is faithful.
                Mesh om = orig.sharedMesh, gm = gen.sharedMesh;
                Vector3[] ov = om.vertices, gv = gm.vertices; Vector2[] ouv = om.uv, guv = gm.uv;
                BoneWeight[] obw = om.boneWeights, gbw = gm.boneWeights;
                var omap = new Dictionary<string, int>();
                for (int i = 0; i < ov.Length; i++) { string k = Key(ov[i], ouv[i]); if (!omap.ContainsKey(k)) omap[k] = i; }
                int unmatched = 0, same = 0, differ = 0; float worstW = 0f; int worstV = -1; string worstDesc = "";
                var diffBones = new Dictionary<string, int>();
                for (int i = 0; i < gv.Length; i++)
                {
                    if (!omap.TryGetValue(Key(gv[i], guv[i]), out int oi)) { unmatched++; continue; }
                    var a = Weights(obw[oi], orig.bones).GroupBy(x => x.bone).ToDictionary(g => g.Key, g => g.Sum(x => x.w));
                    var b = Weights(gbw[i], gen.bones).GroupBy(x => x.bone).ToDictionary(g => g.Key, g => g.Sum(x => x.w));
                    float diff = 0f;
                    foreach (string n in a.Keys.Union(b.Keys)) { a.TryGetValue(n, out float wa); b.TryGetValue(n, out float wb); diff += Mathf.Abs(wa - wb); }
                    if (diff < 0.01f) same++;
                    else
                    {
                        differ++;
                        foreach (string n in a.Keys.Union(b.Keys)) { a.TryGetValue(n, out float wa); b.TryGetValue(n, out float wb); if (Mathf.Abs(wa - wb) > 0.01f) { diffBones.TryGetValue(n, out int c); diffBones[n] = c + 1; } }
                        if (diff > worstW) { worstW = diff; worstV = i; worstDesc = "orig[" + string.Join(" ", a.Select(x => $"{x.Key}:{x.Value:F2}")) + "] gen[" + string.Join(" ", b.Select(x => $"{x.Key}:{x.Value:F2}")) + "]"; }
                    }
                }
                log.Add($"generated vertices {gv.Length}: no (position,uv) match in original={unmatched}, same weights={same}, different weights={differ}");
                if (worstV >= 0) log.Add($"  worst weight difference {worstW:F2} at generated vertex {worstV}: {worstDesc}");
                log.Add("  bones involved in differing weights: " + string.Join(", ", diffBones.OrderByDescending(x => x.Value).Take(10).Select(x => $"{x.Key}={x.Value}")));
                // 4) Bone rotation and scale differences by name (positions were checked above).
                var rotDiff = new List<(string n, float deg, float sc)>();
                foreach (var kv in og) if (gg.TryGetValue(kv.Key, out Transform t)) rotDiff.Add((kv.Key, Quaternion.Angle(t.rotation, kv.Value.rotation), (t.lossyScale - kv.Value.lossyScale).magnitude));
                log.Add($"bones with world rotation differing >0.05deg: {rotDiff.Count(r => r.deg > 0.05f)} of {rotDiff.Count}; scale differing >0.001: {rotDiff.Count(r => r.sc > 0.001f)}");
                foreach (var r in rotDiff.OrderByDescending(r => r.deg).Take(8)) log.Add($"  bone {r.n}: {r.deg:F2}deg scaleDiff={r.sc:F4}");

                // 5) Skinned world-space distance per exactly matched vertex pair, grouped by dominant bone.
                var ob2 = new Mesh(); orig.BakeMesh(ob2, true); var gb2 = new Mesh(); gen.BakeMesh(gb2, true);
                Vector3[] obv = ob2.vertices, gbv = gb2.vertices;
                Matrix4x4 om2 = orig.transform.localToWorldMatrix, gm2 = gen.transform.localToWorldMatrix;
                var byBone = new Dictionary<string, (int n, float sum, float max)>();
                int pairs = 0, over1 = 0, over5 = 0; float maxPair = 0f; int maxPairV = -1;
                for (int i = 0; i < gv.Length; i++)
                {
                    if (!omap.TryGetValue(Key(gv[i], guv[i]), out int oi)) continue;
                    float d = (gm2.MultiplyPoint3x4(gbv[i]) - om2.MultiplyPoint3x4(obv[oi])).magnitude * 1000f;
                    pairs++; if (d > 1f) over1++; if (d > 5f) over5++; if (d > maxPair) { maxPair = d; maxPairV = i; }
                    var w = Weights(gbw[i], gen.bones).OrderByDescending(x => x.w).First().bone;
                    byBone.TryGetValue(w, out var s); byBone[w] = (s.n + 1, s.sum + d, Mathf.Max(s.max, d));
                }
                UnityEngine.Object.DestroyImmediate(ob2); UnityEngine.Object.DestroyImmediate(gb2);
                log.Add($"matched vertex pairs: {pairs}; skinned position differs >1mm: {over1}, >5mm: {over5}; max {maxPair:F2}mm at generated vertex {maxPairV}");
                foreach (var kv in byBone.Where(k => k.Value.max > 1f).OrderByDescending(k => k.Value.max).Take(10))
                    log.Add($"  dominant bone {kv.Key}: n={kv.Value.n} mean={kv.Value.sum / kv.Value.n:F2}mm max={kv.Value.max:F2}mm");

                // 5b) Is the importer's stored skeleton (T-pose description) the same pose as the mesh asset's actual bones?
                var importerD = AssetImporter.GetAtPath(FbxPath) as ModelImporter;
                HumanDescription hd = importerD.humanDescription;
                var actual = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath).GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
                var descDiff = new List<(string n, float deg)>();
                foreach (SkeletonBone sbn in hd.skeleton)
                    if (actual.TryGetValue(sbn.name, out Transform at)) descDiff.Add((sbn.name, Quaternion.Angle(sbn.rotation, at.localRotation)));
                log.Add($"importer skeleton vs FBX asset local rotation: bones differing >0.5deg = {descDiff.Count(d => d.deg > 0.5f)} of {descDiff.Count}; hd.armStretch={hd.armStretch} legStretch={hd.legStretch} upperArmTwist={hd.upperArmTwist} lowerArmTwist={hd.lowerArmTwist}");
                foreach (var d in descDiff.OrderByDescending(d => d.deg).Take(6)) log.Add($"  {d.n}: {d.deg:F2}deg");

                // 6) Pose-matched check: copy the original's local bone transforms onto the generated rig, then re-measure.
                log.Add($"race T-pose has extracted human pose: {(race.TPose != null && race.TPose.HasExtractedHumanPose())}");
                int copied = 0;
                foreach (var kv in og)
                {
                    if (!gg.TryGetValue(kv.Key, out Transform gt2)) continue;
                    gt2.localPosition = kv.Value.localPosition; gt2.localRotation = kv.Value.localRotation; gt2.localScale = kv.Value.localScale;
                    copied++;
                }
                var gb3 = new Mesh(); gen.BakeMesh(gb3, true);
                Vector3[] gbv3 = gb3.vertices;
                int p2 = 0, o1 = 0, o5 = 0; float m2 = 0f, sum2 = 0f;
                for (int i = 0; i < gv.Length; i++)
                {
                    if (!omap.TryGetValue(Key(gv[i], guv[i]), out int oi)) continue;
                    float d = (gm2.MultiplyPoint3x4(gbv3[i]) - om2.MultiplyPoint3x4(obv[oi])).magnitude * 1000f;
                    p2++; sum2 += d; if (d > 1f) o1++; if (d > 5f) o5++; if (d > m2) m2 = d;
                }
                UnityEngine.Object.DestroyImmediate(gb3);
                log.Add($"POSE-MATCHED (copied {copied} bone transforms): pairs={p2} mean={sum2 / Mathf.Max(1, p2):F3}mm max={m2:F3}mm >1mm={o1} >5mm={o5}");

                int maxInfl = gbw.Max(w => (w.weight0 > 0 ? 1 : 0) + (w.weight1 > 0 ? 1 : 0) + (w.weight2 > 0 ? 1 : 0) + (w.weight3 > 0 ? 1 : 0));
                log.Add($"max influences generated={maxInfl}; generated bone count={gen.bones.Length}; bindpose count={gm.bindposes.Length}");
            }
            catch (Exception e) { log.Add("EXCEPTION " + e.GetType().Name + ": " + e.Message + "\n" + e.StackTrace); }
            finally
            {
                if (avatar != null) { try { avatar.CleanupGeneratedData(); } catch { } }
                if (go != null) UnityEngine.Object.DestroyImmediate(go);
                if (original != null) UnityEngine.Object.DestroyImmediate(original);
            }
            return string.Join("\n", log);
        }

        // Puts a generated UMA avatar in the active scene, next to Utc_sum_humanoid, for a side-by-side look. Does not save the scene.
        public static string Spawn(float x, float z, bool withController = true)
        {
            RaceData race = AssetDatabase.LoadAssetAtPath<RaceData>(Folder + "/" + RaceName + ".asset");
            if (race == null) return "ERROR: race asset missing, run pilot_build first";
            string objectName = Body.objectName;
            GameObject old = GameObject.Find(objectName);
            if (old != null) UnityEngine.Object.DestroyImmediate(old);

            var go = new GameObject(objectName);
            go.transform.position = new Vector3(x, 0f, z);
            Undo.RegisterCreatedObjectUndo(go, "Spawn UMA pilot avatar");
            var avatar = go.AddComponent<DynamicCharacterAvatar>();
            var source = go.AddComponent<CharacterSource>();
            source.original = GameObject.Find(Body.sceneName);
            // A DCA added from code has no predefined DNA; UMA's delayed editor rebuild calls predefinedDNA.Clone() and throws.
            avatar.predefinedDNA = new UMAPredefinedDNA();
            avatar.editorTimeGeneration = true;
            avatar.activeRace.name = race.raceName;
            avatar.activeRace.data = race;

            // UMA's delayed editor rebuild clears wardrobe set with SetSlot and reloads only the default wardrobe, so register the dress there.
            var dress = AssetDatabase.LoadAssetAtPath<UMAWardrobeRecipe>(Folder + "/" + DressRecipeName + ".asset");
            avatar.preloadWardrobeRecipes.loadDefaultRecipes = true;
            avatar.preloadWardrobeRecipes.recipes.Add(new DynamicCharacterAvatar.WardrobeRecipeListItem(dress));

            // Same controller the original uses, so both can be compared while animating.
            string[] guids = AssetDatabase.FindAssets("SD_Uniform_UTC_humanoid t:RuntimeAnimatorController");
            var log = new List<string> { $"created '{go.name}' at {go.transform.position}" };
            if (!withController) log.Add("no animator controller (avatar stays in the race T-pose)");
            else if (guids.Length > 0)
            {
                var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AssetDatabase.GUIDToAssetPath(guids[0]));
                avatar.raceAnimationControllers.defaultAnimationController = controller;
                log.Add("animator controller: " + controller.name);
            }
            else log.Add("WARNING: SD_Uniform_UTC_humanoid controller not found; avatar has no controller");

            avatar.GenerateNow();

            UMAData d = avatar.umaData;
            if (d == null) { log.Add("ERROR: no UMAData after generation"); return string.Join("\n", log); }
            SkinnedMeshRenderer[] rs = d.GetRenderers();
            log.Add("renderers: " + (rs == null ? 0 : rs.Length));
            if (rs != null)
                foreach (var r in rs)
                {
                    Bounds b = r.bounds;
                    log.Add($"  {r.name}: verts={r.sharedMesh.vertexCount} enabled={r.enabled} mats={string.Join("+", r.sharedMaterials.Select(m => m != null ? m.name + "/" + m.shader.name : "null"))} worldBounds=center({b.center.x:F2},{b.center.y:F2},{b.center.z:F2}) size({b.size.x:F2},{b.size.y:F2},{b.size.z:F2})");
                }
            // Tintable avatars get the original model's colours at creation.
            OriginalTintMatcher.Match(avatar, log);
            SpringBoneStep.Attach(avatar, log);
            Selection.activeGameObject = go;
            return string.Join("\n", log);
        }

        public static string Test()
        {
            var log = new List<string>();
            UMAAssetIndexer indexer = UMAAssetIndexer.Instance;
            RaceData race = AssetDatabase.LoadAssetAtPath<RaceData>(Folder + "/" + RaceName + ".asset");
            if (race == null) return "ERROR: race asset missing, run pilot_build first";
            log.Add("generator: " + (indexer.Generator != null ? indexer.Generator.name : "NULL"));
            GameObject go = null;
            DynamicCharacterAvatar avatar = null;
            try
            {
                go = new GameObject("PilotAvatar");
                avatar = go.AddComponent<DynamicCharacterAvatar>();
                avatar.editorTimeGeneration = true;
                avatar.activeRace.name = race.raceName;
                avatar.activeRace.data = race;
                avatar.SetSlot("Chest", DressRecipeName);
                avatar.GenerateNow();
                UMAData d = avatar.umaData;
                log.Add("umaData: " + (d != null));
                if (d != null)
                {
                    SkinnedMeshRenderer[] rs = d.GetRenderers();
                    log.Add("renderers: " + (rs == null ? 0 : rs.Length));
                    if (rs != null)
                        foreach (var r in rs)
                            log.Add($"  {r.name}: verts={(r.sharedMesh != null ? r.sharedMesh.vertexCount : 0)} subs={(r.sharedMesh != null ? r.sharedMesh.subMeshCount : 0)} mats={string.Join("+", r.sharedMaterials.Select(m => m != null ? m.name : "null"))}");
                    log.Add("slots: " + string.Join(",", d.umaRecipe.slotDataList.Where(s => s != null).Select(s => s.slotName)));
                }
            }
            catch (Exception e) { log.Add("EXCEPTION " + e.GetType().Name + ": " + e.Message + "\n" + e.StackTrace); }
            finally
            {
                if (avatar != null) { try { avatar.CleanupGeneratedData(); } catch { } }
                if (go != null) UnityEngine.Object.DestroyImmediate(go);
            }
            return string.Join("\n", log);
        }
    }
}
