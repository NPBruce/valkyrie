using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.UI;

/// <summary>Toggleable corner minimap showing revealed tiles and tokens.</summary>
public static class BoardMinimap
{
    public static bool IsOpen { get; private set; }
    private static GameObject minimapRoot;

    public static void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    public static void Close()
    {
        if (minimapRoot != null)
        {
            Object.Destroy(minimapRoot);
            minimapRoot = null;
        }
        IsOpen = false;
    }

    public static void Open()
    {
        Close();
        Game game = Game.Get();
        if (game == null || game.CurrentQuest == null || game.CurrentQuest.boardItems == null)
        {
            return;
        }

        List<Quest.Tile> tiles = new List<Quest.Tile>();
        List<Quest.Token> tokens = new List<Quest.Token>();
        foreach (Quest.BoardComponent bc in game.CurrentQuest.boardItems.Values)
        {
            if (bc is Quest.Tile qt) tiles.Add(qt);
            else if (bc is Quest.Token tok) tokens.Add(tok);
        }
        if (tiles.Count == 0) return;

        minimapRoot = new GameObject("BoardMinimap");
        minimapRoot.transform.SetParent(game.uICanvas.transform, false);

        Rect worldBounds = ComputeWorldBounds(tiles);
        float panelW = 10f;
        float panelH = 8f;
        float panelX = UIScaler.GetRight(-panelW - 0.5f);
        float panelY = 2.5f;

        UIElement bg = new UIElement(Game.UIPHASE, minimapRoot.transform);
        bg.SetLocation(panelX, panelY, panelW, panelH);
        bg.SetBGColor(new Color(0.05f, 0.05f, 0.08f, 0.88f));
        new UIElementBorder(bg, Color.gray);

        Rect miniRect = new Rect(panelX + 0.5f, panelY + 0.5f, panelW - 1f, panelH - 1f);
        foreach (Quest.Tile t in tiles)
        {
            Vector2 pos = WorldToMinimap(t.qTile.location, worldBounds, miniRect);
            float w = (7f / worldBounds.width) * miniRect.width;
            float h = (7f / worldBounds.height) * miniRect.height;
            UIElement tileBox = new UIElement(Game.UIPHASE, minimapRoot.transform);
            tileBox.SetLocation(pos.x, pos.y, Mathf.Max(0.4f, w), Mathf.Max(0.4f, h));
            tileBox.SetBGColor(new Color(0.25f, 0.35f, 0.45f, 0.85f));
            Vector2 center = t.qTile.location + new Vector2(3.5f, -3.5f);
            tileBox.SetButton(delegate { CameraController.SetCamera(center); });
            new UIElementBorder(tileBox, Color.white);
        }

        foreach (Quest.Token tok in tokens)
        {
            Vector2 pos = WorldToMinimap(tok.qToken.location, worldBounds, miniRect);
            UIElement dot = new UIElement(Game.UIPHASE, minimapRoot.transform);
            dot.SetLocation(pos.x - 0.15f, pos.y - 0.15f, 0.3f, 0.3f);
            dot.SetBGColor(tok.qToken.tokenName.Contains("Investigator") ? Color.cyan : Color.yellow);
        }

        IsOpen = true;
    }

    /// <summary>Computes the world-space bounding rectangle enclosing all placed tiles.</summary>
    public static Rect ComputeWorldBounds(IEnumerable<Quest.Tile> tiles)
    {
        float minX = float.MaxValue, maxX = float.MinValue;
        float minY = float.MaxValue, maxY = float.MinValue;
        bool any = false;
        foreach (Quest.Tile t in tiles)
        {
            any = true;
            float tx = t.qTile.location.x;
            float ty = t.qTile.location.y;
            if (tx < minX) minX = tx;
            if (tx + 7f > maxX) maxX = tx + 7f;
            if (ty - 7f < minY) minY = ty - 7f;
            if (ty > maxY) maxY = ty;
        }
        if (!any) return new Rect(0, 0, 7, 7);
        return new Rect(minX, minY, Mathf.Max(7f, maxX - minX), Mathf.Max(7f, maxY - minY));
    }

    /// <summary>Maps a world-space coordinate (Y-up) into minimap UI units (Y-down).</summary>
    public static Vector2 WorldToMinimap(Vector2 worldPos, Rect worldBounds, Rect miniRect)
    {
        float nx = (worldPos.x - worldBounds.xMin) / worldBounds.width;
        float ny = (worldBounds.yMax - worldPos.y) / worldBounds.height;
        return new Vector2(miniRect.x + nx * miniRect.width, miniRect.y + ny * miniRect.height);
    }
}
