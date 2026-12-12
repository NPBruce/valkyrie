using UnityEngine;
using System.Collections.Generic;
using Assets.Scripts.Content;
using Assets.Scripts.UI.Screens;
using Assets.Scripts.UI;
using Assets.Scripts;

// Special class for the Menu button present while in a quest
public class ToolsButton
{
    private StringKey TOOLS = new StringKey("val", "TOOLS");

    public static void Refresh()
    {
        foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.QUESTUI))
        {
            Object.Destroy(go);
        }
        new MenuButton();
        new ToolsButton();
    }

    public ToolsButton()
    {
        Game game = Game.Get();
        if (!game.editMode)
            return;

        UIThemePalette theme = UITheme.Current;
        Color barBg = theme.Surface;
        float leftEdge = EditorComponent.IsCollapsed ? 2.35f : 21.2f;
        float availWidth = Mathf.Max(20f, UIScaler.GetWidthUnits() - leftEdge - 0.2f);

        // Single-row unified top dock backdrop
        UIElement topDock = new UIElement(Game.QUESTUI);
        topDock.SetLocation(leftEdge, 0, UIScaler.GetWidthUnits() - leftEdge, 1.45f);
        topDock.ApplyThemePanel();

        // Scale both category tabs + action buttons onto one clean row
        float baseTotalWidth = 31.6f;
        float barScale = Mathf.Min(1.25f, availWidth / baseTotalWidth);
        float gap = 0.14f * barScale;
        float rowY = 0.14f;
        float rowH = 1.15f;

        // Right-aligned action buttons
        float wComp = 3.2f * barScale;
        float wTools = 2.2f * barScale;
        float wGraph = 2.3f * barScale;
        float wQuick = 3.0f * barScale;
        float wSaveTest = 3.2f * barScale;
        float wSave = 2.2f * barScale;
        float wHelp = 1.2f * barScale;

        float xComp = UIScaler.GetRight(-wComp - 0.15f);
        float xTools = xComp - gap - wTools;
        float xGraph = xTools - gap - wGraph;
        float xQuick = xGraph - gap - wQuick;
        float xSaveTest = xQuick - gap - wSaveTest;
        float xSave = xSaveTest - gap - wSave;
        float xHelp = xSave - gap - wHelp;

        UIElement ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xComp, rowY, wComp, rowH);
        ui.SetText(new StringKey("val", "COMPONENTS"));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(barBg);
        ui.SetButton(delegate { QuestEditorData.TypeSelect(); });
        new UIElementBorder(ui);

        ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xTools, rowY, wTools, rowH);
        ui.SetText(TOOLS);
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(barBg);
        ui.SetButton(EditorTools.Create);
        new UIElementBorder(ui);

        ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xGraph, rowY, wGraph, rowH);
        ui.SetText("Graph");
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(barBg);
        ui.SetButton(delegate { new EditorGraphWindow(); });
        new UIElementBorder(ui);

        ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xQuick, rowY, wQuick, rowH);
        ui.SetText("Quick Test");
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(barBg);
        ui.SetButton(QuickTest);
        new UIElementBorder(ui);

        ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xSaveTest, rowY, wSaveTest, rowH);
        ui.SetText(new StringKey("val", "SAVE_TEST"));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(barBg);
        ui.SetButton(Test);
        new UIElementBorder(ui);

        ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xSave, rowY, wSave, rowH);
        ui.SetText(new StringKey("val", "SAVE"), theme.Accent);
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetButton(QuickSave);
        new UIElementBorder(ui, theme.Accent);

        ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xHelp, rowY, wHelp, rowH);
        ui.SetText("?", new Color(0.75f, 0.88f, 1f));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(barBg);
        ui.SetButton(ShowShortcutsHelp);
        new UIElementBorder(ui);

        var inputObj = new GameObject("EditorToolbarShortcuts");
        inputObj.tag = Game.QUESTUI;
        inputObj.transform.SetParent(game.uICanvas.transform);
        var handler = inputObj.AddComponent<EditorToolbarInputHandler>();
        handler.onSave = QuickSave;
        handler.onQuickTest = QuickTest;

        // Left-aligned Component Category Quick-Jump tabs sized to fit cleanly before '?'
        string[] quickCats = game.gameType is MoMGameType
            ? new[] { "Quest", "Tile", "Token", "Event", "Spawn", "Puzzle", "QItem" }
            : new[] { "Quest", "Tile", "Token", "Event", "Spawn", "Door", "QItem" };
        float qx = leftEdge + 0.25f;
        float availLeft = Mathf.Max(10f, xHelp - qx - 0.5f);
        float qw = Mathf.Min(2.4f, (availLeft - gap * (quickCats.Length - 1)) / quickCats.Length);
        string activeCat = GetActiveCategoryName(game);
        foreach (string cat in quickCats)
        {
            string captured = cat;
            bool isActive = captured == activeCat;
            UIElement qbtn = new UIElement(Game.QUESTUI);
            qbtn.SetLocation(qx, rowY, qw, rowH);
            qbtn.SetText(captured == "QItem" ? "Item" : captured, isActive ? theme.Accent : theme.MutedInk);
            qbtn.SetFontSize(UIScaler.GetSmallerFont());
            var qtxt = qbtn.GetRectTransform().GetComponentInChildren<UnityEngine.UI.Text>();
            if (qtxt != null)
            {
                qtxt.resizeTextForBestFit = true;
                qtxt.resizeTextMinSize = 8;
                qtxt.resizeTextMaxSize = UIScaler.GetSmallerFont();
            }
            qbtn.SetButton(delegate
            {
                if (captured == "Quest") QuestEditorData.SelectQuest();
                else QuestEditorData.TypeSelect(captured);
            });
            if (isActive)
            {
                UIElement underline = new UIElement(Game.QUESTUI);
                underline.SetLocation(qx + 0.1f, rowY + rowH + 0.04f, qw - 0.2f, 0.1f);
                underline.SetBGColor(theme.Accent);
            }
            qx += qw + gap;
        }

        // Live cursor coordinate HUD (positioned cleanly to the left of the Menu button)
        UIElement coordHud = new UIElement(Game.QUESTUI);
        coordHud.SetLocation(UIScaler.GetRight(-17.0f), UIScaler.GetBottom(-1.55f), 10.2f, 1.25f);
        coordHud.SetText("x: 0.0  y: 0.0", new Color(0.75f, 0.82f, 0.9f));
        coordHud.SetFontSize(UIScaler.GetSmallerFont());
        coordHud.SetBGColor(new Color(0.03f, 0.04f, 0.06f, 0.88f));
        new UIElementBorder(coordHud);
        handler.coordHud = coordHud;
    }

    private static string GetActiveCategoryName(Game game)
    {
        if (game == null || game.qed == null || game.qed.selection == null) return "Quest";
        var comp = game.qed.selection.component;
        if (comp == null) return "Quest";
        if (comp is QuestData.Tile) return "Tile";
        if (comp is QuestData.Token) return "Token";
        if (comp is QuestData.Event) return "Event";
        if (comp is QuestData.Spawn) return "Spawn";
        if (comp is QuestData.Puzzle) return "Puzzle";
        if (comp is QuestData.Door) return "Door";
        if (comp is QuestData.QItem) return "QItem";
        return "Quest";
    }

    public static string FindBoardComponentAt(
        Vector2 worldPos,
        Dictionary<string, QuestData.QuestComponent> components,
        Dictionary<string, TileSideData> sideMap)
    {
        if (components == null) return "";

        string bestToken = "";
        float bestTokenDist = 1.25f;
        string hitTile = "";

        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in components)
        {
            if (kv.Value is QuestData.Token tok && tok.locationSpecified)
            {
                float d = Vector2.Distance(worldPos, tok.location);
                if (d < bestTokenDist)
                {
                    bestTokenDist = d;
                    bestToken = kv.Key;
                }
            }
            else if (kv.Value is QuestData.Tile tile && tile.locationSpecified)
            {
                Vector2 sz = new Vector2(7f, 7f);
                if (sideMap != null && !string.IsNullOrEmpty(tile.tileSideName) &&
                    sideMap.TryGetValue(tile.tileSideName, out TileSideData side))
                {
                    sz = side.GetWorldSize(tile.rotation);
                }
                int rot = ((tile.rotation % 360) + 360) % 360;
                float minX = tile.location.x;
                float maxX = tile.location.x + sz.x;
                float minY = tile.location.y - sz.y;
                float maxY = tile.location.y;
                if (rot == 90) { minX = tile.location.x; maxX = tile.location.x + sz.x; minY = tile.location.y; maxY = tile.location.y + sz.y; }
                else if (rot == 180) { minX = tile.location.x - sz.x; maxX = tile.location.x; minY = tile.location.y; maxY = tile.location.y + sz.y; }
                else if (rot == 270) { minX = tile.location.x - sz.x; maxX = tile.location.x; minY = tile.location.y - sz.y; maxY = tile.location.y; }

                if (worldPos.x >= minX && worldPos.x <= maxX && worldPos.y >= minY && worldPos.y <= maxY)
                {
                    hitTile = kv.Key;
                }
            }
        }
        return !string.IsNullOrEmpty(bestToken) ? bestToken : hitTile;
    }

    public static void QuickSave()
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null) return;
        QuestEditor.Save();
        UIToast.Show("Scenario saved");
        ValkyrieTools.ValkyrieDebug.Log("INFO: Scenario saved via quick save");
    }

    public void QuickTest()
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null) return;
        Game game = Game.Get();
        if (game == null || game.CurrentQuest == null || game.CurrentQuest.qd == null) return;
        int min = game.CurrentQuest.qd.quest.minHero;
        int max = game.CurrentQuest.qd.quest.maxHero;
        string val = "";
        Dictionary<string, string> savedData = game.config.data.Get("Valkyrie");
        if (savedData != null && savedData.ContainsKey("QuestEditorHeroCount"))
        {
            val = savedData["QuestEditorHeroCount"];
        }
        int count = ResolveTestHeroCount(val, min, max);
        QuestEditor.Save();
        LaunchTestRun(game.CurrentQuest.questPath, count);
    }

    public static int StepRotation(int current, int delta)
    {
        return ((current + delta) % 360 + 360) % 360;
    }

    public static Vector2 SnapToGrid(Vector2 pos, float step = 0.25f)
    {
        if (step <= 0f) return pos;
        return new Vector2(
            Mathf.Round(pos.x / step) * step,
            Mathf.Round(pos.y / step) * step);
    }

    public static void RotateSelected(int deltaDeg)
    {
        Game game = Game.Get();
        if (game == null || game.qed == null || game.qed.selection == null) return;
        var sel = game.qed.selection;
        if (sel.component is QuestData.Tile tile)
        {
            tile.rotation = StepRotation(tile.rotation, deltaDeg);
            game.CurrentQuest.Remove(tile.sectionName);
            game.CurrentQuest.Add(tile.sectionName);
            sel.Update();
            UIToast.Show("Rotation: " + tile.rotation + "°");
        }
        else if (sel.component is QuestData.Token tok)
        {
            tok.rotation = StepRotation(tok.rotation, deltaDeg);
            game.CurrentQuest.Remove(tok.sectionName);
            game.CurrentQuest.Add(tok.sectionName);
            sel.Update();
            UIToast.Show("Rotation: " + tok.rotation + "°");
        }
    }

    public static void ShowShortcutsHelp()
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            Destroyer.Dialog();
            return;
        }

        UIThemePalette theme = UITheme.Current;
        float panelW = 29.0f;
        float panelH = 23.8f;
        float panelX = UIScaler.GetHCenter(-panelW * 0.5f);
        float panelY = 2.4f;
        Assets.Scripts.UI.Widgets.UIWidgets.Panel(panelX, panelY, panelW, panelH, "Editor Shortcuts & Controls");

        string[,] rows =
        {
            { "Click Board", "Select Tile / Token directly" },
            { "Right-Drag", "Move selected Tile / Token (0.25 grid)" },
            { "Shift + R-Drag", "Free-move selected Tile / Token" },
            { "R / Shift + R", "Rotate selected Tile / Token ±90°" },
            { "Tab", "Collapse / Expand left inspector" },
            { "Ctrl + F", "Open Component Browser" },
            { "Ctrl + S", "Quick Save scenario" },
            { "F5", "Quick Test scenario" },
            { "Delete", "Delete selected component" },
            { "H / ?", "Toggle this shortcuts overlay" },
            { "Esc", "Close dialog / Cancel placement" },
        };

        float rowX = panelX + 2.2f;
        float rowW = panelW - 4.4f;
        float keyW = 8.4f;
        float y = panelY + 2.2f;

        for (int i = 0; i < rows.GetLength(0); i++)
        {
            Color rowBg = (i % 2 == 0) ? theme.Elevated : theme.Surface;

            UIElement rowBgEl = new UIElement();
            rowBgEl.SetLocation(rowX, y, rowW, 1.45f);
            rowBgEl.SetBGColor(rowBg);

            UIElement keyEl = new UIElement();
            keyEl.SetLocation(rowX + 0.4f, y, keyW, 1.45f);
            keyEl.SetText(rows[i, 0], theme.Accent);
            keyEl.SetFontSize(UIScaler.GetSmallerFont());
            keyEl.SetTextAlignment(TextAnchor.MiddleLeft);
            keyEl.SetBGColor(Color.clear);

            UIElement descEl = new UIElement();
            descEl.SetLocation(rowX + keyW + 0.6f, y, rowW - keyW - 1.0f, 1.45f);
            descEl.SetText(rows[i, 1], theme.PrimaryInk);
            descEl.SetFontSize(UIScaler.GetSmallerFont());
            descEl.SetTextAlignment(TextAnchor.MiddleLeft);
            descEl.SetBGColor(Color.clear);

            y += 1.58f;
        }

        Assets.Scripts.UI.Widgets.UIWidgets.Button(
            UIScaler.GetHCenter(-5.0f),
            panelY + panelH - 3.0f,
            10.0f,
            1.95f,
            CommonStringKeys.CLOSE.Translate(),
            delegate { Destroyer.Dialog(); },
            Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Destructive);
    }

    private class EditorToolbarInputHandler : MonoBehaviour
    {
        public System.Action onSave;
        public System.Action onQuickTest;
        public UIElement coordHud;
        private Vector2 mouseDownBoardPos;
        private bool trackingClick = false;
        private bool draggingComponent = false;
        private Vector2 dragStartBoardPos;
        private Vector2 dragStartCompPos;

        private static bool IsTypingInInputField()
        {
            var es = UnityEngine.EventSystems.EventSystem.current;
            if (es == null || es.currentSelectedGameObject == null) return false;
            return es.currentSelectedGameObject.GetComponent<UnityEngine.UI.InputField>() != null;
        }

        private void Update()
        {
            Game game = Game.Get();
            bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            bool typing = IsTypingInInputField();

            if (ctrl && Input.GetKeyDown(KeyCode.S))
            {
                onSave?.Invoke();
            }
            else if (ctrl && Input.GetKeyDown(KeyCode.F))
            {
                QuestEditorData.TypeSelect();
            }
            else if (Input.GetKeyDown(KeyCode.F5))
            {
                onQuickTest?.Invoke();
            }
            else if (!typing && Input.GetKeyDown(KeyCode.Tab))
            {
                if (game != null && game.qed != null && game.qed.selection != null)
                {
                    EditorComponent.IsCollapsed = !EditorComponent.IsCollapsed;
                    game.qed.selection.Update();
                }
            }
            else if (!typing && Input.GetKeyDown(KeyCode.R))
            {
                RotateSelected(shift ? -90 : 90);
            }
            else if (!typing && Input.GetKeyDown(KeyCode.Delete))
            {
                if (GameObject.FindGameObjectWithTag(Game.DIALOG) == null &&
                    game != null && game.qed != null && game.qed.selection != null &&
                    game.qed.selection.component != null)
                {
                    game.qed.selection.Delete();
                }
            }
            else if (!typing && (Input.GetKeyDown(KeyCode.H) || (shift && Input.GetKeyDown(KeyCode.Slash))))
            {
                ShowShortcutsHelp();
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
                {
                    Destroyer.Dialog();
                    return;
                }
                if (game != null && game.qed != null && game.qed.selection != null &&
                    (game.qed.selection.gettingPosition || game.qed.selection.gettingPositionSnap))
                {
                    game.qed.selection.gettingPosition = false;
                    game.qed.selection.gettingPositionSnap = false;
                    game.qed.selection.Update();
                    UIToast.Show("Placement cancelled");
                    return;
                }
            }

            if (game == null || !game.editMode || game.cc == null || game.CurrentQuest == null || game.CurrentQuest.qd == null) return;

            Vector2 boardPos = game.cc.GetMouseBoardPlane();
            if (coordHud != null)
            {
                coordHud.SetText(string.Format(System.Globalization.CultureInfo.InvariantCulture, "x: {0:0.0}  y: {1:0.0}", boardPos.x, boardPos.y));
            }

            bool hasDialog = GameObject.FindGameObjectWithTag(Game.DIALOG) != null;
            bool pickingPos = game.qed != null && game.qed.selection != null &&
                (game.qed.selection.gettingPosition || game.qed.selection.gettingPositionSnap);
            if (hasDialog || pickingPos)
            {
                trackingClick = false;
                draggingComponent = false;
                return;
            }

            float uiX = Input.mousePosition.x / UIScaler.GetPixelsPerUnit();
            float uiY = UIScaler.GetHeightUnits() - (Input.mousePosition.y / UIScaler.GetPixelsPerUnit());
            bool overSidebar = EditorComponent.IsCollapsed ? (uiX <= 2.3f && uiY <= 1.3f) : (uiX <= 21.2f);
            bool overEditorUI = overSidebar || uiY <= 2.7f || uiY >= UIScaler.GetHeightUnits() - 2.6f;

            // Right-drag selected spatial component directly on the board
            if (Input.GetMouseButtonDown(1) && !overEditorUI && game.qed != null && game.qed.selection != null)
            {
                var comp = game.qed.selection.component;
                if (comp is QuestData.Tile || comp is QuestData.Token || comp is QuestData.Spawn || comp is QuestData.Door)
                {
                    draggingComponent = true;
                    dragStartBoardPos = boardPos;
                    dragStartCompPos = comp.location;
                }
            }
            else if (Input.GetMouseButton(1) && draggingComponent && game.qed != null && game.qed.selection != null)
            {
                var comp = game.qed.selection.component;
                if (comp != null)
                {
                    Vector2 target = dragStartCompPos + (boardPos - dragStartBoardPos);
                    if (!shift) target = SnapToGrid(target, 0.25f);
                    if (Vector2.Distance(comp.location, target) > 0.01f)
                    {
                        comp.location = target;
                        comp.locationSpecified = true;
                        game.CurrentQuest.Remove(comp.sectionName);
                        game.CurrentQuest.Add(comp.sectionName);
                        game.CurrentQuest.ChangeAlpha(comp.sectionName, 1f);
                    }
                }
            }
            else if (Input.GetMouseButtonUp(1) && draggingComponent)
            {
                draggingComponent = false;
                if (game.qed != null && game.qed.selection != null)
                {
                    game.qed.selection.Update();
                }
            }

            if (Input.GetMouseButtonDown(0) && !overEditorUI)
            {
                mouseDownBoardPos = boardPos;
                trackingClick = true;
            }
            else if (Input.GetMouseButtonUp(0) && trackingClick)
            {
                trackingClick = false;
                if (!overEditorUI && Vector2.Distance(mouseDownBoardPos, boardPos) < 0.2f)
                {
                    var sideMap = new Dictionary<string, TileSideData>();
                    foreach (var ts in game.cd.Values<TileSideData>())
                    {
                        sideMap[ts.sectionName] = ts;
                    }
                    string hit = FindBoardComponentAt(boardPos, game.CurrentQuest.qd.components, sideMap);
                    if (!string.IsNullOrEmpty(hit))
                    {
                        QuestEditorData.SelectComponent(hit);
                    }
                }
            }
        }
    }

    private int heroCount = 0;
    public static int lastTestHeroCount = 0;

    public static int ResolveTestHeroCount(string savedValue, int min, int max)
    {
        int count;
        if (!int.TryParse(savedValue, out count))
        {
            count = min;
        }
        if (count < min) count = min;
        if (count > max) count = max;
        return count;
    }

    public static void HotReloadTest()
    {
        Game game = Game.Get();
        if (game == null || game.CurrentQuest == null || string.IsNullOrEmpty(game.CurrentQuest.questPath))
        {
            return;
        }
        int min = game.CurrentQuest.qd != null ? game.CurrentQuest.qd.quest.minHero : 1;
        int max = game.CurrentQuest.qd != null ? game.CurrentQuest.qd.quest.maxHero : 4;
        int count = lastTestHeroCount > 0 ? Mathf.Clamp(lastTestHeroCount, min, max) : min;
        LaunchTestRun(game.CurrentQuest.questPath, count);
    }

    public void Test()
    {
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
            return;

        Game game = Game.Get();
        int min = game.CurrentQuest.qd.quest.minHero;
        int max = game.CurrentQuest.qd.quest.maxHero;

        string val = "";
        Dictionary<string, string> savedData = game.config.data.Get("Valkyrie");
        if (savedData != null && savedData.ContainsKey("QuestEditorHeroCount"))
        {
            val = savedData["QuestEditorHeroCount"];
        }

        if (!int.TryParse(val, out heroCount))
        {
            heroCount = min;
        }

        if (heroCount < min)
            heroCount = min;
        if (heroCount > max)
            heroCount = max;

        DrawHeroSelection();
    }

    public void DrawHeroSelection()
    {
        Game game = Game.Get();
        int min = game.CurrentQuest.qd.quest.minHero;
        int max = game.CurrentQuest.qd.quest.maxHero;

        // Border
        UIElement ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-10), 9, 20, 10);
        new UIElementBorder(ui);

        // Label
        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-9), 10, 18, 2);
        if (game.gameType is MoMGameType)
        {
            ui.SetText(new StringKey("val", "QUEST_EDITOR_INVESTIGATOR_COUNT_LABEL"));
        }
        else
        {
            ui.SetText(new StringKey("val", "QUEST_EDITOR_HERO_COUNT_LABEL"));
        }

        // Minus
        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-5), 13, 2, 2);
        if (heroCount > min)
        {
            ui.SetButton(HeroCountDec);
            ui.SetText(CommonStringKeys.MINUS);
            new UIElementBorder(ui);
        }
        else
        {
            ui.SetText(CommonStringKeys.MINUS, Color.grey);
            new UIElementBorder(ui, Color.grey);
        }

        // Count
        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-2), 13, 4, 2);
        ui.SetText(heroCount.ToString());
        new UIElementBorder(ui);

        // Plus
        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(3), 13, 2, 2);
        if (heroCount < max)
        {
            ui.SetButton(HeroCountInc);
            ui.SetText(CommonStringKeys.PLUS);
            new UIElementBorder(ui);
        }
        else
        {
            ui.SetText(CommonStringKeys.PLUS, Color.grey);
            new UIElementBorder(ui, Color.grey);
        }

        // Start
        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(-9), 16, 8, 2);
        ui.SetText(new StringKey("val", "START"));
        ui.SetButton(StartTest);
        new UIElementBorder(ui);

        // Cancel
        ui = new UIElement();
        ui.SetLocation(UIScaler.GetHCenter(1), 16, 8, 2);
        ui.SetText(CommonStringKeys.CANCEL);
        ui.SetButton(CancelTest);
        new UIElementBorder(ui);
    }

    public void HeroCountInc()
    {
        heroCount++;
        Destroyer.Dialog();
        DrawHeroSelection();
    }

    public void HeroCountDec()
    {
        heroCount--;
        Destroyer.Dialog();
        DrawHeroSelection();
    }

    public void CancelTest()
    {
        Destroyer.Dialog();
    }

    public void StartTest()
    {
        Game game = Game.Get();
        Destroyer.Dialog();

        game.config.data.Add("Valkyrie", "QuestEditorHeroCount", heroCount.ToString());
        game.config.Save();

        QuestEditor.Save();

        string path = game.CurrentQuest.questPath;
        lastTestHeroCount = heroCount;
        LaunchTestRun(path, heroCount);
    }

    private static void LaunchTestRun(string path, int heroCount)
    {
        Game game = Game.Get();
        lastTestHeroCount = heroCount;
        Destroyer.Destroy();

        // All content data has been loaded by editor, cleanup everything
        game.cd = new ContentData(game.gameType.DataDirectory());
        // Load the base content
        string basecontentPackId = game.gameType.BaseContentPackId();
        game.ContentLoader.LoadContentID(basecontentPackId);

        // Load current configuration
        Dictionary<string, string> packs = game.config.data.Get(game.gameType.TypeName() + "Packs");
        if (packs != null)
        {
            foreach (KeyValuePair<string, string> kv in packs)
            {
                game.ContentLoader.LoadContentID(kv.Key);
            }
        }

        game.testMode = true;
        // Fetch all of the quest data and initialise the quest
        game.CurrentQuest = new Quest(new QuestData.Quest(path));
        game.heroCanvas.SetupUI();

        // int heroCount = Random.Range(game.CurrentQuest.qd.quest.minHero, game.CurrentQuest.qd.quest.maxHero + 1);

        List<HeroData> hOptions = new List<HeroData>(game.cd.Values<HeroData>());
        for (int i = 0; i < heroCount; i++)
        {
            game.CurrentQuest.heroes[i].heroData = hOptions[Random.Range(0, hOptions.Count)];
            game.CurrentQuest.vars.SetValue("#" + game.CurrentQuest.heroes[i].heroData.sectionName, 1);
            hOptions.Remove(game.CurrentQuest.heroes[i].heroData);
        }

        // Starting morale is number of heros
        game.CurrentQuest.vars.SetValue("$%morale", heroCount);
        // Set quest flag based on hero count
        game.CurrentQuest.vars.SetValue("#heroes", heroCount);
        game.CurrentQuest.heroesSelected = true;

        // Clear off heros if not required
        if (!game.gameType.DisplayHeroes())
        {
            game.heroCanvas.Clean();
        }
        else
        {
            game.heroCanvas.UpdateImages();
            game.heroCanvas.UpdateStatus();
        }

        // Draw morale if required
        if (game.gameType is D2EGameType)
        {
            new ClassSelectionScreen();
        }
        else
        {
            new InvestigatorItems();
        }
    }
}

