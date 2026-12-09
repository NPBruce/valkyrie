using System;
using System.IO;
using System.Linq;
using Assets.Scripts.Content;
using UnityEngine;
using UnityEngine.UI;
using ValkyrieTools;
using Assets.Scripts.UI;

namespace Assets.Scripts.UI.Screens
{

    // First screen which contains game type selection
    // and import controls
    public class GameSelectionScreen
    {
        private static readonly StringKey D2E_NAME = new StringKey("val","D2E_NAME");
        private static readonly StringKey D2E_APP_NOT_FOUND = new StringKey("val", "D2E_APP_NOT_FOUND");

        private static readonly StringKey MOM_NAME = new StringKey("val", "MOM_NAME");
        private static readonly StringKey MOM_APP_NOT_FOUND = new StringKey("val", "MOM_APP_NOT_FOUND");

        private static readonly StringKey IMPORT_GAME_DATA   = new StringKey("val", "IMPORT_GAME_DATA");
        private static readonly StringKey REIMPORT_GAME_DATA = new StringKey("val", "REIMPORT_GAME_DATA");

        private static bool initialLaunchChecked = false;

        public static string ResolveAutoLaunchGame(string rememberSetting, string defaultGame, bool d2eImported, bool momImported)
        {
            if (rememberSetting != "1" || string.IsNullOrEmpty(defaultGame)) return "";
            if (defaultGame == ValkyrieConstants.typeDescent && d2eImported) return ValkyrieConstants.typeDescent;
            if (defaultGame == ValkyrieConstants.typeMom && momImported) return ValkyrieConstants.typeMom;
            return "";
        }

        // Create a menu which will take up the whole screen and have options.  All items are dialog for destruction.
        public GameSelectionScreen(bool allowAutoLaunch = true)
        {
            if (allowAutoLaunch && !initialLaunchChecked)
            {
                initialLaunchChecked = true;
                Game game = Game.Get();
                if (game != null && game.config != null && game.config.data != null)
                {
                    ImportManager.Inspect();
                    string auto = ResolveAutoLaunchGame(
                        game.config.data.Get("UserConfig", "rememberGame"),
                        game.config.data.Get("UserConfig", "defaultGame"),
                        !ImportManager.NeedImport(ValkyrieConstants.typeDescent),
                        !ImportManager.NeedImport(ValkyrieConstants.typeMom));
                    if (auto == ValkyrieConstants.typeDescent)
                    {
                        D2E();
                        return;
                    }
                    if (auto == ValkyrieConstants.typeMom)
                    {
                        MoM();
                        return;
                    }
                }
            }
            Draw();
        }

        public void Draw()
        {
            // This will destroy all
            Destroyer.Destroy();

            Game game = Game.Get();

            game.gameType = new NoGameType();

            ImportManager.Inspect();

            DrawBackdrop();
            DrawBanner();
            DrawVersionLabel(game.version);

            float totalW = UIScaler.GetWidthUnits();
            float cardW = Mathf.Min(19.5f, (totalW - 6f) / 2f);
            float gap = Mathf.Min(2.5f, (totalW - cardW * 2f) / 3f);
            float startX = (totalW - (cardW * 2f + gap)) / 2f;
            float cardH = 10.8f;
            float cardY = UIScaler.GetHeightUnits() - cardH - 4.5f;

            DrawD2ECard(startX, cardY, cardW, cardH);
            DrawMoMCard(startX + cardW + gap, cardY, cardW, cardH);

            DrawExitButton();
            DrawRememberChoiceToggle();
            AttachKeyboardShortcuts();

            // will display a button if a new version is available
            VersionManager.GetLatestVersionAsync(CheckForNewValkyrieVersion);
        }

        private void AttachKeyboardShortcuts()
        {
            GameObject inputObj = new GameObject("GameSelectionInput");
            inputObj.tag = Game.DIALOG;
            inputObj.transform.SetParent(Game.Get().uICanvas.transform);
            GameSelectionInputHandler handler = inputObj.AddComponent<GameSelectionInputHandler>();
            handler.onDescent = delegate { ActivateGame(ValkyrieConstants.typeDescent, D2E); };
            handler.onMom = delegate { ActivateGame(ValkyrieConstants.typeMom, MoM); };
            handler.onExit = Exit;
        }

        private static void ActivateGame(string gameTypeName, Action playAction)
        {
            bool needImport = ImportManager.NeedImport(gameTypeName);
            if (!needImport)
            {
                playAction();
            }
            else if (ImportManager.ImportAvailable(gameTypeName))
            {
                new ContentImportScreen(gameTypeName, true);
            }
        }

        private void DrawBackdrop()
        {
            float totalW = UIScaler.GetWidthUnits();
            float totalH = UIScaler.GetHeightUnits();
            float halfW = totalW / 2f;

            bool d2eReady = !ImportManager.NeedImport(ValkyrieConstants.typeDescent);
            bool momReady = !ImportManager.NeedImport(ValkyrieConstants.typeMom);

            DrawSplitBackground("sprites/GameBackgroundD2E", 0f, halfW, totalH, d2eReady);
            DrawSplitBackground("sprites/GameBackgroundMoM", halfW, totalW - halfW, totalH, momReady);

            // Atmospheric dark vignette scrim over both halves
            UIElement scrim = new UIElement();
            scrim.SetLocation(0f, 0f, totalW, totalH);
            scrim.SetBGColor(new Color(0.03f, 0.04f, 0.06f, 0.42f));
            DisableRaycast(scrim);

            // Subtle center divider between the two worlds
            UIElement divider = new UIElement();
            divider.SetLocation(halfW - 0.04f, 0f, 0.08f, totalH);
            divider.SetBGColor(new Color(1f, 1f, 1f, 0.16f));
            DisableRaycast(divider);
        }

        private static void DrawSplitBackground(string resourcePath, float x, float w, float h, bool ready)
        {
            UIElement panel = new UIElement();
            panel.SetLocation(x, 0f, w, h);
            panel.SetBGColor(Color.black);
            panel.GetTransform().gameObject.AddComponent<RectMask2D>();
            DisableRaycast(panel);

            Texture2D tex = Resources.Load(resourcePath) as Texture2D;
            if (tex == null) return;

            UIElement art = new UIElement(panel.GetTransform());
            art.SetLocation(0f, 0f, w, h);
            art.SetImage(tex, true, AspectRatioFitter.AspectMode.EnvelopeParent);
            art.SetBGColor(ready ? new Color(0.92f, 0.92f, 0.96f, 1f) : new Color(0.38f, 0.40f, 0.44f, 1f));
            DisableRaycast(art);
        }

        private void DrawBanner()
        {
            Game game = Game.Get();
            Texture2D newTex = Resources.Load("sprites/banner") as Texture2D;
            if (newTex == null) return;

            GameObject banner = new GameObject("banner");
            banner.tag = Game.DIALOG;
            banner.transform.SetParent(game.uICanvas.transform);

            float bannerW = 16f;
            float bannerH = 6.0f;
            RectTransform trans = banner.AddComponent<RectTransform>();
            trans.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0.9f * UIScaler.GetPixelsPerUnit(), bannerH * UIScaler.GetPixelsPerUnit());
            trans.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, (UIScaler.GetWidthUnits() - bannerW) * UIScaler.GetPixelsPerUnit() / 2f, bannerW * UIScaler.GetPixelsPerUnit());
            banner.AddComponent<CanvasRenderer>();

            Image image = banner.AddComponent<Image>();
            image.sprite = Sprite.Create(newTex, new Rect(0, 0, newTex.width, newTex.height), Vector2.zero, 1);
            image.preserveAspect = true;
        }

        private static void DrawVersionLabel(string version)
        {
            if (string.IsNullOrEmpty(version)) return;
            UIElement ver = new UIElement();
            ver.SetLocation(UIScaler.GetRight(-8f), 0.7f, 7f, 1.4f);
            ver.SetText("v" + version, new Color(0.75f, 0.8f, 0.88f, 0.85f));
            ver.SetFontSize(UIScaler.GetSmallerFont());
            ver.SetTextAlignment(TextAnchor.MiddleRight);
            ver.SetBGColor(Color.clear);
        }

        private void DrawD2ECard(float x, float y, float w, float h)
        {
            bool needImport = ImportManager.NeedImport(ValkyrieConstants.typeDescent);
            bool importAvailable = ImportManager.ImportAvailable(ValkyrieConstants.typeDescent);
            Color accent = new Color(0.88f, 0.65f, 0.24f, 1f);
            Font titleFont = Resources.Load("Fonts/ColumbusMT") as Font;
            DrawGameCard(
                x, y, w, h,
                D2E_NAME,
                D2E_APP_NOT_FOUND,
                ValkyrieConstants.typeDescent,
                needImport,
                importAvailable,
                accent,
                titleFont,
                delegate { D2E(); });
        }

        private void DrawMoMCard(float x, float y, float w, float h)
        {
            bool needImport = ImportManager.NeedImport(ValkyrieConstants.typeMom);
            bool importAvailable = ImportManager.ImportAvailable(ValkyrieConstants.typeMom);
            Color accent = new Color(0.28f, 0.78f, 0.66f, 1f);
            Font titleFont = Resources.Load("Fonts/MADGaramondPro") as Font;
            DrawGameCard(
                x, y, w, h,
                MOM_NAME,
                MOM_APP_NOT_FOUND,
                ValkyrieConstants.typeMom,
                needImport,
                importAvailable,
                accent,
                titleFont,
                delegate { MoM(); });
        }

        private static void DrawGameCard(
            float x, float y, float w, float h,
            StringKey titleKey,
            StringKey notFoundKey,
            string gameTypeName,
            bool needImport,
            bool importAvailable,
            Color accentColor,
            Font titleFont,
            UnityEngine.Events.UnityAction playAction)
        {
            Color borderColor = needImport ? new Color(0.45f, 0.48f, 0.52f, 0.85f) : accentColor;
            UnityEngine.Events.UnityAction primaryAction = !needImport
                ? playAction
                : (importAvailable ? (UnityEngine.Events.UnityAction)delegate { new ContentImportScreen(gameTypeName, needImport); } : null);

            // Translucent dark glass card over the split backdrop (no duplicate background image)
            UIElement card = new UIElement();
            card.SetLocation(x, y, w, h);
            card.SetBGColor(new Color(0.03f, 0.04f, 0.06f, 0.82f));
            card.GetTransform().gameObject.AddComponent<RectMask2D>();
            DisableRaycast(card);

            // Top accent bar
            UIElement topBar = new UIElement(card.GetTransform());
            topBar.SetLocation(0f, 0f, w, 0.22f);
            topBar.SetBGColor(borderColor);
            DisableRaycast(topBar);

            // Status pill when import is required
            if (needImport)
            {
                UIElement badge = new UIElement(card.GetTransform());
                badge.SetLocation(1.0f, 0.65f, w - 2.0f, 1.5f);
                badge.SetText(importAvailable ? IMPORT_GAME_DATA : notFoundKey, new Color(0.96f, 0.78f, 0.35f));
                badge.SetFontSize(UIScaler.GetSmallerFont());
                badge.SetBGColor(new Color(0.05f, 0.06f, 0.08f, 0.9f));
                DisableRaycast(badge);
                new UIElementBorder(badge, new Color(0.96f, 0.78f, 0.35f, 0.65f));
            }

            // Game Title (best-fit + truncated so long titles never collide with buttons)
            float titleY = needImport ? 2.4f : 0.8f;
            UIElement title = new UIElement(card.GetTransform());
            title.SetLocation(1.0f, titleY, w - 2.0f, 2.6f);
            title.SetText(titleKey, needImport ? new Color(0.76f, 0.78f, 0.82f) : Color.white);
            if (titleFont != null) title.SetFont(titleFont);
            title.SetFontSize(UIScaler.GetMediumFont());
            title.SetTextOutline(Color.black, 2);
            title.SetBGColor(Color.clear);
            ConfigureTitleFit(title);
            DisableRaycast(title);

            // Primary CTA button (Start or Import)
            float btnW = w - 3.2f;
            float primaryY = h - 4.7f;
            UIElement primaryBtn = new UIElement(card.GetTransform());
            primaryBtn.SetLocation(1.6f, primaryY, btnW, 2.2f);
            if (!needImport)
            {
                Color fill = new Color(accentColor.r * 0.24f, accentColor.g * 0.24f, accentColor.b * 0.24f, 0.94f);
                primaryBtn.SetText(new StringKey("val", "START"), Color.white);
                primaryBtn.SetFontSize(UIScaler.GetMediumFont());
                if (titleFont != null) primaryBtn.SetFont(titleFont);
                primaryBtn.SetButton(playAction);
                primaryBtn.SetBGColor(fill);
                ApplyButtonHoverTint(primaryBtn, fill, accentColor);
                new UIElementBorder(primaryBtn, accentColor);
            }
            else
            {
                Color fill = new Color(0.14f, 0.14f, 0.16f, 0.92f);
                primaryBtn.SetText(IMPORT_GAME_DATA, importAvailable ? Color.white : Color.grey);
                primaryBtn.SetFontSize(UIScaler.GetMediumFont());
                if (importAvailable)
                {
                    primaryBtn.SetButton(primaryAction);
                    ApplyButtonHoverTint(primaryBtn, fill, new Color(0.32f, 0.34f, 0.38f, 0.96f));
                }
                primaryBtn.SetBGColor(fill);
                new UIElementBorder(primaryBtn, borderColor);
            }

            // Secondary Reimport button
            if (!needImport)
            {
                Color reimportFill = new Color(0.05f, 0.06f, 0.08f, 0.9f);
                UIElement importBtn = new UIElement(card.GetTransform());
                importBtn.SetLocation(1.6f, h - 2.15f, btnW, 1.55f);
                importBtn.SetText(REIMPORT_GAME_DATA, new Color(0.82f, 0.85f, 0.9f));
                importBtn.SetFontSize(UIScaler.GetSmallerFont());
                importBtn.SetButton(delegate { new ContentImportScreen(gameTypeName, needImport); });
                importBtn.SetBGColor(reimportFill);
                ApplyButtonHoverTint(importBtn, reimportFill, new Color(0.16f, 0.19f, 0.24f, 0.95f));
                new UIElementBorder(importBtn, new Color(1f, 1f, 1f, 0.25f));
            }

            new UIElementBorder(card, borderColor);
        }

        private static void ConfigureTitleFit(UIElement element)
        {
            Text t = element.GetTransform().GetComponentInChildren<Text>();
            if (t == null) return;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = Mathf.Max(10, UIScaler.GetSmallerFont());
            t.resizeTextMaxSize = UIScaler.GetMediumFont();
        }

        private static void DisableRaycast(UIElement element)
        {
            foreach (Graphic g in element.GetTransform().GetComponentsInChildren<Graphic>(true))
            {
                g.raycastTarget = false;
            }
        }

        private static void ApplyButtonHoverTint(UIElement element, Color normalColor, Color highlightColor)
        {
            Button btn = element.GetTransform().GetComponent<Button>();
            if (btn != null)
            {
                ColorBlock cb = btn.colors;
                cb.normalColor = normalColor;
                cb.highlightedColor = highlightColor;
                cb.pressedColor = highlightColor * 0.85f;
                cb.colorMultiplier = 1f;
                btn.colors = cb;
            }

            // Prevent child Text's duplicate Button from intercepting hover/click raycasts
            foreach (Text t in element.GetTransform().GetComponentsInChildren<Text>(true))
            {
                t.raycastTarget = false;
            }
        }

        private void DrawRememberChoiceToggle()
        {
            Game game = Game.Get();
            bool remember = game != null && game.config != null && game.config.data != null &&
                            game.config.data.Get("UserConfig", "rememberGame") == "1";
            Color fill = remember ? new Color(0.08f, 0.14f, 0.12f, 0.92f) : new Color(0.05f, 0.06f, 0.08f, 0.9f);
            Color border = remember ? new Color(0.35f, 0.85f, 0.7f, 0.9f) : new Color(1f, 1f, 1f, 0.28f);

            UIElement ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-7.5f), UIScaler.GetBottom(-3), 15f, 2f);
            ui.SetText("Remember Choice: " + (remember ? "ON" : "OFF"), remember ? Color.white : new Color(0.8f, 0.84f, 0.9f));
            ui.SetFontSize(UIScaler.GetSmallerFont());
            ui.SetButton(delegate
            {
                if (game == null || game.config == null || game.config.data == null) return;
                bool next = !remember;
                game.config.data.Add("UserConfig", "rememberGame", next ? "1" : "0");
                game.config.Save();
                Draw();
            });
            ui.SetBGColor(fill);
            ApplyButtonHoverTint(ui, fill, new Color(0.16f, 0.22f, 0.26f, 0.95f));
            new UIElementBorder(ui, border);
        }

        private void DrawExitButton()
        {
            Color exitFill = new Color(0.10f, 0.02f, 0.03f, 0.9f);
            UIElement ui = new UIElement();
            ui.SetLocation(1, UIScaler.GetBottom(-3), 8, 2);
            ui.SetText(CommonStringKeys.EXIT, Color.red);
            ui.SetFontSize(UIScaler.GetMediumFont());
            ui.SetButton(Exit);
            ui.SetBGColor(exitFill);
            ApplyButtonHoverTint(ui, exitFill, new Color(0.32f, 0.06f, 0.08f, 0.95f));
            new UIElementBorder(ui, new Color(0.85f, 0.22f, 0.22f, 0.9f));
        }

        private class GameSelectionInputHandler : MonoBehaviour
        {
            public Action onDescent;
            public Action onMom;
            public Action onExit;

            private void Update()
            {
                if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
                {
                    onDescent?.Invoke();
                }
                else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
                {
                    onMom?.Invoke();
                }
                else if (Input.GetKeyDown(KeyCode.Escape))
                {
                    onExit?.Invoke();
                }
            }
        }

        public void D2E()
        {
            ValkyrieDebug.Log("INFO: Start game as D2E");

            if (!ImportManager.NeedImport(ValkyrieConstants.typeDescent))
            {
                Game game = Game.Get();
                if (game.config != null && game.config.data != null)
                {
                    game.config.data.Add("UserConfig", "defaultGame", ValkyrieConstants.typeDescent);
                    game.config.Save();
                }

                game.gameType = new D2EGameType();


                // Clean up any old localization
                LocalizationRead.RemoveDictionary("ffg");
                LocalizationRead.RemoveDictionary("csh");
                // Clean up texture cache
                if (ContentData.textureCache != null) ContentData.textureCache.Clear();

                // Load localization before content
                loadLocalization();

                // Loading list of content - doing this later is not required
                ContentLoader.GetContentData(game);

                // Download quests list
                game.questsList = new QuestsManager();
                game.remoteContentPackManager = new RemoteContentPackManager();
                game.roundControl = new RoundController();
                Texture2D cursor = Resources.Load("sprites/CursorD2E") as Texture2D;
                Cursor.SetCursor(cursor, Vector2.zero, CursorMode.Auto);

                GameStateManager.MainMenu();
            }
        }

        // Start game as MoM
        public void MoM()
        {
            ValkyrieDebug.Log("INFO: Start game as MoM");

            if (!ImportManager.NeedImport(ValkyrieConstants.typeMom))
            {

                Game game = Game.Get();
                if (game.config != null && game.config.data != null)
                {
                    game.config.data.Add("UserConfig", "defaultGame", ValkyrieConstants.typeMom);
                    game.config.Save();
                }
                game.gameType = new MoMGameType();

                // Clean up any old localization
                LocalizationRead.RemoveDictionary("ffg");
                LocalizationRead.RemoveDictionary("csh");
                // Clean up texture cache
                if (ContentData.textureCache != null) ContentData.textureCache.Clear();

                // Load localization before content
                loadLocalization();

                // Loading list of content - doing this later is not required
                ContentLoader.GetContentData(game);
                // Check if we found anything
                if (game.cd.GetPacks().Count == 0)
                {
                    ValkyrieDebug.Log("Error: Failed to find any content packs, please check that you have them present in: " + game.gameType.DataDirectory() + Environment.NewLine);
                    Application.Quit();
                }

                // Download quests list
                game.questsList = new QuestsManager();
                game.remoteContentPackManager = new RemoteContentPackManager();
                // MoM also has a special reound controller
                game.roundControl = new RoundControllerMoM();
                Texture2D cursor = Resources.Load("sprites/CursorMoM") as Texture2D;
                Cursor.SetCursor(cursor, Vector2.zero, CursorMode.Auto);

                GameStateManager.MainMenu();
            }
        }

        /// <summary>
        /// After selecting game, we load the localization file.
        /// Deppends on the gameType selected.
        /// There are two Localization files from ffg, one for D2E and one for MoM
        /// </summary>
        private void loadLocalization()
        {
            // After content import, we load the localization file
            if (LocalizationRead.selectDictionary("ffg") == null)
            {
                DictionaryI18n ffgDict = new DictionaryI18n();
                var localizationFilesRaw = Directory.GetFiles(ContentData.ImportPath() + "/text", "Localization_*.txt");
                var localizationFiles = localizationFilesRaw.Where(x => !Path.GetFileName(x).Any(char.IsDigit));

                foreach (string file in localizationFiles)
                {
                    ffgDict.AddDataFromFile(file);
                }
                LocalizationRead.AddDictionary("ffg", ffgDict);

                // CoSH used for Dunwich Horror data
                DictionaryI18n cshDict = new DictionaryI18n();
                foreach (string file in Directory.GetFiles(ContentData.ImportPath() + "/text", "SCENARIO_CULT_OF_SENTINEL_HILL_MAD22_*.txt"))
                {
                    cshDict.AddDataFromFile(file);
                }
                LocalizationRead.AddDictionary("csh", cshDict);

                var game = Game.Get();
                foreach (var packInfo in game.config.GetPackLanguages(game.gameType.TypeName())
                    .Where(kv => !string.IsNullOrWhiteSpace(kv.Value)))
                {
                    LocalizationRead.SetGroupTranslationLanguage(packInfo.Key, packInfo.Value);
                }
            }
        }

        // Exit Valkyrie
        public void Exit()
        {
            ValkyrieDebug.Log("INFO: Leaving Valkyrie");

            Application.Quit();
        }

        public void CheckForNewValkyrieVersion()
        {
            StringKey NEW_VERSION_AVAILABLE = new StringKey("val", "NEW_VERSION_AVAILABLE");

            if ( VersionManager.VersionNewer(Game.Get().version, VersionManager.online_version) )
            {
                float string_width = 0f;
                UIElement ui = new UIElement();
                ui.SetText(NEW_VERSION_AVAILABLE, Color.green);
                string_width = ui.GetStringWidth(NEW_VERSION_AVAILABLE, UIScaler.GetMediumFont());
                ui.SetLocation(UIScaler.GetRight() - 3 - string_width, UIScaler.GetBottom(-3), string_width + 2, 2);
                ui.SetText(NEW_VERSION_AVAILABLE, Color.green);
                ui.SetFontSize(UIScaler.GetMediumFont());
                ui.SetButton(delegate { GotoWebBrowser(VersionManager.GetlatestReleaseURL()); } );
                ui.SetBGColor(new Color(0, 0.03f, 0f));
                new UIElementBorder(ui, Color.green);
            }
        }

        // Open link and quit Valkyrie
        private void GotoWebBrowser(string url)
        {
            ValkyrieDebug.Log("INFO: Accessing new version");

            Application.OpenURL(url);

            Application.Quit();
        }

    }

}
