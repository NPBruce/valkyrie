using UnityEngine;
using Assets.Scripts.Content;
using Assets.Scripts.UI;
using System.Collections.Generic;
using ValkyrieTools;
using System.IO;
using System.Text;

// Quest editor static helper class
public class QuestEditor {

    // start editing a quest
    public static void Begin(string path)
    {
        Game game = Game.Get();
        // We load all packs for the editor, not just those selected
        foreach (string pack in game.cd.GetPacks())
        {
            game.ContentLoader.LoadContent(pack);
        }
        
        game.editMode = true;

        new MenuButton();
        new ToolsButton();

        // re-read quest data
        Reload(path);
    }

    // Reload a quest from file
    public static void Reload(string path)
    {
        Destroyer.Dialog();

        Game game = Game.Get();

        // Remove all current components
        if (game.CurrentQuest != null)   game.CurrentQuest.RemoveAll();

        // Clean up everything marked as 'editor'
        foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.EDITOR))
            Object.Destroy(go);

        // Read from file
        game.CurrentQuest = new Quest(new QuestData.Quest(path));

        // Is this needed?
        game.CurrentQuest.RemoveAll();

        // Add all components to the quest
        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in game.CurrentQuest.qd.components)
        {
            game.CurrentQuest.Add(kv.Key);
        }
        // Set all components to mostly transparent
        game.CurrentQuest.ChangeAlphaAll();

        // Create a new QED
        game.qed = new QuestEditorData(game.qed);
    }

    // Save the quest
    public static void Save()
    {
        Game game = Game.Get();
        // Add a comment at the start of the quest with the editor version

        StringBuilder questData = new StringBuilder()
            .Append("; Saved by version: ")
            .AppendLine(game.version);

        // Save quest meta content to a string
        questData.AppendLine(game.CurrentQuest.qd.quest.ToString());

        // Write to disk
        try
        {
            // first we serialize dictionary to know the available languages
            if (LocalizationRead.selectDictionary("qst") != null)
            {
                Dictionary<string, List<string>> localization_files =
                    LocalizationRead.dicts["qst"].SerializeMultiple();

                // Append to the end of the content file the languages files
                questData.AppendLine().AppendLine("[QuestText]");

                foreach (string language in localization_files.Keys)
                {
                    questData.AppendLine("Localization." + language + ".txt");
                    File.WriteAllText(
                        Path.GetDirectoryName(game.CurrentQuest.qd.questPath) + "/Localization." + language + ".txt",
                        string.Join(System.Environment.NewLine, localization_files[language].ToArray()));
                }

                questData.AppendLine();
            }
        }
        catch (System.Exception)
        {
            ValkyrieDebug.Log("Error: Failed to save quest in editor.");
            Application.Quit();
        }

        questData.AppendLine("[QuestData]");

        Dictionary<string, StringBuilder> fileData = new Dictionary<string, StringBuilder>();

        foreach (QuestData.QuestComponent qc in game.CurrentQuest.qd.components.Values)
        {
            string source = qc.source;
            if (source.Length == 0)
            {
                source = "quest.ini";
            }

            if (!fileData.ContainsKey(source))
            {
                StringBuilder thisFile = new StringBuilder();
                if (!source.Equals("quest.ini"))
                {
                    thisFile.Append("; Saved by version: ").AppendLine(game.version);
                    questData.AppendLine(source);
                }
                fileData.Add(source, thisFile);
            }
            if (!(qc is PerilData))
            {
                fileData[source].AppendLine().Append(qc);
            }
        }

        if (fileData.ContainsKey("quest.ini"))
        {
            fileData["quest.ini"] = questData.Append(fileData["quest.ini"]);
        }
        else
        {
            fileData.Add("quest.ini", questData);
        }

        foreach (KeyValuePair<string, StringBuilder> kv in fileData)
        {
            string outFile = Path.Combine(Path.GetDirectoryName(game.CurrentQuest.qd.questPath), kv.Key);
           // Write to disk
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(outFile));
                File.WriteAllText(outFile, kv.Value.ToString());
            }
            catch (System.Exception)
            {
                ValkyrieDebug.Log("Error: Failed to write to " + outFile + ", components lost");
                Application.Quit();
            }
        }

        Destroyer.Dialog();

        // Warn if editor UI language differs from scenario default language
        if (!string.Equals(game.currentLang, game.CurrentQuest.qd.quest.defaultLanguage, System.StringComparison.Ordinal))
        {
            string msg = string.Format(
                "Warning: Editor UI language ({0}) differs from scenario default language ({1}). Text changes were saved to {0}.",
                game.currentLang,
                game.CurrentQuest.qd.quest.defaultLanguage);
            ValkyrieDebug.Log(msg);

            UIElement ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-10), 10, 20, 8);
            new UIElementBorder(ui);

            ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-9), 11, 18, 4);
            ui.SetText(msg);

            ui = new UIElement();
            ui.SetLocation(UIScaler.GetHCenter(-3), 15.5f, 6, 1.5f);
            ui.SetText(CommonStringKeys.OK);
            ui.SetButton(Destroyer.Dialog);
            new UIElementBorder(ui);
        }
    }

    /// <summary>
    /// Find each stringkey in dictionary inside the ini file. If doesn't appear, it is unused, can be removed
    /// </summary>
    /// <param name="localization_file"></param>
    /// <param name="ini_file"></param>
    public static void removeUnusedStringKeys(List<string> localization_file, string ini_file)
    {
        // Search each line except first one
        for (int pos = localization_file.Count - 1; pos > 0; pos--)
        {
            string key = "{qst:" + localization_file[pos].Split(',')[0] + "}";
            if (!ini_file.Contains(key))
            {
                localization_file.RemoveAt(pos);
            }
        }
    }
}
