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

        float availW = UIScaler.GetWidthUnits() - 7.5f;
        float colGap = 0.65f;
        float minCardW = 10.2f;
        int cols = Mathf.Max(1, Mathf.FloorToInt((availW + colGap) / (minCardW + colGap)));
        float cardW = (availW - colGap * (cols - 1)) / cols;
        float cardH = 3.55f;
        float rowGap = 0.65f;
        float startX = 0.8f;
        float offset = 0.7f;
        int col = 0;
        buttons = new Dictionary<string, List<UIElement>>();
        foreach (string hero in heroList)
        {
            buttons.Add(hero, new List<UIElement>());

            // Should be game type specific
            Texture2D newTex = ContentData.FileToTexture(game.cd.Get<HeroData>(hero).image);

            float cardX = startX + col * (cardW + colGap);
            float cardY = offset;

            // Compact themed button card with portrait integrated inside left side
            UIElement card = new UIElement(Game.HEROSELECT, scrollArea.GetScrollTransform());
            card.SetLocation(cardX, cardY, cardW, cardH);
            card.SetText(game.cd.Get<HeroData>(hero).name.Translate(), theme.PrimaryInk);
            card.SetTextAlignment(TextAnchor.MiddleLeft);
            card.SetFontSize(UIScaler.GetSmallFont());
            var cardTxt = card.GetRectTransform().GetComponentInChildren<UnityEngine.UI.Text>();
            if (cardTxt != null)
            {
                cardTxt.verticalOverflow = VerticalWrapMode.Truncate;
                cardTxt.resizeTextForBestFit = true;
                cardTxt.resizeTextMinSize = 10;
                cardTxt.resizeTextMaxSize = UIScaler.GetSmallFont();
                float ppu = UIScaler.GetPixelsPerUnit();
                cardTxt.rectTransform.offsetMin = new Vector2(3.6f * ppu, 0f);
                cardTxt.rectTransform.offsetMax = new Vector2(-0.35f * ppu, 0f);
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

            // Portrait inside the card's left frame
            UIElement portrait = new UIElement(Game.HEROSELECT, scrollArea.GetScrollTransform());
            portrait.SetLocation(cardX + 0.35f, cardY + 0.32f, 2.9f, 2.9f);
            portrait.SetImage(newTex);
            portrait.SetButton(delegate { Select(hero); });
            buttons[hero].Add(portrait);

            col++;
            if (col >= cols)
            {
                col = 0;
                offset += cardH + rowGap;
            }
        }
        if (col > 0) offset += cardH + rowGap;
        scrollArea.SetScrollSize(offset + 0.4f);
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
