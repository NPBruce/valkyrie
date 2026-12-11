using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ValkyrieTools;
using Assets.Scripts.Content;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Widgets;

namespace Assets.Scripts.UI.Screens
{
    // Class for options menu
    public class OptionsScreen
    {
        public static readonly HashSet<string> ENABLED_LANGS = new HashSet<string>(
            "English,Spanish,French,Italian,German,Portuguese,Polish,Russian,Chinese,Korean,Czech,Japanese,Ukrainian".Split(','));

        private readonly StringKey OPTIONS = new StringKey("val", "OPTIONS");
        private readonly StringKey LANGUAGE = new StringKey("val", "LANGUAGE");
        private readonly StringKey CHOOSE_LANG = new StringKey("val", "CHOOSE_LANG");
        private readonly StringKey FALLBACK_LANG = new StringKey("val", "FALLBACK_LANG");
        private readonly StringKey NONE = new StringKey("val", "NONE");
        private readonly StringKey EFFECTS = new StringKey("val", "EFFECTS");
        private readonly StringKey MUSIC = new StringKey("val", "MUSIC");
        private readonly StringKey RESTART_TO_APPLY = new StringKey("val", "RESTART_TO_APPLY");
        private readonly StringKey RESOLUTION = new StringKey("val", "RESOLUTION");
        private readonly StringKey FULLSCREEN = new StringKey("val", "FULLSCREEN");
        private readonly StringKey ADVANCED_OPTIONS = new StringKey("val", "ADVANCED_OPTIONS");

        Game game = Game.Get();

        public Slider musicSlide;
        public Slider effectSlide;
        public Slider voiceSlide;

        public OptionsScreen()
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

            UIWidgets.Panel(panelX, panelY, panelW, panelH, OPTIONS.Translate());

            float colGap = 2.0f;
            float innerPad = 2.6f;
            float colW = (panelW - innerPad * 2f - colGap) * 0.5f;
            float leftX = panelX + innerPad;
            float rightX = leftX + colW + colGap;
            float topY = panelY + 2.2f;

            CreateLanguageElements(leftX, topY, colW);
            CreateFallbackLanguageElements(leftX, topY + 5.7f, colW);
            CreateResolutionAndFullScreenOptions(leftX, topY + 9.2f, colW);
            CreateAudioElements(rightX, topY, colW);

            float footerY = panelY + panelH - 3.95f;
            float center = panelX + panelW * 0.5f;
            UIWidgets.Button(
                center - 11.4f,
                footerY,
                9.0f,
                2.2f,
                CommonStringKeys.BACK.Translate(),
                GameStateManager.MainMenu,
                UIWidgetButtonStyle.Destructive);
            UIWidgets.Button(
                center - 1.2f,
                footerY,
                12.6f,
                2.2f,
                ADVANCED_OPTIONS.Translate(),
                delegate { new AdvancedOptionsScreen(); },
                UIWidgetButtonStyle.Primary);
        }

        private void CreateLanguageElements(float x, float topY, float w)
        {
            UIWidgets.SectionHeader(x, topY, w, 1.85f, LANGUAGE.Translate());
            CreateFieldLabel(x, topY + 2.2f, w, LANGUAGE.Translate());
            UIWidgets.Button(x, topY + 3.4f, w, 2.0f, game.currentLang, OpenLanguageSelection, UIWidgetButtonStyle.Secondary);
        }

        private void CreateFallbackLanguageElements(float x, float y, float w)
        {
            CreateFieldLabel(x, y, w, FALLBACK_LANG.Translate());
            string currentFallback = game.fallbackLang ?? string.Empty;
            string displayLabel = string.IsNullOrEmpty(currentFallback) ? NONE.Translate() : currentFallback;
            UIWidgets.Button(x, y + 1.2f, w, 2.0f, displayLabel, OpenFallbackLangSelection, UIWidgetButtonStyle.Secondary);
        }

        private void CreateResolutionAndFullScreenOptions(float x, float y, float w)
        {
            var p = Application.platform;
            bool isSupportedPlatform =
                p == RuntimePlatform.WindowsPlayer || p == RuntimePlatform.OSXPlayer || p == RuntimePlatform.LinuxPlayer
                || p == RuntimePlatform.WindowsEditor || p == RuntimePlatform.OSXEditor || p == RuntimePlatform.LinuxEditor;

            if (!isSupportedPlatform) return;

            var resolutions = ResolutionManager.GetAvailableResolutions();
            int currentIndex = -1;

            string configRes = game.config.data.Get("UserConfig", "resolution");
            if (!string.IsNullOrEmpty(configRes))
            {
                string[] parts = configRes.Split('x');
                if (parts.Length == 2 && int.TryParse(parts[0], out int rw) && int.TryParse(parts[1], out int rh))
                    currentIndex = resolutions.FindIndex(r => r.width == rw && r.height == rh);
            }
            if (currentIndex < 0)
                currentIndex = resolutions.FindIndex(r => r.width == Screen.width && r.height == Screen.height);
            if (currentIndex < 0) currentIndex = 0;

            var cur = resolutions[currentIndex];
            CreateFieldLabel(x, y, w, RESOLUTION.Translate());
            UIWidgets.Button(
                x,
                y + 1.2f,
                w,
                2.0f,
                $"{cur.width} x {cur.height}",
                delegate { OpenResolutionSelection(game, resolutions); },
                UIWidgetButtonStyle.Secondary);

            UIElement note = new UIElement();
            note.SetLocation(x, y + 3.25f, w, 1.15f);
            note.SetText(RESTART_TO_APPLY, UITheme.Current.DestructiveInk);
            note.SetBGColor(Color.clear);
            note.SetFont(game.gameType.GetFont());
            note.SetFontSize(UIScaler.GetSmallFont());

            string configFs = game.config.data.Get("UserConfig", "fullscreen");
            bool isFs = !string.IsNullOrEmpty(configFs) ? configFs == "1" : ResolutionManager.IsFullscreen();

            UIWidgets.Toggle(x, y + 4.7f, w, FULLSCREEN.Translate(), isFs, next =>
            {
                ResolutionManager.SetFullscreen(next);
                game.config.data.Add("UserConfig", "fullscreen", next ? "1" : "0");
                game.config.Save();
            });
        }

        private void CreateAudioElements(float x, float topY, float w)
        {
            UIWidgets.SectionHeader(x, topY, w, 1.85f, MUSIC.Translate() + " / " + EFFECTS.Translate());

            float mVolume = ReadFloatConfig("music", 1f);
            UIWidgetSlider musicWidget = UIWidgets.Slider(x, topY + 2.15f, w, MUSIC.Translate(), 0f, 1f, mVolume, val =>
            {
                game.config.data.Add("UserConfig", "music", val.ToString());
                game.config.Save();
                game.audioControl.audioSource.volume = val;
                game.audioControl.musicVolume = val;
            });
            musicSlide = musicWidget.Slider;

            float eVolume = ReadFloatConfig("effects", 1f);
            UIWidgetSlider effectWidget = UIWidgets.Slider(x, topY + 5.65f, w, EFFECTS.Translate(), 0f, 1f, eVolume, val =>
            {
                game.config.data.Add("UserConfig", "effects", val.ToString());
                game.config.Save();
                game.audioControl.effectVolume = val;
            });
            effectSlide = effectWidget.Slider;
            EventTrigger.Entry entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            entry.callback.AddListener(delegate { PlayTestSound(); });
            effectWidget.Root.AddComponent<EventTrigger>().triggers.Add(entry);

            float vVolume = Audio.ResolveVoiceVolume(game.config.data.Get("UserConfig", "voice"), eVolume);
            UIWidgetSlider voiceWidget = UIWidgets.Slider(x, topY + 9.15f, w, "Voice", 0f, 1f, vVolume, val =>
            {
                game.config.data.Add("UserConfig", "voice", val.ToString());
                game.config.Save();
                game.audioControl.voiceVolume = val;
            });
            voiceSlide = voiceWidget.Slider;

            bool ttsOn = game.config.data.Get("UserConfig", "tts") == "1";
            UIWidgets.Toggle(x, topY + 13.9f, w, "Auto-TTS", ttsOn, next =>
            {
                game.config.data.Add("UserConfig", "tts", next ? "1" : "0");
                game.config.Save();
                if (!next) TextToSpeech.Stop();
            });
        }

        private float ReadFloatConfig(string key, float fallback)
        {
            string raw = game.config.data.Get("UserConfig", key);
            if (string.IsNullOrEmpty(raw)) return fallback;
            return float.TryParse(raw, out float v) ? v : fallback;
        }

        private void CreateFieldLabel(float x, float y, float w, string label)
        {
            UIElement el = new UIElement();
            el.SetLocation(x, y, w, 1.2f);
            el.SetText(label.ToUpperInvariant(), UITheme.Current.MutedInk);
            el.SetBGColor(Color.clear);
            el.SetFont(game.gameType.GetHeaderFont());
            el.SetFontSize(UIScaler.GetSmallFont());
        }

        private static void OpenResolutionSelection(Game game, List<Resolution> resolutions)
        {
            UIWindowSelectionList selection = new UIWindowSelectionList(
                delegate(string result)
                {
                    if (result != null)
                    {
                        game.config.data.Add("UserConfig", "resolution", result);
                        game.config.Save();
                        Game.Get().StartCoroutine(ReloadOptionsScreenNextFrame());
                    }
                    else
                    {
                        new OptionsScreen();
                    }
                },
                "",
                callAfterCancel: true,
                showSortButtons: false);

            string configRes = game.config.data.Get("UserConfig", "resolution");
            foreach (var r in resolutions)
            {
                string key = $"{r.width}x{r.height}";
                string display = $"{r.width} x {r.height}";
                bool isSelected = key == configRes
                    || (string.IsNullOrEmpty(configRes) && r.width == Screen.width && r.height == Screen.height);
                selection.AddItem(display, key, isSelected ? Color.green : Color.white);
            }

            selection.Draw();
        }

        private void OpenLanguageSelection()
        {
            string[] langs = "English,Spanish,French,German,Italian,Portuguese,Polish,Russian,Chinese,Korean,Czech,Japanese,Ukrainian".Split(',');
            Array.Sort(langs);

            UIWindowSelectionList selection = new UIWindowSelectionList(
                delegate(string result)
                {
                    if (result != null) SelectLang(result);
                    else new OptionsScreen();
                },
                CHOOSE_LANG,
                callAfterCancel: true,
                showSortButtons: false);

            foreach (string lang in langs)
            {
                selection.AddItem(lang, lang, lang == game.currentLang ? Color.green : Color.white);
            }

            selection.Draw();
        }

        private void OpenFallbackLangSelection()
        {
            string[] allLangs = "English,Spanish,French,German,Italian,Portuguese,Polish,Russian,Chinese,Korean,Czech,Japanese,Ukrainian".Split(',');
            Array.Sort(allLangs);

            UIWindowSelectionList selection = new UIWindowSelectionList(
                delegate(string result)
                {
                    if (result != null)
                        SelectFallbackLang(result == "\x00none" ? string.Empty : result);
                    else
                        new OptionsScreen();
                },
                FALLBACK_LANG,
                callAfterCancel: true,
                showSortButtons: false);

            selection.AddItem(NONE.Translate(), "\x00none", alwaysOnTop: true);
            foreach (string lang in allLangs)
            {
                Color c = (lang == (game.fallbackLang ?? string.Empty)) ? Color.green : Color.white;
                selection.AddItem(lang, lang, c);
            }

            selection.Draw();
        }

        private void SelectFallbackLang(string lang)
        {
            game.fallbackLang = lang;
            game.config.data.Add("UserConfig", "fallbackLang", lang);
            game.config.Save();
            new OptionsScreen();
        }

        private void PlayTestSound()
        {
            game.audioControl.PlayTest();
        }

        private void SelectLang(string lang)
        {
            string newLang = lang;
            if (game.fallbackLang == newLang)
            {
                game.fallbackLang = string.Empty;
                game.config.data.Add("UserConfig", "fallbackLang", string.Empty);
            }

            game.config.data.Add("UserConfig", "currentLang", newLang);
            game.config.Save();
            game.currentLang = newLang;
            LocalizationRead.ChangeCurrentLangTo(newLang);
            ValkyrieDebug.Log("new current language stablished:" + newLang + Environment.NewLine);

            new OptionsScreen();
            Game.Get().questsList.UnloadLocalQuests();
        }

        private static IEnumerator ReloadOptionsScreenNextFrame()
        {
            yield return null;
            new OptionsScreen();
        }
    }
}
