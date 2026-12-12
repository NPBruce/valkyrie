using UnityEngine;
using System.Text;
using System.Collections.Generic;
using Assets.Scripts.Content;
using Assets.Scripts.UI;
using System.Globalization;

public class EditorComponentToken : EditorComponentEvent
{
    QuestData.Token tokenComponent;

    public EditorComponentToken(string nameIn) : base(nameIn)
    {
    }

    override public void Highlight()
    {
        CameraController.SetCamera(component.location);
    }

    override public void AddLocationType(float offset)
    {
    }
    
    override public float AddSubEventComponents(float offset)
    {
        tokenComponent = component as QuestData.Token;

        UIThemePalette theme = UITheme.Current;

        AddGridLabel(offset, new StringKey("val", "X_COLON", new StringKey("val", "ROTATION")));
        AddGridButton(FieldX, offset, FieldW, tokenComponent.rotation + "°", delegate { Rotate(); });
        offset += RowStep;

        AddGridLabel(offset, new StringKey("val", "X_COLON", new StringKey("val", "SIZE")));
        StringKey sizeKey = new StringKey("val", "ORIGINAL");
        if (!tokenComponent.tokenSize.Equals(""))
        {
            if (float.TryParse(tokenComponent.tokenSize, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            {
                sizeKey = new StringKey(null, tokenComponent.tokenSize, false);
            }
            else
            {
                sizeKey = new StringKey("val", tokenComponent.tokenSize.ToUpper());
            }
        }
        AddGridButton(FieldX, offset, FieldW, sizeKey.Translate(), delegate { ClickSize(); });
        offset += RowStep;

        // Type Label (disable if custom image set?)
        AddGridLabel(offset, new StringKey("val", "X_COLON", CommonStringKeys.TYPE));
        UIElement ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
        ui.SetLocation(FieldX, offset, FieldW, RowH);
        if (tokenComponent.customImage.Length > 0)
        {
             ui.SetText(CommonStringKeys.NONE, theme.MutedInk);
             ui.SetButton(delegate { }); // No action
             ui.SetBGColor(theme.Surface);
        }
        else
        {
             ui.SetText(tokenComponent.tokenName);
             ui.SetButton(delegate { Type(); });
        }
        new UIElementBorder(ui);
        offset += RowStep;

        // Custom Image
        AddGridLabel(offset, new StringKey("val", "X_COLON", new StringKey("val", "CUSTOM_IMAGE")));
        if (tokenComponent.customImage.Length > 0)
        {
            ui = new UIElement(Game.EDITOR, scrollArea.GetScrollTransform());
            ui.SetLocation(FieldX, offset, FieldW - 3.3f, RowH);
            ui.SetTextFileName(tokenComponent.customImage);
            ui.SetButton(delegate { SetCustomImage(); });
            new UIElementBorder(ui);

            AddGridButton(FieldX + FieldW - 3.0f, offset, 3.0f, CommonStringKeys.RESET.Translate(), delegate { ClearCustomImage(); });
        }
        else
        {
            AddGridButton(FieldX, offset, FieldW, "None (Click to Set)", delegate { SetCustomImage(); }, theme.MutedInk);
        }
        offset += RowStep;

        // Click Behavior
        AddGridLabel(offset, new StringKey("val", "X_COLON", new StringKey("val", "CLICK_BEHAVIOR")));
        AddGridButton(
            FieldX,
            offset,
            FieldW,
            new StringKey("val", tokenComponent.enableClick ? "CLICK_BLINK" : "CLICK_STATIC").Translate(),
            delegate { ToggleClickEffect(); });
        offset += RowStep;

        game.CurrentQuest.ChangeAlpha(tokenComponent.sectionName, 1f);

        return offset;
    }

    override public float AddEventTrigger(float offset)
    {
        return offset;
    }

    public override float AddEventVarConditionComponents(float yOffset)
    {
        return yOffset;
    }

    public void Rotate()
    {
        tokenComponent.rotation += 90;
        if (tokenComponent.rotation > 300)
        {
            tokenComponent.rotation = 0;
        }
        Game.Get().CurrentQuest.Remove(tokenComponent.sectionName);
        Game.Get().CurrentQuest.Add(tokenComponent.sectionName);
        Update();
    }

    public void Type()
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }
        Game game = Game.Get();
        UIWindowSelectionListTraits select = new UIWindowSelectionListImage(SelectType, new StringKey("val", "SELECT", CommonStringKeys.TOKEN));

        select.AddItem(CommonStringKeys.NONE.Translate(), "{NONE}", true);

        foreach (TokenData kv in game.cd.Values<TokenData>())
        {
            select.AddItem(kv);
        }
        foreach (MonsterData kv in game.cd.Values<MonsterData>())
        {
            select.AddItem(kv);
        }
        select.ExcludeExpansions();
        select.Draw();

        // Auto selection of source
        GenericData currentTokenData = null;
        if (game.cd.ContainsKey<TokenData>(tokenComponent.tokenName))
        {
            currentTokenData = game.cd.Get<TokenData>(tokenComponent.tokenName);
        }
        else if (game.cd.ContainsKey<MonsterData>(tokenComponent.tokenName))
        {
            currentTokenData = game.cd.Get<MonsterData>(tokenComponent.tokenName);
        }
        if (currentTokenData != null)
        {
            string setID = "";
            if (currentTokenData.sets.Count > 0)
            {
                setID = currentTokenData.sets[0];
            }
            if (setID.Equals(""))
            {
                setID = "base";
            }
            select.SelectTrait(CommonStringKeys.SOURCE.Translate(), new StringKey("val", setID).Translate());
        }
    }

    public void SelectType(string token)
    {
        tokenComponent.tokenName = token.Split(" ".ToCharArray())[0];
        Game.Get().CurrentQuest.Remove(tokenComponent.sectionName);
        Game.Get().CurrentQuest.Add(tokenComponent.sectionName);
        Update();
    }

    public void ClickSize()
    {
        UIWindowSelectionList select = new UIWindowSelectionList(SelectSize, new StringKey("val", "SELECT", new StringKey("val", "SIZE")));
        
        select.AddItem(new StringKey("val", "SMALL").Translate(), "small");
        select.AddItem(new StringKey("val", "MEDIUM").Translate(), "medium");
        select.AddItem(new StringKey("val", "HUGE").Translate(), "huge");
        select.AddItem(new StringKey("val", "MASSIVE").Translate(), "massive");
        select.AddItem(new StringKey("val", "ORIGINAL").Translate(), "Original");

        select.Draw();
    }

    public void SelectSize(string size)
    {
        tokenComponent.tokenSize = size;
        Game.Get().CurrentQuest.Remove(tokenComponent.sectionName);
        Game.Get().CurrentQuest.Add(tokenComponent.sectionName);
        Update();
    }

    public void ToggleClickEffect()
    {
        tokenComponent.enableClick = !tokenComponent.enableClick;
        Update();
    }

    public void SetCustomImage()
    {
        base.SetCustomImage(SelectCustomImage);
    }

    public void SelectCustomImage(string image)
    {
        if (image.Equals("{NONE}"))
        {
            tokenComponent.customImage = "";
        }
        else
        {
            tokenComponent.customImage = image;
            tokenComponent.tokenName = "TokenSearch";
            tokenComponent.tokenSize = "Original";
        }
        Game.Get().CurrentQuest.Remove(tokenComponent.sectionName);
        Game.Get().CurrentQuest.Add(tokenComponent.sectionName);
        Update();
    }

    public void ClearCustomImage()
    {
        tokenComponent.customImage = "";
        tokenComponent.tokenName = "TokenSearch";
        Game.Get().CurrentQuest.Remove(tokenComponent.sectionName);
        Game.Get().CurrentQuest.Add(tokenComponent.sectionName);
        Update();
    }
}
