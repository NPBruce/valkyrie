using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Content;
using Assets.Scripts.UI;
using System.IO;

public class EditorComponentQuest : EditorComponent
{
    // Not used yet
    //private readonly StringKey ACTIVE = new StringKey("val", "ACTIVE");

    private readonly StringKey HIDDEN = new StringKey("val", "HIDDEN");
    private readonly StringKey SELECT_PACK = new StringKey("val", "SELECT_PACK");
    private readonly StringKey REQUIRED_EXPANSIONS = new StringKey("val", "REQUIRED_EXPANSIONS");

    // When a component has editable boxes they use these, so that the value can be read
    public UIElementEditable nameUIE;
    public UIElementEditable minHeroUIE;
    public UIElementEditable maxHeroUIE;
    public UIElementEditable difficultyUIE;
    public UIElementEditable minLengthUIE;
    public UIElementEditable maxLengthUIE;
    public UIElementEditablePaneled descriptionUIE;
    public UIElementEditablePaneled synopsysUIE;
    public UIElementEditablePaneled authorsUIE;
    public UIElementEditable authors_shortUIE;

    // Quest is a special component with meta data
    public EditorComponentQuest()
    {
        component = null;
        name = "";
        Update();
    }

    protected override void RefreshReference()
    {
    }

    override public float AddSubComponents(float offset)
    {
        Game game = Game.Get();

        nameUIE = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
        nameUIE.SetLocation(0.5f, offset, 19, 1);
        nameUIE.SetText(game.CurrentQuest.qd.quest.name.Translate());
        nameUIE.SetButton(delegate { UpdateQuestName(); });
        nameUIE.SetSingleLine();
        new UIElementBorder(nameUIE);
        offset += 2;

        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 5, 1);
        ui.SetText(new StringKey("val", "X_COLON", HIDDEN));

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(5, offset, 3, 1);
        ui.SetButton(delegate { ToggleHidden(); });
        new UIElementBorder(ui);
        if (game.CurrentQuest.qd.quest.hidden)
        {
            ui.SetText(CommonStringKeys.TRUE);
        }
        else
        {
            ui.SetText(CommonStringKeys.FALSE);
        }
        offset += 2;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 5, 1);
        ui.SetText(new StringKey("val", "X_COLON", new StringKey("val", "IMAGE")));

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(5, offset, 14, 1);
        ui.SetButton(delegate { Image(); });
        ui.SetText(game.CurrentQuest.qd.quest.image);
        new UIElementBorder(ui);
        offset += 2;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.4f, offset, 8, 1);
        ui.SetText(new StringKey("val", "X_COLON", new StringKey("val", "DEFAULTMUSICON")));
        ui.SetTextAlignment(TextAnchor.MiddleLeft);

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(8, offset, 3, 1);
        ui.SetButton(delegate { ToggleDefaultMusicOff(); });
        new UIElementBorder(ui);
        if (game.CurrentQuest.qd.quest.defaultMusicOn)
        {
            ui.SetText(CommonStringKeys.TRUE);
        }
        else
        {
            ui.SetText(CommonStringKeys.FALSE);
        }
        offset += 2;


        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.5f, offset++, 8, 1);
        ui.SetText(new StringKey("val", "X_COLON", new StringKey("val", "DESCRIPTION")));
        ui.SetTextAlignment(TextAnchor.MiddleLeft);

        descriptionUIE = new UIElementEditablePaneled(Game.EDITOR, scrollArea.GetScrollTransform());
        descriptionUIE.SetLocation(0.5f, offset, 19, 30);
        descriptionUIE.SetText(game.CurrentQuest.qd.quest.description.Translate(true));
        offset += descriptionUIE.HeightToTextPadding(1);
        descriptionUIE.SetButton(delegate { UpdateQuestDesc(); });
        new UIElementBorder(descriptionUIE);
        offset += 1;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.5f, offset++, 30, 1);
        ui.SetText(new StringKey("val", "X_COLON", new StringKey("val", "SYNOPSYS")));
        ui.SetTextAlignment(TextAnchor.MiddleLeft);

        synopsysUIE = new UIElementEditablePaneled(Game.EDITOR, scrollArea.GetScrollTransform());
        synopsysUIE.SetLocation(0.5f, offset, 19, 4);
        synopsysUIE.SetText(game.CurrentQuest.qd.quest.synopsys.Translate(true));
        offset += synopsysUIE.HeightToTextPadding(1);
        synopsysUIE.SetButton(delegate { UpdateQuestSynopsys(); });
        synopsysUIE.SetMaxCharacters(100);
        new UIElementBorder(synopsysUIE);
        offset += 1;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.5f, offset++, 8, 1);
        ui.SetText(new StringKey("val", "X_COLON", new StringKey("val", "AUTHORS")));
        ui.SetTextAlignment(TextAnchor.MiddleLeft);

        authorsUIE = new UIElementEditablePaneled(Game.EDITOR, scrollArea.GetScrollTransform());
        authorsUIE.SetLocation(0.5f, offset, 19, 16);
        authorsUIE.SetText(game.CurrentQuest.qd.quest.authors.Translate(true));
        offset += authorsUIE.HeightToTextPadding(1);
        authorsUIE.SetButton(delegate { UpdateQuestAuth(); });
        new UIElementBorder(authorsUIE);
        offset += 1;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.5f, offset++, 35, 1);
        ui.SetText(new StringKey("val", "X_COLON", new StringKey("val", "AUTHORS_SHORT")));
        ui.SetTextAlignment(TextAnchor.MiddleLeft);

        authors_shortUIE = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
        authors_shortUIE.SetLocation(0.5f, offset, 19, 1f);
        authors_shortUIE.SetText(game.CurrentQuest.qd.quest.authors_short.Translate(true));
        offset += authors_shortUIE.HeightToTextPadding(0);
        authors_shortUIE.SetButton(delegate { UpdateQuestShortAuth(); });
        authors_shortUIE.SetSingleLine();
        authors_shortUIE.SetMaxCharacters(75);
        new UIElementBorder(authors_shortUIE);
        offset += 1;
        
        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.5f, offset, 10, 1);
        ui.SetText(REQUIRED_EXPANSIONS);

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(10.5f, offset, 1, 1);
        ui.SetButton(delegate { QuestAddPack(); });
        ui.SetText(CommonStringKeys.PLUS, Color.green);
        new UIElementBorder(ui, Color.green);

        offset += 1;
        int index;
        for (index = 0; index < game.CurrentQuest.qd.quest.packs.Length; index++)
        {
            int i = index;
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(0.5f, offset, 10, 1);
            ui.SetText(new StringKey("val", game.CurrentQuest.qd.quest.packs[index]));
            new UIElementBorder(ui);

            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(10.5f, offset, 1, 1);
            ui.SetButton(delegate { QuestRemovePack(i); });
            ui.SetText(CommonStringKeys.MINUS, Color.red);
            new UIElementBorder(ui, Color.red);
            offset += 1;
        }
        offset += 1;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 7.5f, 1);
        ui.SetText(new StringKey("val", "X_COLON", new StringKey("val", "MIN_X", game.gameType.HeroesName())));

        minHeroUIE = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
        minHeroUIE.SetLocation(7.5f, offset, 2, 1);
        minHeroUIE.SetText(game.CurrentQuest.qd.quest.minHero.ToString());
        minHeroUIE.SetSingleLine();
        minHeroUIE.SetButton(delegate { UpdateMinHero(); });
        new UIElementBorder(minHeroUIE);

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(9.5f, offset, 7.5f, 1);
        ui.SetText(new StringKey("val", "X_COLON", new StringKey("val", "MAX_X", game.gameType.HeroesName())));

        maxHeroUIE = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
        maxHeroUIE.SetLocation(17, offset, 2, 1);
        maxHeroUIE.SetText(game.CurrentQuest.qd.quest.maxHero.ToString());
        maxHeroUIE.SetSingleLine();
        maxHeroUIE.SetButton(delegate { UpdateMaxHero(); });
        new UIElementBorder(maxHeroUIE);
        offset +=2;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 7.5f, 1);
        ui.SetText(new StringKey("val", "MIN_X", new StringKey("val", "DURATION")));

        minLengthUIE = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
        minLengthUIE.SetLocation(7.5f, offset, 2, 1);
        minLengthUIE.SetText(game.CurrentQuest.qd.quest.lengthMin.ToString());
        minLengthUIE.SetSingleLine();
        minLengthUIE.SetButton(delegate { UpdateMinLength(); });
        new UIElementBorder(minLengthUIE);

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(9.5f, offset, 7.5f, 1);
        ui.SetText(new StringKey("val", "MAX_X", new StringKey("val", "DURATION")));

        maxLengthUIE = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
        maxLengthUIE.SetLocation(17, offset, 2, 1);
        maxLengthUIE.SetText(game.CurrentQuest.qd.quest.lengthMax.ToString());
        maxLengthUIE.SetSingleLine();
        maxLengthUIE.SetButton(delegate { UpdateMaxLength(); });
        new UIElementBorder(maxLengthUIE);
        offset +=2;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 7.5f, 1);
        ui.SetText(new StringKey("val", "DIFFICULTY"));

        difficultyUIE = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
        difficultyUIE.SetLocation(7.5f, offset, 3, 1);
        difficultyUIE.SetText(game.CurrentQuest.qd.quest.difficulty.ToString());
        difficultyUIE.SetSingleLine();
        difficultyUIE.SetButton(delegate { UpdateDifficulty(); });
        new UIElementBorder(difficultyUIE);
        offset +=2;

        return offset;
    }

    override public float DrawComponentSelection(float offset)
    {
        return offset + 1;
    }

    override public float AddComment(float offset)
    {
        return offset;
    }

    override public float AddSource(float offset)
    {
        return offset;
    }

    protected override void AddTitle()
    {
        UIElement ui = new UIElement(Game.EDITOR);
        ui.SetLocation(1.9f, 0, 17.2f, 1.2f);
        ui.SetText(game.gameType.QuestName(), new Color(0.95f, 0.88f, 0.68f));
        ui.SetButton(delegate { QuestEditorData.TypeSelect(); });
        ui.SetBGColor(new Color(0.06f, 0.08f, 0.12f, 0.96f));
        new UIElementBorder(ui);
    }

    public void UpdateQuestName()
    {
        if (!nameUIE.Empty() && nameUIE.Changed())
        {
            LocalizationRead.updateScenarioText(game.CurrentQuest.qd.quest.name_key, nameUIE.GetText());
        }
    }

    public void Image()
    {
        var select = new UIWindowSelectionListImage(SelectImage, new StringKey("val", "SELECT_IMAGE"));
        select.AddItem("{NONE}", "", true);
        var traits = new Dictionary<string, IEnumerable<string>>
        {
            {
                CommonStringKeys.SOURCE.Translate(),
                new string[] { CommonStringKeys.FILE.Translate() }
            }
        };
        string relativePath = new FileInfo(Path.GetDirectoryName(Game.Get().CurrentQuest.qd.questPath.Replace('\\', '/'))).FullName.Replace('\\', '/');
        foreach (string s in Directory.GetFiles(relativePath, "*.png", SearchOption.AllDirectories))
        {
            string file = s.Replace('\\', '/');
            select.AddItem(file.Substring(relativePath.Length + 1), traits);
        }
        foreach (string s in Directory.GetFiles(relativePath, "*.jpg", SearchOption.AllDirectories))
        {
            string file = s.Replace('\\', '/');
            select.AddItem(file.Substring(relativePath.Length + 1), traits);
        }
        select.Draw();
    }

    public void SelectImage(string image)
    {
        if (image == null)
        {
            game.CurrentQuest.qd.quest.image = image;
        }
        else
        {
            game.CurrentQuest.qd.quest.image = image.Replace('\\', '/');
        }
        Update();
    }

    public void UpdateQuestDesc()
    {
        if (descriptionUIE.Changed())
        {
            if (descriptionUIE.Empty())
            {
                LocalizationRead.dicts["qst"].Remove(game.CurrentQuest.qd.quest.description_key);
            }
            else
            {
                LocalizationRead.updateScenarioText(game.CurrentQuest.qd.quest.description_key, descriptionUIE.GetText());
            }
            if (!descriptionUIE.HeightAtTextPadding(1))
            {
                Update();
            }
        }
    }

    public void UpdateQuestSynopsys()
    {
        if (synopsysUIE.Changed())
        {
            if (synopsysUIE.Empty())
            {
                LocalizationRead.dicts["qst"].Remove(game.CurrentQuest.qd.quest.synopsys_key);
            }
            else
            {
                LocalizationRead.updateScenarioText(game.CurrentQuest.qd.quest.synopsys_key, synopsysUIE.GetText());
            }
            if (!synopsysUIE.HeightAtTextPadding(1))
            {
                Update();
            }
        }
    }


    public void UpdateQuestAuth()
    {
        if (authorsUIE.Changed())
        {
            if (authorsUIE.Empty())
            {
                LocalizationRead.dicts["qst"].Remove(game.CurrentQuest.qd.quest.authors_key);
            }
            else
            {
                LocalizationRead.updateScenarioText(game.CurrentQuest.qd.quest.authors_key, authorsUIE.GetText());
            }
            if (!authorsUIE.HeightAtTextPadding(1))
            {
                Update();
            }
        }
    }

    public void UpdateQuestShortAuth()
    {
        if (authors_shortUIE.Changed())
        {
            if (authors_shortUIE.Empty())
            {
                LocalizationRead.dicts["qst"].Remove(game.CurrentQuest.qd.quest.authors_short_key);
            }
            else
            {
                LocalizationRead.updateScenarioText(game.CurrentQuest.qd.quest.authors_short_key, authors_shortUIE.GetText());
            }
            if (!authors_shortUIE.HeightAtTextPadding(0))
            {
                Update();
            }
        }
    }

    public void ToggleDefaultMusicOff()
    {
        game.CurrentQuest.qd.quest.defaultMusicOn = !game.CurrentQuest.qd.quest.defaultMusicOn;
        Update();
    }

    public void ToggleHidden()
    {
        game.CurrentQuest.qd.quest.hidden = !game.CurrentQuest.qd.quest.hidden;
        Update();
    }

    public void QuestAddPack()
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }

        UIWindowSelectionList select = new UIWindowSelectionList(SelectQuestAddPack, SELECT_PACK);
        var allPacks = Game.Get().cd.allPacks;
        foreach (ContentPack pack in allPacks)
        {
            if (pack.id.Length > 0)
            {
                select.AddItem(new StringKey("val", pack.id));
            }
        }
        select.Draw();
    }

    public void SelectQuestAddPack(string pack)
    {
        string[] packs = new string[game.CurrentQuest.qd.quest.packs.Length + 1];
        int i;
        for (i = 0; i < game.CurrentQuest.qd.quest.packs.Length; i++)
        {
            packs[i] = game.CurrentQuest.qd.quest.packs[i];
        }
        packs[i] = pack;
        game.CurrentQuest.qd.quest.packs = packs;
        Update();
    }

    public void QuestRemovePack(int index)
    {
        string[] packs = new string[game.CurrentQuest.qd.quest.packs.Length - 1];

        int j = 0;
        for (int i = 0; i < game.CurrentQuest.qd.quest.packs.Length; i++)
        {
            if (i != index || i != j)
            {
                packs[j] = game.CurrentQuest.qd.quest.packs[i];
                j++;
            }
        }
        game.CurrentQuest.qd.quest.packs = packs;
        Update();
    }

    public void UpdateMinHero()
    {
        int.TryParse(minHeroUIE.GetText(), out game.CurrentQuest.qd.quest.minHero);
        if (game.CurrentQuest.qd.quest.minHero < 1)
        {
            game.CurrentQuest.qd.quest.minHero = 1;
        }
        Update();
    }

    public void UpdateMaxHero()
    {
        int.TryParse(maxHeroUIE.GetText(), out game.CurrentQuest.qd.quest.maxHero);
        if (game.CurrentQuest.qd.quest.maxHero > game.gameType.MaxHeroes())
        {
            game.CurrentQuest.qd.quest.maxHero = game.gameType.MaxHeroes();
        }
        Update();
    }

    public void UpdateMinLength()
    {
        int.TryParse(minLengthUIE.GetText(), out game.CurrentQuest.qd.quest.lengthMin);
        Update();
    }

    public void UpdateMaxLength()
    {
        int.TryParse(maxLengthUIE.GetText(), out game.CurrentQuest.qd.quest.lengthMax);
        Update();
    }

    public void UpdateDifficulty()
    {
        float.TryParse(difficultyUIE.GetText(), out game.CurrentQuest.qd.quest.difficulty);
        if (game.CurrentQuest.qd.quest.difficulty > 1)
        {
            game.CurrentQuest.qd.quest.difficulty = 1;
        }
        if (game.CurrentQuest.qd.quest.difficulty < 0)
        {
            game.CurrentQuest.qd.quest.difficulty = 0;
        }
        Update();
    }
}
