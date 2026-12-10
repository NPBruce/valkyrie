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

        // Backdrop panel
        UIElement bg = new UIElement();
        bg.SetLocation(0.5f, 0.5f, UIScaler.GetWidthUnits() - 1f, UIScaler.GetHeightUnits() - 1f);
        bg.SetBGColor(new Color(0.025f, 0.032f, 0.05f, 0.99f));
        new UIElementBorder(bg, new Color(0.45f, 0.72f, 0.95f, 0.6f));

        // Header + Validation Summary
        UIElement header = new UIElement();
        header.SetLocation(2f, 1.5f, UIScaler.GetWidthUnits() - 12f, 2f);
        string summary = string.Format(
            "Scenario Node Graph  |  {0} events  |  {1} unreachable  |  {2} broken links",
            model.orderedNodes.Count,
            model.unreachableCount,
            model.brokenLinkCount);
        header.SetText(summary, model.brokenLinkCount > 0 || model.unreachableCount > 0 ? Color.yellow : Color.green);
        header.SetFont(game.gameType.GetHeaderFont());
        header.SetFontSize(UIScaler.GetMediumFont());
        header.SetBGColor(Color.clear);

        // Close button
        UIElement closeBtn = new UIElement();
        closeBtn.SetLocation(UIScaler.GetRight(-9f), 1.5f, 7f, 2f);
        closeBtn.SetText(CommonStringKeys.CLOSE, Color.red);
        closeBtn.SetFontSize(UIScaler.GetSmallFont());
        closeBtn.SetButton(Destroyer.Dialog);
        new UIElementBorder(closeBtn, Color.red);

        // Scrollable graph canvas
        UIElementScrollVertical scroll = new UIElementScrollVertical();
        scroll.SetLocation(1.5f, 3.8f, UIScaler.GetWidthUnits() - 3f, UIScaler.GetHeightUnits() - 4.8f);
        scroll.SetBGColor(new Color(0.02f, 0.025f, 0.04f, 0.95f));
        new UIElementBorder(scroll, new Color(1f, 1f, 1f, 0.22f));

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
            card.SetText(node.id + "\n-> " + targetsPreview);
            card.SetFontSize(UIScaler.GetSmallerFont());
            card.SetBGColor(new Color(0.06f, 0.08f, 0.11f, 0.95f));
            card.SetButton(delegate
            {
                Destroyer.Dialog();
                QuestEditorData.SelectComponent(capturedId);
            });
            new UIElementBorder(card, borderColor);
        }

        scroll.SetScrollSize(maxY + 1f);
    }
}
