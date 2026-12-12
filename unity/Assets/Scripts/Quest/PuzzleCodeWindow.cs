using UnityEngine;
using System.Collections.Generic;
using Assets.Scripts.Content;
using Assets.Scripts.UI;

public class PuzzleCodeWindow
{
    private readonly StringKey PUZZLE_GUESS = new StringKey("val", "PUZZLE_GUESS");
    private readonly StringKey ICON_SUCCESS_RESULT = new StringKey("val","ICON_SUCCESS_RESULT");
    private readonly StringKey ICON_INVESTIGATION_RESULT = new StringKey("val", "ICON_INVESTIGATION_RESULT");

    public EventManager.Event eventData;
    QuestData.Puzzle questPuzzle;
    public PuzzleCode puzzle;
    public List<int> guess;
    public int previousMoves = 0;
    public List<ButtonInfo> buttons;


    public PuzzleCodeWindow(EventManager.Event e)
    {
        eventData = e;
        Game game = Game.Get();

        guess = new List<int>();
        questPuzzle = e.qEvent as QuestData.Puzzle;
        buttons = GetButtons();

        if (game.CurrentQuest.puzzle.ContainsKey(questPuzzle.sectionName))
        {
            // This puzzle was played before. Load up the previous moves.
            puzzle = game.CurrentQuest.puzzle[questPuzzle.sectionName] as PuzzleCode;
            previousMoves = puzzle.guess.Count;
        }
        else
        {
            // Initialize a new puzzle
            puzzle = new PuzzleCode(questPuzzle.puzzleLevel, questPuzzle.puzzleAltLevel, questPuzzle.puzzleSolution);
        }

        CreateWindow();
    }

    public void CreateWindow()
    {
        Destroyer.Dialog();
        UIThemePalette theme = UITheme.Current;
        Assets.Scripts.UI.Widgets.UIWidgets.Panel(UIScaler.GetHCenter(-15.5f), 0.5f, 31f, 26.5f, "Cipher Lock");
        UIElement ui;

        // Puzzle goes here
        float hPos = UIScaler.GetHCenter(-13f);
        if (!puzzle.Solved())
        {
            for (int i = 1; i <= questPuzzle.puzzleAltLevel; i++)
            {
                int tmp = i;
                ui = new UIElement();
                ui.SetLocation(hPos, 3.0f, 2, 2);
                ui.SetText(buttons[i].label, theme.PrimaryInk);
                ui.SetFontSize(UIScaler.GetMediumFont());
                ui.SetButton(delegate { GuessAdd(tmp); });
                ui.SetImage(buttons[i].image);
                ui.SetBGColor(theme.Surface);
                hPos += 2.5f;
            }
            hPos = UIScaler.GetHCenter(-13f);
            for (int i = 1; i <= questPuzzle.puzzleLevel; i++)
            {
                if (guess.Count >= i)
                {
                    int tmp = i - 1;
                    ui = new UIElement();
                    ui.SetLocation(hPos, 5.3f, 2, 2);
                    ui.SetText(buttons[guess[tmp]].label, theme.PrimaryInk);
                    ui.SetFontSize(UIScaler.GetMediumFont());
                    ui.SetButton(delegate { GuessRemove(tmp); });
                    ui.SetImage(buttons[guess[tmp]].image);
                    ui.SetBGColor(theme.Surface);
                }
                else
                {
                    ui = new UIElement();
                    ui.SetLocation(hPos, 5.3f, 2, 2);
                    new UIElementBorder(ui, theme.BorderDefault);
                }
                hPos += 2.5f;
            }
        }

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(), 4.1f, 5, 2);
        ui.SetText(PUZZLE_GUESS, theme.PrimaryInk);
        ui.SetFontSize(UIScaler.GetSmallFont());
        ui.SetButton(Guess);
        new UIElementBorder(ui, theme.BorderActive);

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(6f), 3.0f, 7, 2);
        ui.SetText(new StringKey("val","X_COLON",CommonStringKeys.SKILL), theme.MutedInk);
        ui.SetBGColor(Color.clear);
        ui.SetFontSize(UIScaler.GetSmallFont());

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(8), 5.3f, 3, 2);
        ui.SetText(EventManager.OutputSymbolReplace(questPuzzle.skill), theme.Accent);
        ui.SetBGColor(theme.Surface);
        ui.SetFontSize(UIScaler.GetMediumFont());
        new UIElementBorder(ui, theme.BorderDefault);

        // Guesses window
        UIElementScrollVertical scrollArea = new UIElementScrollVertical();
        scrollArea.SetLocation(UIScaler.GetHCenter(-13.5f), 8.0f, 27, 11.2f);
        scrollArea.SetBGColor(theme.Surface);
        new UIElementBorder(scrollArea, theme.BorderDefault);
        scrollArea.SetScrollSize(1 + (puzzle.guess.Count * 2.5f));

        float vPos = 0.5f;
        foreach (PuzzleCode.CodeGuess g in puzzle.guess)
        {
            hPos = 0.5f;
            foreach (int i in g.guess)
            {
                ui = new UIElement(scrollArea.GetScrollTransform());
                ui.SetLocation(hPos, vPos, 2, 2);
                ui.SetText(buttons[i].label, theme.PrimaryInk);
                ui.SetBGColor(theme.Surface);
                ui.SetFontSize(UIScaler.GetMediumFont());
                ui.SetImage(buttons[i].image);
                new UIElementBorder(ui, theme.BorderDefault);
                hPos += 2.5f;
            }

            hPos = 13.25f;
            for (int i = 0; i < g.CorrectSpot(); i++)
            {
                ui = new UIElement(scrollArea.GetScrollTransform());
                ui.SetLocation(hPos, vPos, 2, 2);
                ui.SetText(ICON_SUCCESS_RESULT, Color.black);
                ui.SetBGColor(new Color(1, 1, 1, 0.9f));
                ui.SetFontSize(UIScaler.GetMediumFont());
                new UIElementBorder(ui);
                hPos += 2.5f;
            }
            for (int i = 0; i < g.CorrectType(); i++)
            {
                ui = new UIElement(scrollArea.GetScrollTransform());
                ui.SetLocation(hPos, vPos, 2, 2);
                ui.SetText(ICON_INVESTIGATION_RESULT, Color.black);
                ui.SetBGColor(new Color(1, 1, 1, 0.9f));
                ui.SetFontSize(UIScaler.GetMediumFont());
                new UIElementBorder(ui);
                hPos += 2.5f;
            }
            vPos += 2.5f;
        }
        scrollArea.SetScrollPosition(1 + (puzzle.guess.Count * 2.5f) * UIScaler.GetPixelsPerUnit());

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-11f), 20f, 6, 2);
        ui.SetText(new StringKey("val","X_COLON",CommonStringKeys.MOVES), theme.MutedInk);
        ui.SetBGColor(Color.clear);
        ui.SetFontSize(UIScaler.GetSmallFont());

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-5), 20, 3, 2);
        ui.SetText((puzzle.guess.Count - previousMoves).ToString(), theme.PrimaryInk);
        ui.SetBGColor(theme.Surface);
        ui.SetFontSize(UIScaler.GetSmallFont());
        new UIElementBorder(ui, theme.BorderDefault);

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-2f), 20f, 10, 2);
        ui.SetText(new StringKey("val","X_COLON",CommonStringKeys.TOTAL_MOVES), theme.MutedInk);
        ui.SetBGColor(Color.clear);
        ui.SetFontSize(UIScaler.GetSmallFont());

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(8), 20, 3, 2);
        ui.SetText(puzzle.guess.Count.ToString(), theme.PrimaryInk);
        ui.SetBGColor(theme.Surface);
        ui.SetFontSize(UIScaler.GetSmallFont());
        new UIElementBorder(ui, theme.BorderDefault);

        Assets.Scripts.UI.Widgets.UIWidgets.Button(
            UIScaler.GetHCenter(-13f),
            23.2f,
            8f,
            2.0f,
            CommonStringKeys.CLOSE.Translate(),
            puzzle.Solved() ? null : (UnityEngine.Events.UnityAction)Close,
            Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Destructive);

        Assets.Scripts.UI.Widgets.UIWidgets.Button(
            UIScaler.GetHCenter(5f),
            23.2f,
            8f,
            2.0f,
            eventData.GetButtons()[0].GetLabel().Translate(),
            puzzle.Solved() ? (UnityEngine.Events.UnityAction)Finished : null,
            puzzle.Solved() ? Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Primary : Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);
    }

    public void GuessAdd(int symbolType)
    {
        if (guess.Count >= questPuzzle.puzzleLevel)
        {
            return;
        }
        float hPos = UIScaler.GetHCenter(-13f) + (guess.Count * 2.5f);
        guess.Add(symbolType);

        int tmp = guess.Count - 1;
        UIElement ui = new UIElement();
        ui.SetLocation(hPos, 4, 2, 2);
        ui.SetText(buttons[symbolType].label, Color.black);
        ui.SetFontSize(UIScaler.GetMediumFont());
        ui.SetButton(delegate { GuessRemove(tmp); });
        ui.SetImage(buttons[symbolType].image);
        ui.SetBGColor(new Color(1, 1, 1, 0.9f));
    }

    public void GuessRemove(int symbolPos)
    {
        guess.RemoveAt(symbolPos);
        CreateWindow();
    }

    public List<ButtonInfo> GetButtons()
    {
        List<ButtonInfo> buttons = new List<ButtonInfo>();
        for (int i = 0; i <= questPuzzle.puzzleAltLevel; i++)
        {
            if (questPuzzle.imageType.Equals("symbol"))
            {
                Texture2D dupeTex = Resources.Load("sprites/monster_duplicate_" + i) as Texture2D;
                if (dupeTex != null)
                {
                    buttons.Add(new ButtonInfo(Sprite.Create(dupeTex, new Rect(0, 0, dupeTex.width, dupeTex.height), Vector2.zero, 1, 0, SpriteMeshType.FullRect)));
                }
                else
                {
                    buttons.Add(new ButtonInfo(new StringKey(null, i.ToString(), false)));
                }
            }
            else if (questPuzzle.imageType.Equals("element"))
            {
                Texture2D dupeTex = Resources.Load("sprites/element" + i) as Texture2D;
                if (dupeTex != null)
                {
                    buttons.Add(new ButtonInfo(Sprite.Create(dupeTex, new Rect(0, 0, dupeTex.width, dupeTex.height), Vector2.zero, 1, 0, SpriteMeshType.FullRect)));
                }
                else
                {
                    buttons.Add(new ButtonInfo(new StringKey(null, i.ToString(), false)));
                }
            }
            else
            {
                buttons.Add(new ButtonInfo(new StringKey(null, i.ToString(), false)));
            }
        }
        return buttons;
    }

    public class ButtonInfo
    {
        public Sprite image = null;
        public StringKey label = StringKey.NULL;

        public ButtonInfo(Sprite s)
        {
            image = s;
        }
        public ButtonInfo(StringKey l)
        {
            label = l;
        }
    }

    public void Guess()
    {
        if (guess.Count < questPuzzle.puzzleLevel)
        {
            return;
        }
        puzzle.AddGuess(guess);
        guess = new List<int>();
        CreateWindow();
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

        game.CurrentQuest.eManager.EndEvent();
    }
}
