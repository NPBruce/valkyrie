using UnityEngine;

namespace Assets.Scripts.UI
{
    /// <summary>
    /// Cached procedural 9-sliced sprites for rounded dark-glass panels, borders, and pills.
    /// </summary>
    public static class UIThemeSprites
    {
        private static Sprite roundedFillSprite;
        private static Sprite roundedBorderSprite;
        private static Sprite pillSprite;

        public static Sprite GetRoundedFillSprite()
        {
            if (roundedFillSprite == null)
            {
                roundedFillSprite = CreateRoundedSprite(32, 6f, 0f, 7f);
            }
            return roundedFillSprite;
        }

        public static Sprite GetRoundedBorderSprite()
        {
            if (roundedBorderSprite == null)
            {
                roundedBorderSprite = CreateRoundedSprite(32, 6f, 1.8f, 7f);
            }
            return roundedBorderSprite;
        }

        public static Sprite GetPillSprite()
        {
            if (pillSprite == null)
            {
                pillSprite = CreateRoundedSprite(32, 14f, 0f, 15f);
            }
            return pillSprite;
        }

        private static Sprite CreateRoundedSprite(int size, float radius, float borderThickness, float sliceInset)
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

                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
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
