using System.Collections.Generic;
using System.IO;
using Assets.Scripts.Content;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages per-scenario and global default fortune-teller table mat backgrounds on boardCanvas.
/// </summary>
public static class TableMatManager
{
    public const string PresetNone = "none";
    public const string PresetAstrology = "astrology";
    public const string PresetVelvet = "velvet";
    public const string PresetTarot = "tarot";
    public const string PresetMahogany = "mahogany";

    public static readonly string[] Presets =
    {
        PresetNone,
        PresetAstrology,
        PresetVelvet,
        PresetTarot,
        PresetMahogany
    };

    private static readonly Dictionary<string, Texture2D> CachedTextures = new Dictionary<string, Texture2D>();

    public static string NormalizePreset(string value)
    {
        if (string.IsNullOrEmpty(value)) return PresetNone;
        string lower = value.Trim().ToLowerInvariant();
        for (int i = 0; i < Presets.Length; i++)
        {
            if (Presets[i] == lower) return Presets[i];
        }
        return value.Trim();
    }

    public static string NextPreset(string current)
    {
        string norm = NormalizePreset(current).ToLowerInvariant();
        for (int i = 0; i < Presets.Length; i++)
        {
            if (Presets[i] == norm)
            {
                return Presets[(i + 1) % Presets.Length];
            }
        }
        return PresetAstrology;
    }

    public static string GetPresetDisplayName(string preset)
    {
        switch (NormalizePreset(preset).ToLowerInvariant())
        {
            case PresetAstrology: return "Astrology Cloth";
            case PresetVelvet: return "Crimson Velvet";
            case PresetTarot: return "Tarot Plum";
            case PresetMahogany: return "Aged Mahogany";
            case PresetNone: return "Void (None)";
            default: return preset;
        }
    }

    public static string ResolveActiveMat(string questTableMat, string globalDefaultMat)
    {
        if (!string.IsNullOrEmpty(questTableMat))
        {
            return NormalizePreset(questTableMat);
        }
        return NormalizePreset(globalDefaultMat);
    }

    public static void Apply(Quest quest)
    {
        Game game = Game.Get();
        if (game == null || game.boardCanvas == null || quest == null) return;

        Transform existing = game.boardCanvas.transform.Find("TableMat");
        if (existing != null) Object.Destroy(existing.gameObject);

        if (game.editMode)
        {
            ApplyEditorBlueprintGrid(game.boardCanvas);
            return;
        }

        string questMat = quest.qd != null && quest.qd.quest != null ? quest.qd.quest.tableMat : "";
        string globalMat = game.config != null && game.config.data != null
            ? game.config.data.Get("UserConfig", "tablemat")
            : "";

        string active = ResolveActiveMat(questMat, globalMat);
        if (string.IsNullOrEmpty(active) || active == PresetNone) return;

        Texture2D tex = LoadMatTexture(active, quest.questPath);
        if (tex == null) return;

        GameObject matObj = new GameObject("TableMat");
        matObj.tag = Game.BOARD;
        matObj.transform.SetParent(game.boardCanvas.transform, false);
        matObj.transform.SetAsFirstSibling();

        RawImage raw = matObj.AddComponent<RawImage>();
        raw.texture = tex;
        raw.raycastTarget = false;
        raw.color = Color.white;

        RectTransform rt = matObj.GetComponent<RectTransform>();
        rt.anchoredPosition = Vector2.zero;
        rt.localPosition = new Vector3(0f, 0f, 0.5f);
        rt.sizeDelta = new Vector2(240f, 240f);
        tex.wrapMode = TextureWrapMode.Repeat;
        raw.uvRect = IsBuiltInPreset(active) ? new Rect(0f, 0f, 6f, 6f) : new Rect(0f, 0f, 1f, 1f);
    }

    private static void ApplyEditorBlueprintGrid(Canvas boardCanvas)
    {
        Texture2D tex = Assets.Scripts.UI.UIThemeSprites.GetEditorGridTexture();
        if (tex == null) return;

        GameObject matObj = new GameObject("TableMat");
        matObj.tag = Game.BOARD;
        matObj.transform.SetParent(boardCanvas.transform, false);
        matObj.transform.SetAsFirstSibling();

        RawImage raw = matObj.AddComponent<RawImage>();
        raw.texture = tex;
        raw.raycastTarget = false;
        raw.color = Color.white;

        RectTransform rt = matObj.GetComponent<RectTransform>();
        rt.anchoredPosition = Vector2.zero;
        rt.localPosition = new Vector3(0f, 0f, 0.5f);
        rt.sizeDelta = new Vector2(240f, 240f);
        raw.uvRect = new Rect(0f, 0f, 60f, 60f);
    }

    public static bool IsBuiltInPreset(string mat)
    {
        string lower = NormalizePreset(mat).ToLowerInvariant();
        for (int i = 0; i < Presets.Length; i++)
        {
            if (Presets[i] == lower) return true;
        }
        return false;
    }

    public static Texture2D LoadMatTexture(string matSpec, string questPath)
    {
        string norm = NormalizePreset(matSpec);
        if (IsBuiltInPreset(norm))
        {
            return GetOrBuildPresetTexture(norm);
        }
        if (!string.IsNullOrEmpty(questPath))
        {
            string fullPath = Path.Combine(questPath, matSpec);
            if (File.Exists(fullPath))
            {
                return ContentData.FileToTexture(fullPath);
            }
        }
        return null;
    }

    public static Texture2D GetOrBuildPresetTexture(string preset, int size = 256)
    {
        string key = NormalizePreset(preset).ToLowerInvariant();
        if (key == PresetNone) return null;
        if (CachedTextures.TryGetValue(key, out Texture2D cached) && cached != null)
        {
            return cached;
        }
        Texture2D resourceTex = Resources.Load<Texture2D>("Sprites/TableMats/" + key);
        if (resourceTex != null)
        {
            resourceTex.wrapMode = TextureWrapMode.Repeat;
            CachedTextures[key] = resourceTex;
            return resourceTex;
        }
        Texture2D tex = BuildPresetTexture(key, size);
        if (tex != null)
        {
            CachedTextures[key] = tex;
        }
        return tex;
    }

    public static Texture2D BuildPresetTexture(string preset, int size = 256)
    {
        string key = NormalizePreset(preset).ToLowerInvariant();
        if (key == PresetNone) return null;

        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];

        Color centerColor;
        Color edgeColor;
        if (key == PresetVelvet)
        {
            centerColor = new Color(0.18f, 0.035f, 0.06f, 1f);
            edgeColor = new Color(0.06f, 0.01f, 0.02f, 1f);
        }
        else if (key == PresetTarot)
        {
            centerColor = new Color(0.11f, 0.055f, 0.14f, 1f);
            edgeColor = new Color(0.04f, 0.02f, 0.06f, 1f);
        }
        else if (key == PresetMahogany)
        {
            centerColor = new Color(0.14f, 0.07f, 0.035f, 1f);
            edgeColor = new Color(0.05f, 0.022f, 0.01f, 1f);
        }
        else // PresetAstrology
        {
            centerColor = new Color(0.05f, 0.06f, 0.14f, 1f);
            edgeColor = new Color(0.015f, 0.02f, 0.055f, 1f);
        }

        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size;
                float v = y / (float)size;
                float dx = (x - half) / half;
                float dy = (y - half) / half;
                float dist = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                float vignette = dist * dist * (3f - 2f * dist);

                float noise;
                if (key == PresetMahogany)
                {
                    float streak = Mathf.PerlinNoise(u * 4f + 1.3f, v * 48f + 2.7f);
                    float fine = Mathf.PerlinNoise(u * 12f + 5.1f, v * 96f + 0.4f);
                    noise = (streak * 0.7f + fine * 0.3f - 0.5f) * 0.065f;
                }
                else
                {
                    float cloth = Mathf.PerlinNoise(u * 36f + 3.1f, v * 36f + 7.4f);
                    float sheen = Mathf.PerlinNoise(u * 6f + 11.2f, v * 6f + 4.8f);
                    noise = (cloth - 0.5f) * 0.035f + (sheen - 0.5f) * 0.045f;
                }

                Color baseCol = Color.Lerp(centerColor, edgeColor, vignette);
                pixels[y * size + x] = Adjust(baseCol, noise);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private static Color Adjust(Color c, float delta)
    {
        return new Color(Mathf.Clamp01(c.r + delta), Mathf.Clamp01(c.g + delta), Mathf.Clamp01(c.b + delta), c.a);
    }
}
