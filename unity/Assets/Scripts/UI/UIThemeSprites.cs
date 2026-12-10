using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UI
{
    /// <summary>
    /// Cached procedural 9-sliced sprites (rounded, Art-Deco stepped, and chamfered) and backdrops for UITheme.
    /// </summary>
    public static class UIThemeSprites
    {
        private static readonly Dictionary<UIThemeCornerStyle, Sprite> fillCache =
            new Dictionary<UIThemeCornerStyle, Sprite>();
        private static readonly Dictionary<UIThemeCornerStyle, Sprite> borderCache =
            new Dictionary<UIThemeCornerStyle, Sprite>();
        private static Sprite pillSprite;
        private static readonly Dictionary<string, Texture2D> vignetteCache =
            new Dictionary<string, Texture2D>();

        public static Sprite GetRoundedFillSprite()
        {
            return GetFillSprite(UITheme.Current.CornerStyle);
        }

        public static Sprite GetRoundedBorderSprite()
        {
            return GetBorderSprite(UITheme.Current.CornerStyle);
        }

        public static Sprite GetFillSprite(UIThemeCornerStyle style)
        {
            if (!fillCache.TryGetValue(style, out Sprite s) || s == null)
            {
                s = CreateShapedSprite(64, style, borderThickness: 0f, sliceInset: 16f, applyGradient: true);
                fillCache[style] = s;
            }
            return s;
        }

        public static Sprite GetBorderSprite(UIThemeCornerStyle style)
        {
            if (!borderCache.TryGetValue(style, out Sprite s) || s == null)
            {
                s = CreateShapedSprite(64, style, borderThickness: 2.2f, sliceInset: 16f, applyGradient: false);
                borderCache[style] = s;
            }
            return s;
        }

        public static Sprite GetPillSprite()
        {
            if (pillSprite == null)
            {
                pillSprite = CreateShapedSprite(32, UIThemeCornerStyle.Rounded, borderThickness: 0f, sliceInset: 15f, applyGradient: false);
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

        private static float SignedDistance(float ax, float ay, float half, UIThemeCornerStyle style, float radius)
        {
            if (style == UIThemeCornerStyle.Chamfered)
            {
                float cut = radius * 0.9f;
                float dBox = Mathf.Max(ax - half, ay - half);
                float dDiag = ((ax + ay) - (2f * half - cut)) * 0.70710678f;
                return Mathf.Max(dBox, dDiag);
            }
            if (style == UIThemeCornerStyle.ArtDecoStepped)
            {
                float step = radius * 0.48f;
                float dOuter = Mathf.Max(ax - (half - step), ay - half);
                float dInner = Mathf.Max(ax - half, ay - (half - step));
                return Mathf.Min(dOuter, dInner);
            }

            float innerHalf = half - radius;
            float dx = Mathf.Max(0f, ax - innerHalf);
            float dy = Mathf.Max(0f, ay - innerHalf);
            return Mathf.Sqrt(dx * dx + dy * dy) - radius;
        }

        private static Sprite CreateShapedSprite(
            int size,
            UIThemeCornerStyle style,
            float borderThickness,
            float sliceInset,
            bool applyGradient)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            float half = size * 0.5f;
            float radius = size >= 64 ? 12f : 14f;
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ay = Mathf.Abs((y + 0.5f) - half);
                float vNorm = y / (float)(size - 1);
                float shade = applyGradient ? Mathf.Lerp(0.88f, 1.12f, vNorm) : 1f;
                for (int x = 0; x < size; x++)
                {
                    float ax = Mathf.Abs((x + 0.5f) - half);
                    float dist = SignedDistance(ax, ay, half, style, radius);
                    float outerAlpha = Mathf.Clamp01(0.5f - dist);

                    float alpha = outerAlpha;
                    if (borderThickness > 0f)
                    {
                        float innerAlpha = Mathf.Clamp01(0.5f - (dist + borderThickness));
                        alpha = Mathf.Clamp01(outerAlpha - innerAlpha);
                        if (style == UIThemeCornerStyle.ArtDecoStepped)
                        {
                            // Subtle secondary Art-Deco inner hairline
                            float innerLineOuter = Mathf.Clamp01(0.5f - (dist + borderThickness + 2.2f));
                            float innerLineInner = Mathf.Clamp01(0.5f - (dist + borderThickness + 3.2f));
                            alpha = Mathf.Clamp01(alpha + (innerLineOuter - innerLineInner) * 0.45f);
                        }
                    }

                    float grain = 0f;
                    if (applyGradient && style == UIThemeCornerStyle.ArtDecoStepped)
                    {
                        // Subtle 1920s archival paper / walnut grain
                        int hash = ((x * 73856093) ^ (y * 19349663)) & 255;
                        grain = ((hash / 255f) - 0.5f) * 0.045f;
                    }
                    float c = Mathf.Clamp01(shade + grain);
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
