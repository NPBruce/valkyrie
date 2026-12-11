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
    }
}
