using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Downstream.RoomBuilder;

/// <summary>What a region is built from. Rained draws the actual materials and plants.</summary>
internal sealed class Style
{
    /// <summary>The main material of the walls and floors, then the ones mixed in as patches.</summary>
    public string[] Walls = { };
    public string[] Back = { };
    public string[] Far = { };
    /// <summary>Effect, strength from 0 to 100, layers, colour if it has one, and where it grows.</summary>
    public (string Name, int Strength, string Layers, string? Colour, Where Where)[] Effects = { };
    /// <summary>Large pieces for the back layers, with their size in tiles and where their middle is.</summary>
    public (string Tile, int Width, int Height, int MiddleX, int MiddleY)[] Landmarks = { };
}

internal enum Where { Everywhere, Floors, Ceilings }

/// <summary>
/// Dresses a layout in three layers and saves it as data for rained.lua, which turns it into a level and renders it.
/// The front layer always matches the layout exactly, because that is what the player collides with.
/// </summary>
internal static class Scenery
{
    // The border the level editor keeps around a room: left, top, right, bottom.
    private const int Left = 12, Top = 3, Right = 12, Bottom = 5;

    public static readonly Style Gutterlands = new()
    {
        Walls = new[] { "Concrete", "Tiled Stone", "Bricks", "Small Pipes", "Chaotic Stone" },
        Back = new[] { "Tiled Stone", "Dense Pipes", "Concrete", "Bricks" },
        Far = new[] { "Standard", "Concrete", "Small Pipes" },
        Landmarks = new[] { ("Huge Fan", 10, 6, 4, 2), ("Big Wheel", 4, 4, 1, 1), ("Round Exhaust Open", 3, 3, 1, 1), ("Strange Window", 5, 3, 2, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("Erode", 35, "All", null, Where.Everywhere),
            ("Slime", 60, "All", null, Where.Everywhere),
            ("Hang Roots", 45, "All", null, Where.Ceilings),
            ("Moss Wall", 40, "2+3", "Color2", Where.Everywhere),
            ("Fern", 25, "1+2", "Color2", Where.Floors),
            ("Grass", 85, "All", "Color2", Where.Floors),
            ("Melt", 25, "All", null, Where.Everywhere),
        },
    };

    public static readonly Style WestWall = new()
    {
        Walls = new[] { "SuperStructure", "BigMetal", "Standard", "Random Machines", "SuperStructure2" },
        Back = new[] { "BigMetal", "Dense Pipes", "Standard", "SuperStructure" },
        Far = new[] { "Standard", "BigMetal", "Dense Pipes" },
        Landmarks = new[] { ("Satellite Box", 5, 5, 2, 2), ("Big Fan", 3, 3, 1, 1), ("Huge Fan", 10, 6, 4, 2), ("Crossbox A", 3, 3, 1, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("Rust", 70, "All", null, Where.Everywhere),
            ("Erode", 30, "All", null, Where.Everywhere),
            ("Rubble", 30, "1+2", null, Where.Floors),
            ("Wires", 30, "2+3", null, Where.Ceilings),
            ("Hang Roots", 20, "All", null, Where.Ceilings),
            ("Melt", 12, "All", null, Where.Everywhere),
        },
    };

    public static void Write(Layout room, Style style, string path)
    {
        int width = room.Width + Left + Right, height = room.Height + Top + Bottom;
        var geometry = new StringBuilder[3];
        var materials = new StringBuilder[3];
        string[] names = style.Walls.Concat(style.Back).Concat(style.Far).Distinct().ToArray();
        for (int layer = 0; layer < 3; layer++)
        {
            geometry[layer] = new StringBuilder();
            materials[layer] = new StringBuilder();
            string[] choices = layer == 0 ? style.Walls : layer == 1 ? style.Back : style.Far;
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    // The room itself counts up from the bottom left.
                    int x = column - Left, y = room.Height - 1 - (row - Top);
                    char shape = layer == 0 ? Front(room, x, y) : Behind(room, x, y, layer) ? '1' : '0';
                    geometry[layer].Append(shape);
                    materials[layer].Append(shape == '0' ? '.' : (char)('a' + Array.IndexOf(names, Pick(choices, x, y, layer))));
                }
                geometry[layer].Append('\n');
                materials[layer].Append('\n');
            }
        }

        var text = new StringBuilder("return {\n");
        text.Append($"name = \"{room.Name}\", width = {width}, height = {height}, border = {{{Left}, {Top}, {Right}, {Bottom}}}, seed = {Hash(room.Name.Length, room.Name.Sum(c => c), 0) % 400},\n");
        text.Append($"materials = {{{string.Join(", ", names.Select(n => $"\"{n}\""))}}},\n");
        for (int layer = 0; layer < 3; layer++)
            text.Append($"{{geometry = [[\n{geometry[layer]}]], material = [[\n{materials[layer]}]]}},\n");
        text.Append($"cameras = {{{string.Join(", ", room.Cameras.Select(c => $"{{{c.X / 20.0 + Left}, {c.Y / 20.0 + Top}}}"))}}},\n");
        text.Append("objects = {");
        for (int x = 0; x < room.Width; x++)
            for (int y = 0; y < room.Height; y++)
            {
                if (room.HorizontalPole[x, y]) text.Append($"{{{Cell(room, x, y)}, 1}}, ");
                if (room.VerticalPole[x, y]) text.Append($"{{{Cell(room, x, y)}, 2}}, ");
            }
        foreach (Pipe pipe in room.Pipes)
        {
            foreach ((int x, int y) in pipe.Path) text.Append($"{{{Cell(room, x, y)}, 5}}, ");
            text.Append($"{{{Cell(room, pipe.End.X, pipe.End.Y)}, {pipe.Kind switch { PipeKind.Exit => 6, PipeKind.Den => 7, _ => 21 }}}}, ");
        }
        text.Append("},\ntiles = {");
        foreach ((string tile, int x, int y, int layer, string fit) in Tiles(room, style))
            text.Append($"{{\"{tile}\", {Cell(room, x, y)}, {layer}, \"{fit}\"}}, ");
        text.Append("},\neffects = {\n");
        foreach (var effect in style.Effects)
        {
            text.Append($"{{name = \"{effect.Name}\", layers = \"{effect.Layers}\", colour = {(effect.Colour is null ? "nil" : $"\"{effect.Colour}\"")}, strength = [[\n");
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                    text.Append(Strength(room, column - Left, room.Height - 1 - (row - Top), effect.Strength, effect.Where, effect.Name.Length));
                text.Append('\n');
            }
            text.Append("]]},\n");
        }
        text.Append("},\n}\n");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text.ToString());
    }

    private static IEnumerable<(string Tile, int X, int Y, int Layer, string Fit)> Tiles(Layout room, Style style)
    {
        // The game draws moving doors over these, so they sit exactly where its own rooms have them.
        // "force" keeps the shape of the room as it is.
        if (room.Shelter)
        {
            yield return ("shelter gate W", 28, 18, 1, "force");
            yield return ("medium shelter E", 22, 18, 1, "force");
            yield break;
        }
        if (room.Gate)
        {
            foreach (int x in new[] { 14, 23, 32 })
            {
                yield return ("GateA", x, 21, 1, "force");
                yield return ("GateB", x, 3, 1, "force");
                yield return ("GatePillar", x, 12, 2, "geometry");
            }
            yield return ("GateChamber", 19, 12, 3, "geometry");
            yield return ("GateChamber", 27, 12, 3, "geometry");
            yield break;
        }

        // One landmark for roughly every half screen, where there is a clear stretch of back wall for it.
        for (int left = 0; left + 34 <= room.Width; left += 34)
            for (int bottom = 0; bottom + 19 <= room.Height; bottom += 19)
            {
                int roll = Hash(left, bottom, room.Name.Sum(c => c));
                for (int attempt = 0; attempt < 40; attempt++)
                {
                    var (tile, width, height, middleX, middleY) = style.Landmarks[(roll + attempt / 10) % style.Landmarks.Length];
                    int x = left + Hash(roll, attempt, 1) % (34 - width), y = bottom + Hash(roll, attempt, 2) % (19 - height);
                    if (!IsClear(room, x, y, width, height)) continue;
                    // Tiles are placed by their middle, which is counted from the top left.
                    yield return (tile, x + middleX, y + height - 1 - middleY, 2, "geometry");
                    break;
                }
            }
    }

    private static bool IsClear(Layout room, int left, int bottom, int width, int height)
    {
        for (int x = left; x < left + width; x++)
            for (int y = bottom; y < bottom + height; y++)
                if (room.Solid[x, y] || room.Slope[x, y] || !room.Backing[x, y] || room.VerticalPole[x, y] || room.HorizontalPole[x, y]) return false;
        return true;
    }

    private static string Cell(Layout room, int x, int y) => $"{x + Left}, {room.Height - 1 - y + Top}";

    /// <summary>Rained's own numbers for shapes: 0 air, 1 solid, 2 to 5 slopes, 7 a pipe opening.</summary>
    private static char Front(Layout room, int x, int y)
    {
        if (room.Pipes.Any(p => p.Mouth == (x, y))) return '7';
        if (Layout.At(room.Solid, x, y)) return '1';
        if (x < 0 || y < 0 || x >= room.Width || y >= room.Height || !room.Slope[x, y]) return '0';
        bool wallLeft = Layout.At(room.Solid, x - 1, y), floor = Layout.At(room.Solid, x, y - 1);
        return floor ? (wallLeft ? '2' : '3') : (wallLeft ? '4' : '5');
    }

    /// <summary>The two layers behind: pillars and beams with panels missing, so the sky shows through in places.</summary>
    private static bool Behind(Layout room, int x, int y, int layer)
    {
        if (Layout.At(room.Solid, x, y))
        {
            // Solid ground is solid all the way back, apart from round the gaps in its edges.
            return true;
        }
        bool backed = Layout.At(room.Backing, x, y);
        if (!backed)
        {
            // Open sky: only distant towers, and only in the farthest layer.
            if (layer == 1) return false;
            int tower = Floor(x, 9), height = 14 + Hash(tower, room.Name.Length, 2) % 22, width = 3 + Hash(tower, 3, 3) % 3;
            // Each one narrows towards the top, and about one in three is missing.
            if (y > height * 2 / 3) width -= 1 + Hash(tower, 9, 4) % 2;
            return Mod(tower, 3) != 1 && y < height && Mod(x, 9) < width;
        }
        int spacing = layer == 1 ? 17 : 11, thickness = layer == 1 ? 3 : 2;
        // Slightly crooked rows and columns.
        int column = Floor(x + 3 * layer, spacing), row = Floor(y + 5 * layer, spacing - 3);
        int inX = Mod(x + 3 * layer - Hash(column, 1, layer) % 4, spacing), inY = Mod(y + 5 * layer - Hash(row, 2, layer) % 3, spacing - 3);
        if (inX < thickness || inY < thickness - 1) return true;
        // Brackets where beams meet pillars.
        int fromPillar = Math.Min(inX - thickness, spacing - 1 - inX), fromBeam = Math.Min(inY - thickness + 1, spacing - 4 - inY);
        if (fromPillar + fromBeam < 3) return true;
        return Hash(column, row, 11 + layer) % 100 < (layer == 1 ? 38 : 30);
    }

    /// <summary>Mostly the first material, with blocks of the others.</summary>
    private static string Pick(string[] choices, int x, int y, int layer)
    {
        int patchX = Floor(x + 2 * Mod(Floor(y, 5), 3), 7), patchY = Floor(y, 5);
        int roll = Hash(patchX, patchY, 20 + layer) % 100;
        return roll < 52 ? choices[0] : choices[1 + roll % (choices.Length - 1)];
    }

    /// <summary>0 to 9, in soft patches.</summary>
    private static char Strength(Layout room, int x, int y, int strength, Where where, int salt)
    {
        if (where != Where.Everywhere)
        {
            int step = where == Where.Floors ? -1 : 1;
            bool near = false;
            for (int i = 0; i <= 2 && !near; i++) near = !Layout.At(room.Solid, x, y) && Layout.At(room.Solid, x, y + step * i);
            // Things also grow along the edge itself.
            near |= Layout.At(room.Solid, x, y) && !Layout.At(room.Solid, x, y - step);
            if (!near) return '0';
        }
        double patch = Smooth(x / 9.0, y / 7.0, salt);
        int value = (int)Math.Round(strength / 100.0 * 9 * Math.Min(1.4, patch * 1.8));
        return (char)('0' + Math.Max(0, Math.Min(9, value)));
    }

    private static double Smooth(double x, double y, int salt)
    {
        int left = (int)Math.Floor(x), bottom = (int)Math.Floor(y);
        double fx = x - left, fy = y - bottom;
        double At(int dx, int dy) => Hash(left + dx, bottom + dy, 50 + salt) % 1000 / 1000.0;
        return (At(0, 0) * (1 - fx) + At(1, 0) * fx) * (1 - fy) + (At(0, 1) * (1 - fx) + At(1, 1) * fx) * fy;
    }

    private static int Floor(int value, int size) => (int)Math.Floor(value / (double)size);
    private static int Mod(int value, int size) => ((value % size) + size) % size;

    private static int Hash(int a, int b, int c)
    {
        unchecked
        {
            uint h = (uint)(a * 374761393 + b * 668265263 + c * 2147483029);
            h = (h ^ (h >> 13)) * 1274126177;
            return (int)((h ^ (h >> 16)) & 0x7fffffff);
        }
    }
}
