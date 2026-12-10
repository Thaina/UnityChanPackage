using System.Collections.Generic;
using System.Linq;
using UMA;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Toon/Toon -> Toon/Toon Tintable material twins, and repointing UMA materials at them. Works for any Toon/Toon
    // material; which source materials share one twin (the body skin and cloth) comes from CharacterCatalog.
    public static class TintableMaterials
    {
        public const string SourceShader = "Toon/Toon";
        public const string TintShader = ToonTintAvatar.TintShader;

        public static bool IsTintable(Material m) => m != null && m.shader != null && m.shader.name == TintShader;

        // Returns the tintable twin of a Toon/Toon material (created on first use), the material itself if it already
        // is tintable, or null if the shader is something else.
        public static Material TintableFor(Material source)
        {
            if (source == null) return null;
            if (IsTintable(source)) return source;
            if (source.shader.name != SourceShader) return null;

            var catalog = CharacterCatalog.Instance;
            Material shared = catalog.SharedTintableFor(source);
            if (shared != null) return shared;
            string path = catalog.tintableFolder + "/TT_" + source.name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            AssetUtil.EnsureFolder(catalog.tintableFolder);
            var m = new Material(source) { name = System.IO.Path.GetFileNameWithoutExtension(path) };
            m.shader = Shader.Find(TintShader);
            m.renderQueue = source.renderQueue;
            m.shaderKeywords = source.shaderKeywords;
            // No mask yet: the whole material takes _ClothTint until a mask is built for it.
            m.SetTexture("_TintMask", null);
            m.SetFloat("_SkinWeight", 0f);
            m.SetFloat("_HairWeight", 0f);
            m.SetColor("_SkinTint", Color.white);
            m.SetColor("_ClothTint", Color.white);
            m.SetColor("_HairTint", Color.white);
            m.SetColor("_SkinReference", Color.white);
            m.SetColor("_HairReference", Color.white);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        // Points every UMA material at its tintable twin. UMA materials are shared assets, so this changes every
        // avatar that uses them.
        public static void Convert(IEnumerable<UMAMaterial> umaMaterials, List<string> log)
        {
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var um in umaMaterials.Where(u => u != null).Distinct().OrderBy(u => u.name))
                {
                    Material twin = TintableFor(um.material);
                    if (twin == null) { log.Add($"skip {um.name}: shader {um.material?.shader.name}"); continue; }
                    if (twin == um.material) { log.Add($"ok   {um.name}: already {twin.name}"); continue; }
                    log.Add($"swap {um.name}: {um.material.name} -> {twin.name}");
                    um.material = twin;
                    EditorUtility.SetDirty(um);
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            AssetDatabase.SaveAssets();
        }
    }
}
