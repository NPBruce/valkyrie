using System.Collections.Generic;
using Assets.Scripts.Content;
using UnityEngine;
using UnityEngine.UI;
using ValkyrieTools;

namespace Assets.Scripts.UI.Screens
{

    // Class for creation and management of the main menu
    public class MainMenuScreen
    {
        private static readonly StringKey SELECT_CONTENT = new StringKey("val", "SELECT_CONTENT");
        private static readonly StringKey SELECT_GAME_TYPE = new StringKey("val", "SELECT_GAME_TYPE");
        private static readonly StringKey ABOUT = new StringKey("val", "ABOUT");
        private static readonly StringKey OPTIONS = new StringKey("val", "OPTIONS");
        private static readonly StringKey ABOUT_FFG = new StringKey("val", "ABOUT_FFG");
        private static readonly StringKey ABOUT_LIBS = new StringKey("val", "ABOUT_LIBS");
        private static readonly StringKey START_QUEST = new StringKey("val", "START_QUEST");
        private static readonly StringKey LOAD_QUEST = new StringKey("val", "LOAD_QUEST");
        private static readonly Color BUTTON_BG_COLOR = new Color(0, 0.03f, 0f, 0.9f);
        private static readonly Color BUTTON_BORDER_COLOR_ACTIVE = new Color(1, 1, 1, 0.8f);
        private static readonly Color BUTTON_BORDER_COLOR_INACTIVE = new Color(Color.gray.r, Color.gray.g, Color.gray.b, 0.8f);

        private float ButtonWidth = 14;

        // Create a menu which will take up the whole screen and have options.  All items are dialog for destruction.
        public MainMenuScreen()
        {
            // This will destroy all, because we shouldn't have anything left at the main menu
            Destroyer.Destroy();
            Game game = Game.Get();

            List<string> music = new List<string>();
            foreach (AudioData ad in game.cd.Values<AudioData>())
            {
                if (ad.ContainsTrait("menu")) music.Add(ad.file);
            }
            game.audioControl.PlayDefaultQuestMusic(music);

            // Background image. 
            UIElement bg = new UIElement();
            bg.SetLocation(0, 0, UIScaler.GetWidthUnits(), UIScaler.GetHeightUnits());
            bg.SetImage(Resources.Load($"sprites/GameBackground{game.gameType.TypeName()}") as Texture2D, true, AspectRatioFitter.AspectMode.EnvelopeParent);

            // Name.  Should this be the banner, or better to print Valkyrie with the game font?
            UIElement ui = new UIElement();
            ui.SetLocation(2, 1, UIScaler.GetWidthUnits() - 4, 3);
            ui.SetText("Valkyrie");
            ui.SetBGColor(Color.clear);
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetFontSize(UIScaler.GetLargeFont());
            ui.SetTextOutline(Color.black, 1);
            
            
           // Version type : alpha / beta should be displayed
            // Version type : beta should be displayed
            if (VersionManager.IsBeta(Game.Get().version))
            {
                ui = new UIElement();
                ui.SetLocation(UIScaler.GetRight(-6), 1, 6, 3);
                ui.SetText("beta version");
                ui.SetTextAlignment(TextAnchor.MiddleLeft);
                ui.SetFontSize(UIScaler.GetMediumFont());
                ui.SetButton(delegate { TestCrash(); });
            }

            float menuButtonsX = UIScaler.GetWidthUnits() * 0.05f;

            // Bespoke themed sidebar frame behind menu buttons
            Assets.Scripts.UI.Widgets.UIWidgets.Panel(menuButtonsX - 1.6f, 3.8f, ButtonWidth + 3.2f, 23.4f);

            if (!string.IsNullOrEmpty(game.version))
            {
                UIElement ver = new UIElement();
                ver.SetLocation(UIScaler.GetRight(-8f), 0.8f, 6.5f, 1.4f);
                ver.SetText("v" + game.version, UITheme.Current.MutedInk);
                ver.SetFontSize(UIScaler.GetSmallerFont());
                ver.SetTextAlignment(TextAnchor.MiddleRight);
                ver.SetBGColor(Color.clear);
            }

            // Button for start quest/scenario
            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                menuButtonsX,
                4.9f,
                ButtonWidth,
                2.0f,
                START_QUEST.Translate(),
                Start,
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Primary);

            if (SaveManager.SaveExists())
            {
                Assets.Scripts.UI.Widgets.UIWidgets.Button(
                    menuButtonsX,
                    7.6f,
                    ButtonWidth,
                    2.0f,
                    LOAD_QUEST.Translate(),
                    delegate { new SaveSelectScreen(); },
                    Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);
            }
            else
            {
                ui = new UIElement();
                ui.SetLocation(menuButtonsX, 7.6f, ButtonWidth, 2.0f);
                ui.SetText(LOAD_QUEST, Color.grey);
                ui.SetFont(game.gameType.GetHeaderFont());
                ui.SetFontSize(UIScaler.GetSmallFont());
                ui.SetBGColor(UITheme.Current.Surface);
                new UIElementBorder(ui, UITheme.Current.BorderDefault);
            }

            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                menuButtonsX,
                10.3f,
                ButtonWidth,
                2.0f,
                SELECT_CONTENT.Translate(),
                Content,
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                menuButtonsX,
                13.0f,
                ButtonWidth,
                2.0f,
                new StringKey("val", "QUEST_NAME_EDITOR", game.gameType.QuestName()).Translate(),
                Editor,
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                menuButtonsX,
                15.7f,
                ButtonWidth,
                2.0f,
                ABOUT.Translate(),
                About,
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                menuButtonsX,
                18.4f,
                ButtonWidth,
                2.0f,
                OPTIONS.Translate(),
                Config,
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                menuButtonsX,
                21.1f,
                ButtonWidth,
                2.0f,
                SELECT_GAME_TYPE.Translate(),
                GameSelection,
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                menuButtonsX,
                23.8f,
                ButtonWidth,
                2.0f,
                CommonStringKeys.EXIT.Translate(),
                Exit,
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Destructive);
        }

        // Start quest
        internal void Start()
        {
            ValkyrieDebug.Log("INFO: Accessing quests");

            Game game = Game.Get();

            // Remove the main menu
            Destroyer.Dialog();

            game.SelectQuest();
        }

        public void Content()
        {
            ValkyrieDebug.Log("INFO: Accessing content selection screen");

            new ContentSelectScreen();
        }

        public void Editor()
        {
            ValkyrieDebug.Log("INFO: Accessing editor selection screen");

            if (Application.platform == RuntimePlatform.Android)
            {
                float width = 28;
                float x = (UIScaler.GetWidthUnits() - width) / 2f;

                UIElement ui = new UIElement(Game.DIALOG_PART);
                ui.SetLocation(x, 8, width, 6);
                ui.SetText(new StringKey("val", "EDITOR_ANDROID_NOT_SUPPORTED"));
                ui.SetFontSize(UIScaler.GetMediumFont());
                new UIElementBorder(ui);

                ui = new UIElement(Game.DIALOG_PART);
                ui.SetLocation(x + (width / 2f) - 5, 15, 10, 2);
                ui.SetText(CommonStringKeys.CLOSE);
                ui.SetFontSize(UIScaler.GetMediumFont());
                ui.SetButton(delegate { Destroyer.DialogParts(); });
                new UIElementBorder(ui);
                return;
            }

            Game game = Game.Get();
            game.SelectEditQuest();
        }

        private void Config()
        {
            ValkyrieDebug.Log("INFO: Accessing config");
            new OptionsScreen();
        }

        public void GameSelection()
        {
            ValkyrieDebug.Log("INFO: Return to game selection");
            // Clean up everything
            Destroyer.Destroy();
            Game game = Game.Get();
            if (game.config != null && game.config.data != null)
            {
                game.config.data.Add("UserConfig", "rememberGame", "0");
                game.config.Save();
            }
            game.gameType = new NoGameType();
            new GameSelectionScreen(false);
        }

        static int click_counter = 0;

        static public void TestCrash()
        {
            click_counter++;

            if(click_counter >= 5)
            {
                DebugManager.Crash();
            }
        }

        // Create the about dialog
        public void About()
        {
            ValkyrieDebug.Log("INFO: Accessing about");

            // This will destroy all, because we shouldn't have anything left at the main menu
            Destroyer.Destroy();

            Sprite bannerSprite;
            Texture2D newTex = Resources.Load("sprites/banner") as Texture2D;

            GameObject banner = new GameObject("banner");
            banner.tag = Game.DIALOG;

            banner.transform.SetParent(Game.Get().uICanvas.transform);

            RectTransform trans = banner.AddComponent<RectTransform>();
            trans.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 1 * UIScaler.GetPixelsPerUnit(), 7f * UIScaler.GetPixelsPerUnit());
            trans.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, (UIScaler.GetWidthUnits() - 18f) * UIScaler.GetPixelsPerUnit() / 2f, 18f * UIScaler.GetPixelsPerUnit());
            banner.AddComponent<CanvasRenderer>();


            Image image = banner.AddComponent<Image>();
            bannerSprite = Sprite.Create(newTex, new Rect(0, 0, newTex.width, newTex.height), Vector2.zero, 1);
            image.sprite = bannerSprite;
            image.rectTransform.sizeDelta = new Vector2(18f * UIScaler.GetPixelsPerUnit(), 7f * UIScaler.GetPixelsPerUnit());

            UIElement ui = new UIElement();
            ui.SetLocation((UIScaler.GetWidthUnits() - 30f) / 2, 10, 30, 6);
            ui.SetText(ABOUT_FFG);
            ui.SetFontSize(UIScaler.GetMediumFont());

            ui = new UIElement();
            ui.SetLocation((UIScaler.GetWidthUnits() - 30f) / 2, 18, 30, 5);
            ui.SetText(ABOUT_LIBS);
            ui.SetFontSize(UIScaler.GetMediumFont());

            ui = new UIElement();
            ui.SetLocation(UIScaler.GetWidthUnits() - 5, UIScaler.GetBottom(-3), 5, 2);
            ui.SetText(Game.Get().version);
            ui.SetFontSize(UIScaler.GetMediumFont());

            ui = new UIElement();
            ui.SetLocation(1, UIScaler.GetBottom(-3), 8, 2);
            ui.SetText(CommonStringKeys.BACK);
            ui.SetFont(Game.Get().gameType.GetHeaderFont());
            ui.SetFontSize(UIScaler.GetMediumFont());
            ui.SetButton(GameStateManager.MainMenu);
            ui.SetBGColor(BUTTON_BG_COLOR);
            new UIElementBorder(ui);
        }

        public void Exit()
        {
            Application.Quit();
        }
    }
}