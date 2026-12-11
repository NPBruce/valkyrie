using UnityEngine;
using Assets.Scripts.Content;
using Assets.Scripts.UI.Widgets;

namespace Assets.Scripts.UI.Screens
{
    // Class for advanced options menu
    public class AdvancedOptionsScreen
    {
        private readonly StringKey ADVANCED_OPTIONS = new StringKey("val", "ADVANCED_OPTIONS");
        private readonly StringKey SET_EDITOR_ALPHA = new StringKey("val", "SET_EDITOR_ALPHA");
        private readonly StringKey PLAY_AUDIO_IN_BACKGROUND = new StringKey("val", "PLAY_AUDIO_IN_BACKGROUND");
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
            float panelH = 23.8f;
            float panelX = (totalW - panelW) * 0.5f;
            float panelY = 1.8f;

            UIWidgets.Panel(panelX, panelY, panelW, panelH, ADVANCED_OPTIONS.Translate());

            var grid = new UIWidgetGrid(panelX, panelY, panelW, panelH, columns: 2, rowGap: 0.65f);
            float footerY = grid.CenterContentAndFooter(contentHeight: 13.8f, footerHeight: 2.2f, footerGap: 1.8f);

            CreateEditorTransparencyElements(grid);
            CreateTableMatElements(grid);
            CreateSystemAndAccessibilityElements(grid);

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

        private void CreateEditorTransparencyElements(UIWidgetGrid grid)
        {
            UIWidgetCell hdr = grid.NextCell(0, 1.85f, customGap: 0.85f);
            UIWidgets.SectionHeader(hdr.X, hdr.Y, hdr.W, hdr.H, SET_EDITOR_ALPHA.Translate());

            UIWidgetCell row = grid.NextCell(0, 3.5f, customGap: 1.4f);
            int pct = Mathf.RoundToInt(game.editorTransparency * 100f);
            UIWidgetSlider slider = null;
            slider = UIWidgets.Slider(
                row.X,
                row.Y,
                row.W,
                "Editor Transparency: " + pct + "%",
                0.1f,
                0.6f,
                game.editorTransparency,
                delegate (float val)
                {
                    float snapped = Mathf.Round(val * 20f) / 20f;
                    int newPct = Mathf.RoundToInt(snapped * 100f);
                    if (slider != null && slider.Label != null)
                    {
                        slider.Label.SetText("EDITOR TRANSPARENCY: " + newPct + "%", UITheme.Current.MutedInk);
                    }
                    if (!Mathf.Approximately(snapped, game.editorTransparency))
                    {
                        game.editorTransparency = snapped;
                        game.config.data.Add("UserConfig", "editortransparency", snapped.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
                        game.config.Save();
                    }
                });
        }

        private void CreateTableMatElements(UIWidgetGrid grid)
        {
            UIWidgetCell row = grid.NextCell(0, 4.0f, customGap: 0f);
            string currentMat = TableMatManager.NormalizePreset(game.config.data.Get("UserConfig", "tablemat"));
            UIElement matLabel = new UIElement();
            matLabel.SetLocation(row.X, row.Y, row.W, 1.3f);
            matLabel.SetText(("Table Mat: " + TableMatManager.GetPresetDisplayName(currentMat)).ToUpperInvariant(), UITheme.Current.MutedInk);
            matLabel.SetFont(game.gameType.GetHeaderFont());
            matLabel.SetFontSize(UIScaler.GetSmallFont());
            matLabel.SetBGColor(Color.clear);

            int count = TableMatManager.Presets.Length;
            float swatchGap = 0.5f;
            float swatchSize = Mathf.Min(2.4f, (row.W - swatchGap * (count - 1)) / count);
            float totalW = count * swatchSize + (count - 1) * swatchGap;
            float startX = row.X + (row.W - totalW) * 0.5f;
            float rowY = row.Y + 1.55f;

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

        private void CreateSystemAndAccessibilityElements(UIWidgetGrid grid)
        {
            UIWidgetCell hdr = grid.NextCell(1, 1.85f, customGap: 0.75f);
            UIWidgets.SectionHeader(hdr.X, hdr.Y, hdr.W, hdr.H, "System / Accessibility");

            var p = Application.platform;
            bool isSupportedPlatform =
                p == RuntimePlatform.WindowsPlayer || p == RuntimePlatform.OSXPlayer || p == RuntimePlatform.LinuxPlayer
                || p == RuntimePlatform.WindowsEditor || p == RuntimePlatform.OSXEditor || p == RuntimePlatform.LinuxEditor;

            if (isSupportedPlatform)
            {
                UIWidgetCell bgAudioRow = grid.NextCell(1, 1.9f, customGap: 0.75f);
                bool isBgAudio = game.config.data.Get("UserConfig", "playAudioInBackground") == "1";
                UIWidgets.Toggle(bgAudioRow.X, bgAudioRow.Y, bgAudioRow.W, PLAY_AUDIO_IN_BACKGROUND.Translate(), isBgAudio, next =>
                {
                    Application.runInBackground = next;
                    game.config.data.Add("UserConfig", "playAudioInBackground", next ? "1" : "0");
                    game.config.Save();
                });
            }

            UIWidgetCell viewLockRow = grid.NextCell(1, 1.9f, customGap: 0.75f);
            bool isViewLock = game.config.data.Get("UserConfig", "viewLock") == "1";
            UIWidgets.Toggle(viewLockRow.X, viewLockRow.Y, viewLockRow.W, "Lock Scenario Camera", isViewLock, next =>
            {
                game.config.data.Add("UserConfig", "viewLock", next ? "1" : "0");
                game.config.Save();
            });

            UIWidgetCell hcRow = grid.NextCell(1, 1.9f, customGap: 0.85f);
            bool hc = game.config.data.Get("UserConfig", "highcontrast") == "1";
            UIWidgets.Toggle(hcRow.X, hcRow.Y, hcRow.W, "High Contrast", hc, next =>
            {
                game.config.data.Add("UserConfig", "highcontrast", next ? "1" : "0");
                game.config.Save();
                UIScaler.highContrast = next;
                new AdvancedOptionsScreen();
            });

            UIWidgetCell scaleRow = grid.NextCell(1, 3.25f, customGap: 0f);
            string scalePreset = game.config.data.Get("UserConfig", "uiscale");
            if (string.IsNullOrEmpty(scalePreset)) scalePreset = "default";
            int scaleIdx = ScalePresetToIndex(scalePreset);

            UIWidgetSlider scaleSlider = UIWidgets.Slider(
                scaleRow.X,
                scaleRow.Y,
                scaleRow.W,
                "Text Scale: " + scalePreset.ToUpperInvariant(),
                0f,
                2f,
                scaleIdx,
                val =>
                {
                    int idx = Mathf.RoundToInt(val);
                    string next = IndexToScalePreset(idx);
                    if (next == scalePreset) return;
                    game.config.data.Add("UserConfig", "uiscale", next);
                    game.config.Save();
                    UIScaler.textScale = UIScaler.GetScalePresetValue(next);
                    new AdvancedOptionsScreen();
                });
            scaleSlider.Slider.wholeNumbers = true;
        }

        private static int ScalePresetToIndex(string preset)
        {
            if (preset == "compact") return 0;
            if (preset == "large") return 2;
            return 1;
        }

        private static string IndexToScalePreset(int index)
        {
            if (index <= 0) return "compact";
            if (index >= 2) return "large";
            return "default";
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
