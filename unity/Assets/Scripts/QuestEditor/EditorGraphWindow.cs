using System.Collections.Generic;
using Assets.Scripts.Content;
using Assets.Scripts.UI;
using UnityEngine;

/// <summary>
/// Modal Quest Editor overlay displaying the scenario event flow graph and validation status.
/// </summary>
public class EditorGraphWindow
{
    public EditorGraphWindow()
    {
        Destroyer.Dialog();

        Game game = Game.Get();
        if (game == null || game.CurrentQuest == null || game.CurrentQuest.qd == null) return;

        ScenarioGraphModel model = ScenarioGraphModel.Build(game.CurrentQuest.qd);

        UIThemePalette theme = UITheme.Current;

        // Backdrop panel
        Assets.Scripts.UI.Widgets.UIWidgets.Panel(0.8f, 1.0f, UIScaler.GetWidthUnits() - 1.6f, UIScaler.GetHeightUnits() - 2.0f, "Scenario Node Graph");

        // Validation Summary
        UIElement header = new UIElement();
        header.SetLocation(2.8f, 2.5f, UIScaler.GetWidthUnits() - 13f, 1.8f);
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

        // Close button
        Assets.Scripts.UI.Widgets.UIWidgets.Button(
            UIScaler.GetRight(-10.4f),
            2.4f,
            7.6f,
            1.9f,
            CommonStringKeys.CLOSE.Translate(),
            Destroyer.Dialog,
            Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Destructive);

        // Scrollable graph canvas
        UIElementScrollVertical scroll = new UIElementScrollVertical();
        scroll.SetLocation(2.4f, 4.7f, UIScaler.GetWidthUnits() - 4.8f, UIScaler.GetHeightUnits() - 6.9f);
        scroll.SetBGColor(theme.Surface);
        new UIElementBorder(scroll, theme.BorderDefault);

        float colW = 9.8f;
        float nodeW = 9.0f;
        float nodeH = 3.2f;
        float rowH = 3.8f;
        float maxY = 4f;

        foreach (ScenarioGraphModel.Node node in model.orderedNodes)
        {
            int col = node.depth >= 0 ? node.depth : model.maxDepth + 1;
            float x = 0.6f + col * colW;
            float y = 0.6f + node.row * rowH;
            if (y + rowH > maxY) maxY = y + rowH;

            Color borderColor = Color.green;
            if (node.health == ScenarioGraphModel.NodeHealth.DeadEnd) borderColor = new Color(0.95f, 0.72f, 0.2f);
            else if (node.health == ScenarioGraphModel.NodeHealth.Warning) borderColor = new Color(1f, 0.45f, 0.15f);
            else if (node.health == ScenarioGraphModel.NodeHealth.Unreachable) borderColor = Color.red;

            string targetsPreview = node.targets.Count > 0 ? string.Join(", ", node.targets.ToArray()) : "(end)";
            if (targetsPreview.Length > 28) targetsPreview = targetsPreview.Substring(0, 25) + "...";

            string capturedId = node.id;
            UIElement card = new UIElement(scroll.GetScrollTransform());
            card.SetLocation(x, y, nodeW, nodeH);
            card.SetText(node.id + "\n-> " + targetsPreview, theme.PrimaryInk);
            card.SetFontSize(UIScaler.GetSmallerFont());
            card.SetBGColor(theme.Elevated);
            card.SetButton(delegate
            {
                Destroyer.Dialog();
                QuestEditorData.SelectComponent(capturedId);
            });
            var cardTxt = card.GetRectTransform().GetComponentInChildren<UnityEngine.UI.Text>();
            if (cardTxt != null)
            {
                cardTxt.verticalOverflow = VerticalWrapMode.Truncate;
                cardTxt.resizeTextForBestFit = true;
                cardTxt.resizeTextMinSize = 8;
                cardTxt.resizeTextMaxSize = UIScaler.GetSmallerFont();
            }
            new UIElementBorder(card, borderColor);
        }

        scroll.SetScrollSize(maxY + 1f);
    }
}
