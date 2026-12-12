using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Content;
using UnityEngine;
using UnityEngine.UI;
using ValkyrieTools;

namespace Assets.Scripts.UI.Screens
{
    // Class for content (expansions) selection page
    public class ContentSelectScreen
    {
        private const int LARGE_FONT_LIMIT = 32;

        private StringKey SELECT_EXPANSION = new StringKey("val", "SELECT_EXPANSION");
        private static readonly StringKey SELECT_EXPANSION_CUSTOM = new StringKey("val", "CONTENTPACK_CATEGORY_CUSTOM");
        private static readonly StringKey CONTENTPACK_DOWNLOAD = new StringKey("val", "CONTENTPACK_DOWNLOAD");

        public Game game;

        // List of expansions selected by ID
        public List<string> selected;

        public Dictionary<string, List<UIElement>> buttons;
        public Dictionary<string, UIElement> languageButtons;
        private static readonly StringKey DEFAULT_LANGUAGE_KEY = CommonStringKeys.BASE;

        // Create page
        public ContentSelectScreen()
        {
            // Clean everything up
            Destroyer.Destroy();
            game = Game.Get();

            if (game.cd.Count<PackTypeData>() > 1)
            {
                DrawTypeList();
            }
            else
            {
                DrawList("");
            }
        }

        public void DrawTypeList()
        {
            Destroyer.Dialog();
            UIThemeSprites.AddScreenBackdrop();

            float totalW = UIScaler.GetWidthUnits();
            float panelW = Mathf.Min(41.0f, totalW - 4.0f);
            float panelH = 24.0f;
            float panelX = (totalW - panelW) * 0.5f;
            float panelY = 1.8f;

            Assets.Scripts.UI.Widgets.UIWidgets.Panel(panelX, panelY, panelW, panelH, SELECT_EXPANSION.Translate());

            string typeIdCustom = RemoteContentPackManager.GetCustomCategory();
            var categories = new List<(string id, string name, string img, bool custom)>();
            foreach (PackTypeData type in game.cd.Values<PackTypeData>())
            {
                string typeId = type.sectionName.Substring(ValkyrieConstants.PackType.Length);
                if (typeId.Equals(typeIdCustom, StringComparison.OrdinalIgnoreCase)) continue;
                categories.Add((typeId, type.name != null ? type.name.ToString() : null, type.image, false));
            }
            categories.Add((typeIdCustom, string.Empty, "sprites/CustomContentPackIcon", true));

            float rowH = 3.6f;
            float rowGap = 0.65f;
            float contentH = categories.Count * rowH + Mathf.Max(0, categories.Count - 1) * rowGap;

            var grid = new Assets.Scripts.UI.Widgets.UIWidgetGrid(panelX, panelY, panelW, panelH, columns: 1, rowGap: rowGap);
            float footerY = grid.CenterContentAndFooter(contentHeight: contentH, footerHeight: 2.2f, footerGap: 1.2f);

            foreach (var cat in categories)
            {
                Assets.Scripts.UI.Widgets.UIWidgetCell cell = grid.NextCell(0, rowH);
                CreatePackTypeRow(cell, cat.id, cat.name, cat.img, cat.custom);
            }

            float center = panelX + panelW * 0.5f;
            float btnW = 11.4f;
            float btnGap = 1.2f;
            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                center - btnW - btnGap * 0.5f,
                footerY,
                btnW,
                2.2f,
                CommonStringKeys.BACK.Translate(),
                Quit,
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Destructive);
            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                center + btnGap * 0.5f,
                footerY,
                btnW,
                2.2f,
                CONTENTPACK_DOWNLOAD.Translate(),
                ContentSelectDownload,
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Primary);
        }

        private void CreatePackTypeRow(
            Assets.Scripts.UI.Widgets.UIWidgetCell cell,
            string typeId,
            string typeName,
            string image,
            bool isCustom)
        {
            Texture2D tex = isCustom
                ? Resources.Load("sprites/CustomContentPackIcon") as Texture2D
                : ContentData.FileToTexture(image);

            float iconSize = cell.H - 0.4f;
            float btnX = cell.X + iconSize + 0.8f;
            float btnW = cell.W - iconSize - 0.8f;
            string label = string.IsNullOrWhiteSpace(typeName)
                ? SELECT_EXPANSION_CUSTOM.Translate()
                : new StringKey(typeName).Translate();

            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                btnX,
                cell.Y,
                btnW,
                cell.H,
                label,
                delegate { DrawList(typeId); },
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

            if (tex != null)
            {
                UIElement icon = new UIElement();
                icon.SetLocation(cell.X, cell.Y + 0.2f, iconSize, iconSize);
                icon.SetImage(tex);
                icon.SetButton(delegate { DrawList(typeId); });
                new UIElementBorder(icon, UITheme.Current.BorderDefault);
            }
        }


        // Draw the expansions on the screen, highlighting those that are enabled
        public void DrawList(string type = "")
        {
            // Clean up
            Destroyer.Dialog();
            UIThemeSprites.AddScreenBackdrop();
            // Initialise selected list
            selected = new List<string>();

            // Fetch which packs are selected from the current config (items under [Packs])
            foreach (var pack in game.config.GetPacks(game.gameType.TypeName()))
            {
                selected.Add(pack);
            }

            // Draw a header
            Assets.Scripts.UI.Widgets.UIWidgets.SectionHeader(2f, 1f, UIScaler.GetWidthUnits() - 4f, 2f, SELECT_EXPANSION.Translate(), isMainBanner: true);

            UIElementScrollVertical scrollArea = new UIElementScrollVertical();
            scrollArea.SetLocation(1, 4, UIScaler.GetWidthUnits() - 2, 22);
            new UIElementBorder(scrollArea);

            buttons = new Dictionary<string, List<UIElement>>();
            languageButtons = new Dictionary<string, UIElement>();
            // Start here
            float offset = 0.5f;
            bool left = true;
            var packLanguages = game.config.GetPackLanguages(game.gameType.TypeName());
            // Note this is currently unordered
            var allPacks = game.cd.allPacks;
            foreach (ContentPack cp in allPacks)
            {
                // If the id is "" this is base content and can be ignored
                if (cp.id.Length > 0 && cp.type.Equals(type))
                {
                    string id = cp.id;
                    buttons.Add(id, new List<UIElement>());
                    Color bgColor = Color.white;
                    string baseContentPackId = game.gameType.BaseContentPackId();
                    bool isBaseContentPack = baseContentPackId.Equals(id);

                    if (!isBaseContentPack && !selected.Contains(id))
                    {
                        bgColor = new Color(0.3f, 0.3f, 0.3f);
                    }

                    // Create a sprite with the pack's image
                    Texture2D tex = ContentData.FileToTexture(cp.image);
                    UIElement ui = new UIElement(scrollArea.GetScrollTransform());
                    if (left)
                    {
                        ui.SetLocation(1, offset, 6, 6);
                    }
                    else
                    {
                        ui.SetLocation(UIScaler.GetWidthUnits() - 10, offset, 6, 6);
                    }

                    ui.SetImage(tex);
                    ui.SetButton(delegate { Select(id); });
                    ui.SetBGColor(bgColor);
                    new UIElementBorder(ui);
                    buttons[id].Add(ui);


                    ui = new UIElement(scrollArea.GetScrollTransform());
                    if (left)
                    {
                        ui.SetLocation(7, offset + 1.5f, UIScaler.GetWidthUnits() - 19, 3);
                    }
                    else
                    {
                        ui.SetLocation(9, offset + 1.5f, UIScaler.GetWidthUnits() - 20, 3);
                    }

                    ui.SetBGColor(bgColor);
                    ui.SetButton(delegate { Select(id); });
                    buttons[id].Add(ui);

                    int text_font_size = (int)(UIScaler.GetMediumFont() * 0.9f);

                    ui = new UIElement(scrollArea.GetScrollTransform());
                    if (left)
                    {
                        ui.SetLocation(8, offset + 1.5f, UIScaler.GetWidthUnits() - 19, 3);
                    }
                    else
                    {
                        ui.SetLocation(10, offset + 1.5f, UIScaler.GetWidthUnits() - 20, 3);
                    }

                    ui.SetBGColor(bgColor);
                    ui.SetText(game.cd.GetContentName(id), Color.black);
                    ui.SetTextAlignment(TextAnchor.MiddleLeft);
                    ui.SetFontSize(ui.GetText().Length > LARGE_FONT_LIMIT
                        ? UIScaler.GetSmallFont()
                        : UIScaler.GetMediumFont());
                    ui.SetFontSize(text_font_size);
                    ui.SetButton(delegate { Select(id); });
                    buttons[id].Add(ui);

                    float text_width = ui.GetStringWidth() + 0.5f;
                    ui = new UIElement(scrollArea.GetScrollTransform());
                    if (left)
                    {
                        ui.SetLocation(8 + text_width, offset + 1.5f, UIScaler.GetWidthUnits() - 19 - text_width, 3);
                    }
                    else
                    {
                        ui.SetLocation(10 + text_width, offset + 1.5f, UIScaler.GetWidthUnits() - 20 - text_width, 3);
                    }

                    ui.SetBGColor(bgColor);
                    if (isBaseContentPack)
                    {
                         ui.SetText("(" + CommonStringKeys.REQUIRED.Translate() + ")", Color.red);
                    }
                    else 
                    {
                         ui.SetText("(" + game.cd.GetContentAcronym(id) + ")", Color.black);
                    }
                    ui.SetTextAlignment(TextAnchor.MiddleLeft);
                    ui.SetFont(game.gameType.GetSymbolFont());
                    ui.SetFontSize(text_font_size);
                    ui.SetButton(delegate { Select(id); });
                    buttons[id].Add(ui);


                    packLanguages.TryGetValue(id, out string packLanguage);
                    ui = new UIElement(scrollArea.GetScrollTransform());
                    ui.SetLocation(UIScaler.GetWidthUnits() - 17, offset + 2.5f, 5, 1);
                    ui.SetBGColor(Color.black);
                    ui.SetText(string.IsNullOrWhiteSpace(packLanguage) ? DEFAULT_LANGUAGE_KEY.Translate() : packLanguage, Color.white);
                    ui.SetTextAlignment(TextAnchor.MiddleCenter);
                    ui.SetFont(game.gameType.GetSymbolFont());
                    ui.SetFontSize(UIScaler.GetSmallFont());
                    ui.SetButton(delegate { SelectLanguage(id, type); });
                    new UIElementBorder(ui, Color.black, 0.1f);
                    new UIElementBorder(ui, Color.white);
                    languageButtons.Add(id, ui);

                    left = !left;
                    offset += 4f;
                }
            }

            scrollArea.SetScrollSize(offset + 2.5f);

            DrawBackButtonContentListPage();
        }

        private UIElement DrawBackButtonContentListPage()
        {
            UnityEngine.Events.UnityAction backAction = game.cd.Count<PackTypeData>() > 1
                ? (UnityEngine.Events.UnityAction)DrawTypeList
                : (UnityEngine.Events.UnityAction)Quit;
            return Assets.Scripts.UI.Widgets.UIWidgets.Button(
                1,
                UIScaler.GetBottom(-3),
                8,
                2,
                CommonStringKeys.BACK.Translate(),
                backAction,
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Destructive);
        }

        private void SelectLanguage(string id, string type)
        {
            UIWindowSelectionList select = new UIWindowSelectionList(
                delegate(string val) { UpdateLanguage(id, val, type); }, CommonStringKeys.CHOOSE_LANGUAGE, true);

            select.AddItem(DEFAULT_LANGUAGE_KEY);
            foreach (var s in OptionsScreen.ENABLED_LANGS)
            {
                select.AddItem(s);
            }

            select.Draw();
        }

        private void UpdateLanguage(string id, string val, string type)
        {
            if (val == DEFAULT_LANGUAGE_KEY.key)
            {
                val = "";
            }

            // Cancel button
            if (val != null)
            {
                game.config.AddPack(game.gameType.TypeName(), id, val);
            }

            DrawList(type);
        }

        public static void Quit()
        {
            GameStateManager.MainMenu();
        }

        public static void ContentSelectDownload()
        {
            ValkyrieDebug.Log("INFO: Accessing content select download screen");

            new ContentSelectDownloadScreen();
        }

        public void Update()
        {
            var packs = game.config.GetPacks(game.gameType.TypeName());
            foreach (KeyValuePair<string, List<UIElement>> kv in buttons)
            {
                foreach (UIElement ui in kv.Value)
                {
                    if (packs.Contains(kv.Key))
                    {
                        ui.SetBGColor(Color.white);
                    }
                    else
                    {
                        ui.SetBGColor(new Color(0.4f, 0.4f, 0.4f));
                    }
                }
            }

            foreach (KeyValuePair<string, UIElement> kv in languageButtons)
            {
                if (!packs.Contains(kv.Key))
                {
                    kv.Value.SetText(DEFAULT_LANGUAGE_KEY);
                }
            }
        }

        // set a pack as selected by id
        public void Select(string id)
        {
            var packs = game.config.GetPacks(game.gameType.TypeName()).ToSet();
            if (packs.Contains(id))
            {
                string baseContentPackId = game.gameType.BaseContentPackId();
                // Base game content cannot be deselected
                if (baseContentPackId.Equals(id))
                {
                    return;
                }
                game.config.RemovePack(game.gameType.TypeName(), id);
            }
            else
            {
                game.config.AddPack(game.gameType.TypeName(), id);
            }

            Update();
        }
    }
}
