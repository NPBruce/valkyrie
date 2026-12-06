using UnityEngine;
using Assets.Scripts.Content;
using Assets.Scripts.UI;

/// <summary>Interactive dialog window for PuzzleRotate.</summary>
public class PuzzleRotateWindow
{
    public EventManager.Event eventData;
    private readonly QuestData.Puzzle questPuzzle;
    public readonly PuzzleRotate puzzle;

    public PuzzleRotateWindow(EventManager.Event e)
    {
        eventData = e;
        Game game = Game.Get();
        questPuzzle = e.qEvent as QuestData.Puzzle;

        if (game.CurrentQuest.puzzle.ContainsKey(questPuzzle.sectionName))
        {
            puzzle = game.CurrentQuest.puzzle[questPuzzle.sectionName] as PuzzleRotate;
        }
        else
        {
            puzzle = new PuzzleRotate(questPuzzle.puzzleLevel, questPuzzle.puzzleAltLevel);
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
        float y = 3f;
        for (int i = 0; i < puzzle.dialCount; i++)
        {
            int idx = i;
            Color col = puzzle.positions[i] == 0 ? Color.green : Color.white;
            ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-6f), y, 12, 2);
            ui.SetText("Dial " + (i + 1) + ": " + puzzle.positions[i] + " / " + puzzle.segments, col);
            if (!solved)
            {
                ui.SetButton(delegate { puzzle.RotateDial(idx); CreateWindow(); });
            }
            new UIElementBorder(ui, col);
            y += 2.4f;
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
