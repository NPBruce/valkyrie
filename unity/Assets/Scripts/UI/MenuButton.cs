using Assets.Scripts.Content;
using Assets.Scripts.UI;
using UnityEngine;

// Special class for the Menu button present while in a quest
public class MenuButton {

    private StringKey MENU = new StringKey("val", "MENU");

    public MenuButton()
    {
        Game game = Game.Get();

        UIElement ui = new UIElement(Game.QUESTUI);
        // For the editor button is moved to the right
        if (game.editMode)
        {
            ui.SetLocation(UIScaler.GetRight(-5.8f), UIScaler.GetBottom(-1.55f), 5.4f, 1.25f);
            ui.SetText(MENU);
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetFontSize(UIScaler.GetSmallFont());
        }
        else
        {
            ui.SetLocation(UIScaler.GetRight(-5.5f), 0.5f, 5, 2);
            ui.SetText(MENU);
            ui.SetFont(game.gameType.GetHeaderFont());
            ui.SetFontSize(UIScaler.GetMediumFont());
        }
        ui.SetButton(Menu);
        new UIElementBorder(ui);
    }

    // When pressed bring up the approriate menu
    public void Menu()
    {
        Game game = Game.Get();
        if (game.editMode)
        {
            EditorMenu.Create();
        }
        else
        {
            GameMenu.Create();
        }
    }

}
