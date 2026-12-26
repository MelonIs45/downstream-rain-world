using System;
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
    public int Width { get; private set; }
    public readonly int Height;
    public bool[,] Solid { get; private set; }
    public bool[,] VerticalPole { get; private set; }
    public bool[,] HorizontalPole { get; private set; }
    /// <summary>Thin floors that can be jumped up through, and dropped through by holding down.</summary>
    public bool[,] Thin { get; private set; }
    /// <summary>Open tiles cut in half by a ramp. The game works out which way each one faces from the solid tiles beside it.</summary>
    public bool[,] Slope { get; private set; }
    /// <summary>A back wall behind open tiles, which slugcats can't use but which shows in the art.</summary>
    public bool[,] Backing { get; private set; }
    /// <summary>Solid tiles that are part of a cable, and so are drawn as one.</summary>
    public bool[,] Cable { get; private set; }
    /// <summary>What can be seen far off through open sky. Only for looks.</summary>
    public bool[,] Distant { get; private set; }
    /// <summary>Where running water starts. It falls from there to whatever is below.</summary>
    public readonly HashSet<(int X, int Y)> Falls = new();
    public readonly List<Pipe> Pipes = new();
    /// <summary>One for each whole picture's width of the room, side by side. Lights and loose things are shared out between these.</summary>
    public readonly List<(int X, int Y)> Cameras = new();
    /// <summary>
    /// The screens the game really gets. It moves on 171 pixels before the side of a screen, so neighbours have to overlap by twice that or more, as its own do.
    /// Each row keeps its ends, and the ones between are spread evenly.
    /// </summary>
    public List<(int X, int Y)> Views
    {
        get
        {
            // Its own rooms have them 1020 apart, and it looks for the player in the middle 1024 pixels.
            const int Apart = 1020, Tile = 20;
            var views = new List<(int X, int Y)>();
            int[][]? framed = Framing.Of(Name);
            int number = 0;
            foreach (var row in Cameras.GroupBy(c => c.Y).OrderBy(r => r.Key))
            {
                if (framed != null)
                {
                    foreach (int x in framed[number++]) views.Add((x, row.Key));
                    continue;
                }
                int left = row.Min(c => c.X), width = row.Max(c => c.X) - left, steps = (width + Apart - 1) / Apart;
                for (int i = 0; i <= steps; i++) views.Add((left + (steps == 0 ? 0 : (int)Math.Round(width * i / (double)(steps * Tile)) * Tile), row.Key));
            }
            return views;
        }
    }
    /// <summary>How far each screen is from the start of the journey (0) to the foot of the wall (1). Journey works these out.</summary>
    public readonly List<double> Progress = new();
    public readonly List<(int X, int Y)> Spears = new();
    /// <summary>Lines for the room's settings file, already in the game's format.</summary>
    public readonly List<string> Placed = new();
    /// <summary>The same, but only for the Heir.</summary>
    public readonly List<string> PlacedLater = new();
    /// <summary>The row the water reaches, or -1 for none.</summary>
    public int WaterLevel = -1;
    /// <summary>No loose rocks or spears.</summary>
    public bool Bare;
    /// <summary>How far each screen fades to the game's darkest slate, if any do. Lights show best in the dark.</summary>
    public double[]? Dusk;
    /// <summary>Whether creatures can leave past the edges of the room.</summary>
    public bool OpenBorder;
    public bool Shelter;
    /// <summary>For shelters: which side the door is on.</summary>
    public bool DoorOnLeft;
    public bool Gate;
    /// <summary>Out of reach of the rain.</summary>
    public bool Dry;
    /// <summary>Over the clouds, where the Forebear is safe from the rain. The Heir's cold reaches it all the same.</summary>
    public bool AboveRain;
    /// <summary>Deep enough that it never freezes.</summary>
    public bool Underground;
    /// <summary>What scavengers use the room for: SCAVOUTPOST for a toll, SCAVTRADER for a merchant, or nothing.</summary>
    public string Tag = "";

    public Layout(string name, int width, int height)
    {
        Name = name;
        Width = width;
        Height = height;
        Solid = new bool[width, height];
        VerticalPole = new bool[width, height];
        HorizontalPole = new bool[width, height];
        Thin = new bool[width, height];
        Backing = new bool[width, height];
        Slope = new bool[width, height];
        Cable = new bool[width, height];
        Distant = new bool[width, height];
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
        Fill(Slope, left, bottom, right, top, false);
        return this;
    }

    public Layout Block(int left, int bottom, int right, int top)
    {
        Fill(Solid, left, bottom, right, top);
        return this;
    }

    /// <summary>Lays a thin floor across open tiles. Its top is level with the top of the row it is in.</summary>
    public Layout Platform(int left, int right, int y)
    {
        for (int x = left; x <= right; x++)
        {
            if (Solid[x, y]) throw new InvalidOperationException($"{Name}: the platform at {x},{y} is inside a wall");
            Thin[x, y] = true;
            Slope[x, y] = false;
            Used.Add((x, y));
        }
        return this;
    }

    /// <summary>Cuts a passage along a line of points. Each point is the middle of its floor, and it is as wide and as tall as the size given.</summary>
    public Layout Way(int size, params (int X, int Y)[] points)
    {
        for (int i = 1; i < points.Length; i++)
        {
            int steps = Math.Max(Math.Abs(points[i].X - points[i - 1].X), Math.Abs(points[i].Y - points[i - 1].Y));
            for (int step = 0; step <= steps; step++)
            {
                int left = (int)Math.Round(points[i - 1].X + (points[i].X - points[i - 1].X) * step / (double)steps) - size / 2;
                int bottom = (int)Math.Round(points[i - 1].Y + (points[i].Y - points[i - 1].Y) * step / (double)steps);
                Carve(left, bottom, left + size - 1, bottom + size - 1);
            }
        }
        return this;
    }

    /// <summary>Opens the space between a floor line and a ceiling line. Each line is a set of points, joined up. The floor row is the first open one.</summary>
    public Layout Cave((int X, int Y)[] floor, (int X, int Y)[] ceiling)
    {
        for (int x = floor[0].X; x <= floor[floor.Length - 1].X; x++)
        {
            int bottom = Along(floor, x), top = Along(ceiling, x);
            if (top >= bottom) Carve(x, bottom, x, top);
        }
        return this;
    }

    /// <summary>The same, turned on its side: a left wall and a right wall, each written as (row, column).</summary>
    public Layout Chimney((int Y, int X)[] left, (int Y, int X)[] right)
    {
        for (int y = left[0].Y; y <= left[left.Length - 1].Y; y++) Carve(Along(left, y), y, Along(right, y), y);
        return this;
    }

    internal static int Along((int At, int Value)[] line, int at)
    {
        for (int i = 1; i < line.Length; i++)
            if (at <= line[i].At)
                return (int)Math.Round(line[i - 1].Value + (line[i].Value - line[i - 1].Value) * (at - line[i - 1].At) / (double)(line[i].At - line[i - 1].At));
        return line[line.Length - 1].Value;
    }

    /// <summary>Cuts a pipe into the first wall met when heading from an open tile in one direction.</summary>
    public void Door(PipeKind kind, string target, int x, int y, int stepX, int stepY, int length = 5)
    {
        y = OutOfGround(x, y);
        // Keep going until the wall is flat, or the pipe would open on two sides.
        while (!Solid[x, y] || !Solid[x + stepY, y + stepX] || !Solid[x - stepY, y - stepX])
        {
            Carve(x, y, x, y);
            (x, y) = (x + stepX, y + stepY);
        }
        while (length > 3 && !Fits(x + stepX * (length - 1), y + stepY * (length - 1))) length--;
        for (int i = 0; i < length; i++)
        {
            int px = x + stepX * i, py = y + stepY * i;
            if (!Fits(px, py) || !Solid[px, py] || (i > 0 && (!Solid[px + stepY, py + stepX] || !Solid[px - stepY, py - stepX])))
                throw new InvalidOperationException($"{Name}: no room for the door to {target} at {px},{py}");
        }
        AddPipe(kind, target, x, y, stepX, stepY, length);
    }

    /// <summary>Sloping ground is hard to place things on by eye, so anything a few tiles under it is lifted out.</summary>
    private int OutOfGround(int x, int y)
    {
        for (int up = 0; up <= 4; up++)
            if (!Solid[x, y + up]) return y + up;
        throw new InvalidOperationException($"{Name}: {x},{y} is deep inside a wall");
    }

    /// <summary>Puts something down on the ground near a spot.</summary>
    public (int X, int Y) OnGround(int x, int y)
    {
        y = OutOfGround(x, y);
        while (!Solid[x, y - 1]) y--;
        return (x, y);
    }

    private bool Fits(int x, int y) => x >= 1 && y >= 1 && x < Width - 1 && y < Height - 1;

    /// <summary>Hangs fruit a little below whatever is above each spot.</summary>
    public void Fruit(params (int X, int Y)[] spots)
    {
        foreach ((int x, int from) in spots)
        {
            int y = OutOfGround(x, from);
            while (y < Height && !Solid[x, y]) y++;
            if (y >= Height) throw new InvalidOperationException($"{Name}: nothing for fruit to hang from above {x},{from}");
            Place("DangleFruit", x, Math.Max(OutOfGround(x, from), y - 5), "0~0~2~3");
        }
    }

    private bool TouchesPipe(int x, int y) => Pipes.Any(p => p.Path.Any(t => Math.Abs(t.X - x) + Math.Abs(t.Y - y) <= 1));

    /// <summary>Cuts a crawlway through finished ground, and clears away any slope that loses what it leaned on.</summary>
    public Layout Tunnel(int left, int bottom, int right, int top)
    {
        Carve(left, bottom, right, top);
        for (int x = Math.Max(1, left - 1); x <= right + 1; x++)
            for (int y = Math.Max(1, bottom - 1); y <= top + 1; y++)
                if (Slope[x, y] && (Solid[x - 1, y] == Solid[x + 1, y] || Solid[x, y - 1] == Solid[x, y + 1])) Slope[x, y] = false;
        return this;
    }

    /// <summary>Turns every single step up or down into a slope, so uneven ground can be walked.</summary>
    public void SmoothSteps()
    {
        foreach (int up in new[] { 1, -1 })
            for (int x = 1; x < Width - 1; x++)
                for (int y = 1; y < Height - 1; y++) TrySmooth(x, y, up);
    }

    private void TrySmooth(int x, int y, int up)
    {
        if (!IsOpen(x, y) || !Solid[x, y - up] || Solid[x, y + up] || VerticalPole[x, y] || HorizontalPole[x, y] || Used.Contains((x, y))) return;
        bool left = Solid[x - 1, y], right = Solid[x + 1, y];
        int side = left ? -1 : 1;
        if (left == right || Solid[x + side, y + up]) return;
        if (TouchesPipe(x, y)) return;
        Slope[x, y] = true;
    }

    /// <summary>For passages cut after the ground was finished: drops slopes that lost what they leaned on, then smooths the new steps.</summary>
    public void Tidy()
    {
        for (int pass = 0; pass < 2; pass++)
        {
            for (int x = 1; x < Width - 1; x++)
                for (int y = 1; y < Height - 1; y++)
                    if (Slope[x, y] && (Solid[x - 1, y] == Solid[x + 1, y] || Solid[x, y - 1] == Solid[x, y + 1])) Slope[x, y] = false;
            if (pass == 0) SmoothSteps();
        }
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
                if (Pipes.Any(p => p.Mouth == (tx, ty) || p.Mouth == (tx + side, ty)) || (inside && TouchesPipe(tx, ty))) return false;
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

    /// <summary>Leaves a tile as it is when corners are rounded off.</summary>
    public Layout Keep(int x, int y)
    {
        Used.Add((x, y));
        return this;
    }

    public void Place(string type, int x, int y, string data = "")
    {
        Used.Add((x, y));
        Placed.Add($"{type}><{x * 20 + 10}><{y * 20 + 10}><{data}");
    }

    /// <summary>A lantern on a stick, for the Heir to warm up by. 0 is always lit, 1 needs scavengers who don't hate him and 2 needs a town.</summary>
    public void Hearth(int x, int y, int rank)
    {
        (x, y) = OnGround(x, y);
        Used.Add((x, y));
        PlacedLater.Add($"DownstreamHearth><{x * 20 + 10}><{y * 20 + 55}><{rank}");
    }

    /// <summary>Where the back wall is painted if the scavengers were driven out: the middle of its foot, and which of the four pictures. It is 6 tiles each way, and rock in front of it would hide it.</summary>
    public void Painting(int x, int y, int picture) => PlacedLater.Add($"DownstreamScavengerPainting><{x * 20 + 10}><{y * 20}><{picture}");

    /// <summary>The rows the water reaches instead: for the Heir if the great sluice stayed shut, and for everyone once it is open. -1 is dry.</summary>
    public void Sluice(int drained, int flooded) => Placed.Add($"DownstreamSluiceWater><0><0><{drained}~{flooded}");

    public void PlaceSpear(int x, int y)
    {
        Used.Add((x, y));
        Spears.Add((x, y));
    }

    public void PlaceUpdraft(int left, int bottom, int right, int top) => PlaceArea("DownstreamUpdraft", left, bottom, right, top);

    /// <summary>The game's own pieces for a coil and what holds it: which one, the tile it is placed by, and how far it reaches from there to the left, down, right and up.</summary>
    public readonly List<(string Tile, int X, int Y, int Left, int Down, int Right, int Up)> Fittings = new();

    /// <summary>A live coil, three tiles thick like the game's own, and an even number long. Its top and bottom kill if it is wide, and its sides if it is tall.</summary>
    public void Coil(int left, int bottom, int right, int top)
    {
        int width = right - left + 1, height = top - bottom + 1;
        bool tall = width == 3 && height > 3;
        if (tall ? height % 2 != 0 : height != 3 || width % 2 != 0) throw new InvalidOperationException($"{Name}: a coil can't be {width} by {height}");
        Block(left, bottom, right, top);
        PlaceArea("ZapCoil", left, bottom, right, top);
        for (int i = 0; i < (tall ? height : width); i += 2)
        {
            string turn = i % 4 == 0 ? "A" : "B";
            if (tall) Fittings.Add(("Zap Coil Vert " + turn, left + 1, top - i, 1, 1, 1, 0));
            else Fittings.Add(("Zap Coil Hori " + turn, left + i, bottom + 1, 0, 1, 1, 1));
        }
        KeepClear(left, bottom, right, top);
    }

    /// <summary>
    /// What a coil is held by: five tiles each way, with its corners cut off where nothing leans on them. It stands one tile proud of the coil, and is safe to touch.
    /// The columns are given one by one, because a room can lose some of the ones between.
    /// </summary>
    public void Hub(int y, params int[] columns)
    {
        if (columns.Length != 5) throw new InvalidOperationException($"{Name}: a hub is five tiles wide");
        Block(columns[0], y - 2, columns[4], y + 2);
        foreach (int side in new[] { -1, 1 })
            foreach (int up in new[] { -1, 1 })
            {
                int x = side < 0 ? columns[0] : columns[4], at = y + 2 * up;
                if (!At(Solid, x + side, at) && !At(Solid, x, at + up)) (Solid[x, at], Slope[x, at]) = (false, true);
            }
        Fittings.Add(("Zap Coil Hub", columns[2], y, 2, 2, 2, 2));
        KeepClear(columns[0], y - 2, columns[4], y + 2);
    }

    /// <summary>Nothing gets softened against these.</summary>
    private void KeepClear(int left, int bottom, int right, int top)
    {
        for (int x = left - 1; x <= right + 1; x++)
            for (int y = bottom - 1; y <= top + 1; y++) Used.Add((x, y));
    }

    /// <summary>Marks a block of tiles. It stops just inside the last one, because the game includes whichever tile the corner is in.</summary>
    public void PlaceArea(string type, int left, int bottom, int right, int top)
    {
        areas.Add(type);
        Placed.Add($"{type}><{left * 20 + 1}><{bottom * 20 + 1}><{(right - left + 1) * 20 - 2}~{(top - bottom + 1) * 20 - 2}");
    }

    /// <summary>Kinds of placed thing that cover a block, and so are placed by their left edge instead of their middle.</summary>
    private readonly HashSet<string> areas = new();

    /// <summary>Swaps left and right for the whole room and everything in it.</summary>
    public void TurnRound()
    {
        const int ScreenWidth = 1400;
        if (Fittings.Count > 0) throw new InvalidOperationException($"{Name}: coils can't be turned round yet");
        foreach (bool[,] layer in new[] { Solid, VerticalPole, HorizontalPole, Thin, Slope, Backing, Cable, Distant })
            for (int x = 0; x < Width / 2; x++)
                for (int y = 0; y < Height; y++) (layer[x, y], layer[Width - 1 - x, y]) = (layer[Width - 1 - x, y], layer[x, y]);
        foreach (Pipe pipe in Pipes) pipe.Path = pipe.Path.Select(t => (Width - 1 - t.X, t.Y)).ToList();

        // Screens keep counting from the left.
        List<(int X, int Y)> cameras = Cameras.Select(c => (X: Width * 20 - c.X - ScreenWidth, c.Y)).OrderBy(c => c.Y).ThenBy(c => c.X).ToList();
        Cameras.Clear();
        Cameras.AddRange(cameras);
        for (int i = 0; i < Spears.Count; i++) Spears[i] = (Width - 1 - Spears[i].X, Spears[i].Y);
        List<(int X, int Y)> used = Used.Select(t => (Width - 1 - t.X, t.Y)).ToList();
        Used.Clear();
        Used.UnionWith(used);
        foreach (List<string> things in new[] { Placed, PlacedLater })
            for (int i = 0; i < things.Count; i++) things[i] = Turned(things[i]);
    }

    /// <summary>Repeats columns, to make a room a whole number of screens wide. Each is the column to repeat and how many times. It has to be one where nothing stands.</summary>
    public void Widen(params (int At, int Times)[] places)
    {
        int[] from = Enumerable.Range(0, Width).SelectMany(x => Enumerable.Repeat(x, 1 + places.Where(p => p.At == x).Sum(p => p.Times))).ToArray();
        // The last of each set of repeats is the column itself, so what is to the right of it all moves along together.
        int Now(int x) => Array.LastIndexOf(from, x);
        Pipe? through = Pipes.FirstOrDefault(p => p.Path.Any(t => places.Any(w => w.At == t.X)));
        if (through != null) throw new InvalidOperationException($"{Name}: the pipe to {through.Target} would be repeated");
        foreach (Pipe pipe in Pipes) pipe.Path = pipe.Path.Select(t => (Now(t.X), t.Y)).ToList();
        bool[,] Wider(bool[,] layer)
        {
            var wider = new bool[from.Length, Height];
            for (int x = 0; x < from.Length; x++)
                for (int y = 0; y < Height; y++) wider[x, y] = layer[from[x], y];
            return wider;
        }
        (Solid, VerticalPole, HorizontalPole, Thin, Slope, Backing, Cable, Distant) = (Wider(Solid), Wider(VerticalPole), Wider(HorizontalPole), Wider(Thin), Wider(Slope), Wider(Backing), Wider(Cable), Wider(Distant));
        List<(int X, int Y)> falls = Falls.Select(t => (Now(t.X), t.Y)).ToList(), used = Used.Select(t => (Now(t.X), t.Y)).ToList();
        Falls.Clear();
        Falls.UnionWith(falls);
        Used.Clear();
        Used.UnionWith(used);
        for (int i = 0; i < Spears.Count; i++) Spears[i] = (Now(Spears[i].X), Spears[i].Y);
        foreach (List<string> things in new[] { Placed, PlacedLater })
            for (int i = 0; i < things.Count; i++)
            {
                string[] parts = things[i].Split(new[] { "><" }, StringSplitOptions.None);
                if (parts[1] == "0" && parts[2] == "0") continue;
                int at = int.Parse(parts[1]);
                if (areas.Contains(parts[0]))
                {
                    string[] size = parts[3].Split('~');
                    parts[3] = $"{int.Parse(size[0]) + (Now((at + int.Parse(size[0])) / 20) - (at + int.Parse(size[0])) / 20 - Now(at / 20) + at / 20) * 20}~{size[1]}";
                }
                parts[1] = (Now(at / 20) * 20 + at % 20).ToString();
                things[i] = string.Join("><", parts);
            }
        Width = from.Length;
        SpreadScreens();
    }

    /// <summary>Puts the screens where the game's own rooms have them: 1020 pixels apart, from one side to the other.</summary>
    private void SpreadScreens()
    {
        const int Apart = 1020;
        List<int> rows = Cameras.Select(c => c.Y).Distinct().ToList();
        Cameras.Clear();
        foreach (int row in rows)
            for (int x = -20; x <= Width * 20 - 1380; x += Apart) Cameras.Add((x, row));
    }

    /// <summary>
    /// Takes out whole columns and closes the room up. Each cut is the first and last column to go.
    /// Rooms were first drawn 136 tiles wide, which is one screen, two thirds of one, then another. Without 17 of those they are two whole ones, spaced as the game's own are.
    /// </summary>
    public void Cut(params (int From, int To)[] cuts)
    {
        var gone = new HashSet<int>(cuts.SelectMany(c => Enumerable.Range(c.From, c.To - c.From + 1)));
        int[] kept = Enumerable.Range(0, Width).Where(x => !gone.Contains(x)).ToArray();
        // Where each old column is now. One that went counts as the next that stayed.
        int[] now = Enumerable.Range(0, Width + 1).Select(x => kept.Count(k => k < x)).ToArray();
        foreach (Pipe pipe in Pipes)
        {
            if (pipe.Path.Any(t => gone.Contains(t.X))) throw new InvalidOperationException($"{Name}: a cut goes through the pipe to {pipe.Target}");
            pipe.Path = pipe.Path.Select(t => (now[t.X], t.Y)).ToList();
        }
        bool[,] Closed(bool[,] layer)
        {
            var closed = new bool[kept.Length, Height];
            for (int x = 0; x < kept.Length; x++)
                for (int y = 0; y < Height; y++) closed[x, y] = layer[kept[x], y];
            return closed;
        }
        (Solid, VerticalPole, HorizontalPole, Thin, Slope, Backing, Cable, Distant) = (Closed(Solid), Closed(VerticalPole), Closed(HorizontalPole), Closed(Thin), Closed(Slope), Closed(Backing), Closed(Cable), Closed(Distant));
        List<(int X, int Y)> falls = Falls.Where(t => !gone.Contains(t.X)).Select(t => (now[t.X], t.Y)).ToList(), used = Used.Where(t => !gone.Contains(t.X)).Select(t => (now[t.X], t.Y)).ToList();
        Falls.Clear();
        Falls.UnionWith(falls);
        Used.Clear();
        Used.UnionWith(used);
        for (int i = 0; i < Spears.Count; i++) Spears[i] = (now[Spears[i].X], Spears[i].Y);
        for (int i = 0; i < Fittings.Count; i++)
        {
            var piece = Fittings[i];
            if (gone.Contains(piece.X)) throw new InvalidOperationException($"{Name}: a cut goes through the {piece.Tile} at {piece.X}");
            piece.X = now[piece.X];
            Fittings[i] = piece;
        }
        foreach (List<string> things in new[] { Placed, PlacedLater })
            for (int i = 0; i < things.Count; i++)
            {
                string[] parts = things[i].Split(new[] { "><" }, StringSplitOptions.None);
                if (parts[1] == "0" && parts[2] == "0") continue;
                int at = int.Parse(parts[1]), tile = at / 20;
                if (areas.Contains(parts[0]))
                {
                    string[] size = parts[3].Split('~');
                    int last = (at + int.Parse(size[0])) / 20;
                    parts[3] = $"{(now[last + 1] - now[tile]) * 20 - 2}~{size[1]}";
                }
                else if (gone.Contains(tile)) throw new InvalidOperationException($"{Name}: a cut goes through the {parts[0]} at {tile}");
                parts[1] = (now[tile] * 20 + at % 20).ToString();
                things[i] = string.Join("><", parts);
            }
        Width = kept.Length;
        SpreadScreens();

        // Where two parts now meet, slopes can have lost what they leaned on, and a step of one tile can be smoothed.
        foreach (int seam in cuts.Select(c => now[c.To + 1]).Where(x => x > 1 && x < Width - 1).Distinct())
        {
            for (int x = seam - 1; x <= seam; x++)
                for (int y = 1; y < Height - 1; y++)
                    if (Slope[x, y] && (Solid[x - 1, y] == Solid[x + 1, y] || Solid[x, y - 1] == Solid[x, y + 1])) Slope[x, y] = false;
            foreach (int up in new[] { 1, -1 })
                for (int x = Math.Max(1, seam - 1); x <= seam; x++)
                    for (int y = 1; y < Height - 1; y++) TrySmooth(x, y, up);
        }
    }

    private string Turned(string thing)
    {
        string[] parts = thing.Split(new[] { "><" }, StringSplitOptions.None);
        // These are about the whole room, so where they are means nothing.
        if (parts[1] == "0" && parts[2] == "0") return thing;
        int width = areas.Contains(parts[0]) ? int.Parse(parts[3].Split('~')[0]) : 0;
        parts[1] = (Width * 20 - int.Parse(parts[1]) - width).ToString();
        return string.Join("><", parts);
    }

    /// <summary>Outside the room counts as the nearest tile inside it, which is also how the game treats it.</summary>
    public static bool At(bool[,] layer, int x, int y)
    {
        int width = layer.GetLength(0), height = layer.GetLength(1);
        return layer[x < 0 ? 0 : x >= width ? width - 1 : x, y < 0 ? 0 : y >= height ? height - 1 : y];
    }
}
