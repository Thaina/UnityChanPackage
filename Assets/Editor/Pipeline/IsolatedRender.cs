using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UnityChan.Pipeline
{
    // Renders only the given objects (nothing else in the scene) from a framing camera, in place: same pose, lights
    // and materials as in the scene. Objects are moved to a spare layer for the render and restored afterwards.
    public sealed class IsolatedRender : IDisposable
    {
        public const int Layer = 31;
        public readonly Camera Camera;
        public readonly RenderTexture Target;
        public int Width => Target.width;
        public int Height => Target.height;

        // hdr: linear half-float target (for measuring); otherwise an sRGB 8-bit target with MSAA (for viewing).
        public IsolatedRender(int width, int height, bool hdr = false, Color? background = null)
        {
            Camera = new GameObject("__IsolatedRenderCamera") { hideFlags = HideFlags.HideAndDontSave }.AddComponent<Camera>();
            Camera.enabled = false;
            Camera.clearFlags = CameraClearFlags.SolidColor;
            Camera.backgroundColor = background ?? Color.clear;
            Camera.fieldOfView = 20f;
            Camera.cullingMask = 1 << Layer;
            Target = hdr
                ? new RenderTexture(width, height, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear)
                : new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            Camera.targetTexture = Target;
        }

        // Points the camera at the bounds from the root's front, at a distance that fits the whole height (and width).
        public void Frame(Bounds bounds, Transform facing, float margin = 1.1f)
        {
            float dist = Mathf.Max(bounds.size.y, bounds.size.x) * 0.5f / Mathf.Tan(Camera.fieldOfView * 0.5f * Mathf.Deg2Rad) * margin;
            Camera.transform.position = bounds.center + facing.forward * dist;
            Camera.transform.LookAt(bounds.center);
            Camera.nearClipPlane = 0.01f;
            Camera.farClipPlane = dist * 3f;
        }

        public static Bounds BoundsOf(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToArray();
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.one);
            Bounds b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            return b;
        }

        public void FrameObject(GameObject go, float margin = 1.1f) => Frame(BoundsOf(go), go.transform, margin);

        // Renders the objects (and their children) alone and returns the pixels.
        public Color[] Render(params GameObject[] objects)
        {
            var layers = new Dictionary<GameObject, int>();
            foreach (var go in objects)
                foreach (var t in go.GetComponentsInChildren<Transform>(true))
                    if (!layers.ContainsKey(t.gameObject)) { layers[t.gameObject] = t.gameObject.layer; t.gameObject.layer = Layer; }
            try { Camera.Render(); }
            finally { foreach (var kv in layers) kv.Key.layer = kv.Value; }
            return ReadTarget();
        }

        public Color[] ReadTarget()
        {
            var prev = RenderTexture.active;
            RenderTexture.active = Target;
            bool hdr = Target.format == RenderTextureFormat.ARGBHalf;
            var t = new Texture2D(Width, Height, hdr ? TextureFormat.RGBAHalf : TextureFormat.RGBA32, false, hdr);
            t.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            RenderTexture.active = prev;
            Color[] px = t.GetPixels();
            UnityEngine.Object.DestroyImmediate(t);
            return px;
        }

        // Renders each object framed on its own and places the images side by side in one row; rows top to bottom.
        public static Texture2D Sheet(IList<GameObject[]> rows, int cellWidth, int cellHeight, Color background)
        {
            int cols = rows.Max(r => r.Length);
            var sheet = new Texture2D(cellWidth * cols, cellHeight * rows.Count, TextureFormat.RGBA32, false);
            var fill = Enumerable.Repeat(background, sheet.width * sheet.height).ToArray();
            sheet.SetPixels(fill);
            using (var r = new IsolatedRender(cellWidth, cellHeight, false, background))
                for (int row = 0; row < rows.Count; row++)
                    for (int col = 0; col < rows[row].Length; col++)
                    {
                        var go = rows[row][col];
                        if (go == null) continue;
                        r.FrameObject(go, 1.15f);
                        sheet.SetPixels(col * cellWidth, (rows.Count - 1 - row) * cellHeight, cellWidth, cellHeight, r.Render(go));
                    }
            sheet.Apply();
            return sheet;
        }

        public void Dispose()
        {
            if (Camera != null) UnityEngine.Object.DestroyImmediate(Camera.gameObject);
            if (Target != null) { Target.Release(); UnityEngine.Object.DestroyImmediate(Target); }
        }
    }
}
