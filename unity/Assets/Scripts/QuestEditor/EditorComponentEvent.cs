using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Content;
using Assets.Scripts.UI;

public class EditorComponentEvent : EditorComponent
{
    //  Not used yet
    //private readonly StringKey NEXT_EVENTS = new StringKey("val", "NEXT_EVENTS");
    //private readonly StringKey VARS = new StringKey("val", "VARS");
    private readonly StringKey VAR = new StringKey("val", "VAR");
    private readonly StringKey VAR_NAME = new StringKey("val", "VAR_NAME");
    private readonly StringKey MIN_CAM = new StringKey("val", "MIN_CAM");
    private readonly StringKey MAX_CAM = new StringKey("val", "MAX_CAM");
    private readonly StringKey UNUSED = new StringKey("val", "UNUSED");
    private readonly StringKey HIGHLIGHT = new StringKey("val", "HIGHLIGHT");
    private readonly StringKey CAMERA = new StringKey("val", "CAMERA");
    private readonly StringKey REMOVE_COMPONENTS = new StringKey("val", "REMOVE_COMPONENTS");
    private readonly StringKey ADD_COMPONENTS = new StringKey("val", "ADD_COMPONENTS");
    private readonly StringKey MAX = new StringKey("val", "MAX");
    private readonly StringKey MIN = new StringKey("val", "MIN");
    private readonly StringKey DIALOG = new StringKey("val", "DIALOG");
    private readonly StringKey SELECTION = new StringKey("val", "SELECTION");
    private readonly StringKey AUDIO = new StringKey("val", "AUDIO");
    private readonly StringKey MUSIC = new StringKey("val", "MUSIC");
    private readonly StringKey CONTINUE = new StringKey("val", "CONTINUE");
    private readonly StringKey QUOTA = new StringKey("val","QUOTA");
    private readonly StringKey BUTTONS = new StringKey("val","BUTTONS");
    private readonly StringKey BUTTON = new StringKey("val", "BUTTON");
    
    QuestData.Event eventComponent;

    UIElementEditablePaneled eventTextUIE;
    UIElementEditable quotaUIE;
    List<UIElementEditable> buttonUIE;

    public EditorComponentEvent(string nameIn) : base()
    {
        Game game = Game.Get();
        eventComponent = game.CurrentQuest.qd.components[nameIn] as QuestData.Event;
        component = eventComponent;
        name = component.sectionName;
        Update();
    }

    override protected void RefreshReference()
    {
        base.RefreshReference();
        eventComponent = component as QuestData.Event;
    }

    override public float AddSubComponents(float offset)
    {
        offset = AddPosition(offset);

        offset = AddSubEventComponents(offset);

        offset = AddEventDialog(offset);

        offset = AddEventTrigger(offset);

        UIThemePalette theme = UITheme.Current;

        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 4, 1);
        ui.SetText(new StringKey("val", "X_COLON", AUDIO));

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(4, offset, 14, 1);
        if (string.IsNullOrEmpty(eventComponent.audio))
        {
            ui.SetText("None (Click to Set)", theme.MutedInk);
        }
        else
        {
            ui.SetText(eventComponent.audio);
        }
        ui.SetButton(delegate { SetAudio(); });
        new UIElementBorder(ui);
        offset += 1.4f;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 4, 1);
        ui.SetText(new StringKey("val", "X_COLON", MUSIC));

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(4, offset, 1, 1);
        ui.SetText(CommonStringKeys.PLUS, theme.Accent);
        ui.SetButton(delegate { AddMusic(0); });
        new UIElementBorder(ui, theme.BorderDefault);
        offset += 1.35f;

        int index;
        for (index = 0; index < eventComponent.music.Count; index++)
        {
            int i = index;
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(0.5f, offset, 1, 1);
            ui.SetText(CommonStringKeys.MINUS, theme.DestructiveInk);
            ui.SetButton(delegate { RemoveMusic(i); });
            new UIElementBorder(ui, theme.DestructiveInk);

            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(4, offset, 10, 1);
            ui.SetText(eventComponent.music[index]);
            new UIElementBorder(ui);

            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(14, offset, 1, 1);
            ui.SetText(CommonStringKeys.PLUS, theme.Accent);
            ui.SetButton(delegate { AddMusic(i + 1); });
            new UIElementBorder(ui, theme.BorderDefault);
            offset += 1.3f;
        }
        offset += 0.3f;

        if (game.gameType is D2EGameType)
        {
            offset = AddHeroSelection(offset);
        }

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0f, offset, 13.0f, 1);
        ui.SetText(ADD_COMPONENTS);
        ui.SetTextAlignment(TextAnchor.MiddleLeft);

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(13.5f, offset, 4.5f, 1);
        ui.SetText("+ Add", theme.Accent);
        ui.SetButton(delegate { AddVisibility(true); });
        new UIElementBorder(ui, theme.BorderDefault);
        offset += 1.35f;

        for (index = 0; index < eventComponent.addComponents.Length; index++)
        {
            int i = index;

            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetText(eventComponent.addComponents[index]);
            ui.SetButton(delegate { AddVisibility(true, i); });
            if (game.CurrentQuest.qd.components.ContainsKey(eventComponent.addComponents[i]))
            {
                ui.SetLocation(0.5f, offset, 17, 1);
                UIElement link = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
                link.SetLocation(17.5f, offset, 1, 1);
                link.SetText("<b>⇨</b>", theme.Accent);
                link.SetTextAlignment(TextAnchor.LowerCenter);
                link.SetButton(delegate { QuestEditorData.SelectComponent(eventComponent.addComponents[i]); });
                new UIElementBorder(link, theme.BorderActive);
            }
            else
            {
                ui.SetLocation(0.5f, offset, 18, 1);
            }
            new UIElementBorder(ui);

            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(18.5f, offset, 1, 1);
            ui.SetText(CommonStringKeys.MINUS, theme.DestructiveInk);
            ui.SetButton(delegate { RemoveVisibility(i, true); });
            new UIElementBorder(ui, theme.DestructiveInk);
            offset += 1.3f;
        }
        offset += 0.3f;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0f, offset, 13.0f, 1);
        ui.SetText(REMOVE_COMPONENTS);
        ui.SetTextAlignment(TextAnchor.MiddleLeft);

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(13.5f, offset, 4.5f, 1);
        ui.SetText("+ Add", theme.Accent);
        ui.SetButton(delegate { AddVisibility(false); });
        new UIElementBorder(ui, theme.BorderDefault);
        offset += 1.35f;

        for (index = 0; index < eventComponent.removeComponents.Length; index++)
        {
            int i = index;
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetText(eventComponent.removeComponents[index]);
            ui.SetButton(delegate { AddVisibility(false, i); });
            if (game.CurrentQuest.qd.components.ContainsKey(eventComponent.removeComponents[i]))
            {
                ui.SetLocation(0.5f, offset, 17, 1);
                UIElement link = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
                link.SetLocation(17.5f, offset, 1, 1);
                link.SetText("<b>⇨</b>", Color.cyan);
                link.SetTextAlignment(TextAnchor.LowerCenter);
                link.SetButton(delegate { QuestEditorData.SelectComponent(eventComponent.removeComponents[i]); });
                new UIElementBorder(link, Color.cyan);
            }
            else
            {
                ui.SetLocation(0.5f, offset, 18, 1);
            }
            new UIElementBorder(ui);

            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(18.5f, offset++, 1, 1);
            ui.SetText(CommonStringKeys.MINUS, Color.red);
            ui.SetButton(delegate { RemoveVisibility(i, false); });
            new UIElementBorder(ui, Color.red);
        }
        offset++;

        offset = AddNextEventComponents(offset);

        offset = AddEventVarConditionComponents(offset);

        offset = AddEventVarOperationComponents(offset);

        Highlight();
        return offset;
    }

    private static bool snapPlacement = true;

    virtual public float AddPosition(float offset)
    {
        UIThemePalette theme = UITheme.Current;
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 4, 1);
        ui.SetText(new StringKey("val", "X_COLON", CommonStringKeys.POSITION));

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(4, offset, 8.5f, 1);
        ui.SetText("Set Position");
        ui.SetButton(delegate { GetPosition(snapPlacement); });
        new UIElementBorder(ui);

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(13.0f, offset, 5.0f, 1);
        ui.SetText(snapPlacement ? "Grid: Snap" : "Grid: Free", theme.Accent);
        ui.SetButton(delegate { snapPlacement = !snapPlacement; Update(); });
        new UIElementBorder(ui, theme.BorderDefault);

        AddLocationType(offset);

        return offset + 2;
    }

    virtual public void AddLocationType(float offset)
    {
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(14, offset, 4, 1);
        ui.SetButton(delegate { PositionTypeCycle(); });
        new UIElementBorder(ui);
        if (eventComponent.minCam)
        {
            ui.SetText(MIN_CAM);
        }
        else if (eventComponent.maxCam)
        {
            ui.SetText(MAX_CAM);
        }
        else if (!eventComponent.locationSpecified)
        {
            ui.SetText(UNUSED);
        }
        else if (eventComponent.highlight)
        {
            ui.SetText(HIGHLIGHT);
        }
        else
        {
            ui.SetText(CAMERA);
        }
    }

    virtual public float AddSubEventComponents(float offset)
    {
        return offset;
    }

    virtual public float AddEventDialog(float offset)
    {
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset++, 20, 1);
        ui.SetText(new StringKey("val", "X_COLON", DIALOG));

        eventTextUIE = new UIElementEditablePaneled(Game.EDITOR, scrollArea.GetScrollTransform());
        eventTextUIE.SetLocation(0.5f, offset, 19, 18);
        eventTextUIE.SetText(eventComponent.text.Translate(true));
        offset += eventTextUIE.HeightToTextPadding(1);
        eventTextUIE.SetButton(delegate { UpdateText(); });
        new UIElementBorder(eventTextUIE);
        return offset + 1;
    }

    virtual public float AddEventTrigger(float offset)
    {
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 4, 1);
        ui.SetText(new StringKey("val", "X_COLON", CommonStringKeys.TRIGGER));

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(4, offset, 10, 1);
        ui.SetText(eventComponent.trigger);
        ui.SetButton(delegate { SetTrigger(); });
        new UIElementBorder(ui);
        return offset + 2;
    }

    virtual public float AddHeroSelection(float offset)
    {
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 4, 1);
        ui.SetText(new StringKey("val", "X_COLON", SELECTION));

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(4, offset, 14.5f, 1);
        ui.SetText(eventComponent.heroListName);
        ui.SetButton(delegate { SetHighlight(); });
        new UIElementBorder(ui);

        if (game.CurrentQuest.qd.components.ContainsKey(eventComponent.heroListName))
        {
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(18.5f, offset, 1, 1);
            ui.SetText("<b>⇨</b>", Color.cyan);
            ui.SetTextAlignment(TextAnchor.LowerCenter);
            ui.SetButton(delegate { QuestEditorData.SelectComponent(eventComponent.heroListName); });
            new UIElementBorder(ui, Color.cyan);
        }
        offset++;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(4, offset, 3, 1);
        ui.SetText(new StringKey("val", "X_COLON", MIN));

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(7, offset, 2, 1);
        ui.SetText(eventComponent.minHeroes.ToString());
        ui.SetButton(delegate { SetHeroCount(false); });
        new UIElementBorder(ui);

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(9, offset, 3, 1);
        ui.SetText(new StringKey("val", "X_COLON", MAX));

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(12, offset, 2, 1);
        ui.SetText(eventComponent.maxHeroes.ToString());
        ui.SetButton(delegate { SetHeroCount(true); });
        new UIElementBorder(ui);
        return offset + 2;
    }

    virtual public float AddNextEventComponents(float offset)
    {
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 4, 1);
        ui.SetText(new StringKey("val", "X_COLON", QUOTA));

        if (eventComponent.quotaVar.Length == 0)
        {
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(4, offset, 5, 1);
            ui.SetText(new StringKey("val", "NUMBER"));
            ui.SetButton(delegate { SetQuotaVar(); });
            new UIElementBorder(ui);

            // Quota dont need translation
            quotaUIE = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
            quotaUIE.SetLocation(9, offset, 2, 1);
            quotaUIE.SetText(eventComponent.quota.ToString());
            quotaUIE.SetButton(delegate { SetQuota(); });
            quotaUIE.SetSingleLine();
            new UIElementBorder(quotaUIE);
        }
        else
        {
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(4, offset, 5, 1);
            ui.SetText(new StringKey("val", "VAR"));
            ui.SetButton(delegate { SetQuotaInt(); });
            new UIElementBorder(ui);

            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(9, offset, 9, 1);
            ui.SetText(eventComponent.quotaVar);
            ui.SetButton(delegate { SetQuotaVar(); });
            new UIElementBorder(ui);
        }
        offset += 2;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 4, 1);
        ui.SetText(new StringKey("val", "X_COLON", new StringKey("val", "NEXT_EVENTS")));

        string randomButton = "Ordered";
        if (eventComponent.randomEvents) randomButton = "Random";
        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(4, offset, 4, 1);
        ui.SetText(new StringKey("val", randomButton));
        ui.SetButton(delegate { ToggleRandom(); });
        new UIElementBorder(ui);
        offset += 2;

        UIThemePalette theme = UITheme.Current;
        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0f, offset, 18, 1);
        ui.SetText(new StringKey("val", "X_COLON", BUTTONS));
        ui.SetTextAlignment(TextAnchor.MiddleLeft);

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(18.5f, offset, 1, 1);
        ui.SetText(CommonStringKeys.PLUS, theme.Accent);
        ui.SetButton(delegate { AddButton(); });
        new UIElementBorder(ui, theme.BorderDefault);
        offset += 1.35f;

        int button = 1;
        int index = 0;
        float lastButtonOffset = 0;
        buttonUIE = new List<UIElementEditable>();
        foreach (QuestButtonData nextEvent in eventComponent.buttons)
        {
            lastButtonOffset = offset;
            int buttonTmp = button++;

            StringKey buttonLabel = eventComponent.buttons[buttonTmp - 1].Label;
            string colorRGB = ColorUtil.FromName(eventComponent.buttons[buttonTmp - 1].Color);
            Color32 c = Color.white;
            c.r = (byte)System.Convert.ToByte(colorRGB.Substring(1, 2), 16);
            c.g = (byte)System.Convert.ToByte(colorRGB.Substring(3, 2), 16);
            c.b = (byte)System.Convert.ToByte(colorRGB.Substring(5, 2), 16);
            if (colorRGB.Length == 9)
                c.a = (byte)System.Convert.ToByte(colorRGB.Substring(7, 2), 16);
            else
                c.a = 255; // opaque by default

            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(0.5f, offset, 3, 1);
            ui.SetText(new StringKey("val", "COLOR"), c);
            ui.SetButton(delegate { SetButtonColor(buttonTmp); });
            new UIElementBorder(ui, c);

            UIElementEditable buttonEdit = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
            buttonEdit.SetLocation(3.5f, offset, 15, 1);
            buttonEdit.SetText(buttonLabel);
            buttonEdit.SetButton(delegate { UpdateButtonLabel(buttonTmp); });
            buttonEdit.SetSingleLine();
            new UIElementBorder(buttonEdit);
            buttonUIE.Add(buttonEdit);
            offset += 1.3f;

            index = 0;
            foreach (string s in nextEvent.EventNames)
            {
                int i = index++;
                string tmpName = s;
                ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
                ui.SetLocation(0.5f, offset, 1, 1);
                ui.SetText(CommonStringKeys.PLUS, theme.Accent);
                ui.SetButton(delegate { AddEvent(i, buttonTmp); });
                new UIElementBorder(ui, theme.BorderDefault);

                ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
                ui.SetLocation(1.5f, offset, 16, 1);
                ui.SetText(s);
                ui.SetButton(delegate { SetEvent(i, buttonTmp); });
                new UIElementBorder(ui);

                if (game.CurrentQuest.qd.components.ContainsKey(tmpName))
                {
                    UIElement link = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
                    link.SetLocation(17.5f, offset, 1, 1);
                    link.SetText("<b>⇨</b>", theme.Accent);
                    link.SetTextAlignment(TextAnchor.LowerCenter);
                    link.SetButton(delegate { QuestEditorData.SelectComponent(tmpName); });
                    new UIElementBorder(link, theme.BorderActive);
                }

                ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
                ui.SetLocation(18.5f, offset, 1, 1);
                ui.SetText(CommonStringKeys.MINUS, theme.DestructiveInk);
                ui.SetButton(delegate { RemoveEvent(i, buttonTmp); });
                new UIElementBorder(ui, theme.DestructiveInk);
                offset += 1.3f;
            }

            int tmp = index;
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(0.5f, offset, 1, 1);
            ui.SetText(CommonStringKeys.PLUS, theme.Accent);
            ui.SetButton(delegate { AddEvent(tmp, buttonTmp); });
            new UIElementBorder(ui, theme.BorderDefault);
            offset += 1.4f;
            
            
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(17.5f, lastButtonOffset, 1, 1);
            ui.SetButton(delegate { EditCondition(nextEvent); });
            if (!nextEvent.HasCondition || nextEvent.ConditionFailedAction == QuestButtonAction.NONE)
            {
                ui.SetText(CommonStringKeys.CONDITION, Color.white);
                new UIElementBorder(ui, Color.white);
            }
            else if (nextEvent.ConditionFailedAction == QuestButtonAction.DISABLE)
            {
                ui.SetText(CommonStringKeys.CONDITION, Color.yellow);
                new UIElementBorder(ui, Color.yellow);
            }
            else if (nextEvent.ConditionFailedAction == QuestButtonAction.HIDE)
            {
                var orange = new Color(1f, 0.5215686f, 0.01568628f, 1f);
                ui.SetText(CommonStringKeys.CONDITION, orange);
                new UIElementBorder(ui, orange);
            }
        }

        if (lastButtonOffset != 0)
        {
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(18.5f, lastButtonOffset, 1, 1);
            ui.SetText(CommonStringKeys.MINUS, Color.red);
            ui.SetButton(delegate { RemoveButton(); });
            new UIElementBorder(ui, Color.red);
        }

        return offset + 1;
    }

    private void EditCondition(QuestButtonData nextEvent)
    {
        var editorWindowVarTestsEdit = new EditorWindowQuestButtonEdit(CommonStringKeys.TRIGGER.Translate() +  " - " + nextEvent.Label.Translate(), nextEvent, 
            button =>
        {
            nextEvent.Condition = button.Condition;
            nextEvent.RawConditionFailedAction = button.RawConditionFailedAction;
            Update();
        });
        editorWindowVarTestsEdit.Draw();
    }


    virtual public void Highlight()
    {
        if (eventComponent.locationSpecified || eventComponent.maxCam || eventComponent.minCam)
        {
            CameraController.SetCamera(eventComponent.location);
            game.tokenBoard.AddHighlight(eventComponent.location, "EventLoc", Game.EDITOR);
        }
    }

    virtual public void PositionTypeCycle()
    {
        if (eventComponent.minCam)
        {
            eventComponent.locationSpecified = false;
            eventComponent.highlight = false;
            eventComponent.maxCam = true;
            eventComponent.minCam = false;
        }
        else if (eventComponent.maxCam)
        {
            eventComponent.locationSpecified = false;
            eventComponent.highlight = false;
            eventComponent.maxCam = false;
            eventComponent.minCam = false;
        }
        else if (eventComponent.highlight)
        {
            eventComponent.locationSpecified = false;
            eventComponent.highlight = false;
            eventComponent.maxCam = false;
            eventComponent.minCam = true;
        }
        else if (eventComponent.locationSpecified)
        {
            eventComponent.locationSpecified = true;
            eventComponent.highlight = true;
            eventComponent.maxCam = false;
            eventComponent.minCam = false;
        }
        else
        {
            eventComponent.locationSpecified = true;
            eventComponent.highlight = false;
            eventComponent.maxCam = false;
            eventComponent.minCam = false;
        }
        Update();
    }

    public void UpdateText()
    {
        if (eventTextUIE.Changed())
        {
            if (eventTextUIE.Empty())
            {
                LocalizationRead.dicts["qst"].Remove(eventComponent.text_key);
                eventComponent.display = false;
            }
            else
            {
                LocalizationRead.updateScenarioText(eventComponent.text_key, eventTextUIE.GetText());
                if (eventComponent.buttons.Count == 0)
                {
                    var buttonLabel = eventComponent.genQuery("button1");
                    eventComponent.buttons.Add(new QuestButtonData(buttonLabel));
                    LocalizationRead.updateScenarioText(eventComponent.genKey("button1"),
                        CONTINUE.Translate());
                }
                if (!eventComponent.display)
                {
                    eventComponent.display = true;
                    Update();
                    return;
                }
            }
            if (!eventTextUIE.HeightAtTextPadding(1))
            {
                Update();
            }
        }
    }

    public void SetTrigger()
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }
        Game game = Game.Get();

        UIWindowSelectionListTraits select = new UIWindowSelectionListTraits(SelectEventTrigger, new StringKey("val", "SELECT", CommonStringKeys.TRIGGER));


        Dictionary<string, IEnumerable<string>> traits = new Dictionary<string, IEnumerable<string>>();
        traits.Add(CommonStringKeys.TYPE.Translate(), new string[] { new StringKey("val", "GENERAL").Translate() });
        select.AddItem("{NONE}", "", traits, true);

        bool startPresent = false;
        bool noMorale = false;
        bool eliminated = false;
        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in game.CurrentQuest.qd.components)
        {
            QuestData.Event e = kv.Value as QuestData.Event;
            if (e != null)
            {
                if (e.trigger.Equals("EventStart"))
                {
                    startPresent = true;
                }
                if (e.trigger.Equals("NoMorale"))
                {
                    noMorale = true;
                }
                if (e.trigger.Equals("Eliminated"))
                {
                    eliminated = true;
                }
            }
        }

        if (startPresent)
        {
            select.AddItem("EventStart", traits, Color.gray);
        }
        else
        {
            select.AddItem("EventStart", traits);
        }

        if (noMorale)
        {
            select.AddItem("NoMorale", traits, Color.gray);
        }
        else
        {
           select.AddItem("NoMorale", traits);
        }

        if (eliminated)
        {
            select.AddItem("Eliminated", traits, Color.gray);
        }
        else
        {
           select.AddItem("Eliminated", traits);
        }

        select.AddItem("EndRound", traits);
        select.AddItem("StartRound", traits);
        
        if (game.gameType is MoMGameType)
        {
            select.AddItem("Mythos", traits);
            select.AddItem("EndInvestigatorTurn", traits);
            select.AddItem("BeforeMonsterActivation", traits);
            select.AddItem("StartFinalRound", traits);
        }

        traits = new Dictionary<string, IEnumerable<string>>();
        traits.Add(CommonStringKeys.TYPE.Translate(), new[] { CommonStringKeys.MONSTER.Translate() });

        foreach (string monsterKey in game.cd.Keys<MonsterData>())
        {
            select.AddItem("Defeated" + monsterKey, traits);
            if (game.gameType is D2EGameType)
            {
                select.AddItem("DefeatedUnique" + monsterKey, traits);
            }
        }

        HashSet<string> vars = new HashSet<string>();
        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in game.CurrentQuest.qd.components)
        {
            if (kv.Value is QuestData.Event)
            {
                QuestData.Event e = kv.Value as QuestData.Event;
                foreach (string s in EditorComponentVarTestsUtil.ExtractVarsFromEvent(e))
                {
                    if (s[0] == '@')
                    {
                        vars.Add(s);
                    }
                }
            }
        }

        traits = new Dictionary<string, IEnumerable<string>>();
        traits.Add(CommonStringKeys.TYPE.Translate(), new string[] { CommonStringKeys.CUSTOMMONSTER.Translate() });
        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in game.CurrentQuest.qd.components)
        {
            if (kv.Value is QuestData.CustomMonster)
            {
                select.AddItem("Defeated" + kv.Key, traits);
                if (game.gameType is D2EGameType)
                {
                    select.AddItem("DefeatedUnique" + kv.Key, traits);
                }
            }
        }

        traits = new Dictionary<string, IEnumerable<string>>();
        traits.Add(CommonStringKeys.TYPE.Translate(), new string[] { CommonStringKeys.SPAWN.Translate() });

        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in game.CurrentQuest.qd.components)
        {
            if (kv.Value is QuestData.Spawn)
            {
                select.AddItem("Defeated" + kv.Key, traits);
                if (game.gameType is D2EGameType)
                {
                    select.AddItem("DefeatedUnique" + kv.Key, traits);
                }
                
            }
        }

        traits = new Dictionary<string, IEnumerable<string>>();
        traits.Add(CommonStringKeys.TYPE.Translate(), new string[] { new StringKey("val", "VARS").Translate() });

        foreach (string s in vars)
        {
            select.AddItem("Var" + s.Substring(1), traits);
        }

        select.Draw();
    }

    public void SelectEventTrigger(string trigger)
    {
        eventComponent.trigger = trigger;
        Update();
    }

    public void SetAudio()
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }
        Game game = Game.Get();

        UIWindowSelectionListTraits select = new UIWindowSelectionListAudio(SelectEventAudio, new StringKey("val", "SELECT", new StringKey("val", "AUDIO")));

        string relativePath = new FileInfo(Path.GetDirectoryName(Game.Get().CurrentQuest.qd.questPath)).FullName;

        select.AddItem("{NONE}", "", true);

        Dictionary<string, IEnumerable<string>> traits = new Dictionary<string, IEnumerable<string>>();
        traits.Add(CommonStringKeys.TYPE.Translate(), new string[] { CommonStringKeys.FILE.Translate() });

        foreach (string s in Directory.GetFiles(relativePath, "*.ogg", SearchOption.AllDirectories))
        {
            select.AddItem(s.Substring(relativePath.Length + 1), traits);
        }

        foreach (KeyValuePair<string, AudioData> kv in game.cd.GetAll<AudioData>())
        {
            traits = new Dictionary<string, IEnumerable<string>>();
            traits.Add(CommonStringKeys.TYPE.Translate(), new string[] { "FFG" });
            traits.Add(CommonStringKeys.TRAITS.Translate(), kv.Value.traits);

            select.AddItem(kv.Key, traits);
        }
        select.ExcludeExpansions();
        select.Draw();
    }

    public void SelectEventAudio(string audio)
    {
        Game game = Game.Get();
        eventComponent.audio = audio;
        if (game.cd.TryGet(eventComponent.audio, out AudioData audioData))
        {
            game.audioControl.Play(audioData.file);
        }
        else
        {
            string path = Path.GetDirectoryName(Game.Get().CurrentQuest.qd.questPath) + Path.DirectorySeparatorChar + eventComponent.audio;
            game.audioControl.Play(path);
        }
        Update();
    }

    public void AddMusic(int index)
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }
        Game game = Game.Get();

        UIWindowSelectionListTraits select = new UIWindowSelectionListAudio(delegate(string s) { SelectMusic(index, s); }, new StringKey("val", "SELECT", new StringKey("val", "AUDIO")));

        string relativePath = new FileInfo(Path.GetDirectoryName(Game.Get().CurrentQuest.qd.questPath)).FullName;

        select.AddItem("{NONE}", "", true);

        Dictionary<string, IEnumerable<string>> traits = new Dictionary<string, IEnumerable<string>>();
        traits.Add(CommonStringKeys.TYPE.Translate(), new string[] { CommonStringKeys.FILE.Translate() });

        foreach (string s in Directory.GetFiles(relativePath, "*.ogg", SearchOption.AllDirectories))
        {
            select.AddItem(s.Substring(relativePath.Length + 1), traits);
        }

        foreach (KeyValuePair<string, AudioData> kv in game.cd.GetAll<AudioData>())
        {
            traits = new Dictionary<string, IEnumerable<string>>();
            traits.Add(CommonStringKeys.TYPE.Translate(), new string[] { "FFG" });
            traits.Add(CommonStringKeys.TRAITS.Translate(), kv.Value.traits);

            select.AddItem(kv.Key, traits);
        }
        select.ExcludeExpansions();
        select.Draw();
    }

    public void SelectMusic(int index, string music)
    {
        eventComponent.music.Insert(index, music);
        Update();
    }

    public void RemoveMusic(int index)
    {
        eventComponent.music.RemoveAt(index);
        Update();
    }

    public void SetHighlight()
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }
        Game game = Game.Get();

        UIWindowSelectionListTraits select = new UIWindowSelectionListTraits(SelectEventHighlight, new StringKey("val", "SELECT", CommonStringKeys.EVENT));

        select.AddItem("{NONE}", "", true);

        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in game.CurrentQuest.qd.components)
        {
            if (kv.Value is QuestData.Event)
            {
                select.AddItem(kv.Value);
            }
        }
        select.Draw();
    }

    public void SelectEventHighlight(string eventName)
    {
        eventComponent.heroListName = eventName;
        Update();
    }

    public void SetHeroCount(bool max)
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }
        Game game = Game.Get();

        UIWindowSelectionList select = new UIWindowSelectionList(delegate(string s) { SelectEventHeroCount(max, s); }, new StringKey("val", "SELECT", CommonStringKeys.NUMBER));
        for (int i = 0; i <= game.gameType.MaxHeroes(); i++)
        {
            select.AddItem(i.ToString());
        }
        select.Draw();
    }

    public void SelectEventHeroCount(bool max, string number)
    {
        if (max)
        {
            int.TryParse(number, out eventComponent.maxHeroes);
        }
        else
        {
            int.TryParse(number, out eventComponent.minHeroes);
        }
        Update();
    }

    public void AddVisibility(bool add, int index = -1)
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }
        Game game = Game.Get();

        UIWindowSelectionListTraits select = new UIWindowSelectionListTraits(delegate (string s) { SelectAddVisibility(add, index, s); }, new StringKey("val", "SELECT", new StringKey("val", "COMPONENT")));

        Dictionary<string, IEnumerable<string>> traits = new Dictionary<string, IEnumerable<string>>();
        traits.Add(CommonStringKeys.TYPE.Translate(), new string[] { "Special" });
        traits.Add(CommonStringKeys.SOURCE.Translate(), new string[] { "Special" });

        if (!add)
        {
            select.AddItem("#boardcomponents", traits);
            select.AddItem("#monsters", traits);
            select.AddItem("#shop", traits);
            select.AddItem("#uicomponents", traits);
            select.AddItem("#doors", traits);
            select.AddItem("#tiles", traits);
            select.AddItem("#qitems", traits);
            select.AddItem("#tokens", traits);
        }

        if (game.gameType is D2EGameType)
        {
            select.AddNewComponentItem("Door");
        }
        select.AddNewComponentItem("Tile");
        select.AddNewComponentItem("Token");
        select.AddNewComponentItem("UI");
        select.AddNewComponentItem("QItem");

        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in game.CurrentQuest.qd.components)
        {
            if (kv.Value is QuestData.Door || kv.Value is QuestData.Tile || kv.Value is QuestData.Token || kv.Value is QuestData.UI)
            {
                select.AddItem(kv.Value);
            }
            if (kv.Value is QuestData.Spawn)
            {
                select.AddItem(kv.Value);
            }
            if (kv.Value is QuestData.QItem)
            {
                select.AddItem(kv.Value);
            }
        }
        select.Draw();
    }

    public void SelectAddVisibility(bool add, int index, string component)
    {
        string target = component;
        int i;
        if (component.Equals("{NEW:Door}"))
        {
            target = QuestEditorData.NextComponentName("Door", eventComponent.sectionName, game.CurrentQuest.qd.components);
            QuestData.Door door = new QuestData.Door(target);
            Game.Get().CurrentQuest.qd.components.Add(target, door);

#if UNITY_2022_2_OR_NEWER
            CameraController cc = Object.FindAnyObjectByType<CameraController>();
#else
            CameraController cc = GameObject.FindObjectOfType<CameraController>();
#endif
            door.location.x = game.gameType.TileRound() * Mathf.Round(cc.gameObject.transform.position.x / game.gameType.TileRound());
            door.location.y = game.gameType.TileRound() * Mathf.Round(cc.gameObject.transform.position.y / game.gameType.TileRound());

            game.CurrentQuest.Add(target);
        }
        if (component.Equals("{NEW:Tile}"))
        {
            target = QuestEditorData.NextComponentName("Tile", eventComponent.sectionName, game.CurrentQuest.qd.components);
            QuestData.Tile tile = new QuestData.Tile(target);
            Game.Get().CurrentQuest.qd.components.Add(target, tile);

#if UNITY_2022_2_OR_NEWER
            CameraController cc = Object.FindAnyObjectByType<CameraController>();
#else
            CameraController cc = GameObject.FindObjectOfType<CameraController>();
#endif
            tile.location.x = game.gameType.TileRound() * Mathf.Round(cc.gameObject.transform.position.x / game.gameType.TileRound());
            tile.location.y = game.gameType.TileRound() * Mathf.Round(cc.gameObject.transform.position.y / game.gameType.TileRound());

            game.CurrentQuest.Add(target);
        }
        if (component.Equals("{NEW:Token}"))
        {
            target = QuestEditorData.NextComponentName("Token", eventComponent.sectionName, game.CurrentQuest.qd.components);
            QuestData.Token token = new QuestData.Token(target);
            Game.Get().CurrentQuest.qd.components.Add(target, token);

#if UNITY_2022_2_OR_NEWER
            CameraController cc = Object.FindAnyObjectByType<CameraController>();
#else
            CameraController cc = GameObject.FindObjectOfType<CameraController>();
#endif
            token.location.x = game.gameType.TileRound() * Mathf.Round(cc.gameObject.transform.position.x / game.gameType.TileRound());
            token.location.y = game.gameType.TileRound() * Mathf.Round(cc.gameObject.transform.position.y / game.gameType.TileRound());

            game.CurrentQuest.Add(target);
        }
        if (component.Equals("{NEW:UI}"))
        {
            target = QuestEditorData.NextComponentName("UI", eventComponent.sectionName, game.CurrentQuest.qd.components);
            Game.Get().CurrentQuest.qd.components.Add(target, new QuestData.UI(target));
        }
        if (component.Equals("{NEW:QItem}"))
        {
            target = QuestEditorData.NextComponentName("QItem", eventComponent.sectionName, game.CurrentQuest.qd.components);
            Game.Get().CurrentQuest.qd.components.Add(target, new QuestData.QItem(target));
        }

        if (index != -1)
        {
            if (add)
            {
                eventComponent.addComponents[index] = target;
            }
            else
            {
                eventComponent.removeComponents[index] = target;
            }
            Update();
            return;
        }
        string[] oldC = null;

        if(add)
        {
            oldC = eventComponent.addComponents;
        }
        else
        {
            oldC = eventComponent.removeComponents;
        }
        string[] newC = new string[oldC.Length + 1];
        for (i = 0; i < oldC.Length; i++)
        {
            newC[i] = oldC[i];
        }

        newC[i] = target;

        if (add)
        {
            eventComponent.addComponents = newC;
        }
        else
        {
            eventComponent.removeComponents = newC;
        }
        Update();
    }

    public void RemoveVisibility(int index, bool add)
    {
        string[] oldC = null;

        if (add)
        {
            oldC = eventComponent.addComponents;
        }
        else
        {
            oldC = eventComponent.removeComponents;
        }

        string[] newC = new string[oldC.Length - 1];

        int j = 0;
        for (int i = 0; i < oldC.Length; i++)
        {
            if (i != index)
            {
                newC[j++] = oldC[i];
            }
        }

        if (add)
        {
            eventComponent.addComponents = newC;
        }
        else
        {
            eventComponent.removeComponents = newC;
        }
        Update();
    }

    public void ToggleRandom()
    {
        eventComponent.randomEvents = !eventComponent.randomEvents;
        Update();
    }

    public void SetQuota()
    {
        int.TryParse(quotaUIE.GetText(), out eventComponent.quota);
        Update();
    }

    public void SetQuotaInt()
    {
        eventComponent.quotaVar = "";
        Update();
    }

    public void SetQuotaVar()
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }

        UIWindowSelectionListTraits select = new UIWindowSelectionListTraits(SelectQuotaVar, new StringKey("val", "SELECT", VAR));

        Dictionary<string, IEnumerable<string>> traits = new Dictionary<string, IEnumerable<string>>();
        traits.Add(CommonStringKeys.TYPE.Translate(), new string[] { "Quest" });
        select.AddItem("{" + CommonStringKeys.NEW.Translate() + "}", "{NEW}", traits, true);

        EditorComponentVarTestsUtil.AddQuestVars(select);

        select.Draw();
    }

    public void SelectQuotaVar(string var)
    {
        if (var.Equals("{NEW}"))
        {
            varText = new QuestEditorTextEdit(VAR_NAME, "", s => NewQuotaVar());
            varText.EditText();
        }
        else
        {
            eventComponent.quotaVar = var;
            eventComponent.quota = 0;
            Update();
        }
    }

    public void NewQuotaVar()
    {
        string var = System.Text.RegularExpressions.Regex.Replace(varText.value, "[^A-Za-z0-9_]", "");
        if (var.Length > 0)
        {
            if (varText.value[0] == '%')
            {
                var = '%' + var;
            }
            if (varText.value[0] == '@')
            {
                var = '@' + var;
            }
            if (char.IsNumber(var[0]) || var[0] == '-' || var[0] == '.')
            {
                var = "var" + var;
            }
            eventComponent.quotaVar = var;
            eventComponent.quota = 0;
        }
        Update();
    }

    public void AddButton()
    {
        int count = eventComponent.buttons.Count + 1;
        var butonLabelKey = eventComponent.genQuery("button" + count);
        eventComponent.buttons.Add(new QuestButtonData(butonLabelKey));
        LocalizationRead.updateScenarioText(eventComponent.genKey("button" + count), BUTTON.Translate() + count);
        Update();
    }

    public void RemoveButton()
    {
        int count = eventComponent.buttons.Count;
        eventComponent.buttons.RemoveAt(count - 1);
        LocalizationRead.dicts["qst"].Remove(eventComponent.genKey("button" + count));
        Update();
    }

    public void SetButtonColor(int number)
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }

        UIWindowSelectionList select = new UIWindowSelectionList(delegate(string s) { SelectButtonColour(number, s); }, CommonStringKeys.SELECT_ITEM);

        foreach (string s in ColorUtil.LookUp().Keys)
        {
            select.AddItem(s);
        }

        select.Draw();
    }

    public void SelectButtonColour(int number, string color)
    {
        eventComponent.buttons[number - 1].Color = color;
        Update();
    }

    public void UpdateButtonLabel(int number)
    {
        if (!buttonUIE[number - 1].Empty() && buttonUIE[number - 1].Changed())
        {
            LocalizationRead.updateScenarioText(eventComponent.genKey("button" + number), buttonUIE[number - 1].GetText());
        }
    }

    public void SetEvent(int index, int button)
    {
        AddEvent(index, button, true);
    }

    public void AddEvent(int index, int button, bool replace = false)
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }
        Game game = Game.Get();

        UIWindowSelectionListTraits select = new UIWindowSelectionListTraits(delegate(string s) { SelectAddEvent(index, button, replace, s); }, new StringKey("val", "SELECT", CommonStringKeys.EVENT));

        select.AddNewComponentItem("Event");
        select.AddNewComponentItem("Spawn");
        if (game.gameType is MoMGameType)
        {
            select.AddNewComponentItem("Puzzle");
        }

        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in game.CurrentQuest.qd.components)
        {
            if (kv.Value is QuestData.Event)
            {
                select.AddItem(kv.Value);
            }
        }

        select.Draw();
    }

    public void SelectAddEvent(int index, int button, bool replace, string eventName)
    {
        string toAdd = eventName;
        Game game = Game.Get();
        if (eventName.Equals("{NEW:Event}"))
        {
            toAdd = QuestEditorData.NextComponentName("Event", eventComponent.sectionName, game.CurrentQuest.qd.components);
            Game.Get().CurrentQuest.qd.components.Add(toAdd, new QuestData.Event(toAdd));
        }

        if (eventName.Equals("{NEW:Spawn}"))
        {
            toAdd = QuestEditorData.NextComponentName("Spawn", eventComponent.sectionName, game.CurrentQuest.qd.components);
            Game.Get().CurrentQuest.qd.components.Add(toAdd, new QuestData.Spawn(toAdd));
        }

        if (eventName.Equals("{NEW:Puzzle}"))
        {
            toAdd = QuestEditorData.NextComponentName("Puzzle", eventComponent.sectionName, game.CurrentQuest.qd.components);
            Game.Get().CurrentQuest.qd.components.Add(toAdd, new QuestData.Puzzle(toAdd));
        }

        if (replace)
        {
            eventComponent.buttons[button - 1].EventNames[index] = toAdd;
        }
        else
        {
            eventComponent.buttons[button - 1].EventNames.Insert(index, toAdd);
        }
        Update();
    }

    public void RemoveEvent(int index, int button)
    {
        eventComponent.buttons[button - 1].EventNames.RemoveAt(index);
        Update();
    }


}
