using UMA;
using UMA.CharacterSystem;
using UnityEngine;

// Tints a UMA avatar per submesh through per-submesh MaterialPropertyBlocks (Renderer.SetPropertyBlock(block, submeshIndex)).
// Every Toon Tintable submesh gets the skin, cloth and hair colours; its material's _TintMask decides which texels take
// which (R = skin, G = hair, rest = cloth). Body skin and face skin share the skin colour.
// Re-applied after every UMA build, since UMA replaces the renderer mesh (see Update for editor-time builds).
[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(DynamicCharacterAvatar))]
public class ToonTintAvatar : MonoBehaviour
{
    static readonly int SkinTintId = Shader.PropertyToID("_SkinTint");
    static readonly int ClothTintId = Shader.PropertyToID("_ClothTint");
    static readonly int HairTintId = Shader.PropertyToID("_HairTint");
    static readonly int SkinWeightId = Shader.PropertyToID("_SkinWeight");
    static readonly int HairWeightId = Shader.PropertyToID("_HairWeight");
    static readonly int HeadDetailId = Shader.PropertyToID("_HeadDetail");
    public const string TintShader = "Toon/Toon Tintable";

    // HDR: matching an original whose body material shades brighter can need components above 1.
    [Tooltip("Target skin colour (sRGB) for body and face. The texture is recoloured relative to the material's _SkinReference.")]
    [ColorUsage(false, true)]
    public Color skinColor = new Color32(0xFE, 0xDC, 0xB5, 0xFF);
    [Tooltip("Target hair colour (sRGB). The texture is recoloured relative to the material's _HairReference.")]
    public Color hairColor = Color.white;
    [Tooltip("Cloth colour (sRGB) of the body materials, multiplied with the texture. White keeps the painted colours.")]
    [ColorUsage(false, true)]
    public Color clothColor = Color.white;
    [Tooltip("Colour (sRGB) multiplied with the non-skin, non-hair texels of head materials (eyes, mouth, ornaments). White keeps the painted colours.")]
    public Color headDetailColor = Color.white;

    MaterialPropertyBlock block;
    UMAData hooked;

    void OnEnable()
    {
        Hook();
        Apply();
#if UNITY_EDITOR
        // Edit-mode Update only runs when something repaints; the editor loop runs every tick.
        if (!Application.isPlaying) UnityEditor.EditorApplication.update += Update;
#endif
    }

    void OnDisable()
    {
        Unhook();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.update -= Update;
#endif
    }
    void OnValidate() { if (isActiveAndEnabled) Apply(); }

    public void SetColors(Color skin, Color cloth) { skinColor = skin; clothColor = cloth; Apply(); }
    public void SetColors(Color skin, Color hair, Color cloth) { skinColor = skin; hairColor = hair; clothColor = cloth; Apply(); }

    // What a tintable material recolours, from its mask weights (for reports).
    public static string RoleOf(Material m)
    {
        if (m == null || m.shader == null || m.shader.name != TintShader) return "-";
        bool skin = m.GetFloat(SkinWeightId) > 0f && m.GetTexture("_TintMask") != null;
        bool hair = m.GetFloat(HairWeightId) > 0f && m.GetTexture("_TintMask") != null;
        string role = (skin ? "skin+" : "") + (hair ? "hair+" : "") + (IsHead(m) ? "detail" : "cloth");
        return role;
    }

    // Face, eye and hair materials (flag set by the pipeline from slot groups); their remaining texels are not cloth.
    public static bool IsHead(Material m) => m.GetFloat(HeadDetailId) > 0.5f;

    void Hook()
    {
        var avatar = GetComponent<DynamicCharacterAvatar>();
        UMAData data = avatar != null ? avatar.umaData : null;
        if (data == null) data = GetComponent<UMAData>();
        if (data == hooked) return;
        Unhook();
        hooked = data;
        if (hooked != null) hooked.OnCharacterUpdated += OnUpdated;
    }

    void Unhook()
    {
        if (hooked != null) hooked.OnCharacterUpdated -= OnUpdated;
        hooked = null;
    }

    void OnUpdated(UMAData data) => Apply();

    // UMA's editor-time builds (DynamicCharacterAvatar.BuildNow / RegenerateNow: scene load, wardrobe or recipe
    // edits) call GenerateSingleUMA(data, fireEvents: false), so OnCharacterUpdated is not raised and the new
    // renderer would keep no tint. Re-apply whenever the generated renderer, mesh or materials change.
    int appliedSignature;

    void Update()
    {
        if (this == null) return;
        if (Signature() != appliedSignature) Apply();
    }

    int Signature()
    {
        int h = 17;
        foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            h = h * 31 + r.GetHashCode();
            h = h * 31 + (r.sharedMesh != null ? r.sharedMesh.GetHashCode() : 0);
            foreach (var m in r.sharedMaterials) h = h * 31 + (m != null ? m.GetHashCode() : 0);
        }
        return h;
    }

    public void Apply()
    {
        Hook();
        appliedSignature = Signature();
        if (block == null) block = new MaterialPropertyBlock();
        foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            Material[] mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
            {
                Material m = mats[i];
                if (m == null || m.shader == null || m.shader.name != TintShader) continue;
                r.GetPropertyBlock(block, i);
                block.SetColor(SkinTintId, skinColor);
                block.SetColor(HairTintId, hairColor);
                block.SetColor(ClothTintId, IsHead(m) ? headDetailColor : clothColor);
                r.SetPropertyBlock(block, i);
            }
        }
    }
}
