using UnityEngine;
using Assets.Scripts.Content;
using System.Collections.Generic;

namespace Assets.Scripts.UI
{
    public class UIWindowSelectionList
    {
        protected string _title = "";
        protected UnityEngine.Events.UnityAction<string> _call;
        protected bool _showSortButtons = true;

        protected SortedList<string, SelectionItem> alwaysOnTopItems = new SortedList<string, SelectionItem>();
        protected SortedList<int, SelectionItem> items = new SortedList<int, SelectionItem>();
        protected SortedList<string, SelectionItem> alphaItems = new SortedList<string, SelectionItem>();

        static protected bool alphaSort = false;
        static protected bool reverseSort = false;
        protected bool callAfterCancel = true;
        protected string filterText = "";

        public UIWindowSelectionList(UnityEngine.Events.UnityAction<string> call, string title = "", bool callAfterCancel = false, bool showSortButtons = true)
        {
            _title = title;
            _call = call;
            this.callAfterCancel = callAfterCancel;
            _showSortButtons = showSortButtons;
        }

        public UIWindowSelectionList(UnityEngine.Events.UnityAction<string> call, StringKey title, bool callAfterCancel = false, bool showSortButtons = true)
            : this(call, title.Translate(), callAfterCancel, showSortButtons)
        {
        }
        public void AddItem(StringKey stringKey)
        {
            AddItem(new SelectionItem(stringKey.Translate(), stringKey.key));
        }

        public void AddItem(StringKey stringKey, Color color)
        {
            AddItem(new SelectionItem(stringKey.Translate(), stringKey.key, color));
        }

        public void AddItem(string item, bool alwaysOnTop = false)
        {
            AddItem(new SelectionItem(item, item, alwaysOnTop));
        }

        public void AddItem(string item, Color color)
        {
            AddItem(new SelectionItem(item, item, color));
        }

        public void AddItem(string display, string key, bool alwaysOnTop = false)
        {
            AddItem(new SelectionItem(display, key, alwaysOnTop));
        }

        public void AddItem(string display, string key, Color color)
        {
            AddItem(new SelectionItem(display, key, color));
        }

        virtual public void AddItem(SelectionItem item)
        {
            if (item.AlwaysOnTop)
            {
                alwaysOnTopItems.Add(item.GetDisplay(), item);
                return;
            }
            items.Add(items.Count, item);
            string key = item.GetDisplay();
            int duplicateIndex = 0;
            while (alphaItems.ContainsKey(key))
            {
                key = item.GetDisplay() + "_" + duplicateIndex++;
            }
            alphaItems.Add(key, item);
        }

        virtual public void Draw()
        {
            Update();
        }

        virtual public void Update()
        {
            Destroyer.Dialog();

            UIThemePalette theme = UITheme.Current;
            float panelW = 25.6f;
            float panelH = 25.8f;
            float panelX = (UIScaler.GetWidthUnits() - panelW) * 0.5f;
            float panelY = 1.1f;

            Assets.Scripts.UI.Widgets.UIWidgets.Panel(panelX, panelY, panelW, panelH, string.IsNullOrEmpty(_title) ? null : _title);

            // Sort Buttons
            UIElement ui = null;
            if (_showSortButtons)
            {
                ui = new UIElement();
                ui.SetLocation(panelX + panelW - 7.5f, panelY + 1.55f, 2.45f, 1.25f);
                ui.SetTextPadding(0);
                if (alphaSort)
                {
                    ui.SetText("ID", theme.MutedInk);
                    ui.SetBGColor(theme.Surface);
                }
                else
                {
                    ui.SetText(reverseSort ? "ID ↓" : "ID ↑", theme.Accent);
                    ui.SetBGColor(theme.Elevated);
                }
                ui.SetFontSize(UIScaler.GetSmallerFont());
                ui.SetButton(SortNumerical);
                new UIElementBorder(ui, alphaSort ? theme.BorderDefault : theme.BorderActive);

                ui = new UIElement();
                ui.SetLocation(panelX + panelW - 4.75f, panelY + 1.55f, 2.45f, 1.25f);
                ui.SetTextPadding(0);
                if (alphaSort)
                {
                    ui.SetText(reverseSort ? "Z-A" : "A-Z", theme.Accent);
                    ui.SetBGColor(theme.Elevated);
                }
                else
                {
                    ui.SetText("A-Z", theme.MutedInk);
                    ui.SetBGColor(theme.Surface);
                }
                ui.SetFontSize(UIScaler.GetSmallerFont());
                ui.SetButton(SortAlpha);
                new UIElementBorder(ui, alphaSort ? theme.BorderActive : theme.BorderDefault);
            }

            float listTop = _showSortButtons ? 4.1f : 2.9f;
            if (items.Count > 6)
            {
                var searchBox = new UIElementEditable();
                searchBox.SetLocation(UIScaler.GetHCenter(-10.5f), listTop, 21f, 1.45f);
                searchBox.SetText(filterText);
                searchBox.SetSingleLine();
                searchBox.SetButton(delegate { filterText = searchBox.GetText(); Update(); });
                new UIElementBorder(searchBox, theme.BorderDefault);
                listTop += 1.75f;
            }

            UIElementScrollVertical scrollArea = new UIElementScrollVertical();
            scrollArea.SetLocation(UIScaler.GetHCenter(-10.5f), listTop, 21f, 23.1f - listTop);
            scrollArea.SetBGColor(theme.Surface);
            new UIElementBorder(scrollArea, theme.BorderDefault);

            List<SelectionItem> toDisplay = new List<SelectionItem>(items.Values);
            if (alphaSort)
            {
                toDisplay = new List<SelectionItem>(alphaItems.Values);
            }
            if (reverseSort)
            {
                toDisplay.Reverse();
            }

            toDisplay.InsertRange(0, alwaysOnTopItems.Values);
            if (!string.IsNullOrEmpty(filterText))
            {
                string f = filterText.Trim();
                toDisplay = toDisplay.FindAll(it =>
                    it.AlwaysOnTop ||
                    it.GetDisplay().IndexOf(f, System.StringComparison.OrdinalIgnoreCase) >= 0);
            }

            int lineNum = 0;
            float rowH = 1.35f;
            float rowStride = 1.45f;
            foreach (SelectionItem item in toDisplay)
            {
                string key = item.GetKey();
                ui = new UIElement(scrollArea.GetScrollTransform());
                ui.SetLocation(0.15f, lineNum * rowStride, 19.5f, rowH);
                Color itemCol = item.GetColor();
                bool isDefault = itemCol == Color.white;
                Color rowBg = isDefault
                    ? (lineNum % 2 == 0 ? new Color(0.08f, 0.10f, 0.14f, 0.95f) : new Color(0.06f, 0.08f, 0.11f, 0.95f))
                    : new Color(itemCol.r * 0.28f, itemCol.g * 0.28f, itemCol.b * 0.28f, 0.95f);
                Color txtCol = isDefault ? Color.white : itemCol;
                ui.SetBGColor(rowBg);
                ui.SetText(item.GetDisplay(), txtCol);
                if (key != null)
                {
                    ui.SetButton(delegate { SelectItem(key); });
                }
                lineNum++;
            }

            scrollArea.SetScrollSize(toDisplay.Count * rowStride);

            // Cancel button inside panel bottom frame
            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                UIScaler.GetHCenter(-5f),
                23.6f,
                10f,
                1.9f,
                CommonStringKeys.CANCEL.Translate(),
                delegate
                {
                    Destroyer.Dialog();
                    if (callAfterCancel)
                    {
                        _call(null);
                    }
                },
                Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Destructive);
        }

        protected void SortNumerical()
        {
            if (!alphaSort)
            {
                reverseSort = !reverseSort;
            }
            alphaSort = false;
            Update();
        }

        protected void SortAlpha()
        {
            if (alphaSort)
            {
                reverseSort = !reverseSort;
            }
            alphaSort = true;
            Update();
        }

        protected void SelectItem(string key)
        {
            Destroyer.Dialog();
            _call(key);
        }

        public class SelectionItem
        {
            string _display = "";
            string _key = "";
            Color _color = Color.white;

            public bool AlwaysOnTop { get; protected set; }

            public SelectionItem(string display, string key, bool alwaysOnTop = false)
            {
                _key = key;
                _display = display;
                AlwaysOnTop = alwaysOnTop;
            }

            public SelectionItem(string display, string key, Color color)
            {
                _key = key;
                _display = display;
                _color = color;
            }

            public string GetKey()
            {
                return _key;
            }

            public string GetDisplay()
            {
                return _display;
            }

            public void SetColor(Color color)
            {
                _color = color;
            }

            public Color GetColor()
            {
                return _color;
            }

        }
    }
}
