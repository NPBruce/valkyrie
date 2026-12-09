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

    private float AddSectionHeader(float offset, string title)
    {
        UIElement header = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        header.SetLocation(0.6f, offset, 18.8f, 1.0f);
        header.SetText("<b>" + title + "</b>", new Color(0.95f, 0.85f, 0.58f));
        header.SetFontSize(UIScaler.GetSmallerFont());
        header.SetTextAlignment(TextAnchor.MiddleLeft);

        UIElement divider = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        divider.SetLocation(0.6f, offset + 0.98f, 18.8f, 0.06f);
        divider.SetBGColor(new Color(0.35f, 0.45f, 0.62f, 0.55f));

        return offset + 1.3f;
    }

    private float AddFieldLabel(float offset, StringKey label)
    {
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.6f, offset, 18.8f, 0.95f);
        ui.SetText(label, new Color(0.75f, 0.82f, 0.92f));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetTextAlignment(TextAnchor.MiddleLeft);
        return offset + 0.98f;
    }

    private float AddToggleRow(float offset, StringKey label, bool state, UnityEngine.Events.UnityAction onClick)
    {
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.6f, offset, 12.6f, 1.1f);
        ui.SetText(label, new Color(0.84f, 0.88f, 0.94f));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetTextAlignment(TextAnchor.MiddleLeft);

        UIElement toggle = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        toggle.SetLocation(13.6f, offset, 5.8f, 1.1f);
        toggle.SetButton(onClick);
        toggle.SetFontSize(UIScaler.GetSmallerFont());
        if (state)
        {
            toggle.SetText(CommonStringKeys.TRUE, new Color(0.75f, 0.98f, 0.88f));
            toggle.SetBGColor(new Color(0.10f, 0.26f, 0.20f, 0.95f));
            new UIElementBorder(toggle, new Color(0.35f, 0.85f, 0.65f, 0.9f));
        }
        else
        {
            toggle.SetText(CommonStringKeys.FALSE, new Color(0.72f, 0.78f, 0.86f));
            toggle.SetBGColor(new Color(0.08f, 0.10f, 0.14f, 0.95f));
            new UIElementBorder(toggle, new Color(0.40f, 0.48f, 0.58f, 0.7f));
        }
        return offset + 1.4f;
    }

    private void AddLabeledNumericField(
        float x,
        float offset,
        float labelWidth,
        float inputWidth,
        StringKey label,
        string initialValue,
        UnityEngine.Events.UnityAction onSubmit,
        out UIElementEditable field)
    {
        UIElement lbl = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        lbl.SetLocation(x, offset, labelWidth, 1.15f);
        lbl.SetText(label, new Color(0.84f, 0.88f, 0.94f));
        lbl.SetFontSize(UIScaler.GetSmallerFont());
        lbl.SetTextAlignment(TextAnchor.MiddleLeft);

        field = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
        field.SetLocation(x + labelWidth + 0.15f, offset, inputWidth, 1.15f);
        field.SetText(initialValue);
        field.SetSingleLine();
        field.SetButton(onSubmit);
        new UIElementBorder(field);
    }

    override public float AddSubComponents(float offset)
    {
        Game game = Game.Get();
        UIElement ui;

        offset = AddSectionHeader(offset, "GENERAL");

        offset = AddFieldLabel(offset, new StringKey("val", "NAME"));
        nameUIE = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
        nameUIE.SetLocation(0.6f, offset, 18.8f, 1.2f);
        nameUIE.SetText(game.CurrentQuest.qd.quest.name.Translate());
        nameUIE.SetButton(delegate { UpdateQuestName(); });
        nameUIE.SetSingleLine();
        new UIElementBorder(nameUIE);
        offset += 1.55f;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.6f, offset, 5.8f, 1.15f);
        ui.SetText(new StringKey("val", "X_COLON", new StringKey("val", "IMAGE")), new Color(0.84f, 0.88f, 0.94f));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetTextAlignment(TextAnchor.MiddleLeft);

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(6.6f, offset, 12.8f, 1.15f);
        ui.SetButton(delegate { Image(); });
        string imgLabel = string.IsNullOrEmpty(game.CurrentQuest.qd.quest.image) ? "{NONE}" : game.CurrentQuest.qd.quest.image;
        ui.SetText(imgLabel, new Color(0.85f, 0.92f, 1f));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(new Color(0.07f, 0.09f, 0.14f, 0.95f));
        new UIElementBorder(ui, new Color(0.45f, 0.72f, 0.95f, 0.75f));
        offset += 1.5f;

        offset = AddToggleRow(
            offset,
            new StringKey("val", "X_COLON", HIDDEN),
            game.CurrentQuest.qd.quest.hidden,
            delegate { ToggleHidden(); });

        offset = AddToggleRow(
            offset,
            new StringKey("val", "X_COLON", new StringKey("val", "DEFAULTMUSICON")),
            game.CurrentQuest.qd.quest.defaultMusicOn,
            delegate { ToggleDefaultMusicOff(); });

        offset += 0.3f;
        offset = AddSectionHeader(offset, "STORY & CREDITS");

        offset = AddFieldLabel(offset, new StringKey("val", "X_COLON", new StringKey("val", "SYNOPSYS")));
        synopsysUIE = new UIElementEditablePaneled(Game.EDITOR, scrollArea.GetScrollTransform());
        synopsysUIE.SetLocation(0.6f, offset, 18.8f, 4);
        synopsysUIE.SetText(game.CurrentQuest.qd.quest.synopsys.Translate(true));
        offset += synopsysUIE.HeightToTextPadding(1);
        synopsysUIE.SetButton(delegate { UpdateQuestSynopsys(); });
        synopsysUIE.SetMaxCharacters(100);
        new UIElementBorder(synopsysUIE);
        offset += 0.6f;

        offset = AddFieldLabel(offset, new StringKey("val", "X_COLON", new StringKey("val", "DESCRIPTION")));
        descriptionUIE = new UIElementEditablePaneled(Game.EDITOR, scrollArea.GetScrollTransform());
        descriptionUIE.SetLocation(0.6f, offset, 18.8f, 30);
        descriptionUIE.SetText(game.CurrentQuest.qd.quest.description.Translate(true));
        offset += descriptionUIE.HeightToTextPadding(1);
        descriptionUIE.SetButton(delegate { UpdateQuestDesc(); });
        new UIElementBorder(descriptionUIE);
        offset += 0.6f;

        offset = AddFieldLabel(offset, new StringKey("val", "X_COLON", new StringKey("val", "AUTHORS")));
        authorsUIE = new UIElementEditablePaneled(Game.EDITOR, scrollArea.GetScrollTransform());
        authorsUIE.SetLocation(0.6f, offset, 18.8f, 16);
        authorsUIE.SetText(game.CurrentQuest.qd.quest.authors.Translate(true));
        offset += authorsUIE.HeightToTextPadding(1);
        authorsUIE.SetButton(delegate { UpdateQuestAuth(); });
        new UIElementBorder(authorsUIE);
        offset += 0.6f;

        offset = AddFieldLabel(offset, new StringKey("val", "X_COLON", new StringKey("val", "AUTHORS_SHORT")));
        authors_shortUIE = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
        authors_shortUIE.SetLocation(0.6f, offset, 18.8f, 1.15f);
        authors_shortUIE.SetText(game.CurrentQuest.qd.quest.authors_short.Translate(true));
        offset += authors_shortUIE.HeightToTextPadding(0);
        authors_shortUIE.SetButton(delegate { UpdateQuestShortAuth(); });
        authors_shortUIE.SetSingleLine();
        authors_shortUIE.SetMaxCharacters(75);
        new UIElementBorder(authors_shortUIE);
        offset += 0.8f;

        offset = AddSectionHeader(offset, "EXPANSIONS");

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.6f, offset, 13.4f, 1.1f);
        ui.SetText(REQUIRED_EXPANSIONS, new Color(0.84f, 0.88f, 0.94f));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetTextAlignment(TextAnchor.MiddleLeft);

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(14.4f, offset, 5.0f, 1.1f);
        ui.SetButton(delegate { QuestAddPack(); });
        ui.SetText("+ Add", new Color(0.75f, 0.98f, 0.88f));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(new Color(0.08f, 0.22f, 0.16f, 0.95f));
        new UIElementBorder(ui, new Color(0.35f, 0.85f, 0.65f, 0.9f));
        offset += 1.35f;

        for (int index = 0; index < game.CurrentQuest.qd.quest.packs.Length; index++)
        {
            int i = index;
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(0.6f, offset, 16.2f, 1.1f);
            ui.SetText(new StringKey("val", game.CurrentQuest.qd.quest.packs[index]), new Color(0.90f, 0.93f, 0.98f));
            ui.SetFontSize(UIScaler.GetSmallerFont());
            ui.SetBGColor(new Color(0.07f, 0.09f, 0.13f, 0.92f));
            new UIElementBorder(ui);

            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(17.0f, offset, 2.4f, 1.1f);
            ui.SetButton(delegate { QuestRemovePack(i); });
            ui.SetText(CommonStringKeys.MINUS, new Color(1f, 0.65f, 0.65f));
            ui.SetBGColor(new Color(0.22f, 0.08f, 0.10f, 0.92f));
            new UIElementBorder(ui, new Color(0.9f, 0.4f, 0.45f, 0.85f));
            offset += 1.25f;
        }
        offset += 0.55f;

        offset = AddSectionHeader(offset, "PLAYERS & PACING");

        AddLabeledNumericField(
            0.6f,
            offset,
            6.3f,
            2.6f,
            new StringKey("val", "X_COLON", new StringKey("val", "MIN_X", game.gameType.HeroesName())),
            game.CurrentQuest.qd.quest.minHero.ToString(),
            delegate { UpdateMinHero(); },
            out minHeroUIE);

        AddLabeledNumericField(
            10.2f,
            offset,
            6.3f,
            2.7f,
            new StringKey("val", "X_COLON", new StringKey("val", "MAX_X", game.gameType.HeroesName())),
            game.CurrentQuest.qd.quest.maxHero.ToString(),
            delegate { UpdateMaxHero(); },
            out maxHeroUIE);
        offset += 1.55f;

        AddLabeledNumericField(
            0.6f,
            offset,
            6.3f,
            2.6f,
            new StringKey("val", "MIN_X", new StringKey("val", "DURATION")),
            game.CurrentQuest.qd.quest.lengthMin.ToString(),
            delegate { UpdateMinLength(); },
            out minLengthUIE);

        AddLabeledNumericField(
            10.2f,
            offset,
            6.3f,
            2.7f,
            new StringKey("val", "MAX_X", new StringKey("val", "DURATION")),
            game.CurrentQuest.qd.quest.lengthMax.ToString(),
            delegate { UpdateMaxLength(); },
            out maxLengthUIE);
        offset += 1.55f;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.6f, offset, 12.8f, 1.15f);
        ui.SetText(new StringKey("val", "DIFFICULTY"), new Color(0.84f, 0.88f, 0.94f));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetTextAlignment(TextAnchor.MiddleLeft);

        difficultyUIE = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
        difficultyUIE.SetLocation(13.6f, offset, 5.8f, 1.15f);
        difficultyUIE.SetText(game.CurrentQuest.qd.quest.difficulty.ToString());
        difficultyUIE.SetSingleLine();
        difficultyUIE.SetButton(delegate { UpdateDifficulty(); });
        new UIElementBorder(difficultyUIE);
        offset += 1.8f;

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
