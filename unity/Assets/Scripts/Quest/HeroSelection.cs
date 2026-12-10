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
        // Get all available heros
        List<string> heroList = new List<string>(game.cd.Keys<HeroData>());
        heroList.Sort();

        UIElementScrollVertical scrollArea = new UIElementScrollVertical(Game.HEROSELECT);
        scrollArea.SetLocation(4.5f, 4, UIScaler.GetWidthUnits() - 5.5f, 22f);

        new UIElementBorder(scrollArea);

        float offset = 0;
        bool left = true;
        buttons = new Dictionary<string, List<UIElement>>();
        UIElement ui = null;
        foreach (string hero in heroList)
        {
            buttons.Add(hero, new List<UIElement>());

            // Should be game type specific
            Texture2D newTex = ContentData.FileToTexture(game.cd.Get<HeroData>(hero).image);

            ui = new UIElement(Game.HEROSELECT, scrollArea.GetScrollTransform());
            if (left)
            {
                ui.SetLocation(3.25f, offset + 1.5f, UIScaler.GetWidthUnits() - 19, 1.5f);
            }
            else
            {
                ui.SetLocation(7.75f, offset + 1.5f, UIScaler.GetWidthUnits() - 18, 1.5f);
            }
            ui.SetBGColor(new Color(0.06f, 0.08f, 0.13f, 0.94f));
            ui.SetButton(delegate { Select(hero); });
            new UIElementBorder(ui, new Color(0.45f, 0.56f, 0.72f, 0.45f));
            buttons[hero].Add(ui);

            ui = new UIElement(Game.HEROSELECT, scrollArea.GetScrollTransform());
            if (left)
            {
                ui.SetLocation(1, offset, 4.25f, 4.25f);
            }
            else
            {
                ui.SetLocation(UIScaler.GetWidthUnits() - 11.25f, offset, 4.25f, 4.25f);
            }
            ui.SetImage(newTex);
            ui.SetButton(delegate { Select(hero); });
            buttons[hero].Add(ui);

            ui = new UIElement(Game.HEROSELECT, scrollArea.GetScrollTransform());
            if (left)
            {
                ui.SetLocation(6.25f, offset + 1.5f, UIScaler.GetWidthUnits() - 19, 1.5f);
            }
            else
            {
                ui.SetLocation(8.75f, offset + 1.5f, UIScaler.GetWidthUnits() - 20, 1.5f);
            }
            ui.SetBGColor(new Color(0.06f, 0.08f, 0.13f, 0.94f));
            ui.SetText(game.cd.Get<HeroData>(hero).name, new Color(0.92f, 0.95f, 0.99f));
            ui.SetTextAlignment(TextAnchor.MiddleLeft);
            ui.SetFontSize(ui.GetText().Length > LARGE_FONT_LIMIT ? UIScaler.GetSmallFont() : UIScaler.GetMediumFont());
            ui.SetButton(delegate { Select(hero); });
            new UIElementBorder(ui, new Color(0.45f, 0.56f, 0.72f, 0.45f));
            buttons[hero].Add(ui);

            left = !left;
            offset += 2.25f;
        }
        scrollArea.SetScrollSize(offset + 2);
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
                for (int i = 0; i < buttons[name].Count; i++)
                {
                    buttons[name][i].SetBGColor(i == 1 ? new Color(0.45f, 0.45f, 0.45f) : new Color(0.03f, 0.04f, 0.06f, 0.72f));
                }
                h.heroData = hData;
                game.heroCanvas.UpdateImages();
                return;
            }
        }
    }

    public void Update()
    {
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
                if (i == 1)
                {
                    kv.Value[i].SetBGColor(selected ? new Color(0.45f, 0.45f, 0.45f) : Color.white);
                }
                else
                {
                    kv.Value[i].SetBGColor(selected ? new Color(0.03f, 0.04f, 0.06f, 0.72f) : new Color(0.06f, 0.08f, 0.13f, 0.94f));
                }
            }
        }
    }
}
