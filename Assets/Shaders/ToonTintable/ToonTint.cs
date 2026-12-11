using UnityEngine;

// Applies tint colours to renderers. Two routes:
//  - Apply: MaterialPropertyBlock, one skin and one cloth colour per renderer.
//  - ApplyRendererValue: Renderer.SetShaderUserValue, one sRGB colour (0x00RRGGBB) per renderer, read by the
//    shader as unity_RendererUserValue when the material has _TintFromRenderer = 1. A renderer has only one value,
//    so the skin and the cloth must be drawn by different renderers.
public static class ToonTint
{
    static readonly int SkinTint = Shader.PropertyToID("_SkinTint");
    static readonly int ClothTint = Shader.PropertyToID("_ClothTint");
    static MaterialPropertyBlock block;

    public static void Apply(Renderer renderer, Color skin, Color cloth)
    {
        if (block == null) block = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(block);
        block.SetColor(SkinTint, skin);
        block.SetColor(ClothTint, cloth);
        renderer.SetPropertyBlock(block);
    }

    public static uint Pack(Color srgb)
    {
        uint r = (uint)Mathf.RoundToInt(Mathf.Clamp01(srgb.r) * 255f);
        uint g = (uint)Mathf.RoundToInt(Mathf.Clamp01(srgb.g) * 255f);
        uint b = (uint)Mathf.RoundToInt(Mathf.Clamp01(srgb.b) * 255f);
        return (r << 16) | (g << 8) | b;
    }

    public static Color Unpack(uint v) => new Color(((v >> 16) & 255u) / 255f, ((v >> 8) & 255u) / 255f, (v & 255u) / 255f);

    public static bool ApplyRendererValue(Renderer renderer, Color color)
    {
        uint value = Pack(color);
        if (renderer is SkinnedMeshRenderer smr) { smr.SetShaderUserValue(value); return true; }
        if (renderer is MeshRenderer mr) { mr.SetShaderUserValue(value); return true; }
        return false;
    }
}