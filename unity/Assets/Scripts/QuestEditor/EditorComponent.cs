using System;
using UnityEngine;
using System.Collections.Generic;
using Assets.Scripts.Content;
using Assets.Scripts.UI;
using System.IO;
using Object = UnityEngine.Object;

// Super class for all editor selectable components
// Handles UI and editing
public class EditorComponent {
    
    // Reference to the selected component
    public QuestData.QuestComponent component;
    // These are used to latch if a position button has been pressed
    public bool gettingPosition = false;
    public bool gettingPositionSnap = false;
    // The name of the component
    public string name;

    public Game game;
    // This is used for creating the component rename dialog
    QuestEditorTextEdit rename;
    private readonly StringKey COMPONENT_NAME = new StringKey("val","COMPONENT_NAME");

    QuestEditorTextEdit sourceFileText;
    public QuestEditorTextEdit varText;

    UIElementEditable commentUIE;

    // The editor scroll area;
    public UIElementScrollVertical scrollArea;

    public static bool IsCollapsed = false;
    private static bool lastCollapsed = false;

    // Update redraws the selection UI
    virtual public void Update()
    {
        RefreshReference();

        game = Game.Get();

        float scrollPos = -14.5f * UIScaler.GetPixelsPerUnit();
        if (scrollArea != null && !scrollArea.ObjectDestroyed())
        {
            scrollPos = scrollArea.GetScrollPosition();
        }
        Clean();

        if (IsCollapsed != lastCollapsed)
        {
            lastCollapsed = IsCollapsed;
            ToolsButton.Refresh();
        }

        if (IsCollapsed)
        {
            UIElement expandBtn = new UIElement(Game.EDITOR);
            expandBtn.SetLocation(0, 0, 2.2f, 1.2f);
            expandBtn.SetText("<b>»</b>", new Color(0.55f, 0.85f, 1f));
            expandBtn.SetTextAlignment(TextAnchor.MiddleCenter);
            expandBtn.SetButton(delegate { IsCollapsed = false; Update(); });
            expandBtn.SetBGColor(new Color(0.06f, 0.08f, 0.12f, 0.96f));
            new UIElementBorder(expandBtn, new Color(0.45f, 0.72f, 0.95f, 0.8f));
            return;
        }

        AddScrollArea();

        float offset = 0;
        offset = DrawComponentSelection(offset);

        offset = AddSubComponents(offset);

        offset = AddSource(offset);

        offset = AddComment(offset);

        ClearStaticLabelBackgrounds(scrollArea.GetScrollTransform());
        scrollArea.SetScrollSize(offset + 1.0f);
        scrollArea.SetScrollPosition(scrollPos);

        UIThemePalette theme = UITheme.Current;
        UIElement ui = new UIElement(Game.EDITOR);
        ui.SetLocation(0, 0, 1.8f, 1.2f);
        ui.SetText("←", theme.Accent);
        ui.SetFontSize(UIScaler.GetSmallFont());
        ui.SetTextAlignment(TextAnchor.MiddleCenter);
        ui.SetButton(delegate { QuestEditorData.Back(); });
        ui.SetBGColor(theme.Surface);
        new UIElementBorder(ui, theme.BorderDefault);

        AddTitle();

        UIElement minBtn = new UIElement(Game.EDITOR);
        minBtn.SetLocation(19.2f, 0, 1.8f, 1.2f);
        minBtn.SetText("«", theme.PrimaryInk);
        minBtn.SetFontSize(UIScaler.GetSmallFont());
        minBtn.SetTextAlignment(TextAnchor.MiddleCenter);
        minBtn.SetButton(delegate { IsCollapsed = true; Update(); });
        minBtn.SetBGColor(theme.Surface);
        new UIElementBorder(minBtn, theme.BorderDefault);
    }

    protected virtual void RefreshReference()
    {
        component = Game.Get().CurrentQuest.qd.components[name];
    }

    protected virtual void AddTitle()
    {
        UIElement ui = new UIElement(Game.EDITOR);
        ui.SetLocation(1.9f, 0, 17.2f, 1.2f);
        ui.SetText(name, UITheme.Current.Accent);
        ui.SetFont(Game.Get().gameType.GetHeaderFont());
        ui.SetButton(delegate { QuestEditorData.TypeSelect(component.typeDynamic); });
        ui.ApplyThemePanel();
    }

    public void Clean()
    {
        // Clean up everything marked as 'dialog'
        foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.DIALOG))
            Object.Destroy(go);

        // Clean up everything marked as 'editor'
        foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.EDITOR))
            Object.Destroy(go);

        // Dim all components, this component will be made solid later
        Game.Get().CurrentQuest.ChangeAlphaAll();
    }

    public void AddScrollArea()
    {
        scrollArea = new UIElementScrollVertical(Game.EDITOR);
        scrollArea.SetLocation(0, 1.3f, 21, UIScaler.GetHeightUnits() - 1.3f);
        scrollArea.ApplyThemePanel();
        RectTransform scrollRt = scrollArea.GetScrollTransform().GetComponent<RectTransform>();
        if (scrollRt != null && scrollRt.parent is RectTransform viewportRt)
        {
            float ppu = UIScaler.GetPixelsPerUnit();
            viewportRt.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, 0.75f * ppu, 19.6f * ppu);
        }
    }

    protected float AddSectionHeader(float offset, string title)
    {
        UIThemePalette theme = UITheme.Current;
        UIElement header = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        header.SetLocation(0.6f, offset, 18.8f, 1.0f);
        header.SetText("<b>" + theme.SectionGlyph + title + "</b>", theme.Accent);
        header.SetFontSize(UIScaler.GetSmallerFont());
        header.SetTextAlignment(TextAnchor.MiddleLeft);
        header.SetBGColor(Color.clear);

        UIElement divider = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        divider.SetLocation(0.6f, offset + 0.98f, 18.8f, 0.06f);
        divider.SetBGColor(theme.BorderDefault);

        return offset + 1.3f;
    }

    private static void ClearStaticLabelBackgrounds(Transform container)
    {
        if (container == null) return;
        Sprite defaultFill = UIThemeSprites.GetRoundedFillSprite();
        for (int i = 0; i < container.childCount; i++)
        {
            Transform child = container.GetChild(i);
            var img = child.GetComponent<UnityEngine.UI.Image>();
            if (img == null || img.sprite != defaultFill) continue;
            if (child.GetComponent<UnityEngine.UI.Button>() != null) continue;
            if (child.GetComponent<UnityEngine.UI.InputField>() != null) continue;
            if (child.GetComponentInChildren<UnityEngine.UI.Text>(true) == null) continue;
            img.color = Color.clear;
        }
    }

    protected float AddFieldLabel(float offset, StringKey label)
    {
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.6f, offset, 18.8f, 0.95f);
        ui.SetText(label, UITheme.Current.MutedInk);
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetTextAlignment(TextAnchor.MiddleLeft);
        ui.SetBGColor(Color.clear);
        return offset + 0.98f;
    }

    protected const float GridPadX = 0.6f;
    protected const float GridWidth = 18.0f;
    protected const float LabelX = 0.6f;
    protected const float LabelW = 4.4f;
    protected const float FieldX = 5.2f;
    protected const float FieldW = 13.4f;
    protected const float RowH = 1.15f;
    protected const float RowStep = 1.6f;

    protected UIElement AddGridLabel(float offset, StringKey text)
    {
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(LabelX, offset, LabelW, RowH);
        ui.SetTextPadding(0);
        ui.SetText(text);
        ui.SetTextAlignment(TextAnchor.MiddleLeft);
        ui.SetBGColor(Color.clear);
        return ui;
    }

    protected UIElement AddGridButton(float x, float offset, float w, string text, UnityEngine.Events.UnityAction onClick, Color? textColor = null, Color? borderColor = null)
    {
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(x, offset, w, RowH);
        if (textColor.HasValue) ui.SetText(text, textColor.Value);
        else ui.SetText(text);
        ui.SetButton(onClick);
        if (borderColor.HasValue) new UIElementBorder(ui, borderColor.Value);
        else new UIElementBorder(ui);
        return ui;
    }

    virtual public float DrawComponentSelection(float offset)
    {
        UIThemePalette theme = UITheme.Current;
        offset += 0.65f;
        float halfW = (GridWidth - 0.6f) * 0.5f;
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(GridPadX, offset, halfW, RowH);
        ui.SetText(CommonStringKeys.RENAME, theme.PrimaryInk);
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetButton(delegate { Rename(); });
        ApplyThemeBtnSprite(ui, Color.white);

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(GridPadX + halfW + 0.6f, offset, halfW, RowH);
        ui.SetText(CommonStringKeys.DELETE, theme.DestructiveInk);
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetButton(delegate { Delete(); });
        ApplyThemeBtnSprite(ui, new Color(0.95f, 0.56f, 0.56f, 1f));

        return offset + RowStep;
    }

    private static void ApplyThemeBtnSprite(UIElement el, Color tint)
    {
        var img = el.GetRectTransform().GetComponent<UnityEngine.UI.Image>();
        if (img == null) return;
        img.sprite = UIThemeSprites.GetButtonSprite();
        img.type = UnityEngine.UI.Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1.6f;
        img.color = tint;
        var hover = el.GetRectTransform().GetComponent<UIElementHover>();
        if (hover != null) hover.SetBaseColor(tint);
    }

    virtual public float AddSubComponents(float offset)
    {
        return offset;
    }

    public void Delete()
    {
        // Border
        UIElement ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-6.5f), 1, 13, 4);
        new UIElementBorder(ui);

        // Heading
        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-6f), 1, 12, 1);
        ui.SetText(CommonStringKeys.CONFIRM);

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-5.5f), 3, 6, 1);
        ui.SetText(CommonStringKeys.DELETE, Color.red);
        ui.SetButton(delegate { ConfirmDelete(); });
        ui.SetBGColor(new Color(0.0f, 0.03f, 0f));
        new UIElementBorder(ui, Color.red);

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(1.5f), 3, 4, 1);
        ui.SetText(CommonStringKeys.CANCEL);
        ui.SetButton(delegate { Destroyer.Dialog(); });
        ui.SetBGColor(new Color(0.03f, 0, 0f));
        new UIElementBorder(ui);
    }

    public void ConfirmDelete()
    {
        QuestEditorData.DeleteCurrentComponent();
    }

    virtual public float AddComment(float offset)
    {
        offset += 0.4f;
        offset = AddSectionHeader(offset, "NOTES");

        commentUIE = new UIElementEditable(Game.EDITOR, scrollArea.GetScrollTransform());
        commentUIE.SetLocation(0.6f, offset, 18.8f, 15);
        commentUIE.SetText(component.comment.Replace("\\n", "\n"));
        offset += commentUIE.HeightToTextPadding(1);
        commentUIE.SetButton(delegate { SetComment(); });
        new UIElementBorder(commentUIE);

        return offset + 1;
    }

    virtual public float AddSource(float offset)
    {
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0, offset, 4, 1);
        ui.SetText(new StringKey("val", "X_COLON", (CommonStringKeys.SOURCE)));

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(4, offset, 14.5f, 1);
        ui.SetText(component.source.Replace("\\n", "\n"));
        ui.SetButton(delegate { ChangeSource(); });
        new UIElementBorder(ui);

        return offset + 2;
    }

    public void SetComment()
    {
        component.comment = commentUIE.GetText().Replace("\n", "\\n").Replace("\r", "\\n");
        Update();
    }

    virtual public float AddEventVarConditionComponents(float yOffset)
    {
        return EditorComponentVarTestsUtil.AddEventVarConditionComponents(scrollArea.GetScrollTransform(), 0.5f, yOffset, component, Update);
    }

    virtual public float AddEventVarOperationComponents(float offset)
    {
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(0.5f, offset, 18, 1);
        ui.SetText(new StringKey("val", "X_COLON", CommonStringKeys.ASSIGN));

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(18.5f, offset++, 1, 1);
        ui.SetText(CommonStringKeys.PLUS, Color.green);
        ui.SetButton(delegate { AddAssignOp(); });
        new UIElementBorder(ui, Color.green);

        foreach (VarOperation op in component.operations)
        {
            VarOperation tmp = op;
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(0.5f, offset, 8.5f, 1);
            ui.SetText(op.var);
            new UIElementBorder(ui);

            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(9, offset, 2, 1);
            ui.SetText(op.operation);
            ui.SetButton(delegate { SetAssignOpp(tmp); });
            new UIElementBorder(ui);

            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(11, offset, 7.5f, 1);
            ui.SetText(op.value);
            ui.SetButton(delegate { EditorComponentVarTestsUtil.SetValue(tmp, Update); });
            new UIElementBorder(ui);

            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(18.5f, offset++, 1, 1);
            ui.SetText(CommonStringKeys.MINUS, Color.red);
            ui.SetButton(delegate { RemoveOp(tmp); });
            new UIElementBorder(ui, Color.red);
        }
        return offset + 1;
    }

    // This is called by the editor
    virtual public void MouseDown()
    {
        Game game = Game.Get();
        // Are we looking for a position?
        if (!gettingPosition) return;

        // Get the location
        component.location = game.cc.GetMouseBoardPlane();
        if (gettingPositionSnap)
        {
            // Get a rounded location
            component.location = game.cc.GetMouseBoardRounded(game.gameType.SelectionRound());
            if (component is QuestData.Tile)
            {
                // Tiles have special rounding
                component.location = game.cc.GetMouseBoardRounded(game.gameType.TileRound());
            }
        }
        // Unlatch
        gettingPosition = false;
        // Redraw component
        Game.Get().CurrentQuest.Remove(component.sectionName);
        Game.Get().CurrentQuest.Add(component.sectionName);
        // Update UI
        Update();
    }

    virtual public void GetPosition(bool snap=true)
    {
        // Set latch, wait for button press
        gettingPosition = true;
        gettingPositionSnap = snap;
    }

    // Open a dialog to rename this component
    public void Rename()
    {
        string name = component.sectionName.Substring(component.typeDynamic.Length);
        //The component name wont be translated but all name relative keys need to be updated
        rename =  new QuestEditorTextEdit(COMPONENT_NAME, name,s => RenameFinished());
        rename.EditText();
    }

    // Item renamed
    public void RenameFinished()
    {
        // Remove all not allowed characters from name
        string newName = System.Text.RegularExpressions.Regex.Replace(rename.value, "[^A-Za-z0-9_]", "");
        // Must have a name
        if (newName == string.Empty) return;
        // Add type
        string baseName = component.typeDynamic + newName;
        // Find first available unique name
        string name = baseName;
        // If nothing has changed, skip renaming
        if (component.sectionName.Equals(baseName, System.StringComparison.Ordinal)) return;
        Game game = Game.Get();
        int i = 0;
        while (game.CurrentQuest.qd.components.ContainsKey(name))
        {
            name = baseName + i++;
        }

        // Update all references to this component
        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in game.CurrentQuest.qd.components)
        {
            kv.Value.ChangeReference(component.sectionName, name);
        }

        LocalizationRead.dicts["qst"].RenamePrefix(component.sectionName + ".", name + ".");

        // Old Localization Entryes need to be renamed? Maybe not
        // Change all entrys related with old name to key new name
        //LocalizationRead.dicts["qst"].ChangeReference(component.sectionName, name);

        // Remove component by old name
        game.CurrentQuest.qd.components.Remove(component.sectionName);
        game.CurrentQuest.Remove(component.sectionName);
        component.sectionName = name;
        // Add component with new name
        game.CurrentQuest.qd.components.Add(component.sectionName, component);
        game.CurrentQuest.Add(component.sectionName);
        // Reselect with new name
        QuestEditorData.SelectComponent(component.sectionName);
    }

    public void ChangeSource()
    {
        UIWindowSelectionList select = new UIWindowSelectionList(SelectSource, CommonStringKeys.SELECT_FILE);

        select.AddItem("{NEW:File}", true);
        string relativePath = new FileInfo(Path.GetDirectoryName(Game.Get().CurrentQuest.qd.questPath)).FullName;
        foreach(string s in Directory.GetFiles(relativePath, "*.ini", SearchOption.AllDirectories))
        {
            select.AddItem(s.Substring(relativePath.Length + 1));
        }
        select.Draw();
    }

    public void SelectSource(string source)
    {
        if (source.Equals("{NEW:File}"))
        {
            sourceFileText = new QuestEditorTextEdit(CommonStringKeys.FILE, "", s => NewSource());
            sourceFileText.EditText();
        }
        else
        {
            SetSource(source);
        }
    }

    public void NewSource()
    {
        string s = sourceFileText.value;
        if (!s.Substring(s.Length - 4, 4).Equals(".ini"))
        {
            s += ".ini";
        }
        SetSource(s);
    }

    public void SetSource(string source)
    {
        component.source = source;
        Update();
    }

    public void AddAssignOp()
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }

        UIWindowSelectionListTraits select = new UIWindowSelectionListTraits(delegate (string s)
        {
            EditorComponentVarTestsUtil.SelectAddOp(s, component, () => Update(), false); }, CommonStringKeys.SELECT_VAR);
        Dictionary<string, IEnumerable<string>> traits = new Dictionary<string, IEnumerable<string>>();
        traits.Add(CommonStringKeys.TYPE.Translate(), new string[] { "Quest" });
        select.AddItem("{" + CommonStringKeys.NEW.Translate() + "}", "{NEW}", traits, true);

        EditorComponentVarTestsUtil.AddQuestVars(select);

        select.Draw();
    }

    public void SetAssignOpp(VarOperation op)
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }

        UIWindowSelectionList select = new UIWindowSelectionList(delegate (string s) { EditorComponentVarTestsUtil.SelectSetOp(op, s, Update); }, new StringKey("val", "SELECT", CommonStringKeys.OP));

        select.AddItem("=");
        select.AddItem("+");
        select.AddItem("-");
        select.AddItem("*");
        select.AddItem("/");
        select.AddItem("%");

        select.Draw();
    }


    // only tests element are removed by index

    // only operations element are removed by operation
    public void RemoveOp(VarOperation op)
    {
        if (component.operations.Contains(op))
            component.operations.Remove(op);
        Update();
    }


    
    // Helper for selecting custom images
    protected void SetCustomImage(System.Action<string> onSelect)
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }

        UIWindowSelectionListImage select = new UIWindowSelectionListImage(new UnityEngine.Events.UnityAction<string>(onSelect), new StringKey("val", "SELECT", new StringKey("val", "CUSTOM_IMAGE")));
        select.AddItem("{NONE}", "", true);

        Dictionary<string, IEnumerable<string>> traits = new Dictionary<string, IEnumerable<string>>();
        traits.Add(CommonStringKeys.SOURCE.Translate(), new string[] { CommonStringKeys.FILE.Translate() });

        string relativePath = new FileInfo(Path.GetDirectoryName(Game.Get().CurrentQuest.qd.questPath)).FullName;
        foreach (string s in Directory.GetFiles(relativePath, "*.png", SearchOption.AllDirectories))
        {
            select.AddItem(s.Substring(relativePath.Length + 1), traits);
        }
        foreach (string s in Directory.GetFiles(relativePath, "*.jpg", SearchOption.AllDirectories))
        {
            select.AddItem(s.Substring(relativePath.Length + 1), traits);
        }



        foreach (ImageData imageData in Game.Get().cd.Values<ImageData>())
        {
            select.AddItem(imageData);
        }
        select.ExcludeExpansions();
        select.Draw();
    }
}