using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UI
{
    /// <summary>
    /// Cached high-resolution 9-sliced theme sprites (AI-crafted MoM Art-Deco & Descent Runestone
    /// with procedural fallback) and atmospheric backdrops for UITheme.
    /// </summary>
    public static class UIThemeSprites
    {
        private static readonly Dictionary<UIThemeCornerStyle, Sprite> fillCache =
            new Dictionary<UIThemeCornerStyle, Sprite>();
        private static readonly Dictionary<UIThemeCornerStyle, Sprite> borderCache =
            new Dictionary<UIThemeCornerStyle, Sprite>();
        private static readonly Dictionary<string, Sprite> resourcePanelCache =
            new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, Sprite> resourceButtonCache =
            new Dictionary<string, Sprite>();
        private static Sprite pillSprite;
        private static readonly Dictionary<string, Texture2D> vignetteCache =
            new Dictionary<string, Texture2D>();
        private static readonly Dictionary<string, Texture2D> editorGridCache =
            new Dictionary<string, Texture2D>();

        public static Sprite GetRoundedFillSprite()
        {
            return GetFillSprite(UITheme.Current.CornerStyle);
        }

        public static Sprite GetRoundedBorderSprite()
        {
            return GetBorderSprite(UITheme.Current.CornerStyle);
        }

        public static Sprite GetPanelSprite()
        {
            return GetPanelSpriteFor(UITheme.Current.Name);
        }

        public static Sprite GetPanelSpriteFor(string themeName)
        {
            if (themeName == "MoM")
            {
                return Load9SliceResource("sprites/theme/panel_mom", new Vector4(46, 46, 46, 46), resourcePanelCache)
                    ?? GetFillSprite(UITheme.MoM.CornerStyle);
            }
            if (themeName == "Descent")
            {
                return Load9SliceResource("sprites/theme/panel_descent", new Vector4(56, 56, 56, 56), resourcePanelCache)
                    ?? GetFillSprite(UITheme.Descent.CornerStyle);
            }
            return GetFillSprite(UITheme.Neutral.CornerStyle);
        }

        public static Sprite GetButtonSprite()
        {
            return GetButtonSpriteFor(UITheme.Current.Name);
        }

        public static Sprite GetButtonSpriteFor(string themeName)
        {
            if (themeName == "MoM")
            {
                return Load9SliceResource("sprites/theme/btn_mom", new Vector4(48, 28, 48, 28), resourceButtonCache)
                    ?? GetFillSprite(UITheme.MoM.CornerStyle);
            }
            if (themeName == "Descent")
            {
                return Load9SliceResource("sprites/theme/btn_descent", new Vector4(52, 28, 52, 28), resourceButtonCache)
                    ?? GetFillSprite(UITheme.Descent.CornerStyle);
            }
            return GetFillSprite(UITheme.Neutral.CornerStyle);
        }

        private static Sprite Load9SliceResource(
            string resourcePath,
            Vector4 border,
            Dictionary<string, Sprite> cache)
        {
            if (cache.TryGetValue(resourcePath, out Sprite cached) && cached != null)
            {
                return cached;
            }
            Texture2D tex = Resources.Load<Texture2D>(resourcePath);
            if (tex == null) return null;
            Sprite s = Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                1f,
                0,
                SpriteMeshType.FullRect,
                border);
            cache[resourcePath] = s;
            return s;
        }

        public static Sprite GetFillSprite(UIThemeCornerStyle style)
        {
            if (!fillCache.TryGetValue(style, out Sprite s) || s == null)
            {
                s = CreateShapedFillSprite(256, style, sliceInset: 44f);
                fillCache[style] = s;
            }
            return s;
        }

        public static Sprite GetBorderSprite(UIThemeCornerStyle style)
        {
            if (!borderCache.TryGetValue(style, out Sprite s) || s == null)
            {
                s = CreateShapedBorderSprite(256, style, sliceInset: 44f);
                borderCache[style] = s;
            }
            return s;
        }

        public static Sprite GetPillSprite()
        {
            if (pillSprite == null)
            {
                pillSprite = CreateShapedFillSprite(32, UIThemeCornerStyle.Rounded, sliceInset: 14f, applyDetails: false);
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

            if (palette.Name == "MoM")
            {
                Texture2D momBg = Resources.Load<Texture2D>("sprites/theme/bg_mom");
                if (momBg != null) { vignetteCache[palette.Name] = momBg; return momBg; }
            }
            else if (palette.Name == "Descent")
            {
                Texture2D d2eBg = Resources.Load<Texture2D>("sprites/theme/bg_descent");
                if (d2eBg != null) { vignetteCache[palette.Name] = d2eBg; return d2eBg; }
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
                    float dist = Mathf.Sqrt(nx * nx * 0.72f + ny * ny);
                    float glow = Mathf.Clamp01(1f - dist * 0.72f);
                    pixels[y * size + x] = Color.Lerp(palette.BackdropEdge, palette.BackdropCenter, glow);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            vignetteCache[palette.Name] = tex;
            return tex;
        }

        public static Texture2D GetEditorGridTexture()
        {
            UIThemePalette palette = UITheme.Current;
            if (editorGridCache.TryGetValue(palette.Name, out Texture2D cached) && cached != null)
            {
                return cached;
            }

            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;

            Color bg = palette.Name == "Descent"
                ? new Color(0.031f, 0.063f, 0.106f, 1f)
                : new Color(0.043f, 0.059f, 0.082f, 1f);
            Color minor = palette.Name == "Descent"
                ? new Color(0.11f, 0.25f, 0.42f, 0.28f)
                : new Color(0.22f, 0.28f, 0.36f, 0.26f);
            Color major = palette.Name == "Descent"
                ? new Color(0.22f, 0.48f, 0.74f, 0.48f)
                : new Color(0.42f, 0.48f, 0.52f, 0.44f);

            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                bool yMajor = y == 0;
                bool yMinor = (y % 32) == 0;
                for (int x = 0; x < size; x++)
                {
                    bool xMajor = x == 0;
                    bool xMinor = (x % 32) == 0;
                    Color c = bg;
                    if (xMajor || yMajor) c = Color.Lerp(bg, major, major.a);
                    else if (xMinor || yMinor) c = Color.Lerp(bg, minor, minor.a);
                    pixels[y * size + x] = c;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            editorGridCache[palette.Name] = tex;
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
                float cut = radius * 1.05f;
                float dBox = Mathf.Max(ax - half, ay - half);
                float dDiag = ((ax + ay) - (2f * half - cut)) * 0.70710678f;
                return Mathf.Max(dBox, dDiag);
            }
            if (style == UIThemeCornerStyle.ArtDecoStepped)
            {
                float step = radius * 0.52f;
                float dOuter = Mathf.Max(ax - (half - step), ay - half);
                float dInner = Mathf.Max(ax - half, ay - (half - step));
                return Mathf.Min(dOuter, dInner);
            }

            float innerHalf = half - radius;
            float dx = Mathf.Max(0f, ax - innerHalf);
            float dy = Mathf.Max(0f, ay - innerHalf);
            return Mathf.Sqrt(dx * dx + dy * dy) - radius;
        }

        private static Sprite CreateShapedFillSprite(
            int size,
            UIThemeCornerStyle style,
            float sliceInset,
            bool applyDetails = true)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            float half = size * 0.5f;
            float radius = size >= 128 ? 22f : 14f;
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ay = Mathf.Abs((y + 0.5f) - half);
                float vNorm = y / (float)(size - 1);
                float shade = applyDetails ? Mathf.Lerp(0.84f, 1.16f, vNorm) : 1f;
                for (int x = 0; x < size; x++)
                {
                    float ax = Mathf.Abs((x + 0.5f) - half);
                    float dist = SignedDistance(ax, ay, half, style, radius);
                    float alpha = Mathf.Clamp01(0.5f - dist);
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
                1f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(sliceInset, sliceInset, sliceInset, sliceInset));
        }

        private static Sprite CreateShapedBorderSprite(int size, UIThemeCornerStyle style, float sliceInset)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            float half = size * 0.5f;
            float radius = 22f;
            float borderThickness = style == UIThemeCornerStyle.Rounded ? 3.5f : 4.2f;
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float ay = Mathf.Abs((y + 0.5f) - half);
                for (int x = 0; x < size; x++)
                {
                    float ax = Mathf.Abs((x + 0.5f) - half);
                    float dist = SignedDistance(ax, ay, half, style, radius);
                    float outerAlpha = Mathf.Clamp01(0.5f - dist);
                    float innerAlpha = Mathf.Clamp01(0.5f - (dist + borderThickness));
                    float alpha = Mathf.Clamp01(outerAlpha - innerAlpha);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);

            return Sprite.Create(
                tex,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                1f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(sliceInset, sliceInset, sliceInset, sliceInset));
        }
    }
}
