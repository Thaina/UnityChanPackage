using System.Collections.Generic;
using System.Linq;
using UMA;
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
            public int[] outfit = new int[0], skin = new int[0];
            public List<(string name, int[] tris)> accessories = new List<(string, int[])>();
            // Triangles of the race's skin slot this character has no skin on (under its sleeves): hidden while the outfit is worn.
            public List<int> hiddenBase = new List<int>();
            public int baseTriangles;
        }

        // Vertices closer than Weld are one point of the base skin; a character's vertex lies on it within Match.
        const float Weld = 0.00005f, Match = 0.0005f;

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
                int[] skin = SkinTriangles(rig, bodySmr, matMap, log);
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

        // Splits a character's T-posed body into the triangles lying on the base skin, accessories and the outfit.
        // An accessory is a separate piece skinned to a non-human bone the main part of the body does not use (Jack's necklace).
        public static Cut CutOutfit(SkinnedMeshRenderer bodySmr, CharacterCatalog.SharedBody body, HashSet<string> human, Dictionary<string, Material[]> matMap, List<string> log)
        {
            var cut = new Cut();
            Bake(bodySmr, out cut.verts, out cut.normals, out cut.tangents);
            SkinIndex index = BaseSkin(body, log);
            // Sleeves can share the base skin's geometry (Yuji's elbows on Jack's bare arms); only skin-coloured triangles are skin.
            bool[] ownSkin = SkinMask(bodySmr.transform.root.gameObject, bodySmr, matMap, log);
            Mesh m = bodySmr.sharedMesh;
            int[] tris = m.triangles;
            Matrix4x4 l2w = bodySmr.transform.localToWorldMatrix;
            int[] onBase = cut.verts.Select(v => index.Nearest(l2w.MultiplyPoint3x4(v), Match)).ToArray();
            var outfit = new List<int>();
            var skin = new List<int>();
            for (int t = 0; t < tris.Length; t += 3)
            {
                int a = onBase[tris[t]], b = onBase[tris[t + 1]], c = onBase[tris[t + 2]];
                bool lies = ownSkin[t / 3] && a >= 0 && b >= 0 && c >= 0 && index.tris.Contains(Key(a, b, c));
                (lies ? skin : outfit).AddRange(new[] { tris[t], tris[t + 1], tris[t + 2] });
            }
            cut.skin = skin.ToArray();
            var shared = new HashSet<(int, int, int)>();
            for (int t = 0; t < skin.Count; t += 3) shared.Add(Key(onBase[skin[t]], onBase[skin[t + 1]], onBase[skin[t + 2]]));
            cut.baseTriangles = index.order.Count;
            for (int i = 0; i < index.order.Count; i++) if (!shared.Contains(index.order[i])) cut.hiddenBase.Add(i);
            cut.accessories = SplitAccessories(cut.verts, m.boneWeights, bodySmr.bones, human, outfit);
            cut.outfit = outfit.ToArray();
            log.Add($"outfit cut: {skin.Count / 3} triangles on the {body.race} skin removed, {outfit.Count / 3} kept, {cut.hiddenBase.Count}/{cut.baseTriangles} skin triangles hidden under it" +
                (cut.accessories.Count > 0 ? ", accessories: " + string.Join(", ", cut.accessories.Select(x => $"{x.name} ({x.tris.Length / 3})")) : ""));
            return cut;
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

        static int[] SkinTriangles(GameObject rig, SkinnedMeshRenderer bodySmr, Dictionary<string, Material[]> matMap, List<string> log)
        {
            bool[] mask = SkinMask(rig, bodySmr, matMap, log);
            int[] tris = bodySmr.sharedMesh.triangles;
            var skin = new List<int>();
            for (int t = 0; t < mask.Length; t++) if (mask[t]) skin.AddRange(new[] { tris[t * 3], tris[t * 3 + 1], tris[t * 3 + 2] });
            return skin.ToArray();
        }

        // Per triangle: its three corners and centre are painted in the face's skin colour (the face is bare skin).
        static bool[] SkinMask(GameObject rig, SkinnedMeshRenderer bodySmr, Dictionary<string, Material[]> matMap, List<string> log)
        {
            SkinnedMeshRenderer face = rig.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(s => s.sharedMesh != null && s.name.ToLowerInvariant().EndsWith("_face"));
            Material faceMat = face != null ? MaterialOf(matMap, face) : null;
            Material bodyMat = MaterialOf(matMap, bodySmr);
            int[] tris = bodySmr.sharedMesh.triangles;
            var mask = new bool[tris.Length / 3];
            if (faceMat == null || faceMat.mainTexture == null || bodyMat == null || bodyMat.mainTexture == null) { log.Add("ERROR: face or body texture missing"); return mask; }
            Mesh fm = face.sharedMesh;
            Color32[] fpx = TextureSampling.ReadPixels(faceMat.mainTexture, out int fw, out int fh);
            bool[] inFace = TextureSampling.Erode(TextureSampling.Rasterize(new List<(Vector2[], int[])> { (fm.uv, fm.triangles) }, fw, fh), fw, fh, 2);
            Color reference = TextureSampling.Median(fpx, inFace, out _);

            Color32[] px = TextureSampling.ReadPixels(bodyMat.mainTexture, out int w, out int h);
            Vector2[] uv = bodySmr.sharedMesh.uv;
            bool At(Vector2 u) => IsSkin(px[Mathf.Clamp((int)(u.y * h), 0, h - 1) * w + Mathf.Clamp((int)(u.x * w), 0, w - 1)], reference);
            for (int t = 0; t < mask.Length; t++)
            {
                Vector2 a = uv[tris[t * 3]], b = uv[tris[t * 3 + 1]], c = uv[tris[t * 3 + 2]];
                mask[t] = At(a) && At(b) && At(c) && At((a + b + c) / 3f);
            }
            log.Add($"skin: reference #{ColorUtility.ToHtmlStringRGB(reference)} (face {faceMat.mainTexture.name}), {mask.Count(x => x)}/{mask.Length} body triangles on {bodyMat.mainTexture.name}");
            return mask;
        }

        // Same hue and similar brightness as the reference.
        static bool IsSkin(Color32 c, Color reference)
        {
            Vector3 Chroma(float r, float g, float b) { float s = Mathf.Max(r + g + b, 0.03f); return new Vector3(r / s, g / s, b / s); }
            float luma = (0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b) / 255f;
            float refLuma = 0.2126f * reference.r + 0.7152f * reference.g + 0.0722f * reference.b;
            return (Chroma(c.r / 255f, c.g / 255f, c.b / 255f) - Chroma(reference.r, reference.g, reference.b)).magnitude < 0.03f
                && Mathf.Abs(Mathf.Log(Mathf.Max(luma, 0.01f) / Mathf.Max(refLuma, 0.01f))) < 0.3f;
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

        // Pieces of the outfit (position-welded islands other than the largest) skinned to a non-human bone the largest
        // island does not use. Removed from outfit; pieces on the same bones form one accessory named after the bone.
        static List<(string, int[])> SplitAccessories(Vector3[] verts, BoneWeight[] weights, Transform[] bones, HashSet<string> human, List<int> outfit)
        {
            var parent = Enumerable.Range(0, verts.Length).ToArray();
            int Find(int i) { while (parent[i] != i) { parent[i] = parent[parent[i]]; i = parent[i]; } return i; }
            var byPos = new Dictionary<Vector3Int, int>();
            for (int i = 0; i < verts.Length; i++)
            {
                var k = Vector3Int.RoundToInt(verts[i] / Weld);
                if (byPos.TryGetValue(k, out int o)) parent[Find(i)] = Find(o); else byPos[k] = i;
            }
            for (int t = 0; t < outfit.Count; t += 3) { parent[Find(outfit[t])] = Find(outfit[t + 1]); parent[Find(outfit[t + 1])] = Find(outfit[t + 2]); }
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
                if (own.Count == 0) continue;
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

        // The base skin of the body as welded points and triangles in T-pose world space.
        class SkinIndex
        {
            public readonly List<Vector3> points = new List<Vector3>();
            readonly Dictionary<Vector3Int, List<int>> grid = new Dictionary<Vector3Int, List<int>>();
            public readonly HashSet<(int, int, int)> tris = new HashSet<(int, int, int)>();
            // Skin triangles in the order of the race's skin slot.
            public readonly List<(int, int, int)> order = new List<(int, int, int)>();

            static Vector3Int Cell(Vector3 p) => Vector3Int.FloorToInt(p / Match);

            public int Nearest(Vector3 p, float radius)
            {
                Vector3Int c = Cell(p);
                int best = -1;
                float bestD = radius * radius;
                for (int x = -1; x <= 1; x++)
                    for (int y = -1; y <= 1; y++)
                        for (int z = -1; z <= 1; z++)
                            if (grid.TryGetValue(c + new Vector3Int(x, y, z), out var list))
                                foreach (int i in list)
                                {
                                    float d = (points[i] - p).sqrMagnitude;
                                    if (d <= bestD) { bestD = d; best = i; }
                                }
                return best;
            }

            public int Add(Vector3 p)
            {
                int i = Nearest(p, Weld);
                if (i >= 0) return i;
                i = points.Count;
                points.Add(p);
                Vector3Int c = Cell(p);
                if (!grid.TryGetValue(c, out var list)) grid[c] = list = new List<int>();
                list.Add(i);
                return i;
            }
        }

        static (int, int, int) Key(int a, int b, int c)
        {
            if (a > b) (a, b) = (b, a);
            if (b > c) (b, c) = (c, b);
            if (a > b) (a, b) = (b, a);
            return (a, b, c);
        }

        static SkinIndex BaseSkin(CharacterCatalog.SharedBody body, List<string> log)
        {
            var index = new SkinIndex();
            var importer = AssetImporter.GetAtPath(body.SourcePath) as ModelImporter;
            GameObject rig = ModelRaceBuilder.RigCopy(body.source, importer.humanDescription, out _, out _);
            try
            {
                SkinnedMeshRenderer bodySmr = BodyRenderer(rig);
                var sub = new List<string>();
                int[] skin = SkinTriangles(rig, bodySmr, ModelRaceBuilder.MaterialMap(CharacterCatalog.Instance.BaseOf(body)), sub);
                Bake(bodySmr, out Vector3[] verts, out _, out _);
                Matrix4x4 l2w = bodySmr.transform.localToWorldMatrix;
                int[] ids = verts.Select(v => index.Add(l2w.MultiplyPoint3x4(v))).ToArray();
                for (int t = 0; t < skin.Length; t += 3)
                {
                    var k = Key(ids[skin[t]], ids[skin[t + 1]], ids[skin[t + 2]]);
                    index.tris.Add(k);
                    index.order.Add(k);
                }
            }
            finally { Object.DestroyImmediate(rig); }
            return index;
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
