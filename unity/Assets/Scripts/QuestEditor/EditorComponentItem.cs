using UnityEngine;
using System.Text;
using System.Collections.Generic;
using Assets.Scripts.Content;
using Assets.Scripts.UI;

public class EditorComponentItem : EditorComponent
{
    QuestData.QItem itemComponent;

    public EditorComponentItem(string nameIn) : base()
    {
        Game game = Game.Get();
        itemComponent = game.CurrentQuest.qd.components[nameIn] as QuestData.QItem;
        component = itemComponent;
        name = component.sectionName;
        Update();
    }

    override protected void RefreshReference()
    {
        base.RefreshReference();
        itemComponent = component as QuestData.QItem;
    }

    override public float AddSubComponents(float offset)
    {
        Game game = Game.Get();

        UIThemePalette theme = UITheme.Current;
        UIElement ui = null;
        if (game.gameType is MoMGameType)
        {
            AddGridLabel(offset, new StringKey("val", "X_COLON", CommonStringKeys.STARTING_ITEM));
            AddGridButton(FieldX, offset, FieldW, itemComponent.starting.ToString(), delegate { ToggleStarting(); });
            offset += RowStep;
        }

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(LabelX, offset, GridWidth - 5.0f, RowH);
        ui.SetTextPadding(0);
        ui.SetText(new StringKey("val", "X_COLON", CommonStringKeys.ITEM));
        ui.SetTextAlignment(TextAnchor.MiddleLeft);
        ui.SetBGColor(Color.clear);

        AddGridButton(FieldX + FieldW - 4.5f, offset, 4.5f, "+ Select", delegate { AddItem(); }, theme.Accent, theme.BorderDefault);
        offset += RowStep;

        for (int i = 0; i < itemComponent.itemName.Length; i++)
        {
            int tmp = i;
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetText(itemComponent.itemName[i]);
            ui.SetButton(delegate { SetItem(tmp); });
            if (game.CurrentQuest.qd.components.ContainsKey(itemComponent.itemName[tmp]))
            {
                ui.SetLocation(0.5f, offset, 17, 1);
                UIElement link = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
                link.SetLocation(17.5f, offset, 1, 1);
                link.SetText("<b>⇨</b>", Color.cyan);
                link.SetTextAlignment(TextAnchor.LowerCenter);
                link.SetButton(delegate { QuestEditorData.SelectComponent(itemComponent.itemName[tmp]); });
                new UIElementBorder(link, Color.cyan);
            }
            else
            {
                ui.SetLocation(0.5f, offset, 18, 1);
            }
            new UIElementBorder(ui);

            if (itemComponent.traits.Length > 0 || itemComponent.itemName.Length > 1 || itemComponent.traitpool.Length > 0)
            {
                ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
                ui.SetLocation(18.5f, offset, 1, 1);
                ui.SetText(CommonStringKeys.MINUS, Color.red);
                ui.SetButton(delegate { RemoveItem(tmp); });
                new UIElementBorder(ui, Color.red);
            }
            offset++;
        }

        offset++;

        float colW = (GridWidth - 0.8f) * 0.5f;
        float col1X = GridPadX;
        float col2X = GridPadX + colW + 0.8f;

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(col1X, offset, colW - 1.3f, RowH);
        ui.SetTextPadding(0);
        ui.SetText(new StringKey("val", "X_COLON", CommonStringKeys.TRAITS));
        ui.SetTextAlignment(TextAnchor.MiddleLeft);
        ui.SetBGColor(Color.clear);

        AddGridButton(col1X + colW - 1.15f, offset, 1.15f, CommonStringKeys.PLUS.Translate(), delegate { AddTrait(); }, theme.Accent, theme.BorderDefault);

        float traitOffset = offset;
        offset += 1.3f;

        for (int i = 0; i < itemComponent.traits.Length; i++)
        {
            int tmp = i;
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(col1X + 0.2f, offset, colW - 1.5f, RowH);
            ui.SetTextPadding(0);
            ui.SetText(new StringKey("val", itemComponent.traits[i]));
            ui.SetTextAlignment(TextAnchor.MiddleLeft);
            ui.SetBGColor(Color.clear);

            if (itemComponent.traits.Length > 1 || itemComponent.itemName.Length > 0 || itemComponent.traitpool.Length > 0)
            {
                AddGridButton(col1X + colW - 1.15f, offset, 1.15f, CommonStringKeys.MINUS.Translate(), delegate { RemoveTrait(tmp); }, theme.DestructiveInk, theme.DestructiveInk);
            }
            offset += 1.3f;
        }

        ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(col2X, traitOffset, colW - 1.3f, RowH);
        ui.SetTextPadding(0);
        ui.SetText("Pool Traits:");
        ui.SetTextAlignment(TextAnchor.MiddleLeft);
        ui.SetBGColor(Color.clear);

        AddGridButton(col2X + colW - 1.15f, traitOffset, 1.15f, CommonStringKeys.PLUS.Translate(), delegate { AddTrait(true); }, theme.Accent, theme.BorderDefault);
        traitOffset += 1.3f;

        for (int i = 0; i < itemComponent.traitpool.Length; i++)
        {
            int tmp = i;
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(col2X + 0.2f, traitOffset, colW - 1.5f, RowH);
            ui.SetTextPadding(0);
            ui.SetText(new StringKey("val", itemComponent.traitpool[i]));
            ui.SetTextAlignment(TextAnchor.MiddleLeft);
            ui.SetBGColor(Color.clear);

            if (itemComponent.traitpool.Length > 1 || itemComponent.itemName.Length > 0 || itemComponent.traits.Length > 0)
            {
                AddGridButton(col2X + colW - 1.15f, traitOffset, 1.15f, CommonStringKeys.MINUS.Translate(), delegate { RemoveTraitPool(tmp); }, theme.DestructiveInk, theme.DestructiveInk);
            }
            traitOffset += 1.3f;
        }
        if (offset < traitOffset) offset = traitOffset;

        if ((itemComponent.traits.Length + itemComponent.traitpool.Length) > 0 && game.cd != null)
        {
            int matchCount = Quest.CountMatchingItems(itemComponent, game.cd.GetAll<ItemData>());
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(GridPadX, offset, GridWidth, RowH);
            ui.SetTextPadding(0);
            ui.SetTextAlignment(TextAnchor.MiddleLeft);
            ui.SetBGColor(Color.clear);
            if (matchCount == 0)
            {
                ui.SetText("Warning: 0 matching items for selected traits", theme.DestructiveInk);
            }
            else
            {
                ui.SetText("Matching items: " + matchCount, theme.MutedInk);
            }
            offset += RowStep;
        }

        offset++;

        offset = AddInspect(offset);

        if (itemComponent.starting)
        {
            if(itemComponent.tests==null)
                itemComponent.tests = new VarTests();

            offset = AddEventVarConditionComponents(offset);
        }

        return offset;
    }

    public float AddInspect(float offset)
    {
        if (!(game.gameType is MoMGameType)) return offset;

        UIThemePalette theme = UITheme.Current;
        AddGridLabel(offset, new StringKey("val", "X_COLON", new StringKey("val", "INSPECT")));
        float btnW = itemComponent.inspect.Length > 0 ? (FieldW - 1.5f) : FieldW;
        AddGridButton(
            FieldX,
            offset,
            btnW,
            string.IsNullOrEmpty(itemComponent.inspect) ? "None (Click to Set)" : itemComponent.inspect,
            delegate { PickInpsect(); },
            string.IsNullOrEmpty(itemComponent.inspect) ? theme.MutedInk : (Color?)null);

        if (itemComponent.inspect.Length > 0)
        {
            UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(FieldX + FieldW - 1.2f, offset, 1.2f, RowH);
            ui.SetText("<b>⇨</b>", theme.Accent);
            ui.SetTextAlignment(TextAnchor.LowerCenter);
            ui.SetButton(delegate { QuestEditorData.SelectComponent(itemComponent.inspect); });
            new UIElementBorder(ui, theme.BorderActive);
        }
        return offset + RowStep;
    }

    public void ToggleStarting()
    {
        itemComponent.starting = !itemComponent.starting;
        Update();
    }

    public void AddItem()
    {
        SetItem(-1);
    }

    public void SetItem(int index)
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }
        Game game = Game.Get();
        UIWindowSelectionListTraits select = new UIWindowSelectionListTraits(delegate(string s) { SelectAddItem(index, s); }, CommonStringKeys.SELECT_ITEM);

        Dictionary<string, IEnumerable<string>> traits = new Dictionary<string, IEnumerable<string>>();
        traits.Add(CommonStringKeys.SOURCE.Translate(), new string[] { "Quest" });

        HashSet<string> usedItems = new HashSet<string>();
        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in game.CurrentQuest.qd.components)
        {
            QuestData.QItem i = kv.Value as QuestData.QItem;
            if (i != null)
            {
                select.AddItem(i.sectionName, traits);
                if (i.traits.Length == 0 && i.traitpool.Length == 0)
                {
                    usedItems.Add(i.itemName[0]);
                }
            }
        }

        foreach (KeyValuePair<string, ItemData> kv in game.cd.GetAll<ItemData>())
        {
            if (usedItems.Contains(kv.Key))
            {
                select.AddItem(kv.Value, Color.grey);
            }
            else
            {
                select.AddItem(kv.Value);
            }
        }
        select.ExcludeExpansions();
        select.Draw();
    }

    public void SelectAddItem(int pos, string item)
    {
        if (pos == -1)
        {
            string[] newArray = new string[itemComponent.itemName.Length + 1];

            for (int i = 0; i < itemComponent.itemName.Length; i++)
            {
                newArray[i] = itemComponent.itemName[i];
            }
            newArray[itemComponent.itemName.Length] = item;
            itemComponent.itemName = newArray;
        }
        else
        {
            itemComponent.itemName[pos] = item;
        }
        Update();
    }

    public void RemoveItem(int index)
    {
        string[] newArray = new string[itemComponent.itemName.Length - 1];

        int j = 0;
        for (int i = 0; i < itemComponent.itemName.Length; i++)
        {
            if (i != index)
            {
                newArray[j++] = itemComponent.itemName[i];
            }
        }
        itemComponent.itemName = newArray;
        Update();
    }

    public void AddTrait(bool pool = false)
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }
        Game game = Game.Get();
        HashSet<string> traits = new HashSet<string>();

        foreach (ItemData id in game.cd.Values<ItemData>())
        {
            foreach (string s in id.traits)
            {
                traits.Add(s);
            }
        }

        UIWindowSelectionList select = new UIWindowSelectionList(delegate(string s) { SelectAddTrait(pool, s); }, new StringKey("val", "SELECT", CommonStringKeys.TRAITS));
        foreach (string s in traits)
        {
            select.AddItem(new StringKey("val", s));
        }
        select.Draw();
    }

    public void SelectAddTrait(bool pool, string trait)
    {
        if (pool)
        {
            string[] newArray = new string[itemComponent.traitpool.Length + 1];

            for (int i = 0; i < itemComponent.traitpool.Length; i++)
            {
                newArray[i] = itemComponent.traitpool[i];
            }
            newArray[itemComponent.traitpool.Length] = trait;
            itemComponent.traitpool = newArray;
        }
        else
        {
            string[] newArray = new string[itemComponent.traits.Length + 1];

            for (int i = 0; i < itemComponent.traits.Length; i++)
            {
                newArray[i] = itemComponent.traits[i];
            }
            newArray[itemComponent.traits.Length] = trait;
            itemComponent.traits = newArray;
        }
        Update();
    }

    public void RemoveTrait(int index)
    {
        string[] newArray = new string[itemComponent.traits.Length - 1];

        int j = 0;
        for (int i = 0; i < itemComponent.traits.Length; i++)
        {
            if (i != index)
            {
                newArray[j++] = itemComponent.traits[i];
            }
        }
        itemComponent.traits = newArray;
        Update();
    }

    public void RemoveTraitPool(int index)
    {
        string[] newArray = new string[itemComponent.traitpool.Length - 1];

        int j = 0;
        for (int i = 0; i < itemComponent.traitpool.Length; i++)
        {
            if (i != index)
            {
                newArray[j++] = itemComponent.traitpool[i];
            }
        }
        itemComponent.traitpool = newArray;
        Update();
    }

    public void PickInpsect()
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }
        Game game = Game.Get();

        UIWindowSelectionListTraits select = new UIWindowSelectionListTraits(SelectInspectEvent, new StringKey("val", "SELECT", CommonStringKeys.SELECT_ITEM));

        select.AddItem("{NONE}", "", true);
        select.AddNewComponentItem("Event");

        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in game.CurrentQuest.qd.components)
        {
            if(kv.Value.typeDynamic.Equals("Event"))
            {
                select.AddItem(kv.Value);
            }
        }
        select.Draw();
    }

    public void SelectInspectEvent(string eventName)
    {
        string toAdd = eventName;
        if (eventName.Equals("{NEW:Event}"))
        {
            toAdd = QuestEditorData.NextComponentName("Event", itemComponent.sectionName, game.CurrentQuest.qd.components);
            Game.Get().CurrentQuest.qd.components.Add(toAdd, new QuestData.Event(toAdd));
        }

        itemComponent.inspect = toAdd;
        Update();
    }
}
