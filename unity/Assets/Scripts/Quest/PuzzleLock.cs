using System;
using System.Collections.Generic;
using System.Text;

/// <summary>6x6 Klotski / sliding-block lock puzzle where block 0 (key) must reach x=4 on row 2.</summary>
public class PuzzleLock : Puzzle
{
    public const int GridSize = 6;
    public const int ExitRow = 2;

    public struct Block
    {
        public int x;
        public int y;
        public int len;
        public bool horizontal;
    }

    public List<Block> blocks = new List<Block>();

    public PuzzleLock(int level)
    {
        // Guaranteed solvable preset layouts scaling with puzzle level
        blocks.Add(new Block { x = 0, y = ExitRow, len = 2, horizontal = true });
        blocks.Add(new Block { x = 2, y = 1, len = 2, horizontal = false });
        blocks.Add(new Block { x = 3, y = 0, len = 3, horizontal = false });
        if (level >= 2)
        {
            blocks.Add(new Block { x = 2, y = 3, len = 2, horizontal = true });
            blocks.Add(new Block { x = 4, y = 2, len = 2, horizontal = false });
        }
        if (level >= 3)
        {
            blocks.Add(new Block { x = 0, y = 0, len = 2, horizontal = false });
            blocks.Add(new Block { x = 3, y = 4, len = 3, horizontal = true });
        }
    }

    public PuzzleLock(Dictionary<string, string> data)
    {
        if (data.TryGetValue("blocks", out string raw) && !string.IsNullOrEmpty(raw))
        {
            foreach (string item in raw.Split(';'))
            {
                string[] p = item.Split(',');
                if (p.Length == 4 &&
                    int.TryParse(p[0], out int x) &&
                    int.TryParse(p[1], out int y) &&
                    int.TryParse(p[2], out int len) &&
                    bool.TryParse(p[3], out bool horiz))
                {
                    blocks.Add(new Block { x = x, y = y, len = len, horizontal = horiz });
                }
            }
        }
        if (blocks.Count == 0)
        {
            blocks.Add(new Block { x = 0, y = ExitRow, len = 2, horizontal = true });
        }
    }

    public bool CanMove(int index, int delta)
    {
        if (index < 0 || index >= blocks.Count || (delta != -1 && delta != 1)) return false;
        Block b = blocks[index];
        int nx = b.horizontal ? b.x + delta : b.x;
        int ny = b.horizontal ? b.y : b.y + delta;

        if (nx < 0 || ny < 0) return false;
        if (b.horizontal && nx + b.len > GridSize) return false;
        if (!b.horizontal && ny + b.len > GridSize) return false;

        for (int i = 0; i < blocks.Count; i++)
        {
            if (i == index) continue;
            if (Overlaps(nx, ny, b.len, b.horizontal, blocks[i])) return false;
        }
        return true;
    }

    public bool MoveBlock(int index, int delta)
    {
        if (!CanMove(index, delta)) return false;
        Block b = blocks[index];
        if (b.horizontal) b.x += delta;
        else b.y += delta;
        blocks[index] = b;
        return true;
    }

    private static bool Overlaps(int ax, int ay, int alen, bool aHoriz, Block b)
    {
        for (int i = 0; i < alen; i++)
        {
            int cx = aHoriz ? ax + i : ax;
            int cy = aHoriz ? ay : ay + i;
            for (int j = 0; j < b.len; j++)
            {
                int bx = b.horizontal ? b.x + j : b.x;
                int by = b.horizontal ? b.y : b.y + j;
                if (cx == bx && cy == by) return true;
            }
        }
        return false;
    }

    public bool Solved()
    {
        return blocks.Count > 0 && blocks[0].x >= GridSize - blocks[0].len && blocks[0].y == ExitRow;
    }

    override public string ToString(string id)
    {
        string nl = Environment.NewLine;
        var sb = new StringBuilder();
        sb.Append("[PuzzleLock").Append(id).Append("]").Append(nl);
        sb.Append("blocks=");
        for (int i = 0; i < blocks.Count; i++)
        {
            if (i > 0) sb.Append(";");
            Block b = blocks[i];
            sb.Append(b.x).Append(",").Append(b.y).Append(",").Append(b.len).Append(",").Append(b.horizontal);
        }
        sb.Append(nl);
        return sb.ToString();
    }
}
