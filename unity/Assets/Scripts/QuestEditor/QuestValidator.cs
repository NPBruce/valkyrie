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
        DictionaryI18n questDict,
        IEnumerable<KeyValuePair<string, TileSideData>> tileSides = null)
    {
        List<string> warnings = new List<string>();
        if (qd == null || qd.components == null)
        {
            return warnings;
        }

        Dictionary<string, TileSideData> sideMap = BuildTileSideMap(tileSides);
        CheckExploreTokens(qd, warnings);
        CheckExploreSeamAndTwoWay(qd, warnings);
        CheckDuplicateTileAdds(qd, warnings);
        CheckMissingReferences(qd, warnings);
        CheckOverlappingTiles(qd, sideMap, warnings);
        CheckWallTokens(qd, warnings);
        CheckCameraAndSpawnBounds(qd, sideMap, warnings);
        CheckInfiniteEventCycles(qd, warnings);
        CheckGraphConnectedness(qd, sideMap, warnings);
        CheckMultiQItemEvents(qd, isMoM, warnings);
        CheckQItemMatches(qd, allItems, warnings);
        CheckBareQItemLocalization(questDict, warnings);
        CheckOffTileTokens(qd, sideMap, warnings);
        CheckDanglingDoorways(qd, sideMap, warnings);

        return warnings;
    }

    private static Dictionary<string, TileSideData> BuildTileSideMap(IEnumerable<KeyValuePair<string, TileSideData>> tileSides)
    {
        Dictionary<string, TileSideData> map = new Dictionary<string, TileSideData>();
        if (tileSides == null) return map;
        foreach (KeyValuePair<string, TileSideData> kv in tileSides)
        {
            map[kv.Key] = kv.Value;
        }
        return map;
    }

    private static Vector2 GetTileSize(QuestData.Tile tile, Dictionary<string, TileSideData> sideMap)
    {
        if (sideMap != null && !string.IsNullOrEmpty(tile.tileSideName) && sideMap.TryGetValue(tile.tileSideName, out TileSideData side))
        {
            if (side.gridSize.x > 0f && side.gridSize.y > 0f)
            {
                return side.GetWorldSize(tile.rotation);
            }
            Vector2 fallback = new Vector2(7f, 7f);
            if (side.ContainsTrait("small"))
            {
                if (side.aspect > 1.2f) fallback = new Vector2(7f, 3.5f);
                else if (side.aspect > 0f && side.aspect < 0.8f) fallback = new Vector2(3.5f, 7f);
                else fallback = new Vector2(3.5f, 3.5f);
            }
            int r = ((tile.rotation % 360) + 360) % 360;
            return (r == 90 || r == 270) ? new Vector2(fallback.y, fallback.x) : fallback;
        }
        return new Vector2(7f, 7f);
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

    private static void CheckOffTileTokens(QuestData qd, Dictionary<string, TileSideData> sideMap, List<string> warnings)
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
                Vector2 sz = GetTileSize(tile, sideMap);
                float minX = tile.location.x - 0.5f;
                float maxX = tile.location.x + sz.x + 0.5f;
                float minY = tile.location.y - sz.y - 0.5f;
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

    private static void CheckMissingReferences(QuestData qd, List<string> warnings)
    {
        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Event ev = qc as QuestData.Event;
            if (ev != null)
            {
                foreach (string s in ev.addComponents)
                {
                    if (!qd.components.ContainsKey(s))
                        warnings.Add(ev.sectionName + ": add= references missing component '" + s + "'.");
                }
                foreach (string s in ev.removeComponents)
                {
                    if (!qd.components.ContainsKey(s))
                        warnings.Add(ev.sectionName + ": remove= references missing component '" + s + "'.");
                }
                if (ev.buttons != null)
                {
                    foreach (QuestButtonData btn in ev.buttons)
                    {
                        if (btn.EventNames == null) continue;
                        foreach (string target in btn.EventNames)
                        {
                            if (!string.IsNullOrEmpty(target) && !qd.components.ContainsKey(target))
                                warnings.Add(ev.sectionName + ": button references missing event '" + target + "'.");
                        }
                    }
                }
            }

            QuestData.QItem qItem = qc as QuestData.QItem;
            if (qItem != null && !string.IsNullOrEmpty(qItem.inspect) && !qd.components.ContainsKey(qItem.inspect))
            {
                warnings.Add(qItem.sectionName + ": inspect= references missing event '" + qItem.inspect + "'.");
            }
        }
    }

    private static void CheckOverlappingTiles(QuestData qd, Dictionary<string, TileSideData> sideMap, List<string> warnings)
    {
        List<QuestData.Tile> tiles = new List<QuestData.Tile>();
        HashSet<string> removedTiles = new HashSet<string>();
        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Tile t = qc as QuestData.Tile;
            if (t != null && t.locationSpecified) tiles.Add(t);
            QuestData.Event ev = qc as QuestData.Event;
            if (ev != null)
            {
                foreach (string r in ev.removeComponents) removedTiles.Add(r);
            }
        }

        for (int i = 0; i < tiles.Count; i++)
        {
            Vector2 szA = GetTileSize(tiles[i], sideMap);
            for (int j = i + 1; j < tiles.Count; j++)
            {
                if (removedTiles.Contains(tiles[i].sectionName) || removedTiles.Contains(tiles[j].sectionName)) continue;
                Vector2 szB = GetTileSize(tiles[j], sideMap);
                bool xOverlap = tiles[i].location.x < tiles[j].location.x + szB.x - 0.25f &&
                                tiles[j].location.x < tiles[i].location.x + szA.x - 0.25f;
                bool yOverlap = tiles[i].location.y > tiles[j].location.y - szB.y + 0.25f &&
                                tiles[j].location.y > tiles[i].location.y - szA.y + 0.25f;
                if (xOverlap && yOverlap)
                {
                    warnings.Add(tiles[i].sectionName + " and " + tiles[j].sectionName + ": Overlapping tiles at (" + tiles[i].location.x + ", " + tiles[i].location.y + ").");
                }
            }
        }
    }

    private static void CheckWallTokens(QuestData qd, List<string> warnings)
    {
        List<QuestData.Token> walls = new List<QuestData.Token>();
        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Token token = qc as QuestData.Token;
            if (token == null || !token.locationSpecified) continue;
            bool isWall = token.tokenName.IndexOf("Wall", StringComparison.OrdinalIgnoreCase) >= 0
                || token.sectionName.StartsWith("TokenWall", StringComparison.Ordinal);
            if (!isWall) continue;

            if (DistanceToGrid(token.location.x, 3.5f) > 0.25f && DistanceToGrid(token.location.y, 3.5f) > 0.25f)
            {
                warnings.Add(token.sectionName + ": Wall marker at (" + token.location.x + ", " + token.location.y + ") is not on a 3.5-unit tile seam.");
            }
            foreach (QuestData.Token prev in walls)
            {
                if (Vector2.Distance(prev.location, token.location) < 0.1f)
                {
                    warnings.Add(token.sectionName + ": Duplicate wall marker at same position as " + prev.sectionName + ".");
                }
            }
            walls.Add(token);
        }
    }

    private static void CheckCameraAndSpawnBounds(QuestData qd, Dictionary<string, TileSideData> sideMap, List<string> warnings)
    {
        List<QuestData.Tile> tiles = new List<QuestData.Tile>();
        QuestData.Event minCam = null;
        QuestData.Event maxCam = null;

        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Tile t = qc as QuestData.Tile;
            if (t != null && t.locationSpecified) tiles.Add(t);
            QuestData.Event ev = qc as QuestData.Event;
            if (ev != null)
            {
                if (ev.minCam) minCam = ev;
                if (ev.maxCam) maxCam = ev;
            }
        }
        if (tiles.Count == 0) return;

        if (minCam != null && maxCam != null)
        {
            foreach (QuestData.Tile tile in tiles)
            {
                Vector2 sz = GetTileSize(tile, sideMap);
                if (maxCam.location.x < tile.location.x || minCam.location.x > tile.location.x + sz.x ||
                    maxCam.location.y < tile.location.y - sz.y || minCam.location.y > tile.location.y)
                {
                    warnings.Add(tile.sectionName + ": Tile falls outside EventMinCam/EventMaxCam camera bounds.");
                }
            }
        }

        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            if (!(qc is QuestData.Spawn) && !(qc is QuestData.MPlace)) continue;
            if (!qc.locationSpecified) continue;

            bool inside = false;
            foreach (QuestData.Tile tile in tiles)
            {
                Vector2 sz = GetTileSize(tile, sideMap);
                if (qc.location.x >= tile.location.x - 1f && qc.location.x <= tile.location.x + sz.x + 1f &&
                    qc.location.y >= tile.location.y - sz.y - 1f && qc.location.y <= tile.location.y + 1f)
                {
                    inside = true;
                    break;
                }
            }
            if (!inside)
            {
                warnings.Add(qc.sectionName + ": Spawn/MPlace position (" + qc.location.x + ", " + qc.location.y + ") is outside placed tiles.");
            }
        }
    }

    private static void CheckInfiniteEventCycles(QuestData qd, List<string> warnings)
    {
        HashSet<string> visited = new HashSet<string>();
        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Event start = qc as QuestData.Event;
            if (start == null || visited.Contains(start.sectionName)) continue;

            HashSet<string> stack = new HashSet<string>();
            QuestData.Event cur = start;
            while (cur != null && !cur.display && (cur.tests == null || cur.tests.VarTestsComponents.Count == 0))
            {
                if (stack.Contains(cur.sectionName))
                {
                    warnings.Add(cur.sectionName + ": Infinite display=false event cycle with no vartests guard.");
                    break;
                }
                if (visited.Contains(cur.sectionName)) break;
                visited.Add(cur.sectionName);
                stack.Add(cur.sectionName);

                if (cur.buttons == null || cur.buttons.Count == 0 || cur.buttons[0].EventNames == null || cur.buttons[0].EventNames.Count == 0)
                    break;
                qd.components.TryGetValue(cur.buttons[0].EventNames[0], out QuestData.QuestComponent nextQc);
                cur = nextQc as QuestData.Event;
            }
        }
    }

    private static void CheckGraphConnectedness(QuestData qd, Dictionary<string, TileSideData> sideMap, List<string> warnings)
    {
        // 1. Event-graph reachability from EventStart, triggered events, and QItem inspect hooks
        Queue<string> queue = new Queue<string>();
        HashSet<string> reachable = new HashSet<string>();

        if (qd.components.ContainsKey("EventStart"))
        {
            queue.Enqueue("EventStart");
            reachable.Add("EventStart");
        }
        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Event ev = qc as QuestData.Event;
            if (ev != null && !string.IsNullOrEmpty(ev.trigger) && reachable.Add(ev.sectionName))
                queue.Enqueue(ev.sectionName);

            QuestData.QItem qi = qc as QuestData.QItem;
            if (qi != null && !string.IsNullOrEmpty(qi.inspect) && qd.components.ContainsKey(qi.inspect) && reachable.Add(qi.inspect))
                queue.Enqueue(qi.inspect);
        }

        if (reachable.Count > 0)
        {
            while (queue.Count > 0)
            {
                if (!qd.components.TryGetValue(queue.Dequeue(), out QuestData.QuestComponent qc)) continue;
                QuestData.Event ev = qc as QuestData.Event;
                if (ev == null) continue;

                foreach (string added in ev.addComponents)
                {
                    if (qd.components.ContainsKey(added) && reachable.Add(added))
                        queue.Enqueue(added);
                }
                if (ev.buttons != null)
                {
                    foreach (QuestButtonData btn in ev.buttons)
                    {
                        if (btn.EventNames == null) continue;
                        foreach (string target in btn.EventNames)
                        {
                            if (qd.components.ContainsKey(target) && reachable.Add(target))
                                queue.Enqueue(target);
                        }
                    }
                }
            }

            foreach (QuestData.QuestComponent qc in qd.components.Values)
            {
                if (qc is QuestData.Tile && !reachable.Contains(qc.sectionName))
                {
                    warnings.Add(qc.sectionName + ": Tile is unreachable from EventStart/triggers (disconnected graph).");
                }
            }
        }

        // 2. Spatial tile-island connectedness (touching/overlapping tiles)
        List<QuestData.Tile> tiles = new List<QuestData.Tile>();
        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            QuestData.Tile t = qc as QuestData.Tile;
            if (t != null && t.locationSpecified) tiles.Add(t);
        }
        if (tiles.Count < 2) return;

        bool[] seen = new bool[tiles.Count];
        Queue<int> sq = new Queue<int>();
        seen[0] = true;
        sq.Enqueue(0);
        int count = 0;
        while (sq.Count > 0)
        {
            int idx = sq.Dequeue();
            count++;
            QuestData.Tile a = tiles[idx];
            Vector2 szA = GetTileSize(a, sideMap);
            for (int j = 0; j < tiles.Count; j++)
            {
                if (seen[j]) continue;
                QuestData.Tile b = tiles[j];
                Vector2 szB = GetTileSize(b, sideMap);
                bool xTouch = a.location.x <= b.location.x + szB.x + 0.5f && b.location.x <= a.location.x + szA.x + 0.5f;
                bool yTouch = a.location.y >= b.location.y - szB.y - 0.5f && b.location.y >= a.location.y - szA.y - 0.5f;
                if (xTouch && yTouch)
                {
                    seen[j] = true;
                    sq.Enqueue(j);
                }
            }
        }

        if (count < tiles.Count)
        {
            for (int i = 0; i < tiles.Count; i++)
            {
                if (!seen[i])
                    warnings.Add(tiles[i].sectionName + ": Spatial tile island is disconnected from " + tiles[0].sectionName + ".");
            }
        }
    }

    private static void CheckDanglingDoorways(QuestData qd, Dictionary<string, TileSideData> sideMap, List<string> warnings)
    {
        List<QuestData.Tile> tiles = new List<QuestData.Tile>();
        List<Vector2> sealPoints = new List<Vector2>();
        foreach (QuestData.QuestComponent qc in qd.components.Values)
        {
            if (qc is QuestData.Tile tile && tile.locationSpecified)
            {
                tiles.Add(tile);
            }
            else if (qc is QuestData.Token tok && tok.locationSpecified)
            {
                string tname = tok.tokenName ?? "";
                if (tname.StartsWith("TokenWall", StringComparison.OrdinalIgnoreCase) ||
                    tname.StartsWith("TokenDoor", StringComparison.OrdinalIgnoreCase) ||
                    tname.StartsWith("TokenExplore", StringComparison.OrdinalIgnoreCase) ||
                    tname.StartsWith("TokenSight", StringComparison.OrdinalIgnoreCase) ||
                    tname.StartsWith("TokenSecret", StringComparison.OrdinalIgnoreCase))
                {
                    sealPoints.Add(tok.location);
                }
            }
        }
        if (tiles.Count == 0 || sideMap == null) return;

        foreach (QuestData.Tile tile in tiles)
        {
            if (string.IsNullOrEmpty(tile.tileSideName) || !sideMap.TryGetValue(tile.tileSideName, out TileSideData side)) continue;
            if (side.doors == null || side.doors.Length == 0) continue;

            Vector2 unrotSize = side.gridSize.x > 0f && side.gridSize.y > 0f
                ? side.gridSize * 3.5f
                : side.GetWorldSize(0);
            float rad = tile.rotation * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);

            foreach (string entry in side.doors)
            {
                string[] parts = entry.Split(':');
                string edge = parts[0].Trim().ToUpperInvariant();
                float offset = 1.75f;
                if (parts.Length > 1)
                {
                    float.TryParse(parts[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out offset);
                }

                float lx, ly, nx, ny;
                if (edge == "N") { lx = offset; ly = 0f; nx = 0f; ny = 1f; }
                else if (edge == "S") { lx = offset; ly = -unrotSize.y; nx = 0f; ny = -1f; }
                else if (edge == "W") { lx = 0f; ly = -offset; nx = -1f; ny = 0f; }
                else if (edge == "E") { lx = unrotSize.x; ly = -offset; nx = 1f; ny = 0f; }
                else continue;

                Vector2 doorPos = new Vector2(
                    tile.location.x + lx * cos - ly * sin,
                    tile.location.y + lx * sin + ly * cos);
                Vector2 normal = new Vector2(nx * cos - ny * sin, nx * sin + ny * cos);
                Vector2 probe = doorPos + normal * 0.5f;

                bool connectsTile = false;
                foreach (QuestData.Tile other in tiles)
                {
                    if (ReferenceEquals(other, tile)) continue;
                    Vector2 sz = GetTileSize(other, sideMap);
                    Vector2 minMax = GetRotatedBoundsMinMax(other.location, sz, other.rotation);
                    if (probe.x >= minMax.x - 0.25f && probe.x <= minMax.y + 0.25f &&
                        probe.y >= other.location.y - sz.y - 0.25f && probe.y <= other.location.y + 0.25f)
                    {
                        // Check exact rotated bounds
                        Rect rb = GetRotatedRect(other.location, other, sideMap);
                        if (probe.x >= rb.xMin - 0.25f && probe.x <= rb.xMax + 0.25f &&
                            probe.y >= rb.yMin - 0.25f && probe.y <= rb.yMax + 0.25f)
                        {
                            connectsTile = true;
                            break;
                        }
                    }
                }
                if (connectsTile) continue;

                bool sealedByToken = false;
                foreach (Vector2 sp in sealPoints)
                {
                    if (Vector2.Distance(sp, doorPos) <= 1.25f)
                    {
                        sealedByToken = true;
                        break;
                    }
                }
                if (!sealedByToken)
                {
                    warnings.Add(string.Format(
                        System.Globalization.CultureInfo.InvariantCulture,
                        "{0}: Doorway '{1}' at ({2:0.##}, {3:0.##}) goes nowhere (no adjacent tile or wall/door token).",
                        tile.sectionName, entry, doorPos.x, doorPos.y));
                }
            }
        }
    }

    private static Rect GetRotatedRect(Vector2 loc, QuestData.Tile tile, Dictionary<string, TileSideData> sideMap)
    {
        Vector2 unrot = sideMap.TryGetValue(tile.tileSideName, out TileSideData side) && side.gridSize.x > 0f && side.gridSize.y > 0f
            ? side.gridSize * 3.5f
            : new Vector2(7f, 7f);
        int rot = ((tile.rotation % 360) + 360) % 360;
        if (rot == 90) return new Rect(loc.x, loc.y, unrot.y, unrot.x);
        if (rot == 180) return new Rect(loc.x - unrot.x, loc.y, unrot.x, unrot.y);
        if (rot == 270) return new Rect(loc.x - unrot.y, loc.y - unrot.x, unrot.y, unrot.x);
        return new Rect(loc.x, loc.y - unrot.y, unrot.x, unrot.y);
    }

    private static Vector2 GetRotatedBoundsMinMax(Vector2 loc, Vector2 size, int rotation)
    {
        return new Vector2(loc.x - size.x, loc.x + size.x);
    }
}
