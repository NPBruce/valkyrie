using Assets.Scripts;
using Assets.Scripts.Content;
using Assets.Scripts.UI.Screens;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using ValkyrieTools;

public class QuestsManager
{
    // Ini content for all remote quests
    //   key : quest name
    //   value : Quest object
    public Dictionary<string, QuestData.Quest> remote_quests_data = null;

    // Ini content for all local quests (only required when offline)
    //   key : quest name
    //   value : Quest object
    public Dictionary<string, QuestData.Quest> local_quests_data = null;

    // List of all quests sorted from small to high (should be displayed the other way)
    //   key : sort value 
    //   value : Quest package name
    SortedList<string, string> quests_sorted_by_author = null;
    SortedList<string, string> quests_sorted_by_name = null;
    SortedList<float, string>  quests_sorted_by_difficulty = null;
    SortedList<int, string> quests_sorted_by_duration = null;

    SortedList<float, string> quests_sorted_by_rating = null;
    SortedList<System.DateTime, string> quests_sorted_by_date = null;
    SortedList<float, string> quests_sorted_by_win_ratio = null;
    SortedList<float, string> quests_sorted_by_avg_duration = null;

    // status of download of quest list
    public bool error_download = false;
    public string error_download_description = "";

    // Callback when download is done
    Action<bool> cb_download = null;

    // Current mode to get quest list
    // Default is local, it changes when file has been downloaded
    // It can also be set by user
    public enum QuestListMode { ONLINE, LOCAL, DOWNLOADING, ERROR_DOWNLOAD };
    public QuestListMode quest_list_mode = QuestListMode.LOCAL;
    bool force_local_quest = false;

    public QuestsManager()
	{
        remote_quests_data = new Dictionary<string, QuestData.Quest>();

        Game game = Game.Get();

        // -- Download remote quests list INI file --
        if (game.gameType.TypeName() == "MoM")
        {
            HTTPManager.Get("https://raw.githubusercontent.com/NPBruce/valkyrie-store/master/MoM/manifestDownload.ini", QuestsDownload_callback);
            quest_list_mode = QuestListMode.DOWNLOADING;
        }
        else if (game.gameType.TypeName() == "D2E")
        {
            HTTPManager.Get("https://raw.githubusercontent.com/NPBruce/valkyrie-store/master/D2E/manifestDownload.ini", QuestsDownload_callback);
            quest_list_mode = QuestListMode.DOWNLOADING;
        }
        else
        {
            ValkyrieTools.ValkyrieDebug.Log("ERROR: DownloadQuests is called when no game type has been selected");
            return;
        }
    }

    public void Register_cb_download(Action<bool> cb_download_p)
    {
        cb_download = cb_download_p;
    }

    // This is called by a user action
    public void SetMode(QuestListMode qlm)
    {
        quest_list_mode = qlm;

        if (qlm == QuestListMode.ONLINE)
        {
            force_local_quest = false;
        }
        else
        {
            force_local_quest = true;
        }
    }

    private void QuestsDownload_callback(string data, bool error, System.Uri uri)
    {
        if (error)
        {
            error_download = true;
            error_download_description = data;
            // Callback to display screen
            if (cb_download != null)
                cb_download(false);

            quest_list_mode = QuestListMode.ERROR_DOWNLOAD;

            return;
        }

        if(!force_local_quest)
            quest_list_mode = QuestListMode.ONLINE;

        // Parse ini
        IniData remoteManifest = IniRead.ReadFromString(data);
        foreach (KeyValuePair<string, Dictionary<string, string>> quest_kv in remoteManifest.data)
        {
            remote_quests_data.Add(quest_kv.Key, new QuestData.Quest(quest_kv.Key, quest_kv.Value));
        }

        if (remote_quests_data.Count == 0)
        {
            Debug.Log("ERROR: Quest list is empty\n");
            error_download = true;
            error_download_description = "ERROR: Quest list is empty";
            if (cb_download != null)
                cb_download(false);
            return;
        }

        CheckLocalAvailability();

        if (cb_download != null)
            cb_download(true);
    }

    private void CheckLocalAvailability()
    {
        string saveLocation = ContentData.DownloadPath();
        ManifestManager manager = new ManifestManager(saveLocation);
        IniData localManifest = manager.GetLocalQuestManifestIniData();
        if (localManifest == null)
            return;

        // Update download status for each questData and check if update is available
        foreach (KeyValuePair<string, QuestData.Quest> quest_data in remote_quests_data)
        {
            if(localManifest.data.ContainsKey(quest_data.Key))
            {
                quest_data.Value.downloaded = true;
                localManifest.data[quest_data.Key].TryGetValue("version", out string localVersion);
                quest_data.Value.update_available = (localVersion != quest_data.Value.version);
            }
        }
    }
    
    public void SetQuestAvailability(string key, bool isAvailable)
    {
        string saveLocation = ContentData.DownloadPath();
        ManifestManager manager = new ManifestManager(saveLocation);
        IniData localManifest = manager.GetLocalQuestManifestIniData();

        if (isAvailable)
        {
            IniData downloaded_quest = IniRead.ReadFromString(remote_quests_data[key].ToString());
            localManifest.Remove(key);
            localManifest.Add(key, downloaded_quest.data["Quest"]);

            // Update local cache if it exists
            if (local_quests_data != null)
            {
                // Constructing a QuestData.Quest from IniData:
                QuestData.Quest newQuest = new QuestData.Quest(key, downloaded_quest.data["Quest"]);
                newQuest.valid = true; // Assume valid if downloaded successfully
                
                if (local_quests_data.ContainsKey(key))
                {
                    local_quests_data[key] = newQuest;
                }
                else
                {
                    local_quests_data.Add(key, newQuest);
                }
            }
        }
        else
        {
            if(localManifest.Get(key) != null )
                localManifest.Remove(key);
            // we need to delete /temp and reload list
            UnloadLocalQuests();
        }

        if (File.Exists(saveLocation + ValkyrieConstants.ScenarioManifestPath))
        {
            File.Delete(saveLocation + ValkyrieConstants.ScenarioManifestPath);
        }
        File.WriteAllText(saveLocation + ValkyrieConstants.ScenarioManifestPath, localManifest.ToString());

        // update status quest
        if (remote_quests_data.ContainsKey(key))
        {
            remote_quests_data[key].downloaded = isAvailable;
            remote_quests_data[key].update_available = false;
        }
    }

    /// <summary>
    /// Comparer for comparing two keys, handling equality as beeing greater
    /// Use this Comparer e.g. with SortedLists or SortedDictionaries, that don't allow duplicate keys
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    private class DuplicateKeyComparer<TKey>
                    :
                 IComparer<TKey> where TKey : IComparable
    {
        #region IComparer<TKey> Members

        public int Compare(TKey x, TKey y)
        {
            int result = x.CompareTo(y);

            if (result == 0)
                return 1;   // Handle equality as beeing greater
            else
                return result;
        }

        #endregion
    }

    // Build sorted lists
    public static string GetSortableQuestName(QuestData.Quest quest, string questKey, string currentLang)
    {
        if (quest?.languages_name != null)
        {
            if (currentLang != null && quest.languages_name.TryGetValue(currentLang, out string currentLangName))
                return currentLangName;
            if (quest.defaultLanguage != null && quest.languages_name.TryGetValue(quest.defaultLanguage, out string defaultLangName))
                return defaultLangName;
            if (quest.languages_name.Count > 0)
                return quest.languages_name.Values.First();
        }
        return questKey;
    }

    public void SortQuests()
    {
        Game game = Game.Get();

        if(quests_sorted_by_author==null)
        { 
            quests_sorted_by_author = new SortedList<string, string>(new DuplicateKeyComparer<string>());
            quests_sorted_by_name = new SortedList<string, string>(new DuplicateKeyComparer<string>());
            quests_sorted_by_difficulty = new SortedList<float, string>(new DuplicateKeyComparer<float>());
            quests_sorted_by_duration = new SortedList<int, string>(new DuplicateKeyComparer<int>());

            quests_sorted_by_rating = new SortedList<float, string>(new DuplicateKeyComparer<float>());
            quests_sorted_by_date = new SortedList<System.DateTime, string>(new DuplicateKeyComparer<System.DateTime>());
            quests_sorted_by_avg_duration = new SortedList<float, string>(new DuplicateKeyComparer<float>());
            quests_sorted_by_win_ratio = new SortedList<float, string>(new DuplicateKeyComparer<float>());
        }
        else
        {
            quests_sorted_by_author.Clear();
            quests_sorted_by_name.Clear();
            quests_sorted_by_difficulty.Clear();
            quests_sorted_by_duration.Clear();

            quests_sorted_by_rating.Clear();
            quests_sorted_by_date.Clear();
            quests_sorted_by_avg_duration.Clear();
            quests_sorted_by_win_ratio.Clear();
        }

        if (quest_list_mode != QuestListMode.ONLINE || force_local_quest)
        {
            if(local_quests_data==null)
            {
                ValkyrieDebug.Log("INFO: No list of local quests available");
                return;
            }
            ValkyrieDebug.Log("INFO: Sorting through "+ local_quests_data.Count + " local quests");

            foreach (KeyValuePair<string, QuestData.Quest> quest_data in local_quests_data)
            {
                LocalizationRead.RemoveDictionary("qst");
                LocalizationRead.AddDictionary("qst", quest_data.Value.localizationDict);
                quests_sorted_by_author.Add(quest_data.Value.GetShortAuthor(), quest_data.Key);
                quests_sorted_by_name.Add(quest_data.Value.name.Translate(), quest_data.Key);
                quests_sorted_by_difficulty.Add(quest_data.Value.difficulty, quest_data.Key);
                quests_sorted_by_duration.Add(quest_data.Value.lengthMax, quest_data.Key);
            }
        }
        else
        {
            if (game.stats != null && game.stats.scenarios_stats != null) // we should wait for stats to be available
            {
                if (remote_quests_data == null)
                {
                    ValkyrieDebug.Log("INFO: No list of external quests available");
                    return;
                }

                ValkyrieDebug.Log("INFO: Sorting through stats data available for " + remote_quests_data.Count + " scenarios");

                foreach (KeyValuePair<string, QuestData.Quest> quest_data in remote_quests_data)
                {
                    if(!quest_data.Value.valid)
                    {
                        ValkyrieDebug.Log($"Skipping quest {quest_data.Key} because of it was marked as invalid.");
                        continue;
                    }

                    string pkg_name = quest_data.Key.ToLower() + ValkyrieConstants.ScenarioDownloadContainerExtension;
                    if (game.stats.scenarios_stats.ContainsKey(pkg_name))
                    {
                        quests_sorted_by_rating.Add(game.stats.scenarios_stats[pkg_name].scenario_avg_rating, quest_data.Key);
                        quests_sorted_by_avg_duration.Add(game.stats.scenarios_stats[pkg_name].scenario_avg_duration, quest_data.Key);
                        quests_sorted_by_win_ratio.Add(game.stats.scenarios_stats[pkg_name].scenario_avg_win_ratio, quest_data.Key);
                    }
                    else
                    {
                        quests_sorted_by_rating.Add(0.0f, quest_data.Key);
                        quests_sorted_by_avg_duration.Add(0.0f, quest_data.Key);
                        quests_sorted_by_win_ratio.Add(0.0f, quest_data.Key);
                    }

                    // Use player selected language, default language, first available name, or quest key
                    quests_sorted_by_name.Add(GetSortableQuestName(quest_data.Value, quest_data.Key, game.currentLang), quest_data.Key);
                    quests_sorted_by_difficulty.Add(quest_data.Value.difficulty, quest_data.Key);
                    quests_sorted_by_duration.Add(quest_data.Value.lengthMax, quest_data.Key);
                    quests_sorted_by_date.Add(quest_data.Value.latest_update, quest_data.Key);
                    quests_sorted_by_author.Add(quest_data.Value.GetShortAuthor(), quest_data.Key);
                }
            }
        }
    }

    public List<string> GetList(string sortOrder)
    {
        List<string> ret;

        switch(sortOrder)
        {
           case "author":
                ret = quests_sorted_by_author.Values.ToList();
                break;

            case "name":
                ret = quests_sorted_by_name.Values.ToList();
                break;

            case "difficulty":
                ret = quests_sorted_by_difficulty.Values.ToList();
                break;

            case "duration":
                ret = quests_sorted_by_duration.Values.ToList();
                break;

            case "rating":
                ret = quests_sorted_by_rating.Values.ToList();
                break;

            case "date":
                ret = quests_sorted_by_date.Values.ToList();
                break;

            case "average_win_ratio":
                ret = quests_sorted_by_win_ratio.Values.ToList();
                break;

            case "average_duration":
                ret = quests_sorted_by_avg_duration.Values.ToList();
                break;

            default:
                Debug.Log("Setting an unknown sort type, this should not happen");
                ret = quests_sorted_by_rating.Values.ToList();
                break;
        }

        return ret;
    }

    public QuestData.Quest GetQuestData(string key)
    {
        if (quest_list_mode == QuestListMode.ONLINE && !force_local_quest)
            return remote_quests_data[key];
        else
            return local_quests_data[key];
    }

    // --- Management of local quests, when offline ---
    public void LoadAllLocalQuests()
    {
        if (local_quests_data == null)
        {
            // Clean up temporary files
            UnloadLocalQuests();
            // extract and load local quest
            local_quests_data = QuestLoader.GetQuests();
            ApplyLocalManifestData(local_quests_data);
        }
    }

    public void LoadAllLocalQuestsAsync(System.Action callback)
    {
        if (local_quests_data != null)
        {
            callback?.Invoke();
            return;
        }

        UnloadLocalQuests();

        // Prepare context on main thread
        QuestData.QuestLoaderContext context = new QuestData.QuestLoaderContext();
        context.gameType = Game.Get().gameType.TypeName();
        context.maxHeroes = Game.Get().gameType.MaxHeroes();
        context.defaultHeroes = Game.Get().gameType.DefaultHeroes();
        context.currentLang = Game.Get().currentLang;
        context.isMoM = Game.Get().gameType is MoMGameType;
        context.questListMode = Game.Get().questsList.quest_list_mode;

        // Start async loading
        var task = QuestLoader.GetQuestsAsync(context);
        Game.Get().StartCoroutine(WaitForQuestsLoad(task, callback));
    }

    public System.Collections.IEnumerator WaitForQuestsLoad(System.Threading.Tasks.Task<Dictionary<string, QuestData.Quest>> task, System.Action callback)
    {
        while (!task.IsCompleted)
        {
            yield return null;
        }

        if (task.IsFaulted)
        {
            ValkyrieDebug.Log("Error loading quests: " + task.Exception);
            local_quests_data = new Dictionary<string, QuestData.Quest>();
        }
        else
        {
            local_quests_data = task.Result;
            ApplyLocalManifestData(local_quests_data);
        }
        callback?.Invoke();
    }

    public IEnumerator WaitForQuestsLoad()
    {
        bool done = false;
        LoadAllLocalQuestsAsync(() => done = true);
        while (!done)
        {
            yield return null;
        }
    }

    public void UnloadLocalQuests()
    {
        if (local_quests_data != null)
        {
            // Clean up temporary files
            ExtractManager.CleanTemp();
            local_quests_data = null;
        }
    }

    private void ApplyLocalManifestData(Dictionary<string, QuestData.Quest> quests)
    {
        string saveLocation = ContentData.DownloadPath();
        ManifestManager manager = new ManifestManager(saveLocation);
        IniData localManifest = manager.GetLocalQuestManifestIniData();
        if (localManifest == null) return;

        foreach (var kvp in quests)
        {
            string shortKey = Path.GetFileName(kvp.Key);
            if (shortKey.EndsWith(ValkyrieConstants.ScenarioDownloadContainerExtension))
            {
                shortKey = shortKey.Substring(0, shortKey.Length - ValkyrieConstants.ScenarioDownloadContainerExtension.Length);
            }
            if (string.IsNullOrEmpty(shortKey)) continue;

            if (localManifest.data.ContainsKey(shortKey))
            {
                var manifestEntry = localManifest.data[shortKey];
                if (manifestEntry.ContainsKey("url"))
                {
                    kvp.Value.package_url = manifestEntry["url"];
                }
            }
        }
    }
}
