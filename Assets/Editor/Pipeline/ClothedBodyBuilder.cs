using System.Collections.Generic;
using System.Linq;
using UMA;
using UMA.CharacterSystem;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Shared body race from a model whose body is one clothed mesh with one material (the male bodies). The exposed skin,
    // found by texture colour against the face skin, is the race's base slot. Every character on the body wears its own
    // body minus the triangles lying on that skin as its outfit (CutOutfit, used by ModelRaceBuilder.BuildHead).
    public static class ClothedBodyBuilder
    {
        public class Cut
        {
            public Vector3[] verts, normals;
            public Vector4[] tangents;
            // skin: drawn by the race's skin. ownSkin: skin where the race has none (becomes a union slot, skin_union).
            public int[] outfit = new int[0], skin = new int[0], ownSkin = new int[0];
            public List<(string name, int[] tris)> accessories = new List<(string, int[])>();
            // Per base skin slot of the race: the triangles this character has no skin on (under its sleeves), hidden while the outfit is worn.
            public List<(SlotDataAsset slot, List<int> hidden, int triangles)> hiddenBase = new List<(SlotDataAsset, List<int>, int)>();
        }

        // Vertices closer than Weld are one point (accessory islands). Radius: the union planner's same-surface distance (repack_plan).
        const float Weld = 0.00005f;
        internal const float Radius = 0.008f;

        public static string Build(CharacterCatalog.SharedBody body)
        {
            var log = new List<string>();
            if (body == null || !body.outfitPerCharacter) return "ERROR: not a clothed shared body (outfitPerCharacter)";
            CharacterCatalog.Character baseCfg = CharacterCatalog.Instance.BaseOf(body);
            if (baseCfg == null) return "ERROR: no catalog character with scene name " + body.sceneName;
            var importer = AssetImporter.GetAtPath(body.SourcePath) as ModelImporter;
            if (body.source == null || importer == null) return "ERROR: cannot load " + body.SourcePath;
            HumanDescription hd = importer.humanDescription;
            AssetUtil.EnsureFolder(body.folder);

            GameObject rig = ModelRaceBuilder.RigCopy(body.source, hd, out Transform global, out Transform reference);
            if (rig == null) return "ERROR: no skeleton root under " + body.SourcePath;
            try
            {
                var byName = rig.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
                SkinnedMeshRenderer bodySmr = BodyRenderer(rig);
                if (bodySmr == null) return "ERROR: no *_body mesh in " + body.SourcePath;
                var matMap = ModelRaceBuilder.MaterialMap(baseCfg);
                Material material = MaterialOf(matMap, bodySmr);
                Bake(bodySmr, out Vector3[] verts, out Vector3[] normals, out Vector4[] tangents);
                // The race's skin is the base character's skin by the union rules, the same classification CutOutfit uses.
                bool[] skinV = BodyStyleBuilder.SkinVertices(baseCfg, log);
                if (skinV == null || skinV.Length != bodySmr.sharedMesh.vertexCount) return string.Join("\n", log) + "\nERROR: no skin classification of " + bodySmr.name;
                int[] skin = BodyStyleBuilder.AllSkinTriangles(bodySmr.sharedMesh.triangles, skinV);
                if (skin.Length == 0) return string.Join("\n", log) + "\nERROR: no skin found on the body";

                // Every human bone stays in the skeleton, also those the skin does not use (legs under the outfit, eyes).
                var human = new HashSet<string>(hd.human.Where(h => h.humanName != "Jaw").Select(h => h.boneName));
                var bones = new List<Transform>(bodySmr.bones);
                foreach (string hb in human)
                    if (!bones.Any(b => b != null && b.name == hb) && byName.TryGetValue(hb, out Transform t)) bones.Add(t);
                bones.AddRange(ColliderHelperBones.Add(rig, SpringBoneStep.RaceSetupPath(body.folder, body.race), body.sceneName, log));
                Transform[] allBones = bones.ToArray();
                BoneWeight[] weights = ToHumanBones(bodySmr.sharedMesh.boneWeights, allBones, human, log);
                Matrix4x4[] bind = allBones.Select(b => b.worldToLocalMatrix * bodySmr.transform.localToWorldMatrix).ToArray();
                Mesh mesh = ModelRaceBuilder.Compact(bodySmr.sharedMesh, verts, normals, tangents, weights, skin, body.race + "_Skin_Mesh", bind);
                SlotSpace.ToRootSpace(mesh, global.worldToLocalMatrix * bodySmr.transform.localToWorldMatrix);

                var umaMats = new Dictionary<string, UMAMaterial>();
                var overlays = new Dictionary<string, OverlayDataAsset>();
                OverlayDataAsset overlay = ModelRaceBuilder.Overlay(material, body.folder, umaMats, overlays);
                SlotDataAsset slot = SaveSlot(rig, global, mesh, allBones, body.folder, body.race + "_Skin", "BaseSkin");
                log.Add($"slot {slot.name}: verts={mesh.vertexCount} tris={skin.Length / 3} bones={allBones.Length} material={material.name}");
                Object.DestroyImmediate(mesh);

                var baseRecipe = new UMAData.UMARecipe();
                baseRecipe.ClearDna();
                var sd = new SlotData(slot);
                sd.AddOverlay(new OverlayData(overlay));
                baseRecipe.SetSlot(0, sd);
                var baseText = ScriptableObject.CreateInstance<UMATextRecipe>();
                baseText.name = body.race + "_BaseRecipe";
                baseText.Save(baseRecipe);
                baseText = AssetUtil.Save(baseText, body.folder, baseText.name + ".asset");

                RaceData race = ModelRaceBuilder.SaveRace(body.folder, body.race, hd, reference.name, baseText,
                    new List<string> { "None", "Chest", "Face", "Hair", "Accessory" }, log);
                if (race == null) return string.Join("\n", log);

                AssetDatabase.SaveAssets();
                UMAAssetIndexer indexer = UMAAssetIndexer.Instance;
                indexer.EvilAddAsset(typeof(SlotDataAsset), slot);
                foreach (var m in umaMats.Values) indexer.EvilAddAsset(typeof(UMAMaterial), m);
                foreach (var o in overlays.Values) indexer.EvilAddAsset(typeof(OverlayDataAsset), o);
                indexer.EvilAddAsset(typeof(UMATextRecipe), baseText);
                indexer.EvilAddAsset(typeof(RaceData), race);
                indexer.ForceSave();
                AssetDatabase.SaveAssets();
                log.Add($"indexed {race.raceName}; next: model_build for every character on it");
            }
            finally { Object.DestroyImmediate(rig); }
            return string.Join("\n", log);
        }

        // Splits a character's T-posed body into its skin (drawn by the race), accessories and the outfit, by the union rules
        // (BodySkinUnion / repack_plan): skin per vertex; a triangle whose corners are all skin and lie on the race's skin
        // (morphed to this character by its body style, both skinned on the race skeleton) is the race's; the race's skin is
        // hidden where the character has no skin of its own.
        // An accessory is a separate piece skinned to a non-human bone the main part of the body does not use (Jack's necklace).
        // raceOnly: against the race base character's skin only, without the union slots (skin_union).
        public static Cut CutOutfit(CharacterCatalog.Character cfg, SkinnedMeshRenderer bodySmr, CharacterCatalog.SharedBody body, HashSet<string> human, List<string> log, bool raceOnly = false)
        {
            var cut = new Cut();
            Bake(bodySmr, out cut.verts, out cut.normals, out cut.tangents);
            Mesh m = bodySmr.sharedMesh;
            int[] tris = m.triangles;
            var tpose = AssetDatabase.LoadAssetAtPath<UmaTPose>(body.folder + "/" + body.race + "_TPose.asset");
            var raceData = AssetDatabase.LoadAssetAtPath<RaceData>(body.folder + "/" + body.race + ".asset");
            List<SlotDataAsset> baseSlots = raceData != null ? BodyStyleBuilder.BaseSkinSlots(raceData) : new List<SlotDataAsset>();
            if (raceOnly) baseSlots = baseSlots.Where(s => !IsUnion(s, body.race)).ToList();
            bool[] skinV = BodyStyleBuilder.SkinVertices(cfg, log);
            if (tpose == null || baseSlots.Count == 0 || skinV == null || skinV.Length != m.vertexCount)
            {
                log.Add($"ERROR: outfit cut needs the race T-pose, the race's BaseSkin slots and a skin classification of {bodySmr.name}; the whole body is kept as outfit");
                cut.outfit = tris;
                return cut;
            }
            Vector3[] own = BodyStyleBuilder.BakeOnRace(bodySmr, tpose, human);
            // All base skin slots as one surface.
            var basePosList = new List<Vector3>();
            var baseTrisList = new List<int>();
            var slotRange = new List<(SlotDataAsset slot, int firstTri, int count)>();
            foreach (SlotDataAsset s in baseSlots)
            {
                int[] st = s.meshData.submeshes[0].GetBaseTriangles();
                slotRange.Add((s, baseTrisList.Count / 3, st.Length / 3));
                baseTrisList.AddRange(st.Select(i => i + basePosList.Count));
                basePosList.AddRange(BodyStyleBuilder.Morphed(s, body.race, cfg.model, log));
            }
            Vector3[] basePos = basePosList.ToArray();
            int[] baseTris = baseTrisList.ToArray();
            var baseSurf = new BodyStyleBuilder.Surface(basePos, baseTris);
            var ownSurf = new BodyStyleBuilder.Surface(own, BodyStyleBuilder.AllSkinTriangles(tris, skinV));
            bool OnBase(int v) => baseSurf.Closest(own[v], Radius, Vector3.zero, out _, out _);
            bool OnOwn(Vector3 p) => ownSurf.Closest(p, Radius, Vector3.zero, out _, out _);

            var outfit = new List<int>();
            var skin = new List<int>();
            var ownSkin = new List<int>();
            for (int t = 0; t < tris.Length; t += 3)
            {
                int a = tris[t], b = tris[t + 1], c = tris[t + 2];
                bool allSkin = skinV[a] && skinV[b] && skinV[c];
                bool race = allSkin && OnBase(a) && OnBase(b) && OnBase(c);
                (race ? skin : allSkin ? ownSkin : outfit).AddRange(new[] { a, b, c });
            }
            cut.skin = skin.ToArray();
            cut.ownSkin = ownSkin.ToArray();
            foreach (var (slot, first, count) in slotRange)
            {
                var hidden = new List<int>();
                for (int i = 0; i < count; i++)
                {
                    int t = (first + i) * 3;
                    if (!(OnOwn(basePos[baseTris[t]]) && OnOwn(basePos[baseTris[t + 1]]) && OnOwn(basePos[baseTris[t + 2]]))) hidden.Add(i);
                }
                cut.hiddenBase.Add((slot, hidden, count));
            }
            cut.accessories = SplitAccessories(cut.verts, m.boneWeights, bodySmr.bones, human, outfit, tris, skinV);
            cut.outfit = outfit.ToArray();
            log.Add($"outfit cut: {skin.Count / 3} skin triangles drawn by the {body.race} skin, {outfit.Count / 3} kept as outfit" +
                (ownSkin.Count > 0 ? $", {ownSkin.Count / 3} skin off the race's skin by more than {Radius * 1000:0}mm" : "") +
                ", race skin hidden under it: " + string.Join(", ", cut.hiddenBase.Select(h => $"{h.slot.slotName} {h.hidden.Count}/{h.triangles}")) +
                (cut.accessories.Count > 0 ? ", accessories: " + string.Join(", ", cut.accessories.Select(x => $"{x.name} ({x.tris.Length / 3})")) : ""));
            return cut;
        }

        public const string UnionInfix = "_SkinUnion_";
        public static bool IsUnion(SlotDataAsset s, string race) => s != null && s.slotName.StartsWith(race + UnionInfix);
        const int PlainSkinTolerance = 8;   // summed RGB (0-255) difference of a plainly painted texel

        // The race skin is the union of every character's skin (union planner): skin of an own-outfit character that the race's
        // base character does not have becomes a BaseSkin slot <race>_SkinUnion_<model>, built on the race skeleton, drawn by
        // the race's skin material at its plainest lit skin texel. The base character's dress hides it (its wearers have cloth there).
        public static string BuildUnion(string raceName)
        {
            var log = new List<string>();
            try { return BuildUnion(raceName, log); }
            catch (System.Exception e) { log.Add($"EXCEPTION: {e.GetType().Name}: {e.Message}\n{e.StackTrace}"); return string.Join("\n", log); }
        }

        static string BuildUnion(string raceName, List<string> log)
        {
            var cat = CharacterCatalog.Instance;
            CharacterCatalog.SharedBody body = cat.Bodies.FirstOrDefault(b => b.race == raceName);
            if (body == null) return "ERROR: no shared body with race " + raceName;
            RaceData race = AssetDatabase.LoadAssetAtPath<RaceData>(body.folder + "/" + raceName + ".asset");
            var tpose = AssetDatabase.LoadAssetAtPath<UmaTPose>(body.folder + "/" + raceName + "_TPose.asset");
            if (race == null || tpose == null || !(race.baseRaceRecipe is UMATextRecipe text)) return "ERROR: race, T-pose or base recipe missing in " + body.folder;

            var recipe = new UMAData.UMARecipe();
            text.Load(recipe, race);
            recipe.SetRace(race);
            var raceSlots = recipe.slotDataList.Where(s => s != null && s.asset != null && s.asset.slotGroup == HeadTintMaskBuilder.BaseSkinGroup && !IsUnion(s.asset, raceName)).ToList();
            if (raceSlots.Count == 0) return "ERROR: no BaseSkin slot in the base recipe of " + raceName;
            OverlayDataAsset overlay = raceSlots[0].GetOverlay(0)?.asset;
            Texture texture = overlay?.material?.material?.mainTexture;
            if (texture == null) return "ERROR: no skin texture on the race's skin overlay";
            Vector2 plain = PlainSkinUv(texture, raceSlots.Select(s => s.asset).ToList(), log);

            var made = new List<SlotDataAsset>();
            var sources = cat.characters.Where(c => c.race == raceName && cat.OwnOutfit(c)).Concat(body.outfits.Where(o => o.source != null).Select(o => o.AsCharacter(body)));
            foreach (CharacterCatalog.Character c in sources)
            {
                var importer = AssetImporter.GetAtPath(c.SourcePath) as ModelImporter;
                if (importer == null) { log.Add("WARNING: cannot load " + c.SourcePath); continue; }
                HumanDescription hd = importer.humanDescription;
                GameObject rig = ModelRaceBuilder.RigCopy(c.source, hd, out Transform global, out _);
                if (rig == null) { log.Add("WARNING: no skeleton root under " + c.SourcePath); continue; }
                try
                {
                    SkinnedMeshRenderer smr = AnyBodyRenderer(rig);
                    if (smr == null) { log.Add("WARNING: no body mesh in " + c.SourcePath); continue; }
                    var human = new HashSet<string>(hd.human.Where(h => h.humanName != "Jaw").Select(h => h.boneName));
                    Cut cut = CutOutfit(c, smr, body, human, log, raceOnly: true);
                    if (cut.ownSkin.Length == 0) { log.Add($"  {c.model}: no skin beyond the race's"); continue; }

                    System.Action restore = BodyStyleBuilder.PoseOnRace(rig.transform, tpose, human);
                    try
                    {
                        Bake(smr, out Vector3[] verts, out Vector3[] normals, out Vector4[] tangents);
                        Transform[] bones = smr.bones;
                        BoneWeight[] weights = ToHumanBones(smr.sharedMesh.boneWeights, bones, human, new List<string>());
                        Matrix4x4[] bind = bones.Select(b => b.worldToLocalMatrix * smr.transform.localToWorldMatrix).ToArray();
                        string name = raceName + UnionInfix + c.model;
                        Mesh mesh = ModelRaceBuilder.Compact(smr.sharedMesh, verts, normals, tangents, weights, cut.ownSkin, name + "_Mesh", bind);
                        mesh.uv = Enumerable.Repeat(plain, mesh.vertexCount).ToArray();
                        SlotSpace.ToRootSpace(mesh, global.worldToLocalMatrix * smr.transform.localToWorldMatrix);
                        SlotDataAsset slot = SaveSlot(rig, global, mesh, bones, body.folder, name, HeadTintMaskBuilder.BaseSkinGroup);
                        made.Add(slot);
                        log.Add($"  {c.model}: {cut.ownSkin.Length / 3} skin triangles beyond the race's -> slot {slot.name}");
                        Object.DestroyImmediate(mesh);
                    }
                    finally { restore(); }
                }
                finally { Object.DestroyImmediate(rig); }
            }

            // Base recipe: the race's own skin slots, then the union slots of this build; earlier union slots are deleted.
            var slots = raceSlots.ToList();
            foreach (SlotDataAsset s in made) { var sd = new SlotData(s); sd.AddOverlay(new OverlayData(overlay)); slots.Add(sd); }
            recipe.slotDataList = slots.ToArray();
            text.Save(recipe);
            EditorUtility.SetDirty(text);
            UMAAssetIndexer indexer = UMAAssetIndexer.Instance;
            var keep = new HashSet<string>(made.Select(AssetDatabase.GetAssetPath));
            foreach (string guid in AssetDatabase.FindAssets("t:SlotDataAsset " + raceName + UnionInfix, new[] { body.folder }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                var old = AssetDatabase.LoadAssetAtPath<SlotDataAsset>(p);
                if (old == null || keep.Contains(p) || !IsUnion(old, raceName)) continue;
                if (indexer.HasAsset<SlotDataAsset>(old.slotName)) indexer.RemoveAsset(typeof(SlotDataAsset), old.slotName);
                log.Add("removed earlier union slot " + old.name);
                AssetDatabase.DeleteAsset(p);
            }

            // The base character's dress: its wearers have the base character's skin, cloth over every union slot.
            var dress = string.IsNullOrEmpty(body.dressRecipe) ? null : AssetDatabase.LoadAssetAtPath<UMAWardrobeRecipe>(body.folder + "/" + body.dressRecipe + ".asset");
            var hides = new List<MeshHideAsset>();
            foreach (SlotDataAsset s in made)
            {
                if (dress == null) break;
                var hide = ScriptableObject.CreateInstance<MeshHideAsset>();
                hide.name = body.dressRecipe + "_Hide_" + s.slotName;
                hide.asset = s;
                hide.Initialize();
                int n = s.meshData.submeshes[0].GetBaseTriangles().Length / 3;
                var bits = new System.Collections.BitArray(n, true);
                hide.SaveSelection(bits);
                hides.Add(AssetUtil.Save(hide, body.folder, hide.name + ".asset"));
            }
            if (dress != null)
            {
                foreach (var old in (dress.MeshHideAssets ?? new List<MeshHideAsset>()).Where(h => h != null && !hides.Any(x => x.name == h.name)))
                {
                    string p = AssetDatabase.GetAssetPath(old);
                    if (indexer.HasAsset<MeshHideAsset>(old.name)) indexer.RemoveAsset(typeof(MeshHideAsset), old.name);
                    if (!string.IsNullOrEmpty(p)) AssetDatabase.DeleteAsset(p);
                }
                dress.MeshHideAssets = hides;
                EditorUtility.SetDirty(dress);
                log.Add($"{dress.name} hides {hides.Count} union slot(s)");
            }

            AssetDatabase.SaveAssets();
            foreach (var s in made) indexer.EvilAddAsset(typeof(SlotDataAsset), s);
            foreach (var h in hides) indexer.EvilAddAsset(typeof(MeshHideAsset), h);
            indexer.ForceSave();
            AssetDatabase.SaveAssets();
            log.Add($"race {raceName}: {raceSlots.Count} own skin slot(s) + {made.Count} union slot(s); next: body_style_build, model_build");
            return string.Join("\n", log);
        }

        // The centre of the largest plainly painted spot of the race skin on its texture: lit skin without shading or detail.
        static Vector2 PlainSkinUv(Texture texture, List<SlotDataAsset> slots, List<string> log)
        {
            Color32[] px = TextureSampling.ReadPixels(texture, out int w, out int h);
            bool[] mask = TextureSampling.Rasterize(slots.Select(s => (s.meshData.uv, s.meshData.submeshes[0].GetBaseTriangles())).ToList(), w, h);
            int best = 0, bi = -1;
            for (int y = 0; y < h; y += 4)
                for (int x = 0; x < w; x += 4)
                {
                    int i = y * w + x;
                    if (!mask[i]) continue;
                    Color32 c = px[i];
                    int r = 1;
                    for (; r < Mathf.Min(w, h) / 2; r++)
                    {
                        bool ok = true;
                        for (int a = 0; a < 16 && ok; a++)
                        {
                            int xx = x + (int)(r * Mathf.Cos(a * Mathf.PI / 8)), yy = y + (int)(r * Mathf.Sin(a * Mathf.PI / 8));
                            if (xx < 0 || yy < 0 || xx >= w || yy >= h) { ok = false; break; }
                            int j = yy * w + xx;
                            Color32 d = px[j];
                            ok = mask[j] && Mathf.Abs(d.r - c.r) + Mathf.Abs(d.g - c.g) + Mathf.Abs(d.b - c.b) <= PlainSkinTolerance;
                        }
                        if (!ok) break;
                    }
                    if (r > best) { best = r; bi = i; }
                }
            if (bi < 0) { log.Add("WARNING: no plain skin on " + texture.name); return Vector2.zero; }
            Color32 col = px[bi];
            var uv = new Vector2((bi % w + 0.5f) / w, (bi / w + 0.5f) / h);
            log.Add($"plain skin of {texture.name}: uv ({uv.x:0.000},{uv.y:0.000}), radius {best}px, #{col.r:X2}{col.g:X2}{col.b:X2}");
            return uv;
        }

        // Mesh with the original body's UVs and only the given triangles: where the skin colour is measured on its texture.
        public static Mesh SaveSkinUv(Mesh src, int[] tris, string path)
        {
            if (tris.Length == 0) return null;
            var m = new Mesh { name = System.IO.Path.GetFileNameWithoutExtension(path) };
            m.vertices = src.vertices;
            m.uv = src.uv;
            m.triangles = tris;
            return AssetUtil.Save(m, System.IO.Path.GetDirectoryName(path).Replace('\\', '/'), System.IO.Path.GetFileName(path));
        }

        static SkinnedMeshRenderer BodyRenderer(GameObject rig) =>
            rig.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(s => s.sharedMesh != null && s.name.ToLowerInvariant().EndsWith("_body"));

        // The body mesh as the skin classification finds it (BodySkinUnion: largest mesh named *body*, e.g. _body_winter).
        static SkinnedMeshRenderer AnyBodyRenderer(GameObject rig) =>
            rig.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(s => s.sharedMesh != null && s.name.ToLowerInvariant().Contains("body")).OrderByDescending(s => s.sharedMesh.vertexCount).FirstOrDefault();

        // Shared outfits (SharedBody.outfits): each model's body cut against the race skin like a character's own outfit
        // (skin on the race is the race's, race skin under its cloth hidden), as a Chest wardrobe recipe every character can wear.
        public static string BuildOutfits(string raceName)
        {
            var log = new List<string>();
            try { BuildOutfits(raceName, log); }
            catch (System.Exception e) { log.Add($"EXCEPTION: {e.GetType().Name}: {e.Message}\n{e.StackTrace}"); }
            return string.Join("\n", log);
        }

        static void BuildOutfits(string raceName, List<string> log)
        {
            var cat = CharacterCatalog.Instance;
            CharacterCatalog.SharedBody body = cat.Bodies.FirstOrDefault(b => b.race == raceName);
            if (body == null) { log.Add("ERROR: no shared body with race " + raceName); return; }
            RaceData race = AssetDatabase.LoadAssetAtPath<RaceData>(body.folder + "/" + raceName + ".asset");
            var tpose = AssetDatabase.LoadAssetAtPath<UmaTPose>(body.folder + "/" + raceName + "_TPose.asset");
            if (race == null || tpose == null) { log.Add("ERROR: race or T-pose missing in " + body.folder); return; }
            if (body.outfits.Count == 0) { log.Add("no shared outfits for " + raceName); return; }
            tpose.DeSerialize();
            var rest = new Dictionary<string, SkeletonBone>();
            foreach (SkeletonBone sb in tpose.boneInfo) rest[sb.name] = sb;
            UMAAssetIndexer indexer = UMAAssetIndexer.Instance;

            foreach (CharacterCatalog.SharedOutfit o in body.outfits)
            {
                var importer = o.source != null ? AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(o.source)) as ModelImporter : null;
                if (importer == null) { log.Add($"WARNING: {o.name}: cannot load its source model"); continue; }
                CharacterCatalog.Character c = o.AsCharacter(body);
                HumanDescription hd = importer.humanDescription;
                GameObject rig = ModelRaceBuilder.RigCopy(o.source, hd, out Transform global, out _);
                if (rig == null) { log.Add($"WARNING: {o.name}: no skeleton root"); continue; }
                try
                {
                    SkinnedMeshRenderer smr = AnyBodyRenderer(rig);
                    if (smr == null) { log.Add($"WARNING: {o.name}: no body mesh"); continue; }
                    var human = new HashSet<string>(hd.human.Where(h => h.humanName != "Jaw").Select(h => h.boneName));
                    // One shared skeleton: the outfit's helper bones must rest where the race's do (no per-outfit renaming).
                    var moved = smr.bones.Where(b => b != null && !human.Contains(b.name) && rest.TryGetValue(b.name, out SkeletonBone r)
                        && ((b.localPosition - r.position).magnitude > 0.0005f || Quaternion.Angle(b.localRotation, r.rotation) > 0.1f)).Select(b => b.name).ToList();
                    if (moved.Count > 0) log.Add($"WARNING: {o.name}: {moved.Count} bones rest differently from the race: {string.Join(", ", moved.Take(8))}");

                    Cut cut = CutOutfit(c, smr, body, human, log);
                    if (cut.ownSkin.Length > 0) log.Add($"WARNING: {o.name}: {cut.ownSkin.Length / 3} skin triangles beyond the race's skin kept in the outfit; run skin_union --race {raceName}, then outfit_build again");
                    if (cut.accessories.Count > 0) log.Add($"{o.name}: accessories kept in the outfit: {string.Join(", ", cut.accessories.Select(a => a.name))}");
                    int[] outfitTris = cut.outfit.Concat(cut.ownSkin).Concat(cut.accessories.SelectMany(a => a.tris)).ToArray();

                    Mesh src = smr.sharedMesh;
                    var matMap = ModelRaceBuilder.MaterialMap(c);
                    Material[] mats = matMap.TryGetValue(BodyShapeComparer.MeshKey(src), out Material[] pm) ? pm : smr.sharedMaterials;
                    var subKey = new Dictionary<(int, int, int), int>();
                    for (int s = 0; s < src.subMeshCount; s++)
                    {
                        int[] st = src.GetTriangles(s);
                        for (int t = 0; t < st.Length; t += 3) subKey[(st[t], st[t + 1], st[t + 2])] = s;
                    }
                    // One slot per material (submeshes drawn with the same material share a slot).
                    int MatIndex(int s) { Material m = mats[Mathf.Min(s, mats.Length - 1)]; return System.Array.IndexOf(mats, m); }
                    var bySub = new SortedDictionary<int, List<int>>();
                    for (int t = 0; t < outfitTris.Length; t += 3)
                    {
                        int s = MatIndex(subKey.TryGetValue((outfitTris[t], outfitTris[t + 1], outfitTris[t + 2]), out int k) ? k : 0);
                        if (!bySub.TryGetValue(s, out var l)) bySub[s] = l = new List<int>();
                        l.AddRange(new[] { outfitTris[t], outfitTris[t + 1], outfitTris[t + 2] });
                    }

                    Transform[] bones = smr.bones;
                    Matrix4x4[] bind = bones.Select(b => b.worldToLocalMatrix * smr.transform.localToWorldMatrix).ToArray();
                    var umaMats = new Dictionary<string, UMAMaterial>();
                    var overlays = new Dictionary<string, OverlayDataAsset>();
                    var wr = new UMAData.UMARecipe();
                    wr.ClearDna();
                    wr.SetRace(race);
                    var made = new List<SlotDataAsset>();
                    foreach (var kv in bySub)
                    {
                        Material material = mats[Mathf.Min(kv.Key, mats.Length - 1)];
                        string name = o.name + (bySub.Count > 1 ? "_" + kv.Key : "");
                        Mesh mesh = ModelRaceBuilder.Compact(src, cut.verts, cut.normals, cut.tangents, src.boneWeights, kv.Value.ToArray(), name + "_Mesh", bind);
                        SlotSpace.ToRootSpace(mesh, global.worldToLocalMatrix * smr.transform.localToWorldMatrix);
                        SlotDataAsset slot = SaveSlot(rig, global, mesh, bones, body.folder, name, "Outfit");
                        Object.DestroyImmediate(mesh);
                        var sd = new SlotData(slot);
                        sd.AddOverlay(new OverlayData(ModelRaceBuilder.Overlay(material, body.folder, umaMats, overlays)));
                        wr.SetSlot(made.Count, sd);
                        made.Add(slot);
                        log.Add($"slot {slot.name}: tris={kv.Value.Count / 3} material={material.name}");
                    }

                    var hides = new List<MeshHideAsset>();
                    foreach (var (baseSlot, hidden, count) in cut.hiddenBase)
                    {
                        string hideName = o.name + "_Hide_" + baseSlot.slotName;
                        string hidePath = body.folder + "/" + hideName + ".asset";
                        var prior = AssetDatabase.LoadAssetAtPath<MeshHideAsset>(hidePath);
                        if (hidden.Count == 0)
                        {
                            if (prior == null) continue;
                            if (indexer.HasAsset<MeshHideAsset>(prior.name)) indexer.RemoveAsset(typeof(MeshHideAsset), prior.name);
                            AssetDatabase.DeleteAsset(hidePath);
                            continue;
                        }
                        var hide = ScriptableObject.CreateInstance<MeshHideAsset>();
                        hide.name = hideName;
                        hide.asset = baseSlot;
                        hide.Initialize();
                        var bits = new System.Collections.BitArray(count);
                        foreach (int i in hidden) bits[i] = true;
                        hide.SaveSelection(bits);
                        hides.Add(AssetUtil.Save(hide, body.folder, hide.name + ".asset"));
                    }

                    var recipe = ScriptableObject.CreateInstance<UMAWardrobeRecipe>();
                    recipe.name = o.name;
                    recipe.recipeType = "Wardrobe";
                    recipe.DisplayValue = o.name;
                    recipe.wardrobeSlot = "Chest";
                    recipe.compatibleRaces = new List<string> { raceName };
                    recipe.MeshHideAssets = hides;
                    recipe.Save(wr);
                    recipe = AssetUtil.Save(recipe, body.folder, recipe.name + ".asset");

                    // Slots of an earlier build of this outfit that were not made again.
                    var keep = new HashSet<string>(made.Select(AssetDatabase.GetAssetPath));
                    foreach (string guid in AssetDatabase.FindAssets("t:SlotDataAsset " + o.name, new[] { body.folder }))
                    {
                        string p = AssetDatabase.GUIDToAssetPath(guid);
                        var old = AssetDatabase.LoadAssetAtPath<SlotDataAsset>(p);
                        if (old == null || keep.Contains(p) || !old.slotName.StartsWith(o.name) || old.slotGroup != "Outfit") continue;
                        if (indexer.HasAsset<SlotDataAsset>(old.slotName)) indexer.RemoveAsset(typeof(SlotDataAsset), old.slotName);
                        AssetDatabase.DeleteAsset(p);
                    }

                    AssetDatabase.SaveAssets();
                    foreach (var s in made) indexer.EvilAddAsset(typeof(SlotDataAsset), s);
                    foreach (var m in umaMats.Values) indexer.EvilAddAsset(typeof(UMAMaterial), m);
                    foreach (var ov in overlays.Values) indexer.EvilAddAsset(typeof(OverlayDataAsset), ov);
                    foreach (var h in hides) indexer.EvilAddAsset(typeof(MeshHideAsset), h);
                    indexer.EvilAddAsset(typeof(UMAWardrobeRecipe), recipe);
                    log.Add($"wardrobe {recipe.name}: Chest, {made.Count} slot(s), hides " + string.Join(", ", cut.hiddenBase.Select(h => $"{h.slot.slotName} {h.hidden.Count}/{h.triangles}")));
                }
                finally { Object.DestroyImmediate(rig); }
            }
            indexer.ForceSave();
            AssetDatabase.SaveAssets();
        }

        static Material MaterialOf(Dictionary<string, Material[]> map, SkinnedMeshRenderer r)
        {
            Material[] mats = map.TryGetValue(BodyShapeComparer.MeshKey(r.sharedMesh), out Material[] m) ? m : r.sharedMaterials;
            return mats.FirstOrDefault(x => x != null);
        }

        static void Bake(SkinnedMeshRenderer r, out Vector3[] verts, out Vector3[] normals, out Vector4[] tangents)
        {
            var baked = new Mesh();
            r.BakeMesh(baked, true);
            verts = baked.vertices;
            normals = baked.normals;
            tangents = baked.tangents;
            Object.DestroyImmediate(baked);
        }

        // Weights on non-human bones (twist, elbow and skirt helpers) move to the nearest human ancestor.
        static BoneWeight[] ToHumanBones(BoneWeight[] weights, Transform[] bones, HashSet<string> human, List<string> log)
        {
            var index = new Dictionary<Transform, int>();
            for (int i = 0; i < bones.Length; i++) if (bones[i] != null && !index.ContainsKey(bones[i])) index[bones[i]] = i;
            var target = new int[bones.Length];
            var moved = new List<string>();
            for (int i = 0; i < bones.Length; i++)
            {
                Transform t = bones[i];
                while (t != null && !human.Contains(t.name)) t = t.parent;
                target[i] = t != null && index.TryGetValue(t, out int j) ? j : i;
                if (target[i] != i) moved.Add(bones[i].name + "->" + t.name);
            }
            var result = new BoneWeight[weights.Length];
            var used = new HashSet<int>();
            for (int v = 0; v < weights.Length; v++)
            {
                BoneWeight w = weights[v];
                var acc = new Dictionary<int, float>();
                void Add(int b, float x) { if (x <= 0f) return; int k = target[b]; acc.TryGetValue(k, out float s); acc[k] = s + x; }
                Add(w.boneIndex0, w.weight0); Add(w.boneIndex1, w.weight1); Add(w.boneIndex2, w.weight2); Add(w.boneIndex3, w.weight3);
                var top = acc.OrderByDescending(kv => kv.Value).Take(4).ToList();
                float sum = Mathf.Max(top.Sum(kv => kv.Value), 1e-6f);
                var o = new BoneWeight();
                if (top.Count > 0) { o.boneIndex0 = top[0].Key; o.weight0 = top[0].Value / sum; }
                if (top.Count > 1) { o.boneIndex1 = top[1].Key; o.weight1 = top[1].Value / sum; }
                if (top.Count > 2) { o.boneIndex2 = top[2].Key; o.weight2 = top[2].Value / sum; }
                if (top.Count > 3) { o.boneIndex3 = top[3].Key; o.weight3 = top[3].Value / sum; }
                result[v] = o;
            }
            if (moved.Count > 0) log.Add("skin weights moved to human bones: " + string.Join(", ", moved));
            return result;
        }

        // Pieces of the body (position-welded islands of the whole mesh, other than the one with the most outfit) that have no
        // skin and are skinned to a non-human bone the main piece does not use: worn on the body, not part of it (Jack's necklace;
        // not SD Unity-chan's stockings, which hold her thigh skin, on the J_L_knee helpers). Removed from outfit; pieces on the
        // same bones form one accessory named after the bone.
        static List<(string, int[])> SplitAccessories(Vector3[] verts, BoneWeight[] weights, Transform[] bones, HashSet<string> human, List<int> outfit, int[] allTris, bool[] skinV)
        {
            var parent = Enumerable.Range(0, verts.Length).ToArray();
            int Find(int i) { while (parent[i] != i) { parent[i] = parent[parent[i]]; i = parent[i]; } return i; }
            var byPos = new Dictionary<Vector3Int, int>();
            for (int i = 0; i < verts.Length; i++)
            {
                var k = Vector3Int.RoundToInt(verts[i] / Weld);
                if (byPos.TryGetValue(k, out int o)) parent[Find(i)] = Find(o); else byPos[k] = i;
            }
            for (int t = 0; t < allTris.Length; t += 3) { parent[Find(allTris[t])] = Find(allTris[t + 1]); parent[Find(allTris[t + 1])] = Find(allTris[t + 2]); }
            var withSkin = new HashSet<int>();
            for (int v = 0; v < verts.Length; v++) if (skinV[v]) withSkin.Add(Find(v));
            var islands = Enumerable.Range(0, outfit.Count / 3).GroupBy(t => Find(outfit[t * 3])).OrderByDescending(g => g.Count()).ToList();
            if (islands.Count < 2) return new List<(string, int[])>();

            HashSet<string> BonesOf(IEnumerable<int> tris)
            {
                var s = new HashSet<string>();
                foreach (int t in tris)
                    for (int k = 0; k < 3; k++)
                    {
                        BoneWeight w = weights[outfit[t * 3 + k]];
                        if (w.weight0 > 0f) s.Add(bones[w.boneIndex0].name);
                        if (w.weight1 > 0f) s.Add(bones[w.boneIndex1].name);
                        if (w.weight2 > 0f) s.Add(bones[w.boneIndex2].name);
                        if (w.weight3 > 0f) s.Add(bones[w.boneIndex3].name);
                    }
                return s;
            }
            var main = BonesOf(islands[0]);
            var pieces = new Dictionary<string, List<int>>();
            var removed = new HashSet<int>();
            foreach (var island in islands.Skip(1))
            {
                var own = BonesOf(island).Where(b => !human.Contains(b) && !main.Contains(b)).OrderBy(b => b).ToList();
                if (own.Count == 0 || withSkin.Contains(island.Key)) continue;
                string name = own[0].StartsWith("J_") ? own[0].Substring(2) : own[0];
                if (!pieces.TryGetValue(name, out var list)) pieces[name] = list = new List<int>();
                foreach (int t in island) { removed.Add(t); list.AddRange(new[] { outfit[t * 3], outfit[t * 3 + 1], outfit[t * 3 + 2] }); }
            }
            var kept = new List<int>();
            for (int t = 0; t < outfit.Count / 3; t++) if (!removed.Contains(t)) kept.AddRange(new[] { outfit[t * 3], outfit[t * 3 + 1], outfit[t * 3 + 2] });
            outfit.Clear();
            outfit.AddRange(kept);
            return pieces.Select(kv => (kv.Key, kv.Value.ToArray())).ToList();
        }

        static SlotDataAsset SaveSlot(GameObject rig, Transform global, Mesh mesh, Transform[] bones, string folder, string slotName, string group)
        {
            var tmp = new GameObject("tmp_" + slotName);
            tmp.transform.SetParent(rig.transform, false);
            var smr = tmp.AddComponent<SkinnedMeshRenderer>();
            smr.sharedMesh = mesh;
            smr.bones = bones;
            smr.rootBone = global;
            var slot = ScriptableObject.CreateInstance<SlotDataAsset>();
            slot.name = slotName + "_Slot";
            string path = folder + "/" + slot.name + ".asset";
            if (AssetDatabase.LoadAssetAtPath<SlotDataAsset>(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(slot, path);
            slot.PrepareForAssetPath(path, slotName);
            slot.slotGroup = group;
            slot.UpdateMeshData(smr, "Global", false, 0, false, false);
            EditorUtility.SetDirty(slot);
            Object.DestroyImmediate(tmp);
            return slot;
        }
    }
}
