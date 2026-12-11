using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Content;
using Assets.Scripts.UI;

// Hero selection options
// This comes up when selection a hero icon to pick hero
public class HeroSelection {
    private const int LARGE_FONT_LIMIT = 40;

    public Dictionary<string, List<UIElement>> buttons;

    // Create page of options
    public HeroSelection()
    {
        Draw();
	}

    public void Draw()
    {
        // Clean up
        Destroyer.Dialog();

        Game game = Game.Get();
        UIThemePalette theme = UITheme.Current;
        // Get all available heros
        List<string> heroList = new List<string>(game.cd.Keys<HeroData>());
        heroList.Sort();

        UIElementScrollVertical scrollArea = new UIElementScrollVertical(Game.HEROSELECT);
        scrollArea.SetLocation(4.5f, 4, UIScaler.GetWidthUnits() - 5.5f, 22f);
        scrollArea.SetBGColor(theme.Surface);
        new UIElementBorder(scrollArea, theme.BorderDefault);

        float offset = 0.4f;
        bool left = true;
        buttons = new Dictionary<string, List<UIElement>>();
        float rowW = UIScaler.GetWidthUnits() - 12.2f;
        foreach (string hero in heroList)
        {
            buttons.Add(hero, new List<UIElement>());

            // Should be game type specific
            Texture2D newTex = ContentData.FileToTexture(game.cd.Get<HeroData>(hero).image);

            // Unified clickable themed button card
            UIElement card = new UIElement(Game.HEROSELECT, scrollArea.GetScrollTransform());
            float cardX = left ? 4.6f : 1.0f;
            card.SetLocation(cardX, offset + 0.55f, rowW - 4.4f, 2.5f);
            card.SetText("   " + game.cd.Get<HeroData>(hero).name.Translate(), theme.PrimaryInk);
            card.SetTextAlignment(left ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight);
            card.SetFontSize(card.GetText().Length > LARGE_FONT_LIMIT ? UIScaler.GetSmallFont() : UIScaler.GetMediumFont());
            var cardTxt = card.GetRectTransform().GetComponentInChildren<UnityEngine.UI.Text>();
            if (cardTxt != null)
            {
                cardTxt.verticalOverflow = VerticalWrapMode.Truncate;
            }
            card.SetButton(delegate { Select(hero); });
            var cardImg = card.GetRectTransform().GetComponent<UnityEngine.UI.Image>();
            if (cardImg != null)
            {
                cardImg.sprite = UIThemeSprites.GetButtonSprite();
                cardImg.type = UnityEngine.UI.Image.Type.Sliced;
                cardImg.pixelsPerUnitMultiplier = 1.6f;
                cardImg.color = Color.white;
            }
            buttons[hero].Add(card);

            // Portrait beside card
            UIElement portrait = new UIElement(Game.HEROSELECT, scrollArea.GetScrollTransform());
            float portraitX = left ? 0.8f : (rowW - 3.2f);
            portrait.SetLocation(portraitX, offset, 3.6f, 3.6f);
            portrait.SetImage(newTex);
            portrait.SetButton(delegate { Select(hero); });
            buttons[hero].Add(portrait);

            left = !left;
            offset += 3.2f;
        }
        scrollArea.SetScrollSize(offset + 0.6f);
    }

    public void Select(string name)
    {
        Game game = Game.Get();
        HeroData hData = null;
        foreach (HeroData hd  in game.cd.Values<HeroData>())
        {
            if (hd.sectionName.Equals(name))
            {
                hData = hd;
                break;
            }
        }
        foreach (Quest.Hero h in game.CurrentQuest.heroes)
        {
            if (hData == h.heroData)
            {
                return;
            }
        }
        foreach (Quest.Hero h in game.CurrentQuest.heroes)
        {
            if (h.heroData == null)
            {
                UIThemePalette theme = UITheme.Current;
                for (int i = 0; i < buttons[name].Count; i++)
                {
                    buttons[name][i].SetBGColor(new Color(0.45f, 0.45f, 0.45f, 0.72f));
                }
                h.heroData = hData;
                game.heroCanvas.UpdateImages();
                return;
            }
        }
    }

    public void Update()
    {
        UIThemePalette theme = UITheme.Current;
        foreach (KeyValuePair<string, List<UIElement>> kv in buttons)
        {
            bool selected = false;
            foreach (Quest.Hero h in Game.Get().CurrentQuest.heroes)
            {
                if (h.heroData != null && h.heroData.sectionName.Equals(kv.Key))
                {
                    selected = true;
                }
            }

            for (int i = 0; i < kv.Value.Count; i++)
            {
                kv.Value[i].SetBGColor(selected ? new Color(0.45f, 0.45f, 0.45f, 0.72f) : Color.white);
            }
        }
    }
}
