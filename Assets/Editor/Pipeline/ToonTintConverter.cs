using System.Collections.Generic;
using System.Linq;
using UMA;
using UMA.CharacterSystem;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Converts the selected UMA avatars to the tintable toon format in one step: UMA materials -> Toon Tintable twins
    // (TintableMaterials), face/hair masks (HeadTintMaskBuilder), then colours matched to the original
    // (OriginalTintMatcher). Optional skin/cloth colours override the matched ones.
    public static class ToonTintConverter
    {
        public static string ConvertSelection(string skinHex, string clothHex)
        {
            var log = new List<string>();
            var avatars = Selection.gameObjects.Select(g => g.GetComponent<DynamicCharacterAvatar>()).Where(a => a != null).ToList();
            if (avatars.Count == 0) return "ERROR: no DynamicCharacterAvatar in the selection (" + Selection.gameObjects.Length + " selected)";

            Color skin = Color.white, cloth = Color.white;
            bool hasSkin = !string.IsNullOrEmpty(skinHex), hasCloth = !string.IsNullOrEmpty(clothHex);
            if (hasSkin && !ColorUtility.TryParseHtmlString(skinHex, out skin)) return "ERROR: bad skin colour " + skinHex;
            if (hasCloth && !ColorUtility.TryParseHtmlString(clothHex, out cloth)) return "ERROR: bad cloth colour " + clothHex;

            var umaMats = new List<UMAMaterial>();
            foreach (var a in avatars)
            {
                UMAData d = a.umaData != null ? a.umaData : a.GetComponent<UMAData>();
                if (d == null || d.generatedMaterials == null) { log.Add("WARNING: " + a.name + " is not generated, its materials were not collected"); continue; }
                umaMats.AddRange(d.generatedMaterials.materials.Select(gm => gm.umaMaterial));
            }
            TintableMaterials.Convert(umaMats, log);

            foreach (var a in avatars)
            {
                a.GenerateNow();
                HeadTintMaskBuilder.ApplyToAvatar(a.umaData, log);
                OriginalTintMatcher.Match(a, log);
                var tint = a.GetComponent<ToonTintAvatar>();
                if (tint == null) continue;
                if (hasSkin) tint.skinColor = skin;
                if (hasCloth) tint.clothColor = cloth;
                tint.Apply();
                foreach (var smr in a.umaData ? a.umaData.GetRenderers() : Enumerable.Empty<SkinnedMeshRenderer>())
                    log.Add($"  {a.name}: " + string.Join(", ", smr.sharedMaterials.Select((m, i) => $"{i}:{(m != null ? m.name : "null")}[{ToonTintAvatar.RoleOf(m)}]")));
            }
            AssetDatabase.SaveAssets();
            return string.Join("\n", log);
        }
    }
}
