using UnityEngine;
using Assets.Scripts.Content;
using Assets.Scripts.UI;
using System.Collections.Generic;

public class PuzzleTowerWindow : IUpdateListener
{
    public EventManager.Event eventData;
    QuestData.Puzzle questPuzzle;
    public PuzzleTower puzzle;
    public int lastMoves = 0;
    protected bool windowClosed = false;
    protected List<UIElement> towerBoxes = new List<UIElement>();
    protected int startDragTower = -1;
    protected int hoverTower = -1;
    protected List<List<int>> puzzleDisplay;

    public PuzzleTowerWindow(EventManager.Event e)
    {
        eventData = e;
        Game game = Game.Get();

        game.AddUpdateListener(this as IUpdateListener);
        questPuzzle = e.qEvent as QuestData.Puzzle;

        if (game.CurrentQuest.puzzle.ContainsKey(questPuzzle.sectionName))
        {
            puzzle = game.CurrentQuest.puzzle[questPuzzle.sectionName] as PuzzleTower;
            lastMoves = puzzle.moves;
        }
        else
        {
            puzzle = new PuzzleTower(questPuzzle.puzzleLevel);
        }

        puzzleDisplay = puzzle.CopyState(puzzle.puzzle);

        CreateWindow();
    }

    public void CreateWindow()
    {
        Destroyer.Dialog();
        UIThemePalette theme = UITheme.Current;
        towerBoxes = new List<UIElement>();

        Assets.Scripts.UI.Widgets.UIWidgets.Panel(UIScaler.GetHCenter(-15.5f), 0.5f, 31f, 27.0f, "Tower of Hanoi");

        UIElement ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-13.5f), 2.4f, 9, 15.0f);
        ui.SetBGColor(theme.Surface);
        new UIElementBorder(ui, theme.BorderDefault);
        towerBoxes.Add(ui);
        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-4.5f), 2.4f, 9, 15.0f);
        ui.SetBGColor(theme.Surface);
        new UIElementBorder(ui, theme.BorderDefault);
        towerBoxes.Add(ui);
        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(4.5f), 2.4f, 9, 15.0f);
        ui.SetBGColor(theme.Surface);
        new UIElementBorder(ui, theme.BorderDefault);
        towerBoxes.Add(ui);

        for(int i = 0; i < puzzleDisplay.Count; i++)
        {
            CreateTower(UIScaler.GetHCenter(-9) + (i * 9), 17f, puzzleDisplay[i]);
        }

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-5), 18, 7, 2);
        ui.SetText(new StringKey("val","X_COLON",CommonStringKeys.SKILL), theme.MutedInk);
        ui.SetBGColor(Color.clear);
        ui.SetFontSize(UIScaler.GetSmallFont());

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(2), 18, 3, 2);
        ui.SetText(EventManager.OutputSymbolReplace(questPuzzle.skill), theme.Accent);
        ui.SetBGColor(theme.Surface);
        ui.SetFontSize(UIScaler.GetMediumFont());
        new UIElementBorder(ui, theme.BorderDefault);

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-11f), 20.5f, 6, 2);
        ui.SetText(new StringKey("val","X_COLON",CommonStringKeys.MOVES), theme.MutedInk);
        ui.SetBGColor(Color.clear);
        ui.SetFontSize(UIScaler.GetSmallFont());

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-5), 20.5f, 3, 2);
        ui.SetText((puzzle.moves - lastMoves).ToString(), theme.PrimaryInk);
        ui.SetBGColor(theme.Surface);
        ui.SetFontSize(UIScaler.GetSmallFont());
        new UIElementBorder(ui, theme.BorderDefault);

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-2f), 20.5f, 10, 2);
        ui.SetText(new StringKey("val","X_COLON",CommonStringKeys.TOTAL_MOVES), theme.MutedInk);
        ui.SetBGColor(Color.clear);
        ui.SetFontSize(UIScaler.GetSmallFont());

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(8), 20.5f, 3, 2);
        ui.SetText(puzzle.moves.ToString(), theme.PrimaryInk);
        ui.SetBGColor(theme.Surface);
        ui.SetFontSize(UIScaler.GetSmallFont());
        new UIElementBorder(ui, theme.BorderDefault);

        Assets.Scripts.UI.Widgets.UIWidgets.Button(
            UIScaler.GetHCenter(-13f),
            24.0f,
            8f,
            2.0f,
            CommonStringKeys.CLOSE.Translate(),
            puzzle.Solved() ? null : (UnityEngine.Events.UnityAction)Close,
            Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Destructive);

        Assets.Scripts.UI.Widgets.UIWidgets.Button(
            UIScaler.GetHCenter(5f),
            24.0f,
            8f,
            2.0f,
            eventData.GetButtons()[0].GetLabel().Translate(),
            puzzle.Solved() ? (UnityEngine.Events.UnityAction)Finished : null,
            puzzle.Solved() ? Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Primary : Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);
    }

    public void Close()
    {
        Destroyer.Dialog();
        Game game = Game.Get();
        if (game.CurrentQuest.puzzle.ContainsKey(questPuzzle.sectionName))
        {
            game.CurrentQuest.puzzle.Remove(questPuzzle.sectionName);
        }
        game.CurrentQuest.puzzle.Add(questPuzzle.sectionName, puzzle);

        game.CurrentQuest.eManager.currentEvent = null;
        game.CurrentQuest.eManager.currentEvent = null;

        windowClosed = true;
        game.CurrentQuest.eManager.TriggerEvent();
   }

    public void Finished()
    {
        Destroyer.Dialog();
        Game game = Game.Get();
        if (game.CurrentQuest.puzzle.ContainsKey(questPuzzle.sectionName))
        {
            game.CurrentQuest.puzzle.Remove(questPuzzle.sectionName);
        }
        windowClosed = true;
        game.CurrentQuest.eManager.EndEvent();
    }

    /// <summary>
    /// Draw a tower
    /// </summary>
    /// <param name="hCentre">Horizontal centre of the tower in UIScaler units</param>
    /// <param name="vBottom">Vertiacal bottom of the tower in UIScaler units</param>
    /// <param name="blocks">Block sizes to draw</param>
    public void CreateTower(float hCentre, float vBottom, List<int> blocks)
    {
        foreach (int size in blocks)
        {
            CreateBlock(hCentre, vBottom, size);
            vBottom -= 2;
        }
    }

    /// <summary>
    /// Draw a tower
    /// </summary>
    /// <param name="hCentre">Horizontal centre of the block in UIScaler units</param>
    /// <param name="vBottom">Vertiacal bottom of the block in UIScaler units</param>
    /// <param name="blocks">Block size to draw</param>
    public void CreateBlock(float hCentre, float vBottom, int size)
    {
        UIThemePalette theme = UITheme.Current;
        UIElement ui = new UIElement();
        ui.SetLocation(hCentre - ((size + 1.5f) / 2), vBottom - 1.5f, size + 1.5f, 1.5f);
        ui.SetBGColor(theme.Elevated);
        new UIElementBorder(ui, theme.BorderActive);
    }

    /// <summary>
    /// This method is called on click.
    /// </summary>
    void IUpdateListener.Click()
    {
        if (puzzle.Solved()) return;

        for (int i = 0; i < towerBoxes.Count; i++)
        {
            if (towerBoxes[i].AtLocationPixels(Input.mousePosition.x, Screen.height - Input.mousePosition.y))
            {
                startDragTower = i;
                hoverTower = i;
            }
        }
    }

    /// <summary>
    /// This method is called on Unity Update.  Must return false to allow garbage collection.
    /// </summary>
    /// <returns>True to keep this in the update list, false to remove.</returns>
    bool IUpdateListener.Update()
    {
        if (startDragTower < 0 ) return !windowClosed;

        int newHover = -1;
        for (int i = 0; i < towerBoxes.Count; i++)
        {
            if (towerBoxes[i].AtLocationPixels(Input.mousePosition.x, Screen.height - Input.mousePosition.y))
            {
                newHover = i;
            }
        }

        if (hoverTower != newHover)
        {
            hoverTower = newHover;
            puzzleDisplay = puzzle.CopyState(puzzle.puzzle);
            if (hoverTower >= 0)
            {
                puzzle.Move(startDragTower, hoverTower, puzzleDisplay);
            }
            CreateWindow();
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (puzzle.MoveOK(startDragTower, hoverTower))
            {
                puzzle.moves++;
                puzzle.Move(startDragTower, hoverTower);
            }
            puzzleDisplay = puzzle.CopyState(puzzle.puzzle);
            startDragTower = -1;
            CreateWindow();
        }

        return true;
    }
}
