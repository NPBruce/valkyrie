using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Assets.Scripts.UI.Widgets
{
    public enum UIWidgetButtonStyle
    {
        Primary,
        Secondary,
        Destructive,
        ActiveTab,
    }

    public sealed class UIWidgetSlider
    {
        public UIElement Label { get; }
        public UnityEngine.UI.Slider Slider { get; }
        public GameObject Root { get; }

        public UIWidgetSlider(UIElement label, UnityEngine.UI.Slider slider, GameObject root)
        {
            Label = label;
            Slider = slider;
            Root = root;
        }
    }

    public sealed class UIWidgetToggle
    {
        public UIElement Row { get; }
        public UnityEngine.UI.Image Indicator { get; }
        public bool IsOn { get; private set; }

        public UIWidgetToggle(UIElement row, UnityEngine.UI.Image indicator, bool initial)
        {
            Row = row;
            Indicator = indicator;
            IsOn = initial;
        }

        public void SetState(bool value)
        {
            IsOn = value;
            if (Indicator != null)
            {
                Indicator.sprite = UIWidgetSprites.GetToggleIndicator(UITheme.Current, IsOn);
            }
        }
    }

    /// <summary>
    /// Mock-faithful, dual-theme widget library (MoM 1920s Miskatonic Archive &amp; Descent Arcane Rune)
    /// providing consistent, reusable UI primitives built on top of UITheme &amp; UIElement.
    /// </summary>
    public static class UIWidgets
    {
        private static readonly Color MomPlaqueInk = new Color(0.14f, 0.09f, 0.05f, 1f);
        private static readonly Color MomPrimaryTint = new Color(1.00f, 0.92f, 0.72f, 1f);
        private static readonly Color DestructiveTint = new Color(0.95f, 0.56f, 0.56f, 1f);

        public static UIElement Panel(float x, float y, float w, float h, string title = null)
        {
            UIElement panel = new UIElement();
            panel.SetLocation(x, y, w, h);
            ApplyFrame(panel, UIThemeSprites.GetPanelSprite(), 0.90f, Color.white);

            if (!string.IsNullOrEmpty(title))
            {
                float titleW = Mathf.Min(w - 3.6f, Mathf.Max(12f, title.Length * 0.62f + 4.4f));
                float titleX = x + (w - titleW) * 0.5f;
                SectionHeader(titleX, y - 0.55f, titleW, 2.0f, title, isMainBanner: true);
            }

            return panel;
        }

        public static UIElement SectionHeader(
            float x,
            float y,
            float w,
            float h,
            string text,
            bool isMainBanner = false)
        {
            UIThemePalette theme = UITheme.Current;
            UIElement header = new UIElement();
            header.SetLocation(x, y, w, h);

            if (theme.Name == "MoM")
            {
                ApplyFrame(header, UIWidgetSprites.GetParchmentPlaque(withRivets: true), 1.4f, Color.white);
                header.SetText(text.ToUpperInvariant(), MomPlaqueInk);
            }
            else
            {
                ApplyFrame(header, UIThemeSprites.GetButtonSprite(), 1.6f, Color.white);
                string formatted = isMainBanner ? text.ToUpperInvariant() : theme.SectionGlyph + text.ToUpperInvariant();
                header.SetText(formatted, isMainBanner ? theme.PrimaryInk : theme.Accent);
            }

            int fontSize = isMainBanner
                ? Mathf.RoundToInt(UIScaler.GetSmallFont() * 1.15f)
                : UIScaler.GetSmallFont();
            ApplyHeaderFont(header, fontSize, isMainBanner);
            return header;
        }

        public static UIElement Button(
            float x,
            float y,
            float w,
            float h,
            string text,
            UnityAction onClick,
            UIWidgetButtonStyle style = UIWidgetButtonStyle.Secondary)
        {
            UIThemePalette theme = UITheme.Current;
            UIElement btn = new UIElement();
            btn.SetLocation(x, y, w, h);

            Color ink = theme.PrimaryInk;
            Color tint = theme.Name == "Neutral" ? theme.Elevated : Color.white;
            if (style == UIWidgetButtonStyle.Primary || style == UIWidgetButtonStyle.ActiveTab)
            {
                ink = theme.Name == "MoM" ? new Color(1.00f, 0.93f, 0.72f, 1f) : new Color(1.00f, 0.88f, 0.62f, 1f);
                tint = theme.Name == "MoM" ? MomPrimaryTint : (theme.Name == "Neutral" ? theme.PositiveBg : Color.white);
            }
            else if (style == UIWidgetButtonStyle.Destructive)
            {
                ink = theme.DestructiveInk;
                tint = theme.Name == "Neutral" ? theme.DestructiveBg : DestructiveTint;
            }

            btn.SetText(text, ink);
            ApplyHeaderFont(btn, UIScaler.GetSmallFont());
            btn.SetButton(onClick ?? (() => { }));
            ApplyFrame(btn, UIThemeSprites.GetButtonSprite(), 1.6f, tint);

            if (style == UIWidgetButtonStyle.Primary || style == UIWidgetButtonStyle.ActiveTab)
            {
                new UIElementBorder(btn, theme.BorderActive);
            }

            return btn;
        }

        public static UIWidgetSlider Slider(
            float x,
            float y,
            float w,
            string label,
            float min,
            float max,
            float initialValue,
            UnityAction<float> onChanged)
        {
            UIThemePalette theme = UITheme.Current;
            UIElement labelEl = new UIElement();
            labelEl.SetLocation(x, y, w, 1.25f);
            labelEl.SetText(label.ToUpperInvariant(), theme.MutedInk);
            labelEl.SetBGColor(Color.clear);
            ApplyHeaderFont(labelEl, UIScaler.GetSmallFont());

            UIElement frameBox = new UIElement();
            frameBox.SetLocation(x, y + 1.25f, w, 2.0f);
            ApplyFrame(frameBox, UIThemeSprites.GetButtonSprite(), 1.6f, Color.white);

            float trackPadX = 0.65f;
            float trackH = 1.35f;
            float trackY = y + 1.25f + (2.0f - trackH) * 0.5f;

            GameObject root = new GameObject("UIWidgetSlider_" + label);
            root.tag = Game.DIALOG;
            root.transform.SetParent(Game.Get().uICanvas.transform, false);

            RectTransform rt = root.AddComponent<RectTransform>();
            rt.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, trackY * UIScaler.GetPixelsPerUnit(), trackH * UIScaler.GetPixelsPerUnit());
            rt.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, (x + trackPadX) * UIScaler.GetPixelsPerUnit(), (w - trackPadX * 2f) * UIScaler.GetPixelsPerUnit());

            Image trackImg = root.AddComponent<Image>();
            trackImg.sprite = UIWidgetSprites.GetSliderTrack(theme);
            trackImg.type = Image.Type.Sliced;
            trackImg.color = Color.white;

            GameObject fillArea = new GameObject("FillArea");
            fillArea.transform.SetParent(root.transform, false);
            RectTransform fillAreaRt = fillArea.AddComponent<RectTransform>();
            fillAreaRt.anchorMin = Vector2.zero;
            fillAreaRt.anchorMax = Vector2.one;
            fillAreaRt.offsetMin = new Vector2(12f, 12f);
            fillAreaRt.offsetMax = new Vector2(-12f, -12f);

            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(fillArea.transform, false);
            RectTransform fillRt = fillObj.AddComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            Image fillImg = fillObj.AddComponent<Image>();
            fillImg.sprite = UIWidgetSprites.GetSliderFill(theme);
            fillImg.type = Image.Type.Sliced;
            fillImg.color = Color.white;

            GameObject handleArea = new GameObject("HandleSlideArea");
            handleArea.transform.SetParent(root.transform, false);
            RectTransform handleAreaRt = handleArea.AddComponent<RectTransform>();
            handleAreaRt.anchorMin = Vector2.zero;
            handleAreaRt.anchorMax = Vector2.one;
            handleAreaRt.offsetMin = new Vector2(16f, 0f);
            handleAreaRt.offsetMax = new Vector2(-16f, 0f);

            GameObject handleObj = new GameObject("Handle");
            handleObj.transform.SetParent(handleArea.transform, false);
            RectTransform handleRt = handleObj.AddComponent<RectTransform>();
            handleRt.sizeDelta = new Vector2(30f, 30f);
            Image handleImg = handleObj.AddComponent<Image>();
            handleImg.sprite = UIWidgetSprites.GetSliderKnob(theme);
            handleImg.preserveAspect = true;
            handleImg.color = Color.white;

            UnityEngine.UI.Slider slider = root.AddComponent<UnityEngine.UI.Slider>();
            slider.fillRect = fillRt;
            slider.handleRect = handleRt;
            slider.targetGraphic = handleImg;
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = Mathf.Clamp(initialValue, min, max);
            if (onChanged != null)
            {
                slider.onValueChanged.AddListener(onChanged);
            }

            return new UIWidgetSlider(labelEl, slider, root);
        }

        public static UIWidgetToggle Toggle(
            float x,
            float y,
            float w,
            string label,
            bool initialState,
            UnityAction<bool> onChanged)
        {
            UIThemePalette theme = UITheme.Current;
            float h = 1.9f;
            UIElement row = new UIElement();
            row.SetLocation(x, y, w, h);
            row.SetText("  " + label.ToUpperInvariant(), theme.PrimaryInk);
            row.SetTextAlignment(TextAnchor.MiddleLeft);
            ApplyHeaderFont(row, UIScaler.GetSmallFont());
            Text rowText = row.GetRectTransform().GetComponentInChildren<Text>();
            if (rowText != null)
            {
                rowText.rectTransform.offsetMax = new Vector2(-44f, 0f);
                rowText.resizeTextForBestFit = true;
                rowText.resizeTextMinSize = 10;
                rowText.resizeTextMaxSize = UIScaler.GetSmallFont();
            }

            GameObject indObj = new GameObject("ToggleIndicator");
            indObj.tag = Game.DIALOG;
            indObj.transform.SetParent(row.GetTransform(), false);
            RectTransform indRt = indObj.AddComponent<RectTransform>();
            indRt.anchorMin = new Vector2(1f, 0.5f);
            indRt.anchorMax = new Vector2(1f, 0.5f);
            indRt.pivot = new Vector2(1f, 0.5f);
            indRt.anchoredPosition = new Vector2(-10f, 0f);
            indRt.sizeDelta = new Vector2(30f, 30f);

            Image indImg = indObj.AddComponent<Image>();
            indImg.sprite = UIWidgetSprites.GetToggleIndicator(theme, initialState);
            indImg.preserveAspect = true;
            indImg.raycastTarget = false;

            UIWidgetToggle widget = new UIWidgetToggle(row, indImg, initialState);
            row.SetButton(() =>
            {
                widget.SetState(!widget.IsOn);
                onChanged?.Invoke(widget.IsOn);
            });
            ApplyFrame(row, UIThemeSprites.GetButtonSprite(), 1.6f, theme.Name == "Neutral" ? theme.Elevated : Color.white);
            return widget;
        }

        public static UIElement LedgerCard(
            float x,
            float y,
            float w,
            float h,
            string title,
            bool selected,
            UnityAction onClick)
        {
            UIThemePalette theme = UITheme.Current;
            UIElement card = new UIElement();
            card.SetLocation(x, y, w, h);

            string display = selected ? title + "   ✓" : title;
            card.SetText(display, theme.Name == "MoM" ? MomPlaqueInk : theme.PrimaryInk);
            ApplyHeaderFont(card, UIScaler.GetSmallFont());
            card.SetButton(onClick ?? (() => { }));

            if (theme.Name == "MoM")
            {
                ApplyFrame(card, UIWidgetSprites.GetParchmentPlaque(withRivets: false), 1.4f, Color.white);
            }
            else
            {
                ApplyFrame(
                    card,
                    UIThemeSprites.GetButtonSprite(),
                    1.6f,
                    Color.white);
            }

            if (selected)
            {
                new UIElementBorder(card, theme.BorderActive);
            }

            return card;
        }

        public static UIElement Stepper(
            float x,
            float y,
            float w,
            float h,
            string label,
            string valueText,
            UnityAction onPrev,
            UnityAction onNext)
        {
            UIThemePalette theme = UITheme.Current;
            float btnW = 2.2f;

            UIElement labelEl = new UIElement();
            labelEl.SetLocation(x, y, w, 1.25f);
            labelEl.SetText(label.ToUpperInvariant(), theme.MutedInk);
            labelEl.SetBGColor(Color.clear);
            ApplyHeaderFont(labelEl, UIScaler.GetSmallFont());

            float rowY = y + 1.25f;
            float rowH = Mathf.Max(1.8f, h - 1.25f);
            Button(x, rowY, btnW, rowH, "◀", onPrev, UIWidgetButtonStyle.Secondary);

            UIElement well = new UIElement();
            well.SetLocation(x + btnW + 0.2f, rowY, w - (btnW * 2f + 0.4f), rowH);
            well.SetText(valueText, theme.PrimaryInk);
            ApplyFrame(well, UIThemeSprites.GetButtonSprite(), 1.6f, new Color(0.82f, 0.82f, 0.85f, 1f));
            ApplyHeaderFont(well, UIScaler.GetSmallFont());

            Button(x + w - btnW, rowY, btnW, rowH, "▶", onNext, UIWidgetButtonStyle.Secondary);
            return well;
        }

        private static void ApplyFrame(UIElement el, Sprite sprite, float ppuMult, Color color)
        {
            Image img = el.GetRectTransform().GetComponent<Image>();
            if (img == null) return;
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = ppuMult;
            img.color = color;
            var hover = el.GetRectTransform().GetComponent<UIElementHover>();
            if (hover != null) hover.SetBaseColor(color);
        }

        private static void ApplyHeaderFont(UIElement el, int size, bool isLargeBanner = false)
        {
            Game game = Game.Get();
            if (game != null && game.gameType != null)
            {
                el.SetFont(game.gameType.GetHeaderFont());
            }
            el.SetFontSize(size);
            if (UITheme.Current.Name == "Descent")
            {
                Text txt = el.GetRectTransform().GetComponentInChildren<Text>();
                if (txt != null)
                {
                    float yNudge = isLargeBanner ? -3.5f : -2.5f;
                    txt.rectTransform.anchoredPosition += new Vector2(0f, yNudge);
                }
            }
        }
    }
}
