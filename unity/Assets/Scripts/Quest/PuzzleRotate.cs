using System;
using System.Collections.Generic;
using System.Text;

/// <summary>Rotating-dial alignment puzzle where all dials must align to 0.</summary>
public class PuzzleRotate : Puzzle
{
    public int dialCount;
    public int segments;
    public bool linked;
    public int[] positions;

    public PuzzleRotate(int level, int altLevel, System.Random rng = null)
    {
        dialCount = Math.Max(3, Math.Min(6, level + 2));
        segments = Math.Max(4, Math.Min(8, altLevel > 0 ? altLevel : 4));
        linked = level >= 3;
        positions = new int[dialCount];

        System.Random rand = rng ?? new System.Random();
        // Scramble from solved state using valid moves so puzzle is always solvable
        for (int s = 0; s < dialCount * 2; s++)
        {
            RotateDial(rand.Next(dialCount));
        }
        if (Solved())
        {
            RotateDial(0);
        }
    }

    public PuzzleRotate(Dictionary<string, string> data)
    {
        dialCount = 3;
        segments = 4;
        if (data.TryGetValue("dials", out string d)) int.TryParse(d, out dialCount);
        if (data.TryGetValue("segments", out string s)) int.TryParse(s, out segments);
        if (data.TryGetValue("linked", out string l)) bool.TryParse(l, out linked);
        positions = new int[dialCount];
        if (data.TryGetValue("positions", out string p) && !string.IsNullOrEmpty(p))
        {
            string[] parts = p.Split(',');
            for (int i = 0; i < dialCount && i < parts.Length; i++)
            {
                int.TryParse(parts[i], out positions[i]);
            }
        }
    }

    public void RotateDial(int index)
    {
        if (index < 0 || index >= dialCount) return;
        positions[index] = (positions[index] + 1) % segments;
        if (linked)
        {
            int next = (index + 1) % dialCount;
            positions[next] = (positions[next] + 1) % segments;
        }
    }

    public bool Solved()
    {
        for (int i = 0; i < dialCount; i++)
        {
            if (positions[i] != 0) return false;
        }
        return true;
    }

    override public string ToString(string id)
    {
        string nl = Environment.NewLine;
        var sb = new StringBuilder();
        sb.Append("[PuzzleRotate").Append(id).Append("]").Append(nl);
        sb.Append("dials=").Append(dialCount).Append(nl);
        sb.Append("segments=").Append(segments).Append(nl);
        sb.Append("linked=").Append(linked).Append(nl);
        sb.Append("positions=").Append(string.Join(",", positions)).Append(nl);
        return sb.ToString();
    }
}
