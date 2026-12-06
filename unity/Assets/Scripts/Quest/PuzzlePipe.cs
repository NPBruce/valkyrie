using System;
using System.Collections.Generic;
using System.Text;

/// <summary>Rotatable grid pipe-connection puzzle from (0,0) West to (size-1,size-1) East.</summary>
public class PuzzlePipe : Puzzle
{
    public const int N = 1;
    public const int E = 2;
    public const int S = 4;
    public const int W = 8;

    public int size;
    public int[] baseMasks;
    public int[] rotations;

    public PuzzlePipe(int level, System.Random rng = null)
    {
        size = level >= 3 ? 4 : 3;
        baseMasks = new int[size * size];
        rotations = new int[size * size];
        System.Random rand = rng ?? new System.Random();

        // Carve a guaranteed solvable monotonic path from (0,0) to (size-1,size-1)
        int r = 0, c = 0;
        baseMasks[0] |= W;
        while (r < size - 1 || c < size - 1)
        {
            bool goRight = (c < size - 1) && (r == size - 1 || rand.Next(2) == 0);
            if (goRight)
            {
                baseMasks[r * size + c] |= E;
                c++;
                baseMasks[r * size + c] |= W;
            }
            else
            {
                baseMasks[r * size + c] |= S;
                r++;
                baseMasks[r * size + c] |= N;
            }
        }
        baseMasks[size * size - 1] |= E;

        // Fill remaining non-path cells with bent/straight pipes
        int[] defaults = { N | S, N | E, N | E | S };
        for (int i = 0; i < baseMasks.Length; i++)
        {
            if (baseMasks[i] == 0)
            {
                baseMasks[i] = defaults[rand.Next(defaults.Length)];
            }
        }

        // Scramble rotations while ensuring puzzle does not start already solved
        for (int i = 0; i < rotations.Length; i++)
        {
            rotations[i] = rand.Next(4);
        }
        if (Solved())
        {
            rotations[0] = (rotations[0] + 1) % 4;
        }
    }

    public PuzzlePipe(Dictionary<string, string> data)
    {
        size = 3;
        if (data.TryGetValue("size", out string sizeStr)) int.TryParse(sizeStr, out size);
        baseMasks = ParseIntArray(data.ContainsKey("masks") ? data["masks"] : "", size * size);
        rotations = ParseIntArray(data.ContainsKey("rotations") ? data["rotations"] : "", size * size);
    }

    private static int[] ParseIntArray(string csv, int len)
    {
        int[] arr = new int[len];
        if (string.IsNullOrEmpty(csv)) return arr;
        string[] parts = csv.Split(',');
        for (int i = 0; i < len && i < parts.Length; i++) int.TryParse(parts[i], out arr[i]);
        return arr;
    }

    public int GetEffectiveMask(int r, int c)
    {
        int idx = r * size + c;
        int m = baseMasks[idx];
        int rot = ((rotations[idx] % 4) + 4) % 4;
        for (int i = 0; i < rot; i++)
        {
            int next = 0;
            if ((m & N) != 0) next |= E;
            if ((m & E) != 0) next |= S;
            if ((m & S) != 0) next |= W;
            if ((m & W) != 0) next |= N;
            m = next;
        }
        return m;
    }

    public void Rotate(int r, int c)
    {
        int idx = r * size + c;
        rotations[idx] = (rotations[idx] + 1) % 4;
    }

    public bool[] GetConnectedCells()
    {
        bool[] visited = new bool[size * size];
        if ((GetEffectiveMask(0, 0) & W) == 0) return visited;

        Queue<int> q = new Queue<int>();
        visited[0] = true;
        q.Enqueue(0);

        while (q.Count > 0)
        {
            int idx = q.Dequeue();
            int r = idx / size;
            int c = idx % size;
            int m = GetEffectiveMask(r, c);

            if ((m & N) != 0 && r > 0 && !visited[(r - 1) * size + c] && (GetEffectiveMask(r - 1, c) & S) != 0)
            {
                visited[(r - 1) * size + c] = true;
                q.Enqueue((r - 1) * size + c);
            }
            if ((m & S) != 0 && r < size - 1 && !visited[(r + 1) * size + c] && (GetEffectiveMask(r + 1, c) & N) != 0)
            {
                visited[(r + 1) * size + c] = true;
                q.Enqueue((r + 1) * size + c);
            }
            if ((m & W) != 0 && c > 0 && !visited[r * size + c - 1] && (GetEffectiveMask(r, c - 1) & E) != 0)
            {
                visited[r * size + c - 1] = true;
                q.Enqueue(r * size + c - 1);
            }
            if ((m & E) != 0 && c < size - 1 && !visited[r * size + c + 1] && (GetEffectiveMask(r, c + 1) & W) != 0)
            {
                visited[r * size + c + 1] = true;
                q.Enqueue(r * size + c + 1);
            }
        }
        return visited;
    }

    public bool Solved()
    {
        bool[] conn = GetConnectedCells();
        return conn[size * size - 1] && (GetEffectiveMask(size - 1, size - 1) & E) != 0;
    }

    override public string ToString(string id)
    {
        string nl = Environment.NewLine;
        var sb = new StringBuilder();
        sb.Append("[PuzzlePipe").Append(id).Append("]").Append(nl);
        sb.Append("size=").Append(size).Append(nl);
        sb.Append("masks=").Append(string.Join(",", baseMasks)).Append(nl);
        sb.Append("rotations=").Append(string.Join(",", rotations)).Append(nl);
        return sb.ToString();
    }
}
