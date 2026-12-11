using System.Collections.Generic;
using System.Linq;
using UMA;
using UMA.CharacterSystem;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Sets a tinted UMA avatar's ToonTintAvatar to the base colours (albedo) of its original model (CharacterSource.original):
    //  - skin = the original's painted body skin x base colour, so the shared body skin texture is recoloured to it
    //    (from CharacterCatalog.Character.skinMaterial when the original's body has another UV layout);
    //  - the face materials' _SkinReference = that same skin, so faces are drawn as painted;
    //  - hair = the hair material's _HairReference (identity), cloth = white (the shared dress keeps its colours).
    // The original's lighting and grading (shade colours, steps, technique) are not copied: the body keeps the shared
    // shading, so the avatars stay consistent with each other under any light.
    public static class OriginalTintMatcher
    {
        public static string MatchAll()
        {
            var log = new List<string>();
            foreach (var a in Object.FindObjectsByType<DynamicCharacterAvatar>(FindObjectsInactive.Include).OrderBy(a => a.name)) Match(a, log);
            AssetDatabase.SaveAssets();
            return string.Join("\n", log);
        }

        // Materials the avatar will be drawn with, read from its race and wardrobe recipes, so they are known before
        // (and independently of) UMA's delayed editor build.
        public static List<Material> PlannedMaterials(DynamicCharacterAvatar a)
        {
            var recipes = new List<UMARecipeBase>();
            RaceData race = a.activeRace.data != null ? a.activeRace.data : a.activeRace.racedata;
            if (race != null && race.baseRaceRecipe != null) recipes.Add(race.baseRaceRecipe);
            recipes.AddRange(a.preloadWardrobeRecipes.recipes.Where(r => r._recipe != null).Select(r => (UMARecipeBase)r._recipe));
            var mats = new List<Material>();
            foreach (var r in recipes)
            {
                UMAData.UMARecipe unpacked = r.GetCachedRecipe(true);
                if (unpacked?.slotDataList == null) continue;
                foreach (SlotData s in unpacked.slotDataList)
                    if (s?.material?.material != null) mats.Add(s.material.material);
            }
            // Fall back to what is drawn now (e.g. an avatar built from a saved recipe string).
            if (a.umaData != null) mats.AddRange(a.umaData.GetRenderers().SelectMany(r => r.sharedMaterials).Where(m => m != null));
            return mats.Distinct().ToList();
        }

        public static void Match(DynamicCharacterAvatar a, List<string> log)
        {
            var catalog = CharacterCatalog.Instance;
            var mats = PlannedMaterials(a).Where(TintableMaterials.IsTintable).ToList();
            if (mats.Count == 0) { log.Add($"{a.name}: no Toon Tintable material, skipped"); return; }

            var source = a.GetComponent<CharacterSource>();
            CharacterCatalog.Character entry = source != null ? catalog.Find(source.model) : null;
            GameObject original = source != null ? source.original : null;
            if (original == null && entry != null) original = GameObject.Find(entry.SceneName) ?? entry.source;

            Material skinMat = catalog.SharedTintableFor(catalog.body.skinMaterial);
            Color skin = skinMat != null ? skinMat.GetColor("_SkinReference") : Color.white;
            string skinFrom = "shared skin reference";
            if (SkinUvSkin(original, entry, out Color measured)) { skin = measured; skinFrom = entry.skinUv.name; }
            else if (OriginalBodySkin(original, entry, out measured)) { skin = measured; skinFrom = original.name; }
            else if (entry != null && entry.skinMaterial != null && original != null && MaterialSkin(original, entry.skinMaterial, out Color s))
            { skin = s; skinFrom = entry.skinMaterial.name; }
            Color cloth = Color.white;

            Color hair = Color.white;
            foreach (Material m in mats.Where(m => !catalog.IsShared(m) && m.GetTexture("_TintMask") != null))
            {
                if (m.GetFloat("_HairWeight") > 0f) hair = m.GetColor("_HairReference");
                if (m.GetFloat("_SkinWeight") > 0f && m.GetColor("_SkinReference") != skin)
                {
                    log.Add($"  {m.name}: _SkinReference #{ColorUtility.ToHtmlStringRGB(m.GetColor("_SkinReference"))} -> #{ColorUtility.ToHtmlStringRGB(skin)}");
                    m.SetColor("_SkinReference", skin);
                    EditorUtility.SetDirty(m);
                }
            }

            var tint = a.GetComponent<ToonTintAvatar>();
            bool added = tint == null;
            if (added) tint = Undo.AddComponent<ToonTintAvatar>(a.gameObject);
            else Undo.RecordObject(tint, "Match original tint");
            tint.skinColor = skin;
            tint.hairColor = hair;
            tint.clothColor = cloth;
            EditorUtility.SetDirty(tint);
            tint.Apply();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(a.gameObject.scene);
            log.Add($"{a.name}: {(added ? "added ToonTintAvatar, " : "")}skin {Describe(skin)} ({skinFrom}), hair {Describe(hair)}, cloth {Describe(cloth)}");
        }

        // Albedo: painted texture colour x the material's base colour (multiplied in linear space, as the shader does).
        static Color Albedo(Color painted, Material m)
        {
            Color b = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor").linear : Color.white;
            Color p = painted.linear;
            return new Color(p.r * b.r, p.g * b.g, p.b * b.b, 1f).gamma;
        }

        // Painted skin albedo of an original's skin material, measured on the UVs of every submesh drawn with it.
        static bool MaterialSkin(GameObject original, Material skinMaterial, out Color skin)
        {
            skin = Color.clear;
            if (skinMaterial.mainTexture == null) return false;
            var parts = new List<(Vector2[] uv, int[] tris)>();
            foreach (var r in original.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (r.sharedMesh == null) continue;
                Material[] mats = r.sharedMaterials;
                for (int s = 0; s < Mathf.Min(mats.Length, r.sharedMesh.subMeshCount); s++)
                    if (mats[s] == skinMaterial) parts.Add((r.sharedMesh.uv, r.sharedMesh.GetTriangles(s)));
            }
            if (parts.Count == 0) return false;
            Color32[] px = TextureSampling.ReadPixels(skinMaterial.mainTexture, out int w, out int h);
            bool[] mask = TextureSampling.Erode(TextureSampling.Rasterize(parts, w, h), w, h, 2);
            skin = Albedo(TextureSampling.Median(px, mask, out int n), skinMaterial);
            return n > 0;
        }

        // Painted skin albedo of an original's body texture under the character's own skin triangles (clothed bodies).
        static bool SkinUvSkin(GameObject original, CharacterCatalog.Character entry, out Color skin)
        {
            skin = Color.clear;
            if (original == null || entry == null || entry.skinUv == null) return false;
            var body = BodyRenderer(original, entry);
            Material mat = body != null ? body.sharedMaterials.FirstOrDefault(m => m != null) : null;
            if (mat == null || mat.mainTexture == null) return false;
            Color32[] px = TextureSampling.ReadPixels(mat.mainTexture, out int w, out int h);
            bool[] mask = TextureSampling.Erode(TextureSampling.Rasterize(entry.skinUv, 0, w, h), w, h, 2);
            skin = Albedo(TextureSampling.Median(px, mask, out int n), mat);
            return n > 0;
        }

        // The original's body renderer, by name from the catalog (it shares the catalog's skin UV layout).
        static SkinnedMeshRenderer BodyRenderer(GameObject original, CharacterCatalog.Character entry)
        {
            string name = CharacterCatalog.Instance.BodyRendererOf(entry);
            return original.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(r => r.sharedMesh != null && r.name == name);
        }

        // Painted body skin albedo of an original, measured on its own body texture with the catalog's skin UVs.
        public static bool OriginalBodySkin(GameObject original, CharacterCatalog.Character entry, out Color skin)
        {
            skin = Color.clear;
            var catalog = CharacterCatalog.Instance;
            if (original == null || catalog.skinUvMesh == null) return false;
            var body = BodyRenderer(original, entry);
            if (body == null) return false;
            Material[] mats = body.sharedMaterials;
            Material mat = mats.FirstOrDefault(m => m == catalog.body.skinMaterial)
                ?? (mats.Length > catalog.skinUvSubmesh ? mats[catalog.skinUvSubmesh] : mats.FirstOrDefault(m => m != null));
            if (mat == null || mat.mainTexture == null) return false;
            Color32[] px = TextureSampling.ReadPixels(mat.mainTexture, out int w, out int h);
            bool[] mask = TextureSampling.Erode(TextureSampling.Rasterize(catalog.skinUvMesh, catalog.skinUvSubmesh, w, h), w, h, 2);
            skin = Albedo(TextureSampling.Median(px, mask, out int n), mat);
            return n > 0;
        }

        static string Describe(Color c) => c.maxColorComponent > 1f
            ? $"({c.r:F3}, {c.g:F3}, {c.b:F3})"
            : "#" + ColorUtility.ToHtmlStringRGB(c);
    }
}
