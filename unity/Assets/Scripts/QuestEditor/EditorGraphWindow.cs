using System.Collections.Generic;
using Assets.Scripts.Content;
using Assets.Scripts.UI;
using UnityEngine;

/// <summary>
/// Modal Quest Editor overlay displaying the scenario event flow graph and validation status.
/// </summary>
public class EditorGraphWindow
{
    private string selectedNodeId;

    public EditorGraphWindow(string initialSelected = null)
    {
        Destroyer.Dialog();

        Game game = Game.Get();
        if (game == null || game.CurrentQuest == null || game.CurrentQuest.qd == null) return;

        selectedNodeId = initialSelected;
        ScenarioGraphModel model = ScenarioGraphModel.Build(game.CurrentQuest.qd);

        UIThemePalette theme = UITheme.Current;

        // Backdrop panel
        Assets.Scripts.UI.Widgets.UIWidgets.Panel(0.8f, 1.0f, UIScaler.GetWidthUnits() - 1.6f, UIScaler.GetHeightUnits() - 2.0f, "Scenario Node Graph");

        // Validation Summary
        UIElement header = new UIElement();
        header.SetLocation(2.8f, 2.35f, UIScaler.GetWidthUnits() - 13f, 1.3f);
        string summary = string.Format(
            "{0} events   |   {1} unreachable   |   {2} broken links",
            model.orderedNodes.Count,
            model.unreachableCount,
            model.brokenLinkCount);
        header.SetText(summary, model.brokenLinkCount > 0 || model.unreachableCount > 0 ? theme.Accent : theme.PositiveInk);
        header.SetTextAlignment(TextAnchor.MiddleLeft);
        header.SetFont(game.gameType.GetHeaderFont());
        header.SetFontSize(UIScaler.GetSmallFont());
        header.SetBGColor(Color.clear);

        // Legend Strip
        UIElement legend = new UIElement();
        legend.SetLocation(2.8f, 3.6f, UIScaler.GetWidthUnits() - 28f, 1.0f);
        legend.SetText("Green: Connected   |   Blue: Leaf / End   |   Amber: Warning   |   Red: Unreachable   (Click node to select, click again to inspect)", theme.MutedInk);
        legend.SetTextAlignment(TextAnchor.MiddleLeft);
        legend.SetFontSize(UIScaler.GetSmallerFont());
        legend.SetBGColor(Color.clear);

        // Interactive Graph Action Buttons
        Assets.Scripts.UI.Widgets.UIWidgets.Button(
            UIScaler.GetRight(-24.8f),
            2.4f,
            6.8f,
            1.9f,
            "+ New Event",
            delegate
            {
                string baseName = "EventGraphNew";
                int n = 1;
                while (game.CurrentQuest.qd.components.ContainsKey(baseName + n)) n++;
                string newId = baseName + n;
                game.CurrentQuest.qd.components[newId] = new QuestData.Event(newId);
                new EditorGraphWindow(newId);
            },
            Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

        Assets.Scripts.UI.Widgets.UIWidgets.Button(
            UIScaler.GetRight(-17.6f),
            2.4f,
            6.8f,
            1.9f,
            "Inspect",
            delegate
            {
                if (!string.IsNullOrEmpty(selectedNodeId))
                {
                    Destroyer.Dialog();
                    QuestEditorData.SelectComponent(selectedNodeId);
                }
            },
            Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Primary);

        // Close button
        Assets.Scripts.UI.Widgets.UIWidgets.Button(
            UIScaler.GetRight(-10.4f),
            2.4f,
            7.6f,
            1.9f,
            CommonStringKeys.CLOSE.Translate(),
            Destroyer.Dialog,
            Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Destructive);

        // Scrollable graph canvas (supports both vertical and horizontal scrolling)
        UIElementScrollVertical scroll = new UIElementScrollVertical();
        scroll.SetLocation(2.4f, 4.9f, UIScaler.GetWidthUnits() - 4.8f, UIScaler.GetHeightUnits() - 7.1f);
        scroll.SetBGColor(theme.Surface);
        new UIElementBorder(scroll, theme.BorderDefault);

        float colW = 9.2f;
        float nodeW = 8.3f;
        float nodeH = 3.2f;
        float rowH = 3.9f;
        float maxX = 10f;
        float maxY = 4f;

        var nodeRects = new Dictionary<string, Rect>();
        foreach (ScenarioGraphModel.Node node in model.orderedNodes)
        {
            int col = node.depth >= 0 ? node.depth : model.maxDepth + 1;
            float x = 0.5f + col * colW;
            float y = 0.6f + node.row * rowH;
            nodeRects[node.id] = new Rect(x, y, nodeW, nodeH);
            if (x + nodeW + 1f > maxX) maxX = x + nodeW + 1f;
            if (y + rowH > maxY) maxY = y + rowH;
        }

        // Draw orthogonal connector lines + arrowheads behind node cards
        foreach (ScenarioGraphModel.Node node in model.orderedNodes)
        {
            if (!nodeRects.TryGetValue(node.id, out Rect src)) continue;
            Color edgeColor = new Color(theme.Accent.r, theme.Accent.g, theme.Accent.b, 0.55f);
            if (node.health == ScenarioGraphModel.NodeHealth.Unreachable)
                edgeColor = new Color(theme.DestructiveInk.r, theme.DestructiveInk.g, theme.DestructiveInk.b, 0.45f);

            float sx = src.xMax;
            float sy = src.y + src.height * 0.5f;

            foreach (string targetId in node.targets)
            {
                if (!nodeRects.TryGetValue(targetId, out Rect dst)) continue;
                float dx = dst.xMin;
                float dy = dst.y + dst.height * 0.5f;

                if (dx > sx + 0.2f)
                {
                    float midX = sx + (dx - sx) * 0.5f;
                    DrawLineSegment(scroll.GetScrollTransform(), sx, sy, midX, sy, edgeColor);
                    DrawLineSegment(scroll.GetScrollTransform(), midX, sy, midX, dy, edgeColor);
                    DrawLineSegment(scroll.GetScrollTransform(), midX, dy, dx - 0.15f, dy, edgeColor);
                    DrawArrowHead(scroll.GetScrollTransform(), dx - 0.55f, dy - 0.45f, edgeColor);
                }
                else
                {
                    // Back-edge or same-column link: angled line from bottom/side
                    DrawAngledLine(scroll.GetScrollTransform(), sx - src.width * 0.5f, src.yMax, dst.xMin + dst.width * 0.5f, dst.yMin, new Color(theme.MutedInk.r, theme.MutedInk.g, theme.MutedInk.b, 0.35f));
                }
            }
        }

        foreach (ScenarioGraphModel.Node node in model.orderedNodes)
        {
            Rect rect = nodeRects[node.id];
            float x = rect.x;
            float y = rect.y;

            Color borderColor = theme.PositiveInk;
            if (node.health == ScenarioGraphModel.NodeHealth.DeadEnd) borderColor = new Color(0.45f, 0.72f, 0.98f);
            else if (node.health == ScenarioGraphModel.NodeHealth.Warning) borderColor = new Color(0.98f, 0.68f, 0.18f);
            else if (node.health == ScenarioGraphModel.NodeHealth.Unreachable) borderColor = theme.DestructiveInk;
            if (node.id == selectedNodeId) borderColor = theme.Accent;

            string labelId = node.id.Length > 20 ? node.id.Substring(0, 17) + "..." : node.id;
            string targetsPreview = node.targets.Count > 0 ? string.Join(", ", node.targets.ToArray()) : "(end)";
            if (targetsPreview.Length > 22) targetsPreview = targetsPreview.Substring(0, 19) + "...";

            string capturedId = node.id;
            UIElement card = new UIElement(scroll.GetScrollTransform());
            card.SetLocation(x, y, nodeW, nodeH);
            card.SetText(labelId + "\n-> " + targetsPreview, theme.PrimaryInk);
            card.SetFontSize(UIScaler.GetSmallerFont());
            card.SetBGColor(node.id == selectedNodeId ? theme.Surface : theme.Elevated);
            card.GetTransform().gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            card.SetButton(delegate
            {
                if (selectedNodeId == capturedId)
                {
                    Destroyer.Dialog();
                    QuestEditorData.SelectComponent(capturedId);
                }
                else
                {
                    new EditorGraphWindow(capturedId);
                }
            });
            var cardTxt = card.GetRectTransform().GetComponentInChildren<UnityEngine.UI.Text>();
            if (cardTxt != null)
            {
                cardTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
                cardTxt.verticalOverflow = VerticalWrapMode.Truncate;
                cardTxt.resizeTextForBestFit = true;
                cardTxt.resizeTextMinSize = 8;
                cardTxt.resizeTextMaxSize = UIScaler.GetSmallerFont();
            }
            new UIElementBorder(card, borderColor);
        }

        scroll.SetScrollSize(maxY + 1f);
        scroll.SetHorizontalScroll(maxX + 1f);
        Canvas.ForceUpdateCanvases();
        var mask = scroll.GetScrollTransform().GetComponentInParent<UnityEngine.UI.RectMask2D>();
        if (mask != null) mask.PerformClipping();
    }

    private static void DrawLineSegment(Transform parent, float x1, float y1, float x2, float y2, Color color)
    {
        float minX = Mathf.Min(x1, x2);
        float minY = Mathf.Min(y1, y2);
        float w = Mathf.Max(0.12f, Mathf.Abs(x2 - x1));
        float h = Mathf.Max(0.12f, Mathf.Abs(y2 - y1));
        UIElement seg = new UIElement(parent);
        seg.SetLocation(minX - 0.06f, minY - 0.06f, w, h);
        seg.SetBGColor(color);
        seg.GetTransform().SetAsFirstSibling();
    }

    private static void DrawArrowHead(Transform parent, float x, float y, Color color)
    {
        UIElement arrow = new UIElement(parent);
        arrow.SetLocation(x, y, 0.7f, 0.9f);
        arrow.SetText("▶", color);
        arrow.SetFontSize(UIScaler.GetSmallerFont());
        arrow.SetBGColor(Color.clear);
        arrow.GetTransform().SetAsFirstSibling();
    }

    private static void DrawAngledLine(Transform parent, float x1, float y1, float x2, float y2, Color color)
    {
        float ppu = UIScaler.GetPixelsPerUnit();
        Vector2 p1 = new Vector2(x1 * ppu, -y1 * ppu);
        Vector2 p2 = new Vector2(x2 * ppu, -y2 * ppu);
        Vector2 diff = p2 - p1;
        float len = diff.magnitude;
        if (len < 1f) return;

        GameObject go = new GameObject("GraphEdge");
        go.transform.SetParent(parent, false);
        go.transform.SetAsFirstSibling();
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchoredPosition = p1;
        rt.sizeDelta = new Vector2(len, 0.1f * ppu);
        rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg);

        var img = go.AddComponent<UnityEngine.UI.Image>();
        img.color = color;
        img.raycastTarget = false;
    }
}
