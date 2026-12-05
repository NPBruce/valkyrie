using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Assets.Scripts.Content;
using UnityEngine;

/// <summary>Validates QuestData and localization entries for common authoring bugs.</summary>
public static class QuestValidator
{
    private static readonly Regex BareQItemRegex = new Regex(@"(?<!\{c:)\bQItem[A-Za-z0-9_]+");

    /// <summary>Runs all scenario validation checks and returns human-readable warnings.</summary>
    public static List<string> Validate(
        QuestData qd,
        bool isMoM,
        IEnumerable<KeyValuePair<string, ItemData>> allItems,
        DictionaryI18n questDict)
    {
        List<string> warnings = new List<string>();
        if (qd == null || qd.components == null)
        {
            return warnings;
        }

        CheckExploreTokens(qd, warnings);
        CheckExploreSeamAndTwoWay(qd, warnings);
        CheckDuplicateTileAdds(qd, warnings);
        CheckMultiQItemEvents(qd, isMoM, warnings);
        CheckQItemMatches(qd, allItems, warnings);
        CheckBareQItemLocalization(questDict, warnings);
        CheckOffTileTokens(qd, warnings);

        return warnings;
    }

    private static bool IsExploreToken(QuestData.Token token)
    {
        return token.tokenName.IndexOf("Explore", StringComparison.OrdinalIgnoreCase) >= 0
            || token.tokenName.IndexOf("Sight", StringComparison.OrdinalIgnoreCase) >= 0
            || token.sectionName.StartsWith("TokenExplore", StringComparison.Ordinal)
            || token.sectionName.StartsWith("TokenSight", StringComparison.Ordinal);
    }

    private static void CheckExploreTokens(QuestData qd, List<string> warnings)
    {
        HashSet<string> addedComponents = new HashSet<string>();
        HashSet<string> removedComponents = new HashSet<string>();

        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Event ev = qc as QuestData.Event;
            if (ev == null) continue;
            foreach (string s in ev.addComponents) addedComponents.Add(s);
            foreach (string s in ev.removeComponents) removedComponents.Add(s);
        }

        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Token token = qc as QuestData.Token;
            if (token == null || !IsExploreToken(token)) continue;

            if (!addedComponents.Contains(token.sectionName))
            {
                warnings.Add(token.sectionName + ": Explore/Sight token is never added by any event.");
            }
            if (!removedComponents.Contains(token.sectionName))
            {
                warnings.Add(token.sectionName + ": Explore/Sight token is never removed by any event (may retrigger).");
            }
        }
    }

    private static float DistanceToGrid(float value, float step)
    {
        float rem = Mathf.Abs(value % step);
        return Mathf.Min(rem, step - rem);
    }

    private static void CheckExploreSeamAndTwoWay(QuestData qd, List<string> warnings)
    {
        Dictionary<string, List<QuestData.Event>> tileAdders = new Dictionary<string, List<QuestData.Event>>();
        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Event ev = qc as QuestData.Event;
            if (ev == null || qc is QuestData.Token) continue;
            foreach (string added in ev.addComponents)
            {
                if (!qd.components.TryGetValue(added, out QuestData.QuestComponent t) || !(t is QuestData.Tile)) continue;
                if (!tileAdders.TryGetValue(added, out List<QuestData.Event> list))
                {
                    list = new List<QuestData.Event>();
                    tileAdders[added] = list;
                }
                list.Add(ev);
            }
        }

        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Token token = qc as QuestData.Token;
            if (token == null || !IsExploreToken(token) || !token.locationSpecified) continue;

            // Explore/door markers should sit on a 3.5-unit tile grid seam (x or y)
            if (DistanceToGrid(token.location.x, 3.5f) > 0.25f && DistanceToGrid(token.location.y, 3.5f) > 0.25f)
            {
                warnings.Add(token.sectionName + ": Explore/door marker at (" + token.location.x + ", " + token.location.y + ") is not on a 3.5-unit tile seam.");
            }

            if (token.buttons == null || token.buttons.Count == 0 || token.buttons[0].EventNames == null || token.buttons[0].EventNames.Count == 0) continue;
            string targetEventName = token.buttons[0].EventNames[0];
            if (!qd.components.TryGetValue(targetEventName, out QuestData.QuestComponent evQc)) continue;
            QuestData.Event targetEv = evQc as QuestData.Event;
            if (targetEv == null) continue;

            foreach (string added in targetEv.addComponents)
            {
                if (!tileAdders.TryGetValue(added, out List<QuestData.Event> otherAdders) || otherAdders.Count < 2) continue;
                foreach (QuestData.Event otherEv in otherAdders)
                {
                    if (otherEv == targetEv) continue;
                    bool hasVarGuard = otherEv.tests != null && otherEv.tests.VarTestsComponents.Count > 0;
                    if (Array.IndexOf(otherEv.removeComponents, token.sectionName) < 0 && !hasVarGuard)
                    {
                        warnings.Add(token.sectionName + ": Links to " + added + " which is also added by " + otherEv.sectionName + " without removing " + token.sectionName + " or guarding with vartests.");
                    }
                }
            }
        }
    }

    private static void CheckDuplicateTileAdds(QuestData qd, List<string> warnings)
    {
        Dictionary<string, List<QuestData.Event>> tileAdders = new Dictionary<string, List<QuestData.Event>>();

        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Event ev = qc as QuestData.Event;
            if (ev == null || qc is QuestData.Token) continue;

            foreach (string added in ev.addComponents)
            {
                if (!qd.components.TryGetValue(added, out QuestData.QuestComponent target) || !(target is QuestData.Tile))
                {
                    continue;
                }
                if (!tileAdders.TryGetValue(added, out List<QuestData.Event> list))
                {
                    list = new List<QuestData.Event>();
                    tileAdders[added] = list;
                }
                list.Add(ev);
            }
        }

        foreach (KeyValuePair<string, List<QuestData.Event>> kv in tileAdders)
        {
            if (kv.Value.Count < 2) continue;

            foreach (QuestData.Event ev in kv.Value)
            {
                if (ev.tests == null || ev.tests.VarTestsComponents.Count == 0)
                {
                    warnings.Add(kv.Key + ": Added by multiple events (" + ev.sectionName + " has no vartests guard).");
                }
            }
        }
    }

    private static void CheckMultiQItemEvents(QuestData qd, bool isMoM, List<string> warnings)
    {
        if (!isMoM) return;

        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Event ev = qc as QuestData.Event;
            if (ev == null) continue;

            int qItemCount = 0;
            foreach (string s in ev.addComponents)
            {
                if (s.StartsWith("QItem", StringComparison.Ordinal))
                {
                    qItemCount++;
                }
            }
            if (qItemCount > 1)
            {
                warnings.Add(ev.sectionName + ": Adds " + qItemCount + " QItems; MoM only processes 1 QItem per event.");
            }
        }
    }

    private static void CheckQItemMatches(
        QuestData qd,
        IEnumerable<KeyValuePair<string, ItemData>> allItems,
        List<string> warnings)
    {
        if (allItems == null) return;

        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.QItem qItem = qc as QuestData.QItem;
            if (qItem == null || (qItem.traits.Length + qItem.traitpool.Length) == 0) continue;

            if (!HasMatchingItem(qItem, allItems))
            {
                warnings.Add(qItem.sectionName + ": 0 items match traits (" + string.Join(" ", qItem.traits) + ").");
            }
        }
    }

    private static bool HasMatchingItem(
        QuestData.QItem qItem,
        IEnumerable<KeyValuePair<string, ItemData>> allItems)
    {
        foreach (KeyValuePair<string, ItemData> kv in allItems)
        {
            bool missing = false;
            foreach (string t in qItem.traits)
            {
                if (!kv.Value.ContainsTrait(t)) { missing = true; break; }
            }
            if (missing) continue;

            if (qItem.traitpool.Length == 0) return true;
            foreach (string t in qItem.traitpool)
            {
                if (kv.Value.ContainsTrait(t)) return true;
            }
        }
        return false;
    }

    private static void CheckBareQItemLocalization(DictionaryI18n questDict, List<string> warnings)
    {
        if (questDict == null) return;

        foreach (KeyValuePair<string, List<string>> langKv in questDict.SerializeMultiple())
        {
            foreach (string line in langKv.Value)
            {
                if (string.IsNullOrEmpty(line) || line.StartsWith(".,", StringComparison.Ordinal)) continue;
                int comma = line.IndexOf(',');
                if (comma <= 0) continue;

                string key = line.Substring(0, comma);
                string val = line.Substring(comma + 1);
                Match m = BareQItemRegex.Match(val);
                if (m.Success)
                {
                    warnings.Add(key + " (" + langKv.Key + "): Bare '" + m.Value + "' in text without {c:...} wrapper.");
                }
            }
        }
    }

    private static void CheckOffTileTokens(QuestData qd, List<string> warnings)
    {
        List<QuestData.Tile> tiles = new List<QuestData.Tile>();
        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Tile tile = qc as QuestData.Tile;
            if (tile != null && tile.locationSpecified)
            {
                tiles.Add(tile);
            }
        }
        if (tiles.Count == 0) return;

        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Token token = qc as QuestData.Token;
            if (token == null || !token.locationSpecified) continue;

            bool insideAnyTile = false;
            foreach (QuestData.Tile tile in tiles)
            {
                // Standard MoM/D2E tiles span at most 7x7 from their top-left anchor (with 0.5 margin for edge tokens)
                float minX = tile.location.x - 0.5f;
                float maxX = tile.location.x + 7.5f;
                float minY = tile.location.y - 7.5f;
                float maxY = tile.location.y + 0.5f;
                if (token.location.x >= minX && token.location.x <= maxX &&
                    token.location.y >= minY && token.location.y <= maxY)
                {
                    insideAnyTile = true;
                    break;
                }
            }

            if (!insideAnyTile)
            {
                warnings.Add(token.sectionName + ": Position (" + token.location.x + ", " + token.location.y + ") is outside placed tiles.");
            }
        }
    }
}
