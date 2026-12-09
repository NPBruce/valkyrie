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

    public ToolsButton()
    {
        Game game = Game.Get();
        if (!game.editMode)
            return;

        Color barBg = new Color(0.055f, 0.07f, 0.10f, 0.94f);
        float availRight = Mathf.Max(18f, UIScaler.GetWidthUnits() - 21.5f);

        // Unified dark-glass top dock backdrop behind toolbar & quick-jump pills
        UIElement topDock = new UIElement(Game.QUESTUI);
        topDock.SetLocation(21.2f, 0, UIScaler.GetWidthUnits() - 21.2f, 2.65f);
        topDock.SetBGColor(new Color(0.025f, 0.032f, 0.05f, 0.88f));
        new UIElementBorder(topDock, new Color(0.45f, 0.55f, 0.72f, 0.35f));

        float baseBarWidth = 29.0f;
        float barScale = Mathf.Min(1f, availRight / baseBarWidth);
        float gap = 0.2f * barScale;

        float wComp = 5.4f * barScale;
        float wTools = 3.8f * barScale;
        float wGraph = 4.0f * barScale;
        float wQuick = 5.2f * barScale;
        float wSaveTest = 5.8f * barScale;
        float wSave = 3.8f * barScale;

        float xComp = UIScaler.GetRight(-wComp);
        float xTools = xComp - gap - wTools;
        float xGraph = xTools - gap - wGraph;
        float xQuick = xGraph - gap - wQuick;
        float xSaveTest = xQuick - gap - wSaveTest;
        float xSave = xSaveTest - gap - wSave;

        UIElement ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xComp, 0, wComp, 1.3f);
        ui.SetText(new StringKey("val", "COMPONENTS"));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(barBg);
        ui.SetButton(delegate { QuestEditorData.TypeSelect(); });
        new UIElementBorder(ui);

        ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xTools, 0, wTools, 1.3f);
        ui.SetText(TOOLS);
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(barBg);
        ui.SetButton(EditorTools.Create);
        new UIElementBorder(ui);

        ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xGraph, 0, wGraph, 1.3f);
        ui.SetText("Graph");
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(barBg);
        ui.SetButton(delegate { new EditorGraphWindow(); });
        new UIElementBorder(ui);

        ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xQuick, 0, wQuick, 1.3f);
        ui.SetText("Quick Test");
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(barBg);
        ui.SetButton(QuickTest);
        new UIElementBorder(ui, new Color(0.35f, 0.85f, 0.65f, 0.9f));

        ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xSaveTest, 0, wSaveTest, 1.3f);
        ui.SetText(new StringKey("val", "SAVE_TEST"));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(barBg);
        ui.SetButton(Test);
        new UIElementBorder(ui);

        ui = new UIElement(Game.QUESTUI);
        ui.SetLocation(xSave, 0, wSave, 1.3f);
        ui.SetText(new StringKey("val", "SAVE"));
        ui.SetFontSize(UIScaler.GetSmallerFont());
        ui.SetBGColor(barBg);
        ui.SetButton(QuickSave);
        new UIElementBorder(ui, new Color(0.88f, 0.68f, 0.28f, 0.9f));

        var inputObj = new GameObject("EditorToolbarShortcuts");
        inputObj.tag = Game.QUESTUI;
        inputObj.transform.SetParent(game.uICanvas.transform);
        var handler = inputObj.AddComponent<EditorToolbarInputHandler>();
        handler.onSave = QuickSave;
        handler.onQuickTest = QuickTest;

        // 1-click Component Category Quick-Jump strip
        string[] quickCats = game.gameType is MoMGameType
            ? new[] { "Quest", "Tile", "Token", "Event", "Spawn", "Puzzle", "QItem" }
            : new[] { "Quest", "Tile", "Token", "Event", "Spawn", "Door", "QItem" };
        float qx = 21.5f;
        float qw = 3.2f;
        foreach (string cat in quickCats)
        {
            string captured = cat;
            UIElement qbtn = new UIElement(Game.QUESTUI);
            qbtn.SetLocation(qx, 1.45f, qw, 1.1f);
            qbtn.SetText(captured == "QItem" ? "Item" : captured, new Color(0.84f, 0.88f, 0.94f));
            qbtn.SetFontSize(UIScaler.GetSmallerFont());
            qbtn.SetBGColor(new Color(0.05f, 0.065f, 0.09f, 0.88f));
            qbtn.SetButton(delegate
            {
                if (captured == "Quest") QuestEditorData.SelectQuest();
                else QuestEditorData.TypeSelect(captured);
            });
            new UIElementBorder(qbtn);
            qx += qw + 0.25f;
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

    private class EditorToolbarInputHandler : MonoBehaviour
    {
        public System.Action onSave;
        public System.Action onQuickTest;
        public UIElement coordHud;
        private Vector2 mouseDownBoardPos;
        private bool trackingClick = false;

        private void Update()
        {
            Game game = Game.Get();
            bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            if (ctrl && Input.GetKeyDown(KeyCode.S))
            {
                onSave?.Invoke();
            }
            else if (Input.GetKeyDown(KeyCode.F5))
            {
                onQuickTest?.Invoke();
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
                return;
            }

            float uiX = Input.mousePosition.x / UIScaler.GetPixelsPerUnit();
            float uiY = UIScaler.GetHeightUnits() - (Input.mousePosition.y / UIScaler.GetPixelsPerUnit());
            bool overSidebar = EditorComponent.IsCollapsed ? (uiX <= 2.3f && uiY <= 1.3f) : (uiX <= 21.2f);
            bool overEditorUI = overSidebar || uiY <= 2.7f || uiY >= UIScaler.GetHeightUnits() - 2.6f;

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

