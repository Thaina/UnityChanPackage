using System;
using System.Collections.Generic;
using System.Linq;
using UMA;
using UMA.CharacterSystem;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Builds one UMA race per model from its own FBX: body, face, eyes as base slots, hair as a wardrobe item.
    // Meshes are baked in the humanoid T-pose and re-bound; blend shapes are carried over. Source FBX is not modified.
    public static class ModelRaceBuilder
    {
        public class Config
        {
            public string model, fbx, race, folder, prefix;
            public bool head;          // true: only face/eyes/hair wardrobe items on an existing body race
            public string sceneName;   // name of the original object in the scene (defaults to model)
        }

        public static Config For(string model)
        {
            switch (model)
            {
                case "Yuji":
                    return new Config { model = "Yuji", fbx = "Assets/UnityChan/SD_EL-Birds/Yuji/Models/Yuji.FBX", race = "SD_Male_Yuji", folder = "Assets/UMA_Content/Male_Yuji", prefix = "yuji" };
                case "Jack":
                    return new Config { model = "Jack", fbx = "Assets/UnityChan/SD_Toko_chanz/Jack/Models/Jack.FBX", race = "SD_Male_Jack", folder = "Assets/UMA_Content/Male_Jack", prefix = "jack" };
                case "Utc":
                    return new Config { model = "Utc", fbx = "Assets/UnityChan/SD_Kohaku_chanz/Models/Utc_sum_humanoid.fbx", race = "SD_Female_Pilot", folder = "Assets/UMA_Content/Female_Heads", prefix = "Utc", head = true, sceneName = "Utc_sum_humanoid" };
                case "Misaki":
                    return new Config { model = "Misaki", fbx = "Assets/UnityChan/SD_Kohaku_chanz/Models/Misaki_sum_humanoid.fbx", race = "SD_Female_Pilot", folder = "Assets/UMA_Content/Female_Heads", prefix = "Misaki", head = true, sceneName = "Misaki_sum_humanoid" };
                case "Yuko":
                    return new Config { model = "Yuko", fbx = "Assets/UnityChan/SD_Kohaku_chanz/Models/Yuko_sum_humanoid.fbx", race = "SD_Female_Pilot", folder = "Assets/UMA_Content/Female_Heads", prefix = "Yuko", head = true, sceneName = "Yuko_sum_humanoid" };
                case "Marie":
                    return new Config { model = "Marie", fbx = "Assets/UnityChan/SD_Toko_chanz/Marie/Models/Marie_sum.FBX", race = "SD_Female_Pilot", folder = "Assets/UMA_Content/Female_Heads", prefix = "Marie", head = true, sceneName = "Marie_sum" };
                case "Toko":
                    return new Config { model = "Toko", fbx = "Assets/UnityChan/SD_Toko_chanz/Toko/Models/Toko_sum.FBX", race = "SD_Female_Pilot", folder = "Assets/UMA_Content/Female_Heads", prefix = "Toko", head = true, sceneName = "Toko_sum" };
                case "Akaza":
                    return new Config { model = "Akaza", fbx = "Assets/UnityChan/SD_EL-Birds/Akaza/Models/Akaza_sum.FBX", race = "SD_Female_Pilot", folder = "Assets/UMA_Content/Female_Heads", prefix = "Akaza", head = true, sceneName = "Akaza_sum" };
                case "SDUnitychan":
                    return new Config { model = "SDUnitychan", fbx = "Assets/UnityChan/SD Unity-chan 3D Model Data/Models/SD_unitychan_humanoid.fbx", race = "SD_Female_Pilot", folder = "Assets/UMA_Content/Female_Heads", prefix = "SDUnitychan", head = true, sceneName = "SD_unitychan_humanoid" };
            }
            return null;
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(cur, parts[i]);
                cur = next;
            }
        }

        private static T Save<T>(T asset, string folder, string file) where T : UnityEngine.Object
        {
            string path = folder + "/" + file;
            if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static string Role(string meshName)
        {
            string n = meshName.ToLowerInvariant();
            if (n.EndsWith("_body")) return "Body";
            if (n.EndsWith("_face")) return "Face";
            if (n.EndsWith("_eye")) return "Eye";
            if (n.EndsWith("_head")) return "Hair";
            return "Part";
        }

        public static string Build(string model)
        {
            Config cfg = For(model);
            if (cfg == null) return "ERROR: unknown model '" + model + "' (Yuji, Jack, Utc, Misaki or Yuko)";
            if (cfg.head) return BuildHead(cfg);
            var log = new List<string>();
            EnsureFolder(cfg.folder);

            GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(cfg.fbx);
            var importer = AssetImporter.GetAtPath(cfg.fbx) as ModelImporter;
            if (src == null || importer == null) return "ERROR: cannot load " + cfg.fbx;
            HumanDescription hd = importer.humanDescription;
            var matMap = BodyShapeComparer.BuildMaterialMap();

            GameObject rig = UnityEngine.Object.Instantiate(src);
            rig.name = "RigCopy";
            try
            {
                Transform reference = null;
                for (int i = 0; i < rig.transform.childCount; i++)
                {
                    Transform c = rig.transform.GetChild(i);
                    if (c.GetComponent<SkinnedMeshRenderer>() == null && c.childCount > 0) { reference = c; break; }
                }
                if (reference == null) return "ERROR: no skeleton root under the model";
                var global = new GameObject("Global").transform;
                var position = new GameObject("Position").transform;
                global.SetParent(rig.transform, false);
                position.SetParent(global, false);
                reference.SetParent(position, true);
                PilotBuilder.PoseRig(rig, hd);
                log.Add($"skeleton root '{reference.name}' moved under Global/Position; rig posed to the humanoid T-pose");

                var byName = rig.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
                string headName = hd.human.First(h => h.humanName == "Head").boneName;
                Transform head = byName[headName];

                SkinnedMeshRenderer[] smrs = rig.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(s => s.sharedMesh != null).ToArray();
                var used = new HashSet<string>(smrs.SelectMany(s => s.bones).Where(b => b != null).Select(b => b.name));
                var extras = new List<Transform>();
                foreach (HumanBone hb in hd.human)
                {
                    if (used.Contains(hb.boneName) || !byName.TryGetValue(hb.boneName, out Transform t)) continue;
                    extras.Add(t);
                    log.Add("human bone without skin weights, kept on the body slot: " + hb.boneName);
                }

                var umaMats = new Dictionary<string, UMAMaterial>();
                var overlays = new Dictionary<string, OverlayDataAsset>();
                var slots = new Dictionary<string, SlotDataAsset>();
                var slotMaterial = new Dictionary<string, string>();

                foreach (SkinnedMeshRenderer smr in smrs)
                {
                    string role = Role(smr.name);
                    Mesh srcMesh = smr.sharedMesh;
                    Material[] mats = matMap.TryGetValue(BodyShapeComparer.MeshKey(srcMesh), out Material[] pm) ? pm : smr.sharedMaterials;
                    Material material = mats.Length > 0 ? mats[0] : null;
                    if (material == null) { log.Add("WARNING: no material for " + smr.name + ", skipped"); continue; }
                    if (srcMesh.subMeshCount > 1) log.Add($"WARNING: {smr.name} has {srcMesh.subMeshCount} submeshes; only submesh 0 is used");

                    var baked = new Mesh();
                    smr.BakeMesh(baked, true);
                    Mesh mesh = UnityEngine.Object.Instantiate(srcMesh);
                    mesh.name = cfg.model + "_" + role + "_Mesh";
                    mesh.vertices = baked.vertices;
                    if (baked.normals.Length == mesh.vertexCount) mesh.normals = baked.normals;
                    if (baked.tangents.Length == mesh.vertexCount) mesh.tangents = baked.tangents;
                    UnityEngine.Object.DestroyImmediate(baked);

                    Transform[] bones = smr.bones;
                    BoneWeight[] bw = srcMesh.boneWeights;
                    if (bones == null || bones.Length == 0 || bw == null || bw.Length != mesh.vertexCount)
                    {
                        bones = new[] { head };
                        bw = new BoneWeight[mesh.vertexCount];
                        for (int i = 0; i < bw.Length; i++) bw[i] = new BoneWeight { boneIndex0 = 0, weight0 = 1f };
                        log.Add($"{smr.name} had no bones: bound rigidly to {head.name}");
                    }
                    var boneList = new List<Transform>(bones);
                    if (role == "Body") boneList.AddRange(extras);
                    Transform[] allBones = boneList.ToArray();
                    mesh.boneWeights = bw;
                    mesh.bindposes = allBones.Select(b => b.worldToLocalMatrix * smr.transform.localToWorldMatrix).ToArray();

                    string matKey = material.name;
                    if (!umaMats.TryGetValue(matKey, out UMAMaterial um))
                    {
                        um = ScriptableObject.CreateInstance<UMAMaterial>();
                        um.name = "UMAMat_" + matKey;
                        um.material = material;
                        um.materialType = UMAMaterial.MaterialType.UseExistingMaterial;
                        um.channels = new UMAMaterial.MaterialChannel[0];
                        umaMats[matKey] = Save(um, cfg.folder, um.name + ".asset");
                        var ov = ScriptableObject.CreateInstance<OverlayDataAsset>();
                        ov.name = "Overlay_" + matKey;
                        ov.material = um;
                        ov.materialName = um.name;
                        ov.textureList = new Texture[0];
                        ov.textureNames = new string[0];
                        ov.overlayBlend = new OverlayDataAsset.OverlayBlend[0];
                        overlays[matKey] = Save(ov, cfg.folder, ov.name + ".asset");
                    }

                    var tmp = new GameObject("tmp_" + role);
                    tmp.transform.SetParent(rig.transform, false);
                    var tmpSmr = tmp.AddComponent<SkinnedMeshRenderer>();
                    tmpSmr.sharedMesh = mesh;
                    tmpSmr.bones = allBones;
                    tmpSmr.rootBone = global;

                    string slotName = cfg.model + "_" + role;
                    var slot = ScriptableObject.CreateInstance<SlotDataAsset>();
                    slot.name = slotName + "_Slot";
                    string slotPath = cfg.folder + "/" + slot.name + ".asset";
                    if (AssetDatabase.LoadAssetAtPath<SlotDataAsset>(slotPath) != null) AssetDatabase.DeleteAsset(slotPath);
                    AssetDatabase.CreateAsset(slot, slotPath);
                    slot.PrepareForAssetPath(slotPath, slotName);
                    slot.slotGroup = role;
                    slot.UpdateMeshData(tmpSmr, "Global", false, 0, false, false);
                    EditorUtility.SetDirty(slot);
                    slots[role] = slot;
                    slotMaterial[role] = matKey;
                    log.Add($"slot {slotName}: verts={mesh.vertexCount} blendShapes={mesh.blendShapeCount} bones={allBones.Length} material={matKey}");
                    UnityEngine.Object.DestroyImmediate(tmp);
                    UnityEngine.Object.DestroyImmediate(mesh);
                }

                var baseRecipe = new UMAData.UMARecipe();
                baseRecipe.ClearDna();
                int idx = 0;
                foreach (string role in new[] { "Body", "Face", "Eye" })
                {
                    if (!slots.TryGetValue(role, out SlotDataAsset sa)) continue;
                    var sd = new SlotData(sa);
                    sd.AddOverlay(new OverlayData(overlays[slotMaterial[role]]));
                    baseRecipe.SetSlot(idx++, sd);
                }
                var baseText = ScriptableObject.CreateInstance<UMATextRecipe>();
                baseText.name = cfg.race + "_BaseRecipe";
                baseText.Save(baseRecipe);
                Save(baseText, cfg.folder, baseText.name + ".asset");

                var race = ScriptableObject.CreateInstance<RaceData>();
                race.name = cfg.race;
                race._oldRaceName = cfg.race;
                race.baseRaceRecipe = baseText;
                race.wardrobeSlots = new List<string> { "None", "Hair" };
                race.useNewDNA = false;
                race.FixupRotations = false;
                race.umaTarget = RaceData.UMATarget.Humanoid;

                HumanDescription desc = hd;
                var skeleton = new List<SkeletonBone>(desc.skeleton);
                int refIndex = skeleton.FindIndex(s => s.name == reference.name);
                if (refIndex < 0) return string.Join("\n", log) + "\nERROR: " + reference.name + " not in the humanoid skeleton list";
                skeleton.Insert(refIndex, new SkeletonBone { name = "Position", position = Vector3.zero, rotation = Quaternion.identity, scale = Vector3.one });
                skeleton.Insert(refIndex, new SkeletonBone { name = "Global", position = Vector3.zero, rotation = Quaternion.identity, scale = Vector3.one });
                // UMA's SkeletonModifier overwrites the two entries just before Global with the avatar root and "Root".
                // When the skeleton is the model's first child only one entry precedes it, so add a placeholder.
                while (refIndex < 2)
                {
                    skeleton.Insert(refIndex, new SkeletonBone { name = "Root", position = Vector3.zero, rotation = Quaternion.identity, scale = Vector3.one });
                    refIndex++;
                }
                desc.skeleton = skeleton.ToArray();
                var tpose = ScriptableObject.CreateInstance<UmaTPose>();
                tpose.ReadFromHumanDescription(desc);
                // The source FBX can map the human Jaw to a hair bone (Yuji: J_hairF20). Mecanim would then move that bone as a jaw.
                var jaw = hd.human.FirstOrDefault(h => h.humanName == "Jaw");
                if (!string.IsNullOrEmpty(jaw.boneName))
                {
                    tpose.mapJaw = false;
                    log.Add($"Jaw is mapped to '{jaw.boneName}' in the source; mapJaw turned off");
                }
                tpose.name = cfg.race + "_TPose";
                Save(tpose, cfg.folder, tpose.name + ".asset");
                race.TPose = tpose;
                Save(race, cfg.folder, cfg.race + ".asset");
                log.Add($"race {cfg.race}: humanBones={desc.human.Length} skeletonBones={desc.skeleton.Length} entriesBeforeGlobal={desc.skeleton.ToList().FindIndex(s => s.name == "Global")}");

                UMAWardrobeRecipe hairRecipe = null;
                if (slots.TryGetValue("Hair", out SlotDataAsset hairSlot))
                {
                    var wr = new UMAData.UMARecipe();
                    wr.ClearDna();
                    wr.SetRace(race);
                    var sd = new SlotData(hairSlot);
                    sd.AddOverlay(new OverlayData(overlays[slotMaterial["Hair"]]));
                    wr.SetSlot(0, sd);
                    hairRecipe = ScriptableObject.CreateInstance<UMAWardrobeRecipe>();
                    hairRecipe.name = cfg.model + "_Hair";
                    hairRecipe.recipeType = "Wardrobe";
                    hairRecipe.DisplayValue = hairRecipe.name;
                    hairRecipe.wardrobeSlot = "Hair";
                    hairRecipe.compatibleRaces = new List<string> { cfg.race };
                    hairRecipe.Save(wr);
                    Save(hairRecipe, cfg.folder, hairRecipe.name + ".asset");
                }

                AssetDatabase.SaveAssets();
                UMAAssetIndexer indexer = UMAAssetIndexer.Instance;
                foreach (var s in slots.Values) indexer.EvilAddAsset(typeof(SlotDataAsset), s);
                foreach (var m in umaMats.Values) indexer.EvilAddAsset(typeof(UMAMaterial), m);
                foreach (var o in overlays.Values) indexer.EvilAddAsset(typeof(OverlayDataAsset), o);
                indexer.EvilAddAsset(typeof(UMATextRecipe), baseText);
                indexer.EvilAddAsset(typeof(RaceData), race);
                if (hairRecipe != null) indexer.EvilAddAsset(typeof(UMAWardrobeRecipe), hairRecipe);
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

        private static string PartRole(string meshName)
        {
            string n = meshName.ToLowerInvariant();
            if (n.Contains("body")) return null;
            if (n.EndsWith("_face") || n.EndsWith("_eye")) return "Face";
            if (n.EndsWith("_head") || n.Contains("hair")) return "Hair";
            if (n.Contains("glass")) return "Accessory";
            return "Other";
        }

        private static string PartName(string meshName)
        {
            string tail = meshName.Contains("_") ? meshName.Substring(meshName.IndexOf('_') + 1) : meshName;
            switch (tail.ToLowerInvariant())
            {
                case "head": return "HairMain";
                case "fhair": return "HairFront";
                case "fhair2": return "HairFront2";
            }
            return char.ToUpperInvariant(tail[0]) + tail.Substring(1);
        }

        // Keeps only the vertices used by tris, remapping every vertex stream and every blend shape frame.
        private static Mesh Compact(Mesh src, Vector3[] verts, Vector3[] normals, Vector4[] tangents, BoneWeight[] bw, int[] tris, string name, Matrix4x4[] bind)
        {
            var map = new Dictionary<int, int>();
            var order = new List<int>();
            var idx = new int[tris.Length];
            for (int i = 0; i < tris.Length; i++)
            {
                int v = tris[i];
                if (!map.TryGetValue(v, out int n)) { n = order.Count; map[v] = n; order.Add(v); }
                idx[i] = n;
            }
            var m = new Mesh { name = name };
            m.SetVertices(order.Select(v => verts[v]).ToList());
            if (normals != null && normals.Length == verts.Length) m.SetNormals(order.Select(v => normals[v]).ToList());
            if (tangents != null && tangents.Length == verts.Length) m.SetTangents(order.Select(v => tangents[v]).ToList());
            Vector2[] uv = src.uv, uv2 = src.uv2;
            if (uv.Length == verts.Length) m.SetUVs(0, order.Select(v => uv[v]).ToList());
            if (uv2.Length == verts.Length) m.SetUVs(1, order.Select(v => uv2[v]).ToList());
            m.boneWeights = order.Select(v => bw[v]).ToArray();
            m.bindposes = bind;
            m.SetTriangles(idx, 0);
            var dv = new Vector3[verts.Length]; var dn = new Vector3[verts.Length]; var dt = new Vector3[verts.Length];
            for (int s = 0; s < src.blendShapeCount; s++)
            {
                string sn = src.GetBlendShapeName(s);
                for (int f = 0; f < src.GetBlendShapeFrameCount(s); f++)
                {
                    src.GetBlendShapeFrameVertices(s, f, dv, dn, dt);
                    m.AddBlendShapeFrame(sn, src.GetBlendShapeFrameWeight(s, f), order.Select(v => dv[v]).ToArray(), order.Select(v => dn[v]).ToArray(), order.Select(v => dt[v]).ToArray());
                }
            }
            m.RecalculateBounds();
            return m;
        }

        // Face/eyes and hair of one character as two wardrobe items (slots "Face" and "Hair") on the existing body race.
        // One UMA slot per submesh, because the submeshes use different materials (outline on/off, culling off).
        private static string BuildHead(Config cfg)
        {
            var log = new List<string>();
            EnsureFolder(cfg.folder);
            RaceData race = AssetDatabase.LoadAssetAtPath<RaceData>(PilotBuilder.Folder + "/" + cfg.race + ".asset");
            if (race == null) return "ERROR: body race " + cfg.race + " missing, run pilot_build first";
            GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(cfg.fbx);
            var importer = AssetImporter.GetAtPath(cfg.fbx) as ModelImporter;
            if (src == null || importer == null) return "ERROR: cannot load " + cfg.fbx;
            HumanDescription hd = importer.humanDescription;
            var matMap = BodyShapeComparer.BuildMaterialMap();

            GameObject rig = UnityEngine.Object.Instantiate(src);
            rig.name = "RigCopy";
            try
            {
                Transform reference = null;
                for (int i = 0; i < rig.transform.childCount; i++)
                {
                    Transform c = rig.transform.GetChild(i);
                    if (c.GetComponent<SkinnedMeshRenderer>() == null && c.childCount > 0) { reference = c; break; }
                }
                if (reference == null) return "ERROR: no skeleton root under the model";
                var global = new GameObject("Global").transform;
                var position = new GameObject("Position").transform;
                global.SetParent(rig.transform, false);
                position.SetParent(global, false);
                reference.SetParent(position, true);
                PilotBuilder.PoseRig(rig, hd);

                var byName = rig.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
                Transform head = byName[hd.human.First(h => h.humanName == "Head").boneName];

                // UMA keeps one shared skeleton. A bone name already in the race T-pose is forced to the race's rest pose, so a head whose
                // same-named bone rests elsewhere (Akaza's J_L_HairSide_00 vs Utc's) would deform. Prefix those bones and their children.
                var tposeAsset = AssetDatabase.LoadAssetAtPath<UmaTPose>(PilotBuilder.Folder + "/" + cfg.race + "_TPose.asset");
                if (tposeAsset == null) return "ERROR: race T-pose missing, run pilot_build first";
                tposeAsset.DeSerialize();
                var restByName = new Dictionary<string, SkeletonBone>();
                foreach (SkeletonBone sb in tposeAsset.boneInfo) restByName[sb.name] = sb;
                // Jaw is left out on purpose: some files map it to a hair bone (Akaza: J_L_HairFront_00) and the race has no jaw.
                var humanNames = new HashSet<string>(hd.human.Where(h => h.humanName != "Jaw").Select(h => h.boneName));
                var headBones = new HashSet<Transform>(rig.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                    .Where(s => s.sharedMesh != null && PartRole(s.name) != null).SelectMany(s => s.bones).Where(b => b != null));
                var toRename = new HashSet<Transform>();
                foreach (Transform t in headBones)
                {
                    if (humanNames.Contains(t.name) || !restByName.TryGetValue(t.name, out SkeletonBone rest)) continue;
                    if ((t.localPosition - rest.position).magnitude <= 0.0005f && Quaternion.Angle(t.localRotation, rest.rotation) <= 0.1f) continue;
                    foreach (Transform d in t.GetComponentsInChildren<Transform>(true)) if (!humanNames.Contains(d.name)) toRename.Add(d);
                }
                foreach (Transform t in toRename) t.name = cfg.prefix + "_" + t.name;
                if (toRename.Count > 0) log.Add($"{toRename.Count} hair bones rest differently from the race T-pose and were renamed with prefix '{cfg.prefix}_': {string.Join(", ", toRename.Select(t => t.name).Take(8))}{(toRename.Count > 8 ? ", ..." : "")}");

                var umaMats = new Dictionary<string, UMAMaterial>();
                var overlays = new Dictionary<string, OverlayDataAsset>();
                var slotsByRole = new Dictionary<string, List<(SlotDataAsset slot, string mat)>>();

                foreach (SkinnedMeshRenderer smr in rig.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(s => s.sharedMesh != null))
                {
                    string role = PartRole(smr.name);
                    if (role == null) continue;
                    if (role == "Other") { log.Add($"skipped {smr.name}: not recognised as face, eye or hair"); continue; }
                    Mesh srcMesh = smr.sharedMesh;
                    Material[] mats = matMap.TryGetValue(BodyShapeComparer.MeshKey(srcMesh), out Material[] pm) ? pm : smr.sharedMaterials;

                    var baked = new Mesh();
                    smr.BakeMesh(baked, true);
                    Vector3[] verts = baked.vertices; Vector3[] normals = baked.normals; Vector4[] tangents = baked.tangents;
                    UnityEngine.Object.DestroyImmediate(baked);

                    Transform[] bones = smr.bones;
                    BoneWeight[] bw = srcMesh.boneWeights;
                    if (bones == null || bones.Length == 0 || bw == null || bw.Length != verts.Length)
                    {
                        bones = new[] { head };
                        bw = new BoneWeight[verts.Length];
                        for (int i = 0; i < bw.Length; i++) bw[i] = new BoneWeight { boneIndex0 = 0, weight0 = 1f };
                        log.Add($"{smr.name} has no skin weights: bound rigidly to {head.name}");
                    }
                    Matrix4x4[] bind = bones.Select(b => b.worldToLocalMatrix * smr.transform.localToWorldMatrix).ToArray();

                    for (int s = 0; s < srcMesh.subMeshCount; s++)
                    {
                        int[] tris = srcMesh.GetTriangles(s);
                        if (tris.Length == 0) continue;
                        Material material = mats[Mathf.Min(s, mats.Length - 1)];
                        if (material == null) { log.Add($"WARNING: {smr.name} submesh {s} has no material, skipped"); continue; }

                        string slotName = cfg.prefix + "_" + PartName(smr.name) + (srcMesh.subMeshCount > 1 ? "_" + s : "");
                        Mesh mesh = Compact(srcMesh, verts, normals, tangents, bw, tris, slotName + "_Mesh", bind);

                        if (!umaMats.TryGetValue(material.name, out UMAMaterial um))
                        {
                            um = ScriptableObject.CreateInstance<UMAMaterial>();
                            um.name = "UMAMat_" + material.name;
                            um.material = material;
                            um.materialType = UMAMaterial.MaterialType.UseExistingMaterial;
                            um.channels = new UMAMaterial.MaterialChannel[0];
                            umaMats[material.name] = um = Save(um, cfg.folder, um.name + ".asset");
                            var ov = ScriptableObject.CreateInstance<OverlayDataAsset>();
                            ov.name = "Overlay_" + material.name;
                            ov.material = um;
                            ov.materialName = um.name;
                            ov.textureList = new Texture[0];
                            ov.textureNames = new string[0];
                            ov.overlayBlend = new OverlayDataAsset.OverlayBlend[0];
                            overlays[material.name] = Save(ov, cfg.folder, ov.name + ".asset");
                        }

                        var tmp = new GameObject("tmp_" + slotName);
                        tmp.transform.SetParent(rig.transform, false);
                        var tmpSmr = tmp.AddComponent<SkinnedMeshRenderer>();
                        tmpSmr.sharedMesh = mesh;
                        tmpSmr.bones = bones;
                        tmpSmr.rootBone = global;

                        var slot = ScriptableObject.CreateInstance<SlotDataAsset>();
                        slot.name = slotName + "_Slot";
                        string slotPath = cfg.folder + "/" + slot.name + ".asset";
                        if (AssetDatabase.LoadAssetAtPath<SlotDataAsset>(slotPath) != null) AssetDatabase.DeleteAsset(slotPath);
                        AssetDatabase.CreateAsset(slot, slotPath);
                        slot.PrepareForAssetPath(slotPath, slotName);
                        slot.slotGroup = role;
                        slot.UpdateMeshData(tmpSmr, "Global", false, 0, false, false);
                        EditorUtility.SetDirty(slot);
                        if (!slotsByRole.TryGetValue(role, out var list)) slotsByRole[role] = list = new List<(SlotDataAsset, string)>();
                        list.Add((slot, material.name));
                        log.Add($"slot {slotName}: verts={mesh.vertexCount} tris={tris.Length / 3} blendShapes={mesh.blendShapeCount} bones={bones.Length} material={material.name}");
                        UnityEngine.Object.DestroyImmediate(tmp);
                        UnityEngine.Object.DestroyImmediate(mesh);
                    }
                }

                var recipes = new List<UMAWardrobeRecipe>();
                foreach (var kv in slotsByRole)
                {
                    var wr = new UMAData.UMARecipe();
                    wr.ClearDna();
                    wr.SetRace(race);
                    for (int i = 0; i < kv.Value.Count; i++)
                    {
                        var sd = new SlotData(kv.Value[i].slot);
                        sd.AddOverlay(new OverlayData(overlays[kv.Value[i].mat]));
                        wr.SetSlot(i, sd);
                    }
                    var recipe = ScriptableObject.CreateInstance<UMAWardrobeRecipe>();
                    recipe.name = cfg.prefix + "_" + kv.Key;
                    recipe.recipeType = "Wardrobe";
                    recipe.DisplayValue = recipe.name;
                    recipe.wardrobeSlot = kv.Key;
                    recipe.compatibleRaces = new List<string> { race.raceName };
                    recipe.Save(wr);
                    Save(recipe, cfg.folder, recipe.name + ".asset");
                    recipes.Add(recipe);
                    log.Add($"wardrobe {recipe.name}: slot '{kv.Key}', {kv.Value.Count} slots");
                }

                bool changed = false;
                foreach (string w in new[] { "Face", "Hair", "Accessory" })
                    if (!race.wardrobeSlots.Contains(w)) { race.wardrobeSlots.Add(w); changed = true; }
                if (changed) { EditorUtility.SetDirty(race); log.Add("race wardrobe slots now: " + string.Join(",", race.wardrobeSlots)); }

                AssetDatabase.SaveAssets();
                UMAAssetIndexer indexer = UMAAssetIndexer.Instance;
                foreach (var l in slotsByRole.Values) foreach (var s in l) indexer.EvilAddAsset(typeof(SlotDataAsset), s.slot);
                foreach (var m in umaMats.Values) indexer.EvilAddAsset(typeof(UMAMaterial), m);
                foreach (var o in overlays.Values) indexer.EvilAddAsset(typeof(OverlayDataAsset), o);
                foreach (var r in recipes) indexer.EvilAddAsset(typeof(UMAWardrobeRecipe), r);
                indexer.ForceSave();
                AssetDatabase.SaveAssets();
                log.Add("indexed slots, overlays, materials, recipes");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(rig);
            }
            return string.Join("\n", log);
        }

        private static string ObjectName(Config cfg) => "UMA_" + cfg.model;

        public static string Spawn(string model, float x, float z, bool withController = true, string faceFrom = null, string hairFrom = null)
        {
            Config cfg = For(model);
            if (cfg == null) return "ERROR: unknown model '" + model + "'";
            string raceFolder = cfg.head ? PilotBuilder.Folder : cfg.folder;
            RaceData race = AssetDatabase.LoadAssetAtPath<RaceData>(raceFolder + "/" + cfg.race + ".asset");
            if (race == null) return "ERROR: race missing, run model_build (or pilot_build for the female body) first";
            GameObject old = GameObject.Find(ObjectName(cfg));
            if (old != null) UnityEngine.Object.DestroyImmediate(old);

            var go = new GameObject(ObjectName(cfg));
            go.transform.position = new Vector3(x, 0f, z);
            Undo.RegisterCreatedObjectUndo(go, "Spawn UMA " + model);
            var avatar = go.AddComponent<DynamicCharacterAvatar>();
            avatar.predefinedDNA = new UMAPredefinedDNA();
            avatar.editorTimeGeneration = true;
            avatar.loadBlendShapes = true;
            avatar.loadOnlyUsedBlendshapes = false;
            avatar.activeRace.name = race.raceName;
            avatar.activeRace.data = race;

            var log = new List<string> { $"created '{go.name}' at {go.transform.position}" };
            avatar.preloadWardrobeRecipes.loadDefaultRecipes = true;
            string facePrefix = string.IsNullOrEmpty(faceFrom) ? cfg.prefix : faceFrom;
            string hairPrefix = string.IsNullOrEmpty(hairFrom) ? cfg.prefix : hairFrom;
            if (cfg.head) log.Add($"face from {facePrefix}, hair from {hairPrefix}");
            var wantedList = cfg.head
                ? new List<string> { PilotBuilder.Folder + "/" + PilotBuilder.DressRecipeName + ".asset", cfg.folder + "/" + facePrefix + "_Face.asset", cfg.folder + "/" + hairPrefix + "_Hair.asset" }
                : new List<string> { cfg.folder + "/" + cfg.model + "_Hair.asset" };
            string accessory = cfg.folder + "/" + cfg.prefix + "_Accessory.asset";
            if (cfg.head && AssetDatabase.LoadAssetAtPath<UMAWardrobeRecipe>(accessory) != null) { wantedList.Add(accessory); log.Add("wearing own accessory: " + cfg.prefix + "_Accessory"); }
            string[] wanted = wantedList.ToArray();
            foreach (string path in wanted)
            {
                var wr = AssetDatabase.LoadAssetAtPath<UMAWardrobeRecipe>(path);
                if (wr != null) avatar.preloadWardrobeRecipes.recipes.Add(new DynamicCharacterAvatar.WardrobeRecipeListItem(wr));
                else log.Add("WARNING: wardrobe recipe missing: " + path);
            }

            GameObject original = GameObject.Find(cfg.sceneName ?? cfg.model);
            Animator oa = original != null ? original.GetComponentInChildren<Animator>() : null;
            if (!withController) log.Add("no animator controller (avatar stays in the race T-pose)");
            else if (oa != null && oa.runtimeAnimatorController != null)
            {
                avatar.raceAnimationControllers.defaultAnimationController = oa.runtimeAnimatorController;
                log.Add("animator controller: " + oa.runtimeAnimatorController.name);
            }
            else
            {
                // The male prefabs ship without a controller; borrow the humanoid one the female characters use.
                string[] guids = AssetDatabase.FindAssets("SD_Uniform_UTC_humanoid t:RuntimeAnimatorController");
                if (guids.Length > 0)
                {
                    var c = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AssetDatabase.GUIDToAssetPath(guids[0]));
                    avatar.raceAnimationControllers.defaultAnimationController = c;
                    log.Add("model has no controller; borrowed " + c.name + " (humanoid, drives bones by human mapping)");
                }
                else log.Add("WARNING: no animator controller available");
            }

            avatar.GenerateNow();
            UMAData d = avatar.umaData;
            if (d == null) { log.Add("ERROR: no UMAData after generation"); return string.Join("\n", log); }
            foreach (SkinnedMeshRenderer r in d.GetRenderers())
                log.Add($"  {r.name}: verts={r.sharedMesh.vertexCount} subs={r.sharedMesh.subMeshCount} blendShapes={r.sharedMesh.blendShapeCount} mats={string.Join("+", r.sharedMaterials.Select(m => m != null ? m.name : "null"))}");
            Selection.activeGameObject = go;
            return string.Join("\n", log);
        }

        private static Vector3[] World(SkinnedMeshRenderer r, Vector3 offset)
        {
            var m = new Mesh();
            r.BakeMesh(m, true);
            Matrix4x4 l2w = r.transform.localToWorldMatrix;
            Vector3[] v = m.vertices;
            for (int i = 0; i < v.Length; i++) v[i] = l2w.MultiplyPoint3x4(v[i]) - offset;
            UnityEngine.Object.DestroyImmediate(m);
            return v;
        }

        private static (float mean, float max, int over1, int over5) Stats(Vector3[] a, Vector3[] b)
        {
            float sum = 0f, max = 0f; int o1 = 0, o5 = 0;
            foreach (Vector3 p in a)
            {
                float best = float.MaxValue;
                foreach (Vector3 q in b) { float d = (p - q).sqrMagnitude; if (d < best) best = d; }
                best = Mathf.Sqrt(best) * 1000f;
                sum += best; if (best > max) max = best; if (best > 1f) o1++; if (best > 5f) o5++;
            }
            return (sum / Mathf.Max(1, a.Length), max, o1, o5);
        }

        public static string Compare(string model, string shape)
        {
            Config cfg = For(model);
            if (cfg == null) return "ERROR: unknown model '" + model + "'";
            GameObject go = GameObject.Find(ObjectName(cfg));
            if (go == null) return "ERROR: spawn the avatar first (model_spawn)";
            var log = new List<string>();
            GameObject posed = null;
            try
            {
                var avatar = go.GetComponent<DynamicCharacterAvatar>();
                SkinnedMeshRenderer[] gens = avatar.umaData.GetRenderers();
                posed = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(cfg.fbx));
                PilotBuilder.PoseRig(posed, (AssetImporter.GetAtPath(cfg.fbx) as ModelImporter).humanDescription);
                SkinnedMeshRenderer[] origs = posed.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(s => s.sharedMesh != null).ToArray();
                // Head models share the female body, so only the original's face/eye/hair meshes are comparable.
                if (cfg.head) origs = origs.Where(s => !s.name.ToLowerInvariant().Contains("body")).ToArray();

                Func<IEnumerable<SkinnedMeshRenderer>, Vector3, Vector3[]> cloud = (rs, off) => rs.SelectMany(r => World(r, off)).ToArray();
                Vector3[] g0 = cloud(gens, go.transform.position), o0 = cloud(origs, Vector3.zero);
                var a = Stats(g0, o0); var b = Stats(o0, g0);
                log.Add($"neutral: generated {g0.Length} verts (whole avatar) vs original {(cfg.head ? "head parts" : "avatar")} {o0.Length} verts");
                if (!cfg.head) log.Add($"  generated->original mean={a.mean:F3}mm max={a.max:F2}mm >1mm={a.over1} >5mm={a.over5}");
                log.Add($"  original->generated mean={b.mean:F3}mm max={b.max:F2}mm >1mm={b.over1} >5mm={b.over5}");
                if (b.over1 > 0)
                {
                    foreach (SkinnedMeshRenderer r in origs)
                    {
                        Vector3[] pv = World(r, Vector3.zero);
                        var ps = Stats(pv, g0);
                        log.Add($"    original mesh {r.name} ({pv.Length} v): to generated mean={ps.mean:F3}mm max={ps.max:F2}mm >1mm={ps.over1}");
                    }
                }

                // Blend shape test: apply the same named shape on both sides and compare. Names differ per model ("face.MTH_a" or "MTH_a").
                Func<SkinnedMeshRenderer, string> resolve = r =>
                {
                    for (int i = 0; i < r.sharedMesh.blendShapeCount; i++)
                    {
                        string n = r.sharedMesh.GetBlendShapeName(i);
                        if (n == shape || n.EndsWith("." + shape)) return n;
                    }
                    return null;
                };
                SkinnedMeshRenderer og = origs.FirstOrDefault(s => resolve(s) != null);
                SkinnedMeshRenderer gg = gens.FirstOrDefault(s => resolve(s) != null);
                string origShape = og != null ? resolve(og) : null, genShape = gg != null ? resolve(gg) : null;
                int genCount = gens.Sum(s => s.sharedMesh.blendShapeCount);
                log.Add($"blend shapes: generated total={genCount}; original has '{shape}'={(og != null ? origShape : "no")}; generated has '{shape}'={(gg != null ? genShape : "no")}");
                if (genCount > 0) log.Add("  generated shape names: " + string.Join(",", Enumerable.Range(0, Math.Min(6, gens.First(s => s.sharedMesh.blendShapeCount > 0).sharedMesh.blendShapeCount)).Select(i => gens.First(s => s.sharedMesh.blendShapeCount > 0).sharedMesh.GetBlendShapeName(i))));
                if (og != null && gg != null)
                {
                    og.SetBlendShapeWeight(og.sharedMesh.GetBlendShapeIndex(origShape), 100f);
                    gg.SetBlendShapeWeight(gg.sharedMesh.GetBlendShapeIndex(genShape), 100f);
                    Vector3[] g1 = cloud(gens, go.transform.position), o1 = cloud(origs, Vector3.zero);
                    var same = Stats(o1, g1);
                    var moved = Stats(o1, o0);
                    log.Add($"with '{shape}'=100: original(with shape)->generated(with shape) mean={same.mean:F3}mm max={same.max:F2}mm >1mm={same.over1}");
                    log.Add($"  original(with shape)->original(neutral) mean={moved.mean:F3}mm max={moved.max:F2}mm  (larger = the shape really moved the mesh)");
                    og.SetBlendShapeWeight(og.sharedMesh.GetBlendShapeIndex(origShape), 0f);
                    gg.SetBlendShapeWeight(gg.sharedMesh.GetBlendShapeIndex(genShape), 0f);
                }
            }
            catch (Exception e) { log.Add("EXCEPTION " + e.GetType().Name + ": " + e.Message + "\n" + e.StackTrace); }
            finally { if (posed != null) UnityEngine.Object.DestroyImmediate(posed); }
            return string.Join("\n", log);
        }
    }
}
