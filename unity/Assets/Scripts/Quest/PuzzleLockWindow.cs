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

        // Draw 6x6 lockbox board texture & exit keyhole marker
        UIElement gridBg = new UIElement();
        gridBg.SetLocation(startX, startY, PuzzleLock.GridSize * cell, PuzzleLock.GridSize * cell);
        Texture2D boardTex = Resources.Load<Texture2D>("Sprites/PuzzleLock/lock_board");
        if (boardTex != null)
        {
            gridBg.SetImage(boardTex);
        }
        else
        {
            gridBg.SetBGColor(new Color(0.08f, 0.08f, 0.1f, 0.9f));
        }
        new UIElementBorder(gridBg, new Color(0.75f, 0.6f, 0.28f, 0.9f));

        UIElement exitMarker = new UIElement();
        exitMarker.SetLocation(startX + PuzzleLock.GridSize * cell, startY + PuzzleLock.ExitRow * cell, 0.8f, cell);
        exitMarker.SetText("▶", solved ? Color.green : new Color(0.95f, 0.78f, 0.3f));
        exitMarker.SetBGColor(new Color(0.06f, 0.05f, 0.04f, 0.9f));
        new UIElementBorder(exitMarker, solved ? Color.green : new Color(0.95f, 0.78f, 0.3f, 0.8f));

        Texture2D keyTex = Resources.Load<Texture2D>("Sprites/PuzzleLock/lock_key");
        Texture2D hTex = Resources.Load<Texture2D>("Sprites/PuzzleLock/lock_tumbler_h");
        Texture2D vTex = Resources.Load<Texture2D>("Sprites/PuzzleLock/lock_tumbler_v");

        for (int i = 0; i < puzzle.blocks.Count; i++)
        {
            int idx = i;
            PuzzleLock.Block b = puzzle.blocks[i];
            float pad = 0.08f;
            float bx = startX + b.x * cell + pad;
            float by = startY + b.y * cell + pad;
            float bw = (b.horizontal ? b.len : 1) * cell - pad * 2f;
            float bh = (b.horizontal ? 1 : b.len) * cell - pad * 2f;
            Color col = (i == 0) ? (solved ? Color.green : new Color(0.95f, 0.78f, 0.3f)) : new Color(0.65f, 0.72f, 0.8f);

            ui = new UIElement();
            ui.SetLocation(bx, by, bw, bh);
            Texture2D bTex = (i == 0) ? keyTex : (b.horizontal ? hTex : vTex);
            if (bTex != null)
            {
                ui.SetImage(bTex);
                if (i == 0 && solved) ui.SetBGColor(new Color(0.65f, 1f, 0.65f, 1f));
            }
            else
            {
                ui.SetBGColor(new Color(col.r * 0.35f, col.g * 0.35f, col.b * 0.35f, 0.9f));
                ui.SetText(i == 0 ? "KEY" : (b.horizontal ? "◄►" : "▲▼"), col);
            }
            new UIElementBorder(ui, col);

            if (!solved)
            {
                // Left/top half slides -1 (fallback +1); right/bottom half slides +1 (fallback -1)
                UIElement negHalf = new UIElement();
                negHalf.SetLocation(bx, by, b.horizontal ? bw * 0.5f : bw, b.horizontal ? bh : bh * 0.5f);
                negHalf.SetBGColor(Color.clear);
                negHalf.SetButton(delegate
                {
                    if (!puzzle.MoveBlock(idx, -1)) puzzle.MoveBlock(idx, 1);
                    CreateWindow();
                });

                UIElement posHalf = new UIElement();
                posHalf.SetLocation(
                    b.horizontal ? bx + bw * 0.5f : bx,
                    b.horizontal ? by : by + bh * 0.5f,
                    b.horizontal ? bw * 0.5f : bw,
                    b.horizontal ? bh : bh * 0.5f);
                posHalf.SetBGColor(Color.clear);
                posHalf.SetButton(delegate
                {
                    if (!puzzle.MoveBlock(idx, 1)) puzzle.MoveBlock(idx, -1);
                    CreateWindow();
                });
            }
        }

        if (!solved)
        {
            UIElement resetBtn = new UIElement();
            resetBtn.SetLocation(UIScaler.GetHCenter(-9f), 19f, 7f, 2f);
            resetBtn.SetText(CommonStringKeys.RESET);
            resetBtn.SetButton(delegate
            {
                Game.Get().CurrentQuest.puzzle[questPuzzle.sectionName] = new PuzzleLock(questPuzzle.puzzleLevel);
                new PuzzleLockWindow(eventData);
            });
            new UIElementBorder(resetBtn);
        }

        ui = new UIElement();
        ui.SetLocation(solved ? UIScaler.GetHCenter(-5f) : UIScaler.GetHCenter(0f), 19f, 9f, 2f);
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
