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

            // Modern dark-glass container
            UIElement ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-12), 0.5f, 24, 29);
            ui.SetBGColor(new Color(0.03f, 0.04f, 0.06f, 0.96f));
            new UIElementBorder(ui);

            // Title
            ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-11), 0.7f, 19, 1.4f);
            ui.SetText(_title, new Color(0.95f, 0.88f, 0.68f));
            ui.SetFontSize(UIScaler.GetMediumFont());
            ui.SetBGColor(Color.clear);

            // Sort Buttons
            if (_showSortButtons)
            {
                ui = new UIElement();
                ui.SetLocation(UIScaler.GetHCenter(8.5f), 0.8f, 1.3f, 1.2f);
                if (alphaSort)
                {
                    ui.SetText("1", Color.grey);
                    ui.SetBGColor(new Color(0.06f, 0.08f, 0.11f, 0.9f));
                }
                else
                {
                    ui.SetText(reverseSort ? "9" : "1", Color.white);
                    ui.SetBGColor(new Color(0.18f, 0.24f, 0.34f, 0.95f));
                }
                ui.SetButton(SortNumerical);
                new UIElementBorder(ui);

                ui = new UIElement();
                ui.SetLocation(UIScaler.GetHCenter(10.0f), 0.8f, 1.3f, 1.2f);
                if (alphaSort)
                {
                    ui.SetText(reverseSort ? "Z" : "A", Color.white);
                    ui.SetBGColor(new Color(0.18f, 0.24f, 0.34f, 0.95f));
                }
                else
                {
                    ui.SetText("A", Color.grey);
                    ui.SetBGColor(new Color(0.06f, 0.08f, 0.11f, 0.9f));
                }
                ui.SetButton(SortAlpha);
                new UIElementBorder(ui);
            }

            float listTop = 2.3f;
            if (items.Count > 6)
            {
                var searchBox = new UIElementEditable();
                searchBox.SetLocation(UIScaler.GetHCenter(-11), 2.3f, 22, 1.4f);
                searchBox.SetText(filterText);
                searchBox.SetSingleLine();
                searchBox.SetButton(delegate { filterText = searchBox.GetText(); Update(); });
                new UIElementBorder(searchBox);
                listTop = 4.0f;
            }

            UIElementScrollVertical scrollArea = new UIElementScrollVertical();
            scrollArea.SetLocation(UIScaler.GetHCenter(-11), listTop, 22, 27.0f - listTop);
            new UIElementBorder(scrollArea);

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
                ui.SetLocation(0.15f, lineNum * rowStride, 20.5f, rowH);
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

            // Cancel button
            ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-5f), 27.4f, 10, 1.6f);
            ui.SetBGColor(new Color(0.12f, 0.03f, 0.04f, 0.92f));
            ui.SetText(CommonStringKeys.CANCEL, Color.red);
            ui.SetButton(delegate
            {
                Destroyer.Dialog();
                if (callAfterCancel)
                {
                    _call(null);
                }
            });
            new UIElementBorder(ui, new Color(0.85f, 0.25f, 0.25f, 0.85f));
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
