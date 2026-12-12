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
        Assets.Scripts.UI.Widgets.UIWidgets.Panel(UIScaler.GetHCenter(-11.5f), 0.8f, 23f, 24.5f, "Dial Lock");

        bool solved = puzzle.Solved();
        float y = 3.8f;
        for (int i = 0; i < puzzle.dialCount; i++)
        {
            int idx = i;
            bool aligned = puzzle.positions[i] == 0;
            Assets.Scripts.UI.Widgets.UIWidgets.Button(
                UIScaler.GetHCenter(-7f),
                y,
                14f,
                2.1f,
                "Dial " + (i + 1) + ": " + puzzle.positions[i] + " / " + puzzle.segments,
                solved ? null : (UnityEngine.Events.UnityAction)delegate { puzzle.RotateDial(idx); CreateWindow(); },
                aligned ? Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.ActiveTab : Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);
            y += 2.6f;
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
