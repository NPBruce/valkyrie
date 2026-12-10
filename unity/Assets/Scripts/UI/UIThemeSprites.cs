using UnityEngine;

namespace Assets.Scripts.UI
{
    /// <summary>
    /// Cached procedural 9-sliced sprites and atmospheric backdrop for Valkyrie's dark-obsidian & brass UI theme.
    /// </summary>
    public static class UIThemeSprites
    {
        private static Sprite roundedFillSprite;
        private static Sprite roundedBorderSprite;
        private static Sprite pillSprite;
        private static readonly System.Collections.Generic.Dictionary<string, Texture2D> vignetteCache =
            new System.Collections.Generic.Dictionary<string, Texture2D>();

        public static Sprite GetRoundedFillSprite()
        {
            if (roundedFillSprite == null)
            {
                roundedFillSprite = CreateRoundedSprite(64, 12f, 0f, 14f, applyGradient: true);
            }
            return roundedFillSprite;
        }

        public static Sprite GetRoundedBorderSprite()
        {
            if (roundedBorderSprite == null)
            {
                roundedBorderSprite = CreateRoundedSprite(64, 12f, 2.2f, 14f, applyGradient: false);
            }
            return roundedBorderSprite;
        }

        public static Sprite GetPillSprite()
        {
            if (pillSprite == null)
            {
                pillSprite = CreateRoundedSprite(32, 14f, 0f, 15f, applyGradient: false);
            }
            return pillSprite;
        }

        public static Texture2D GetVignetteBackdropTexture()
        {
            UIThemePalette palette = UITheme.Current;
            if (vignetteCache.TryGetValue(palette.Name, out Texture2D cached) && cached != null)
            {
                return cached;
            }

            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ny = (y / (float)(size - 1)) * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x / (float)(size - 1)) * 2f - 1f;
                    float dist = Mathf.Sqrt(nx * nx * 0.7f + ny * ny);
                    float glow = Mathf.Clamp01(1f - dist * 0.78f);
                    pixels[y * size + x] = Color.Lerp(palette.BackdropEdge, palette.BackdropCenter, glow);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            vignetteCache[palette.Name] = tex;
            return tex;
        }

        public static void AddScreenBackdrop(string tag = "")
        {
            if (string.IsNullOrEmpty(tag)) tag = Game.DIALOG;
            UIElement backdrop = new UIElement(tag);
            backdrop.SetLocation(0, 0, UIScaler.GetWidthUnits(), UIScaler.GetHeightUnits());
            backdrop.SetImage(GetVignetteBackdropTexture());
        }

        private static Sprite CreateRoundedSprite(
            int size,
            float radius,
            float borderThickness,
            float sliceInset,
            bool applyGradient)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            float half = size * 0.5f;
            float innerHalf = half - radius;
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float dy = Mathf.Max(0f, Mathf.Abs((y + 0.5f) - half) - innerHalf);
                float vNorm = y / (float)(size - 1);
                float shade = applyGradient ? Mathf.Lerp(0.88f, 1.12f, vNorm) : 1f;
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Abs((x + 0.5f) - half) - innerHalf);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy) - radius;
                    float outerAlpha = Mathf.Clamp01(0.5f - dist);

                    float alpha = outerAlpha;
                    if (borderThickness > 0f)
                    {
                        float innerAlpha = Mathf.Clamp01(0.5f - (dist + borderThickness));
                        alpha = Mathf.Clamp01(outerAlpha - innerAlpha);
                    }

                    float c = Mathf.Clamp01(shade);
                    pixels[y * size + x] = new Color(c, c, c, alpha);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);

            return Sprite.Create(
                tex,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(sliceInset, sliceInset, sliceInset, sliceInset));
        }
    }
}
