using NUnit.Framework;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace Valkyrie.UnitTests
{
    /// <summary>
    /// EditMode unit tests for UIWidgetSprites and UIWidgets data/sprite helpers.
    /// </summary>
    [TestFixture]
    public class UIWidgetsTests
    {
        [TestCase("MoM")]
        [TestCase("Descent")]
        [TestCase("Neutral")]
        public void UIWidgetSprites_AllWidgetSpritesCreatedAndCached(string themeName)
        {
            UIThemePalette palette = themeName == "MoM"
                ? UITheme.MoM
                : (themeName == "Descent" ? UITheme.Descent : UITheme.Neutral);

            Sprite knob = UIWidgetSprites.GetSliderKnob(palette);
            Sprite track = UIWidgetSprites.GetSliderTrack(palette);
            Sprite fill = UIWidgetSprites.GetSliderFill(palette);
            Sprite toggleOn = UIWidgetSprites.GetToggleIndicator(palette, true);
            Sprite toggleOff = UIWidgetSprites.GetToggleIndicator(palette, false);

            Assert.IsNotNull(knob);
            Assert.IsNotNull(track);
            Assert.IsNotNull(fill);
            Assert.IsNotNull(toggleOn);
            Assert.IsNotNull(toggleOff);
            Assert.AreNotSame(toggleOn, toggleOff);

            // Second lookup returns cached instance
            Assert.AreSame(knob, UIWidgetSprites.GetSliderKnob(palette));
            Assert.AreSame(track, UIWidgetSprites.GetSliderTrack(palette));
            Assert.AreSame(fill, UIWidgetSprites.GetSliderFill(palette));
        }

        [Test]
        public void UIWidgetSprites_ParchmentPlaquesCreatedAndCached()
        {
            Sprite withRivets = UIWidgetSprites.GetParchmentPlaque(true);
            Sprite withBrackets = UIWidgetSprites.GetParchmentPlaque(false);

            Assert.IsNotNull(withRivets);
            Assert.IsNotNull(withBrackets);
            Assert.AreNotSame(withRivets, withBrackets);
            Assert.AreSame(withRivets, UIWidgetSprites.GetParchmentPlaque(true));
            Assert.AreSame(withBrackets, UIWidgetSprites.GetParchmentPlaque(false));
        }

        [Test]
        public void UIWidgetToggle_SetStateUpdatesStateAndIndicatorSprite()
        {
            var go = new GameObject("ToggleIndicatorTest");
            try
            {
                Image img = go.AddComponent<Image>();
                var toggle = new UIWidgetToggle(null, img, false);
                Assert.IsFalse(toggle.IsOn);

                toggle.SetState(true);
                Assert.IsTrue(toggle.IsOn);
                Assert.IsNotNull(img.sprite);

                Sprite onSprite = img.sprite;
                toggle.SetState(false);
                Assert.IsFalse(toggle.IsOn);
                Assert.AreNotSame(onSprite, img.sprite);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void UIWidgetGrid_ComputesCenteredColumnsAndCells()
        {
            var grid = new UIWidgetGrid(
                panelX: 4f,
                panelY: 2f,
                panelW: 41f,
                panelH: 23.8f,
                columns: 2,
                padX: 2.6f,
                frameTop: 1.65f,
                frameBottom: 1.55f,
                columnGap: 2.0f,
                rowGap: 0.65f);

            Assert.AreEqual(2, grid.Columns);
            Assert.AreEqual(6.6f, grid.ColumnX(0), 0.01f);
            Assert.AreEqual(16.9f, grid.ColumnWidth, 0.01f);
            Assert.AreEqual(35.8f, grid.SpanWidth(2), 0.01f);

            float footerY = grid.CenterContentAndFooter(contentHeight: 15.85f, footerHeight: 2.2f, footerGap: 1.35f);
            float startY = grid.CurrentY(0);
            float topMargin = startY - grid.InnerY;
            float bottomMargin = (grid.InnerY + grid.InnerHeight) - (footerY + 2.2f);
            Assert.AreEqual(topMargin, bottomMargin, 0.01f);

            UIWidgetCell c0 = grid.NextCell(0, 1.85f);
            UIWidgetCell c1 = grid.NextCell(1, 1.85f);
            Assert.AreEqual(c0.Y, c1.Y, 0.01f);
            Assert.AreEqual(startY + 2.50f, grid.CurrentY(0), 0.01f);

            UIWidgetCell spanCell = grid.NextCell(0, 2.0f, colSpan: 2, customGap: 0.5f);
            Assert.AreEqual(grid.SpanWidth(2), spanCell.W, 0.01f);
            Assert.AreEqual(grid.CurrentY(0), grid.CurrentY(1), 0.01f);
        }
    }
}
