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
        UIThemePalette theme = UITheme.Current;
        Assets.Scripts.UI.Widgets.UIWidgets.Panel(UIScaler.GetHCenter(-11.5f), 0.8f, 23f, 24.5f, "Runic Conduit");

        bool solved = puzzle.Solved();
        bool[] connected = puzzle.GetConnectedCells();
        float cellSize = 2.8f;
        float startX = UIScaler.GetHCenter(-(puzzle.size * cellSize) / 2f);
        float startY = 3.5f;

        for (int r = 0; r < puzzle.size; r++)
        {
            for (int c = 0; c < puzzle.size; c++)
            {
                int rr = r;
                int cc = c;
                int idx = r * puzzle.size + c;
                Color col = solved ? theme.PositiveInk : (connected[idx] ? theme.Accent : theme.MutedInk);

                UIElement ui = new UIElement();
                ui.SetLocation(startX + c * cellSize, startY + r * cellSize, cellSize, cellSize);
                ui.SetBGColor(connected[idx] ? theme.Elevated : theme.Surface);
                ui.SetText(MaskGlyph(puzzle.GetEffectiveMask(r, c)), col);
                ui.SetFontSize(UIScaler.GetLargeFont());
                if (!solved)
                {
                    ui.SetButton(delegate { puzzle.Rotate(rr, cc); CreateWindow(); });
                }
                new UIElementBorder(ui, connected[idx] ? col : theme.BorderDefault);
            }
        }

        Assets.Scripts.UI.Widgets.UIWidgets.Button(
            UIScaler.GetHCenter(-5f),
            21.2f,
            10f,
            2.0f,
            solved ? CommonStringKeys.FINISHED.Translate() : CommonStringKeys.CLOSE.Translate(),
            delegate { Finish(solved); },
            solved ? Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Primary : Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Destructive);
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
