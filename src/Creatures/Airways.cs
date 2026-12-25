using System;
using System.Collections.Generic;
using System.Linq;
using RWCustom;

namespace Downstream.Creatures;

/// <summary>What a glider needs to know about a room: where the air rises, which ledges it can pass, and the way through the open air. Everything is in tiles.</summary>
internal sealed class Airways
{
    /// <summary>Rising air, with all four edges included.</summary>
    public readonly struct Column
    {
        public readonly int Left, Bottom, Right, Top;
        public Column(int left, int bottom, int right, int top) => (Left, Bottom, Right, Top) = (left, bottom, right, top);
        public int Middle => (Left + Right) / 2;
    }

    // How far to the side it will go for a ledge.
    private const int Range = 45;

    // Going through a gap that would brush its wings is like going this much further.
    private const float Tight = 12f;

    public const float NoWay = float.MaxValue;

    private readonly int width, height;
    private readonly byte[,] space;

    public Column[] Columns { get; }

    /// <summary>Where it can pass over a ledge, a little higher than a slugcat standing there.</summary>
    public List<IntVector2> Ledges { get; } = new();

    /// <param name="shut">Tiles that can't be flown through.</param>
    /// <param name="footing">Tiles that can be stood on.</param>
    public Airways(bool[,] shut, bool[,] footing, IEnumerable<Column> columns)
    {
        width = shut.GetLength(0);
        height = shut.GetLength(1);
        Columns = columns.ToArray();
        space = new byte[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                if (!shut[x, y]) space[x, y] = Clear(shut, x, y) ? (byte)2 : (byte)1;

        for (int y = 1; y < height - 3; y++)
        {
            int start = -1;
            for (int x = 0; x <= width; x++)
            {
                bool stand = x < width && footing[x, y - 1] && !shut[x, y];
                if (stand && start < 0) start = x;
                if (stand || start < 0) continue;
                // One place on a short ledge, and several along a long one.
                int length = x - start, places = Math.Max(1, length / 9);
                for (int i = 0; length >= 3 && i < places; i++)
                {
                    var over = new IntVector2(start + length * (2 * i + 1) / (2 * places), y + 2);
                    if (space[over.x, over.y] == 2) Ledges.Add(over);
                }
                start = -1;
            }
        }
    }

    private bool Clear(bool[,] shut, int x, int y)
    {
        // Two tiles from the edge of the room, so that it never flies out of it.
        if (x < 3 || x >= width - 3 || y < 4 || y >= height - 2) return false;
        for (int dx = -2; dx <= 2; dx++)
            for (int dy = -1; dy <= 1; dy++)
                if (shut[x + dx, y + dy]) return false;
        return true;
    }

    public bool Inside(IntVector2 at) => at.x >= 0 && at.y >= 0 && at.x < width && at.y < height;

    /// <summary>The ledges it can glide to from the top of this column, or from any height in it up to there.</summary>
    /// <param name="side">-1 for only the left, 1 for only the right, 0 for both.</param>
    public List<IntVector2> From(Column column, int side = 0) =>
        Ledges.Where(l => Math.Abs(l.x - column.Middle) <= Range && (side == 0 || Math.Sign(l.x - column.Middle) == side)
            && Soaring.Needed(l.x - column.Middle, l.y) <= column.Top - 6 && l.y > column.Bottom).ToList();

    /// <summary>The ledges it can glide to from here.</summary>
    public List<IntVector2> Below(IntVector2 from, int side) =>
        Ledges.Where(l => Math.Sign(l.x - from.x) == side && Math.Abs(l.x - from.x) is >= 5 and <= Range && Soaring.Needed(l.x - from.x, l.y) <= from.y + 1).ToList();

    /// <summary>Where it would come into this column from here, or null if that is above it.</summary>
    public IntVector2? Into(Column column, IntVector2 from)
    {
        int y = Math.Min((int)(from.y - Math.Abs(column.Middle - from.x) / Soaring.Slope), column.Top - 12);
        return y < column.Bottom + 1 || y < 4 ? null : new IntVector2(column.Middle, y);
    }

    /// <summary>How far every tile is from this one through the open air, or <see cref="NoWay"/>.</summary>
    public float[,] Way(IntVector2 to)
    {
        var far = new float[width, height];
        for (int x = 0; x < width; x++) for (int y = 0; y < height; y++) far[x, y] = NoWay;
        if (!Inside(to) || space[to.x, to.y] == 0) return far;

        // Each step costs a small whole number of tenths, so a ring of lists keeps them in order.
        const int most = (int)(14 * Tight) + 1;
        var ring = new List<IntVector2>[most];
        for (int i = 0; i < most; i++) ring[i] = new List<IntVector2>();
        far[to.x, to.y] = 0f;
        ring[0].Add(to);
        for (int now = 0, idle = 0; idle < most; now++)
        {
            List<IntVector2> here = ring[now % most];
            idle = here.Count == 0 ? idle + 1 : 0;
            foreach (IntVector2 at in here)
            {
                if ((int)far[at.x, at.y] != now) continue;
                for (int dx = -1; dx <= 1; dx++)
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        var next = new IntVector2(at.x + dx, at.y + dy);
                        if (dx == 0 && dy == 0 || !Inside(next) || space[next.x, next.y] == 0) continue;
                        bool across = dx != 0 && dy != 0;
                        if (across && (space[at.x + dx, at.y] == 0 || space[at.x, at.y + dy] == 0)) continue;
                        int cost = now + (int)((across ? 14 : 10) * (space[next.x, next.y] == 2 ? 1f : Tight));
                        if (cost >= far[next.x, next.y]) continue;
                        far[next.x, next.y] = cost;
                        ring[cost % most].Add(next);
                    }
            }
            here.Clear();
        }
        for (int x = 0; x < width; x++) for (int y = 0; y < height; y++) if (far[x, y] < NoWay) far[x, y] /= 10f;
        return far;
    }

    /// <summary>Whether a way is worth taking from here: it isn't cut off, and it isn't a long way round or a squeeze.</summary>
    public bool Easy(float[,] way, IntVector2 from, IntVector2 to)
    {
        int across = Math.Abs(from.x - to.x), up = Math.Abs(from.y - to.y);
        // The same measure as Way: a slanting step counts as 1.4. The rest is room for ordinary corners, however far it is.
        float direct = Math.Max(across, up) + 0.4f * Math.Min(across, up);
        return Inside(from) && way[from.x, from.y] < 22f + 1.25f * direct;
    }

    /// <summary>The furthest tile along the way that can be flown to in a straight line.</summary>
    public IntVector2 Ahead(float[,] way, IntVector2 from, int steps)
    {
        IntVector2 best = from, at = from;
        for (int i = 0; i < steps && way[at.x, at.y] > 0f; i++)
        {
            IntVector2 next = at;
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                    if (Inside(new IntVector2(at.x + dx, at.y + dy)) && way[at.x + dx, at.y + dy] < way[next.x, next.y]) next = new IntVector2(at.x + dx, at.y + dy);
            if (next == at) break;
            at = next;
            if (i > 0 && !Straight(from, at)) break;
            best = at;
        }
        return best;
    }

    private bool Straight(IntVector2 a, IntVector2 b)
    {
        int steps = 2 * Math.Max(Math.Abs(a.x - b.x), Math.Abs(a.y - b.y));
        // Where it is now may well be tight. What matters is that it doesn't get tighter.
        int least = Math.Min(space[a.x, a.y], space[b.x, b.y]);
        for (int i = 1; i < steps; i++)
            if (space[(int)Math.Round(a.x + (b.x - a.x) * i / (double)steps), (int)Math.Round(a.y + (b.y - a.y) * i / (double)steps)] < Math.Max(1, least)) return false;
        return true;
    }
}
