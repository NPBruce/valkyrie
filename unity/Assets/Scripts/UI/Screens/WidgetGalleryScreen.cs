using Assets.Scripts.UI.Widgets;
using UnityEngine;

namespace Assets.Scripts.UI.Screens
{
    /// <summary>
    /// Baby-step visual showcase of the dual-theme UIWidgets library,
    /// mirroring the composition of the MoM &amp; Descent concept mocks.
    /// </summary>
    public class WidgetGalleryScreen
    {
        public WidgetGalleryScreen()
        {
            Destroyer.Dialog();
            UIThemeSprites.AddScreenBackdrop();

            float totalW = UIScaler.GetWidthUnits();
            float panelW = Mathf.Min(41.0f, totalW - 4.0f);
            float panelH = 22.4f;
            float panelX = (totalW - panelW) * 0.5f;
            float panelY = 2.4f;

            string title = UITheme.Current.Name == "Descent"
                ? "WIDGET LIBRARY — QUEST TOME"
                : "WIDGET LIBRARY — LEDGER";
            UIWidgets.Panel(panelX, panelY, panelW, panelH, title);

            float colGap = 2.0f;
            float innerPad = 2.6f;
            float colW = (panelW - innerPad * 2f - colGap) * 0.5f;
            float leftX = panelX + innerPad;
            float rightX = leftX + colW + colGap;
            float topY = panelY + 2.2f;

            // Left column: sliders & toggles
            UIWidgets.SectionHeader(leftX, topY, colW, 1.85f, "Audio & Switchboard");
            UIWidgets.Slider(leftX, topY + 2.4f, colW, "Ambient Sound", 0f, 1f, 0.72f, null);
            UIWidgets.Slider(leftX, topY + 5.7f, colW, "Narration", 0f, 1f, 0.86f, null);
            UIWidgets.Slider(leftX, topY + 9.0f, colW, "Effects", 0f, 1f, 0.48f, null);
            UIWidgets.Toggle(leftX, topY + 12.8f, colW, "Mythos Whispers", true, null);
            UIWidgets.Toggle(leftX, topY + 15.1f, colW, "Subtitles", false, null);

            // Right column: ledger cards, stepper & button variants
            UIWidgets.SectionHeader(rightX, topY, colW, 1.85f, "Scenario Ledger");
            UIWidgets.LedgerCard(rightX, topY + 2.4f, colW, 2.3f, "The Shattered Mansion", true, null);
            UIWidgets.LedgerCard(rightX, topY + 5.1f, colW, 2.3f, "Darkness over Innsmouth", false, null);
            UIWidgets.Stepper(rightX, topY + 8.1f, colW, 3.2f, "Difficulty", "Investigator", null, null);

            float halfBtn = (colW - 0.8f) * 0.5f;
            UIWidgets.Button(rightX, topY + 12.2f, halfBtn, 2.1f, "Active Tab", null, UIWidgetButtonStyle.ActiveTab);
            UIWidgets.Button(rightX + halfBtn + 0.8f, topY + 12.2f, halfBtn, 2.1f, "Secondary", null, UIWidgetButtonStyle.Secondary);
            UIWidgets.Button(rightX, topY + 14.9f, colW, 2.1f, "Primary Action", null, UIWidgetButtonStyle.Primary);

            // Footer action buttons straddling bottom frame
            float footerY = panelY + panelH - 1.15f;
            float center = panelX + panelW * 0.5f;
            UIWidgets.Button(center - 9.4f, footerY, 8.6f, 2.2f, "BACK", GameStateManager.MainMenu, UIWidgetButtonStyle.Destructive);
            UIWidgets.Button(center + 0.8f, footerY, 8.6f, 2.2f, "CONFIRM", GameStateManager.MainMenu, UIWidgetButtonStyle.Primary);
        }
    }
}
