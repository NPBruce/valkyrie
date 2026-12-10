using UnityEngine;

namespace Assets.Scripts.UI
{
    public enum UIThemeCornerStyle
    {
        Rounded,
        ArtDecoStepped,
        Chamfered,
    }

    /// <summary>
    /// Semantic tokens (colors + geometry) for a Valkyrie game skin (Neutral, MoM, or Descent).
    /// </summary>
    public sealed class UIThemePalette
    {
        public string Name { get; }
        public UIThemeCornerStyle CornerStyle { get; }
        public string SectionGlyph { get; }
        public Color BackdropEdge { get; }
        public Color BackdropCenter { get; }
        public Color Surface { get; }
        public Color Elevated { get; }
        public Color PrimaryInk { get; }
        public Color MutedInk { get; }
        public Color Accent { get; }
        public Color BorderDefault { get; }
        public Color BorderActive { get; }
        public Color PositiveBg { get; }
        public Color PositiveInk { get; }
        public Color DestructiveBg { get; }
        public Color DestructiveInk { get; }

        public UIThemePalette(
            string name,
            UIThemeCornerStyle cornerStyle,
            string sectionGlyph,
            Color backdropEdge,
            Color backdropCenter,
            Color surface,
            Color elevated,
            Color primaryInk,
            Color mutedInk,
            Color accent,
            Color borderDefault,
            Color borderActive,
            Color positiveBg,
            Color positiveInk,
            Color destructiveBg,
            Color destructiveInk)
        {
            Name = name;
            CornerStyle = cornerStyle;
            SectionGlyph = sectionGlyph;
            BackdropEdge = backdropEdge;
            BackdropCenter = backdropCenter;
            Surface = surface;
            Elevated = elevated;
            PrimaryInk = primaryInk;
            MutedInk = mutedInk;
            Accent = accent;
            BorderDefault = borderDefault;
            BorderActive = borderActive;
            PositiveBg = positiveBg;
            PositiveInk = positiveInk;
            DestructiveBg = destructiveBg;
            DestructiveInk = destructiveInk;
        }
    }

    /// <summary>
    /// Resolves the active UIThemePalette from the selected GameType while keeping layout grammar consistent.
    /// </summary>
    public static class UITheme
    {
        public static readonly UIThemePalette Neutral = new UIThemePalette(
            name: "Neutral",
            cornerStyle: UIThemeCornerStyle.Rounded,
            sectionGlyph: "",
            backdropEdge: new Color(0.020f, 0.025f, 0.040f, 1f),
            backdropCenter: new Color(0.075f, 0.088f, 0.130f, 1f),
            surface: new Color(0.055f, 0.067f, 0.098f, 0.94f),
            elevated: new Color(0.080f, 0.095f, 0.135f, 0.94f),
            primaryInk: new Color(0.93f, 0.89f, 0.80f),
            mutedInk: new Color(0.77f, 0.78f, 0.83f),
            accent: new Color(0.83f, 0.74f, 0.49f),
            borderDefault: new Color(0.65f, 0.69f, 0.77f, 0.42f),
            borderActive: new Color(0.45f, 0.72f, 0.95f, 0.85f),
            positiveBg: new Color(0.10f, 0.26f, 0.20f, 0.95f),
            positiveInk: new Color(0.50f, 0.88f, 0.66f),
            destructiveBg: new Color(0.22f, 0.08f, 0.10f, 0.95f),
            destructiveInk: new Color(0.95f, 0.46f, 0.44f));

        public static readonly UIThemePalette MoM = new UIThemePalette(
            name: "MoM",
            cornerStyle: UIThemeCornerStyle.ArtDecoStepped,
            sectionGlyph: "❖ ",
            backdropEdge: new Color(0.035f, 0.027f, 0.020f, 1f),
            backdropCenter: new Color(0.141f, 0.106f, 0.075f, 1f),
            surface: new Color(0.082f, 0.063f, 0.047f, 0.95f),
            elevated: new Color(0.118f, 0.090f, 0.071f, 0.95f),
            primaryInk: new Color(0.937f, 0.894f, 0.792f),
            mutedInk: new Color(0.788f, 0.741f, 0.651f),
            accent: new Color(0.831f, 0.682f, 0.376f),
            borderDefault: new Color(0.769f, 0.620f, 0.345f, 0.50f),
            borderActive: new Color(0.886f, 0.745f, 0.455f, 0.90f),
            positiveBg: new Color(0.118f, 0.231f, 0.173f, 0.95f),
            positiveInk: new Color(0.541f, 0.831f, 0.651f),
            destructiveBg: new Color(0.239f, 0.090f, 0.086f, 0.95f),
            destructiveInk: new Color(0.910f, 0.510f, 0.455f));

        public static readonly UIThemePalette Descent = new UIThemePalette(
            name: "Descent",
            cornerStyle: UIThemeCornerStyle.Chamfered,
            sectionGlyph: "◈ ",
            backdropEdge: new Color(0.020f, 0.043f, 0.078f, 1f),
            backdropCenter: new Color(0.063f, 0.157f, 0.271f, 1f),
            surface: new Color(0.047f, 0.102f, 0.169f, 0.95f),
            elevated: new Color(0.075f, 0.149f, 0.243f, 0.95f),
            primaryInk: new Color(0.929f, 0.949f, 0.969f),
            mutedInk: new Color(0.690f, 0.788f, 0.878f),
            accent: new Color(0.949f, 0.624f, 0.208f),
            borderDefault: new Color(0.220f, 0.545f, 0.808f, 0.52f),
            borderActive: new Color(0.949f, 0.624f, 0.208f, 0.90f),
            positiveBg: new Color(0.075f, 0.239f, 0.369f, 0.95f),
            positiveInk: new Color(0.400f, 0.831f, 1.000f),
            destructiveBg: new Color(0.239f, 0.086f, 0.102f, 0.95f),
            destructiveInk: new Color(0.961f, 0.482f, 0.431f));

        public static UIThemePalette Current
        {
            get
            {
                Game game = Game.Get();
                return ForGame(game != null ? game.gameType : null);
            }
        }

        public static UIThemePalette ForGame(GameType gameType)
        {
            if (gameType is MoMGameType) return MoM;
            if (gameType is D2EGameType) return Descent;
            return Neutral;
        }

        public static UIThemePalette ForTypeName(string typeName)
        {
            if (typeName == ValkyrieConstants.typeMom || typeName == "MoM") return MoM;
            if (typeName == ValkyrieConstants.typeDescent || typeName == "D2E") return Descent;
            return Neutral;
        }
    }
}
