using UnityEngine;
using Assets.Scripts.Content;
using Assets.Scripts.UI;

/// <summary>Interactive dialog window for PuzzleLock.</summary>
public class PuzzleLockWindow
{
    public EventManager.Event eventData;
    private readonly QuestData.Puzzle questPuzzle;
    public readonly PuzzleLock puzzle;

    public PuzzleLockWindow(EventManager.Event e)
    {
        eventData = e;
        Game game = Game.Get();
        questPuzzle = e.qEvent as QuestData.Puzzle;

        if (game.CurrentQuest.puzzle.ContainsKey(questPuzzle.sectionName))
        {
            puzzle = game.CurrentQuest.puzzle[questPuzzle.sectionName] as PuzzleLock;
        }
        else
        {
            puzzle = new PuzzleLock(questPuzzle.puzzleLevel);
            game.CurrentQuest.puzzle.Add(questPuzzle.sectionName, puzzle);
        }

        CreateWindow();
    }

    public void CreateWindow()
    {
        Destroyer.Dialog();
        UIElement ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-10f), 1f, 20, 22);
        new UIElementBorder(ui);

        bool solved = puzzle.Solved();
        float cell = 2.4f;
        float startX = UIScaler.GetHCenter(-(PuzzleLock.GridSize * cell) / 2f);
        float startY = 2.5f;

        // Draw grid background & exit marker
        UIElement gridBg = new UIElement();
        gridBg.SetLocation(startX, startY, PuzzleLock.GridSize * cell, PuzzleLock.GridSize * cell);
        gridBg.SetBGColor(new Color(0.08f, 0.08f, 0.1f, 0.9f));
        new UIElementBorder(gridBg, Color.gray);

        UIElement exitMarker = new UIElement();
        exitMarker.SetLocation(startX + PuzzleLock.GridSize * cell, startY + PuzzleLock.ExitRow * cell, 0.6f, cell);
        exitMarker.SetText("▶", solved ? Color.green : Color.yellow);

        for (int i = 0; i < puzzle.blocks.Count; i++)
        {
            int idx = i;
            PuzzleLock.Block b = puzzle.blocks[i];
            float bw = (b.horizontal ? b.len : 1) * cell;
            float bh = (b.horizontal ? 1 : b.len) * cell;
            Color col = (i == 0) ? (solved ? Color.green : Color.yellow) : Color.cyan;

            ui = new UIElement();
            ui.SetLocation(startX + b.x * cell, startY + b.y * cell, bw, bh);
            ui.SetBGColor(new Color(col.r * 0.35f, col.g * 0.35f, col.b * 0.35f, 0.9f));
            ui.SetText(i == 0 ? "KEY" : (b.horizontal ? "◄►" : "▲▼"), col);
            if (!solved)
            {
                ui.SetButton(delegate
                {
                    if (!puzzle.MoveBlock(idx, 1)) puzzle.MoveBlock(idx, -1);
                    CreateWindow();
                });
            }
            new UIElementBorder(ui, col);
        }

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-5f), 19f, 10, 2);
        if (solved)
        {
            ui.SetText(CommonStringKeys.FINISHED, Color.green);
            ui.SetButton(delegate { Finish(true); });
            new UIElementBorder(ui, Color.green);
        }
        else
        {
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
