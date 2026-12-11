using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UI.Widgets
{
    /// <summary>
    /// Cached procedural high-DPI sprites for mock-faithful UIWidgets
    /// (knobs, tracks, parchment plaques, ledger cards, and toggle indicators).
    /// </summary>
    public static class UIWidgetSprites
    {
        private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static Sprite GetSliderKnob(UIThemePalette palette)
        {
            string key = "knob_" + palette.Name;
            if (TryGet(key, out Sprite s)) return s;

            if (palette.Name == "Descent")
            {
                s = CreateDiamondKnobSprite(96);
            }
            else
            {
                s = CreateBrassKnobSprite(96);
            }
            cache[key] = s;
            return s;
        }

        public static Sprite GetSliderTrack(UIThemePalette palette)
        {
            string key = "track_" + palette.Name;
            if (TryGet(key, out Sprite s)) return s;

            s = CreateSliderTrackSprite(256, 48, palette.Name == "MoM");
            cache[key] = s;
            return s;
        }

        public static Sprite GetSliderFill(UIThemePalette palette)
        {
            string key = "fill_" + palette.Name;
            if (TryGet(key, out Sprite s)) return s;

            s = CreateSliderFillSprite(64, 24, palette.Name == "Descent");
            cache[key] = s;
            return s;
        }

        public static Sprite GetParchmentPlaque(bool withRivets)
        {
            string key = withRivets ? "plaque_rivets" : "card_brackets";
            if (TryGet(key, out Sprite s)) return s;

            s = CreateParchmentSprite(256, 72, withRivets);
            cache[key] = s;
            return s;
        }

        public static Sprite GetToggleIndicator(UIThemePalette palette, bool isOn)
        {
            string key = "toggle_" + palette.Name + "_" + (isOn ? "on" : "off");
            if (TryGet(key, out Sprite s)) return s;

            s = palette.Name == "Descent"
                ? CreateCrystalToggleSprite(72, isOn)
                : CreateLampToggleSprite(72, isOn);
            cache[key] = s;
            return s;
        }

        private static bool TryGet(string key, out Sprite sprite)
        {
            return cache.TryGetValue(key, out sprite) && sprite != null;
        }

        private static Sprite CreateBrassKnobSprite(int size)
        {
            var tex = NewTex(size, size);
            float half = size * 0.5f;
            float outerR = half * 0.80f;
            float innerR = half * 0.62f;
            Color[] px = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) - half;
                    float dy = (y + 0.5f) - half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float shadowAlpha = Mathf.Clamp01(1f - Mathf.Max(0f, (r - outerR) / 7f)) * 0.45f;

                    if (r <= outerR + 0.5f)
                    {
                        float aa = Mathf.Clamp01(outerR + 0.5f - r);
                        float nx = dx / outerR;
                        float ny = dy / outerR;
                        float light = Mathf.Clamp01(0.55f + (-nx * 0.35f + ny * 0.45f));
                        Color baseBrass = new Color(0.56f, 0.44f, 0.22f, 1f);
                        Color hiBrass = new Color(0.95f, 0.84f, 0.56f, 1f);
                        Color rimDark = new Color(0.26f, 0.19f, 0.09f, 1f);
                        Color col = Color.Lerp(baseBrass, hiBrass, light);
                        if (r > innerR && r < innerR + 3.0f)
                        {
                            col = Color.Lerp(col, rimDark, 0.45f);
                        }
                        if (r > outerR - 2.5f)
                        {
                            col = Color.Lerp(col, rimDark, 0.6f);
                        }
                        col.a = aa;
                        px[y * size + x] = col;
                    }
                    else
                    {
                        px[y * size + x] = new Color(0f, 0f, 0f, shadowAlpha);
                    }
                }
            }

            return FinishSprite(tex, px, Vector4.zero);
        }

        private static Sprite CreateDiamondKnobSprite(int size)
        {
            var tex = NewTex(size, size);
            float half = size * 0.5f;
            float radius = half * 0.66f;
            Color[] px = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs((x + 0.5f) - half);
                    float dy = Mathf.Abs((y + 0.5f) - half);
                    float manhattan = (dx + dy) * 0.70710678f;
                    float dist = manhattan - radius * 0.70710678f;

                    if (dist <= 0.5f)
                    {
                        float aa = Mathf.Clamp01(0.5f - dist);
                        float core = Mathf.Clamp01(1f - manhattan / (radius * 0.65f));
                        Color outerFrame = new Color(0.24f, 0.31f, 0.38f, 1f);
                        Color molten = new Color(0.96f, 0.56f, 0.14f, 1f);
                        Color hotCore = new Color(1.00f, 0.90f, 0.58f, 1f);
                        Color col = dist > -4.5f
                            ? Color.Lerp(molten, outerFrame, 0.55f)
                            : Color.Lerp(molten, hotCore, core * core);
                        col.a = aa;
                        px[y * size + x] = col;
                    }
                    else
                    {
                        float glow = Mathf.Clamp01(1f - dist / 14f) * 0.55f;
                        px[y * size + x] = new Color(0.96f, 0.52f, 0.12f, glow);
                    }
                }
            }

            return FinishSprite(tex, px, Vector4.zero);
        }

        private static Sprite CreateSliderTrackSprite(int w, int h, bool withTicks)
        {
            var tex = NewTex(w, h);
            Color[] px = new Color[w * h];
            float cy = h * 0.5f;
            float grooveHalf = 5.5f;

            for (int y = 0; y < h; y++)
            {
                float dy = Mathf.Abs((y + 0.5f) - cy);
                for (int x = 0; x < w; x++)
                {
                    Color col = new Color(0f, 0f, 0f, 0f);
                    bool inX = x >= 8 && x <= w - 9;

                    if (inX && dy <= grooveHalf + 2.5f)
                    {
                        if (dy <= grooveHalf)
                        {
                            col = new Color(0.05f, 0.04f, 0.04f, 0.96f);
                        }
                        else
                        {
                            col = withTicks
                                ? new Color(0.52f, 0.41f, 0.22f, 0.85f)
                                : new Color(0.24f, 0.34f, 0.46f, 0.85f);
                        }
                    }

                    if (withTicks && x >= 16 && x <= w - 17 && y >= 4 && y <= 13)
                    {
                        int rel = (x - 16) % 14;
                        if (rel <= 1)
                        {
                            bool major = ((x - 16) % 56) <= 1;
                            if (major || y >= 7)
                            {
                                col = new Color(0.68f, 0.54f, 0.28f, 0.72f);
                            }
                        }
                    }

                    px[y * w + x] = col;
                }
            }

            return FinishSprite(tex, px, new Vector4(18, 0, 18, 0));
        }

        private static Sprite CreateSliderFillSprite(int w, int h, bool moltenGlow)
        {
            var tex = NewTex(w, h);
            Color[] px = new Color[w * h];
            float cy = h * 0.5f;

            for (int y = 0; y < h; y++)
            {
                float d = Mathf.Abs((y + 0.5f) - cy) / cy;
                for (int x = 0; x < w; x++)
                {
                    float core = Mathf.Clamp01(1f - d);
                    Color col = moltenGlow
                        ? Color.Lerp(new Color(0.88f, 0.40f, 0.08f, 0.95f), new Color(1.00f, 0.86f, 0.48f, 1f), core * core)
                        : Color.Lerp(new Color(0.62f, 0.47f, 0.20f, 0.95f), new Color(0.92f, 0.77f, 0.44f, 1f), core);
                    px[y * w + x] = col;
                }
            }

            return FinishSprite(tex, px, new Vector4(4, 4, 4, 4));
        }

        private static Sprite CreateParchmentSprite(int w, int h, bool withRivets)
        {
            var tex = NewTex(w, h);
            Color[] px = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                float v = y / (float)(h - 1);
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1);
                    float edgeDist = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
                    float vignette = Mathf.Clamp01(edgeDist / 16f);

                    Color paperCenter = new Color(0.94f, 0.89f, 0.77f, 1f);
                    Color paperEdge = new Color(0.82f, 0.74f, 0.58f, 1f);
                    Color brass = new Color(0.64f, 0.50f, 0.24f, 1f);
                    Color brassDark = new Color(0.32f, 0.24f, 0.11f, 1f);

                    Color col = Color.Lerp(paperEdge, paperCenter, Mathf.Sqrt(vignette) * (0.92f + 0.08f * v));

                    bool isBorder = edgeDist < 3;
                    bool isInnerRule = edgeDist >= 5 && edgeDist < 6;
                    bool inCornerBracket = !withRivets && ((x < 20 && y < 6) || (x < 6 && y < 20) ||
                        (x > w - 21 && y < 6) || (x > w - 7 && y < 20) ||
                        (x < 20 && y > h - 7) || (x < 6 && y > h - 21) ||
                        (x > w - 21 && y > h - 7) || (x > w - 7 && y > h - 21));

                    if (isBorder || inCornerBracket)
                    {
                        col = edgeDist < 1 ? brassDark : brass;
                    }
                    else if (isInnerRule)
                    {
                        col = Color.Lerp(col, brassDark, 0.45f);
                    }

                    if (withRivets)
                    {
                        float rx = Mathf.Min(Mathf.Abs(x - 11f), Mathf.Abs(x - (w - 12f)));
                        float ry = Mathf.Min(Mathf.Abs(y - 11f), Mathf.Abs(y - (h - 12f)));
                        float rr = Mathf.Sqrt(rx * rx + ry * ry);
                        if (rr < 3.4f)
                        {
                            col = rr < 1.8f ? new Color(0.92f, 0.80f, 0.48f, 1f) : brassDark;
                        }
                    }

                    px[y * w + x] = col;
                }
            }

            return FinishSprite(tex, px, new Vector4(24, 24, 24, 24));
        }

        private static Sprite CreateLampToggleSprite(int size, bool isOn)
        {
            var tex = NewTex(size, size);
            float half = size * 0.5f;
            float brassR = half * 0.72f;
            float bulbR = half * 0.46f;
            Color[] px = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) - half;
                    float dy = (y + 0.5f) - half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);

                    if (r <= bulbR)
                    {
                        float core = 1f - (r / bulbR);
                        px[y * size + x] = isOn
                            ? Color.Lerp(new Color(0.92f, 0.52f, 0.12f, 1f), new Color(1.00f, 0.94f, 0.70f, 1f), core)
                            : Color.Lerp(new Color(0.14f, 0.11f, 0.09f, 1f), new Color(0.28f, 0.22f, 0.16f, 1f), core);
                    }
                    else if (r <= brassR)
                    {
                        px[y * size + x] = new Color(0.55f, 0.43f, 0.21f, 1f);
                    }
                    else
                    {
                        float glow = isOn ? Mathf.Clamp01(1f - (r - brassR) / 10f) * 0.55f : 0f;
                        px[y * size + x] = new Color(0.96f, 0.62f, 0.18f, glow);
                    }
                }
            }

            return FinishSprite(tex, px, Vector4.zero);
        }

        private static Sprite CreateCrystalToggleSprite(int size, bool isOn)
        {
            var tex = NewTex(size, size);
            float half = size * 0.5f;
            float outerR = half * 0.68f;
            Color[] px = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs((x + 0.5f) - half);
                    float dy = Mathf.Abs((y + 0.5f) - half);
                    float d = Mathf.Max(dx * 0.866f + dy * 0.5f, dy);

                    if (d <= outerR)
                    {
                        float core = 1f - (d / outerR);
                        Color offCol = Color.Lerp(new Color(0.12f, 0.18f, 0.26f, 1f), new Color(0.22f, 0.30f, 0.40f, 1f), core);
                        Color onCol = Color.Lerp(new Color(0.14f, 0.62f, 0.96f, 1f), new Color(0.76f, 0.96f, 1.00f, 1f), core);
                        px[y * size + x] = d > outerR - 3f
                            ? new Color(0.22f, 0.30f, 0.38f, 1f)
                            : (isOn ? onCol : offCol);
                    }
                    else
                    {
                        float glow = isOn ? Mathf.Clamp01(1f - (d - outerR) / 10f) * 0.55f : 0f;
                        px[y * size + x] = new Color(0.25f, 0.78f, 1.00f, glow);
                    }
                }
            }

            return FinishSprite(tex, px, Vector4.zero);
        }

        private static Texture2D NewTex(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            return tex;
        }

        private static Sprite FinishSprite(Texture2D tex, Color[] px, Vector4 border)
        {
            tex.SetPixels(px);
            tex.Apply(false, true);
            return Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                1f,
                0,
                SpriteMeshType.FullRect,
                border);
        }
    }
}
