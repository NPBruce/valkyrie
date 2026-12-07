using UnityEngine;
using System.Collections;

// I couldn't work out unity scaling so I wrote my own.
// The screen is alway 30 'units' high.  At 4:3 it is 40 across, at 16:9 it is 53.33.
// I have not designed for 5:4 (37.5 units)
// 1 unit is enough for 'small' text with a border.  1.5 is medium text, 3 is big text
// Everything is floats so partial units are fine.

// This is a utily class to help with screen placement and scaling
public class UIScaler {

    public int widthPx;
    public int heightPx;
    // Everything is based around the screen being 30 units high
    public static float rowsOfUnits = 30;
    public static float textScale = 1f;
    public static bool highContrast = false;

    public static float GetScalePresetValue(string preset)
    {
        if (string.IsNullOrEmpty(preset)) return 1f;
        switch (preset.ToLowerInvariant())
        {
            case "compact": return 0.9f;
            case "large": return 1.15f;
            case "xl": return 1.3f;
            default: return 1f;
        }
    }

    public static string NextScalePreset(string current)
    {
        switch (string.IsNullOrEmpty(current) ? "default" : current.ToLowerInvariant())
        {
            case "default": return "large";
            case "large": return "xl";
            case "xl": return "compact";
            default: return "default";
        }
    }

    public static void ApplyPresetFromConfig(Game game)
    {
        if (game == null || game.config == null || game.config.data == null) return;
        textScale = GetScalePresetValue(game.config.data.Get("UserConfig", "uiscale"));
        highContrast = game.config.data.Get("UserConfig", "highcontrast") == "1";
    }

    // Initialise
    // We don't handle resizing after this
    public UIScaler(Canvas c)
    {
        // The canvas is positioned so that 0 is in the centre, so double
        // The units of the UI canvas are in pixels
        widthPx = Mathf.RoundToInt(c.transform.position.x * 2);
        heightPx = Mathf.RoundToInt(c.transform.position.y * 2);
        ApplyPresetFromConfig(Game.Get());
    }

    public void UpdateResolution(Canvas c)
    {
        widthPx = Mathf.RoundToInt(c.transform.position.x * 2);
        heightPx = Mathf.RoundToInt(c.transform.position.y * 2);
        ApplyPresetFromConfig(Game.Get());
    }

    // Number of pixels (canvas units) per scale unit
    public static float GetPixelsPerUnit()
    {
        Game game = Game.Get();
        return (float)game.uiScaler.heightPx / rowsOfUnits;
    }

    // Convert a scale unit vector to canvas units
    public static Vector2 Location(float x, float y)
    {
        return new Vector2(x * GetPixelsPerUnit(), y * GetPixelsPerUnit());
    }

    // Get the width of the screen in scale units
    public static float GetWidthUnits()
    {
        Game game = Game.Get();
        return (float)game.uiScaler.widthPx / GetPixelsPerUnit();
    }

    // Get the hieght of the screen in scale units (should always be 30)
    public static float GetHeightUnits()
    {
        Game game = Game.Get();
        return (float)game.uiScaler.heightPx / GetPixelsPerUnit();
    }

    // Get the right most position of the screen in scale units, with an offset
    public static float GetRight(float offset = 0)
    {
        return GetWidthUnits() + offset;
    }

    // Get the lowest position of the screen in scale units, with an offset
    public static float GetBottom(float offset = 0)
    {
        return GetHeightUnits() + offset;
    }

    // Get the vertical mid point of the screen in scale units, with an offset
    public static float GetVCenter(float offset = 0)
    {
        return (rowsOfUnits / 2) + offset;
    }

    // Get the horizontal mid point of the screen in scale units, with an offset
    public static float GetHCenter(float offset = 0)
    {
        return (GetWidthUnits() / 2) + offset;
    }

    // small (standard) font size
    public static int GetSmallerFont()
    {
        return Mathf.RoundToInt(GetPixelsPerUnit() * 0.7f * Mathf.Clamp(textScale, 0.8f, 1.5f));
    }
    
    // small (standard) font size
    public static int GetSmallFont()
    {
        return Mathf.RoundToInt(GetPixelsPerUnit() * 0.8f * Mathf.Clamp(textScale, 0.8f, 1.5f));
    }

    // medium font size
    public static int GetMediumFont()
    {
        return Mathf.RoundToInt(GetPixelsPerUnit() * 1.2f * Mathf.Clamp(textScale, 0.8f, 1.5f));
    }

    // large font size
    public static int GetLargeFont()
    {
        return Mathf.RoundToInt(GetPixelsPerUnit() * 2.3f * Mathf.Clamp(textScale, 0.8f, 1.5f));
    }
}
