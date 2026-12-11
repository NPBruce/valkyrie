using UnityEngine;
using Assets.Scripts.Content;
using Assets.Scripts.UI.Widgets;

namespace Assets.Scripts.UI.Screens
{
    // Class for advanced options menu
    public class AdvancedOptionsScreen
    {
        private static readonly string IMG_LOW_EDITOR_TRANSPARENCY = "ImageLowEditorTransparency";
        private static readonly string IMG_MEDIUM_EDITOR_TRANSPARENCY = "ImageMediumEditorTransparency";
        private static readonly string IMG_HIGH_EDITOR_TRANSPARENCY = "ImageHighEditorTransparency";

        private readonly StringKey ADVANCED_OPTIONS = new StringKey("val", "ADVANCED_OPTIONS");
        private readonly StringKey SET_EDITOR_ALPHA = new StringKey("val", "SET_EDITOR_ALPHA");
        private readonly StringKey PLAY_AUDIO_IN_BACKGROUND = new StringKey("val", "PLAY_AUDIO_IN_BACKGROUND");
        private readonly StringKey VIEW_LOCK = new StringKey("val", "VIEW_LOCK");
        private readonly StringKey EXPORT_LOG = new StringKey("val", "EXPORT_LOG");

        Game game = Game.Get();

        public AdvancedOptionsScreen()
        {
            Destroyer.Destroy();
            game = Game.Get();
            CreateElements();
        }

        private void CreateElements()
        {
            UIThemeSprites.AddScreenBackdrop();

            float totalW = UIScaler.GetWidthUnits();
            float panelW = Mathf.Min(41.0f, totalW - 4.0f);
            float panelH = 23.2f;
            float panelX = (totalW - panelW) * 0.5f;
            float panelY = 2.1f;

            UIWidgets.Panel(panelX, panelY, panelW, panelH, ADVANCED_OPTIONS.Translate());

            float colGap = 2.0f;
            float innerPad = 2.6f;
            float colW = (panelW - innerPad * 2f - colGap) * 0.5f;
            float leftX = panelX + innerPad;
            float rightX = leftX + colW + colGap;
            float topY = panelY + 2.2f;

            CreateEditorTransparencyElements(leftX, topY, colW);
            CreateTableMatElements(leftX, topY + 10.6f, colW);
            CreateSystemAndAccessibilityElements(rightX, topY, colW);

            float footerY = panelY + panelH - 3.35f;
            float center = panelX + panelW * 0.5f;
            UIWidgets.Button(
                center - 10.4f,
                footerY,
                9.2f,
                2.2f,
                CommonStringKeys.BACK.Translate(),
                delegate { Destroyer.Dialog(); new OptionsScreen(); },
                UIWidgetButtonStyle.Destructive);
            UIWidgets.Button(
                center + 1.2f,
                footerY,
                9.2f,
                2.2f,
                EXPORT_LOG.Translate(),
                ExportLog,
                UIWidgetButtonStyle.Secondary);
        }

        private void CreateEditorTransparencyElements(float x, float topY, float w)
        {
            UIWidgets.SectionHeader(x, topY, w, 1.85f, SET_EDITOR_ALPHA.Translate());

            float boxSize = 4.6f;
            float gap = (w - boxSize * 3f) * 0.5f;
            float rowY = topY + 2.8f;

            CreateAlphaSample(x, rowY, boxSize, IMG_LOW_EDITOR_TRANSPARENCY, 0.2f);
            CreateAlphaSample(x + boxSize + gap, rowY, boxSize, IMG_MEDIUM_EDITOR_TRANSPARENCY, 0.3f);
            CreateAlphaSample(x + (boxSize + gap) * 2f, rowY, boxSize, IMG_HIGH_EDITOR_TRANSPARENCY, 0.4f);
        }

        private void CreateAlphaSample(float x, float y, float size, string imgKey, float alpha)
        {
            Texture2D tex = ContentData.FileToTexture(game.cd.Get<ImageData>(imgKey).image);
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero, 1);

            UIElement ui = new UIElement(Game.DIALOG);
            ui.SetLocation(x, y, size, size);
            ui.SetButton(delegate { UpdateEditorTransparency(alpha); });
            ui.SetImage(sprite);

            bool selected = Mathf.Approximately(game.editorTransparency, alpha);
            new UIElementBorder(ui, selected ? UITheme.Current.BorderActive : UITheme.Current.BorderDefault);
        }

        private void CreateTableMatElements(float x, float y, float w)
        {
            string currentMat = TableMatManager.NormalizePreset(game.config.data.Get("UserConfig", "tablemat"));
            UIElement matLabel = new UIElement();
            matLabel.SetLocation(x, y, w, 1.3f);
            matLabel.SetText(("Table Mat: " + TableMatManager.GetPresetDisplayName(currentMat)).ToUpperInvariant(), UITheme.Current.MutedInk);
            matLabel.SetFont(game.gameType.GetHeaderFont());
            matLabel.SetFontSize(UIScaler.GetSmallFont());
            matLabel.SetBGColor(Color.clear);

            int count = TableMatManager.Presets.Length;
            float swatchGap = 0.5f;
            float swatchSize = Mathf.Min(2.4f, (w - swatchGap * (count - 1)) / count);
            float totalW = count * swatchSize + (count - 1) * swatchGap;
            float startX = x + (w - totalW) * 0.5f;
            float rowY = y + 1.55f;

            for (int i = 0; i < count; i++)
            {
                string preset = TableMatManager.Presets[i];
                bool selected = preset == currentMat;
                UIElement swatch = new UIElement();
                swatch.SetLocation(startX + i * (swatchSize + swatchGap), rowY, swatchSize, swatchSize);
                Texture2D previewTex = TableMatManager.GetOrBuildPresetTexture(preset, 64);
                if (previewTex != null)
                {
                    swatch.SetImage(previewTex);
                }
                else
                {
                    swatch.SetBGColor(new Color(0.02f, 0.02f, 0.03f, 1f));
                    swatch.SetText("None", UITheme.Current.MutedInk);
                    swatch.SetFontSize(UIScaler.GetSmallerFont());
                }

                swatch.SetButton(delegate
                {
                    game.config.data.Add("UserConfig", "tablemat", preset);
                    game.config.Save();
                    if (game.CurrentQuest != null) TableMatManager.Apply(game.CurrentQuest);
                    new AdvancedOptionsScreen();
                });
                new UIElementBorder(swatch, selected ? UITheme.Current.BorderActive : UITheme.Current.BorderDefault);
            }
        }

        private void CreateSystemAndAccessibilityElements(float x, float topY, float w)
        {
            UIWidgets.SectionHeader(x, topY, w, 1.85f, "System / Accessibility");
            float curY = topY + 2.45f;

            var p = Application.platform;
            bool isSupportedPlatform =
                p == RuntimePlatform.WindowsPlayer || p == RuntimePlatform.OSXPlayer || p == RuntimePlatform.LinuxPlayer
                || p == RuntimePlatform.WindowsEditor || p == RuntimePlatform.OSXEditor || p == RuntimePlatform.LinuxEditor;

            if (isSupportedPlatform)
            {
                bool isBgAudio = game.config.data.Get("UserConfig", "playAudioInBackground") == "1";
                UIWidgets.Toggle(x, curY, w, PLAY_AUDIO_IN_BACKGROUND.Translate(), isBgAudio, next =>
                {
                    Application.runInBackground = next;
                    game.config.data.Add("UserConfig", "playAudioInBackground", next ? "1" : "0");
                    game.config.Save();
                });
                curY += 2.4f;
            }

            bool isViewLock = game.config.data.Get("UserConfig", "viewLock") == "1";
            UIWidgets.Toggle(x, curY, w, VIEW_LOCK.Translate(), isViewLock, next =>
            {
                game.config.data.Add("UserConfig", "viewLock", next ? "1" : "0");
                game.config.Save();
            });
            curY += 2.4f;

            bool hc = game.config.data.Get("UserConfig", "highcontrast") == "1";
            UIWidgets.Toggle(x, curY, w, "High Contrast", hc, next =>
            {
                game.config.data.Add("UserConfig", "highcontrast", next ? "1" : "0");
                game.config.Save();
                UIScaler.highContrast = next;
                new AdvancedOptionsScreen();
            });
            curY += 2.6f;

            string scalePreset = game.config.data.Get("UserConfig", "uiscale");
            if (string.IsNullOrEmpty(scalePreset)) scalePreset = "default";

            UIWidgets.Button(x, curY, w, 2.1f, "Text Scale: " + scalePreset.ToUpperInvariant(), delegate
            {
                string next = UIScaler.NextScalePreset(scalePreset);
                game.config.data.Add("UserConfig", "uiscale", next);
                game.config.Save();
                UIScaler.textScale = UIScaler.GetScalePresetValue(next);
                new AdvancedOptionsScreen();
            }, UIWidgetButtonStyle.Secondary);
        }

        private void UpdateEditorTransparency(float alpha)
        {
            game.config.data.Add("UserConfig", "editorTransparency", alpha.ToString());
            game.config.Save();
            game.editorTransparency = alpha;
            new AdvancedOptionsScreen();
        }

        private static void ExportLog()
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                NativeFilePicker.ExportFile(FileLogger.GetLogPath());
            }
            else
            {
                string path = System.IO.Path.GetDirectoryName(Application.consoleLogPath);
                Application.OpenURL(path);
            }
        }
    }
}
