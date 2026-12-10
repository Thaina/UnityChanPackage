using System.Collections.Generic;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Texture reading, UV-island masks and robust colour statistics shared by the colour measuring tools.
    public static class TextureSampling
    {
        // Reads sRGB 8-bit pixels (what an artist sees), whatever the importer settings are.
        public static Color32[] ReadPixels(Texture tex, out int w, out int h)
        {
            w = tex.width; h = tex.height;
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(tex, rt);
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false, false);
            t.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            t.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            Color32[] px = t.GetPixels32();
            Object.DestroyImmediate(t);
            return px;
        }

        // Marks the texels (w x h) covered by the given UV triangles.
        public static bool[] Rasterize(IEnumerable<(Vector2[] uv, int[] tris)> parts, int w, int h)
        {
            var mask = new bool[w * h];
            foreach (var (uv, ix) in parts)
                for (int i = 0; i + 2 < ix.Length; i += 3)
                {
                    Vector2 a = Scale(uv[ix[i]], w, h), b = Scale(uv[ix[i + 1]], w, h), c = Scale(uv[ix[i + 2]], w, h);
                    float d = (b.y - c.y) * (a.x - c.x) + (c.x - b.x) * (a.y - c.y);
                    if (Mathf.Abs(d) < 1e-9f) continue;
                    int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x))));
                    int x1 = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))));
                    int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y))));
                    int y1 = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))));
                    for (int y = y0; y <= y1; y++)
                        for (int x = x0; x <= x1; x++)
                        {
                            float px = x + 0.5f, py = y + 0.5f;
                            float w1 = ((b.y - c.y) * (px - c.x) + (c.x - b.x) * (py - c.y)) / d;
                            float w2 = ((c.y - a.y) * (px - c.x) + (a.x - c.x) * (py - c.y)) / d;
                            if (w1 >= 0 && w2 >= 0 && 1 - w1 - w2 >= 0) mask[y * w + x] = true;
                        }
                }
            return mask;
        }

        // Rasterizes one submesh of a mesh.
        public static bool[] Rasterize(Mesh mesh, int submesh, int w, int h) =>
            Rasterize(new[] { (mesh.uv, mesh.GetIndices(submesh)) }, w, h);

        static Vector2 Scale(Vector2 uv, int w, int h) => new Vector2(uv.x * w, uv.y * h);

        // Shrinks a mask by `steps` texels, so edge texels blended with neighbouring paint are left out.
        public static bool[] Erode(bool[] mask, int w, int h, int steps)
        {
            for (int k = 0; k < steps; k++)
            {
                var next = (bool[])mask.Clone();
                for (int y = 1; y < h - 1; y++)
                    for (int x = 1; x < w - 1; x++)
                    {
                        int i = y * w + x;
                        if (mask[i] && !(mask[i - 1] && mask[i + 1] && mask[i - w] && mask[i + w])) next[i] = false;
                    }
                mask = next;
            }
            return mask;
        }

        // Per-channel median of the opaque texels inside the mask (robust against painted shading and highlights).
        // White when the mask is empty.
        public static Color Median(Color32[] px, bool[] mask, out int count)
        {
            var hr = new int[256]; var hg = new int[256]; var hb = new int[256];
            count = 0;
            for (int i = 0; i < px.Length; i++)
                if (mask[i] && px[i].a > 0) { hr[px[i].r]++; hg[px[i].g]++; hb[px[i].b]++; count++; }
            if (count == 0) return Color.white;
            return new Color(Mid(hr, count) / 255f, Mid(hg, count) / 255f, Mid(hb, count) / 255f, 1f);
        }

        // Per-channel median of float samples (r, g, b lists); 1 for an empty channel.
        public static Color Median(List<float>[] rgb)
        {
            float M(List<float> l) { if (l.Count == 0) return 1f; l.Sort(); return l[l.Count / 2]; }
            return new Color(M(rgb[0]), M(rgb[1]), M(rgb[2]), 1f);
        }

        static int Mid(int[] hist, int total)
        {
            int acc = 0;
            for (int v = 0; v < 256; v++) { acc += hist[v]; if (acc * 2 >= total) return v; }
            return 255;
        }
    }
}
