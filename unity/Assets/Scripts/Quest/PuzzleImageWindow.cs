using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using Assets.Scripts.Content;
using Assets.Scripts.UI;
using System.IO;

public class PuzzleImageWindow
{

    public EventManager.Event eventData;
    QuestData.Puzzle questPuzzle;
    public PuzzleImage puzzle;
    public int previousMoves = 0;
    public Sprite[][] imageSprite;
    public float width = 1f;
    public float height = 1f;

    public PuzzleImageWindow(EventManager.Event e)
    {
        eventData = e;
        Game game = Game.Get();

        questPuzzle = e.qEvent as QuestData.Puzzle;

        if (game.CurrentQuest.puzzle.ContainsKey(questPuzzle.sectionName))
        {
            puzzle = game.CurrentQuest.puzzle[questPuzzle.sectionName] as PuzzleImage;
            previousMoves = puzzle.moves;
        }
        else
        {
            puzzle = new PuzzleImage(questPuzzle.puzzleLevel, questPuzzle.puzzleAltLevel);
        }

        height = 16.2f / questPuzzle.puzzleAltLevel;
        width = 16.2f / questPuzzle.puzzleLevel;

        Texture2D newTex = null;
        if (game.cd.TryGet(questPuzzle.imageType, out PuzzleData puzzleData))
        {
            newTex = ContentData.FileToTexture(puzzleData.image);
        }
        else
        {
            newTex = ContentData.FileToTexture(System.IO.Path.GetDirectoryName(game.CurrentQuest.qd.questPath) + Path.DirectorySeparatorChar + questPuzzle.imageType);
        }
        if (newTex.width > newTex.height)
        {
            height = height * newTex.height / newTex.width;
        }
        else
        {
            width = width * newTex.width / newTex.height;
        }

        imageSprite = new Sprite[questPuzzle.puzzleLevel][];
        for (int i = 0; i < questPuzzle.puzzleLevel; i++)
        {
            imageSprite[i] = new Sprite[questPuzzle.puzzleAltLevel];
            for (int j = 0; j < questPuzzle.puzzleAltLevel; j++)
            {
                imageSprite[i][j] = Sprite.Create(newTex, new Rect(i * newTex.width / questPuzzle.puzzleLevel, (questPuzzle.puzzleAltLevel - (j + 1)) * newTex.height / questPuzzle.puzzleAltLevel, newTex.width / questPuzzle.puzzleLevel, newTex.height / questPuzzle.puzzleAltLevel), Vector2.zero, 1, 0, SpriteMeshType.FullRect);
            }
        }

        CreateWindow();
    }

    public void CreateWindow()
    {
        Destroyer.Dialog();
        UIThemePalette theme = UITheme.Current;
        Assets.Scripts.UI.Widgets.UIWidgets.Panel(UIScaler.GetHCenter(-15.5f), 0.5f, 31f, 27.0f, "Tile Jigsaw");

        // Puzzle goes here
        UIElement ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(7.75f), 8, 7f, 2);
        ui.SetText(new StringKey("val","X_COLON",CommonStringKeys.SKILL), theme.MutedInk);
        ui.SetBGColor(Color.clear);
        ui.SetFontSize(UIScaler.GetSmallFont());

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(9.75f), 10, 3, 2);
        ui.SetText(EventManager.OutputSymbolReplace(questPuzzle.skill), theme.Accent);
        ui.SetBGColor(theme.Surface);
        ui.SetFontSize(UIScaler.GetMediumFont());
        new UIElementBorder(ui, theme.BorderDefault);

        bool solved = puzzle.Solved();
        foreach (KeyValuePair<PuzzleImage.TilePosition, PuzzleImage.TilePosition> kv in puzzle.state)
        {
            Draw(kv.Key, kv.Value, solved);
        }

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-13f), 20.5f, 6, 2);
        ui.SetText(new StringKey("val","X_COLON",CommonStringKeys.MOVES), theme.MutedInk);
        ui.SetBGColor(Color.clear);
        ui.SetFontSize(UIScaler.GetSmallFont());

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-6), 20.5f, 3, 2);
        ui.SetText((puzzle.moves - previousMoves).ToString(), theme.PrimaryInk);
        ui.SetBGColor(theme.Surface);
        ui.SetFontSize(UIScaler.GetSmallFont());
        new UIElementBorder(ui, theme.BorderDefault);

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-3f), 20.5f, 10, 2);
        ui.SetText(new StringKey("val","X_COLON",CommonStringKeys.TOTAL_MOVES), theme.MutedInk);
        ui.SetBGColor(Color.clear);
        ui.SetFontSize(UIScaler.GetSmallFont());

        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(7), 20.5f, 3, 2);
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
            solved ? null : (UnityEngine.Events.UnityAction)Close,
            Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Destructive);

        Assets.Scripts.UI.Widgets.UIWidgets.Button(
            UIScaler.GetHCenter(5f),
            24.0f,
            8f,
            2.0f,
            eventData.GetButtons()[0].GetLabel().Translate(),
            solved ? (UnityEngine.Events.UnityAction)Finished : null,
            solved ? Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Primary : Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);
    }

    public void Draw(PuzzleImage.TilePosition screenPos, PuzzleImage.TilePosition imgPos, bool solved)
    {
        Game game = Game.Get();
        // Create object
        GameObject gameObject = new GameObject("PuzzleTile");
        gameObject.tag = Game.DIALOG;

        gameObject.transform.SetParent(game.uICanvas.transform);

        RectTransform trans = gameObject.AddComponent<RectTransform>();
        trans.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, (3.3f * UIScaler.GetPixelsPerUnit()) + (UIScaler.GetPixelsPerUnit() * screenPos.y * height), height * UIScaler.GetPixelsPerUnit());
        trans.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, (UIScaler.GetHCenter(-11.5f) * UIScaler.GetPixelsPerUnit()) + (UIScaler.GetPixelsPerUnit() * screenPos.x * width), width * UIScaler.GetPixelsPerUnit());
        gameObject.AddComponent<CanvasRenderer>();

        // Create the image
        UnityEngine.UI.Image image = gameObject.AddComponent<UnityEngine.UI.Image>();
        image.sprite = imageSprite[imgPos.x][imgPos.y];
        image.rectTransform.sizeDelta = new Vector2(width * UIScaler.GetPixelsPerUnit(), height * UIScaler.GetPixelsPerUnit());

        if (questPuzzle.imageType.Length > 0 && !solved && !questPuzzle.fadeSpeed.Equals("instant"))
        {
            float speed = 1f;
            if (questPuzzle.fadeSpeed.Equals("slow")) speed = 0.5f;

            // Initialize alpha to 0
            Color c = image.color;
            c.a = 0;
            image.color = c;

            // Add component
            FadeIn fi = gameObject.AddComponent<FadeIn>();
            fi.speed = speed;
        }

        if (solved)
        {
            return;
        }
        BlockSlider slider = gameObject.AddComponent<BlockSlider>();
        slider.screenPos = screenPos;
        slider.win = this;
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

    public class BlockSlider : MonoBehaviour
    {
        public bool sliding = false;
        public Vector2 mouseStart;
        public Vector2 transStart;
        public PuzzleImage.TilePosition screenPos;
        public PuzzleImageWindow win;
        RectTransform trans;

        // Use this for initialization (called at creation)
        void Start()
        {
            trans = gameObject.GetComponent<RectTransform>();
            // Get the image attached to this game object
        }

        // Update is called once per frame
        void Update()
        {
            if (!sliding && !Input.GetMouseButtonDown(0))
            {
                return;
            }
            if (Input.GetMouseButtonDown(0))
            {
                if (Input.mousePosition.x < trans.position.x - (trans.rect.width / 2f)) return;
                if (Input.mousePosition.y < trans.position.y - (trans.rect.height / 2f)) return;
                if (Input.mousePosition.x > trans.position.x + (trans.rect.width / 2f)) return;
                if (Input.mousePosition.y > trans.position.y + (trans.rect.height / 2f)) return;
                sliding = true;
                mouseStart = Input.mousePosition;
                transStart = trans.anchoredPosition;
            }

            if (!sliding)
            {
                return;
            }


            float yDiff = Input.mousePosition.y - mouseStart.y;
            float xDiff = Input.mousePosition.x - mouseStart.x;

            if (screenPos.x == 0 && xDiff < 0)
            {
                xDiff = 0;
            }

            if (screenPos.y == 0 && yDiff > 0)
            {
                yDiff = 0;
            }

            if (screenPos.x == (win.questPuzzle.puzzleLevel - 1) && xDiff > 0)
            {
                xDiff = 0;
            }

            if (screenPos.y == (win.questPuzzle.puzzleAltLevel - 1) && yDiff < 0)
            {
                yDiff = 0;
            }

            if (xDiff > (win.width * UIScaler.GetPixelsPerUnit()))
            {
                xDiff = (win.width * UIScaler.GetPixelsPerUnit());
            }
            if (xDiff < -(win.width * UIScaler.GetPixelsPerUnit()))
            {
                xDiff = -(win.width * UIScaler.GetPixelsPerUnit());
            }

            if (yDiff > (win.height * UIScaler.GetPixelsPerUnit()))
            {
                yDiff = (win.height * UIScaler.GetPixelsPerUnit());
            }
            if (yDiff < -(win.height * UIScaler.GetPixelsPerUnit()))
            {
                yDiff = -(win.height * UIScaler.GetPixelsPerUnit());
            }
            if (Mathf.Abs(yDiff) > Mathf.Abs(xDiff))
            {
                xDiff = 0;
            }
            else
            {
                yDiff = 0;
            }

            Vector3 pos = new Vector3(transStart.x, transStart.y, 0);
            pos.x += xDiff;
            pos.y += yDiff;
            trans.anchoredPosition = pos;
            trans.SetAsLastSibling();

            if (!Input.GetMouseButton(0))
            {
                sliding = false;
                int Xshift = Mathf.RoundToInt(xDiff / (win.width * UIScaler.GetPixelsPerUnit()));
                int Yshift = -Mathf.RoundToInt(yDiff / (win.height * UIScaler.GetPixelsPerUnit()));
                if (Yshift != 0 || Xshift != 0)
                {
                    win.puzzle.moves++;
                    PuzzleImage.TilePosition swap = null;
                    foreach (KeyValuePair<PuzzleImage.TilePosition, PuzzleImage.TilePosition> kv in win.puzzle.state)
                    {
                        if ((kv.Key.x == screenPos.x + Xshift) && (kv.Key.y == screenPos.y + Yshift))
                        {
                            swap = kv.Key;
                        }
                    }
                    swap.x = screenPos.x;
                    swap.y = screenPos.y;
                    screenPos.x += Xshift;
                    screenPos.y += Yshift;
                    win.CreateWindow();
                }
                else
                {
                    pos = new Vector3(transStart.x, transStart.y, 0);
                    trans.anchoredPosition = pos;
                }
            }
        }
        }
    }

    public class FadeIn : MonoBehaviour
    {
        public float speed = 1f;
        UnityEngine.UI.Image image;

        void Start()
        {
            image = gameObject.GetComponent<UnityEngine.UI.Image>();
        }

        void Update()
        {
            if (image == null) return;
            Color c = image.color;
            c.a += Time.deltaTime * speed;
            if (c.a >= 1f)
            {
                c.a = 1f;
                Destroy(this);
            }
            image.color = c;
        }
    }

