using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Builds a tint mask for a head texture: R = face skin, G = hair. A texel is in the face (hair) mask when it lies
    // in the UV islands of the face (hair) slots AND its colour is close to the measured face (hair) colour, so painted
    // details inside the islands (eyebrows, mouth, blush, bows, hair ornaments) keep their colour.
    public static class HeadTintMaskBuilder
    {
        public const string MaskFolder = "Assets/Shaders/ToonTintable/Masks";

        public struct Result
        {
            public Texture2D mask;
            public Color skinReference, hairReference;
            public int skinTexels, hairTexels;
        }

        // Slot groups (SlotDataAsset.slotGroup, set by the slot builder) whose UVs are face skin or hair.
        public const string FaceGroup = "Face", HairGroup = "Hair", BaseSkinGroup = "BaseSkin";
        static readonly int HeadDetailId = Shader.PropertyToID("_HeadDetail");
        // ModelRaceBuilder names eye slots <prefix>_Eye; they are in the Face group (worn with the face recipe).
        public const string EyeSuffix = "_Eye";

        // For every texture drawn by an avatar's tintable face or hair slots, builds the mask and sets it, with the
        // measured skin and hair reference colours, on every tintable material drawing that texture. Shared body
        // materials (CharacterCatalog.sharedTintable) keep their own mask.
        public static void ApplyToAvatar(UMA.UMAData data, List<string> log)
        {
            if (data == null || data.umaRecipe == null) return;
            var catalog = CharacterCatalog.Instance;
            var byTexture = new Dictionary<Texture, (List<(Vector2[], int[])> face, List<(Vector2[], int[])> hair, List<(Vector2[], int[])> eye, List<(Vector2[], int[])> skin, HashSet<Material> mats)>();
            var headMats = new Dictionary<Material, bool>();
            foreach (UMA.SlotData s in data.umaRecipe.slotDataList)
            {
                if (s == null || s.material == null || s.asset == null || s.asset.meshData == null) continue;
                Material m = s.material.material;
                if (!TintableMaterials.IsTintable(m)) continue;
                bool head = s.asset.slotGroup == FaceGroup || s.asset.slotGroup == HairGroup;
                headMats[m] = headMats.TryGetValue(m, out bool h) ? h || head : head;
                if (catalog.IsShared(m) || m.mainTexture == null) continue;
                if (!byTexture.TryGetValue(m.mainTexture, out var entry))
                    byTexture[m.mainTexture] = entry = (new List<(Vector2[], int[])>(), new List<(Vector2[], int[])>(), new List<(Vector2[], int[])>(), new List<(Vector2[], int[])>(), new HashSet<Material>());
                entry.mats.Add(m);
                string group = s.asset.slotGroup;
                // The male body's skin shares its texture with the outfit, so it is masked like a face (shared female skin is skipped above).
                if (group != FaceGroup && group != HairGroup && group != BaseSkinGroup) continue;
                var uvTris = (s.asset.meshData.uv, s.asset.meshData.submeshes[0].GetBaseTriangles());
                // Irises are often painted in skin-like browns; eyes keep their colour whatever the skin or hair tint.
                if (s.asset.slotName.EndsWith(EyeSuffix)) entry.eye.Add(uvTris);
                else (group == HairGroup ? entry.hair : group == BaseSkinGroup ? entry.skin : entry.face).Add(uvTris);
            }

            // Eyes, mouth and other head details are not cloth: they take ToonTintAvatar.headDetailColor.
            foreach (var kv in headMats)
                if (kv.Key.GetFloat(HeadDetailId) != (kv.Value ? 1f : 0f)) { kv.Key.SetFloat(HeadDetailId, kv.Value ? 1f : 0f); EditorUtility.SetDirty(kv.Key); }

            foreach (var kv in byTexture)
            {
                if (kv.Value.face.Count == 0 && kv.Value.hair.Count == 0 && kv.Value.skin.Count == 0) continue;
                var res = Build(kv.Key, kv.Value.face, kv.Value.hair, kv.Value.eye, kv.Value.skin);
                Texture2D mask = Save(res.mask, kv.Key.name);
                foreach (Material m in kv.Value.mats)
                {
                    m.SetTexture("_TintMask", mask);
                    m.SetFloat("_SkinWeight", kv.Value.face.Count + kv.Value.skin.Count > 0 ? 1f : 0f);
                    m.SetColor("_SkinReference", res.skinReference);
                    m.SetFloat("_HairWeight", kv.Value.hair.Count > 0 ? 1f : 0f);
                    m.SetColor("_HairReference", res.hairReference);
                    EditorUtility.SetDirty(m);
                }
                log.Add($"mask {mask.name}: skin ref #{ColorUtility.ToHtmlStringRGB(res.skinReference)} ({res.skinTexels} texels), hair ref #{ColorUtility.ToHtmlStringRGB(res.hairReference)} ({res.hairTexels} texels) -> {string.Join(", ", kv.Value.mats.Select(m => m.name))}");
            }
            AssetDatabase.SaveAssets();
        }

        // faceUv/hairUv: (uv, triangles) of every face and hair slot drawn with this texture.
        // skinUv: BaseSkin slots, skin by the union classification, so wholly skin whatever their painted shading.
        public static Result Build(Texture texture, List<(Vector2[] uv, int[] tris)> faceUv, List<(Vector2[] uv, int[] tris)> hairUv, List<(Vector2[] uv, int[] tris)> eyeUv = null, List<(Vector2[] uv, int[] tris)> skinUv = null)
        {
            Color32[] px = TextureSampling.ReadPixels(texture, out int w, out int h);
            bool[] skin = TextureSampling.Rasterize(skinUv ?? new List<(Vector2[], int[])>(), w, h);
            bool[] face = Or(TextureSampling.Rasterize(faceUv, w, h), skin);
            bool[] hair = TextureSampling.Rasterize(hairUv, w, h);
            bool[] eye = TextureSampling.Rasterize(eyeUv ?? new List<(Vector2[], int[])>(), w, h);
            for (int i = 0; i < face.Length; i++)
                if (eye[i]) { face[i] = false; hair[i] = false; }

            Color skinRef = TextureSampling.Median(px, TextureSampling.Erode(face, w, h, 2), out _);
            Color hairRef = TextureSampling.Median(px, TextureSampling.Erode(hair, w, h, 2), out _);

            var r = new float[w * h];
            var g = new float[w * h];
            for (int i = 0; i < px.Length; i++)
            {
                if (skin[i] && !eye[i]) r[i] = 1f;
                else if (face[i]) r[i] = SkinWeight(px[i], skinRef);
                if (hair[i]) g[i] = HairWeight(px[i], hairRef);
            }
            // Grow past island borders so bilinear and mip sampling at the seams stays inside the mask.
            Dilate(r, Or(face, eye), w, h, 3);
            Dilate(g, Or(hair, eye), w, h, 3);

            var mask = new Texture2D(w, h, TextureFormat.RGBA32, false, true);
            var outPx = new Color32[w * h];
            int sk = 0, hk = 0;
            for (int i = 0; i < outPx.Length; i++)
            {
                byte rb = (byte)Mathf.RoundToInt(Mathf.Clamp01(r[i]) * 255f), gb = (byte)Mathf.RoundToInt(Mathf.Clamp01(g[i]) * 255f);
                outPx[i] = new Color32(rb, gb, 0, 255);
                if (rb > 127) sk++;
                if (gb > 127) hk++;
            }
            mask.SetPixels32(outPx);
            mask.Apply();
            return new Result { mask = mask, skinReference = skinRef, hairReference = hairRef, skinTexels = sk, hairTexels = hk };
        }

        // Saves the mask as a linear PNG with the same import settings as the body mask and returns the imported asset.
        public static Texture2D Save(Texture2D mask, string name)
        {
            string path = MaskFolder + "/TintMask_" + name + ".png";
            File.WriteAllBytes(path, mask.EncodeToPNG());
            Object.DestroyImmediate(mask);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.sRGBTexture = false;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = true;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // Skin: same hue (chromaticity) and similar brightness. Painted shading on these faces is light, so the
        // brightness window is narrow enough to exclude brown eyebrows and the mouth, whose hue is close to skin.
        static float SkinWeight(Color32 c, Color reference)
        {
            float dc = ChromaDistance(c, reference);
            float dl = Mathf.Abs(Mathf.Log(Mathf.Max(Luma(c), 0.01f) / Mathf.Max(Luma(reference), 0.01f)));
            return (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.025f, 0.05f, dc))) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 0.5f, dl)));
        }

        // Hair: hue angle only. Hair is painted from highlight to deep shadow and often fades to white or grey
        // (e.g. Akaza), so brightness and saturation are not constrained; unsaturated and dark texels count as hair.
        // Ornaments of a clearly different hue (bows, clips) are excluded; ones of the same hue are recoloured with it.
        static float HairWeight(Color32 c, Color reference)
        {
            float r = c.r / 255f, g = c.g / 255f, b = c.b / 255f;
            float max = Mathf.Max(r, Mathf.Max(g, b)), min = Mathf.Min(r, Mathf.Min(g, b));
            if (max < 0.1f || (max - min) / Mathf.Max(max, 1e-3f) < 0.15f) return 1f;
            float dh = Mathf.Abs(Mathf.DeltaAngle(Hue(r, g, b), Hue(reference.r, reference.g, reference.b)));
            return 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(25f, 45f, dh));
        }

        static float Hue(float r, float g, float b) => Mathf.Atan2(Mathf.Sqrt(3f) * (g - b), 2f * r - g - b) * Mathf.Rad2Deg;

        static float ChromaDistance(Color32 c, Color reference)
        {
            Vector3 a = Chroma(c.r / 255f, c.g / 255f, c.b / 255f), b = Chroma(reference.r, reference.g, reference.b);
            return (a - b).magnitude;
        }

        static Vector3 Chroma(float r, float g, float b)
        {
            float s = Mathf.Max(r + g + b, 0.03f);
            return new Vector3(r / s, g / s, b / s);
        }

        static float Luma(Color32 c) => (0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b) / 255f;
        static float Luma(Color c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;

        static bool[] Or(bool[] a, bool[] b) => a.Select((v, i) => v || b[i]).ToArray();

        // Copies weights outward into texels outside the islands only, never over another island's values.
        static void Dilate(float[] v, bool[] inside, int w, int h, int steps)
        {
            var filled = (bool[])inside.Clone();
            for (int k = 0; k < steps; k++)
            {
                var add = new List<(int, float)>();
                for (int y = 1; y < h - 1; y++)
                    for (int x = 1; x < w - 1; x++)
                    {
                        int i = y * w + x;
                        if (filled[i]) continue;
                        float best = -1f;
                        foreach (int n in new[] { i - 1, i + 1, i - w, i + w })
                            if (filled[n] && v[n] > best) best = v[n];
                        if (best >= 0f) add.Add((i, best));
                    }
                foreach (var (i, val) in add) { v[i] = val; filled[i] = true; }
            }
        }
    }
}
