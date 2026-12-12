using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Assets.Scripts.UI.Screens;
using UnityEngine;

namespace Assets.Scripts.UI
{
    /// <summary>
    /// Automated screenshot capture runner triggered when VALKYRIE_AUDIT_DIR is set.
    /// Captures key UI and Quest Editor screens for visual audit and exits cleanly.
    /// </summary>
    public class UIScreenshotAudit : MonoBehaviour
    {
        private string outDir;

        public static void TryStart(Game game)
        {
            string dir = Environment.GetEnvironmentVariable("VALKYRIE_AUDIT_DIR");
            if (string.IsNullOrEmpty(dir) || game == null) return;
            Directory.CreateDirectory(dir);
            var runner = game.gameObject.AddComponent<UIScreenshotAudit>();
            runner.outDir = dir;
        }

        private IEnumerator Start()
        {
            Game game = Game.Get();
            Destroyer.Dialog();
            yield return null;
            new GameSelectionScreen(false);
            yield return new WaitForSeconds(0.5f);
            yield return Capture("01_game_selection.png");

            if (game.gameSelect != null)
            {
                game.gameSelect.MoM();
            }
            yield return new WaitForSeconds(0.8f);
            yield return Capture("02_main_menu.png");

            Destroyer.Dialog();
            new OptionsScreen();
            yield return new WaitForSeconds(0.4f);
            yield return Capture("03_options.png");

            new AdvancedOptionsScreen();
            yield return new WaitForSeconds(0.4f);
            yield return Capture("09_advanced_options.png");

            // Capture Descent (Arcane Cobalt & Molten Rune) skin previews
            GameType savedType = game.gameType;
            game.gameType = new D2EGameType();
            Destroyer.Dialog();
            yield return null;
            GameStateManager.MainMenu();
            yield return new WaitForSeconds(0.5f);
            yield return Capture("30_descent_main_menu.png");

            Destroyer.Dialog();
            new OptionsScreen();
            yield return new WaitForSeconds(0.4f);
            yield return Capture("26_descent_options.png");

            new AdvancedOptionsScreen();
            yield return new WaitForSeconds(0.4f);
            yield return Capture("27_descent_advanced_options.png");

            new WidgetGalleryScreen();
            yield return new WaitForSeconds(0.4f);
            yield return Capture("29_descent_widget_gallery.png");

            Destroyer.Dialog();
            yield return null;
            new ContentSelectScreen();
            yield return new WaitForSeconds(0.4f);
            yield return Capture("31_descent_content_select.png");

            Destroyer.Dialog();
            yield return null;
            new SaveSelectScreen();
            yield return new WaitForSeconds(0.4f);
            yield return Capture("32_descent_save_select.png");

            Destroyer.Dialog();
            yield return null;
            GameStateManager.MainMenu();
            yield return new WaitForSeconds(0.3f);
            game.SelectEditQuest();
            yield return new WaitForSeconds(0.4f);
            yield return Capture("33_descent_quest_edit_selection.png");

            Destroyer.Dialog();
            game.gameType = savedType;
            GameStateManager.MainMenu();
            yield return new WaitForSeconds(0.3f);

            new WidgetGalleryScreen();
            yield return new WaitForSeconds(0.4f);
            yield return Capture("28_mom_widget_gallery.png");

            Destroyer.Dialog();
            GameStateManager.MainMenu();
            yield return new WaitForSeconds(0.3f);
            game.SelectQuest();
            yield return new WaitForSeconds(1.0f);
            yield return Capture("04_quest_selection.png");

            Destroyer.Dialog();
            yield return null;
            new ContentSelectScreen();
            yield return new WaitForSeconds(0.5f);
            yield return Capture("17_content_select.png");

            Destroyer.Dialog();
            yield return null;
            new SaveSelectScreen();
            yield return new WaitForSeconds(0.4f);
            yield return Capture("19_save_select.png");

            Destroyer.Dialog();
            yield return null;
            GameStateManager.MainMenu();
            yield return new WaitForSeconds(0.3f);
            game.SelectEditQuest();
            yield return new WaitForSeconds(0.5f);
            yield return Capture("05_quest_edit_selection.png");

            Dictionary<string, QuestData.Quest> userQuests = QuestLoader.GetUserUnpackedQuests();
            if (userQuests != null && userQuests.Count > 0)
            {
                string firstPath = null;
                foreach (var kv in userQuests)
                {
                    firstPath = kv.Value.path;
                    break;
                }
                if (!string.IsNullOrEmpty(firstPath))
                {
                    foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.DIALOG))
                        Destroy(go);
                    if (game.CurrentQuest != null) game.CurrentQuest.RemoveAll();

                    GameStateManager.Editor.EditQuest(firstPath);
                    yield return new WaitForSeconds(1.2f);
                    yield return Capture("06_quest_editor_quest.png");

                    if (game.CurrentQuest != null && game.CurrentQuest.qd != null)
                    {
                        var comps = game.CurrentQuest.qd.components;
                        string tileKey = FindFirstKey<QuestData.Tile>(comps);
                        if (!string.IsNullOrEmpty(tileKey))
                        {
                            QuestEditorData.SelectComponent(tileKey);
                            yield return new WaitForSeconds(0.9f);
                            yield return Capture("07_quest_editor_tile.png");
                        }

                        string tokenKey = FindFirstKey<QuestData.Token>(comps);
                        if (!string.IsNullOrEmpty(tokenKey))
                        {
                            QuestEditorData.SelectComponent(tokenKey);
                            yield return new WaitForSeconds(0.9f);
                            yield return Capture("10_quest_editor_token.png");
                        }

                        string eventKey = FindFirstKey<QuestData.Event>(comps);
                        if (!string.IsNullOrEmpty(eventKey))
                        {
                            QuestEditorData.SelectComponent(eventKey);
                            yield return new WaitForSeconds(1.8f);
                            yield return Capture("11_quest_editor_event.png");
                        }

                        string spawnKey = FindFirstKey<QuestData.Spawn>(comps);
                        if (!string.IsNullOrEmpty(spawnKey))
                        {
                            QuestEditorData.SelectComponent(spawnKey);
                            yield return new WaitForSeconds(1.0f);
                            yield return Capture("12_quest_editor_spawn.png");
                        }

                        string puzzleKey = FindFirstKey<QuestData.Puzzle>(comps);
                        if (!string.IsNullOrEmpty(puzzleKey))
                        {
                            QuestEditorData.SelectComponent(puzzleKey);
                            yield return new WaitForSeconds(0.6f);
                            yield return Capture("20_quest_editor_puzzle.png");
                        }

                        string itemKey = FindFirstKey<QuestData.QItem>(comps);
                        if (!string.IsNullOrEmpty(itemKey))
                        {
                            QuestEditorData.SelectComponent(itemKey);
                            yield return new WaitForSeconds(0.6f);
                            yield return Capture("21_quest_editor_item.png");
                        }

                        string uiKey = FindFirstKey<QuestData.UI>(comps);
                        if (!string.IsNullOrEmpty(uiKey))
                        {
                            QuestEditorData.SelectComponent(uiKey);
                            yield return new WaitForSeconds(0.6f);
                            yield return Capture("22_quest_editor_ui.png");
                        }

                        string monsterKey = FindFirstKey<QuestData.CustomMonster>(comps);
                        if (!string.IsNullOrEmpty(monsterKey))
                        {
                            QuestEditorData.SelectComponent(monsterKey);
                            yield return new WaitForSeconds(0.6f);
                            yield return Capture("23_quest_editor_custom_monster.png");
                        }
                    }

                    QuestEditorData.TypeSelect();
                    yield return new WaitForSeconds(0.4f);
                    yield return Capture("08_quest_editor_components.png");
                    Destroyer.Dialog();
                    yield return null;

                    EditorTools.Create();
                    yield return new WaitForSeconds(0.4f);
                    yield return Capture("13_quest_editor_tools.png");
                    Destroyer.Dialog();
                    yield return null;

                    new EditorGraphWindow();
                    yield return new WaitForSeconds(0.5f);
                    yield return Capture("14_quest_editor_graph.png");
                    Destroyer.Dialog();
                    yield return null;

                    ToolsButton.ShowShortcutsHelp();
                    yield return new WaitForSeconds(0.4f);
                    yield return Capture("15_quest_editor_shortcuts.png");
                    Destroyer.Dialog();
                    yield return null;

                    new ReorderComponents();
                    yield return new WaitForSeconds(0.4f);
                    yield return Capture("24_quest_editor_reorder.png");
                    Destroyer.Dialog();
                    yield return null;

                    if (game.qed != null && game.qed.selection != null)
                    {
                        EditorComponent.IsCollapsed = true;
                        game.qed.selection.Update();
                        yield return new WaitForSeconds(0.4f);
                        yield return Capture("16_quest_editor_collapsed.png");
                        EditorComponent.IsCollapsed = false;
                    }

                    // Capture live in-game HUD
                    QuestData.Quest firstQuest = null;
                    foreach (var kv in userQuests)
                    {
                        firstQuest = kv.Value;
                        break;
                    }
                    if (firstQuest != null)
                    {
                        Destroyer.Destroy();
                        yield return null;
                        game.StartQuest(firstQuest);
                        yield return new WaitForSeconds(1.5f);
                        yield return Capture("25_in_game_hud.png");

                        // Capture all 7 re-themed puzzle windows
                        string[] puzzleClasses = { "code", "slide", "tower", "lock", "pipe", "rotate", "image" };
                        string[] puzzleFiles =
                        {
                            "34_puzzle_code.png",
                            "35_puzzle_slide.png",
                            "36_puzzle_tower.png",
                            "37_puzzle_lock.png",
                            "38_puzzle_pipe.png",
                            "39_puzzle_rotate.png",
                            "40_puzzle_image.png",
                        };
                        string firstPuzzleImg = "";
                        if (game.cd != null)
                        {
                            foreach (string pk in game.cd.Keys<PuzzleData>())
                            {
                                firstPuzzleImg = pk;
                                break;
                            }
                        }
                        for (int pi = 0; pi < puzzleClasses.Length; pi++)
                        {
                            UnityEngine.Random.InitState(42 + pi);
                            var qp = new QuestData.Puzzle("AuditPuzzle_" + puzzleClasses[pi]);
                            qp.puzzleClass = puzzleClasses[pi];
                            qp.puzzleLevel = 3;
                            qp.puzzleAltLevel = 3;
                            qp.skill = "{strength}";
                            qp.imageType = firstPuzzleImg;
                            game.CurrentQuest.qd.components[qp.sectionName] = qp;
                            var ev = new EventManager.Event(qp.sectionName);

                            if (qp.puzzleClass == "code") new PuzzleCodeWindow(ev);
                            else if (qp.puzzleClass == "slide") new PuzzleSlideWindow(ev);
                            else if (qp.puzzleClass == "tower") new PuzzleTowerWindow(ev);
                            else if (qp.puzzleClass == "lock") new PuzzleLockWindow(ev);
                            else if (qp.puzzleClass == "pipe") new PuzzlePipeWindow(ev);
                            else if (qp.puzzleClass == "rotate") new PuzzleRotateWindow(ev);
                            else if (qp.puzzleClass == "image" && !string.IsNullOrEmpty(firstPuzzleImg)) new PuzzleImageWindow(ev);
                            else continue;

                            yield return new WaitForSeconds(0.35f);
                            yield return Capture(puzzleFiles[pi]);
                            Destroyer.Dialog();
                            yield return null;
                        }
                    }
                }
            }

            Application.Quit();
        }

        private static string FindFirstKey<T>(Dictionary<string, QuestData.QuestComponent> comps) where T : QuestData.QuestComponent
        {
            if (comps == null) return null;
            foreach (var kv in comps)
            {
                if (kv.Value is T) return kv.Key;
            }
            return null;
        }

        private IEnumerator Capture(string filename)
        {
            yield return new WaitForEndOfFrame();
            string path = Path.Combine(outDir, filename);
            ScreenCapture.CaptureScreenshot(path);
            yield return new WaitForSeconds(0.25f);
        }
    }
}
