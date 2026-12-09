using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Assets.Scripts.Content;
using Assets.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ValkyrieTools;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using TextAlignment = Assets.Scripts.Content.TextAlignment;
using System.Globalization;

// Class to manage all data for the current quest
public class Quest
{
    /// <summary>
    /// QuestData
    /// </summary>
    public QuestData qd;

    /// <summary>
    /// Current Quest Path
    /// </summary>
    public string questPath = "";

    /// <summary>
    /// Original Quest Path (required for quest within a quest)
    /// </summary>
    public string originalPath = "";

    /// <summary>
    /// components on the board (tiles, tokens, doors)
    /// </summary>
    public Dictionary<string, BoardComponent> boardItems;

    /// <summary>
    /// list of components on the board (tiles, tokens, doors) in the right order for savegames
    ///  we need to use an ordered list of board item, to preserve items stacking order, Dictionary do not preserve order
    /// </summary>
    public List<string> ordered_boardItems;

    /// <summary>
    /// vars for the quest 
    /// </summary>
    public VarManager vars;

    // A list of items that have been given to the investigators
    public HashSet<string> items;

    // Dictionary of shops and items
    public Dictionary<string, List<string>> shops;

    // The open shop
    public string activeShop = "";

    // Dictionary of picked items
    public Dictionary<string, string> itemSelect;

    // Dictionary item inspect events
    public Dictionary<string, string> itemInspect;

    // A dictionary of heros that have been selected in events
    public Dictionary<string, List<Hero>> heroSelection;

    // A dictionary of puzzle state
    public Dictionary<string, Puzzle> puzzle;

    // A count of successes from events
    public Dictionary<string, int> eventQuota;

    // Event manager handles the events
    public EventManager eManager;

    /// <summary>
    /// List of heros and their status
    /// </summary>
    public List<Hero> heroes;

    /// <summary>
    /// List of active monsters and their status
    /// </summary>
    public List<Monster> monsters;

    // Stack of saved game state for undo
    public Stack<string> undo;

    // Event Log
    public QuestLog log;

    // Event list
    public List<string> eventList;

    // Dictionary of picked monster types
    public Dictionary<string, string> monsterSelect;

    // Dictionary of picked tile sides
    public Dictionary<string, string> tileSelect;

    // game state variables
    public MoMPhase phase = MoMPhase.investigator;

    // This is true when the quest is finished
    public bool questHasEnded = false;

    // This is true once heros are selected and the quest is started
    public bool heroesSelected = false;

    // This is true once the first tile has been displayed
    public bool firstTileDisplayed = false;

    // This is true once the first autoSave has been done
    public bool firstAutoSaveDone = false;

    // This is true if the game is loaded from a savegame
    public bool fromSavegame = false;

    // Quest start time (or load time)
    public DateTime start_time;

    // Quest gameplay duration
    public int duration;

    // Default music will be played when you start the quest
    public bool defaultMusicOn;

    // A list of music if custom music has been selected - used for save games
    public List<string> music = new List<string>();

    // Reference back to the game object
    public Game game;

    /// <summary>
    /// Find and return audio or picture file for localization. Use only for scenarios.
    /// </summary>
    /// <param name="name">Path from root folder scenario to file and File Name</param>
    /// <param name="source">Path to root scenario folder</param>
    /// <returns>Find and return audio or picture file for localization, if it exists. Otherwise return default file</returns>
    /// <remarks> 
    /// param "name" should contain name and path from root folder scenario to file, as in *.ini. Real path ".../.../[ScenarioName]/.../FileName", "name" = ".../FileName".
    /// param "source" should contain path to scenario. ".../.../[ScenarioName]".
    /// </remarks>
    public static string FindLocalisedMultimediaFile(string name, string source)
    {
        return FindLocalisedMultimediaFile(name, source, Game.game.currentLang, Game.game.fallbackLang, Game.game.editMode);
    }

    /// <summary>
    /// Testable overload of FindLocalisedMultimediaFile with explicit parameters instead of reading Game state.
    /// </summary>
    public static string FindLocalisedMultimediaFile(string name, string source, string currentLang, string fallbackLang, bool editMode)
    {
        // First try language folder directly under the scenario root: source/<lang>/<path>
        string langPathRoot = Path.Combine(Path.Combine(source, currentLang), name);
        if (!editMode && File.Exists(langPathRoot))
        {
            return langPathRoot;
        }

        // If the file name contains subfolders (e.g. "image/map.png"), also support placing
        // the language folder inside that subfolder: source/<dir>/<lang>/<file>
        string dir = Path.GetDirectoryName(name);
        string file = Path.GetFileName(name);
        if (!editMode && !string.IsNullOrEmpty(dir))
        {
            string langPathInDir = Path.Combine(source, dir, currentLang, file);
            if (File.Exists(langPathInDir))
                return langPathInDir;
        }

        // Try fallback language using the same two patterns
        if (!editMode
            && !string.IsNullOrEmpty(fallbackLang)
            && fallbackLang != currentLang)
        {
            string fallbackPathRoot = Path.Combine(Path.Combine(source, fallbackLang), name);
            if (File.Exists(fallbackPathRoot))
            {
                return fallbackPathRoot;
            }

            if (!string.IsNullOrEmpty(dir))
            {
                string fallbackPathInDir = Path.Combine(source, dir, fallbackLang, file);
                if (File.Exists(fallbackPathInDir))
                    return fallbackPathInDir;
            }
        }

        return Path.Combine(source, name);
    }

    // Construct a new quest from quest data
    public Quest(QuestData.Quest q)
    {
        game = Game.Get();

        // This happens anyway but we need it to be here before the following code is executed
        game.CurrentQuest = this;

        // Static data from the quest file
        qd = new QuestData(q);
        questPath = Path.GetDirectoryName(qd.questPath);
        originalPath = Path.GetDirectoryName(qd.questPath);

        // Initialise data
        boardItems = new Dictionary<string, BoardComponent>();
        ordered_boardItems = new List<string>();
        vars = new VarManager();
        items = new HashSet<string>();
        shops = new Dictionary<string, List<string>>();
        itemSelect = new Dictionary<string, string>();
        itemInspect = new Dictionary<string, string>();
        monsters = new List<Monster>();
        heroSelection = new Dictionary<string, List<Hero>>();
        puzzle = new Dictionary<string, Puzzle>();
        eventQuota = new Dictionary<string, int>();
        undo = new Stack<string>();
        log = new QuestLog();
        eventList = new List<string>();
        monsterSelect = new Dictionary<string, string>();
        tileSelect = new Dictionary<string, string>();

        start_time = DateTime.UtcNow;
        duration = 0;
        defaultMusicOn = q.defaultMusicOn;

        GenerateItemSelection();
        TableMatManager.Apply(this);
        eManager = new EventManager();

        // Populate null hero list, these can then be selected as hero types
        heroes = new List<Hero>();
        for (int i = 1; i <= qd.quest.maxHero; i++)
        {
            heroes.Add(new Hero(null, i));
        }

        // Set quest vars for selected expansions
        foreach (string s in game.cd.GetLoadedPackIDs())
        {
            if (s.Length > 0)
            {
                vars.SetValue("#" + s, 1);
            }
        }

        // Depreciated support for quest formats < 6
        if (game.cd.GetLoadedPackIDs().Contains("MoM1ET") && game.cd.GetLoadedPackIDs().Contains("MoM1EI") &&
            game.cd.GetLoadedPackIDs().Contains("MoM1EM"))
        {
            vars.SetValue("#MoM1E", 1);
        }

        if (game.cd.GetLoadedPackIDs().Contains("CotWT") && game.cd.GetLoadedPackIDs().Contains("CotWI") &&
            game.cd.GetLoadedPackIDs().Contains("CotWM"))
        {
            vars.SetValue("#CotW", 1);
        }

        if (game.cd.GetLoadedPackIDs().Contains("FAT") && game.cd.GetLoadedPackIDs().Contains("FAI") &&
            game.cd.GetLoadedPackIDs().Contains("FAM"))
        {
            vars.SetValue("#FA", 1);
        }

        vars.SetValue("#round", 1);
        InitializeDefaultVars(vars);
        ApplyScenarioVariant(qd.quest, vars, eManager);

        DictionaryI18n questDict = null;
        LocalizationRead.dicts.TryGetValue("qst", out questDict);
        foreach (string w in QuestValidator.Validate(qd, game.gameType is MoMGameType, game.cd.GetAll<ItemData>(), questDict, game.cd.GetAll<TileSideData>()))
        {
            ValkyrieDebug.Log("Validation warning: " + w);
        }
    }

    /// <summary>Sets default quest variables that preserve legacy behavior unless overridden.</summary>
    public static void InitializeDefaultVars(VarManager varManager)
    {
        if (!varManager.vars.ContainsKey("$jungleMythos"))
        {
            varManager.vars["$jungleMythos"] = 1f;
        }
    }

    /// <summary>Resolves targettile / targettoken on an Event or Spawn into world coordinates.</summary>
    public static bool TryResolveDynamicLocation(
        QuestData.Event qEvent,
        Dictionary<string, BoardComponent> boardItems,
        Dictionary<string, QuestData.QuestComponent> allComponents,
        IEnumerable<KeyValuePair<string, TileSideData>> tileSides = null,
        System.Random rng = null)
    {
        if (qEvent == null || (string.IsNullOrEmpty(qEvent.targetTile) && string.IsNullOrEmpty(qEvent.targetToken)))
        {
            return false;
        }
        System.Random rand = rng ?? new System.Random();

        if (!string.IsNullOrEmpty(qEvent.targetToken))
        {
            string[] names = qEvent.targetToken.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            List<Vector2> candidates = new List<Vector2>();
            foreach (string n in names)
            {
                if (boardItems != null && boardItems.TryGetValue(n, out BoardComponent bc) && bc is Token tok)
                {
                    candidates.Add(tok.qToken.location);
                }
            }
            if (candidates.Count == 0 && allComponents != null)
            {
                foreach (string n in names)
                {
                    if (allComponents.TryGetValue(n, out QuestData.QuestComponent qc) && qc.locationSpecified)
                    {
                        candidates.Add(qc.location);
                    }
                }
            }
            if (candidates.Count == 0) return false;

            Vector2 chosen = candidates[rand.Next(candidates.Count)];
            qEvent.location = qEvent.hasRelativeOffset ? chosen + qEvent.relativeOffset : chosen;
            qEvent.locationSpecified = true;
            return true;
        }

        List<QuestData.Tile> tileCandidates = new List<QuestData.Tile>();
        if (qEvent.targetTile.Trim() == "*")
        {
            if (boardItems != null)
            {
                foreach (BoardComponent bc in boardItems.Values)
                {
                    if (bc is Tile activeTile) tileCandidates.Add(activeTile.qTile);
                }
            }
            if (tileCandidates.Count == 0 && allComponents != null)
            {
                foreach (QuestData.QuestComponent qc in allComponents.Values)
                {
                    if (qc is QuestData.Tile qt && qt.locationSpecified) tileCandidates.Add(qt);
                }
            }
        }
        else
        {
            string[] names = qEvent.targetTile.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            foreach (string n in names)
            {
                if (boardItems != null && boardItems.TryGetValue(n, out BoardComponent bc) && bc is Tile activeTile)
                {
                    tileCandidates.Add(activeTile.qTile);
                }
            }
            if (tileCandidates.Count == 0 && allComponents != null)
            {
                foreach (string n in names)
                {
                    if (allComponents.TryGetValue(n, out QuestData.QuestComponent qc) && qc is QuestData.Tile qt)
                    {
                        tileCandidates.Add(qt);
                    }
                }
            }
        }
        if (tileCandidates.Count == 0) return false;

        QuestData.Tile selectedTile = tileCandidates[rand.Next(tileCandidates.Count)];
        if (qEvent.hasRelativeOffset)
        {
            qEvent.location = selectedTile.location + qEvent.relativeOffset;
        }
        else
        {
            Vector2 centerOffset = new Vector2(3.5f, -3.5f);
            if (tileSides != null)
            {
                foreach (KeyValuePair<string, TileSideData> kv in tileSides)
                {
                    if (kv.Key == selectedTile.tileSideName)
                    {
                        centerOffset = kv.Value.ContainsTrait("small")
                            ? new Vector2(1.75f, -1.75f)
                            : new Vector2(3.5f, -3.5f);
                        break;
                    }
                }
            }
            qEvent.location = selectedTile.location + centerOffset;
        }
        qEvent.locationSpecified = true;
        return true;
    }

    /// <summary>Selects a scenario variant from quest.variants, sets $variant/$variant_&lt;name&gt;, and queues any matching Event.</summary>
    public static string ApplyScenarioVariant(QuestData.Quest quest, VarManager varManager, EventManager eventManager = null, System.Random rng = null)
    {
        if (quest == null || quest.variants == null || quest.variants.Length == 0 || varManager == null)
        {
            return string.Empty;
        }

        int index = -1;
        if (varManager.vars.TryGetValue("$variant", out float preset))
        {
            int pIdx = Mathf.RoundToInt(preset) - 1;
            if (pIdx >= 0 && pIdx < quest.variants.Length) index = pIdx;
        }
        if (index < 0)
        {
            System.Random rand = rng ?? new System.Random();
            index = rand.Next(quest.variants.Length);
        }

        string chosen = quest.variants[index];
        varManager.vars["$variant"] = index + 1;
        varManager.vars["$variant_" + chosen] = 1f;
        if (eventManager != null && eventManager.events != null && eventManager.events.ContainsKey(chosen))
        {
            eventManager.QueueEvent(chosen);
        }
        return chosen;
    }

    /// <summary>Returns true if data contains any trait listed in excludedTraits.</summary>
    public static bool HasExcludedTrait(GenericData data, string[] excludedTraits)
    {
        if (data == null || excludedTraits == null || excludedTraits.Length == 0) return false;
        foreach (string t in excludedTraits)
        {
            if (data.ContainsTrait(t)) return true;
        }
        return false;
    }

    public void GenerateItemSelection()
    {
        // Clear shops
        shops = new Dictionary<string, List<string>>();

        // Clear item matches
        itemSelect = new Dictionary<string, string>();

        // Determine fame level
        int fame = 1;
        if (vars.GetValue("$%fame") >= vars.GetValue("$%famenoteworthy")) fame = 2;
        if (vars.GetValue("$%fame") >= vars.GetValue("$%fameimpressive")) fame = 3;
        if (vars.GetValue("$%fame") >= vars.GetValue("$%famecelebrated")) fame = 4;
        if (vars.GetValue("$%fame") >= vars.GetValue("$%fameheroic")) fame = 5;
        if (vars.GetValue("$%fame") >= vars.GetValue("$%famelegendary")) fame = 6;

        // Determine monster types
        bool progress = false;
        bool force = false;
        bool done = false;
        while (!done)
        {
            progress = false;
            foreach (KeyValuePair<string, QuestData.QuestComponent> kv in qd.components)
            {
                QuestData.QItem qItem = kv.Value as QuestData.QItem;
                if (qItem != null)
                {
                    progress |= AttemptItemMatch(qItem, fame, force);
                    if (progress && force) force = false;
                }
            }

            if (!progress && !force)
            {
                force = true;
            }
            else if (!progress && force)
            {
                done = true;
            }
        }

        vars.SetValue("$restock", 0);
    }


    public bool AttemptItemMatch(QuestData.QItem qItem, int fame, bool force = true)
    {
        if (itemSelect.ContainsKey(qItem.sectionName))
        {
            return false;
        }

        if ((qItem.traitpool.Length + qItem.traits.Length) == 0)
        {
            foreach (string t in qItem.itemName)
            {
                if (itemSelect.ContainsKey(t))
                {
                    itemSelect.Add(qItem.sectionName, itemSelect[t]);
                    return true;
                }

                if (t.IndexOf("QItem") == 0)
                {
                    return false;
                }
                // Item type might exist in content packs
                else if (game.cd.ContainsKey<ItemData>(t))
                {
                    itemSelect.Add(qItem.sectionName, t);
                    return true;
                }
            }
        }
        else
        {
            // List of exclusions
            List<string> exclude = new List<string>();
            foreach (string t in qItem.itemName)
            {
                if (itemSelect.ContainsKey(t))
                {
                    exclude.Add(itemSelect[t]);
                }
                else if (t.IndexOf("QItem") == 0 && !force)
                {
                    return false;
                }
                else
                {
                    exclude.Add(t);
                }
            }

            // add user inventory in exclude list
            exclude.AddRange(items);

            // we don't want duplicate in the shop
            exclude.AddRange(itemSelect.Values.ToList());

            IEnumerable<KeyValuePair<string, ItemData>> allItems = game.cd.GetAll<ItemData>();
            List<string> list = FindMatchingItemKeys(qItem, allItems, exclude, fame, true);

            if (list.Count == 0)
            {
                game.CurrentQuest.log.Add(new LogEntry("Warning: Unable to find an item for QItem: " + qItem.sectionName,
                    true));
                // Fall back to matching any single requested trait so {c:QItem} does not render raw IDs
                list = FindMatchingItemKeys(qItem, allItems, exclude, fame, false);
                if (list.Count == 0)
                {
                    list = FindMatchingItemKeys(qItem, allItems, new List<string>(), fame, false);
                }
                if (list.Count == 0)
                {
                    return false;
                }
            }

            // Pick item at random from candidates
            itemSelect.Add(qItem.sectionName, list[Random.Range(0, list.Count)]);
            return true;
        }

        return false;
    }

    /// <summary>Returns the count of items matching the QItem's traits and traitpool.</summary>
    public static int CountMatchingItems(QuestData.QItem qItem, IEnumerable<KeyValuePair<string, ItemData>> allItems)
    {
        return FindMatchingItemKeys(qItem, allItems, new List<string>(), 0, true).Count;
    }

    /// <summary>Finds item keys matching the QItem's traits/traitpool (strict or single-trait fallback).</summary>
    public static List<string> FindMatchingItemKeys(
        QuestData.QItem qItem,
        IEnumerable<KeyValuePair<string, ItemData>> allItems,
        ICollection<string> exclude,
        int fame,
        bool requireAllTraits)
    {
        List<string> list = new List<string>();
        foreach (KeyValuePair<string, ItemData> kv in allItems)
        {
            if (exclude.Contains(kv.Key) || HasExcludedTrait(kv.Value, qItem.traitExclude)) continue;

            if (fame > 0 && kv.Value.minFame > 0)
            {
                if (kv.Value.minFame > fame || kv.Value.maxFame < fame) continue;
            }

            if (requireAllTraits)
            {
                bool missingTrait = false;
                foreach (string t in qItem.traits)
                {
                    if (!kv.Value.ContainsTrait(t))
                    {
                        missingTrait = true;
                        break;
                    }
                }
                if (missingTrait) continue;

                bool oneFound = (qItem.traitpool.Length == 0);
                foreach (string t in qItem.traitpool)
                {
                    if (kv.Value.ContainsTrait(t))
                    {
                        oneFound = true;
                        break;
                    }
                }
                if (oneFound)
                {
                    list.Add(kv.Key);
                }
            }
            else
            {
                bool anyMatch = false;
                foreach (string t in qItem.traits)
                {
                    if (kv.Value.ContainsTrait(t)) { anyMatch = true; break; }
                }
                if (!anyMatch)
                {
                    foreach (string t in qItem.traitpool)
                    {
                        if (kv.Value.ContainsTrait(t)) { anyMatch = true; break; }
                    }
                }
                if (anyMatch)
                {
                    list.Add(kv.Key);
                }
            }
        }
        return list;
    }

    public bool RuntimeMonsterSelection(string spawn_name)
    {
        // Determine monster types
        if (qd.components.ContainsKey(spawn_name))
        {
            QuestData.Spawn qs = qd.components[spawn_name] as QuestData.Spawn;
            return AttemptMonsterMatch(qs);
        }
        else
        {
            return false;
        }
    }

    public bool AttemptMonsterMatch(QuestData.Spawn spawn, bool force = true)
    {
        if (monsterSelect.ContainsKey(spawn.sectionName))
        {
            return true;
        }

        if ((spawn.mTraitsPool.Length + spawn.mTraitsRequired.Length) == 0)
        {
            foreach (string t in spawn.mTypes)
            {
                if (monsterSelect.ContainsKey(t))
                {
                    monsterSelect.Add(spawn.sectionName, monsterSelect[t]);
                    return true;
                }

                if (t.IndexOf("Spawn") == 0)
                {
                    return false;
                }

                string monster = t;
                if (monster.IndexOf("Monster") != 0 && monster.IndexOf("CustomMonster") != 0)
                {
                    monster = "Monster" + monster;
                }

                // Monster type might be a unique for this quest
                if (game.CurrentQuest.qd.components.ContainsKey(monster))
                {
                    monsterSelect.Add(spawn.sectionName, monster);
                    return true;
                }
                // Monster type might exist in content packs, 'Monster' is optional
                else if (game.cd.ContainsKey<MonsterData>(monster))
                {
                    monsterSelect.Add(spawn.sectionName, monster);
                    return true;
                }
            }
        }
        else
        {
            // List of exclusions
            List<string> exclude = new List<string>();
            foreach (string t in spawn.mTypes)
            {
                if (monsterSelect.ContainsKey(t))
                {
                    exclude.Add(monsterSelect[t]);
                }
                else if (t.IndexOf("Spawn") == 0 && !force)
                {
                    return false;
                }
                else
                {
                    exclude.Add(t);
                }
            }

            if (game.gameType.TypeName() == "D2E")
            {
                // monster already selected
                foreach (KeyValuePair<string, string> entry in monsterSelect)
                {
                    if (!exclude.Contains(entry.Value))
                    {
                        exclude.Add(entry.Value);
                    }
                }

                // monster already present in the board
                foreach (Monster entry in monsters)
                {
                    if (!exclude.Contains(entry.monsterData.sectionName))
                    {
                        exclude.Add(entry.monsterData.sectionName);
                    }
                }
            }

            // Start a list of matches
            List<string> list = new List<string>();
            foreach (KeyValuePair<string, MonsterData> kv in game.cd.GetAll<MonsterData>())
            {
                if (HasExcludedTrait(kv.Value, spawn.mTraitsExclude)) continue;
                bool allFound = true;
                foreach (string t in spawn.mTraitsRequired)
                {
                    // Does the monster have this trait?
                    if (!kv.Value.ContainsTrait(t))
                    {
                        // Trait missing, exclude monster
                        allFound = false;
                    }
                }

                // Must have one of these traits
                bool oneFound = (spawn.mTraitsPool.Length == 0);
                foreach (string t in spawn.mTraitsPool)
                {
                    // Does the monster have this trait?
                    if (kv.Value.ContainsTrait(t))
                    {
                        oneFound = true;
                    }
                }

                bool excludeBool = false;
                foreach (string t in exclude)
                {
                    if (t.Equals(kv.Key)) excludeBool = true;
                }

                // Monster has all traits
                if (allFound && oneFound && !excludeBool)
                {
                    list.Add(kv.Key);
                }
            }

            foreach (KeyValuePair<string, QuestData.QuestComponent> kv in game.CurrentQuest.qd.components)
            {
                QuestData.CustomMonster cm = kv.Value as QuestData.CustomMonster;
                if (cm == null) continue;

                string[] traits = cm.traits;
                // Check for content data monster defined as base
                if (game.cd.TryGet(cm.baseMonster, out MonsterData baseMonster))
                {
                    if (traits.Length == 0)
                    {
                        traits = baseMonster.traits;
                    }
                }

                bool allFound = true;
                foreach (string t in spawn.mTraitsRequired)
                {
                    // Does the monster have this trait?
                    if (!InArray(traits, t))
                    {
                        // Trait missing, exclude monster
                        allFound = false;
                    }
                }

                // Must have one of these traits
                bool oneFound = (spawn.mTraitsPool.Length == 0);
                foreach (string t in spawn.mTraitsPool)
                {
                    // Does the monster have this trait?
                    if (InArray(traits, t))
                    {
                        oneFound = true;
                    }
                }

                bool excludeBool = false;
                foreach (string t in exclude)
                {
                    if (t.Equals(kv.Key)) excludeBool = true;
                }

                // Monster has all traits
                if (allFound && oneFound && !excludeBool)
                {
                    list.Add(kv.Key);
                }
            }

            if (list.Count == 0)
            {
                ValkyrieDebug.Log("Error: Unable to find monster of traits specified in event: " + spawn.sectionName);
                game.CurrentQuest.log.Add(new LogEntry(
                    "Error: Unable to find monster of traits specified in spawn event: " + spawn.sectionName, true));
                return false;
            }

            // Pick monster at random from candidates
            monsterSelect.Add(spawn.sectionName, list[Random.Range(0, list.Count)]);
            return true;
        }

        return false;
    }

    public static bool InArray(string[] array, string item)
    {
        foreach (string s in array)
        {
            if (s.Equals(item)) return true;
        }

        return false;
    }

    // Construct a quest from save data string
    // Used for undo
    public Quest(string save)
    {
        LoadQuest(IniRead.ReadFromString(save));
    }

    // Construct a quest from save iniData
    public Quest(IniData saveData)
    {
        LoadQuest(saveData);
    }

    public void ChangeQuest(string path)
    {
        Game game = Game.Get();

        // Clean up everything marked as 'board'
        foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.BOARD))
        {
            // do not destroy Quest UI panel in case we are using it again :
            // findGameObject would find it as "Actual object destruction is always delayed until after the current Update loop" (see issue #820)
            if (go.name != "QuestUICanvas")
                Object.Destroy(go);
        }

        game.tokenBoard.tc.Clear();

        phase = MoMPhase.investigator;
        game.cc.gameObject.transform.position = new Vector3(0, 0, -8);

        game.cc.minLimit = false;
        game.cc.maxLimit = false;

        // Set static quest data
        if (path.StartsWith("\\") || path.StartsWith("/"))
        {
            path = path.Substring(1, path.Length - 1);
        }

        string questToTransition = game.CurrentQuest.originalPath + Path.DirectorySeparatorChar + path;
        if (game.CurrentQuest.fromSavegame)
        {
            questToTransition = ContentData.ValkyrieLoadQuestPath + Path.DirectorySeparatorChar + path;
        }

        qd = new QuestData(questToTransition);
        // set questPath but do not set original path, as we are loading from within a quest here.
        questPath = Path.GetDirectoryName(qd.questPath);

        vars.TrimQuest();

        undo = new Stack<string>();

        // Initialise data
        boardItems = new Dictionary<string, BoardComponent>();
        ordered_boardItems = new List<string>();
        monsters = new List<Monster>();
        heroSelection = new Dictionary<string, List<Hero>>();
        puzzle = new Dictionary<string, Puzzle>();
        eventQuota = new Dictionary<string, int>();
        undo = new Stack<string>();
        monsterSelect = new Dictionary<string, string>();
        tileSelect = new Dictionary<string, string>();
        itemSelect = new Dictionary<string, string>();
        itemInspect = new Dictionary<string, string>();
        shops = new Dictionary<string, List<string>>();
        activeShop = "";

        GenerateItemSelection();
        TableMatManager.Apply(this);
        eManager = new EventManager();

        // Set quest vars for selected expansions
        foreach (string s in game.cd.GetLoadedPackIDs())
        {
            if (s.Length > 0)
            {
                vars.SetValue("#" + s, 1);
            }
        }

        vars.SetValue("#round", 1);

        // Set quest flag based on hero count
        int heroCount = 0;
        foreach (Hero h in heroes)
        {
            h.activated = false;
            h.defeated = false;
            h.selected = false;
            if (h.heroData != null)
            {
                heroCount++;
                // Create variable to value 1 for each selected Hero and Class
                game.CurrentQuest.vars.SetValue("#" + h.heroData.sectionName, 1);
                if (!string.IsNullOrEmpty(h.className))
                {
                    game.CurrentQuest.vars.SetValue("#" + h.className, 1);
                }
            }
        }

        game.CurrentQuest.vars.SetValue("#heroes", heroCount);

        List<string> music = new List<string>();
        foreach (AudioData ad in game.cd.Values<AudioData>())
        {
            if (ad.ContainsTrait("quest")) music.Add(ad.file);
        }

        game.audioControl.PlayDefaultQuestMusic(music);

        // Update the screen
        game.monsterCanvas.UpdateList();
        game.heroCanvas.UpdateStatus();

        // when starting a new quest, reset round countroller
        game.roundControl.Reset();

        // Start round events
        eManager.EventTriggerType("StartRound", false);
        // Start the quest (top of stack)
        eManager.EventTriggerType("EventStart", false);
        eManager.TriggerEvent();
        SaveManager.Save(0);
    }

    // Read save data
    public void LoadQuest(IniData saveData)
    {
        game = Game.Get();
        
        fromSavegame = true;

        // Set static quest data
        qd = new QuestData(saveData.Get("Quest", "path"));

        // This happens anyway but we need it to be here before the following code is executed (also needed for loading saves)
        game.CurrentQuest = this;
        
        // Get state
        bool.TryParse(saveData.Get("Quest", "heroesSelected"), out heroesSelected);
        bool horror;
        bool.TryParse(saveData.Get("Quest", "horror"), out horror);
        if (horror)
        {
            phase = MoMPhase.horror;
        }

        // Set camera
        float camx, camy, camz;
        float.TryParse(saveData.Get("Quest", "camx"), out camx);
        float.TryParse(saveData.Get("Quest", "camy"), out camy);
        float.TryParse(saveData.Get("Quest", "camz"), out camz);
        game.cc.gameObject.transform.position = new Vector3(camx, camy, camz);

        game.cc.minLimit = false;
        if (saveData.Get("Quest", "camxmin").Length > 0)
        {
            game.cc.minLimit = true;
            int.TryParse(saveData.Get("Quest", "camxmin"), out game.cc.minPanX);
            int.TryParse(saveData.Get("Quest", "camymin"), out game.cc.minPanY);
        }

        game.cc.maxLimit = false;
        if (saveData.Get("Quest", "camxmax").Length > 0)
        {
            game.cc.maxLimit = true;
            int.TryParse(saveData.Get("Quest", "camxmax"), out game.cc.maxPanX);
            int.TryParse(saveData.Get("Quest", "camymax"), out game.cc.maxPanY);
        }

        shops = new Dictionary<string, List<string>>();
        if (saveData.Get("Shops") != null)
        {
            foreach (KeyValuePair<string, string> kv in saveData.Get("Shops"))
            {
                List<string> shopList = new List<string>();
                foreach (string s in kv.Value.Split(" ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries))
                {
                    shopList.Add(s);
                }

                shops.Add(kv.Key, shopList);
            }
        }

        activeShop = "";
        if (saveData.Get("ActiveShop") != null)
        {
            foreach (KeyValuePair<string, string> kv in saveData.Get("ActiveShop"))
            {
                activeShop = kv.Key;
            }
        }

        // Restore event log
        log = new QuestLog();
        foreach (KeyValuePair<string, string> kv in saveData.Get("Log"))
        {
            log.Add(new LogEntry(kv.Key, kv.Value));
        }

        // Restore event list (do nothing if empty: '??' is here to avoid null exception)
        eventList = new List<string>();
        foreach (KeyValuePair<string, string> kv in saveData.Get("EventList") ??
                                                    Enumerable.Empty<KeyValuePair<string, string>>())
        {
            eventList.Add(kv.Value);
        }

        // Set start time to now
        start_time = DateTime.UtcNow;
        // get previous duration, if not present, we are using an old savegame so do not use the duration
        if (!int.TryParse(saveData.Get("Quest", "duration"), out duration))
        {
            duration = -1;
        }

        Dictionary<string, string> saveVars = saveData.Get("Vars");
        vars = new VarManager(saveVars);
        InitializeDefaultVars(vars);

        itemSelect = saveData.Get("SelectItem");
        if (itemSelect == null)
        {
            // Support old saves
            itemSelect = new Dictionary<string, string>();
            GenerateItemSelection();
        }

        itemInspect = saveData.Get("ItemInspect");
        if (itemInspect == null)
        {
            itemInspect = new Dictionary<string, string>();
        }

        // Set items
        items = new HashSet<string>();
        Dictionary<string, string> saveItems = saveData.Get("Items");
        foreach (KeyValuePair<string, string> kv in saveItems)
        {
            items.Add(kv.Key);
        }

        originalPath = saveData.Get("Quest", "originalpath");
        questPath = saveData.Get("Quest", "path");

        monsterSelect = saveData.Get("SelectMonster");
        if (monsterSelect == null)
        {
            // Support old saves
            monsterSelect = new Dictionary<string, string>();
        }

        tileSelect = saveData.Get("SelectTile");
        if (tileSelect == null)
        {
            tileSelect = new Dictionary<string, string>();
        }

        // Clear all tokens
        game.tokenBoard.Clear();
        // Clean up everything marked as 'board'
        foreach (GameObject go in GameObject.FindGameObjectsWithTag(Game.BOARD))
            Object.Destroy(go);

        // Repopulate items on the baord
        boardItems = new Dictionary<string, BoardComponent>();
        ordered_boardItems = new List<string>();
        Dictionary<string, string> saveBoard = saveData.Get("Board");
        foreach (KeyValuePair<string, string> kv in saveBoard)
        {
            string boardItem = kv.Key;
            if (boardItem[0] == '\\')
            {
                boardItem = boardItem.Substring(1);
            }

            if (!qd.components.ContainsKey(boardItem))
            {
                ValkyrieDebug.Log("Missing component:" + boardItem + "Probably corrupted save");
            }

            if (boardItem.IndexOf("Door") == 0)
            {
                boardItems.Add(boardItem, new Door(qd.components[boardItem] as QuestData.Door, game));
                ordered_boardItems.Add(boardItem);
            }

            if (boardItem.IndexOf("Token") == 0)
            {
                boardItems.Add(boardItem, new Token(qd.components[boardItem] as QuestData.Token, game));
                ordered_boardItems.Add(boardItem);
            }

            if (boardItem.IndexOf("Tile") == 0)
            {
                boardItems.Add(boardItem, new Tile(qd.components[boardItem] as QuestData.Tile, game));
                ordered_boardItems.Add(boardItem);
            }

            if (boardItem.IndexOf("UI") == 0)
            {
                boardItems.Add(boardItem, new UI(qd.components[boardItem] as QuestData.UI, game));
                ordered_boardItems.Add(boardItem);
            }

            if (boardItem.IndexOf("#shop") == 0)
            {
                boardItems.Add(boardItem, new ShopInterface(new List<string>(), Game.Get(), activeShop));
                ordered_boardItems.Add(boardItem);
            }
        }

        // Clean undo stack (we don't save undo stack)
        // When performing undo this is replaced later
        undo = new Stack<string>();

        // Fetch hero state
        heroes = new List<Hero>();
        monsters = new List<Monster>();
        int heroCount = 0;
        foreach (KeyValuePair<string, Dictionary<string, string>> kv in saveData.data)
        {
            // Only real heroes contains key "type" in loaded dictionary
            if (kv.Key.IndexOf("Hero") == 0 && kv.Key.IndexOf("HeroSelection") != 0 && kv.Value.ContainsKey("type"))
            {
                heroCount++;
                heroes.Add(new Hero(kv.Value));
            }
        }

        game.CurrentQuest.vars.SetValue("#heroes", heroCount);

        // Monsters must be after heros because some activations refer to heros
        foreach (KeyValuePair<string, Dictionary<string, string>> kv in saveData.data)
        {
            if (kv.Key.IndexOf("Monster") == 0)
            {
                monsters.Add(new Monster(kv.Value));
            }
        }

        // Restore hero selections
        heroSelection = new Dictionary<string, List<Hero>>();
        Dictionary<string, string> saveSelection = saveData.Get("HeroSelection");
        foreach (KeyValuePair<string, string> kv in saveSelection)
        {
            // List of selected heroes
            string[] selectHeroes = kv.Value.Split(" ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            List<Hero> heroList = new List<Hero>();

            foreach (string s in selectHeroes)
            {
                foreach (Hero h in heroes)
                {
                    // Match hero id
                    int id;
                    int.TryParse(s, out id);
                    if (id == h.id)
                    {
                        heroList.Add(h);
                    }
                }
            }

            // Add this selection
            heroSelection.Add(kv.Key, heroList);
        }

        puzzle = new Dictionary<string, Puzzle>();
        foreach (KeyValuePair<string, Dictionary<string, string>> kv in saveData.data)
        {
            if (kv.Key.IndexOf("PuzzleSlide") == 0)
            {
                puzzle.Add(kv.Key.Substring("PuzzleSlide".Length, kv.Key.Length - "PuzzleSlide".Length),
                    new PuzzleSlide(kv.Value));
            }

            if (kv.Key.IndexOf("PuzzleCode") == 0)
            {
                puzzle.Add(kv.Key.Substring("PuzzleCode".Length, kv.Key.Length - "PuzzleCode".Length),
                    new PuzzleCode(kv.Value));
            }

            if (kv.Key.IndexOf("PuzzleImage") == 0)
            {
                puzzle.Add(kv.Key.Substring("PuzzleImage".Length, kv.Key.Length - "PuzzleImage".Length),
                    new PuzzleImage(kv.Value));
            }

            if (kv.Key.IndexOf("PuzzleTower") == 0)
            {
                puzzle.Add(kv.Key.Substring("PuzzleTower".Length, kv.Key.Length - "PuzzleTower".Length),
                    new PuzzleTower(kv.Value));
            }
            if (kv.Key.IndexOf("PuzzlePipe") == 0)
            {
                puzzle.Add(kv.Key.Substring("PuzzlePipe".Length), new PuzzlePipe(kv.Value));
            }
            if (kv.Key.IndexOf("PuzzleRotate") == 0)
            {
                puzzle.Add(kv.Key.Substring("PuzzleRotate".Length), new PuzzleRotate(kv.Value));
            }
            if (kv.Key.IndexOf("PuzzleLock") == 0)
            {
                puzzle.Add(kv.Key.Substring("PuzzleLock".Length), new PuzzleLock(kv.Value));
            }
        }

        // Restore event quotas
        eventQuota = new Dictionary<string, int>();
        foreach (KeyValuePair<string, string> kv in saveData.Get("EventQuota"))
        {
            int value;
            int.TryParse(kv.Value, out value);
            eventQuota.Add(kv.Key, value);
        }

        eManager = new EventManager(saveData.Get("EventManager"));

        // Update the screen
        game.stageUI = new NextStageButton();
        game.monsterCanvas.UpdateList();
        game.heroCanvas.UpdateStatus();

        var loadedDefaultOn = Boolean.TryParse(saveData.Get("Quest", "defaultmusicon"), out bool defaultOn);
        defaultMusicOn = !loadedDefaultOn || defaultOn;
        // Start quest music
        game.PlayDefaultQuestMusic();
        List<string> music = new List<string>();
        if (saveData.Get("Music") != null)
        {
            music = new List<string>(saveData.Get("Music").Values);
            List<string> toPlay = new List<string>();
            foreach (string s in music)
            {
                if (game.cd.TryGet(s, out AudioData musicData))
                {
                    toPlay.Add(musicData.file);
                }
                else
                {
                    toPlay.Add(FindLocalisedMultimediaFile(s, Path.GetDirectoryName(qd.questPath)));
                }
            }

            game.audioControl.PlayMusic(toPlay);
        }
    }

    // Save to the undo stack
    // This is called on user actions (such as defeated monsters, heros activated)
    public void Save()
    {
        undo.Push(ToString(false));
    }

    // Load from the undo stack
    public void Undo()
    {
        // Nothing to undo
        if (undo.Count == 0) return;
        // Load the old state.  This will also set game.CurrentQuest
        var currentLog = this.log;
        currentLog.Add(new LogEntry("Notice: Undo", true));     
        Quest oldQuest = new Quest(undo.Pop());
        // Transfer the undo stack to the loaded state
        oldQuest.undo = undo;
        oldQuest.log = currentLog;
    }

    // This function adjusts morale.  We don't write directly so that NoMorale can be triggered
    // Delay is used if we can't raise the nomorale event at this point (need to recall this later)
    public void AdjustMorale(int m, bool delay = false)
    {
        Game game = Game.Get();

        float morale = vars.GetValue("$%morale") + m;
        vars.SetValue("$%morale", morale);

        // Test for no morale ending
        if (morale < 0)
        {
            morale = 0;
            game.moraleDisplay.Update();
            // Hold loss during activation
            if (delay)
            {
                morale = -1;
                return;
            }

            eManager.EventTriggerType("NoMorale");
        }

        game.moraleDisplay.Update();
    }

    // Function to return a hero at random
    public Hero GetRandomHero()
    {
        // We have to create a list with the null heroes trimmed
        List<Hero> hList = new List<Hero>();
        foreach (Hero h in heroes)
        {
            if (h.heroData != null)
            {
                hList.Add(h);
            }
        }

        return hList[Random.Range(0, hList.Count)];
    }

    public int GetHeroCount()
    {
        int count = 0;
        foreach (Hero h in heroes)
        {
            if (h.heroData != null)
            {
                count++;
            }
        }

        return count;
    }

    // Add a list of components (token, tile, etc)
    public void Add(string[] names, bool shop = false)
    {
        foreach (string s in names)
        {
            Add(s, shop);
        }
    }

    // Add a component to the board
    public void Add(string name, bool shop = false)
    {
        // Check that the component is valid
        if (!game.CurrentQuest.qd.components.ContainsKey(name))
        {
            ValkyrieDebug.Log("Error: Unable to create missing quest component: " + name);
            Application.Quit();
        }

        // Add to active list
        QuestData.QuestComponent qc = game.CurrentQuest.qd.components[name];

        if (boardItems.ContainsKey(name)) return;

        // Add to board
        if (qc is QuestData.Tile)
        {
            boardItems.Add(name, new Tile((QuestData.Tile) qc, game));
            ordered_boardItems.Add(name);
        }

        if (qc is QuestData.Door)
        {
            boardItems.Add(name, new Door((QuestData.Door) qc, game));
            ordered_boardItems.Add(name);
        }

        if (qc is QuestData.Token)
        {
            boardItems.Add(name, new Token((QuestData.Token) qc, game));
            ordered_boardItems.Add(name);
        }

        if (qc is QuestData.UI)
        {
            boardItems.Add(name, new UI((QuestData.UI) qc, game));
            ordered_boardItems.Add(name);
        }

        if (qc is QuestData.QItem && !shop)
        {
            if (itemSelect.ContainsKey(name))
            {
                items.Add(itemSelect[name]);
                if (((QuestData.QItem) qc).inspect.Length > 0)
                {
                    if (game.CurrentQuest.itemInspect.ContainsKey(itemSelect[name]))
                    {
                        game.CurrentQuest.itemInspect.Remove(itemSelect[name]);
                    }

                    game.CurrentQuest.itemInspect.Add(itemSelect[name], ((QuestData.QItem) qc).inspect);
                }
            }
        }
    }

    // Remove a list of active components
    public void Remove(string[] names)
    {
        foreach (string s in names)
        {
            Remove(s);
        }
    }

    // Remove an activate component
    public void Remove(string name)
    {
        if (boardItems.ContainsKey(name))
        {
            boardItems[name].Remove();
            boardItems.Remove(name);
            ordered_boardItems.Remove(name);
        }

        if (monsterSelect.ContainsKey(name))
        {
            List<Monster> toRemove = new List<Monster>();
            foreach (Monster m in monsters)
            {
                if (m.monsterData.sectionName.Equals(monsterSelect[name]))
                {
                    toRemove.Add(m);
                }
            }

            foreach (Monster m in toRemove)
            {
                monsters.Remove(m);
                game.monsterCanvas.UpdateList();
                game.CurrentQuest.vars.SetValue("#monsters", game.CurrentQuest.monsters.Count);
            }
        }

        if (itemSelect.ContainsKey(name) && items.Contains(itemSelect[name]))
        {
            items.Remove(itemSelect[name]);
            if (itemInspect.ContainsKey(itemSelect[name]))
            {
                itemInspect.Remove(itemSelect[name]);
            }
        }

        if (name.Equals("#monsters"))
        {
            monsters.Clear();
            if (game != null && game.monsterCanvas != null)
            {
                game.monsterCanvas.UpdateList();
            }
            if (vars != null)
            {
                vars.SetValue("#monsters", 0);
            }
        }

        if (name.Equals("#boardcomponents"))
        {
            foreach (BoardComponent bc in boardItems.Values)
            {
                bc.Remove();
            }

            boardItems.Clear();
            ordered_boardItems.Clear();
        }

        if (name.Equals("#uicomponents"))
        {
            List<string> toRemove = new List<string>();
            foreach (KeyValuePair<string, BoardComponent> kv in boardItems)
            {
                if (kv.Value is UI)
                {
                    kv.Value.Remove();
                    toRemove.Add(kv.Key);
                }
            }

            foreach (string s in toRemove)
            {
                boardItems.Remove(s);
                ordered_boardItems.Remove(s);
            }
        }

        if (name.Equals("#doors"))
        {
            List<string> toRemove = new List<string>();
            foreach (KeyValuePair<string, BoardComponent> kv in boardItems)
            {
                if (kv.Value is Door)
                {
                    kv.Value.Remove();
                    toRemove.Add(kv.Key);
                }
            }

            foreach (string s in toRemove)
            {
                boardItems.Remove(s);
                ordered_boardItems.Remove(s);
            }
        }

        if (name.Equals("#tiles"))
        {
            List<string> toRemove = new List<string>();
            foreach (KeyValuePair<string, BoardComponent> kv in boardItems)
            {
                if (kv.Value is Tile)
                {
                    kv.Value.Remove();
                    toRemove.Add(kv.Key);
                }
            }

            foreach (string s in toRemove)
            {
                boardItems.Remove(s);
                ordered_boardItems.Remove(s);
            }
        }

        if (name.Equals("#qitems"))
        {
            List<string> toRemove = new List<string>();
            foreach (KeyValuePair<string, string> kv in itemSelect)
            {
                if (items.Contains(kv.Value))
                {
                    items.Remove(kv.Value);
                    if (itemInspect.ContainsKey(kv.Value))
                    {
                        itemInspect.Remove(kv.Value);
                    }
                    toRemove.Add(kv.Key);
                }
            }
            
            // We should probably remove the QItem from itemSelect?
            // "Remove" function usually removes components from "active" lists.
            // But QItems are not in BoardItems.
            // If we remove from itemSelect, we lose the mapping?
            // But the item is gone from inventory.
            // If the QItem is triggered again, it will try to re-add?
            // "Remove" means revert the effect of adding.
            // So removing from "items" is correct.
            // Wait, "itemSelect" is populated at quest start based on available items.
            // Should not modify "itemSelect".
        }

        if (name.Equals("#tokens"))
        {
            List<string> toRemove = new List<string>();
            foreach (KeyValuePair<string, BoardComponent> kv in boardItems)
            {
                if (kv.Value is Token)
                {
                    kv.Value.Remove();
                    toRemove.Add(kv.Key);
                }
            }

            foreach (string s in toRemove)
            {
                boardItems.Remove(s);
                ordered_boardItems.Remove(s);
            }
        }
    }

    public bool UIItemsPresent()
    {
        foreach (BoardComponent c in boardItems.Values)
        {
            if (c is UI) return true;
            if (c is ShopInterface) return true;
        }

        return false;
    }

    // Remove all active components
    public void RemoveAll()
    {
        foreach (KeyValuePair<string, BoardComponent> kv in boardItems)
        {
            kv.Value.Remove();
        }

        boardItems.Clear();
        ordered_boardItems.Clear();
    }

    // Change the transparency of a component on the board
    public void ChangeAlpha(string name, float alpha)
    {
        // Check is component is active
        if (!boardItems.ContainsKey(name)) return;
        boardItems[name].SetVisible(alpha);
    }

    // Change the transparency of all board components
    public void ChangeAlphaAll()
    {
        foreach (KeyValuePair<string, BoardComponent> kv in boardItems)
        {
            kv.Value.SetVisible(game.editorTransparency);
        }
    }

    public void Update()
    {
        foreach (KeyValuePair<string, BoardComponent> kv in boardItems)
        {
            kv.Value.UpdateAlpha(Time.deltaTime);
        }
    }

    override public string ToString()
    {
        return ToString(true);
    } 
    
    // Save the quest state to a string for save games and undo
    public string ToString(bool includeLog)
    {
        //Game game = Game.Get();
        string nl = Environment.NewLine;
        // General quest state block
        string r = "[Quest]" + nl;

        r += "time=" + DateTime.Now.ToString() + nl;

        // Current game duration + duration of previous game session before loading
        if (duration >= 0)
        {
            TimeSpan current_duration = DateTime.UtcNow.Subtract(start_time);
            r += "duration=" + (int) (this.duration + current_duration.TotalMinutes) + nl;
        }
        else
        {
            // if previous duration is invalid, we are using an old savegame do not try to calculate anything
            r += "duration=" + (-1) + nl;
        }

        // Save valkyrie version
        r += "valkyrie=" + game.version + nl;

        r += "path=" + qd.questPath + nl;
        r += "originalpath=" + originalPath + nl;
        r += "questname=" + qd.quest.name.Translate() + nl;

        if (phase == MoMPhase.horror)
        {
            r += "horror=true" + nl;
        }
        else
        {
            r += "horror=false" + nl;
        }

        r += "heroesSelected=" + heroesSelected + nl;
        r += "camx=" + game.cc.gameObject.transform.position.x + nl;
        r += "camy=" + game.cc.gameObject.transform.position.y + nl;
        r += "camz=" + game.cc.gameObject.transform.position.z + nl;
        if (game.cc.minLimit)
        {
            r += "camxmin=" + game.cc.minPanX + nl;
            r += "camymin=" + game.cc.minPanY + nl;
        }

        if (game.cc.maxLimit)
        {
            r += "camxmax=" + game.cc.maxPanX + nl;
            r += "camymax=" + game.cc.maxPanY + nl;
        }

        r += "[Packs]" + nl;
        foreach (string pack in game.cd.GetLoadedPackIDs())
        {
            r += pack + nl;
        }

        r += "[Board]" + nl;
        // we need to use an ordered list of board item, to preserve items stacking order, Dictionary do not preserve order
        // foreach (KeyValuePair<string, BoardComponent> kv in boardItems)
        foreach (string item in ordered_boardItems)
        {
            // Hack to prevent items from being treated as comments
            r += '\\' + item + nl;
        }

        r += vars.ToString();

        r += "[Items]" + nl;
        foreach (string s in items)
        {
            r += s + nl;
        }

        // Hero selection is a list of selections, each with space separated hero lists
        r += "[HeroSelection]" + nl;
        foreach (KeyValuePair<string, List<Hero>> kv in heroSelection)
        {
            r += kv.Key + "=";
            foreach (Hero h in kv.Value)
            {
                r += h.id + " ";
            }

            r = r.Substring(0, r.Length - 1) + nl;
        }

        // Save event quotas
        r += "[EventQuota]" + nl;
        foreach (KeyValuePair<string, int> kv in eventQuota)
        {
            r += kv.Key + "=" + kv.Value + nl;
        }

        // Save hero state
        foreach (Hero h in heroes)
        {
            r += h.ToString();
        }

        // Save monster state
        foreach (Monster m in monsters)
        {
            r += m.ToString();
        }

        foreach (KeyValuePair<string, Puzzle> kv in puzzle)
        {
            r += kv.Value.ToString(kv.Key);
        }

        int i = 0;
        r += "[Log]" + nl;
        
        if (includeLog)
        {
            foreach (LogEntry e in log)
            {
                r += e.ToString(i++);
            }
        }

        r += "[EventList]" + nl;
        i = 0;
        foreach (string eventName in eventList)
        {
            r += "Event" + i + "=" + eventName + nl;
            i++;
        }

        r += "[SelectMonster]" + nl;
        foreach (KeyValuePair<string, string> kv in monsterSelect)
        {
            r += kv.Key + "=" + kv.Value + nl;
        }

        r += "[SelectTile]" + nl;
        foreach (KeyValuePair<string, string> kv in tileSelect)
        {
            r += kv.Key + "=" + kv.Value + nl;
        }

        r += "[SelectItem]" + nl;
        foreach (KeyValuePair<string, string> kv in itemSelect)
        {
            r += kv.Key + "=" + kv.Value + nl;
        }

        r += "[ItemInspect]" + nl;
        foreach (KeyValuePair<string, string> kv in itemInspect)
        {
            r += kv.Key + "=" + kv.Value + nl;
        }

        if (activeShop.Length > 0)
        {
            r += "[ActiveShop]" + nl;
            r += activeShop + nl;
        }

        r += eManager.ToString();

        r += "[Shops]" + nl;
        foreach (KeyValuePair<string, List<string>> kv in shops)
        {
            r += kv.Key + "=";
            foreach (string s in kv.Value)
            {
                r += s + " ";
            }

            r = r.Substring(0, r.Length - 1) + nl;
        }

        if (music.Count > 0)
        {
            r += "[Music]" + nl;
            for (int j = 0; j < music.Count; j++)
            {
                r += "track" + j + "=" + music[j] + nl;
            }

            r += nl;
        }

        return r;
    }

    public static bool TryFindTileSide(ContentData cd, string sideName, out TileSideData tileData)
    {
        tileData = null;
        if (cd == null || string.IsNullOrEmpty(sideName))
        {
            return false;
        }
        if (cd.TryGet(sideName, out tileData))
        {
            return true;
        }
        return cd.TryGet("TileSide" + sideName, out tileData);
    }

    public static TileSideData SelectTileSide(QuestData.Tile qTile, ContentData cd, Dictionary<string, string> tileSelect)
    {
        if (qTile == null || cd == null)
        {
            return null;
        }
        if (tileSelect != null && tileSelect.TryGetValue(qTile.sectionName, out string cached) && TryFindTileSide(cd, cached, out TileSideData cachedTile))
        {
            return cachedTile;
        }

        string[] candidates = (qTile.tileSideNames != null && qTile.tileSideNames.Length > 0)
            ? qTile.tileSideNames
            : (string.IsNullOrEmpty(qTile.tileSideName) ? new string[0] : new string[] { qTile.tileSideName });

        List<string> valid = new List<string>();
        foreach (string candidate in candidates)
        {
            if (TryFindTileSide(cd, candidate, out _))
            {
                valid.Add(candidate);
            }
        }
        if (valid.Count == 0)
        {
            return null;
        }

        string chosen = valid.Count == 1 ? valid[0] : valid[Random.Range(0, valid.Count)];
        if (tileSelect != null)
        {
            tileSelect[qTile.sectionName] = chosen;
        }
        TryFindTileSide(cd, chosen, out TileSideData result);
        return result;
    }

    // Class for Tile components (use TileSide content data)
    // Move an active tile on the board ("TileName:x:y")
    public bool MoveTile(string spec)
    {
        if (string.IsNullOrEmpty(spec) || boardItems == null) return false;
        string[] parts = spec.Split(':');
        if (parts.Length != 3) return false;
        float x;
        float y;
        if (!float.TryParse(parts[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out x)) return false;
        if (!float.TryParse(parts[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out y)) return false;
        BoardComponent bc;
        if (!boardItems.TryGetValue(parts[0], out bc)) return false;
        Tile tile = bc as Tile;
        if (tile == null) return false;
        tile.MoveTo(x, y);
        return true;
    }

    // Defeat/remove all active monsters
    public void DefeatAllMonsters()
    {
        Remove("#monsters");
    }

    // Adjust activation delay cooldown on all active monsters
    public void ChangeMonsterCooldowns(int delta)
    {
        if (monsters == null || delta == 0) return;
        foreach (Monster m in monsters)
        {
            m.activationDelay = Mathf.Max(0, m.activationDelay + delta);
        }
    }

    public class Tile : BoardComponent
    {
        // This is the quest information
        public QuestData.Tile qTile;

        // This is the component information
        public TileSideData cTile;



        public void MoveTo(float x, float y)
        {
            UnityEngine.Vector2 delta = new UnityEngine.Vector2(x - qTile.location.x, y - qTile.location.y);
            qTile.location = new UnityEngine.Vector2(x, y);
            if (unityObject != null)
            {
                unityObject.transform.Translate(new UnityEngine.Vector3(delta.x, delta.y, 0), UnityEngine.Space.World);
            }
        }

        // Construct with data from the quest, pass Game for speed
        public Tile(QuestData.Tile questTile, Game gameObject) : base(gameObject)
        {
            qTile = questTile;

            Texture2D newTex;
            if (qTile.customImage.Length > 0)
            {
                if (game.cd.TryGet(qTile.customImage, out ImageData imageData))
                {
                    Vector2 texPos = new Vector2(imageData.x, imageData.y);
                    Vector2 texSize = new Vector2(imageData.width, imageData.height);
                    newTex = ContentData.FileToTexture(imageData.image, texPos, texSize);
                }
                else
                {
                    string questDir = System.IO.Path.GetDirectoryName(game.CurrentQuest.qd.questPath);
                    string path = FindLocalisedMultimediaFile(qTile.customImage, questDir);
                    newTex = ContentData.FileToTexture(path);
                }
                
                // If we have a custom image, we create a dummy TileSideData to steer rendering
                Dictionary<string, string> dict = new Dictionary<string, string>();
                if (qTile.top == 0 && qTile.left == 0)
                {
                    // Default to center if not set
                    dict.Add("top", (newTex.height / 2f).ToString(System.Globalization.CultureInfo.InvariantCulture));
                    dict.Add("left", (newTex.width / 2f).ToString(System.Globalization.CultureInfo.InvariantCulture));
                }
                else
                {
                    // Use values from editor
                    dict.Add("top", qTile.top.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    dict.Add("left", qTile.left.ToString(System.Globalization.CultureInfo.InvariantCulture));
                }
                cTile = new TileSideData(qTile.customImage, dict, "");
            }
            else
            {

            cTile = SelectTileSide(qTile, game.cd, game.CurrentQuest != null ? game.CurrentQuest.tileSelect : null);

            if (cTile == null)
            {
                // Fatal if not found
                ValkyrieDebug.Log("Error: Failed to locate TileSide: '" + qTile.tileSideName +
                                  "' in quest component: '" + qTile.sectionName + "'");
                Application.Quit();
                return;
            }

            // Attempt to load image
            newTex = ContentData.FileToTexture(cTile.image);
            }

            if (newTex == null)
            {
                // Fatal if missing
                ValkyrieDebug.Log("Error: cannot open image file for TileSide: '" + cTile.image + "' named: '" +
                                  qTile.tileSideName + "'");
                Application.Quit();
                return;
            }

            // Create a unity object for the tile
            unityObject = new GameObject("Object" + qTile.sectionName);
            unityObject.tag = Game.BOARD;
            unityObject.transform.SetParent(game.boardCanvas.transform);

            // Add image to object
            image = unityObject.AddComponent<Image>();
            // Create sprite from texture
            Sprite tileSprite = null;
            if (game.gameType is MoMGameType)
            {
                // This is faster
                tileSprite = Sprite.Create(newTex, new Rect(0, 0, newTex.width, newTex.height), Vector2.zero, 1, 0,
                    SpriteMeshType.FullRect);
            }
            else
            {
                tileSprite = Sprite.Create(newTex, new Rect(0, 0, newTex.width, newTex.height), Vector2.zero, 1);
            }

            // Set image sprite
            image.sprite = tileSprite;
            // Move to get the top left square corner at 0,0
            float vPPS = cTile.pxPerSquare;
            float hPPS = vPPS;
            // manual aspect control
            // We need this for the 3x2 MoM tiles because they don't have square pixels!!
            if (cTile.aspect != 0)
            {
                hPPS = (vPPS * newTex.width / newTex.height) / cTile.aspect;
            }

            // Perform alignment move
            unityObject.transform.Translate(Vector3.right * ((newTex.width / 2) - cTile.left) / hPPS, Space.World);
            unityObject.transform.Translate(Vector3.down * ((newTex.height / 2) - cTile.top) / vPPS, Space.World);
            // Move to get the middle of the top left square at 0,0
            // We don't do this for MoM because it spaces differently
            if (game.gameType.TileOnGrid())
            {
                unityObject.transform.Translate(new Vector3(-(float) 0.5, (float) 0.5, 0), Space.World);
            }

            // Set the size to the image size
            image.rectTransform.sizeDelta = new Vector2((float) newTex.width / hPPS, (float) newTex.height / vPPS);

            // Rotate around 0,0 rotation amount
            unityObject.transform.RotateAround(Vector3.zero, Vector3.forward, qTile.rotation);
            // Move tile into target location (Space.World is needed because tile has been rotated)
            unityObject.transform.Translate(new Vector3(qTile.location.x, qTile.location.y, 0), Space.World);
            image.color = new Color(1, 1, 1, 0);

            if (!Game.Get().CurrentQuest.firstTileDisplayed)
            {
                Game.Get().CurrentQuest.firstTileDisplayed = true;

                // We wait for the first tile displayed on MoM to display the 'NextStage' button bar
                // Don't do anything if quest is being loaded and stageUI does not exist yet
                if (game.gameType.TypeName() == "MoM" && game.stageUI != null)
                {
                    game.stageUI.Update();
                }
            }
        }

        // Remove this tile
        public override void Remove()
        {
            Object.Destroy(unityObject);
        }

        // Tiles are not interactive, no event
        public override QuestData.Event GetEvent()
        {
            return null;
        }
    }

    // Tokens are events that are tied to a token placed on the board
    public class Token : BoardComponent
    {
        // Quest info on the token
        public QuestData.Token qToken;

        // Construct with quest info and reference to Game
        public Token(QuestData.Token questToken, Game gameObject) : base(gameObject)
        {
            qToken = questToken;

            string tokenName = qToken.tokenName;
            Texture2D newTex = null;
            float PPS = 0;

            // Check that token exists
            if (qToken.customImage.Length > 0)
            {
                if (game.cd.TryGet(qToken.customImage, out ImageData imageData))
                {
                    Vector2 texPos = new Vector2(imageData.x, imageData.y);
                    Vector2 texSize = new Vector2(imageData.width, imageData.height);
                    newTex = ContentData.FileToTexture(imageData.image, texPos, texSize);
                }
                else
                {
                    string questDir = System.IO.Path.GetDirectoryName(game.CurrentQuest.qd.questPath);
                    string path = FindLocalisedMultimediaFile(qToken.customImage, questDir);
                    newTex = ContentData.FileToTexture(path);
                }
            }
            else if (game.cd.ContainsKey<TokenData>(tokenName))
            {
                // Get texture for token
                var tokenData = game.cd.Get<TokenData>(tokenName);
                Vector2 texPos = new Vector2(tokenData.x, tokenData.y);
                Vector2 texSize = new Vector2(tokenData.width, tokenData.height);
                newTex = ContentData.FileToTexture(tokenData.image, texPos, texSize);
                PPS = tokenData.pxPerSquare;
            }
            else if (game.cd.ContainsKey<MonsterData>(tokenName))
            {
                var monsterData = game.cd.Get<MonsterData>(tokenName);
                newTex = ContentData.FileToTexture(monsterData.image);
            }
            
            if (newTex == null)
            {
                game.CurrentQuest.log.Add(new LogEntry(
                    "Warning: Quest component " + qToken.sectionName + " is using missing token type: " + tokenName,
                    true));
                // Catch for older quests with different types (0.4.0 or older)
                if (game.cd.ContainsKey<TokenData>("TokenSearch"))
                {
                    tokenName = "TokenSearch";
                    var tokenData = game.cd.Get<TokenData>(tokenName);
                    Vector2 texPos = new Vector2(tokenData.x, tokenData.y);
                    Vector2 texSize = new Vector2(tokenData.width, tokenData.height);
                    newTex = ContentData.FileToTexture(tokenData.image, texPos, texSize);
                    PPS = tokenData.pxPerSquare;
                }
            }

            if (newTex == null)
            {
                ValkyrieDebug.Log("Error: Token " + tokenName + " does not have a valid picture");
                return;
            }

            // Create object
            unityObject = new GameObject("Object" + qToken.sectionName);
            unityObject.tag = Game.BOARD;

            unityObject.transform.SetParent(game.tokenCanvas.transform);

            // Create the image
            image = unityObject.AddComponent<Image>();
            Sprite tileSprite = Sprite.Create(newTex, new Rect(0, 0, newTex.width, newTex.height), Vector2.zero, 1);
            image.color = new Color(1, 1, 1, 0);
            image.sprite = tileSprite;

            if (PPS == 0)
            {
                if (qToken.customImage.Length > 0 && (qToken.tokenSize.Equals("Original") || qToken.tokenSize.Length == 0))
                {
                    PPS = game.gameType.TilePixelPerSquare();
                }

                if (PPS == 0)
                {
                    PPS = (float) newTex.width;
                }
            }

            // Set the size to the image size
            if (qToken.tokenSize.Equals("small"))
            {
               image.rectTransform.sizeDelta = new Vector2(0.95f, 0.95f);
            }
            else if (qToken.tokenSize.Equals("medium"))
            {
               image.rectTransform.sizeDelta = new Vector2(1.95f, 0.95f);
            }
            else if (qToken.tokenSize.Equals("huge"))
            {
               image.rectTransform.sizeDelta = new Vector2(1.95f, 1.95f);
            }
            else if (qToken.tokenSize.Equals("massive"))
            {
               image.rectTransform.sizeDelta = new Vector2(2.95f, 1.95f);
            }
            else
            {
                if (qToken.tokenSize.Equals("Original") || qToken.tokenSize.Length == 0)
                {
                    // Use native token PPS or image width if token doesn't specify PPS
                    if (PPS > 0)
                    {
                        image.rectTransform.sizeDelta = new Vector2((float) newTex.width / PPS, (float) newTex.height / PPS);
                    }
                }
                else if (float.TryParse(qToken.tokenSize, NumberStyles.Float, CultureInfo.InvariantCulture, out float size))
                {
                    image.rectTransform.sizeDelta = new Vector2(size * 0.95f, size * 0.95f);
                }
                else
                {
                    // Fallback for valid tokenSize string that failed to parse (should not happen)
                    image.rectTransform.sizeDelta = new Vector2(0.95f, 0.95f);
                }
            }
            // Rotate around 0,0 rotation amount
            unityObject.transform.RotateAround(Vector3.zero, Vector3.forward, qToken.rotation);

            // Move to square
            // Align top left for larger predefined and numeric sizes
            if (qToken.tokenSize.Length > 0 && !qToken.tokenSize.Equals("Original") && !qToken.tokenSize.Equals("small"))
            {
                float width = 1f;
                float height = 1f;
                
                if (qToken.tokenSize.Equals("medium")) width = 2f;
                else if (qToken.tokenSize.Equals("huge")) { width = 2f; height = 2f; }
                else if (qToken.tokenSize.Equals("massive")) { width = 3f; height = 2f; }
                else if (float.TryParse(qToken.tokenSize, NumberStyles.Float, CultureInfo.InvariantCulture, out float size))
                {
                    width = size;
                    height = size;
                }

                if (width != 1f || height != 1f)
                {
                    unityObject.transform.Translate(Vector3.right * (width - 1) / 2f, Space.World);
                    unityObject.transform.Translate(Vector3.down * (height - 1) / 2f, Space.World);
                }
            }
            else if (qToken.customImage.Length > 0 && (qToken.tokenSize.Length == 0 || qToken.tokenSize.Equals("Original")))
            {
                float width = 1f;
                float height = 1f;
                if (PPS == 0) PPS = game.gameType.TilePixelPerSquare();
                if (PPS > 0)
                {
                    width = newTex.width / PPS;
                    height = newTex.height / PPS;
                }

                if (width != 1f || height != 1f)
                {
                    unityObject.transform.Translate(Vector3.right * (width - 1) / 2f, Space.World);
                    unityObject.transform.Translate(Vector3.down * (height - 1) / 2f, Space.World);
                }
            }

            // Move to target location
            unityObject.transform.Translate(new Vector3(qToken.location.x, qToken.location.y, 0), Space.World);

            game.tokenBoard.Add(this);
        }

        // Tokens have an associated event to start on press
        public override QuestData.Event GetEvent()
        {
            return qToken;
        }

        // Clean up
        public override void Remove()
        {
            Object.Destroy(unityObject);
        }
    }

    // Tokens are events that are tied to a token placed on the board
    public class UI : BoardComponent
    {
        // Quest info on the token
        public QuestData.UI qUI;
        public UIElementBorder border;

        GameObject unityObject_text = null;
        Text uiText;
        TextMeshProUGUI richText;
        Image uiTextBG;

        // Construct with quest info and reference to Game
        public UI(QuestData.UI questUI, Game gameObject) : base(gameObject)
        {
            qUI = questUI;
            if (qUI.fadeSpeed.Equals("instant")) fadeSpeed = 100f;
            else if (qUI.fadeSpeed.Equals("slow")) fadeSpeed = 0.5f;
            else fadeSpeed = 1f;

            // Find quest UI panel
            GameObject panel = GameObject.Find("QuestUICanvas");
            if (panel == null)
            {
                // Create UI Panel
                panel = new GameObject("QuestUICanvas");
                panel.tag = Game.BOARD;
                panel.transform.SetParent(game.uICanvas.transform);
                panel.transform.SetAsFirstSibling();
                panel.AddComponent<RectTransform>();
                panel.GetComponent<RectTransform>()
                    .SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0, Screen.height);
                panel.GetComponent<RectTransform>()
                    .SetInsetAndSizeFromParentEdge(RectTransform.Edge.Right, 0, Screen.width);
            }

            Texture2D newTex = null;
            if (qUI.imageName.Length > 0)
            {
                if (game.cd.TryGet(qUI.imageName, out ImageData imageData))
                {
                    Vector2 texPos = new Vector2(imageData.x, imageData.y);
                    Vector2 texSize = new Vector2(imageData.width, imageData.height);
                    newTex = ContentData.FileToTexture(imageData.image, texPos, texSize);
                }
                else
                {
                    newTex = ContentData.FileToTexture(FindLocalisedMultimediaFile(qUI.imageName,
                        Path.GetDirectoryName(game.CurrentQuest.qd.questPath)));
                }
            }

            // Create object
            unityObject = new GameObject("Object" + qUI.sectionName);
            unityObject.tag = Game.BOARD;

            unityObject.transform.SetParent(panel.transform);

            float aspect = 1;
            RectTransform rectTransform = unityObject.AddComponent<RectTransform>();
            RectTransform rectTransform_text = null;

            if (qUI.imageName.Length == 0)
            {
                uiTextBG = unityObject.AddComponent<Image>();
                uiTextBG.color = ColorUtil.ColorFromName(qUI.textBackgroundColor);

                unityObject_text = new GameObject("Object" + qUI.sectionName + "text");
                unityObject_text.tag = Game.BOARD;
                unityObject_text.transform.SetParent(unityObject.transform);
                rectTransform_text = unityObject_text.AddComponent<RectTransform>();

                if (qUI.richText)
                {
                    richText = unityObject_text.AddComponent<TextMeshProUGUI>();
                    richText.text = GetText();
                    richText.alignment = ConvertRichTextAlignment(qUI.textAlignment);
                    richText.font = TMP_FontAsset.CreateFontAsset(game.gameType.GetFont());
                    richText.material = richText.material;
                    richText.fontSize = Mathf.RoundToInt(UIScaler.GetPixelsPerUnit() * qUI.textSize);
                }
                else
                {
                    uiText = unityObject_text.AddComponent<Text>();
                    uiText.text = GetText();
                    uiText.alignment = ConvertStandardTextAlignment(qUI.textAlignment);
                    uiText.font = game.gameType.GetFont();
                    uiText.material = uiText.font.material;
                    uiText.fontSize = Mathf.RoundToInt(UIScaler.GetPixelsPerUnit() * qUI.textSize);
                }

                SetColor(qUI.textColor);
                aspect = qUI.aspect;
            }
            else
            {
                // Create the image
                image = unityObject.AddComponent<Image>();
                Sprite tileSprite = Sprite.Create(newTex, new Rect(0, 0, newTex.width, newTex.height), Vector2.zero, 1);
                image.color = new Color(1, 1, 1, qUI.fadeSpeed.Equals("instant") ? 1 : 0);
                image.sprite = tileSprite;
                aspect = (float) newTex.width / (float) newTex.height;
            }

            float unitScale = Screen.width;
            float hSize = qUI.size * unitScale;
            float vSize = hSize / aspect;
            if (qUI.verticalUnits)
            {
                unitScale = Screen.height;
                vSize = qUI.size * unitScale;
                hSize = vSize * aspect;
            }

            float hOffset = qUI.location.x * unitScale;
            float vOffset = qUI.location.y * unitScale;

            if (qUI.hAlign < 0)
            {
                rectTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, hOffset, hSize);
                rectTransform.ForceUpdateRectTransforms();
                if (rectTransform_text != null)
                    rectTransform_text.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, 0, hSize);
            }
            else if (qUI.hAlign > 0)
            {
                rectTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Right, hOffset, hSize);
                rectTransform.ForceUpdateRectTransforms();
                if (rectTransform_text != null)
                    rectTransform_text.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Right, 0, hSize);
            }
            else
            {
                rectTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left,
                    hOffset + ((Screen.width - hSize) / 2f), hSize);
                rectTransform.ForceUpdateRectTransforms();
                if (rectTransform_text != null)
                    rectTransform_text.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, 0, hSize);
            }

            if (qUI.vAlign < 0)
            {
                rectTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, vOffset, vSize);
                rectTransform.ForceUpdateRectTransforms();
                if (rectTransform_text != null)
                    rectTransform_text.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0, vSize);
            }
            else if (qUI.vAlign > 0)
            {
                rectTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Bottom, vOffset, vSize);
                rectTransform.ForceUpdateRectTransforms();
                if (rectTransform_text != null)
                    rectTransform_text.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Bottom, 0, vSize);
            }
            else
            {
                rectTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top,
                    vOffset + ((Screen.height - vSize) / 2f), vSize);
                rectTransform.ForceUpdateRectTransforms();
                if (rectTransform_text != null)
                    rectTransform_text.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0, vSize);
            }

            if (qUI.border)
            {
                border = new UIElementBorder(unityObject.transform, rectTransform, Game.BOARD, GetColor());
            }

            game.tokenBoard.Add(this);
        }

        private TMPro.TextAlignmentOptions ConvertRichTextAlignment(TextAlignment qUITextAlignment)
        {
            switch (qUITextAlignment)
            {
                case TextAlignment.TOP:
                    return TMPro.TextAlignmentOptions.Top;
                case TextAlignment.BOTTOM:
                    return TMPro.TextAlignmentOptions.Bottom;
            }
            return TMPro.TextAlignmentOptions.Center;
        }

        private TextAnchor ConvertStandardTextAlignment(TextAlignment qUITextAlignment)
        {
            switch (qUITextAlignment)
            {
                case TextAlignment.TOP:
                    return TextAnchor.UpperCenter;
                case TextAlignment.BOTTOM:
                    return TextAnchor.LowerCenter;
            }
            return TextAnchor.MiddleCenter;
        }

        // Tokens have an associated event to start on press
        public override QuestData.Event GetEvent()
        {
            return qUI;
        }

        override public void SetColor(Color c)
        {
            if (image != null && image.gameObject != null) image.color = c;
            if (uiText != null && uiText.gameObject != null)
            {
                uiText.color = c;
                uiText.canvasRenderer.SetAlpha(c.a);
            }

            if (richText != null && richText.gameObject != null)
            {
                richText.color = c;
                richText.canvasRenderer.SetAlpha(c.a);
            }

            if (border != null) border.SetColor(c);
            // Text BG has its own color, only alpha is changing
            if (uiTextBG != null && uiTextBG.gameObject != null && qUI.textBackgroundColor != "transparent")
            {
                Color tmp = uiTextBG.color;
                tmp.a = c.a;
                uiTextBG.color = tmp;
            }
        }

        override public Color GetColor()
        {
            if (image != null) return image.color;
            if (uiText != null) return uiText.color;
            if (richText != null) return richText.color;
            return Color.clear;
        }

        // Set visible can control the transparency level of the component
        public override void SetVisible(float alpha)
        {
            targetAlpha = alpha;
            // Hide in editor
            if (targetAlpha < 0.5f)
            {
                targetAlpha = 0;
            }
        }

        // Get the text to display on the UI
        virtual public string GetText()
        {
            string text = qUI.uiText.Translate(true);

            // Find and replace {q:element with the name of the
            // element
            text = EventManager.Event.ReplaceComponentText(text);

            // Fix new lines and replace symbol text with special characters
            return EventManager.OutputSymbolReplace(text).Replace("\\n", "\n");
        }

        // Clean up
        public override void Remove()
        {
            if (unityObject_text != null)
                Object.Destroy(unityObject_text);
            Object.Destroy(unityObject);
        }
    }

    // Doors are like tokens but placed differently and have different defaults
    // Note that MoM Explore tokens are tokens and do not use this
    public class Door : BoardComponent
    {
        public QuestData.Door qDoor;

        // Constuct with quest data and reference to Game
        public Door(QuestData.Door questDoor, Game gameObject) : base(gameObject)
        {
            qDoor = questDoor;

            // Load door texture, should be game specific
            Texture2D newTex = Resources.Load("sprites/door") as Texture2D;
            // Check load worked
            if (newTex == null)
            {
                ValkyrieDebug.Log("Error: Cannot load door image");
                Application.Quit();
            }

            // Create object
            unityObject = new GameObject("Object" + qDoor.sectionName);
            unityObject.tag = Game.BOARD;

            unityObject.transform.SetParent(game.tokenCanvas.transform);

            // Create the image
            image = unityObject.AddComponent<Image>();
            Sprite tileSprite = Sprite.Create(newTex, new Rect(0, 0, newTex.width, newTex.height), Vector2.zero, 1, 0,
                SpriteMeshType.FullRect);
            // Set door colour
            image.sprite = tileSprite;
            image.rectTransform.sizeDelta = new Vector2(0.4f, 1.6f);
            // Rotate as required
            unityObject.transform.RotateAround(Vector3.zero, Vector3.forward, qDoor.rotation);
            // Move to square
            unityObject.transform.Translate(new Vector3(-(float) 0.5, (float) 0.5, 0), Space.World);
            unityObject.transform.Translate(new Vector3(qDoor.location.x, qDoor.location.y, 0), Space.World);

            // Set the texture colour from quest data
            SetColor(qDoor.colourName);

            image.color = new Color(image.color.r, image.color.g, image.color.b, 0);

            game.tokenBoard.Add(this);
        }

        // Clean up
        public override void Remove()
        {
            Object.Destroy(unityObject);
        }

        // Doors have events that start when pressed
        public override QuestData.Event GetEvent()
        {
            return qDoor;
        }
    }


    // Super class for all quest components
    abstract public class BoardComponent
    {
        // image for display
        public Image image;

        // Game object
        public Game game;

        public GameObject unityObject;

        // Target alpha
        public float targetAlpha = 1f;
        public float fadeSpeed = 1f;

        public BoardComponent(Game gameObject)
        {
            game = gameObject;
        }

        abstract public void Remove();

        abstract public QuestData.Event GetEvent();

        // Set visible can control the transparency level of the component
        virtual public void SetVisible(float alpha)
        {
            targetAlpha = alpha;
        }

        // Set visible can control the transparency level of the component
        virtual public void UpdateAlpha(float time)
        {
            float alpha = GetColor().a;
            float distUpdate = time * fadeSpeed;
            float distRemain = targetAlpha - alpha;
            if (distRemain > distUpdate)
            {
                alpha += distUpdate;
            }
            else if (-distRemain > distUpdate)
            {
                alpha -= distUpdate;
            }
            else
            {
                alpha = targetAlpha;
            }

            SetColor(new Color(GetColor().r, GetColor().g, GetColor().b, alpha));
        }

        virtual public void SetColor(Color c)
        {
            if (image == null)
                return;
            if (image.gameObject == null)
                return;
            image.color = c;
        }

        virtual public Color GetColor()
        {
            if (image != null) return image.color;
            return Color.clear;
        }

        // Function to set color from string
        public void SetColor(string colorName)
        {
            // Translate from name to #RRGGBB, will return input if already #RRGGBB
            string colorRGB = ColorUtil.FromName(colorName);
            // Check format is valid
            if ((colorRGB.Length != 7) || (colorRGB[0] != '#'))
            {
                game.CurrentQuest.log.Add(
                    new LogEntry("Warning: Color must be in #RRGGBB format or a known name: " + colorName, true));
            }

            // State with white (used for alpha)
            Color colour = Color.white;
            // Hexadecimal to float convert (0x00-0xFF -> 0.0-1.0)
            colour[0] = (float) Convert.ToInt32(colorRGB.Substring(1, 2), 16) / 255f;
            colour[1] = (float) Convert.ToInt32(colorRGB.Substring(3, 2), 16) / 255f;
            colour[2] = (float) Convert.ToInt32(colorRGB.Substring(5, 2), 16) / 255f;
            SetColor(colour);
        }
    }

    // Class for holding current hero status
    public class Hero
    {
        // This can be null if not selected
        public HeroData heroData;
        public bool activated = false;

        public bool defeated = false;

        //  Heros are in a list so they need ID... maybe at some point this can move to an array
        public int id = 0;

        // Used for events that can select or highlight heros
        public bool selected;
        public string className = "";
        public string hybridClass = "";
        public List<string> skills;
        public int xp = 0;

        // Constuct with content hero data and an index for hero
        public Hero(HeroData h, int i)
        {
            heroData = h;
            id = i;
            skills = new List<string>();
        }

        // Construct with saved data
        public Hero(Dictionary<string, string> data)
        {
            bool.TryParse(data["activated"], out activated);
            bool.TryParse(data["defeated"], out defeated);
            int.TryParse(data["id"], out id);
            if (data.ContainsKey("class"))
            {
                string[] classes = data["class"].Split(" ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                className = classes[0];
                if (classes.Length > 1)
                {
                    hybridClass = classes[1];
                }
            }

            Game game = Game.Get();
            // Saved content reference, look it up
            if (data.ContainsKey("type"))
            {
                foreach (HeroData hd in game.cd.Values<HeroData>())
                {
                    if (hd.sectionName.Equals(data["type"]))
                    {
                        heroData = hd;
                    }
                }
            }

            skills = new List<string>();
            if (data.ContainsKey("skills"))
            {
                skills.AddRange(data["skills"].Split(" ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries));
            }

            if (data.ContainsKey("xp"))
            {
                int.TryParse(data["xp"], out xp);
            }
        }

        public static int CalculateAvailableXP(int baseXp, int heroId, VarManager vars, IEnumerable<string> skills, ContentData cd)
        {
            int aXP = baseXp;
            if (vars != null)
            {
                aXP += Mathf.RoundToInt(vars.GetValue("$%xp"))
                    + Mathf.RoundToInt(vars.GetValue("$xpHero" + heroId))
                    + Mathf.RoundToInt(vars.GetValue("$%xpHero" + heroId));
            }
            if (skills != null && cd != null)
            {
                foreach (string s in skills)
                {
                    aXP -= cd.Get<SkillData>(s).xp;
                }
            }
            return aXP;
        }

        public int AvailableXP()
        {
            Game game = Game.Get();
            return CalculateAvailableXP(xp, id, game.CurrentQuest.vars, skills, game.cd);
        }

        // Save hero to string for saves/undo
        override public string ToString()
        {
            string nl = Environment.NewLine;

            string r = "[Hero" + id + "]" + nl;
            r += "id=" + id + nl;
            r += "activated=" + activated + nl;
            r += "defeated=" + defeated + nl;
            if (className.Length > 0)
            {
                r += "class=" + className + " " + hybridClass + nl;
            }

            if (heroData != null)
            {
                r += "type=" + heroData.sectionName + nl;
            }

            if (skills.Count > 0)
            {
                r += "skills=";
                foreach (string s in skills)
                {
                    r += s + ' ';
                }

                r += nl;
            }

            if (xp != 0)
            {
                r += "xp=" + xp + nl;
            }

            return r + nl;
        }
    }

    // Class for holding current monster status
    public class Monster
    {
        // Content Data
        public MonsterData monsterData;

        // Spawn event name used later for defeated triggers
        public string spawnEventName;

        // What dulpicate number is the monster?
        public int duplicate = 0;

        // State
        public bool activated = false;
        public bool minionStarted = false;

        public bool masterStarted = false;

        // Accumulated damage
        public int damage = 0;

        // Quest specific info
        /// <summary>Returns true if this monster can activate in the current Mythos phase.</summary>
        public bool CanActivate()
        {
            return !activated && activationDelay <= 0;
        }

        /// <summary>Resets per-round activation flags and decrements any activation delay.</summary>
        public void ResetForNextRound()
        {
            activated = false;
            minionStarted = false;
            masterStarted = false;
            currentActivation = null;
            if (activationDelay > 0)
            {
                activationDelay--;
            }
        }

        public bool unique = false;
        public StringKey uniqueText = StringKey.NULL;
        public StringKey uniqueTitle = StringKey.NULL;

        public int healthMod = 0;
        public int activationDelay = 0;

        // Activation is reset each round so that master/minion use the same data and forcing doesn't re roll
        // Note that in RtL forcing activation WILL reroll the selected activation
        public ActivationInstance currentActivation;

        // Initialise from monster event
        // When an event adds a monster group this is called
        public Monster(EventManager.MonsterEvent monsterEvent)
        {
            monsterData = monsterEvent.cMonster;
            spawnEventName = monsterEvent.qMonster.sectionName;
            activated = monsterEvent.qMonster.activated;
            activationDelay = monsterEvent.qMonster.activationDelay;
            unique = monsterEvent.qMonster.unique;
            uniqueTitle = monsterEvent.GetUniqueTitle();
            uniqueText = monsterEvent.qMonster.uniqueText;
            healthMod = Mathf.RoundToInt(monsterEvent.qMonster.uniqueHealthBase +
                                         (Game.Get().CurrentQuest.GetHeroCount() * monsterEvent.qMonster.uniqueHealthHero));

            Game game = Game.Get();
            HashSet<int> dupe = new HashSet<int>();
            foreach (Monster m in game.CurrentQuest.monsters)
            {
                string active_monster = "";
                string new_monster = "";

                // also check for custom monster base type
                if (m.monsterData.sectionName.IndexOf("CustomMonster") == 0)
                    active_monster = ((m.monsterData) as QuestMonster).derivedType;
                else
                    active_monster = m.monsterData.sectionName;

                if (monsterData.sectionName.IndexOf("CustomMonster") == 0)
                    new_monster = ((monsterData) as QuestMonster).derivedType;
                else
                    new_monster = monsterData.sectionName;

                if (active_monster == new_monster || m.duplicate != 0)
                {
                    dupe.Add(m.duplicate);
                }
            }

            while (dupe.Contains(duplicate))
            {
                duplicate++;
            }
        }

        // Create new activation
        public void NewActivation(ActivationData contentActivation)
        {
            currentActivation = new ActivationInstance(contentActivation, monsterData.name.Translate());
        }

        // Construct from save data
        public Monster(Dictionary<string, string> data)
        {
            bool.TryParse(data["activated"], out activated);
            bool.TryParse(data["minionStarted"], out minionStarted);
            bool.TryParse(data["masterStarted"], out masterStarted);
            bool.TryParse(data["unique"], out unique);
            int.TryParse(data["damage"], out damage);
            int.TryParse(data["duplicate"], out duplicate);

            if (data.TryGetValue("healthmod", out string healthModString))
            {
                int.TryParse(healthModString, out healthMod);
            }

            data.TryGetValue("spawnEventName", out spawnEventName);

            uniqueText = new StringKey(data["uniqueText"]);
            uniqueTitle = new StringKey(data["uniqueTitle"]);

            // Support old saves (deprectiated)
            if (data["type"].IndexOf("UniqueMonster") == 0)
            {
                data["type"] = "CustomMonster" + data["type"].Substring("UniqueMonster".Length);
            }

            // Find base type
            Game game = Game.Get();

            game.cd.TryGet(data["type"], out monsterData);

            // Check if type is a special quest specific type
            if (game.CurrentQuest.qd.components.ContainsKey(data["type"]) &&
                game.CurrentQuest.qd.components[data["type"]] is QuestData.CustomMonster)
            {
                monsterData = new QuestMonster(game.CurrentQuest.qd.components[data["type"]] as QuestData.CustomMonster);
            }

            // If we have already selected an activation find it
            if (data.ContainsKey("activation"))
            {
                game.cd.TryGet(data["activation"], out ActivationData saveActivation);
                // Activations can be specific to the quest
                if (game.CurrentQuest.qd.components.ContainsKey(data["activation"]))
                {
                    saveActivation =
                        new QuestActivation(game.CurrentQuest.qd.components[data["activation"]] as QuestData.Activation);
                }

                currentActivation = new ActivationInstance(saveActivation, monsterData.name.Translate());
            }
        }

        public string GetIdentifier()
        {
            return monsterData.sectionName + ":" + duplicate;
        }

        public static Monster GetMonster(string identifier)
        {
            Game game = Game.Get();
            string[] parts = identifier.Split(':');
            if (parts.Length != 2) return null;
            int d = 0;
            int.TryParse(parts[1], out d);
            foreach (Monster m in game.CurrentQuest.monsters)
            {
                if (m.monsterData.sectionName.Equals(parts[0]) && m.duplicate == d)
                {
                    return m;
                }
            }

            return null;
        }

        public int GetHealth()
        {
            return Mathf.RoundToInt(monsterData.healthBase +
                                    (Game.Get().CurrentQuest.GetHeroCount() * monsterData.healthPerHero)) + healthMod;
        }

        // Activation instance is requresd to track variables in the activation
        public class ActivationInstance
        {
            public ActivationData ad;

            // String is populated on creation of the activation
            public string effect;
            public string move;
            public string minionActions;
            public string masterActions;

            // Construct activation
            public ActivationInstance(ActivationData contentActivation, string monsterName)
            {
                ad = contentActivation;
                minionActions =
                    EventManager.OutputSymbolReplace(ad.minionActions.Translate().Replace("{0}", monsterName));
                masterActions =
                    EventManager.OutputSymbolReplace(ad.masterActions.Translate().Replace("{0}", monsterName));

                // Fill in hero, monster names
                // Note: Random hero selection is NOT kept on load/undo FIXME
                if (Game.Get().gameType is MoMGameType)
                {
                    effect = ad.ability.Translate().Replace("{0}", monsterName);
                    move = ad.move.Translate().Replace("{0}", monsterName);
                    move = EventManager.OutputSymbolReplace(move).Replace("\\n", "\n");
                }
                else
                {
                    effect = ad.ability.Translate()
                        .Replace("{0}", Game.Get().CurrentQuest.GetRandomHero().heroData.name.Translate());
                    effect = effect.Replace("{1}", monsterName);
                }

                // Fix new lines
                effect = EventManager.OutputSymbolReplace(effect).Replace("\\n", "\n");
            }
        }

        // Save monster data to string
        override public string ToString()
        {
            string nl = Environment.NewLine;

            // Section name must be unique
            string r = "[Monster" + monsterData.sectionName + duplicate + "]" + nl;
            r += "activated=" + activated + nl;
            r += "type=" + monsterData.sectionName + nl;
            r += "minionStarted=" + minionStarted + nl;
            r += "masterStarted=" + masterStarted + nl;
            r += "unique=" + unique + nl;
            r += "uniqueText=" + uniqueText + nl;
            r += "uniqueTitle=" + uniqueTitle + nl;
            r += "damage=" + damage + nl;
            r += "duplicate=" + duplicate + nl;
            r += "healthmod=" + healthMod + nl;
            r += "spawnEventName=" + spawnEventName + nl;
            // Save the activation (currently doesn't save the effect string)
            if (currentActivation != null)
            {
                r += "activation=" + currentActivation.ad.sectionName + nl;
            }

            return r;
        }
    }

    public enum MoMPhase
    {
        investigator,
        mythos,
        monsters,
        horror
    }

    public class LogEntry
    {
        string entry;
        bool valkyrie = false;
        bool editor = false;

        public LogEntry(string e, bool editorIn = false, bool valkyrieIn = false)
        {
            entry = e;
            editor = editorIn;
            valkyrie = valkyrieIn;
        }

        public LogEntry(string type, string e)
        {
            if (type.IndexOf("valkyrie") == 0)
            {
                valkyrie = true;
            }

            if (type.IndexOf("editor") == 0)
            {
                editor = true;
            }

            entry = e;
        }

        public string ToString(int id)
        {
            string r = "";
            if (valkyrie)
            {
                r += "valkyrie" + id + "=";
            }
            else if (editor)
            {
                r += "editor" + id + "=";
            }
            else
            {
                r += "quest" + id + "=";
            }

            r += entry.Replace("\n", "\\n") + Environment.NewLine;
            return r;
        }

        public string GetEntry(bool editorSet = false)
        {
            if (valkyrie && !Application.isEditor)
            {
                return "";
            }

            if (editor && !editorSet)
            {
                return "";
            }

            return entry.Replace("\\n", "\n") + "\n\n";
        }
    }
}
