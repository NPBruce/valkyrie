using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Assets.Scripts.Content;
using UnityEngine;
using UnityEngine.Events;
using ValkyrieTools;
using Object = UnityEngine.Object;
using Assets.Scripts.UI;

namespace Assets.Scripts.UI.Screens
{
    // Class for quest selection window
    public class QuestSelectionScreen : MonoBehaviour, IContentImageDrawer
    {
        // List of Quest.QuestData to display (either local or remote)
        List<string> questList = null;

        // Persistent UI Element
        UIElement text_connection_status = null;
        UIElement text_number_of_filtered_scenario = null;
        UIElementScrollVertical scrollArea = null;
        UIElement sortOptionsPopup = null;
        UIElement filtersPopup = null;
        UIElement filter_missing_expansions_text = null;

        // Class to handle async images to display
        ImgAsyncLoader images_list = null;

        // Display coroutine
        Coroutine co_display = null;

        Game game = null;

        // texts
        private readonly StringKey SORT_TITLE = new StringKey("val", "SORT_TITLE");
        private readonly StringKey SORT_SELECT_CRITERIA = new StringKey("val", "SORT_SELECT_CRITERIA");
        private readonly StringKey SORT_SELECT_ORDER = new StringKey("val", "SORT_SELECT_ORDER");
        private readonly StringKey SORT_ASCENDING = new StringKey("val", "SORT_ASCENDING");
        private readonly StringKey SORT_DESCENDING = new StringKey("val", "SORT_DESCENDING");

        private readonly StringKey SORT_BY_AUTHOR = new StringKey("val", "SORT_BY_AUTHOR");
        private readonly StringKey SORT_BY_NAME = new StringKey("val", "SORT_BY_NAME");
        private readonly StringKey SORT_BY_DIFFICULTY = new StringKey("val", "SORT_BY_DIFFICULTY");
        private readonly StringKey SORT_BY_DURATION = new StringKey("val", "SORT_BY_DURATION");
        private readonly StringKey SORT_BY_RATING = new StringKey("val", "SORT_BY_RATING");
        private readonly StringKey SORT_BY_AVERAGE_DURATION = new StringKey("val", "SORT_BY_AVERAGE_DURATION");
        private readonly StringKey SORT_BY_WIN_RATIO = new StringKey("val", "SORT_BY_WIN_RATIO");
        private readonly StringKey SORT_BY_DATE = new StringKey("val", "SORT_BY_DATE");

        private readonly StringKey FILTER_TITLE = new StringKey("val", "FILTER_TITLE");
        private readonly StringKey FILTER_SELECT_LANG = new StringKey("val", "FILTER_SELECT_LANG");
        private readonly StringKey FILTER_MISSING_EXPANSIONS_ON = new StringKey("val", "FILTER_MISSING_EXPANSIONS_ON");
        private readonly StringKey FILTER_MISSING_EXPANSIONS_OFF = new StringKey("val", "FILTER_MISSING_EXPANSIONS_OFF");

        private readonly StringKey MISSING_EXPANSIONS = new StringKey("val", "MISSING_EXPANSIONS");

        private readonly StringKey STATS_NO_AVERAGE_WIN_RATIO = new StringKey("val", "STATS_NO_AVERAGE_WIN_RATIO");
        private readonly StringKey STATS_NO_AVERAGE_DURATION = new StringKey("val", "STATS_NO_AVERAGE_DURATION");
        
        private readonly StringKey SEARCH_BY_NAME = new StringKey("val", "SEARCH_BY_NAME");
        
        private readonly StringKey GO_OFFLINE = new StringKey("val", "GO_OFFLINE");
        private readonly StringKey GO_ONLINE = new StringKey("val", "GO_ONLINE");
        private readonly StringKey DOWNLOAD_ONGOING = new StringKey("val", "DOWNLOAD_ONGOING");
        private readonly StringKey OFFLINE_DUE_TO_ERROR = new StringKey("val", "OFFLINE_DUE_TO_ERROR");

        private readonly StringKey QUEST_LOAD_ERROR_TITLE = new StringKey("val", "QUEST_LOAD_ERROR_TITLE");
        private readonly StringKey QUEST_LOAD_ERROR_CANNOT_OPEN = new StringKey("val", "QUEST_LOAD_ERROR_CANNOT_OPEN");
        private readonly StringKey QUEST_LOAD_ERROR_DETAIL = new StringKey("val", "QUEST_LOAD_ERROR_DETAIL");
        private readonly StringKey QUEST_LOAD_ERROR_REDOWNLOAD = new StringKey("val", "QUEST_LOAD_ERROR_REDOWNLOAD");
        private readonly StringKey QUEST_LOAD_ERROR_REPORT = new StringKey("val", "QUEST_LOAD_ERROR_REPORT");
        private readonly StringKey QUEST_LOAD_ERROR_RETURN = new StringKey("val", "QUEST_LOAD_ERROR_RETURN");


        // text colors
        private Color grey_transparent_text_color => UITheme.Current.MutedInk;
        private Color dark_grey_text_color => UITheme.Current.PrimaryInk;
        private Color dark_red_text_color => UITheme.Current.DestructiveInk;

        // filters
        string[] langs = "English,Spanish,French,German,Italian,Portuguese,Polish,Russian,Chinese,Czech,Korean,Japanese,Ukrainian".Split(',');
        Dictionary<string, bool> langs_selected = null;
        bool filter_missing_expansions = false;

        // sort options

        List<SortOption> sort_options_offline = null;
        List<SortOption> sort_options_online = null;

        string sort_criteria = "rating";
        string sort_order = "descending";
        string last_author = "";
        StringKey last_update_info = null;
        SortedDictionary<float, StringKey> nbDays_durationText = null;

        // textures
        Texture2D scroll_paper = null;
        Texture2D picture_shadow = null;
        Texture2D picture_pin = null;
        Texture2D button_download = null;
        Texture2D button_update = null;
        Texture2D button_play = null;
        Texture2D button_no_entry = null;
        Texture2D button_hole = null;
        Texture2D button_search = null;

        // Search
        string searchFilter = "";
        UIElementEditable uiSearchInput = null;

        public void Start()
        {
            game = Game.Get();

            // initialize sort information
            nbDays_durationText = new SortedDictionary<float, StringKey>();
            nbDays_durationText.Add(7, new StringKey("val", "UPDATED_THIS_WEEK"));
            nbDays_durationText.Add(30, new StringKey("val", "UPDATED_THIS_MONTH"));
            nbDays_durationText.Add(90, new StringKey("val", "UPDATED_THIS_TRIMESTER"));
            nbDays_durationText.Add(180, new StringKey("val", "UPDATED_THIS_SEMESTER"));
            nbDays_durationText.Add(356, new StringKey("val", "UPDATED_THIS_YEAR"));
            nbDays_durationText.Add(700, new StringKey("val", "UPDATED_TWO_YEARS_AGO"));
            nbDays_durationText.Add(999999, new StringKey("val", "UPDATE_OLDER_THAN_TWO_YEAR"));

            sort_options_offline = new List<SortOption>();
            sort_options_offline.Add(new SortOption("author", SORT_BY_AUTHOR));
            sort_options_offline.Add(new SortOption("name", SORT_BY_NAME));
            sort_options_offline.Add(new SortOption("difficulty", SORT_BY_DIFFICULTY));
            sort_options_offline.Add(new SortOption("duration", SORT_BY_DURATION));
            sort_options_online = new List<SortOption>();
            sort_options_online.Add(new SortOption("rating", SORT_BY_RATING));
            sort_options_online.Add(new SortOption("date", SORT_BY_DATE));
            sort_options_online.Add(new SortOption("average_win_ratio", SORT_BY_WIN_RATIO));
            sort_options_online.Add(new SortOption("average_duration", SORT_BY_AVERAGE_DURATION));

            // Initialize list of images for asynchronous loading
            images_list = new ImgAsyncLoader(this);

            // preload textures
            scroll_paper = Resources.Load("sprites/scenario_list/scroll_paper") as Texture2D;
            picture_shadow = Resources.Load("sprites/scenario_list/picture_shadow") as Texture2D;
            picture_pin = Resources.Load("sprites/scenario_list/picture_pin") as Texture2D;
            button_hole = Resources.Load("sprites/scenario_list/button_hole") as Texture2D;
            button_download = Resources.Load("sprites/scenario_list/button_download") as Texture2D;
            button_update = Resources.Load("sprites/scenario_list/button_update") as Texture2D;
            button_play = Resources.Load("sprites/scenario_list/button_play") as Texture2D;
            button_no_entry = Resources.Load("sprites/scenario_list/button_no_entry") as Texture2D;
            button_search = Resources.Load("sprites/search") as Texture2D;

            Show();
        }

        public void Show()
        {
            // Reset search filter on screen entry
            searchFilter = "";

            // If a dialog window is open we force it closed (this shouldn't happen)
            foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.DIALOG))
                Destroy(go);

            // Clean up downloader if present
            foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.QUESTUI))
                Destroy(go);

            // Get all user configuration
            Dictionary<string, string> config_values = game.config.data.Get("UserConfig");

            // initalize list of langs
            langs_selected = new Dictionary<string, bool>();
            foreach (string lang in langs)
            {
                // initialize dict
                langs_selected.Add(lang, false);
            }

            // apply lang configuration
            if (config_values.ContainsKey("filterLangs"))
            {
                // saved configuration
                foreach (string lang in config_values["filterLangs"].Split(';'))
                {
                    if (langs_selected.ContainsKey(lang))
                        langs_selected[lang] = true;
                }
            }
            else
            {
                // default configuration
                foreach (string lang in langs)
                {
                    // initialize dict
                    langs_selected[lang] = true;
                }
                langs_selected["Japanese"] = false;
            }

            if (config_values.ContainsKey("filterMissingExpansions"))
            {
                filter_missing_expansions = false;
                bool.TryParse(config_values["filterMissingExpansions"], out filter_missing_expansions);
            }

            UIThemeSprites.AddScreenBackdrop();
            UIThemePalette theme = UITheme.Current;
            float totalW = UIScaler.GetWidthUnits();

            // Heading
            UIElement ui = new UIElement(Game.QUESTUI);
            ui.SetLocation(10f, 0.65f, totalW - 20f, 2.1f);
            ui.SetText(new StringKey("val", "SELECT", game.gameType.QuestName()), theme.PrimaryInk);
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetFontSize(UIScaler.GetLargeFont());
            ui.SetBGColor(Color.clear);

            // Back to menu
            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                1.0f,
                0.7f,
                8.0f,
                1.9f,
                CommonStringKeys.BACK.Translate(),
                delegate { Cancel(); },
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

            UIElement toolbarStrip = new UIElement(Game.QUESTUI);
            toolbarStrip.SetLocation(1.0f, 3.05f, totalW - 2.0f, 1.85f);
            toolbarStrip.SetBGColor(theme.Surface);
            new UIElementBorder(toolbarStrip, theme.BorderDefault);

            // Filtered scenario count
            text_number_of_filtered_scenario = new UIElement(Game.QUESTUI);
            text_number_of_filtered_scenario.SetLocation(1.5f, 3.25f, totalW - 18.5f, 1.45f);
            text_number_of_filtered_scenario.SetText(" ", theme.MutedInk);
            text_number_of_filtered_scenario.SetTextAlignment(TextAnchor.MiddleLeft);
            text_number_of_filtered_scenario.SetFont(Game.Get().gameType.GetHeaderFont());
            text_number_of_filtered_scenario.SetFontSize(UIScaler.GetSmallFont());
            text_number_of_filtered_scenario.SetBGColor(Color.clear);

            float btnSize = 1.65f;
            float gap = 0.35f;
            float toolY = 3.15f;
            float sortX = totalW - 1.0f - btnSize;
            float filterX = sortX - gap - btnSize;
            float reloadX = filterX - gap - btnSize;
            float searchW = 9.6f;
            float searchX = reloadX - gap - searchW;

            ui = CreateToolbarIconButton(filterX, toolY, btnSize, "sprites/filter", delegate { FilterPopup(); }, theme);
            ui = CreateToolbarIconButton(reloadX, toolY, btnSize, "sprites/refresh", delegate { game.questsList.UnloadLocalQuests(); ReloadQuestList(); }, theme);

            uiSearchInput = new UIElementSearchBox(Game.QUESTUI);
            uiSearchInput.SetLocation(searchX, toolY, searchW, btnSize);
            uiSearchInput.SetText(searchFilter);
            uiSearchInput.SetSingleLine();
            uiSearchInput.SetPlaceholder(SEARCH_BY_NAME);
            uiSearchInput.SetButton(delegate { PerformSearch(); });
            new UIElementBorder(uiSearchInput, theme.BorderDefault);

            ui = CreateToolbarIconButton(sortX, toolY, btnSize, "sprites/sort", delegate { SortByPopup(); }, theme);

            // Show offline/online button (or info)
            DrawOnlineModeButton();

            if (co_display != null)
                StopCoroutine(co_display);
            co_display = StartCoroutine(DrawQuestList());
        }

        private void RemoteQuestsListDownload_cb(bool is_available)
        {
            DrawOnlineModeButton();
        }

        private void SetOnlineMode(bool go_online)
        {
            if (go_online)
            {
                ValkyrieDebug.Log("INFO: Set online mode for quests");

                game.questsList.SetMode(QuestsManager.QuestListMode.ONLINE);
            }
            else
            {
                ValkyrieDebug.Log("INFO: Set offline mode for quests");
                game.questsList.SetMode(QuestsManager.QuestListMode.LOCAL);
            }

            DrawOnlineModeButton();
            ReloadQuestList();
        }

        // Show button and initialize the popup
        private void FilterPopup()
        {
            if (sortOptionsPopup != null || filtersPopup != null)
                return;

            // popup background
            filtersPopup = new UIElement();
            filtersPopup.SetLocation(UIScaler.GetHCenter(-21), 3, 42, 24);
            filtersPopup.SetBGColor(Color.black);
            new UIElementBorder(filtersPopup);

            // Title
            UIElement ui = new UIElement(filtersPopup.GetTransform());
            ui.SetLocation(11, 2, 20, 3);
            ui.SetText(FILTER_TITLE);
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetTextAlignment(TextAnchor.MiddleCenter);
            ui.SetFontSize(UIScaler.GetLargeFont());

            // List of flags
            ui = new UIElement(filtersPopup.GetTransform());
            ui.SetLocation(6, 9, 30, 2);
            ui.SetText(FILTER_SELECT_LANG);
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetFontSize(UIScaler.GetMediumFont());

            DrawFlags();

            // Missing expansions checkbox
            filter_missing_expansions_text = new UIElement(filtersPopup.GetTransform());
            filter_missing_expansions_text.SetLocation(2, 15, 38, 2);
            if (filter_missing_expansions)
                filter_missing_expansions_text.SetText(FILTER_MISSING_EXPANSIONS_ON);
            else
                filter_missing_expansions_text.SetText(FILTER_MISSING_EXPANSIONS_OFF);
            filter_missing_expansions_text.SetFont(game.gameType.GetHeaderFont());
            filter_missing_expansions_text.SetFontSize(UIScaler.GetMediumFont());
            filter_missing_expansions_text.SetButton(delegate { SetFilterMissingExpansions(); });

            // OK button closes popup and refresh quest list
            ui = new UIElement(filtersPopup.GetTransform());
            ui.SetLocation(18, 20, 6, 2);
            ui.SetText(CommonStringKeys.OK);
            ui.SetBGColor(new Color(0.03f, 0.0f, 0f));
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetFontSize(UIScaler.GetMediumFont());
            ui.SetButton(delegate { filtersPopup.Destroy(); filtersPopup = null; ReloadQuestList(); });
            new UIElementBorder(ui);
        }

        private void SetFilterMissingExpansions()
        {
            // save filter configuration
            game.config.data.Add("UserConfig", "filterMissingExpansions", (!filter_missing_expansions).ToString());
            game.config.Save();

            // update configuration
            if (filter_missing_expansions)
            {
                filter_missing_expansions = false;
                filter_missing_expansions_text.SetText(FILTER_MISSING_EXPANSIONS_OFF);
            }
            else
            {
                filter_missing_expansions = true;
                filter_missing_expansions_text.SetText(FILTER_MISSING_EXPANSIONS_ON);
            }
        }

        private void PerformSearch()
        {
            if (uiSearchInput == null) return;
            string newFilter = uiSearchInput.GetText().Trim();
            if (newFilter.Equals(searchFilter)) return;
            searchFilter = newFilter;
            ReloadQuestList();
        }

        private static UIElement CreateToolbarIconButton(
            float x,
            float y,
            float size,
            string iconResource,
            UnityAction onClick,
            UIThemePalette theme)
        {
            UIElement btn = new UIElement(Game.QUESTUI);
            btn.SetLocation(x, y, size, size);
            btn.SetButton(onClick);
            btn.SetBGColor(theme.Surface);
            new UIElementBorder(btn, theme.BorderDefault);

            Texture2D tex = Resources.Load(iconResource) as Texture2D;
            if (tex != null)
            {
                UIElement icon = new UIElement(Game.QUESTUI, btn.GetTransform());
                icon.SetLocation(0.2f, 0.2f, size - 0.4f, size - 0.4f);
                icon.SetImage(tex);
                icon.SetButton(onClick);
            }
            return btn;
        }

        private void DrawOnlineModeButton()
        {
            bool border = false;

            if (text_connection_status != null)
                text_connection_status.Destroy();

            UIThemePalette theme = UITheme.Current;
            text_connection_status = new UIElement(Game.QUESTUI);

            if (game.questsList.quest_list_mode == QuestsManager.QuestListMode.ERROR_DOWNLOAD)
            {
                text_connection_status.SetText(OFFLINE_DUE_TO_ERROR, theme.DestructiveInk);
            }
            else if (game.questsList.quest_list_mode == QuestsManager.QuestListMode.DOWNLOADING)
            {
                text_connection_status.SetText(DOWNLOAD_ONGOING, theme.PositiveInk);
                game.questsList.Register_cb_download(RemoteQuestsListDownload_cb);
            }
            else if (game.questsList.quest_list_mode == QuestsManager.QuestListMode.ONLINE)
            {
                text_connection_status.SetText(GO_OFFLINE, theme.DestructiveInk);
                text_connection_status.SetButton(delegate { SetOnlineMode(false); });
                border = true;
            }
            else
            {
                text_connection_status.SetText(GO_ONLINE, theme.PositiveInk);
                text_connection_status.SetButton(delegate { SetOnlineMode(true); });
                border = true;
            }

            float btnW = 8.0f;
            text_connection_status.SetLocation(UIScaler.GetWidthUnits() - btnW - 1.0f, 0.7f, btnW, 1.9f);
            text_connection_status.SetFont(game.gameType.GetHeaderFont());
            text_connection_status.SetFontSize(UIScaler.GetSmallFont());
            text_connection_status.SetTextAlignment(TextAnchor.MiddleCenter);
            if (border)
            {
                var img = text_connection_status.GetRectTransform().GetComponent<UnityEngine.UI.Image>();
                if (img != null)
                {
                    img.sprite = UIThemeSprites.GetButtonSprite();
                    img.type = UnityEngine.UI.Image.Type.Sliced;
                    img.pixelsPerUnitMultiplier = 1.6f;
                    img.color = game.questsList.quest_list_mode == QuestsManager.QuestListMode.ONLINE
                        ? new Color(0.95f, 0.56f, 0.56f, 1f)
                        : Color.white;
                }
            }
            else
            {
                text_connection_status.SetBGColor(Color.clear);
            }
        }

        private void DrawFlags()
        {
            int flagCount = langs_selected.Count;
            const float flag_size = 1.7f;
            const float flag_spacing = 0.3f;
            float totalFlagsWidth = flagCount * flag_size + (flagCount - 1) * flag_spacing;
            float popupWidth = 42f;
            float x_offset = (popupWidth - totalFlagsWidth) / 2f;
            float y_offset = 11f;

            foreach (KeyValuePair<string, bool> k in langs_selected)
            {
                string lang = k.Key;
                bool activated = k.Value;

                UIElement ui = new UIElement(filtersPopup.GetTransform());
                Texture2D flagTex = Resources.Load("sprites/flags/" + lang) as Texture2D;
                ui.SetLocation(x_offset, y_offset, flag_size, flag_size);
                ui.SetImage(flagTex);
                ui.SetButton(delegate { SetFilterLang(lang); });

                if (!activated)
                {
                    ui = new UIElement(filtersPopup.GetTransform());
                    ui.SetLocation(x_offset, y_offset, flag_size, flag_size);
                    ui.SetBGColor(new Color(0, 0, 0, 0.8f));
                    ui.SetButton(delegate { SetFilterLang(lang); });
                }

                x_offset += flag_size + flag_spacing;
            }
        }

        public void DrawPicture(Texture2D texture, UIElement ui_picture_shadow)
        {
            float width_heigth = ui_picture_shadow.GetRectTransform().rect.width / UIScaler.GetPixelsPerUnit();

            // draw picture shadow
            ui_picture_shadow.SetImage(picture_shadow);

            // draw image
            UIElement picture = new UIElement(Game.QUESTLIST, ui_picture_shadow.GetTransform());
            picture.SetLocation(0.30f, 0.30f, width_heigth - 0.6f, width_heigth - 0.6f);
            picture.SetBGColor(Color.clear);
            picture.SetImage(texture);

            // draw pin
            const float pin_width = 1.4f;
            const float pin_height = 1.6f;
            UIElement pin = new UIElement(Game.QUESTLIST, picture.GetTransform());
            pin.SetLocation((width_heigth / 2f) - (pin_width / 1.5f), (-pin_height / 2f), pin_width, pin_height);
            pin.SetBGColor(Color.clear);
            pin.SetImage(picture_pin);
        }


        private void SetFilterLang(string lang)
        {
            // update configuration
            langs_selected[lang] = !langs_selected[lang];

            // count active langs
            string list_langs = "";
            foreach (KeyValuePair<string, bool> ls in langs_selected)
            {
                if (ls.Value) list_langs += ls.Key + ";";
            }

            // ignore last flag deactivation
            if (list_langs.Length == 0)
            {
                langs_selected[lang] = !langs_selected[lang];
                return;
            }

            // save filter configuration
            list_langs = list_langs.Substring(0, list_langs.Length - 1);
            game.config.data.Add("UserConfig", "filterLangs", list_langs);
            game.config.Save();

            // lazy : display new flag on top
            DrawFlags();
        }

        // Initialize the popup
        private void SortByPopup()
        {
            if (sortOptionsPopup != null || filtersPopup != null)
                return;

            // popup background
            sortOptionsPopup = new UIElement();
            sortOptionsPopup.SetLocation(UIScaler.GetHCenter(-21), 3, 42, 24);
            sortOptionsPopup.SetBGColor(Color.black);
            new UIElementBorder(sortOptionsPopup);

            // Title
            UIElement ui = new UIElement(sortOptionsPopup.GetTransform());
            ui.SetLocation(11, 1.5f, 20, 3);
            ui.SetText(SORT_TITLE);
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetTextAlignment(TextAnchor.MiddleCenter);
            ui.SetFontSize(UIScaler.GetLargeFont());

            // Show sort options
            ui = new UIElement(sortOptionsPopup.GetTransform());
            ui.SetLocation(6, 6, 30, 2);
            ui.SetText(SORT_SELECT_CRITERIA);
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetTextAlignment(TextAnchor.MiddleCenter);
            ui.SetFontSize(UIScaler.GetMediumFont());

            DrawSortCriteriaButtons();

            // Show sort options
            ui = new UIElement(sortOptionsPopup.GetTransform());
            ui.SetLocation(6, 14, 30, 2);
            ui.SetText(SORT_SELECT_ORDER);
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetTextAlignment(TextAnchor.MiddleCenter);
            ui.SetFontSize(UIScaler.GetMediumFont());

            DrawSortOrderButtons();

            // OK button closes popup and refresh quest list
            ui = new UIElement(sortOptionsPopup.GetTransform());
            ui.SetLocation(18, 21, 6, 2);
            ui.SetText(CommonStringKeys.OK);
            ui.SetBGColor(new Color(0.03f, 0.0f, 0f));
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetFontSize(UIScaler.GetMediumFont());
            ui.SetButton(delegate { sortOptionsPopup.Destroy(); sortOptionsPopup = null; ReloadQuestList(); });
            new UIElementBorder(ui);
        }


        private void DrawSortCriteriaButtons()
        {
            const float button_size = 9f;
            const float space_between_buttons = 0.8f;
            float x_offset = 1.5f;
            float y_offset = 8.2f;
            int font_size_sort_buttons = (int)(UIScaler.GetMediumFont() * 0.95f);

            // sort type
            UIElement ui = null;

            Color button_color = Color.grey;

            foreach (SortOption s in sort_options_offline)
            {
                button_color = Color.grey;
                if (s.name == sort_criteria)
                    button_color = Color.white;

                // local var required as button is called later with this value
                string local_name = s.name;

                ui = new UIElement(sortOptionsPopup.GetTransform());
                ui.SetLocation(x_offset, y_offset, button_size, 2f);
                ui.SetText(s.button_text, button_color);
                ui.SetFont(Game.Get().gameType.GetHeaderFont());
                ui.SetFontSize(UIScaler.GetMediumFont());
                ui.SetButton(delegate { SetSort(local_name); });
                new UIElementBorder(ui, button_color);

                x_offset += button_size + space_between_buttons;
            }

            y_offset += 2.5f;
            x_offset = 1.5f;

            foreach (SortOption s in sort_options_online)
            {
                button_color = Color.grey;
                if (s.name == sort_criteria)
                    button_color = Color.white;
                if (game.questsList.quest_list_mode != QuestsManager.QuestListMode.ONLINE)
                    button_color = Color.red;

                // local var required as button is called later with this value
                string local_name = s.name;

                ui = new UIElement(sortOptionsPopup.GetTransform());
                ui.SetLocation(x_offset, y_offset, button_size, 2f);
                ui.SetText(s.button_text, button_color);
                ui.SetFont(Game.Get().gameType.GetHeaderFont());
                ui.SetFontSize(font_size_sort_buttons);
                if (game.questsList.quest_list_mode == QuestsManager.QuestListMode.ONLINE)
                    ui.SetButton(delegate { SetSort(local_name); });
                new UIElementBorder(ui, button_color);

                x_offset += button_size + space_between_buttons;
            }
        }


        private void DrawSortOrderButtons()
        {
            const float button_size = 9f;
            const float space_between_buttons = 1f;
            float x_offset = 12f;
            float y_offset = 16f;
            Color ascending_color = Color.white;
            Color descending_color = Color.white;
            int font_size_sort_order_buttons = (int)(UIScaler.GetMediumFont() * 0.95f);

            if (sort_order == "ascending")
                descending_color = Color.grey;
            else
                ascending_color = Color.grey;

            // sort order
            UIElement ui = new UIElement(sortOptionsPopup.GetTransform());
            ui.SetLocation(x_offset, y_offset, button_size, 2f);
            ui.SetText(SORT_ASCENDING, ascending_color);
            ui.SetFont(Game.Get().gameType.GetHeaderFont());
            ui.SetFontSize(font_size_sort_order_buttons);
            ui.SetButton(delegate { sort_order = "ascending"; DrawSortOrderButtons(); SetSort(sort_criteria); });
            new UIElementBorder(ui, ascending_color);

            x_offset += button_size + space_between_buttons;

            ui = new UIElement(sortOptionsPopup.GetTransform());
            ui.SetLocation(x_offset, y_offset, button_size, 2f);
            ui.SetText(SORT_DESCENDING, descending_color);
            ui.SetFont(Game.Get().gameType.GetHeaderFont());
            ui.SetFontSize(font_size_sort_order_buttons);
            ui.SetButton(delegate { sort_order = "descending"; DrawSortOrderButtons(); SetSort(sort_criteria); });
            new UIElementBorder(ui, descending_color);
        }

        private float DrawSortInfo(string key, float offset)
        {
            switch (sort_criteria)
            {
                case "author":
                    string current_author = game.questsList.GetQuestData(key).GetShortAuthor();
                    if (current_author != last_author)
                    {
                        UIElement ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                        ui.SetLocation(1f, offset + 0.4f, UIScaler.GetWidthUnits() - 5f, 2f);
                        ui.SetText(current_author, UITheme.Current.PrimaryInk);
                        ui.SetTextAlignment(TextAnchor.MiddleLeft);
                        ui.SetFont(game.gameType.GetHeaderFont());
                        if (game.gameType.TypeName() == "D2E")
                            ui.SetFontSize((int)(UIScaler.GetMediumFont() * 0.9f));
                        if (game.gameType.TypeName() == "MoM")
                            ui.SetFontSize(UIScaler.GetMediumFont());
                        ui.SetBGColor(Color.grey);
                        last_author = current_author;
                        offset += 2.7f;
                    }
                    break;

                case "date":
                    DateTime currentQuestDate = game.questsList.GetQuestData(key).latest_update;
                    float nb_days_since_update = (DateTime.Today - currentQuestDate).Days;
                    StringKey current_update_information = null;

                    foreach (KeyValuePair<float, StringKey> duration_text in nbDays_durationText)
                    {
                        if (nb_days_since_update < duration_text.Key)
                        {
                            current_update_information = duration_text.Value;
                            break;
                        }
                    }

                    if (current_update_information != last_update_info)
                    {
                        UIThemePalette theme = UITheme.Current;
                        UIElement ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                        ui.SetLocation(0.4f, offset + 0.4f, UIScaler.GetWidthUnits() - 3.8f, 2f);
                        bool isMom = theme.Name == "MoM";
                        Color ink = isMom ? new Color(0.14f, 0.09f, 0.05f, 1f) : theme.Accent;
                        ui.SetText("  " + current_update_information.Translate().ToUpperInvariant(), ink);
                        ui.SetTextAlignment(TextAnchor.MiddleLeft);
                        ui.SetFont(Game.Get().gameType.GetHeaderFont());
                        ui.SetFontSize(UIScaler.GetSmallFont());
                        var hdrImg = ui.GetRectTransform().GetComponent<UnityEngine.UI.Image>();
                        if (hdrImg != null)
                        {
                            hdrImg.sprite = isMom
                                ? Assets.Scripts.UI.Widgets.UIWidgetSprites.GetParchmentPlaque(withRivets: true)
                                : UIThemeSprites.GetButtonSprite();
                            hdrImg.type = UnityEngine.UI.Image.Type.Sliced;
                            hdrImg.pixelsPerUnitMultiplier = isMom ? 1.4f : 1.6f;
                            hdrImg.color = Color.white;
                        }
                        last_update_info = current_update_information;
                        offset += 2.6f;
                    }
                    break;

                default:
                    break;
            }

            return offset;
        }

        public void SetSort(string sort_selected_option)
        {
            if (game.questsList.quest_list_mode == QuestsManager.QuestListMode.ONLINE)
            {
                // save sort configuration
                game.config.data.Add("UserConfig", "sortCriteria", sort_selected_option);
                game.config.data.Add("UserConfig", "sortOrder", sort_order);
                game.config.Save();
            }
            else
            {
                // save sort configuration
                game.config.data.Add("UserConfig", "offlineSortCriteria", sort_selected_option);
                game.config.data.Add("UserConfig", "offlineSortOrder", sort_order);
                game.config.Save();
            }

            // apply sort configuration
            sort_criteria = sort_selected_option;

            questList = Game.Get().questsList.GetList(sort_selected_option);
            if (sort_order == "descending")
                questList.Reverse();

            // update sort popup
            DrawSortCriteriaButtons();
        }

        public void GetQuestList()
        {
            // Get all user configuration
            Dictionary<string, string> config_values = game.config.data.Get("UserConfig");

            // check if connected on internet, and display scenario list accordingly (local or online)
            if (game.questsList.quest_list_mode == QuestsManager.QuestListMode.ONLINE)
            {
                if (config_values.ContainsKey("sortCriteria"))
                {
                    sort_criteria = config_values["sortCriteria"];
                }
                else
                {
                    sort_criteria = "rating";
                }

                if (config_values.ContainsKey("sortOrder"))
                {
                    sort_order = config_values["sortOrder"];
                }
                else
                {
                    sort_order = "descending";
                }
            }
            else
            {
                // check offline sort option is available
                if (config_values.ContainsKey("offlineSortCriteria"))
                {
                    sort_criteria = config_values["offlineSortCriteria"];
                }
                else
                {
                    sort_criteria = "name";
                }

                if (config_values.ContainsKey("offlineSortOrder"))
                {
                    sort_order = config_values["offlineSortOrder"];
                }
                else
                {
                    sort_order = "descending";
                }
            }

            // Get sorted list
            game.questsList.SortQuests();
            questList = game.questsList.GetList(sort_criteria);
            if (sort_order == "descending")
                questList.Reverse();
        }

        public void ReloadQuestList()
        {
            CleanQuestList();

            co_display = StartCoroutine(DrawQuestList());
        }

    Dictionary<string, UIElement> questActionButtons = new Dictionary<string, UIElement>();

    public void CleanQuestList()
    {
        // Clean up everything marked as 'questlist'
        foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.QUESTLIST))
            Destroy(go);

        if (ContentData.textureCache != null && game != null && game.cd != null && game.cd.allPacks != null)
        {
            foreach (ContentPack pack in game.cd.allPacks)
            {
                if (!string.IsNullOrEmpty(pack.icon) && ContentData.textureCache.ContainsKey(pack.icon))
                {
                    Texture2D tex = ContentData.textureCache[pack.icon];
                    ContentData.textureCache.Remove(pack.icon);
                    if (tex != null)
                    {
                        Destroy(tex);
                    }
                }
            }
        }

        scrollArea = null;
        questActionButtons.Clear();

        // quest images
        images_list.Clear();

        if (co_display != null)
            StopCoroutine(co_display);
    }

        // check if the quest proposes at least one selected language
        public bool HasSelectedLanguage(QuestData.Quest q)
        {
            foreach (KeyValuePair<string, bool> lang in langs_selected)
            {
                // check if lang is selected in filters
                if (!lang.Value)
                    continue;

                if (game.questsList.quest_list_mode != QuestsManager.QuestListMode.ONLINE)
                {
                    // check list of languages when offline
                    if (q.localizationDict == null)
                    {
                        Debug.Log("WARNING: Scenario " + q.package_url + " does not have dictionary, this should not happen");
                        return false;
                    }
                    if (q.localizationDict.SerializeMultiple() == null)
                    {
                        Debug.Log("WARNING: Scenario " + q.package_url + " does not have any languages, this should not happen");
                        return false;
                    }

                    if (q.localizationDict.SerializeMultiple().ContainsKey(lang.Key))
                    {
                        return true;
                    }

                }
                else
                {
                    // check list of languages when online
                    if (q == null || (q != null && q.languages_name != null && q.languages_name.Count <= 0))
                    {
                        Debug.Log("WARNING: Scenario " + q.package_url + " does not have a name, this should not happen");
                        return false;
                    }

                    if (q.languages_name.ContainsKey(lang.Key))
                    {
                        return true;
                    }
                }
            }

            return false;
        }


    // Draw the list of quests
    public IEnumerator DrawQuestList()
    {
        if (scrollArea == null)
        {
            // scroll area
            scrollArea = new UIElementScrollVertical(Game.QUESTLIST);
            scrollArea.SetLocation(1.0f, 5.2f, UIScaler.GetWidthUnits() - 2.0f, UIScaler.GetHeightUnits() - 6.0f);
            scrollArea.SetBGColor(UITheme.Current.Surface);
            new UIElementBorder(scrollArea, UITheme.Current.BorderDefault);

            // Fix Z-order: Put scroll area behind all other UI elements (Header, Buttons) to prevent text leaking over them
            int minIndex = scrollArea.GetTransform().GetSiblingIndex();
            foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.QUESTUI))
            {
                if (go.transform.parent == scrollArea.GetTransform().parent)
                {
                    if (go.transform.GetSiblingIndex() < minIndex)
                        minIndex = go.transform.GetSiblingIndex();
                }
            }
            scrollArea.GetTransform().SetSiblingIndex(minIndex);
        }
        // Add "Loading..." text for all modes
        UIElement loadingText = new UIElement(Game.QUESTLIST);
        loadingText.SetLocation(UIScaler.GetHCenter() - 5, 10, 10, 2);
        loadingText.SetText(CommonStringKeys.LOADINGSCENARIOS, Color.white);
        loadingText.SetFont(game.gameType.GetHeaderFont());
        loadingText.SetFontSize(UIScaler.GetMediumFont());

        // Hide scroll area while loading
        if (scrollArea != null)
        {
            scrollArea.GetScrollTransform().gameObject.SetActive(false);
        }

        // reset sort information
        last_author = "";
        last_update_info = null;

        // Wait for the quest list to be downloaded (if online and still downloading)
        while (game.questsList.quest_list_mode == QuestsManager.QuestListMode.DOWNLOADING)
        {
            yield return null;
        }

        if (game.questsList.quest_list_mode != QuestsManager.QuestListMode.ONLINE)
        {
            // Only need to load from disk if offline
            yield return StartCoroutine(game.questsList.WaitForQuestsLoad());
        }

        // Update the list (download/sort) - this can be slow
        // For online, this fetches/prepares the sorted list
        GetQuestList();

        // Check if we found anything (Error handling)
        if (questList.Count == 0 && game.questsList.quest_list_mode == QuestsManager.QuestListMode.ONLINE)
        {
             // If online and nothing found, maybe connection error?
             // But we just want to ensure we tried.
        }

        // Draw the list
        yield return StartCoroutine(DrawListItems());
        
        // Destroy loading text
        loadingText.Destroy();
        
        // Show scroll area
        if (scrollArea != null)
        {
            scrollArea.GetScrollTransform().gameObject.SetActive(true);
        }
    }

    private IEnumerator DrawListItems()
    {
        UIElement ui = null;

        // Start here
        float offset = 0;
        int nb_filtered_out_quest = 0;
        int nb_invalid_quest = 0;
        int total_scenarios = questList.Count;
        bool is_expansion_missing = false;

        // Stopwatch for time-slicing
        System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
        stopwatch.Start();

        // Loop through all available quests
        foreach (string key in questList)
        {
            QuestData.Quest q = game.questsList.GetQuestData(key);

            //skip the quest if it was marked as invalid
            if (!q.valid)
            {
                ValkyrieDebug.Log("WARNING: Scenario " + key + " is not valid, skipping it");
                nb_invalid_quest++;
                continue;
            }

            UIElement frame = null;
            is_expansion_missing = false;

            // Filter langs
            if (!HasSelectedLanguage(q))
            {
                nb_filtered_out_quest++;
                continue;
            }

            // Filter packages
            if (filter_missing_expansions && q.GetMissingPacks(game.cd.GetLoadedPackIDs()).Count != 0)
            {
                nb_filtered_out_quest++;
                continue;
            }

            // Filter search
            if (!searchFilter.Equals(""))
            {
                string name_translation, synopsys_translation;
                QuestGetTranslations(q, out name_translation, out synopsys_translation);
                if (!name_translation.ToLower().Contains(searchFilter.ToLower()))
                {
                    nb_filtered_out_quest++;
                    continue;
                }
            }

            try
            {
                // Statistics data preparation for this quest
                string filename = key.ToLower() + ValkyrieConstants.ScenarioDownloadContainerExtension;
                bool has_stats = (game.stats != null && game.stats.scenarios_stats != null && game.stats.scenarios_stats.ContainsKey(filename));
                int stats_play_count = 0;
                int stats_win_ratio = 0;
                int stats_avg_duration = 0;
                float stats_rating = 0f;
                if (has_stats)
                {
                    ScenarioStats q_stats = game.stats.scenarios_stats[filename];
                    stats_play_count = q_stats.scenario_play_count;
                    stats_win_ratio = (int)(q_stats.scenario_avg_win_ratio * 100);
                    stats_avg_duration = (int)(q_stats.scenario_avg_duration);
                    stats_rating = q_stats.scenario_avg_rating / 10;
                }

                // Get data translation
                string name_translation, synopsys_translation;
                QuestGetTranslations(q, out name_translation, out synopsys_translation);

                // Text information displayed depending on sort option
                offset = DrawSortInfo(key, offset);

                // Frame
                frame = QuestRenderFrame(ref offset);

                // prepare/draw list of Images
                ui = QuestRenderImage(offset, q);

                // languages flags
                ui = QuestRenderLanguageFlags(ui, offset, q);

                // Quest name
                ui = QuestRenderName(offset, ref name_translation);

                // Required expansions
                float heroes_y_offset;
                int expansions_symbol_font_size;
                QuestRenderPackSymbols(ref ui, offset, ref is_expansion_missing, q, out heroes_y_offset, out expansions_symbol_font_size);

                // Min/max heroes
                ui = QuestRenderMinMaxHeroes(q, heroes_y_offset, expansions_symbol_font_size);

                // Quest short description (synopsys)
                QuestRenderShortDescription(ref ui, offset, ref synopsys_translation);

                // Action Button
                // - First burnt hole
                ui = QuestRenderActionButton(offset, is_expansion_missing, key, q);

                // all texts below use this y value as reference
                float top_text_y = offset + 4.1f;

                // Duration
                ui = QuestRenderDuration(ui, q, top_text_y);

                //  average duration
                ui = QuestRenderAverageDuration(ui, has_stats, stats_avg_duration, top_text_y);

                // Difficulty
                ui = QuestRenderDifficulity(ui, q, top_text_y);

                //  average win ratio
                ui = QuestRenderWinRatio(ui, has_stats, stats_win_ratio, top_text_y);

                //  rating
                ui = QuestRenderRating(ui, has_stats, stats_play_count, stats_rating, top_text_y);

                offset += 7.1f;

                scrollArea.SetScrollSize(offset);

                if (nb_filtered_out_quest > 0)
                {
                    StringKey filterText = new StringKey(new StringKey("val", "FILTER_TEXT_TOTAL_AND_FILTERED"), "{0}:" + (total_scenarios - nb_filtered_out_quest - nb_invalid_quest), "{1}:" + nb_filtered_out_quest);
                    text_number_of_filtered_scenario.SetText(filterText.Translate());
                }
                else
                {
                    StringKey filterText = new StringKey("val", "FILTER_TEXT_TOTAL_ONLY", total_scenarios - nb_filtered_out_quest - nb_invalid_quest);
                    text_number_of_filtered_scenario.SetText(filterText.Translate());
                }
            }
            catch (Exception e)
            {
                ValkyrieDebug.Log("ERROR: Error while processing quest " + key + ": " + e.Message);
            }                

            if (stopwatch.ElapsedMilliseconds > 4)
            {
                yield return null;
                if (scrollArea == null) yield break;
                stopwatch.Restart();
            }
        }

        // Do it one last time in case the latest scenario has been filtered or if there are no scenario in the list
        if (nb_filtered_out_quest > 0)
        {
            StringKey filterText = new StringKey(new StringKey("val", "FILTER_TEXT_TOTAL_AND_FILTERED"), "{0}:" + (total_scenarios - nb_filtered_out_quest - nb_invalid_quest), "{1}:" + nb_filtered_out_quest);
            text_number_of_filtered_scenario.SetText(filterText.Translate());
        }
        else
        {
            StringKey filterText = new StringKey("val", "FILTER_TEXT_TOTAL_ONLY", total_scenarios - nb_filtered_out_quest - nb_invalid_quest);
            text_number_of_filtered_scenario.SetText(filterText.Translate());
        }

            images_list.StartDownloadASync(scrollArea);
        }

    private UIElement QuestRenderActionButton(float offset, bool is_expansion_missing, string key, QuestData.Quest q)
    {
        UIElement ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
        ui.SetLocation(UIScaler.GetRight(-10.8f), offset + 1.45f, 6.4f, 2.0f);

        UpdateButtonVisuals(ui, key, q, is_expansion_missing);
        ui.SetFont(game.gameType.GetHeaderFont());
        ui.SetFontSize(UIScaler.GetSmallFont());

        questActionButtons[key] = ui;

        return ui;
    }

    public void UpdateQuestButton(string key)
    {
        if (questActionButtons.ContainsKey(key))
        {
            QuestData.Quest q = game.questsList.GetQuestData(key);
            bool is_expansion_missing = q.GetMissingPacks(game.cd.GetLoadedPackIDs()).Count != 0;
            UpdateButtonVisuals(questActionButtons[key], key, q, is_expansion_missing);
        }
    }

    private void UpdateButtonVisuals(UIElement ui, string key, QuestData.Quest q, bool is_expansion_missing)
    {
        UIThemePalette theme = UITheme.Current;
        string label;
        Color ink = theme.PrimaryInk;
        bool clickable = !is_expansion_missing;

        if (is_expansion_missing)
        {
            label = "Missing Packs";
            ink = theme.DestructiveInk;
        }
        else if (game.questsList.quest_list_mode != QuestsManager.QuestListMode.ONLINE)
        {
            label = "Play";
        }
        else if (q.downloaded)
        {
            label = q.update_available ? "Update" : "Play";
        }
        else
        {
            label = "Download";
        }

        ui.SetText(label, ink);
        if (clickable)
        {
            ui.SetButton(delegate { Selection(key); });
        }
        var img = ui.GetRectTransform().GetComponent<UnityEngine.UI.Image>();
        if (img != null)
        {
            img.sprite = UIThemeSprites.GetButtonSprite();
            img.type = UnityEngine.UI.Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1.6f;
            img.color = is_expansion_missing ? new Color(0.95f, 0.56f, 0.56f, 1f) : Color.white;
            var hover = ui.GetRectTransform().GetComponent<UIElementHover>();
            if (hover != null) hover.SetBaseColor(img.color);
        }
        if (clickable)
        {
            new UIElementBorder(ui, theme.BorderActive);
        }
    }    
        private UIElement QuestRenderImage(float offset, QuestData.Quest q)
        {
            UIElement ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
            ui.SetLocation(0.9f, offset + 0.8f, 5f, 5f); // this is the location for the shadow (to be displayed first)
            ui.SetBGColor(Color.clear);
            if (q.image.Length > 0)
            {
                if (game.questsList.quest_list_mode != QuestsManager.QuestListMode.ONLINE)
                {
                    DrawPicture(ContentData.FileToTexture(Path.Combine(q.path, q.image)), ui); ;
                }
                else if (images_list.IsImageAvailable(q.package_url + q.image))
                {
                    DrawPicture(images_list.GetTexture(q.package_url + q.image), ui);
                }
                else
                {
                    images_list.Add(q.package_url + q.image, ui);
                }
            }
            else
            {
                // Draw default Valkyrie picture
                DrawPicture(images_list.GetTexture(null), ui);
            }

            return ui;
        }

        private void QuestGetTranslations(QuestData.Quest q, out string name_translation, out string synopsys_translation)
        {
            name_translation = "";
            synopsys_translation = "";
            if (game.questsList.quest_list_mode == QuestsManager.QuestListMode.ONLINE)
            {
                // quest name is local language, or default language
                if (q.languages_name != null)
                {
                    bool valueFound = q.languages_name.TryGetValue(game.currentLang, out name_translation);

                    if(!valueFound || string.IsNullOrWhiteSpace(name_translation))
                    {
                        q.languages_name.TryGetValue(q.defaultLanguage, out name_translation);
                    }                    
                }
                // same thing for synopsys: local language, or default language
                if (q.languages_synopsys != null)
                {
                    bool valueFound = q.languages_synopsys.TryGetValue(game.currentLang, out synopsys_translation);
                    if (!valueFound || string.IsNullOrWhiteSpace(synopsys_translation))
                    {
                        q.languages_synopsys.TryGetValue(q.defaultLanguage, out synopsys_translation);
                    }
                }
            }
            else
            {
                LocalizationRead.RemoveDictionary("qst");
                LocalizationRead.AddDictionary("qst", q.localizationDict);
                name_translation = q.name.Translate();
                synopsys_translation = q.synopsys.Translate(true);
            }
        }

        private UIElement QuestRenderFrame(ref float offset)
        {
            UIThemePalette theme = UITheme.Current;
            UIElement frame = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
            frame.SetLocation(0.4f, offset, UIScaler.GetWidthUnits() - 3.8f, 6.7f);
            var img = frame.GetRectTransform().GetComponent<UnityEngine.UI.Image>();
            if (img != null)
            {
                img.sprite = UIThemeSprites.GetButtonSprite();
                img.type = UnityEngine.UI.Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = 1.4f;
                img.color = Color.white;
            }
            new UIElementBorder(frame, theme.BorderDefault);
            offset += 0.15f;
            return frame;
        }

        private UIElement QuestRenderLanguageFlags(UIElement ui, float offset, QuestData.Quest q)
        {
            if (
                                    (q.languages_name != null && q.languages_name.Count > 0) ||
                                    (q.localizationDict != null && game.questsList.quest_list_mode != QuestsManager.QuestListMode.ONLINE)
                                    )
            {
                List<string> languages = null;
                if (q.languages_name.Count > 0)
                {
                    languages = new List<string>(q.languages_name.Keys);
                }
                else
                {
                    languages = q.localizationDict.GetLanguagesList();
                }

                Texture2D flagTex = null;
                const float flag_size = 0.9f;
                float flag_y_offset = offset + 0.25f;
                float flags_total_w = languages.Count * flag_size + (languages.Count - 1) * 0.2f;
                float flag_x_offset = UIScaler.GetRight(-4.4f) - flags_total_w; // align right with action button

                foreach (string lang_name in languages)
                {
                    ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                    flagTex = Resources.Load("sprites/flags/" + lang_name) as Texture2D;
                    ui.SetLocation(flag_x_offset, flag_y_offset, flag_size, flag_size);
                    ui.SetImage(flagTex);
                    flag_x_offset += flag_size + 0.2f;
                }
            }

            return ui;
        }

        private UIElement QuestRenderName(float offset, ref string name_translation)
        {
            UIElement ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
            ui.SetBGColor(Color.clear);
            ui.SetLocation(5.5f, offset + 0.3f, UIScaler.GetWidthUnits() - 8, 1.5f);
            ui.SetTextPadding(0.5f);
            if (name_translation.Length >= 70)
                name_translation = name_translation.Substring(0, 65) + "(...)";
            ui.SetText(name_translation, UITheme.Current.PrimaryInk);
            ui.SetTextAlignment(TextAnchor.MiddleLeft);
            if (game.gameType.TypeName() == "MoM")
                ui.SetFontSize(Mathf.RoundToInt(UIScaler.GetSmallFont() * 1.4f));
            if (game.gameType.TypeName() == "D2E")
                ui.SetFontSize(Mathf.RoundToInt(UIScaler.GetSmallFont() * 1.28f));
            ui.SetFont(game.gameType.GetHeaderFont());
            return ui;
        }

        private void QuestRenderPackSymbols(ref UIElement ui, float offset, ref bool is_expansion_missing, QuestData.Quest q, out float heroes_y_offset, out int expansions_symbol_font_size)
        {
            List<string> missing_packs = q.GetMissingPacks(game.cd.GetLoadedPackIDs());
            Color expansion_text_color = UITheme.Current.PrimaryInk;
            float expansion_x_offset = 5.8f;
            float expansion_y_offset = offset + 1.7f;
            heroes_y_offset = offset + 1.1f;
            expansions_symbol_font_size = UIScaler.GetSmallFont();
            if (game.gameType.TypeName() == "D2E")
            {
                // fine tune D2E placement, has fonts don't look the same
                expansion_x_offset = 5.55f;
                expansion_y_offset = offset + 1.45f;
                expansions_symbol_font_size = Mathf.RoundToInt(UIScaler.GetSmallFont() * 1.1f);
            }
            string pack_symbol_available = "";
            string pack_symbol_missing = "";

            List<ContentPack> available_icons = new List<ContentPack>();
            List<ContentPack> missing_icons = new List<ContentPack>();

            List<string> allPackNames = new List<string>();

            foreach (string pack in q.packs)
            {
                ContentPack packData = game.cd.GetPackById(pack);
                if (packData != null)
                {
                    string packName = game.cd.GetContentName(pack);
                    if (missing_packs.Contains(pack))
                    {
                        packName = "<color=red>" + packName + "</color>";
                    }
                    allPackNames.Add(packName);
                }

                if (game.cd.packSymbolDict.ContainsKey(pack))
                {
                    string pack_symbol = game.cd.packSymbolDict[pack].Translate(true);
                    if (pack_symbol != "" && !(pack_symbol_available.Contains(pack_symbol) || pack_symbol_missing.Contains(pack_symbol)))
                    {
                        if (missing_packs.Contains(pack))
                        {
                            pack_symbol_missing += pack_symbol;
                        }
                        else
                        {
                            pack_symbol_available += pack_symbol;
                        }
                    }
                    else
                    {
                        ContentPack customPack = game.cd.GetPackById(pack);
                        if (customPack != null && !string.IsNullOrEmpty(customPack.icon))
                        {
                            if (missing_packs.Contains(pack))
                                missing_icons.Add(customPack);
                            else
                                available_icons.Add(customPack);
                        }
                        else
                        {
                            ValkyrieDebug.Log("ERROR: Could not find pack symbol for pack" + pack);
                            if (game.cd.loadedPacks.Contains(pack))
                            {
                                pack_symbol_available += pack;
                            }
                            else
                            {
                                pack_symbol_missing += $" {pack}";
                            }
                        }
                    }
                }
                else
                {
                    ContentPack customPack = game.cd.GetPackById(pack);
                    if (customPack != null && !string.IsNullOrEmpty(customPack.icon))
                    {
                        if (missing_packs.Contains(pack))
                            missing_icons.Add(customPack);
                        else
                            available_icons.Add(customPack);
                    }
                    else
                    {
                        ValkyrieDebug.Log("ERROR: Could not find pack symbol for pack" + pack);
                        if (game.cd.loadedPacks.Contains(pack))
                        {
                            pack_symbol_available += pack;
                        }
                        else
                        {
                            pack_symbol_missing += $" {pack}";
                        }
                    }
                }
            }

            float current_x_offset = expansion_x_offset + 0.5f;

            if (!string.IsNullOrWhiteSpace(pack_symbol_available))
            {
                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                float symbols_available_width = ui.GetStringWidth(pack_symbol_available, expansions_symbol_font_size, game.gameType.GetSymbolFont());
                ui.SetLocation(current_x_offset, expansion_y_offset, symbols_available_width, 1);
                ui.SetText(pack_symbol_available, UITheme.Current.Accent);
                ui.SetBGColor(Color.clear);
                ui.SetFont(game.gameType.GetSymbolFont());
                ui.SetFontSize(expansions_symbol_font_size);
                current_x_offset += symbols_available_width + 0.1f;
            }

            List<string> customPackNames = new List<string>();

            foreach (ContentPack customPack in available_icons)
            {
                Texture2D tex = ContentData.FileToTexture(customPack.icon);
                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                float iconSize = 0.85f;
                ui.SetLocation(current_x_offset, expansion_y_offset + 0.05f, iconSize, iconSize);
                ui.SetImage(tex);
                ui.SetBGColor(Color.white);
                customPackNames.Add(customPack.name);
                current_x_offset += iconSize + 0.15f;
            }

            if (!string.IsNullOrWhiteSpace(pack_symbol_missing) || missing_icons.Count > 0)
            {
                is_expansion_missing = true;
                string missingPrefix = MISSING_EXPANSIONS.Translate() + " ";
                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                float symbols_missing_prefix_width = ui.GetStringWidth(missingPrefix);

                float missing_x_offset = current_x_offset;

                ui.SetLocation(missing_x_offset, expansion_y_offset, symbols_missing_prefix_width, 1);
                ui.SetText(missingPrefix, dark_red_text_color);
                ui.SetBGColor(Color.clear);
                missing_x_offset += symbols_missing_prefix_width;

                if (!string.IsNullOrWhiteSpace(pack_symbol_missing))
                {
                    ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                    float symbols_missing_width = ui.GetStringWidth(pack_symbol_missing, expansions_symbol_font_size, game.gameType.GetSymbolFont());
                    ui.SetLocation(missing_x_offset, expansion_y_offset, symbols_missing_width, 1);
                    ui.SetText(pack_symbol_missing, new Color(0.7f, 0f, 0f));
                    ui.SetBGColor(Color.clear);
                    ui.SetFont(game.gameType.GetSymbolFont());
                    ui.SetFontSize(expansions_symbol_font_size);
                    missing_x_offset += symbols_missing_width + 0.1f;
                }

                foreach (ContentPack customPack in missing_icons)
                {
                    Texture2D tex = ContentData.FileToTexture(customPack.icon);
                    ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                    float iconSize = 0.85f;
                    ui.SetLocation(missing_x_offset, expansion_y_offset + 0.05f, iconSize, iconSize);
                    ui.SetImage(tex);
                    ui.SetBGColor(new Color(1f, 1f, 1f, 0.5f));
                    missing_x_offset += iconSize + 0.15f;
                }

                current_x_offset = missing_x_offset;
            }

            if (allPackNames.Count > 0)
            {
                Texture2D infoTex = Resources.Load("Sprites/Info") as Texture2D;
                if (infoTex != null)
                {
                    ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                    float iconSize = 0.85f;
                    ui.SetLocation(current_x_offset, expansion_y_offset, iconSize, iconSize);
                    ui.SetImage(infoTex);
                    ui.SetBGColor(Color.white);
                    // ui.SetButton(delegate { ShowPackInfo(allPackNames); });
                    current_x_offset += iconSize;
                }
                
                // Add an invisible button covering the entire pack symbols area
                float totalWidth = current_x_offset - expansion_x_offset;
                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                ui.SetLocation(expansion_x_offset, expansion_y_offset, totalWidth, 1.25f);
                ui.SetBGColor(Color.clear);
                ui.SetButton(delegate { ShowPackInfo(allPackNames); });
            }
        }

        private void ShowPackInfo(List<string> packNames)
        {
            Destroyer.Dialog();

            // Full screen transparent background window to dismiss dialog
            UIElement ui = new UIElement(Game.DIALOG);
            ui.SetLocation(0, 0, UIScaler.GetWidthUnits(), UIScaler.GetHeightUnits());
            ui.SetBGColor(Color.clear);
            ui.SetButton(delegate { Destroyer.Dialog(); });

            float dialogWidth = 24f;
            float headerHeight = 2.5f;
            float textHeight = packNames.Count * 1.5f;
            float dialogHeight = headerHeight + textHeight + 2f;
            string fullText = string.Join("\n", packNames);
            string headerText = new StringKey("val", "REQUIRED_EXPANSIONS").Translate();

            // The dialog box centered
            ui = new UIElement(Game.DIALOG);
            ui.SetLocation(UIScaler.GetHCenter(-dialogWidth / 2), UIScaler.GetVCenter(-dialogHeight / 2), dialogWidth, dialogHeight);
            ui.SetBGColor(new Color(0.0f, 0.0f, 0.0f, 0.9f));
            new UIElementBorder(ui);

            // The text indicating the pack name (Header)
            ui = new UIElement(Game.DIALOG);
            ui.SetLocation(UIScaler.GetHCenter(-(dialogWidth - 1) / 2), UIScaler.GetVCenter(-dialogHeight / 2 + 1f), dialogWidth - 1, headerHeight);
            ui.SetText(headerText);
            ui.SetTextAlignment(TextAnchor.MiddleCenter);
            ui.SetFontSize(UIScaler.GetMediumFont());

            // The text indicating the pack name (List)
            ui = new UIElement(Game.DIALOG);
            ui.SetLocation(UIScaler.GetHCenter(-(dialogWidth - 1) / 2), UIScaler.GetVCenter(-dialogHeight / 2 + 1f + headerHeight), dialogWidth - 1, textHeight);
            ui.SetText(fullText);
            ui.SetTextAlignment(TextAnchor.MiddleCenter);
            ui.SetFontSize(UIScaler.GetMediumFont());
        }

        private UIElement QuestRenderRating(UIElement ui, bool has_stats, int stats_play_count, float stats_rating, float top_text_y)
        {
            if (has_stats)
            {
                //  Number of user reviews
                StringKey STATS_NB_USER_REVIEWS = new StringKey("val", "STATS_NB_USER_REVIEWS", stats_play_count);
                float user_review_text_width = 0;
                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                user_review_text_width = ui.GetStringWidth(STATS_NB_USER_REVIEWS, UIScaler.GetSmallFont()) + 1;
                ui.SetText(STATS_NB_USER_REVIEWS, UITheme.Current.MutedInk);
                ui.SetLocation(UIScaler.GetRight(-10.5f) - (user_review_text_width), top_text_y + 0.7f, user_review_text_width, 1);
                ui.SetTextAlignment(TextAnchor.MiddleRight);
                ui.SetBGColor(Color.clear);
                ui.SetFontSize(UIScaler.GetSmallFont());

                // rating
                string rating_symbol = "★";
                int font_size = (int)Math.Round(UIScaler.GetMediumFont() * 1.05f);
                if (game.gameType is MoMGameType)
                {
                    rating_symbol = new StringKey("val", "ICON_TENTACLE").Translate();
                    font_size = (int)Math.Round(UIScaler.GetMediumFont() * 1.4f);
                }
                float score_text_width = 0;

                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                ui.SetText(rating_symbol + rating_symbol + rating_symbol + rating_symbol + rating_symbol, grey_transparent_text_color);
                score_text_width = ui.GetStringWidth(rating_symbol + rating_symbol + rating_symbol + rating_symbol + rating_symbol, font_size);
                ui.SetLocation(UIScaler.GetRight(-10.5f), top_text_y + 0.4f, score_text_width, 1.8f);
                ui.SetBGColor(Color.clear);
                ui.SetFontSize(font_size);
                ui.SetTextAlignment(TextAnchor.MiddleLeft);
                ui.SetTextHorizontalOverflow(HorizontalWrapMode.Overflow);

                UIElementCropped uic = new UIElementCropped(Game.QUESTLIST, scrollArea.GetScrollTransform());
                uic.SetText(rating_symbol + rating_symbol + rating_symbol + rating_symbol + rating_symbol, UITheme.Current.Accent);
                uic.SetLocation(UIScaler.GetRight(-10.5f), top_text_y + 0.4f, score_text_width, 1.8f);
                uic.SetBGColor(Color.clear);
                uic.SetFontSize(font_size);
                uic.SetTextAlignment(TextAnchor.MiddleLeft);
                uic.SetTextHorizontalOverflow(HorizontalWrapMode.Overflow);
                uic.CropHorizontal(stats_rating);

            }

            return ui;
        }

        private UIElement QuestRenderWinRatio(UIElement ui, bool has_stats, int stats_win_ratio, float top_text_y)
        {
            if (has_stats)
            {
                StringKey STATS_AVERAGE_WIN_RATIO = new StringKey("val", "STATS_AVERAGE_WIN_RATIO", stats_win_ratio);
                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                ui.SetLocation(UIScaler.GetHCenter() - 5.5f, top_text_y + 1f, 15, 1);
                if (stats_win_ratio >= 0)
                    ui.SetText(STATS_AVERAGE_WIN_RATIO, UITheme.Current.MutedInk);
                else
                    ui.SetText(STATS_NO_AVERAGE_WIN_RATIO, UITheme.Current.MutedInk);
                ui.SetBGColor(Color.clear);
                ui.SetTextAlignment(TextAnchor.LowerLeft);
            }

            return ui;
        }

        private UIElement QuestRenderDifficulity(UIElement ui, QuestData.Quest q, float top_text_y)
        {
            if (q.difficulty != 0)
            {
                float difficulty_text_offset = 0f;
                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                ui.SetText(new StringKey("val", "DIFFICULTY"), UITheme.Current.MutedInk);
                difficulty_text_offset = ui.GetStringWidth(new StringKey("val", "DIFFICULTY"));
                ui.SetLocation(UIScaler.GetHCenter() - 5.5f, top_text_y, difficulty_text_offset + 0.5f, 1);
                ui.SetTextAlignment(TextAnchor.LowerLeft);
                ui.SetFontSize(UIScaler.GetSmallFont());
                ui.SetBGColor(Color.clear);

                string difficulty_symbol = "π"; // will
                int font_size = (int)Math.Round(UIScaler.GetSmallFont() * 1.1f);
                if (game.gameType is MoMGameType)
                {
                    difficulty_symbol = new StringKey("val", "ICON_SUCCESS_RESULT").Translate();
                }
                float difficulty_string_width = 0;

                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                difficulty_string_width = ui.GetStringWidth(difficulty_symbol + difficulty_symbol + difficulty_symbol + difficulty_symbol + difficulty_symbol, font_size);
                ui.SetLocation(UIScaler.GetHCenter() + (difficulty_text_offset - 5.5f), top_text_y + 0.1f, difficulty_string_width, 1);
                ui.SetText(difficulty_symbol + difficulty_symbol + difficulty_symbol + difficulty_symbol + difficulty_symbol, grey_transparent_text_color);
                ui.SetTextAlignment(TextAnchor.LowerLeft);
                ui.SetBGColor(Color.clear);
                ui.SetFontSize(font_size);

                UIElementCropped uic = new UIElementCropped(Game.QUESTLIST, scrollArea.GetScrollTransform());
                uic.SetLocation(UIScaler.GetHCenter() + (difficulty_text_offset - 5.5f), top_text_y + 0.1f, difficulty_string_width, 1);
                uic.SetText(difficulty_symbol + difficulty_symbol + difficulty_symbol + difficulty_symbol + difficulty_symbol, UITheme.Current.Accent);
                uic.SetTextAlignment(TextAnchor.LowerLeft);
                uic.SetBGColor(Color.clear);
                uic.SetFontSize(font_size);
                uic.CropHorizontal(q.difficulty);
            }

            return ui;
        }

        private UIElement QuestRenderAverageDuration(UIElement ui, bool has_stats, int stats_avg_duration, float top_text_y)
        {
            if (has_stats)
            {
                StringKey STATS_AVERAGE_DURATION = new StringKey("val", "STATS_AVERAGE_DURATION", stats_avg_duration);
                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                ui.SetLocation(6, top_text_y + 1, 15, 1);
                if (stats_avg_duration > 0)
                    ui.SetText(STATS_AVERAGE_DURATION, UITheme.Current.MutedInk);
                else
                    ui.SetText(STATS_NO_AVERAGE_DURATION, UITheme.Current.MutedInk);
                ui.SetTextAlignment(TextAnchor.MiddleLeft);
                ui.SetBGColor(Color.clear);
            }

            return ui;
        }

        private UIElement QuestRenderDuration(UIElement ui, QuestData.Quest q, float top_text_y)
        {
            if (q.lengthMax != 0)
            {
                float duration_text_offset = 0f;

                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                ui.SetText(new StringKey("val", "DURATION"), UITheme.Current.MutedInk);
                duration_text_offset = ui.GetStringWidth(new StringKey("val", "DURATION"));
                ui.SetLocation(6f, top_text_y, duration_text_offset + 0.5f, 1);
                ui.SetTextAlignment(TextAnchor.MiddleLeft);
                ui.SetBGColor(Color.clear);

                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                ui.SetLocation(6f + duration_text_offset + 0.5f, top_text_y, 5, 1);
                ui.SetText(q.lengthMin + "  -  " + q.lengthMax, UITheme.Current.PrimaryInk);
                ui.SetTextAlignment(TextAnchor.MiddleLeft);
                ui.SetBGColor(Color.clear);
            }

            return ui;
        }



        private void QuestRenderShortDescription(ref UIElement ui, float offset, ref string synopsys_translation)
        {
            if (synopsys_translation != null)
            {
                ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
                ui.SetBGColor(Color.clear);
                ui.SetLocation(5.5f, offset + 2.45f, UIScaler.GetRight(-11f) - 5, 2f);
                // Disable raycast to prevent blocking custom content pack icon clicks
                ui.GetRectTransform().GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
                ui.SetTextPadding(0.5f);
                if (synopsys_translation.Length >= 105)
                    synopsys_translation = synopsys_translation.Substring(0, 100) + "(...)";
                ui.SetText(synopsys_translation, dark_grey_text_color);
                ui.SetTextAlignment(TextAnchor.MiddleLeft);
                if (game.gameType.TypeName() == "MoM")
                    ui.SetFontSize(Mathf.RoundToInt(UIScaler.GetSmallFont() * 0.87f));
                if (game.gameType.TypeName() == "D2E")
                    ui.SetFontSize(Mathf.RoundToInt(UIScaler.GetSmallFont() * 0.80f));
                ui.SetFontStyle(FontStyle.Italic);
                ui.SetFont(game.gameType.GetHeaderFont());
            }
        }

        private UIElement QuestRenderMinMaxHeroes(QuestData.Quest q, float heroes_y_offset, int expansions_symbol_font_size)
        {
            UIElement ui = new UIElement(Game.QUESTLIST, scrollArea.GetScrollTransform());
            ui.SetLocation(UIScaler.GetRight(-11.4f) - 10f, heroes_y_offset, 10f, 1);
            ui.SetText($"{q.minHero}-{q.maxHero} {game.gameType.HeroesName().Translate()}", UITheme.Current.MutedInk);
            ui.SetTextAlignment(TextAnchor.MiddleRight);
            ui.SetBGColor(Color.clear);
            ui.SetFontSize(expansions_symbol_font_size);
            return ui;
        }

        // Return to main menu
        public void Cancel()
        {
            // Valid because calling MainMenu destroys the object
            // This prevents the OnEndEdit event from triggering a search with empty text
            uiSearchInput = null;

            CleanQuestList();

            GameStateManager.MainMenu();
        }

        private void ShowQuestLoadError(string questName, string packageUrl, string key)
        {
            // Dark background panel
            UIElement ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-15), UIScaler.GetVCenter(-8), 30, 20);
            ui.SetBGColor(new Color(0.03f, 0.0f, 0f));
            new UIElementBorder(ui);

            // Error heading
            ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-14), UIScaler.GetVCenter(-7), 28, 2);
            ui.SetText(QUEST_LOAD_ERROR_TITLE, Color.red);
            ui.SetBGColor(Color.clear);
            ui.SetFontSize(UIScaler.GetMediumFont());

            // Error detail
            ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-14), UIScaler.GetVCenter(-4.5f), 28, 5);
            ui.SetText(new StringKey(QUEST_LOAD_ERROR_CANNOT_OPEN, "{0}", questName).Translate() + "\n" + QUEST_LOAD_ERROR_DETAIL.Translate(), Color.white);
            ui.SetBGColor(Color.clear);
            ui.SetFontSize(UIScaler.GetSmallFont());

            // Re-download button (primary action)
            string capturedKey = key;
            ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-12), UIScaler.GetVCenter(2f), 24, 2.5f);
            ui.SetText(QUEST_LOAD_ERROR_REDOWNLOAD);
            ui.SetBGColor(new Color(0.03f, 0.0f, 0f));
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetFontSize(UIScaler.GetSmallFont());
            ui.SetButton(delegate
            {
                string filePath = System.IO.Path.Combine(ContentData.DownloadPath(), capturedKey + ValkyrieConstants.ScenarioDownloadContainerExtension);
                if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
                game.questsList.SetQuestAvailability(capturedKey, false);
                GameStateManager.Quest.List();
                Game.Get().questSelectionScreen.Selection(capturedKey);
            });
            new UIElementBorder(ui);

            // Report error button (only shown when a GitHub issues URL can be built)
            string reportUrl = BuildGitHubIssueUrl(packageUrl);
            if (!string.IsNullOrEmpty(reportUrl))
            {
                ui = new UIElement();
                ui.SetLocation(UIScaler.GetHCenter(-12), UIScaler.GetVCenter(5.5f), 24, 2);
                ui.SetText(QUEST_LOAD_ERROR_REPORT);
                ui.SetBGColor(new Color(0.03f, 0.0f, 0f));
                ui.SetFont(game.gameType.GetHeaderFont());
                ui.SetFontSize(UIScaler.GetSmallFont());
                string capturedUrl = reportUrl;
                ui.SetButton(delegate { Application.OpenURL(capturedUrl); });
                new UIElementBorder(ui);
            }

            // Return to quest selection button
            ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-12), UIScaler.GetVCenter(8f), 24, 2);
            ui.SetText(QUEST_LOAD_ERROR_RETURN);
            ui.SetBGColor(new Color(0.03f, 0.0f, 0f));
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetFontSize(UIScaler.GetSmallFont());
            ui.SetButton(delegate { GameStateManager.Quest.List(); });
            new UIElementBorder(ui);
        }

        private string BuildGitHubIssueUrl(string packageUrl)
        {
            if (string.IsNullOrEmpty(packageUrl)) return null;
            string url = packageUrl.Replace("https://raw.githubusercontent.com", "https://github.com");
            string[] parts = url.Split('/');
            if (parts.Length >= 5 && parts[2].Contains("github.com"))
                return string.Format("{0}//{1}/{2}/{3}/issues", parts[0], parts[2], parts[3], parts[4]);
            return null;
        }

        // Select a quest
        public void Selection(string key)
        {
            ValkyrieDebug.Log("INFO: Select quest " + key);

            QuestData.Quest q = game.questsList.GetQuestData(key);

            // Destroyer.Dialog();
            // CleanQuestList();

            if (game.questsList.quest_list_mode != QuestsManager.QuestListMode.ONLINE)
            {
                // Play
                Destroyer.Dialog();
                CleanQuestList();
                // Clean up quest UI (header, filters, etc)
                foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.QUESTUI))
                    Destroy(go);
                ValkyrieDebug.Log("INFO: ... and launch offline quest");
                new QuestDetailsScreen(q);
            }
            else if (q.downloaded && !q.update_available)
            {
                // Play
                Destroyer.Dialog();
                CleanQuestList();
                // Clean up quest UI (header, filters, etc)
                foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.QUESTUI))
                    Destroy(go);
                ValkyrieDebug.Log("INFO: ... and launch online quest");
                QuestData.Quest localQ = QuestLoader.GetSingleQuest(key);
                if (localQ == null)
                {
                    ValkyrieDebug.Log("ERROR: Failed to read quest file for: " + key + " (file may be corrupt or invalid)");
                    string displayName, unusedSynopsys;
                    QuestGetTranslations(q, out displayName, out unusedSynopsys);
                    if (string.IsNullOrEmpty(displayName)) displayName = key;
                    ShowQuestLoadError(displayName, q.package_url, key);
                    return;
                }
                localQ.package_url = q.package_url;
                new QuestDetailsScreen(localQ);
            }
            else
            {
                // Download / Update
                ValkyrieDebug.Log("INFO: ... and download quest");
                GameObject download = new GameObject("downloadPage");
                download.tag = Game.QUESTUI;
                QuestAndContentPackDownload qd = download.AddComponent<QuestAndContentPackDownload>();
                qd.Download(key, false);
                // We do NOT refresh the list here, relying on incremental update in QuestsManager
                // game.questsList.UnloadLocalQuests(); 
            }
        }
    }

}
