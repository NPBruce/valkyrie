using System.Collections.Generic;
using Assets.Scripts.Content;

/// <summary>
/// Pure graph model for scenario event flow and visual validation overlay.
/// </summary>
public class ScenarioGraphModel
{
    public enum NodeHealth
    {
        Healthy,
        DeadEnd,
        Warning,
        Unreachable
    }

    public class Node
    {
        public string id;
        public string typeName;
        public int depth = -1;
        public int row = 0;
        public NodeHealth health = NodeHealth.Unreachable;
        public List<string> targets = new List<string>();
        public List<string> missingTargets = new List<string>();
    }

    public readonly Dictionary<string, Node> nodes = new Dictionary<string, Node>();
    public readonly List<Node> orderedNodes = new List<Node>();
    public int unreachableCount = 0;
    public int brokenLinkCount = 0;
    public int maxDepth = 0;

    public static ScenarioGraphModel Build(QuestData qd)
    {
        return Build(qd != null ? qd.components : null);
    }

    public static ScenarioGraphModel Build(Dictionary<string, QuestData.QuestComponent> components)
    {
        var model = new ScenarioGraphModel();
        if (components == null) return model;

        foreach (KeyValuePair<string, QuestData.QuestComponent> kv in components)
        {
            QuestData.Event ev = kv.Value as QuestData.Event;
            if (ev == null) continue;

            var node = new Node
            {
                id = kv.Key,
                typeName = ev.typeDynamic ?? "Event"
            };

            if (ev.buttons != null)
            {
                foreach (QuestButtonData btn in ev.buttons)
                {
                    if (btn.EventNames == null) continue;
                    foreach (string target in btn.EventNames)
                    {
                        if (!string.IsNullOrEmpty(target) && !node.targets.Contains(target))
                        {
                            node.targets.Add(target);
                        }
                    }
                }
            }

            if (ev.addComponents != null)
            {
                foreach (string comp in ev.addComponents)
                {
                    if (!string.IsNullOrEmpty(comp) && components.ContainsKey(comp) &&
                        components[comp] is QuestData.Event && !node.targets.Contains(comp))
                    {
                        node.targets.Add(comp);
                    }
                }
            }

            model.nodes[node.id] = node;
            model.orderedNodes.Add(node);
        }

        // Check missing target references
        foreach (Node node in model.orderedNodes)
        {
            foreach (string target in node.targets)
            {
                if (!components.ContainsKey(target))
                {
                    node.missingTargets.Add(target);
                    model.brokenLinkCount++;
                }
            }
        }

        // BFS from EventStart (or any Event*Start if EventStart is absent)
        var queue = new Queue<string>();
        if (model.nodes.ContainsKey("EventStart"))
        {
            model.nodes["EventStart"].depth = 0;
            queue.Enqueue("EventStart");
        }
        else if (model.orderedNodes.Count > 0)
        {
            model.orderedNodes[0].depth = 0;
            queue.Enqueue(model.orderedNodes[0].id);
        }

        while (queue.Count > 0)
        {
            string curId = queue.Dequeue();
            Node cur = model.nodes[curId];
            if (cur.depth > model.maxDepth) model.maxDepth = cur.depth;

            foreach (string target in cur.targets)
            {
                if (model.nodes.TryGetValue(target, out Node next) && next.depth < 0)
                {
                    next.depth = cur.depth + 1;
                    queue.Enqueue(target);
                }
            }
        }

        // Assign row per depth layer and compute health
        var layerRows = new Dictionary<int, int>();
        foreach (Node node in model.orderedNodes)
        {
            int col = node.depth >= 0 ? node.depth : model.maxDepth + 1;
            int row = layerRows.ContainsKey(col) ? layerRows[col] : 0;
            node.row = row;
            layerRows[col] = row + 1;

            if (node.depth < 0)
            {
                node.health = NodeHealth.Unreachable;
                model.unreachableCount++;
            }
            else if (node.missingTargets.Count > 0)
            {
                node.health = NodeHealth.Warning;
            }
            else if (node.targets.Count == 0)
            {
                node.health = NodeHealth.DeadEnd;
            }
            else
            {
                node.health = NodeHealth.Healthy;
            }
        }

        return model;
    }
}
