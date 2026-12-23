using System.Collections.Generic;
using System.Linq;

namespace Downstream.RoomBuilder;

internal enum PipeKind { Exit, Den, ScavengerHole }

/// <summary>A pipe in a wall. It starts at the opening and runs to the far end.</summary>
internal sealed class Pipe
{
    public PipeKind Kind;
    /// <summary>The room an exit leads to.</summary>
    public string Target = "";
    public List<(int X, int Y)> Path = new();
    public (int X, int Y) Mouth => Path[0];
    public (int X, int Y) End => Path[Path.Count - 1];
}

/// <summary>A room on a grid of 20-pixel tiles. (0, 0) is the bottom left, as in the game.</summary>
internal sealed class Layout
{
    public readonly string Name;
    public readonly int Width;
    public readonly int Height;
    public readonly bool[,] Solid;
    public readonly bool[,] VerticalPole;
    public readonly bool[,] HorizontalPole;
    /// <summary>Open tiles cut in half by a ramp. The game works out which way each one faces from the solid tiles beside it.</summary>
    public readonly bool[,] Slope;
    /// <summary>A back wall behind open tiles, which slugcats can't use but which shows in the art.</summary>
    public readonly bool[,] Backing;
    public readonly List<Pipe> Pipes = new();
    public readonly List<(int X, int Y)> Cameras = new();
    public readonly List<(int X, int Y)> Spears = new();
    /// <summary>Lines for the room's settings file, already in the game's format.</summary>
    public readonly List<string> Placed = new();
    /// <summary>The row the water reaches, or -1 for none.</summary>
    public int WaterLevel = -1;
    /// <summary>Whether creatures can leave past the edges of the room.</summary>
    public bool OpenBorder;
    public bool Shelter;
    public bool Gate;

    public Layout(string name, int width, int height)
    {
        Name = name;
        Width = width;
        Height = height;
        Solid = new bool[width, height];
        VerticalPole = new bool[width, height];
        HorizontalPole = new bool[width, height];
        Backing = new bool[width, height];
        Slope = new bool[width, height];
    }

    /// <summary>Fills a rectangle. All four edges are included.</summary>
    public void Fill(bool[,] layer, int left, int bottom, int right, int top, bool value = true)
    {
        for (int x = left; x <= right; x++)
            for (int y = bottom; y <= top; y++)
                layer[x, y] = value;
    }

    public Layout Carve(int left, int bottom, int right, int top)
    {
        Fill(Solid, left, bottom, right, top, false);
        Fill(Backing, left, bottom, right, top);
        return this;
    }

    public Layout Block(int left, int bottom, int right, int top)
    {
        Fill(Solid, left, bottom, right, top);
        return this;
    }

    /// <summary>A floating ledge with a tapered underside.</summary>
    public Layout Ledge(int left, int bottom, int right, int top)
    {
        Block(left, bottom, right, top);
        for (int step = 1; step <= 2 && right - left > step * 8; step++) Block(left + step * 3, bottom - step, right - step * 3, bottom - step);
        return this;
    }

    /// <summary>Fills inside corners with ramps of varying size, so rooms look worn down rather than cut out with a ruler.</summary>
    public void Soften(int largest)
    {
        foreach (int up in new[] { 1, -1 })
            foreach (int side in new[] { 1, -1 })
                for (int x = 1; x < Width - 1; x++)
                    for (int y = 1; y < Height - 1; y++)
                    {
                        if (!IsOpen(x, y) || !Solid[x + side, y] || !Solid[x, y - up]) continue;
                        int wanted = 1 + (x * 7 + y * 13) % largest;
                        for (int size = wanted; size > 0; size--)
                            if (TryRamp(x, y, side, up, size)) break;
                    }
    }

    /// <summary>Fills the corner at (x, y), against a wall on one side and a floor or ceiling on the other.</summary>
    private bool TryRamp(int x, int y, int side, int up, int size)
    {
        // Leave room to walk past, and keep clear of anything that has to stay reachable.
        for (int i = -3; i < size; i++)
            for (int j = 0; j < size + 3; j++)
            {
                int tx = x - side * (size - 1 - i), ty = y + up * j;
                bool inside = i >= 0 && j < size;
                if (tx < 0 || ty < 0 || tx >= Width || ty >= Height) return false;
                if (inside && !IsOpen(tx, ty)) return false;
                if (inside && j == 0 && !Solid[tx, ty - up]) return false;
                if (inside && i == size - 1 && !Solid[tx + side, ty]) return false;
                if (inside && (VerticalPole[tx, ty] || HorizontalPole[tx, ty])) return false;
                if (inside && Used.Contains((tx, ty))) return false;
                if (Pipes.Any(p => p.Mouth == (tx, ty) || p.Mouth == (tx + side, ty))) return false;
            }
        // The slope needs open air above its upper end.
        if (Solid[x, y + up * size]) return false;
        for (int i = 0; i < size; i++)
            for (int j = 0; j <= i; j++)
            {
                int tx = x - side * (size - 1 - i), ty = y + up * j;
                if (j == i) Slope[tx, ty] = true;
                else Solid[tx, ty] = true;
            }
        return true;
    }

    private bool IsOpen(int x, int y) => !Solid[x, y] && !Slope[x, y];

    /// <summary>Tiles that hold an item, and so must stay as they are.</summary>
    private readonly HashSet<(int X, int Y)> Used = new();

    public void AddPipe(PipeKind kind, string target, int x, int y, int stepX, int stepY, int length) => Pipes.Add(new Pipe
    {
        Kind = kind,
        Target = target,
        Path = Enumerable.Range(0, length).Select(i => (x + stepX * i, y + stepY * i)).ToList(),
    });

    /// <summary>The game numbers exits, then dens, then scavenger holes, each from the top left, by where the pipe ends.</summary>
    public List<Pipe> NumberedPipes() => Pipes.OrderBy(p => p.Kind).ThenByDescending(p => p.End.Y).ThenBy(p => p.End.X).ToList();

    public void Place(string type, int x, int y, string data = "")
    {
        Used.Add((x, y));
        Placed.Add($"{type}><{x * 20 + 10}><{y * 20 + 10}><{data}");
    }

    public void PlaceSpear(int x, int y)
    {
        Used.Add((x, y));
        Spears.Add((x, y));
    }

    /// <summary>Stops just inside the last tile, because the game includes whichever tile the corner is in.</summary>
    public void PlaceUpdraft(int left, int bottom, int right, int top) =>
        Placed.Add($"DownstreamUpdraft><{left * 20 + 1}><{bottom * 20 + 1}><{(right - left + 1) * 20 - 2}~{(top - bottom + 1) * 20 - 2}");

    /// <summary>Outside the room counts as the nearest tile inside it, which is also how the game treats it.</summary>
    public static bool At(bool[,] layer, int x, int y)
    {
        int width = layer.GetLength(0), height = layer.GetLength(1);
        return layer[x < 0 ? 0 : x >= width ? width - 1 : x, y < 0 ? 0 : y >= height ? height - 1 : y];
    }
}
