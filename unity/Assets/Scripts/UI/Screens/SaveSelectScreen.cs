using System.Collections.Generic;
using Assets.Scripts.Content;
using Assets.Scripts.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI.Screens
{
    class SaveSelectScreen
    {
        public bool save;
        List<SaveManager.SaveData> saves;
        Game game = Game.Get();
        private readonly StringKey SELECT_SAVE = new StringKey("val", "SELECT_SAVE");
        private readonly StringKey SAVE = new StringKey("val", "SAVE");
        private readonly StringKey AUTOSAVE = new StringKey("val", "AUTOSAVE");

        public SaveSelectScreen(bool performSave = false, Texture2D s = null)
        {
            save = performSave;
            if (!save)
            {
                Destroyer.Destroy();
            }

            saves = SaveManager.GetSaves();
            CreateElements();
        }

        private void CreateElements()
        {
            if (!save)
            {
                UIThemeSprites.AddScreenBackdrop();
            }

            float totalW = UIScaler.GetWidthUnits();
            float panelW = Mathf.Min(42.0f, totalW - 4.0f);
            float panelH = 24.4f;
            float panelX = (totalW - panelW) * 0.5f;
            float panelY = 1.8f;

            UIWidgets.Panel(panelX, panelY, panelW, panelH, SELECT_SAVE.Translate());

            int visibleSlots = 0;
            for (int i = 0; i < saves.Count; i++)
            {
                if (i == 0 && save) continue;
                visibleSlots++;
            }

            float slotH = 3.8f;
            float rowGap = 0.6f;
            float contentH = visibleSlots > 0 ? (visibleSlots * slotH + (visibleSlots - 1) * rowGap) : slotH;

            var grid = new UIWidgetGrid(panelX, panelY, panelW, panelH, columns: 1, rowGap: rowGap);
            float footerY = grid.CenterContentAndFooter(contentHeight: contentH, footerHeight: 2.2f, footerGap: 1.2f);

            for (int i = 0; i < saves.Count; i++)
            {
                if (i == 0 && save) continue;

                int slotIdx = i;
                UIWidgetCell cell = grid.NextCell(0, slotH);
                if (saves[i].valid)
                {
                    DrawValidSaveSlot(cell, slotIdx, saves[i]);
                }
                else
                {
                    DrawEmptySaveSlot(cell, slotIdx);
                }
            }

            float center = panelX + panelW * 0.5f;
            float btnW = 10.4f;
            if (save)
            {
                UIWidgets.Button(center - btnW * 0.5f, footerY, btnW, 2.2f, CommonStringKeys.CANCEL.Translate(), Destroyer.Dialog, UIWidgetButtonStyle.Destructive);
            }
            else
            {
                UIWidgets.Button(center - btnW * 0.5f, footerY, btnW, 2.2f, CommonStringKeys.BACK.Translate(), GameStateManager.MainMenu, UIWidgetButtonStyle.Destructive);
            }
        }

        private void DrawValidSaveSlot(UIWidgetCell cell, int slotIdx, SaveManager.SaveData data)
        {
            UIThemePalette theme = UITheme.Current;
            UIElement card = new UIElement();
            card.SetLocation(cell.X, cell.Y, cell.W, cell.H);
            card.SetButton(delegate { Select(slotIdx); });
            Image bgImg = card.GetRectTransform().GetComponent<Image>();
            if (bgImg != null)
            {
                bgImg.sprite = UIThemeSprites.GetButtonSprite();
                bgImg.type = Image.Type.Sliced;
                bgImg.pixelsPerUnitMultiplier = 1.4f;
                bgImg.color = Color.white;
                var hover = card.GetRectTransform().GetComponent<UIElementHover>();
                if (hover != null) hover.SetBaseColor(Color.white);
            }

            float textOffsetX = 1.0f;
            if (data.image != null)
            {
                float thumbH = cell.H - 0.6f;
                float thumbW = thumbH * (float)data.image.width / (float)data.image.height;
                Sprite imgSprite = Sprite.Create(data.image, new Rect(0, 0, data.image.width, data.image.height), Vector2.zero, 1, 0, SpriteMeshType.FullRect);
                UIElement thumb = new UIElement();
                thumb.SetLocation(cell.X + 0.5f, cell.Y + 0.3f, thumbW, thumbH);
                thumb.SetImage(imgSprite);
                DisableRaycast(thumb);
                new UIElementBorder(thumb, theme.BorderDefault);
                textOffsetX = thumbW + 1.2f;
            }

            string name = slotIdx == 0 ? AUTOSAVE.Translate() : (SAVE.Translate() + " " + slotIdx);
            float textW = cell.W - textOffsetX - 0.8f;

            UIElement titleEl = new UIElement();
            titleEl.SetLocation(cell.X + textOffsetX, cell.Y + 0.45f, textW * 0.55f, 1.5f);
            titleEl.SetText(name, theme.PrimaryInk);
            titleEl.SetTextAlignment(TextAnchor.MiddleLeft);
            titleEl.SetFont(game.gameType.GetHeaderFont());
            titleEl.SetFontSize(UIScaler.GetSmallFont());
            titleEl.SetBGColor(Color.clear);
            DisableRaycast(titleEl);

            UIElement dateEl = new UIElement();
            dateEl.SetLocation(cell.X + textOffsetX + textW * 0.45f, cell.Y + 0.45f, textW * 0.55f, 1.5f);
            dateEl.SetText(data.saveTime.ToString(), theme.Accent);
            dateEl.SetTextAlignment(TextAnchor.MiddleRight);
            dateEl.SetFont(game.gameType.GetHeaderFont());
            dateEl.SetFontSize(UIScaler.GetSmallFont());
            dateEl.SetBGColor(Color.clear);
            DisableRaycast(dateEl);

            UIElement questEl = new UIElement();
            questEl.SetLocation(cell.X + textOffsetX, cell.Y + 2.0f, textW, 1.3f);
            questEl.SetText(data.quest_name, theme.MutedInk);
            questEl.SetTextAlignment(TextAnchor.MiddleLeft);
            questEl.SetFont(game.gameType.GetFont());
            questEl.SetFontSize(UIScaler.GetSmallFont());
            questEl.SetBGColor(Color.clear);
            DisableRaycast(questEl);
        }

        private void DrawEmptySaveSlot(UIWidgetCell cell, int slotIdx)
        {
            string label = SAVE.Translate() + " " + slotIdx + " — Empty";
            UIWidgets.Button(cell.X, cell.Y, cell.W, cell.H, label, delegate { Select(slotIdx); }, UIWidgetButtonStyle.Secondary);
        }

        private static void DisableRaycast(UIElement el)
        {
            foreach (Graphic g in el.GetTransform().GetComponentsInChildren<Graphic>(true))
            {
                g.raycastTarget = false;
            }
        }

        public void Select(int num)
        {
            if (save)
            {
                SaveManager.Save(num);
                Destroyer.Dialog();
            }
            else if (saves[num].valid)
            {
                SaveManager.Load(num);
            }
        }
    }
}
