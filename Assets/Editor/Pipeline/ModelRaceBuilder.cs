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
        // Character settings now live in CharacterCatalog (data); this is the lookup the builder uses.
        public static CharacterCatalog.Character For(string model) => CharacterCatalog.Instance.Find(model);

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
            CharacterCatalog.Character cfg = For(model);
            if (cfg == null) return "ERROR: unknown model '" + model + "' (not in " + CharacterCatalog.DefaultPath + ")";
            if (cfg.head) return BuildHead(cfg);
            var log = new List<string>();
            AssetUtil.EnsureFolder(cfg.folder);

            GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(cfg.SourcePath);
            var importer = AssetImporter.GetAtPath(cfg.SourcePath) as ModelImporter;
            if (src == null || importer == null) return "ERROR: cannot load " + cfg.SourcePath;
            HumanDescription hd = importer.humanDescription;
            var matMap = MaterialMap(cfg);

            GameObject rig = RigCopy(src, hd, out Transform global, out Transform reference);
            if (rig == null) return "ERROR: no skeleton root under the model";
            try
            {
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
                extras.AddRange(ColliderHelperBones.Add(rig, SpringBoneStep.RaceSetupPath(cfg.folder, cfg.race), cfg.SceneName, log));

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
                    SlotSpace.ToRootSpace(mesh, global.worldToLocalMatrix * smr.transform.localToWorldMatrix);

                    string matKey = material.name;
                    Overlay(material, cfg.folder, umaMats, overlays);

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
                AssetUtil.Save(baseText, cfg.folder, baseText.name + ".asset");

                RaceData race = SaveRace(cfg.folder, cfg.race, hd, reference.name, baseText, new List<string> { "None", "Hair" }, log);
                if (race == null) return string.Join("\n", log);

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
                    AssetUtil.Save(hairRecipe, cfg.folder, hairRecipe.name + ".asset");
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

        // Instance of the model with Global/Position inserted above its skeleton root, posed to the humanoid T-pose.
        internal static GameObject RigCopy(GameObject src, HumanDescription hd, out Transform global, out Transform reference)
        {
            GameObject rig = UnityEngine.Object.Instantiate(src);
            rig.name = "RigCopy";
            reference = null;
            global = null;
            for (int i = 0; i < rig.transform.childCount; i++)
            {
                Transform c = rig.transform.GetChild(i);
                if (c.GetComponent<SkinnedMeshRenderer>() == null && c.childCount > 0) { reference = c; break; }
            }
            if (reference == null) { UnityEngine.Object.DestroyImmediate(rig); return null; }
            global = new GameObject("Global").transform;
            var position = new GameObject("Position").transform;
            global.SetParent(rig.transform, false);
            position.SetParent(global, false);
            reference.SetParent(position, true);
            PilotBuilder.PoseRig(rig, hd);
            return rig;
        }

        // UMA material and overlay drawing a material as-is, created once per material name in the folder.
        // sharedFolder: an overlay of the same name there (the body's, drawn with the same material) is reused.
        internal static OverlayDataAsset Overlay(Material material, string folder, Dictionary<string, UMAMaterial> umaMats, Dictionary<string, OverlayDataAsset> overlays, string sharedFolder = null)
        {
            if (overlays.TryGetValue(material.name, out OverlayDataAsset existing)) return existing;
            var shared = sharedFolder != null ? AssetDatabase.LoadAssetAtPath<OverlayDataAsset>(sharedFolder + "/Overlay_" + material.name + ".asset") : null;
            if (shared != null && shared.material != null)
            {
                umaMats[material.name] = shared.material;
                return overlays[material.name] = shared;
            }
            var um = ScriptableObject.CreateInstance<UMAMaterial>();
            um.name = "UMAMat_" + material.name;
            // A rebuild keeps tint_convert's work: a UMA material already drawing the tintable twin stays on it.
            var prior = AssetDatabase.LoadAssetAtPath<UMAMaterial>(folder + "/" + um.name + ".asset");
            bool tinted = prior != null && TintableMaterials.IsTintable(prior.material);
            um.material = tinted ? TintableMaterials.TintableFor(material) ?? material : material;
            um.materialType = UMAMaterial.MaterialType.UseExistingMaterial;
            um.channels = new UMAMaterial.MaterialChannel[0];
            umaMats[material.name] = um = AssetUtil.Save(um, folder, um.name + ".asset");
            var ov = ScriptableObject.CreateInstance<OverlayDataAsset>();
            ov.name = "Overlay_" + material.name;
            ov.material = um;
            ov.materialName = um.name;
            ov.textureList = new Texture[0];
            ov.textureNames = new string[0];
            ov.overlayBlend = new OverlayDataAsset.OverlayBlend[0];
            return overlays[material.name] = AssetUtil.Save(ov, folder, ov.name + ".asset");
        }

        // Race with the model's humanoid T-pose; Global/Position are inserted above the skeleton root as in the rig copy.
        internal static RaceData SaveRace(string folder, string raceName, HumanDescription hd, string referenceName, UMATextRecipe baseRecipe, List<string> wardrobeSlots, List<string> log)
        {
            var race = ScriptableObject.CreateInstance<RaceData>();
            race.name = raceName;
            race._oldRaceName = raceName;
            race.baseRaceRecipe = baseRecipe;
            race.wardrobeSlots = wardrobeSlots;
            race.useNewDNA = false;
            race.FixupRotations = false;
            race.umaTarget = RaceData.UMATarget.Humanoid;

            HumanDescription desc = hd;
            var skeleton = new List<SkeletonBone>(desc.skeleton);
            int refIndex = skeleton.FindIndex(s => s.name == referenceName);
            if (refIndex < 0) { log.Add("ERROR: " + referenceName + " not in the humanoid skeleton list"); return null; }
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
            tpose.name = raceName + "_TPose";
            AssetUtil.Save(tpose, folder, tpose.name + ".asset");
            race.TPose = tpose;
            FaceStyleBuilder.AttachTo(race, raceName);
            BodyStyleBuilder.AttachTo(race, raceName);
            race = AssetUtil.Save(race, folder, raceName + ".asset");
            log.Add($"race {raceName}: humanBones={desc.human.Length} skeletonBones={desc.skeleton.Length} entriesBeforeGlobal={desc.skeleton.ToList().FindIndex(s => s.name == "Global")}");
            return race;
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
        internal static Mesh Compact(Mesh src, Vector3[] verts, Vector3[] normals, Vector4[] tangents, BoneWeight[] bw, int[] tris, string name, Matrix4x4[] bind)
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

        // Materials per mesh. The scene original wins over the project prefabs: a mesh can be in several prefabs with
        // other materials (SD Unity-chan's 3D-as-2D variant), and the avatar has to look like the original it is compared with.
        internal static Dictionary<string, Material[]> MaterialMap(CharacterCatalog.Character cfg)
        {
            var map = BodyShapeComparer.BuildMaterialMap();
            GameObject original = GameObject.Find(cfg.SceneName);
            if (original != null)
                foreach (var smr in original.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                    if (smr.sharedMesh != null) map[BodyShapeComparer.MeshKey(smr.sharedMesh)] = smr.sharedMaterials;
            return map;
        }

        // Face/eyes and hair of one character as two wardrobe items (slots "Face" and "Hair") on the existing body race.
        // One UMA slot per submesh, because the submeshes use different materials (outline on/off, culling off).
        private static string BuildHead(CharacterCatalog.Character cfg)
        {
            var log = new List<string>();
            AssetUtil.EnsureFolder(cfg.folder);
            CharacterCatalog.SharedBody body = CharacterCatalog.Instance.BodyFor(cfg);
            if (body == null) return "ERROR: no shared body with race " + cfg.race + " in " + CharacterCatalog.DefaultPath;
            string buildCommand = body.outfitPerCharacter ? "body_build" : "pilot_build";
            RaceData race = AssetDatabase.LoadAssetAtPath<RaceData>(body.folder + "/" + cfg.race + ".asset");
            if (race == null) return "ERROR: body race " + cfg.race + " missing, run " + buildCommand + " first";
            GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(cfg.SourcePath);
            var importer = AssetImporter.GetAtPath(cfg.SourcePath) as ModelImporter;
            if (src == null || importer == null) return "ERROR: cannot load " + cfg.SourcePath;
            HumanDescription hd = importer.humanDescription;
            var matMap = MaterialMap(cfg);
            bool ownOutfit = CharacterCatalog.Instance.OwnOutfit(cfg);

            GameObject rig = RigCopy(src, hd, out Transform global, out Transform reference);
            if (rig == null) return "ERROR: no skeleton root under the model";
            try
            {
                var byName = rig.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
                Transform head = byName[hd.human.First(h => h.humanName == "Head").boneName];

                // UMA keeps one shared skeleton. A bone name already in the race T-pose is forced to the race's rest pose, so a head whose
                // same-named bone rests elsewhere (Akaza's J_L_HairSide_00 vs Utc's) would deform. Prefix those bones and their children.
                var tposeAsset = AssetDatabase.LoadAssetAtPath<UmaTPose>(body.folder + "/" + cfg.race + "_TPose.asset");
                if (tposeAsset == null) return "ERROR: race T-pose missing, run " + buildCommand + " first";
                tposeAsset.DeSerialize();
                var restByName = new Dictionary<string, SkeletonBone>();
                foreach (SkeletonBone sb in tposeAsset.boneInfo) restByName[sb.name] = sb;
                // Jaw is left out on purpose: some files map it to a hair bone (Akaza: J_L_HairFront_00) and the race has no jaw.
                var humanNames = new HashSet<string>(hd.human.Where(h => h.humanName != "Jaw").Select(h => h.boneName));
                var headBones = new HashSet<Transform>(rig.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                    .Where(s => s.sharedMesh != null && (PartRole(s.name) != null || ownOutfit)).SelectMany(s => s.bones).Where(b => b != null));
                var toRename = new HashSet<Transform>();
                foreach (Transform t in headBones)
                {
                    if (humanNames.Contains(t.name) || !restByName.TryGetValue(t.name, out SkeletonBone rest)) continue;
                    if ((t.localPosition - rest.position).magnitude <= 0.0005f && Quaternion.Angle(t.localRotation, rest.rotation) <= 0.1f) continue;
                    foreach (Transform d in t.GetComponentsInChildren<Transform>(true)) if (!humanNames.Contains(d.name)) toRename.Add(d);
                }
                foreach (Transform t in toRename) t.name = cfg.prefix + "_" + t.name;
                if (toRename.Count > 0) log.Add($"{toRename.Count} bones rest differently from the race T-pose and were renamed with prefix '{cfg.prefix}_': {string.Join(", ", toRename.Select(t => t.name).Take(8))}{(toRename.Count > 8 ? ", ..." : "")}");

                var hairHelpers = ColliderHelperBones.Add(rig, SpringBoneStep.HairSetupPath(cfg), cfg.SceneName, log);

                var umaMats = new Dictionary<string, UMAMaterial>();
                var overlays = new Dictionary<string, OverlayDataAsset>();
                var slotsByRole = new Dictionary<string, List<(SlotDataAsset slot, string mat)>>();
                var hides = new Dictionary<string, List<MeshHideAsset>>();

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
                    if (role == "Hair") bones = bones.Concat(hairHelpers).ToArray();
                    Matrix4x4[] bind = bones.Select(b => b.worldToLocalMatrix * smr.transform.localToWorldMatrix).ToArray();

                    for (int s = 0; s < srcMesh.subMeshCount; s++)
                    {
                        int[] tris = srcMesh.GetTriangles(s);
                        if (tris.Length == 0) continue;
                        Material material = mats[Mathf.Min(s, mats.Length - 1)];
                        if (material == null) { log.Add($"WARNING: {smr.name} submesh {s} has no material, skipped"); continue; }

                        string slotName = cfg.prefix + "_" + PartName(smr.name) + (srcMesh.subMeshCount > 1 ? "_" + s : "");
                        Mesh mesh = Compact(srcMesh, verts, normals, tangents, bw, tris, slotName + "_Mesh", bind);
                        SlotSpace.ToRootSpace(mesh, global.worldToLocalMatrix * smr.transform.localToWorldMatrix);
                        AddSlot(role, slotName, mesh, bones, material);
                    }
                }

                if (ownOutfit)
                {
                    SkinnedMeshRenderer bodySmr = rig.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(s => s.sharedMesh != null && Role(s.name) == "Body");
                    if (bodySmr == null) log.Add("WARNING: no *_body mesh, no outfit built");
                    else
                    {
                        Mesh srcMesh = bodySmr.sharedMesh;
                        Material[] mats = matMap.TryGetValue(BodyShapeComparer.MeshKey(srcMesh), out Material[] pm) ? pm : bodySmr.sharedMaterials;
                        ClothedBodyBuilder.Cut cut = ClothedBodyBuilder.CutOutfit(cfg, bodySmr, body, humanNames, log);
                        Transform[] bones = bodySmr.bones;
                        Matrix4x4[] bind = bones.Select(b => b.worldToLocalMatrix * bodySmr.transform.localToWorldMatrix).ToArray();
                        Matrix4x4 toRoot = global.worldToLocalMatrix * bodySmr.transform.localToWorldMatrix;
                        // Submesh of every triangle: a part keeps the original's material per submesh (SD Unity-chan: cloth and skin).
                        var subOf = new int[srcMesh.triangles.Length / 3];
                        var subKey = new Dictionary<(int, int, int), int>();
                        for (int s = 0; s < srcMesh.subMeshCount; s++)
                        {
                            int[] st = srcMesh.GetTriangles(s);
                            for (int t = 0; t < st.Length; t += 3) subKey[(st[t], st[t + 1], st[t + 2])] = s;
                        }
                        void Part(string role, string slotName, int[] tris)
                        {
                            if (tris.Length == 0) return;
                            var bySub = new SortedDictionary<int, List<int>>();
                            for (int t = 0; t < tris.Length; t += 3)
                            {
                                int s = subKey.TryGetValue((tris[t], tris[t + 1], tris[t + 2]), out int k) ? k : 0;
                                if (!bySub.TryGetValue(s, out var l)) bySub[s] = l = new List<int>();
                                l.AddRange(new[] { tris[t], tris[t + 1], tris[t + 2] });
                            }
                            foreach (var kv in bySub)
                            {
                                string name = slotName + (bySub.Count > 1 ? "_" + kv.Key : "");
                                Mesh mesh = Compact(srcMesh, cut.verts, cut.normals, cut.tangents, srcMesh.boneWeights, kv.Value.ToArray(), name + "_Mesh", bind);
                                SlotSpace.ToRootSpace(mesh, toRoot);
                                AddSlot(role, name, mesh, bones, mats[Mathf.Min(kv.Key, mats.Length - 1)]);
                            }
                        }
                        if (cut.ownSkin.Length > 0) log.Add($"WARNING: {cut.ownSkin.Length / 3} skin triangles beyond the race's skin kept in the outfit; run skin_union --race {body.race}, then model_build again");
                        Part("Outfit", cfg.prefix + "_Outfit", cut.outfit.Concat(cut.ownSkin).ToArray());
                        var hideList = new List<MeshHideAsset>();
                        foreach (var (baseSlot, hidden, count) in cut.hiddenBase)
                        {
                            string hideName = cfg.prefix + "_Outfit_Hide_" + baseSlot.slotName;
                            string hidePath = cfg.folder + "/" + hideName + ".asset";
                            if (hidden.Count == 0) { DeleteHide(hidePath); continue; }
                            var hide = ScriptableObject.CreateInstance<MeshHideAsset>();
                            hide.name = hideName;
                            hide.asset = baseSlot;
                            hide.Initialize();
                            var bits = new System.Collections.BitArray(count);
                            foreach (int i in hidden) bits[i] = true;
                            hide.SaveSelection(bits);
                            hideList.Add(AssetUtil.Save(hide, cfg.folder, hide.name + ".asset"));
                        }
                        // Earlier single-slot hide (before one hide per base skin slot).
                        string oldHide = cfg.folder + "/" + cfg.prefix + "_Outfit_HideSkin.asset";
                        DeleteHide(oldHide);
                        if (hideList.Count > 0) hides["Outfit"] = hideList;
                        foreach (var (name, tris) in cut.accessories) Part("Accessory", cfg.prefix + "_" + name, tris);
                        cfg.skinUv = ClothedBodyBuilder.SaveSkinUv(srcMesh, cut.skin, cfg.folder + "/" + cfg.prefix + "_SkinUV.asset");
                        EditorUtility.SetDirty(CharacterCatalog.Instance);
                    }
                }

                // Outfit and accessory slots of an earlier build this one did not make again.
                var made = new HashSet<string>(slotsByRole.Values.SelectMany(l => l).Select(x => AssetDatabase.GetAssetPath(x.slot)));
                foreach (string guid in AssetDatabase.FindAssets("t:SlotDataAsset " + cfg.prefix + "_", new[] { cfg.folder }))
                {
                    string p = AssetDatabase.GUIDToAssetPath(guid);
                    var old = AssetDatabase.LoadAssetAtPath<SlotDataAsset>(p);
                    if (old == null || made.Contains(p) || !old.name.StartsWith(cfg.prefix + "_")) continue;
                    if (old.slotGroup != "Outfit" && old.slotGroup != "Accessory") continue;
                    if (UMAAssetIndexer.Instance.HasAsset<SlotDataAsset>(old.slotName)) UMAAssetIndexer.Instance.RemoveAsset(typeof(SlotDataAsset), old.slotName);
                    log.Add("removed stale slot " + old.name);
                    AssetDatabase.DeleteAsset(p);
                }

                void AddSlot(string role, string slotName, Mesh mesh, Transform[] bones, Material material)
                {
                    Overlay(material, cfg.folder, umaMats, overlays, body.folder);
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
                    log.Add($"slot {slotName}: verts={mesh.vertexCount} tris={mesh.triangles.Length / 3} blendShapes={mesh.blendShapeCount} bones={bones.Length} material={material.name}");
                    UnityEngine.Object.DestroyImmediate(tmp);
                    UnityEngine.Object.DestroyImmediate(mesh);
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
                    recipe.wardrobeSlot = kv.Key == "Outfit" ? "Chest" : kv.Key;
                    recipe.compatibleRaces = new List<string> { race.raceName };
                    recipe.MeshHideAssets = hides.TryGetValue(kv.Key, out var hidden) ? hidden : new List<MeshHideAsset>();
                    recipe.Save(wr);
                    AssetUtil.Save(recipe, cfg.folder, recipe.name + ".asset");
                    recipes.Add(recipe);
                    log.Add($"wardrobe {recipe.name}: slot '{kv.Key}', {kv.Value.Count} slots");
                }

                bool changed = false;
                foreach (string w in new[] { "Chest", "Face", "Hair", "Accessory" })
                    if (!race.wardrobeSlots.Contains(w)) { race.wardrobeSlots.Add(w); changed = true; }
                if (changed) { EditorUtility.SetDirty(race); log.Add("race wardrobe slots now: " + string.Join(",", race.wardrobeSlots)); }

                AssetDatabase.SaveAssets();
                UMAAssetIndexer indexer = UMAAssetIndexer.Instance;
                foreach (var l in slotsByRole.Values) foreach (var s in l) indexer.EvilAddAsset(typeof(SlotDataAsset), s.slot);
                foreach (var m in umaMats.Values) indexer.EvilAddAsset(typeof(UMAMaterial), m);
                foreach (var o in overlays.Values) indexer.EvilAddAsset(typeof(OverlayDataAsset), o);
                foreach (var r in recipes) indexer.EvilAddAsset(typeof(UMAWardrobeRecipe), r);
                foreach (var h in hides.Values.SelectMany(l => l)) indexer.EvilAddAsset(typeof(MeshHideAsset), h);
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

        // Deletes a mesh hide asset left from an earlier build, and its index entry.
        static void DeleteHide(string path)
        {
            var hide = AssetDatabase.LoadAssetAtPath<MeshHideAsset>(path);
            if (hide == null) return;
            if (UMAAssetIndexer.Instance.HasAsset<MeshHideAsset>(hide.name)) UMAAssetIndexer.Instance.RemoveAsset(typeof(MeshHideAsset), hide.name);
            AssetDatabase.DeleteAsset(path);
        }

        private static string ObjectName(CharacterCatalog.Character cfg) => "UMA_" + cfg.model;

        public static string Spawn(string model, float x, float z, bool withController = true, string faceFrom = null, string hairFrom = null, bool style = false, string outfitName = null)
        {
            CharacterCatalog.Character cfg = For(model);
            if (cfg == null) return "ERROR: unknown model '" + model + "'";
            CharacterCatalog.SharedBody body = CharacterCatalog.Instance.BodyFor(cfg);
            if (cfg.head && body == null) return "ERROR: no shared body with race " + cfg.race;
            string raceFolder = cfg.head ? body.folder : cfg.folder;
            RaceData race = AssetDatabase.LoadAssetAtPath<RaceData>(raceFolder + "/" + cfg.race + ".asset");
            if (race == null) return "ERROR: race missing, run model_build (or pilot_build / body_build for the shared body) first";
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
            string outfit = cfg.folder + "/" + cfg.prefix + "_Outfit.asset";
            if (cfg.head && AssetDatabase.LoadAssetAtPath<UMAWardrobeRecipe>(outfit) == null) outfit = body.folder + "/" + body.dressRecipe + ".asset";
            if (cfg.head && !string.IsNullOrEmpty(outfitName)) { outfit = body.folder + "/" + outfitName + ".asset"; log.Add("wearing shared outfit " + outfitName); }
            string facePath = cfg.folder + "/" + facePrefix + "_Face.asset";
            FaceStyleSet styleSet = null;
            if (style && cfg.head)
            {
                // Merged face of the race (sd face_build) with the face character's textures and DNA preset.
                CharacterCatalog.Character fc = CharacterCatalog.Instance.characters.FirstOrDefault(c => c.head && c.prefix == facePrefix) ?? cfg;
                styleSet = AssetDatabase.LoadAssetAtPath<FaceStyleSet>(FaceStyleBuilder.SetPath(cfg.race));
                FaceStyleSet.Preset preset = styleSet != null ? styleSet.Find(fc.model) : null;
                if (preset == null) { log.Add("WARNING: no face style preset for " + fc.model + " (run face_build)"); styleSet = null; }
                else
                {
                    facePath = FaceStyleBuilder.RecipePath(fc);
                    // Kept so builds that reset DNA to the race defaults (GenerateNow) apply the preset again.
                    avatar.keepPredefinedDNA = true;
                    for (int k = 0; k < styleSet.dnaNames.Length; k++) avatar.predefinedDNA.PreloadValues.Add(new DnaValue(styleSet.dnaNames[k], preset.dna[k]));
                    log.Add($"style face of {fc.model} on {styleSet.baseModel}'s mesh: " + string.Join(" ", styleSet.dnaNames.Select((n, k) => $"{n}={preset.dna[k]:0.000}")));
                }
            }
            // The race's skin in this character's body shape (sd body_style_build).
            FaceStyleSet bodySet = cfg.head ? AssetDatabase.LoadAssetAtPath<FaceStyleSet>(BodyStyleBuilder.SetPath(cfg.race)) : null;
            FaceStyleSet.Preset bodyPreset = bodySet != null ? bodySet.Find(cfg.model) : null;
            if (bodyPreset != null)
            {
                avatar.keepPredefinedDNA = true;
                for (int k = 0; k < bodySet.dnaNames.Length; k++) avatar.predefinedDNA.PreloadValues.Add(new DnaValue(bodySet.dnaNames[k], bodyPreset.dna[k]));
                log.Add($"body style of {cfg.model} on {bodySet.baseModel}'s skin: " + string.Join(" ", bodySet.dnaNames.Select((n, k) => $"{n}={bodyPreset.dna[k]:0.000}")));
            }
            var wantedList = cfg.head
                ? new List<string> { outfit, facePath, cfg.folder + "/" + hairPrefix + "_Hair.asset" }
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

            GameObject original = GameObject.Find(cfg.SceneName);
            var source = go.AddComponent<CharacterSource>();
            source.model = cfg.model;
            source.original = original;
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

            FaceStyleCorrectives correctives = styleSet != null ? go.AddComponent<FaceStyleCorrectives>() : null;
            avatar.GenerateNow();
            UMAData d = avatar.umaData;
            if (d == null) { log.Add("ERROR: no UMAData after generation"); return string.Join("\n", log); }
            if (styleSet != null)
            {
                Dictionary<string, DnaSetter> dna = avatar.GetDNA();
                log.Add("style DNA after build: " + string.Join(" ", styleSet.dnaNames.Select(n => dna.TryGetValue(n, out DnaSetter s) ? $"{n}={s.Get():0.000}" : n + "=MISSING")));
            }
            if (bodyPreset != null)
            {
                Dictionary<string, DnaSetter> dna = avatar.GetDNA();
                log.Add("body DNA after build: " + string.Join(" ", bodySet.dnaNames.Select(n => dna.TryGetValue(n, out DnaSetter s) ? $"{n}={s.Get():0.000}" : n + "=MISSING")));
            }
            if (correctives != null) { correctives.Rebuild(); log.Add($"expression correctives linked: {correctives.LinkCount}"); }
            foreach (SkinnedMeshRenderer r in d.GetRenderers())
                log.Add($"  {r.name}: verts={r.sharedMesh.vertexCount} subs={r.sharedMesh.subMeshCount} blendShapes={r.sharedMesh.blendShapeCount} mats={string.Join("+", r.sharedMaterials.Select(m => m != null ? m.name : "null"))}");
            // Tintable avatars get the original model's colours at creation.
            OriginalTintMatcher.Match(avatar, log);
            SpringBoneStep.Attach(avatar, log);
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

        // Distance from each point to the closest point of the triangles (only triangles near the points' bounds are searched).
        // Unlike Stats this is 0 for a surface that matches with a different tessellation (the merged style face).
        private static (float mean, float max, int over1) SurfaceStats(Vector3[] pts, Vector3[] verts, int[] tris)
        {
            var bounds = new Bounds(pts[0], Vector3.zero);
            foreach (Vector3 p in pts) bounds.Encapsulate(p);
            bounds.Expand(0.04f);
            var near = Enumerable.Range(0, tris.Length / 3).Where(t => bounds.Contains(verts[tris[t * 3]])).ToArray();
            float sum = 0f, max = 0f; int o1 = 0;
            foreach (Vector3 p in pts)
            {
                float best = float.MaxValue;
                foreach (int t in near)
                {
                    Vector3 a = verts[tris[t * 3]], b = verts[tris[t * 3 + 1]], c = verts[tris[t * 3 + 2]];
                    Vector3 w = FaceStyleBuilder.ClosestBary(p, a, b, c);
                    float d = (a * w.x + b * w.y + c * w.z - p).sqrMagnitude;
                    if (d < best) best = d;
                }
                best = Mathf.Sqrt(best) * 1000f;
                sum += best; if (best > max) max = best; if (best > 1f) o1++;
            }
            return (sum / Mathf.Max(1, pts.Length), max, o1);
        }

        private static (Vector3[] verts, int[] tris) Surface(IEnumerable<SkinnedMeshRenderer> rs, Vector3 offset)
        {
            var verts = new List<Vector3>(); var tris = new List<int>();
            foreach (SkinnedMeshRenderer r in rs)
            {
                int o = verts.Count;
                verts.AddRange(World(r, offset));
                tris.AddRange(r.sharedMesh.triangles.Select(i => i + o));
            }
            return (verts.ToArray(), tris.ToArray());
        }

        public static string Compare(string model, string shape)
        {
            CharacterCatalog.Character cfg = For(model);
            if (cfg == null) return "ERROR: unknown model '" + model + "'";
            GameObject go = GameObject.Find(ObjectName(cfg));
            if (go == null) return "ERROR: spawn the avatar first (model_spawn)";
            var log = new List<string>();
            GameObject posed = null;
            try
            {
                var avatar = go.GetComponent<DynamicCharacterAvatar>();
                SkinnedMeshRenderer[] gens = avatar.umaData.GetRenderers();
                posed = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(cfg.SourcePath));
                PilotBuilder.PoseRig(posed, (AssetImporter.GetAtPath(cfg.SourcePath) as ModelImporter).humanDescription);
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
                    var surf = Surface(gens, go.transform.position);
                    foreach (SkinnedMeshRenderer r in origs)
                    {
                        Vector3[] pv = World(r, Vector3.zero);
                        var ps = Stats(pv, g0);
                        var ss = SurfaceStats(pv, surf.verts, surf.tris);
                        log.Add($"    original mesh {r.name} ({pv.Length} v): to generated mean={ps.mean:F3}mm max={ps.max:F2}mm >1mm={ps.over1}; to generated surface mean={ss.mean:F3}mm max={ss.max:F2}mm >1mm={ss.over1}");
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
                    go.GetComponent<FaceStyleCorrectives>()?.Rebuild();
                    Vector3[] g1 = cloud(gens, go.transform.position), o1 = cloud(origs, Vector3.zero);
                    var same = Stats(o1, g1);
                    var moved = Stats(o1, o0);
                    log.Add($"with '{shape}'=100: original(with shape)->generated(with shape) mean={same.mean:F3}mm max={same.max:F2}mm >1mm={same.over1}");
                    var gs = Surface(gens, go.transform.position);
                    Vector3[] ov = World(og, Vector3.zero);
                    var sameSurf = SurfaceStats(ov, gs.verts, gs.tris);
                    log.Add($"  original {og.name}(with shape)->generated surface(with shape) mean={sameSurf.mean:F3}mm max={sameSurf.max:F2}mm >1mm={sameSurf.over1}");
                    log.Add($"  original(with shape)->original(neutral) mean={moved.mean:F3}mm max={moved.max:F2}mm  (larger = the shape really moved the mesh)");
                    og.SetBlendShapeWeight(og.sharedMesh.GetBlendShapeIndex(origShape), 0f);
                    gg.SetBlendShapeWeight(gg.sharedMesh.GetBlendShapeIndex(genShape), 0f);
                    go.GetComponent<FaceStyleCorrectives>()?.Rebuild();
                }
            }
            catch (Exception e) { log.Add("EXCEPTION " + e.GetType().Name + ": " + e.Message + "\n" + e.StackTrace); }
            finally { if (posed != null) UnityEngine.Object.DestroyImmediate(posed); }
            return string.Join("\n", log);
        }
    }
}
