using UnityEngine;
using Assets.Scripts.Content;
using Assets.Scripts.UI;
using System.Security.Cryptography;
using System.IO;
using Ionic.Zip;
using ValkyrieTools;
using System.Collections.Generic;
using Assets.Scripts;

public class EditorTools
{
    private static readonly StringKey VALIDATE_SCENARIO = new StringKey("val", "VALIDATE_SCENARIO");
    private static readonly StringKey OPTIMIZE_LOCALIZATION = new StringKey("val", "OPTIMIZE_LOCALIZATION");
    private static readonly StringKey CREATE_PACKAGE = new StringKey("val", "CREATE_PACKAGE");
    private static readonly StringKey REORDER_COMPONENTS = new StringKey("val", "REORDER_COMPONENTS");

    public static void Create()
    {

        Game game = Game.Get();
        if (GameObject.FindGameObjectWithTag(Game.DIALOG) != null)
        {
            return;
        }

        float panelW = 24.0f;
        float panelH = 20.6f;
        float panelX = (UIScaler.GetWidthUnits() - panelW) * 0.5f;
        float panelY = 4.2f;

        Assets.Scripts.UI.Widgets.UIWidgets.Panel(panelX, panelY, panelW, panelH, "Tools");

        var grid = new Assets.Scripts.UI.Widgets.UIWidgetGrid(panelX, panelY, panelW, panelH, columns: 1, rowGap: 0.55f);
        float footerY = grid.CenterContentAndFooter(contentHeight: 12.2f, footerHeight: 2.1f, footerGap: 1.0f);

        var c1 = grid.NextCell(0, 2.0f);
        Assets.Scripts.UI.Widgets.UIWidgets.Button(c1.X, c1.Y, c1.W, c1.H, VALIDATE_SCENARIO.Translate(), Validate_Scenario, Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

        var c2 = grid.NextCell(0, 2.0f);
        Assets.Scripts.UI.Widgets.UIWidgets.Button(c2.X, c2.Y, c2.W, c2.H, OPTIMIZE_LOCALIZATION.Translate(), Optimize_Localization, Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

        var c3 = grid.NextCell(0, 2.0f);
        Assets.Scripts.UI.Widgets.UIWidgets.Button(c3.X, c3.Y, c3.W, c3.H, CREATE_PACKAGE.Translate(), delegate { CreatePackage(); }, Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

        var c4 = grid.NextCell(0, 2.0f);
        Assets.Scripts.UI.Widgets.UIWidgets.Button(c4.X, c4.Y, c4.W, c4.H, REORDER_COMPONENTS.Translate(), delegate { new ReorderComponents(); }, Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

        var c5 = grid.NextCell(0, 2.0f, customGap: 0f);
        Assets.Scripts.UI.Widgets.UIWidgets.Button(c5.X, c5.Y, c5.W, c5.H, "Node Graph", delegate { new EditorGraphWindow(); }, Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Secondary);

        float cancelW = 10.0f;
        Assets.Scripts.UI.Widgets.UIWidgets.Button(panelX + (panelW - cancelW) * 0.5f, footerY, cancelW, 2.1f, CommonStringKeys.CANCEL.Translate(), Destroyer.Dialog, Assets.Scripts.UI.Widgets.UIWidgetButtonStyle.Destructive);
    }

    /// <summary>
    /// Check the scenario to find possible bugs (Issue #56)
    /// </summary>
    private static void Validate_Scenario()
    {
        Destroyer.Dialog();
        Game game = Game.Get();
        DictionaryI18n questDict = null;
        LocalizationRead.dicts.TryGetValue("qst", out questDict);
        List<string> warnings = QuestValidator.Validate(
            game.CurrentQuest.qd,
            game.gameType is MoMGameType,
            game.cd.GetAll<ItemData>(),
            questDict,
            game.cd.GetAll<TileSideData>());

        foreach (string w in warnings)
        {
            ValkyrieDebug.Log("Validation warning: " + w);
        }

        UIElement ui = new UIElement();
        ui.SetLocation((UIScaler.GetWidthUnits() - 26) / 2, 4, 26, 20);
        new UIElementBorder(ui);

        UIElementScrollVertical scroll = new UIElementScrollVertical();
        scroll.SetLocation((UIScaler.GetWidthUnits() - 24) / 2, 5, 24, 15);
        new UIElementBorder(scroll);

        if (warnings.Count == 0)
        {
            ui = new UIElement(Game.DIALOG, scroll.GetScrollTransform());
            ui.SetLocation(0.5f, 0.5f, 22, 1.5f);
            ui.SetText("No validation issues found.", Color.green);
        }
        else
        {
            float y = 0.2f;
            foreach (string w in warnings)
            {
                ui = new UIElement(Game.DIALOG, scroll.GetScrollTransform());
                ui.SetLocation(0.2f, y, 22, 1.5f);
                ui.SetText(w, Color.yellow);
                y += 1.6f;
            }
            scroll.SetScrollSize(y);
        }

        ui = new UIElement();
        ui.SetLocation((UIScaler.GetWidthUnits() - 10) / 2, 21, 10, 2);
        ui.SetText(CommonStringKeys.CLOSE);
        ui.SetButton(Destroyer.Dialog);
        new UIElementBorder(ui);
    }

    /// <summary>
    /// Create keys to repeated texts and reference it
    /// </summary>
    private static void Optimize_Localization()
    {

    }

    /// <summary>
    /// Create a .valkyrie package and associated meta data
    /// </summary>
    private static void CreatePackage()
    {
        Destroyer.Dialog();
        Game game = Game.Get();

        // save content before creating the package
        QuestEditor.Save();

        string packageName = Path.GetFileName(Path.GetDirectoryName(game.CurrentQuest.qd.questPath));
        try
        {
            string desktopDir = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop);
            string destination = Path.Combine(desktopDir, packageName);
            int postfix = 2;
            while (Directory.Exists(destination))
            {
                destination = Path.Combine(desktopDir, packageName + postfix++);
            }
            Directory.CreateDirectory(destination);

            string packageFile = Path.Combine(destination, packageName + ValkyrieConstants.ScenarioDownloadContainerExtension);

            using (var zip = new ZipFile())
            {
                zip.AddDirectory(Path.GetDirectoryName(game.CurrentQuest.qd.questPath));
                zip.Save(packageFile);
            }

            // Append sha version
            using (FileStream stream = File.OpenRead(packageFile))
            {
                byte[] checksum = SHA256Managed.Create().ComputeHash(stream);
                game.CurrentQuest.qd.quest.version = System.BitConverter.ToString(checksum);
            }

            string icon = game.CurrentQuest.qd.quest.image.Replace('\\', '/');
            if (icon.Length > 0)
            {
                string iconName = Path.GetFileName(icon);
                // Temp hack to get ToString to output local file
                game.CurrentQuest.qd.quest.image = iconName;
                string src = Path.Combine(Path.GetDirectoryName(game.CurrentQuest.qd.questPath), icon);
                string dest = Path.Combine(destination, iconName);
                File.Copy(src, dest);
            }
            string manifest = game.CurrentQuest.qd.quest.ToString();
            // Restore icon
            game.CurrentQuest.qd.quest.image = icon;

            foreach (KeyValuePair<string, string> kv in LocalizationRead.selectDictionary("qst").ExtractAllMatches("quest.name"))
            {
                manifest += "name." + kv.Key + "=" + kv.Value + System.Environment.NewLine;
            }

            foreach (KeyValuePair<string, string> kv in LocalizationRead.selectDictionary("qst").ExtractAllMatches("quest.synopsys"))
            {
                manifest += "synopsys." + kv.Key + "=" + kv.Value.Replace("\n", "").Replace("\r", "") + System.Environment.NewLine;
            }

            foreach (KeyValuePair<string, string> kv in LocalizationRead.selectDictionary("qst").ExtractAllMatches("quest.description"))
            {
                manifest += "description." + kv.Key + "=" + kv.Value.Replace("\n", "\\n").Replace("\r", "") + System.Environment.NewLine;
            }

            foreach (KeyValuePair<string, string> kv in LocalizationRead.selectDictionary("qst").ExtractAllMatches("quest.authors"))
            {
                manifest += "authors." + kv.Key + "=" + kv.Value.Replace("\n", "\\n").Replace("\\r", "") + System.Environment.NewLine;
            }

            foreach (KeyValuePair<string, string> kv in LocalizationRead.selectDictionary("qst").ExtractAllMatches("quest.authors_short"))
            {
                manifest += "authors_short." + kv.Key + "=" + kv.Value.Replace("\n", "").Replace("\r", "") + System.Environment.NewLine;
            }

            File.WriteAllText(Path.Combine(destination, packageName + ".ini"), manifest);
        }
        catch (System.IO.IOException e)
        {
            ValkyrieDebug.Log("Warning: Unable to write to valkyrie package." + e.Message);
        }
    }
}
