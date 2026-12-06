using UnityEngine;
using Assets.Scripts.Content;
using Assets.Scripts.UI;

/// <summary>Interactive dialog window for PuzzlePipe.</summary>
public class PuzzlePipeWindow
{
    public EventManager.Event eventData;
    private readonly QuestData.Puzzle questPuzzle;
    public readonly PuzzlePipe puzzle;

    public PuzzlePipeWindow(EventManager.Event e)
    {
        eventData = e;
        Game game = Game.Get();
        questPuzzle = e.qEvent as QuestData.Puzzle;

        if (game.CurrentQuest.puzzle.ContainsKey(questPuzzle.sectionName))
        {
            puzzle = game.CurrentQuest.puzzle[questPuzzle.sectionName] as PuzzlePipe;
        }
        else
        {
            puzzle = new PuzzlePipe(questPuzzle.puzzleLevel);
            game.CurrentQuest.puzzle.Add(questPuzzle.sectionName, puzzle);
        }

        CreateWindow();
    }

    private static string MaskGlyph(int mask)
    {
        switch (mask)
        {
            case PuzzlePipe.N | PuzzlePipe.S: return "┃";
            case PuzzlePipe.E | PuzzlePipe.W: return "━";
            case PuzzlePipe.S | PuzzlePipe.E: return "┏";
            case PuzzlePipe.S | PuzzlePipe.W: return "┓";
            case PuzzlePipe.N | PuzzlePipe.E: return "┗";
            case PuzzlePipe.N | PuzzlePipe.W: return "┛";
            case PuzzlePipe.N | PuzzlePipe.E | PuzzlePipe.S: return "┣";
            case PuzzlePipe.N | PuzzlePipe.W | PuzzlePipe.S: return "┫";
            case PuzzlePipe.E | PuzzlePipe.S | PuzzlePipe.W: return "┳";
            case PuzzlePipe.N | PuzzlePipe.E | PuzzlePipe.W: return "┻";
            case PuzzlePipe.N | PuzzlePipe.E | PuzzlePipe.S | PuzzlePipe.W: return "╋";
            default: return "┼";
        }
    }

    public void CreateWindow()
    {
        Destroyer.Dialog();
        UIElement ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-10f), 1f, 20, 22);
        new UIElementBorder(ui);

        bool solved = puzzle.Solved();
        bool[] connected = puzzle.GetConnectedCells();
        float cellSize = 3f;
        float startX = UIScaler.GetHCenter(-(puzzle.size * cellSize) / 2f);
        float startY = 3f;

        for (int r = 0; r < puzzle.size; r++)
        {
            for (int c = 0; c < puzzle.size; c++)
            {
                int rr = r;
                int cc = c;
                int idx = r * puzzle.size + c;
                Color col = solved ? Color.green : (connected[idx] ? Color.cyan : Color.white);

                ui = new UIElement();
                ui.SetLocation(startX + c * cellSize, startY + r * cellSize, cellSize, cellSize);
                ui.SetText(MaskGlyph(puzzle.GetEffectiveMask(r, c)), col);
                ui.SetFontSize(UIScaler.GetLargeFont());
                if (!solved)
                {
                    ui.SetButton(delegate { puzzle.Rotate(rr, cc); CreateWindow(); });
                }
                new UIElementBorder(ui, col);
            }
        }

        if (solved)
        {
            ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-5f), 19f, 10, 2);
            ui.SetText(CommonStringKeys.FINISHED, Color.green);
            ui.SetButton(delegate { Finish(true); });
            new UIElementBorder(ui, Color.green);
        }
        else
        {
            ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-5f), 19f, 10, 2);
            ui.SetText(CommonStringKeys.CLOSE);
            ui.SetButton(delegate { Finish(false); });
            new UIElementBorder(ui);
        }
    }

    private void Finish(bool solved)
    {
        Destroyer.Dialog();
        Game game = Game.Get();
        if (solved)
        {
            game.CurrentQuest.puzzle.Remove(questPuzzle.sectionName);
            game.CurrentQuest.eManager.EndEvent();
        }
        else
        {
            game.CurrentQuest.eManager.currentEvent = null;
            game.CurrentQuest.eManager.TriggerEvent();
        }
    }
}
