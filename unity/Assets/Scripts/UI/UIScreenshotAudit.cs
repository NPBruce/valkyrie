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
            yield return new WaitForSeconds(0.5f);
            yield return Capture("01_game_selection.png");

            Game game = Game.Get();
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

            Destroyer.Dialog();
            GameStateManager.MainMenu();
            yield return new WaitForSeconds(0.3f);
            game.SelectQuest();
            yield return new WaitForSeconds(1.0f);
            yield return Capture("04_quest_selection.png");

            Destroyer.Dialog();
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
                            yield return new WaitForSeconds(1.0f);
                            yield return Capture("11_quest_editor_event.png");
                        }

                        string spawnKey = FindFirstKey<QuestData.Spawn>(comps);
                        if (!string.IsNullOrEmpty(spawnKey))
                        {
                            QuestEditorData.SelectComponent(spawnKey);
                            yield return new WaitForSeconds(1.0f);
                            yield return Capture("12_quest_editor_spawn.png");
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

                    if (game.qed != null && game.qed.selection != null)
                    {
                        EditorComponent.IsCollapsed = true;
                        game.qed.selection.Update();
                        yield return new WaitForSeconds(0.4f);
                        yield return Capture("16_quest_editor_collapsed.png");
                        EditorComponent.IsCollapsed = false;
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
