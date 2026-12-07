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

        // Create a menu which will take up the whole screen and have options.  All items are dialog for destruction.
        public GameSelectionScreen()
        {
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
            float cardY = 8.0f;
            float cardH = Mathf.Max(14f, UIScaler.GetHeightUnits() - cardY - 4.0f);

            DrawD2ECard(startX, cardY, cardW, cardH);
            DrawMoMCard(startX + cardW + gap, cardY, cardW, cardH);

            DrawExitButton();

            // will display a button if a new version is available
            VersionManager.GetLatestVersionAsync(CheckForNewValkyrieVersion);
        }

        private void DrawBackdrop()
        {
            float totalW = UIScaler.GetWidthUnits();
            float totalH = UIScaler.GetHeightUnits();
            float halfW = totalW / 2f;

            DrawSplitBackground("sprites/GameBackgroundD2E", 0f, halfW, totalH);
            DrawSplitBackground("sprites/GameBackgroundMoM", halfW, totalW - halfW, totalH);

            // Atmospheric dark vignette scrim over both halves
            UIElement scrim = new UIElement();
            scrim.SetLocation(0f, 0f, totalW, totalH);
            scrim.SetBGColor(new Color(0.03f, 0.04f, 0.06f, 0.62f));

            // Subtle center divider between the two worlds
            UIElement divider = new UIElement();
            divider.SetLocation(halfW - 0.04f, 0f, 0.08f, totalH);
            divider.SetBGColor(new Color(1f, 1f, 1f, 0.14f));
        }

        private static void DrawSplitBackground(string resourcePath, float x, float w, float h)
        {
            UIElement panel = new UIElement();
            panel.SetLocation(x, 0f, w, h);
            panel.SetBGColor(Color.black);
            panel.GetTransform().gameObject.AddComponent<RectMask2D>();

            Texture2D tex = Resources.Load(resourcePath) as Texture2D;
            if (tex == null) return;

            UIElement art = new UIElement(panel.GetTransform());
            art.SetLocation(0f, 0f, w, h);
            art.SetImage(tex, true, AspectRatioFitter.AspectMode.EnvelopeParent);
            art.SetBGColor(new Color(0.85f, 0.85f, 0.9f, 1f));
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
                "sprites/GameBackgroundD2E",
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
                "sprites/GameBackgroundMoM",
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
            string bgResource,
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

            // Card outer container (clipped)
            UIElement card = new UIElement();
            card.SetLocation(x, y, w, h);
            card.SetBGColor(new Color(0.05f, 0.06f, 0.08f, 0.95f));
            card.GetTransform().gameObject.AddComponent<RectMask2D>();

            // Card key-art background
            Texture2D tex = Resources.Load(bgResource) as Texture2D;
            if (tex != null)
            {
                UIElement art = new UIElement(card.GetTransform());
                art.SetLocation(0f, 0f, w, h);
                art.SetImage(tex, true, AspectRatioFitter.AspectMode.EnvelopeParent);
                art.SetBGColor(needImport ? new Color(0.42f, 0.44f, 0.48f, 1f) : new Color(0.95f, 0.95f, 0.98f, 1f));
                if (!needImport)
                {
                    art.SetButton(playAction);
                    ApplyButtonHoverTint(art, Color.white, new Color(1.08f, 1.08f, 1.08f, 1f));
                }
            }

            // Lower scrim for crisp typography & controls
            float scrimY = h * 0.42f;
            UIElement lowerScrim = new UIElement(card.GetTransform());
            lowerScrim.SetLocation(0f, scrimY, w, h - scrimY);
            lowerScrim.SetBGColor(new Color(0.03f, 0.04f, 0.06f, 0.84f));

            // Top accent bar
            UIElement topBar = new UIElement(card.GetTransform());
            topBar.SetLocation(0f, 0f, w, 0.22f);
            topBar.SetBGColor(borderColor);

            // Status pill in top-left of card
            if (needImport)
            {
                UIElement badge = new UIElement(card.GetTransform());
                badge.SetLocation(0.8f, 0.8f, w - 1.6f, 1.8f);
                badge.SetText(importAvailable ? IMPORT_GAME_DATA : notFoundKey, new Color(0.96f, 0.78f, 0.35f));
                badge.SetFontSize(UIScaler.GetSmallerFont());
                badge.SetBGColor(new Color(0.04f, 0.05f, 0.07f, 0.86f));
                new UIElementBorder(badge, new Color(0.96f, 0.78f, 0.35f, 0.65f));
            }

            // Game Title
            UIElement title = new UIElement(card.GetTransform());
            title.SetLocation(1.0f, scrimY + 0.5f, w - 2.0f, 3.4f);
            title.SetText(titleKey, needImport ? new Color(0.76f, 0.78f, 0.82f) : Color.white);
            if (titleFont != null) title.SetFont(titleFont);
            title.SetFontSize(UIScaler.GetLargeFont());
            title.SetTextOutline(Color.black, 2);
            title.SetBGColor(Color.clear);

            // Primary CTA button (Play or Import)
            float btnW = w - 3.2f;
            float primaryY = h - 5.4f;
            UIElement primaryBtn = new UIElement(card.GetTransform());
            primaryBtn.SetLocation(1.6f, primaryY, btnW, 2.4f);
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
                primaryBtn.SetButton(delegate { new ContentImportScreen(gameTypeName, needImport); });
                primaryBtn.SetBGColor(fill);
                new UIElementBorder(primaryBtn, borderColor);
            }

            // Secondary Import / Reimport button
            if (!needImport)
            {
                UIElement importBtn = new UIElement(card.GetTransform());
                importBtn.SetLocation(1.6f, h - 2.5f, btnW, 1.7f);
                importBtn.SetText(REIMPORT_GAME_DATA, new Color(0.82f, 0.85f, 0.9f));
                importBtn.SetFontSize(UIScaler.GetSmallerFont());
                importBtn.SetButton(delegate { new ContentImportScreen(gameTypeName, needImport); });
                importBtn.SetBGColor(new Color(0.05f, 0.06f, 0.08f, 0.9f));
                new UIElementBorder(importBtn, new Color(1f, 1f, 1f, 0.25f));
            }

            new UIElementBorder(card, borderColor);
        }

        private static void ApplyButtonHoverTint(UIElement element, Color normalColor, Color highlightColor)
        {
            Button btn = element.GetTransform().GetComponent<Button>();
            if (btn == null) return;
            ColorBlock cb = btn.colors;
            cb.normalColor = normalColor;
            cb.highlightedColor = highlightColor;
            cb.pressedColor = highlightColor * 0.85f;
            cb.colorMultiplier = 1f;
            btn.colors = cb;
        }

        private void DrawExitButton()
        {
            UIElement ui = new UIElement();
            ui.SetLocation(1, UIScaler.GetBottom(-3), 8, 2);
            ui.SetText(CommonStringKeys.EXIT, Color.red);
            ui.SetFontSize(UIScaler.GetMediumFont());
            ui.SetButton(Exit);
            ui.SetBGColor(new Color(0.10f, 0.02f, 0.03f, 0.9f));
            new UIElementBorder(ui, new Color(0.85f, 0.22f, 0.22f, 0.9f));
        }

        public void D2E()
        {
            ValkyrieDebug.Log("INFO: Start game as D2E");

            if (!ImportManager.NeedImport(ValkyrieConstants.typeDescent))
            {
                Game game = Game.Get();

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
