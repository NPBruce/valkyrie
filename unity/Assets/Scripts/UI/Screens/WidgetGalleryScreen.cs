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
            float panelH = 23.8f;
            float panelX = (totalW - panelW) * 0.5f;
            float panelY = 1.9f;

            string title = UITheme.Current.Name == "Descent"
                ? "WIDGET LIBRARY — QUEST TOME"
                : "WIDGET LIBRARY — LEDGER";
            UIWidgets.Panel(panelX, panelY, panelW, panelH, title);

            var grid = new UIWidgetGrid(panelX, panelY, panelW, panelH, columns: 2, rowGap: 0.50f);
            float footerY = grid.CenterContentAndFooter(contentHeight: 16.5f, footerHeight: 2.2f, footerGap: 1.4f);

            // Left column: sliders & toggles
            UIWidgetCell lh = grid.NextCell(0, 1.85f);
            UIWidgets.SectionHeader(lh.X, lh.Y, lh.W, lh.H, "Audio / Switchboard");
            UIWidgetCell s1 = grid.NextCell(0, 3.25f);
            UIWidgets.Slider(s1.X, s1.Y, s1.W, "Ambient Sound", 0f, 1f, 0.72f, null);
            UIWidgetCell s2 = grid.NextCell(0, 3.25f);
            UIWidgets.Slider(s2.X, s2.Y, s2.W, "Narration", 0f, 1f, 0.86f, null);
            UIWidgetCell s3 = grid.NextCell(0, 3.25f, customGap: 0.7f);
            UIWidgets.Slider(s3.X, s3.Y, s3.W, "Effects", 0f, 1f, 0.48f, null);
            UIWidgetCell t1 = grid.NextCell(0, 1.9f, customGap: 0.5f);
            UIWidgets.Toggle(t1.X, t1.Y, t1.W, "Mythos Whispers", true, null);
            UIWidgetCell t2 = grid.NextCell(0, 1.9f, customGap: 0f);
            UIWidgets.Toggle(t2.X, t2.Y, t2.W, "Subtitles", false, null);

            // Right column: ledger cards, stepper & button variants
            UIWidgetCell rh = grid.NextCell(1, 1.85f);
            UIWidgets.SectionHeader(rh.X, rh.Y, rh.W, rh.H, "Scenario Ledger");
            UIWidgetCell lc1 = grid.NextCell(1, 2.3f);
            UIWidgets.LedgerCard(lc1.X, lc1.Y, lc1.W, lc1.H, "The Shattered Mansion", true, null);
            UIWidgetCell lc2 = grid.NextCell(1, 2.3f);
            UIWidgets.LedgerCard(lc2.X, lc2.Y, lc2.W, lc2.H, "Darkness over Innsmouth", false, null);
            UIWidgetCell st = grid.NextCell(1, 3.25f, customGap: 0.65f);
            UIWidgets.Stepper(st.X, st.Y, st.W, st.H, "Difficulty", "Investigator", null, null);

            UIWidgetCell btnRow = grid.NextCell(1, 2.1f);
            float halfBtn = (btnRow.W - 0.8f) * 0.5f;
            UIWidgets.Button(btnRow.X, btnRow.Y, halfBtn, btnRow.H, "Active Tab", null, UIWidgetButtonStyle.ActiveTab);
            UIWidgets.Button(btnRow.X + halfBtn + 0.8f, btnRow.Y, halfBtn, btnRow.H, "Secondary", null, UIWidgetButtonStyle.Secondary);
            UIWidgetCell pBtn = grid.NextCell(1, 2.1f, customGap: 0f);
            UIWidgets.Button(pBtn.X, pBtn.Y, pBtn.W, pBtn.H, "Primary Action", null, UIWidgetButtonStyle.Primary);

            // Footer action buttons centered inside bottom frame
            float center = panelX + panelW * 0.5f;
            UIWidgets.Button(center - 9.4f, footerY, 8.6f, 2.2f, "BACK", GameStateManager.MainMenu, UIWidgetButtonStyle.Destructive);
            UIWidgets.Button(center + 0.8f, footerY, 8.6f, 2.2f, "CONFIRM", GameStateManager.MainMenu, UIWidgetButtonStyle.Primary);
        }
    }
}
