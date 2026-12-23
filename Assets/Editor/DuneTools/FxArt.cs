// T58: soft-edged pictures and see-through materials for sand puffs, sand patches and far birds,
// so they no longer look like hard squares.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DuneTools
{
    public static class FxArt
    {
        const int Size = 64;
        static readonly Dictionary<string, Texture2D> painted = new Dictionary<string, Texture2D>();

        // See-through particle or lit material whose edges fade with the picture.
        public static Material Soft(string folder, string name, string shader, Color colour, Texture2D picture)
        {
            var m = new Material(TestSceneBuilder.FindShaderOrFail(shader));
            m.SetColor("_BaseColor", colour);
            m.SetTexture("_BaseMap", picture);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0f);
            // T73: no shine on the see-through rim; it drew pale outlines around every sand patch.
            m.SetFloat("_BlendModePreserveSpecular", 0f);
            m.SetFloat("_SpecularHighlights", 0f);
            m.SetFloat("_EnvironmentReflections", 0f);
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            TestSceneBuilder.SaveAsset(m, folder + "/" + name + ".mat");
            return m;
        }

        // Round puff with a slightly ragged edge.
        public static Texture2D Puff(string folder)
        {
            return Paint(folder, "FxPuff", (x, y) =>
            {
                float ragged = Mathf.PerlinNoise(x * 3f + 7f, y * 3f + 7f) * 0.45f;
                float a = Mathf.Clamp01(1f - Mathf.Sqrt(x * x + y * y) - ragged * 0.6f);
                return Mathf.SmoothStep(0f, 1f, a * 1.6f);
            });
        }

        // A far bird: two bent wings.
        public static Texture2D Bird(string folder)
        {
            return Paint(folder, "FxBird", (x, y) =>
            {
                float side = Mathf.Abs(x);
                float line = 0.35f * Mathf.Sin(side * Mathf.PI * 0.85f) - 0.1f;
                float thick = 0.17f * (1f - side) + 0.02f;
                return side > 0.95f ? 0f : Mathf.Clamp01((thick - Mathf.Abs(y - line)) * 14f);
            });
        }

        // alpha(x, y) with x and y from -1 to 1; the colour is always white.
        public static Texture2D Paint(string folder, string name, System.Func<float, float, float> alpha)
        {
            // T73: painting a picture again replaced the file and left earlier materials without one
            // (the board's sand spray became hard squares).
            string path = folder + "/" + name + ".asset";
            if (painted.TryGetValue(path, out var ready) && ready != null) return ready;
            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color[Size * Size];
            for (int py = 0; py < Size; py++)
                for (int px = 0; px < Size; px++)
                {
                    bool edge = px == 0 || py == 0 || px == Size - 1 || py == Size - 1;
                    float a = edge ? 0f : alpha((px + 0.5f) / Size * 2f - 1f, (py + 0.5f) / Size * 2f - 1f);
                    pixels[py * Size + px] = new Color(1f, 1f, 1f, a);
                }
            tex.SetPixels(pixels);
            tex.Apply();
            TestSceneBuilder.SaveAsset(tex, path);
            painted[path] = tex;
            return tex;
        }
    }
}
