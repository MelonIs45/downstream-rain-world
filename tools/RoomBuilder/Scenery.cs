using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Downstream.RoomBuilder;

/// <summary>What a region is built from. Rained draws the actual materials and plants.</summary>
internal sealed record Style
{
    /// <summary>The main material of the walls and floors, then the ones mixed in as patches.</summary>
    public string[] Walls = { };
    public string[] Back = { };
    public string[] Far = { };
    /// <summary>What lies on the surface of the walls and floors, if it differs from what is inside them.</summary>
    public string[] Skin = { };
    /// <summary>What cables are made of, near and far.</summary>
    public string[] Strands = { };
    /// <summary>Whether the back layers are piled up in heaps, rather than built of pillars and beams.</summary>
    public bool Heaped;
    /// <summary>For heaps: whether anyone left signs and pipes in them.</summary>
    public bool Signs = true;
    /// <summary>For places far under the ground: the back wall has no holes in it, because there is no sky to see.</summary>
    public bool Sealed;
    /// <summary>For places over the clouds: no towers in the distance, so that the game's own view shows.</summary>
    public bool ClearSky;
    /// <summary>Whether any sunlight falls in.</summary>
    public bool Sunlit = true;
    /// <summary>Effect, strength from 0 to 100, layers, colour if it has one, and where it grows.</summary>
    public (string Name, int Strength, string Layers, string? Colour, Where Where)[] Effects = { };
    /// <summary>Large pieces for the back layers, with their size in tiles and where their middle is.</summary>
    public (string Tile, int Width, int Height, int MiddleX, int MiddleY)[] Landmarks = { };
}

internal enum Where { Everywhere, Floors, Ceilings, DeepInside }

/// <summary>
/// Dresses a layout in three layers and saves it as data for rained.lua, which turns it into a level and renders it.
/// The front layer always matches the layout exactly, because that is what the player collides with.
/// </summary>
internal static class Scenery
{
    // The border the level editor keeps around a room: left, top, right, bottom.
    private const int Left = 12, Top = 3, Right = 12, Bottom = 5;

    /// <summary>Where the flood leaves everything. After the game's own Garbage Wastes: heaps of rubbish and broken concrete, black inside, with rust and dead growth on top.</summary>
    public static readonly Style Dump = new()
    {
        Walls = new[] { "Concrete", "Chaotic Stone", "Bricks" },
        Back = new[] { "Concrete", "LargeTrash", "Chaotic Stone", "Trash" },
        Far = new[] { "Concrete", "Chaotic Stone", "Bricks", "LargeTrash" },
        Skin = new[] { "LargeTrash", "Trash", "Concrete" },
        Heaped = true,
        Landmarks = new[] { ("Big Head", 4, 4, 1, 1), ("Turbine Platform", 4, 2, 1, 0), ("Big Sign", 3, 3, 1, 1), ("machine box A", 4, 2, 1, 0), ("Big Wheel", 4, 4, 1, 1) },
        // In the order the game's own rooms use: the black goes on first and the slime last.
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 45, "All", null, Where.Everywhere),
            ("Rain Moss", 45, "All", "Dead", Where.Everywhere),
            ("Rubble", 35, "All", null, Where.Floors),
            ("Arm Growers", 30, "2+3", "Color2", Where.Floors),
            ("Thorn Growers", 22, "2+3", "Dead", Where.Floors),
            ("Grass", 45, "All", "Color2", Where.Floors),
            ("Hang Roots", 50, "All", null, Where.Ceilings),
            ("Wires", 35, "All", null, Where.Ceilings),
            ("Slime", 55, "All", null, Where.Everywhere),
        },
    };

    /// <summary>Under the dump: old brick drains, slimy and green, with big pipes in the walls.</summary>
    public static readonly Style Drains = new()
    {
        Walls = new[] { "Bricks", "3DBricks", "RainStone" },
        Back = new[] { "Bricks", "Small Pipes", "RainStone", "Concrete" },
        Far = new[] { "RainStone", "Bricks", "Concrete" },
        Landmarks = new[] { ("Big Inwards Pipe", 3, 3, 1, 1), ("Round Exhaust Open", 3, 3, 1, 1), ("vent big hub", 6, 6, 2, 2), ("Wall Exhaust", 3, 3, 1, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Erode", 25, "All", null, Where.Everywhere),
            ("Barnacles", 25, "All", null, Where.Everywhere),
            ("Rain Moss", 60, "All", "Color1", Where.Everywhere),
            ("Horse Tails", 35, "2+3", "Color1", Where.Floors),
            ("Root Grass", 40, "All", "Color1", Where.Floors),
            ("Hang Roots", 40, "All", null, Where.Ceilings),
            ("Slime", 75, "All", null, Where.Everywhere),
        },
    };

    /// <summary>Above the dump: the tops of drowned houses, tiled and crumbling, with signs, windows and dry weeds.</summary>
    public static readonly Style Rooftops = new()
    {
        Walls = new[] { "Tiled Stone", "Concrete", "RainStone" },
        Back = new[] { "Tiled Stone", "Scaffolding", "Concrete", "Tiny Signs" },
        Far = new[] { "Concrete", "Standard", "Tiled Stone" },
        Landmarks = new[] { ("Strange Window", 5, 3, 2, 1), ("Big Sign", 3, 3, 1, 1), ("Larger Sign", 4, 5, 1, 2), ("cage", 5, 2, 2, 0), ("Disc Antenna", 3, 3, 1, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Erode", 40, "All", null, Where.Everywhere),
            ("Rubble", 40, "All", null, Where.Floors),
            ("Rain Moss", 25, "All", "Dead", Where.Everywhere),
            ("Cacti", 25, "2+3", "Color1", Where.Floors),
            ("Grass", 40, "All", "Color1", Where.Floors),
            ("Chains", 25, "2+3", null, Where.Ceilings),
            ("Wires", 40, "2+3", null, Where.Ceilings),
        },
    };

    /// <summary>Towards the gate: rusting machines and pipework, a first taste of the West Wall.</summary>
    public static readonly Style Works = new()
    {
        Walls = new[] { "Standard", "BigMetal", "Concrete" },
        Back = new[] { "Dense Pipes", "BigMetal", "Random Machines", "Standard" },
        Far = new[] { "Standard", "Dense Pipes", "Concrete" },
        Landmarks = new[] { ("Giant Screw", 4, 4, 1, 1), ("Piston Head", 4, 5, 1, 2), ("machine box B", 3, 3, 1, 1), ("Crossbox B", 4, 4, 1, 1), ("Big Wheel", 4, 4, 1, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 80, "All", null, Where.Everywhere),
            ("Melt", 12, "All", null, Where.Everywhere),
            ("Rubble", 25, "All", null, Where.Floors),
            ("Circuit Plants", 18, "2+3", "Color2", Where.Floors),
            ("Grass", 20, "All", "Color2", Where.Floors),
            ("Hang Roots", 20, "All", null, Where.Ceilings),
            ("Wires", 40, "2+3", null, Where.Ceilings),
            ("Slime", 20, "All", null, Where.Everywhere),
        },
    };

    /// <summary>Somebody's water gardens: old pale stone, soft with moss, and the greenest place in the world.</summary>
    public static readonly Style Terraces = new()
    {
        Walls = new[] { "RainStone", "Tiled Stone", "Bricks" },
        Back = new[] { "Tiled Stone", "RainStone", "Bricks" },
        Far = new[] { "RainStone", "Tiled Stone", "Concrete" },
        Strands = new[] { "Concrete", "Tiled Stone", "BigMetal" },
        Landmarks = new[] { ("Big Inwards Pipe", 3, 3, 1, 1), ("Big Wheel", 4, 4, 1, 1), ("Round Exhaust Open", 3, 3, 1, 1), ("Light Post", 1, 3, 0, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Erode", 35, "All", null, Where.Everywhere),
            ("Rain Moss", 80, "All", "Color1", Where.Everywhere),
            ("Grass", 70, "All", "Color1", Where.Floors),
            ("Horse Tails", 45, "2+3", "Color1", Where.Floors),
            ("Root Grass", 45, "All", "Color1", Where.Floors),
            ("Arm Growers", 20, "2+3", "Color2", Where.Floors),
            ("Hang Roots", 60, "All", null, Where.Ceilings),
            ("Slime", 25, "All", null, Where.Everywhere),
        },
    };

    /// <summary>The big round pipes under everything: brick three courses thick, black with damp, and no daylight.</summary>
    public static readonly Style StormDrains = Drains with
    {
        Walls = new[] { "3DBricks", "Bricks", "Concrete" },
        Back = new[] { "3DBricks", "Bricks", "RainStone" },
        Far = new[] { "3DBricks", "Bricks" },
        Strands = new[] { "BigMetal", "Standard", "BigMetal" },
        Sealed = true,
        Sunlit = false,
    };

    /// <summary>Where the drowned houses kept their water: concrete, tiles and riveted tanks.</summary>
    public static readonly Style Cisterns = Rooftops with
    {
        Walls = new[] { "Concrete", "Tiled Stone", "RainStone" },
        Back = new[] { "Tiled Stone", "Scaffolding", "Concrete" },
        Strands = new[] { "BigMetal", "BigMetal", "Standard" },
        Landmarks = new[] { ("Big Inwards Pipe", 3, 3, 1, 1), ("Big Wheel", 4, 4, 1, 1), ("Strange Window", 5, 3, 2, 1), ("cage", 5, 2, 2, 0), ("Big Sign", 3, 3, 1, 1) },
    };

    /// <summary>The lowest ground there is: mud, stones and reeds.</summary>
    public static readonly Style Marsh = new()
    {
        Walls = new[] { "Chaotic Stone", "RainStone", "Concrete" },
        Back = new[] { "Chaotic Stone", "RainStone", "Trash" },
        Far = new[] { "Chaotic Stone", "Concrete", "RainStone" },
        Strands = new[] { "BigMetal", "Concrete", "BigMetal" },
        Heaped = true,
        Signs = false,
        Landmarks = new[] { ("Big Stone", 3, 3, 1, 1), ("Big Wheel", 4, 4, 1, 1), ("Light Post", 1, 3, 0, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rain Moss", 55, "All", "Color1", Where.Everywhere),
            ("Horse Tails", 85, "2+3", "Color1", Where.Floors),
            ("Root Grass", 70, "All", "Color1", Where.Floors),
            ("Grass", 60, "All", "Color2", Where.Floors),
            ("Thick Roots", 25, "2+3", null, Where.Everywhere),
            ("Hang Roots", 70, "All", null, Where.Ceilings),
            ("Slime", 65, "All", null, Where.Everywhere),
        },
    };

    /// <summary>Scavenger country: heaps of the biggest rubbish trodden into soil, with scaffolding, signs and lamps left by whoever lives here.</summary>
    public static readonly Style Midden = new()
    {
        Walls = new[] { "Chaotic Stone", "LargeTrash", "Concrete" },
        Back = new[] { "MegaTrash", "LargeTrash", "Scaffolding", "Chaotic Stone" },
        Far = new[] { "LargeTrash", "Concrete", "MegaTrash" },
        Skin = new[] { "Trash", "LargeTrash", "Chaotic Stone" },
        Heaped = true,
        Landmarks = new[] { ("Light Post", 1, 3, 0, 1), ("Big Sign", 3, 3, 1, 1), ("Crane House", 6, 6, 2, 2), ("cage", 5, 2, 2, 0), ("Larger Sign", 4, 5, 1, 2), ("Drill Head", 4, 7, 1, 3) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 60, "All", null, Where.Everywhere),
            ("Rubble", 60, "All", null, Where.Floors),
            ("Rain Moss", 20, "All", "Dead", Where.Everywhere),
            ("Thorn Growers", 30, "2+3", "Dead", Where.Floors),
            ("Grass", 25, "All", "Dead", Where.Floors),
            ("Hang Roots", 35, "All", null, Where.Ceilings),
            ("Chains", 25, "2+3", null, Where.Ceilings),
            ("Wires", 30, "2+3", null, Where.Ceilings),
        },
    };

    /// <summary>Where the scavengers dig: the same heaps, cut open, with rusted machines standing in them.</summary>
    public static readonly Style Diggings = Midden with
    {
        Walls = new[] { "LargeTrash", "Chaotic Stone", "Concrete" },
        Back = new[] { "Scaffolding", "LargeTrash", "MegaTrash", "Scaffolding" },
        Skin = new[] { "Trash", "Chaotic Stone", "Trash" },
        Strands = new[] { "BigMetal", "BigMetal", "Scaffolding" },
        Landmarks = new[] { ("Light Post", 1, 3, 0, 1), ("Big Sign", 3, 3, 1, 1), ("Drill Head", 4, 7, 1, 3), ("cage", 5, 2, 2, 0), ("Giant Screw", 4, 4, 1, 1), ("Big Wheel", 4, 4, 1, 1) },
        Effects = Midden.Effects.Where(e => e.Name is not ("Grass" or "Rain Moss" or "Hang Roots")).Select(e => e.Name == "Rust" ? ("Rust", 80, "All", null, Where.Everywhere) : e).ToArray(),
    };

    /// <summary>The breakers' yard: poured concrete with rusted plate on it, and nothing growing.</summary>
    public static readonly Style Yard = new()
    {
        Walls = new[] { "Concrete", "BigMetal", "LargeTrash" },
        Back = new[] { "Scaffolding", "Concrete", "BigMetal" },
        Far = new[] { "Standard", "BigMetal", "Dense Pipes" },
        Strands = new[] { "BigMetal", "Standard", "BigMetal" },
        ClearSky = true,
        Landmarks = new[] { ("Crane House", 6, 6, 2, 2), ("cage", 5, 2, 2, 0), ("Giant Screw", 4, 4, 1, 1), ("Big Wheel", 4, 4, 1, 1), ("Crossbox A", 3, 3, 1, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 90, "All", null, Where.Everywhere),
            ("Erode", 40, "All", null, Where.Everywhere),
            ("Rubble", 60, "All", null, Where.Floors),
            ("Thorn Growers", 15, "2+3", "Dead", Where.Floors),
            ("Chains", 45, "2+3", null, Where.Ceilings),
            ("Wires", 35, "2+3", null, Where.Ceilings),
        },
    };

    /// <summary>Where Still Water's upper wall came down on the Middens: her panels and pipes, on top of the same heaps.</summary>
    public static readonly Style FallenWall = new()
    {
        Walls = new[] { "Standard", "Concrete", "BigMetal" },
        Back = new[] { "Dense Pipes", "MegaTrash", "Scaffolding", "Chaotic Stone" },
        Far = new[] { "LargeTrash", "Concrete", "MegaTrash" },
        Skin = new[] { "Trash", "Standard", "Chaotic Stone" },
        Heaped = true,
        Landmarks = new[] { ("Light Post", 1, 3, 0, 1), ("Big Sign", 3, 3, 1, 1), ("Crane House", 6, 6, 2, 2), ("cage", 5, 2, 2, 0), ("Larger Sign", 4, 5, 1, 2), ("Drill Head", 4, 7, 1, 3) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 60, "All", null, Where.Everywhere),
            ("Rubble", 60, "All", null, Where.Floors),
            ("Rain Moss", 20, "All", "Dead", Where.Everywhere),
            ("Thorn Growers", 30, "2+3", "Dead", Where.Floors),
            ("Grass", 25, "All", "Dead", Where.Floors),
            ("Hang Roots", 35, "All", null, Where.Ceilings),
            ("Chains", 25, "2+3", null, Where.Ceilings),
            ("Wires", 30, "2+3", null, Where.Ceilings),
        },
    };

    /// <summary>Under the heaps: a railway from before the rubbish, in brick and rusted plate.</summary>
    public static readonly Style OldLine = new()
    {
        Walls = new[] { "3DBricks", "Concrete", "BigMetal" },
        Back = new[] { "Bricks", "Concrete", "Small Pipes", "Tiled Stone" },
        Far = new[] { "3DBricks", "Bricks", "Concrete" },
        Landmarks = new[] { ("Light Post", 1, 3, 0, 1), ("machine box B", 3, 3, 1, 1), ("Crossbox B", 4, 4, 1, 1), ("Wall Exhaust", 3, 3, 1, 1), ("Big Wheel", 4, 4, 1, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 80, "All", null, Where.Everywhere),
            ("Erode", 40, "All", null, Where.Everywhere),
            ("Rubble", 50, "All", null, Where.Floors),
            ("Hang Roots", 45, "All", null, Where.Ceilings),
            ("Chains", 25, "2+3", null, Where.Ceilings),
            ("Slime", 35, "All", null, Where.Everywhere),
        },
    };

    /// <summary>The street under the heaps: brick, tiles and plaster, and roots that have found their way down to it.</summary>
    public static readonly Style Street = new()
    {
        Walls = new[] { "Bricks", "Tiled Stone", "3DBricks" },
        Back = new[] { "Tiled Stone", "Bricks", "Concrete" },
        Far = new[] { "Bricks", "Tiled Stone", "3DBricks" },
        Strands = new[] { "BigMetal", "Standard" },
        Sealed = true,
        Sunlit = false,
        Landmarks = new[] { ("Light Post", 1, 3, 0, 1), ("Big Sign", 3, 3, 1, 1), ("Larger Sign", 4, 5, 1, 2), ("Wall Exhaust", 3, 3, 1, 1), ("Light Post", 1, 3, 0, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 30, "All", null, Where.Everywhere),
            ("Erode", 60, "All", null, Where.Everywhere),
            ("Rubble", 55, "All", null, Where.Floors),
            ("Hang Roots", 60, "All", null, Where.Ceilings),
            ("Wires", 25, "2+3", null, Where.Ceilings),
            ("Slime", 25, "All", null, Where.Everywhere),
        },
    };

    /// <summary>The halls the old line ran to: soot, great stones and iron.</summary>
    public static readonly Style Halls = OldLine with
    {
        Walls = new[] { "Concrete", "3DBricks", "Tiled Stone" },
        Back = new[] { "3DBricks", "Concrete", "BigMetal" },
        Strands = new[] { "BigMetal", "Standard", "Random Machines" },
        Sealed = true,
        Sunlit = false,
        Landmarks = new[] { ("Big Fan", 3, 3, 1, 1), ("Big Wheel", 4, 4, 1, 1), ("Crossbox B", 4, 4, 1, 1), ("Huge Fan", 10, 6, 4, 2), ("Giant Screw", 4, 4, 1, 1) },
    };

    /// <summary>Locks and culverts: thick poured walls, tide marks, moss and pipes wide enough to swim in.</summary>
    public static readonly Style Locks = new()
    {
        Walls = new[] { "Concrete", "Tiled Stone", "RainStone" },
        Back = new[] { "Tiled Stone", "Concrete", "Small Pipes", "BigMetal" },
        Far = new[] { "Concrete", "RainStone", "Tiled Stone" },
        Landmarks = new[] { ("Big Inwards Pipe", 3, 3, 1, 1), ("Big Wheel", 4, 4, 1, 1), ("Round Exhaust Open", 3, 3, 1, 1), ("Giant Screw", 4, 4, 1, 1), ("vent big hub", 6, 6, 2, 2) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 30, "All", null, Where.Everywhere),
            ("Erode", 25, "All", null, Where.Everywhere),
            ("Barnacles", 40, "All", null, Where.Everywhere),
            ("Rain Moss", 50, "All", "Color1", Where.Everywhere),
            ("Root Grass", 30, "All", "Color1", Where.Floors),
            ("Chains", 30, "2+3", null, Where.Ceilings),
            ("Hang Roots", 25, "All", null, Where.Ceilings),
            ("Slime", 65, "All", null, Where.Everywhere),
        },
    };

    /// <summary>The same, deep under the ground, where there is no daylight.</summary>
    public static readonly Style Culverts = Locks with { Sealed = true, Sunlit = false };

    /// <summary>The flight of locks, out in the weather: cut stone, brick, and iron painted so often that it hasn't rusted yet.</summary>
    public static readonly Style Flight = Locks with
    {
        Walls = new[] { "Tiled Stone", "RainStone", "Bricks" },
        Back = new[] { "Tiled Stone", "Bricks", "Scaffolding" },
        Far = new[] { "Concrete", "Tiled Stone", "RainStone" },
        Strands = new[] { "BigMetal", "Standard", "Scaffolding" },
        Landmarks = new[] { ("Big Wheel", 4, 4, 1, 1), ("Light Post", 1, 3, 0, 1), ("Strange Window", 5, 3, 2, 1), ("cage", 5, 2, 2, 0) },
    };

    /// <summary>Where the engines are: riveted plate, pipes and oil.</summary>
    public static readonly Style PumpHalls = Works with
    {
        Walls = new[] { "Standard", "Concrete", "BigMetal" },
        Back = new[] { "Random Machines", "Dense Pipes", "Small Pipes", "Standard" },
        Far = new[] { "Dense Pipes", "Standard", "Concrete" },
        Strands = new[] { "BigMetal", "BigMetal", "Standard" },
        Sealed = true,
        Sunlit = false,
    };

    /// <summary>The bottom tanks: smooth concrete and glazed tile, slimed over.</summary>
    public static readonly Style Deeps = Culverts with
    {
        Walls = new[] { "Tiled Stone", "Concrete", "Tiled Stone" },
        Back = new[] { "Concrete", "Tiled Stone", "Concrete" },
        Far = new[] { "Tiled Stone", "Concrete" },
        Strands = new[] { "BigMetal", "Standard", "BigMetal" },
    };


    /// <summary>The bottom of the world: bare rock and earth, with roots through all of it and pale things growing in the dark.</summary>
    public static readonly Style Roots = new()
    {
        // No dirt, because Rained leaves holes in it that show as white specks.
        Walls = new[] { "Chaotic Stone", "RainStone", "Concrete" },
        Back = new[] { "Chaotic Stone", "RainStone", "Concrete" },
        Far = new[] { "Chaotic Stone", "RainStone", "Concrete" },
        Heaped = true,
        Landmarks = new[] { ("Big Stone", 3, 3, 1, 1) },
        Signs = false,
        Sealed = true,
        Sunlit = false,
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Erode", 30, "All", null, Where.Everywhere),
            ("Rubble", 45, "All", null, Where.Floors),
            ("Rain Moss", 35, "All", "Dead", Where.Everywhere),
            ("Fungi Flowers", 40, "2+3", null, Where.Floors),
            ("Root Grass", 45, "All", "Dead", Where.Floors),
            ("Thick Roots", 60, "2+3", null, Where.Everywhere),
            ("Hang Roots", 85, "All", null, Where.Ceilings),
        },
    };

    /// <summary>Where the works give out: brick to begin with, then rock and roots.</summary>
    public static readonly Style Tailrace = Roots with
    {
        Walls = new[] { "RainStone", "Chaotic Stone", "Bricks" },
        Back = new[] { "Chaotic Stone", "Bricks", "RainStone" },
        Far = new[] { "RainStone", "Chaotic Stone", "Bricks" },
        Strands = new[] { "BigMetal", "Concrete", "BigMetal" },
        Landmarks = new[] { ("Big Stone", 3, 3, 1, 1), ("Big Inwards Pipe", 3, 3, 1, 1) },
    };

    /// <summary>Round the deep gate: the only thing down here that anybody built, and older than the rest.</summary>
    public static readonly Style Temple = new()
    {
        Walls = new[] { "Temple Stone", "RainStone", "Chaotic Stone" },
        Back = new[] { "Temple Stone", "RainStone" },
        Far = new[] { "Temple Stone", "Chaotic Stone" },
        Strands = new[] { "RainStone", "Concrete", "RainStone" },
        Sealed = true,
        Sunlit = false,
        Landmarks = new[] { ("Big Temple Stone No Slopes", 4, 3, 1, 1), ("Big Stone Marked", 3, 3, 1, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Erode", 25, "All", null, Where.Everywhere),
            ("Rubble", 20, "All", null, Where.Floors),
            ("Lighthouse Flowers", 25, "2+3", null, Where.Floors),
            ("Thick Roots", 30, "2+3", null, Where.Everywhere),
            ("Hang Roots", 60, "All", null, Where.Ceilings),
        },
    };

    /// <summary>The railway under the railway: concrete lining, dead lamps, and roots coming through it.</summary>
    public static readonly Style BuriedLine = Roots with
    {
        Walls = new[] { "Concrete", "Bricks", "Chaotic Stone" },
        Back = new[] { "Concrete", "Bricks", "RainStone" },
        Far = new[] { "Bricks", "Concrete" },
        Strands = new[] { "BigMetal", "Standard", "BigMetal" },
        Landmarks = new[] { ("Light Post", 1, 3, 0, 1), ("Big Sign", 3, 3, 1, 1), ("Big Stone", 3, 3, 1, 1) },
    };

    /// <summary>Round the lake: rock with the shape washed out of it, black to the tideline.</summary>
    public static readonly Style Lakeside = Roots with
    {
        Walls = new[] { "RainStone", "Chaotic Stone" },
        Back = new[] { "RainStone", "Chaotic Stone" },
        Far = new[] { "RainStone", "Temple Stone" },
        Strands = new[] { "Concrete", "RainStone", "Concrete" },
        Landmarks = new[] { ("Big Stone", 3, 3, 1, 1), ("Big Stone Marked", 3, 3, 1, 1) },
    };

    /// <summary>Past the gate, where light comes in from somewhere else.</summary>
    public static readonly Style Beyond = Temple with { Sunlit = true };

    public static readonly Style WestWall = new()
    {
        Walls = new[] { "SuperStructure", "BigMetal", "Standard", "Random Machines", "SuperStructure2" },
        Back = new[] { "BigMetal", "Dense Pipes", "Standard", "SuperStructure" },
        Far = new[] { "Standard", "BigMetal", "Dense Pipes" },
        Landmarks = new[] { ("Satellite Box", 5, 5, 2, 2), ("Big Fan", 3, 3, 1, 1), ("Huge Fan", 10, 6, 4, 2), ("Crossbox A", 3, 3, 1, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 70, "All", null, Where.Everywhere),
            ("Erode", 30, "All", null, Where.Everywhere),
            ("Rubble", 30, "1+2", null, Where.Floors),
            ("Wires", 30, "2+3", null, Where.Ceilings),
            ("Hang Roots", 20, "All", null, Where.Ceilings),
            ("Melt", 12, "All", null, Where.Everywhere),
        },
    };

    /// <summary>The same, up in the clouds and over them.</summary>
    public static readonly Style WestHeights = WestWall with { ClearSky = true };

    /// <summary>Behind it: pipes, frames and dead machines in the dark, a little warmer than outside.</summary>
    public static readonly Style WestHalls = WestWall with
    {
        Walls = new[] { "BigMetal", "SuperStructure", "Random Machines", "Dense Pipes", "Standard" },
        Back = new[] { "Dense Pipes", "Random Machines", "BigMetal", "Standard" },
        Sealed = true,
        Sunlit = false,
        Landmarks = new[] { ("Big Fan", 3, 3, 1, 1), ("Giant Screw", 4, 4, 1, 1), ("Piston Head", 4, 5, 1, 2), ("machine box B", 3, 3, 1, 1), ("Crossbox B", 4, 4, 1, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 85, "All", null, Where.Everywhere),
            ("Erode", 25, "All", null, Where.Everywhere),
            ("Rubble", 35, "1+2", null, Where.Floors),
            ("Wires", 45, "2+3", null, Where.Ceilings),
            ("Chains", 25, "2+3", null, Where.Ceilings),
            ("Melt", 20, "All", null, Where.Everywhere),
        },
    };

    /// <summary>The side that still works: clean panels and tiles, streaked where the water runs, with moss along the gutters.</summary>
    public static readonly Style EastWall = new()
    {
        Walls = new[] { "Standard", "Tiled Stone", "SuperStructure", "BigMetal" },
        Back = new[] { "Tiled Stone", "Standard", "Small Pipes" },
        Far = new[] { "Standard", "Tiled Stone" },
        Landmarks = new[] { ("Disc Antenna", 3, 3, 1, 1), ("Satellite Box", 5, 5, 2, 2), ("Round Exhaust Open", 3, 3, 1, 1), ("Crossbox A", 3, 3, 1, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 20, "All", null, Where.Everywhere),
            ("Rain Moss", 35, "All", "Color1", Where.Everywhere),
            ("Root Grass", 35, "All", "Color1", Where.Floors),
            ("Hang Roots", 35, "All", null, Where.Ceilings),
            ("Slime", 45, "All", null, Where.Everywhere),
        },
    };

    /// <summary>Behind it: halls that somebody still sweeps, with no holes in the walls.</summary>
    public static readonly Style EastHeights = EastWall with { ClearSky = true };

    public static readonly Style EastHalls = EastWall with
    {
        Walls = new[] { "Tiled Stone", "Standard", "SuperStructure" },
        Sealed = true,
        Sunlit = false,
        Landmarks = new[] { ("Big Fan", 3, 3, 1, 1), ("Crossbox A", 3, 3, 1, 1), ("Crossbox B", 4, 4, 1, 1), ("Disc Antenna", 3, 3, 1, 1) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 12, "All", null, Where.Everywhere),
            ("Wires", 25, "2+3", null, Where.Ceilings),
            ("Slime", 20, "All", null, Where.Everywhere),
        },
    };

    /// <summary>The west spire: bare metal plates, streaked where things have hung off them for too long.</summary>
    public static readonly Style WestSpire = WestWall with
    {
        ClearSky = true,
        Walls = new[] { "SuperStructure", "BigMetal", "Standard" },
        Back = new[] { "BigMetal", "Standard" },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 55, "All", null, Where.Everywhere),
            ("Erode", 30, "All", null, Where.Everywhere),
            ("Wires", 40, "2+3", null, Where.Ceilings),
            ("Chains", 45, "2+3", null, Where.Ceilings),
        },
    };

    public static readonly Style WestSpireHalls = WestHalls with { Walls = new[] { "SuperStructure", "BigMetal", "Random Machines", "Standard" } };

    /// <summary>The east spire: clean tiles and hardly a mark on them.</summary>
    public static readonly Style EastSpire = EastWall with
    {
        ClearSky = true,
        Walls = new[] { "Tiled Stone", "SuperStructure", "Standard" },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 12, "All", null, Where.Everywhere),
            ("Slime", 25, "All", null, Where.Everywhere),
            ("Wires", 20, "2+3", null, Where.Ceilings),
        },
    };

    public static readonly Style EastSpireHalls = EastHalls with { Walls = new[] { "Tiled Stone", "SuperStructure", "Standard" } };

    /// <summary>The canopy: iron fittings on cables as thick as a house, with the rags of other things caught in them.</summary>
    public static readonly Style Canopy = new()
    {
        Walls = new[] { "BigMetal", "Standard", "SuperStructure" },
        Back = new[] { "Scaffolding", "Dense Pipes", "Standard" },
        Far = new[] { "Standard", "BigMetal", "Dense Pipes" },
        Strands = new[] { "Dense Pipes", "Dense Pipes", "Small Pipes" },
        ClearSky = true,
        Landmarks = new[] { ("Big Wheel", 4, 4, 1, 1), ("Crossbox A", 3, 3, 1, 1), ("cage", 5, 2, 2, 0) },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 55, "All", null, Where.Everywhere),
            ("Erode", 20, "All", null, Where.Everywhere),
            ("Rain Moss", 15, "All", "Color1", Where.Everywhere),
            ("Hang Roots", 30, "All", null, Where.Ceilings),
            ("Wires", 60, "All", null, Where.Ceilings),
            ("Chains", 40, "2+3", null, Where.Ceilings),
        },
    };

    /// <summary>Its feet, in concrete that has been holding on for a very long time.</summary>
    public static readonly Style Moorings = Canopy with
    {
        Walls = new[] { "Concrete", "BigMetal", "Tiled Stone" },
        Back = new[] { "Concrete", "Scaffolding", "Standard" },
        Effects = new (string, int, string, string?, Where)[]
        {
            ("BlackGoo", 100, "", null, Where.DeepInside),
            ("Rust", 40, "All", null, Where.Everywhere),
            ("Erode", 45, "All", null, Where.Everywhere),
            ("Rubble", 35, "1+2", null, Where.Floors),
            ("Rain Moss", 30, "All", "Color1", Where.Everywhere),
            ("Grass", 25, "All", "Color1", Where.Floors),
            ("Hang Roots", 35, "All", null, Where.Ceilings),
            ("Wires", 45, "All", null, Where.Ceilings),
        },
    };

    /// <summary>Towards Still Water, where it has rusted, and towards Lantern, where things grow on it.</summary>
    public static readonly Style CanopyWest = Canopy with
    {
        Effects = Canopy.Effects.Where(e => e.Name != "Rain Moss").Select(e => e.Name == "Rust" ? ("Rust", 80, "All", null, Where.Everywhere) : e).ToArray(),
    };

    public static readonly Style CanopyEast = Canopy with
    {
        Walls = new[] { "Standard", "BigMetal", "Tiled Stone" },
        Effects = Canopy.Effects.Where(e => e.Name != "Erode").Select(e => e.Name == "Rust" ? ("Rust", 30, "All", null, Where.Everywhere)
            : e.Name == "Rain Moss" ? ("Rain Moss", 40, "All", "Color1", Where.Everywhere) : e).ToArray(),
    };

    /// <summary>Inside the cables and the winch house.</summary>
    public static readonly Style CanopyHalls = Canopy with
    {
        Walls = new[] { "BigMetal", "Dense Pipes", "Standard" },
        Back = new[] { "Dense Pipes", "Random Machines", "BigMetal" },
        ClearSky = false,
        Sunlit = false,
        Landmarks = new[] { ("Giant Screw", 4, 4, 1, 1), ("Big Wheel", 4, 4, 1, 1), ("Crossbox B", 4, 4, 1, 1) },
    };

    /// <summary>What coils are set in, and the machinery on the wall behind them, so that nobody takes one for part of the wall.</summary>
    private const string Collar = "SuperStructure2", Machinery = "Random Machines";

    /// <summary>How many tiles away the nearest piece of a coil is.</summary>
    private static int FromCoil(Layout room, int x, int y) => room.Fittings.Count == 0 ? 99
        : room.Fittings.Min(f => Math.Max(Math.Max(f.X - f.Left - x, x - f.X - f.Right), Math.Max(f.Y - f.Down - y, y - f.Y - f.Up)));

    public static void Write(Layout room, Style style, string path)
    {
        int width = room.Width + Left + Right, height = room.Height + Top + Bottom;
        var geometry = new StringBuilder[3];
        var materials = new StringBuilder[3];
        string[] names = style.Walls.Concat(style.Back).Concat(style.Far).Concat(style.Skin).Concat(style.Strands).Concat(room.Fittings.Count > 0 ? new[] { Collar, Machinery } : new string[0]).Distinct().ToArray();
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
                    int fromCoil = FromCoil(room, x, y);
                    bool behindCoil = layer == 1 && fromCoil <= 4 && !Layout.At(room.Solid, x, y) && Layout.At(room.Backing, x, y);
                    char shape = layer == 0 ? Front(room, x, y) : behindCoil ? '1' : (style.Sealed && layer == 2) || (style.Heaped ? HeapedBehind(room, x, y, layer) : Behind(room, x, y, layer, style.ClearSky)) ? '1' : '0';
                    geometry[layer].Append(shape);
                    materials[layer].Append(shape == '0' ? '.' : (char)('a' + Array.IndexOf(names, behindCoil ? Machinery : layer == 0 && fromCoil <= 2 ? Collar : style.Strands.Length > 0 && Layout.At(layer == 2 && !Layout.At(room.Solid, x, y) ? room.Distant : room.Cable, x, y) ? Pick(style.Strands, x, y, 3)
                        : layer == 0 && style.Skin.Length > 0 && DepthInside(room, x, y) <= 3 ? Pick(style.Skin, x, y, 7) : Pick(choices, x, y, layer))));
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
        text.Append($"cameras = {{{string.Join(", ", room.Views.Select(c => $"{{{c.X / 20.0 + Left}, {c.Y / 20.0 + Top}}}"))}}},\n");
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
        // What wears surfaces away eats right through a pole, and then it is hard to see what can be climbed. So it is kept off them, but not off what is behind.
        bool ByPole(int x, int y) => !Layout.At(room.Solid, x, y) && (from dx in new[] { -1, 0, 1 } from dy in new[] { -1, 0, 1 } select Layout.At(room.VerticalPole, x + dx, y + dy) || Layout.At(room.HorizontalPole, x + dx, y + dy)).Any(pole => pole);
        bool anyPole = room.VerticalPole.Cast<bool>().Concat(room.HorizontalPole.Cast<bool>()).Any(pole => pole);
        foreach (var (effect, poles) in style.Effects.SelectMany(e => anyPole && e.Layers == "All" && Wearing.Contains(e.Name) ? new[] { (e, (bool?)false), (e with { Layers = "2+3" }, true) } : new[] { (e, (bool?)null) }))
        {
            text.Append($"{{name = \"{effect.Name}\", layers = \"{effect.Layers}\", colour = {(effect.Colour is null ? "nil" : $"\"{effect.Colour}\"")}, strength = [[\n");
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    int x = column - Left, y = room.Height - 1 - (row - Top);
                    text.Append(poles is { } only && only != ByPole(x, y) || Hides.Contains(effect.Name) && FromCoil(room, x, y) <= 2 ? '0' : Strength(room, x, y, effect.Strength, effect.Where, effect.Name.Length));
                }
                text.Append('\n');
            }
            text.Append("]]},\n");
        }
        text.Append("},\n}\n");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text.ToString());
        Lighting.Write(room, Left, Top, width, height, Path.ChangeExtension(path, ".light.png"), style.Sunlit);
    }

    /// <summary>What would hide the pattern on a coil.</summary>
    private static readonly string[] Hides = { "BlackGoo", "Erode", "Slime", "Melt" };

    private static readonly string[] Wearing = { "Erode", "Slime", "Barnacles", "Rust", "Melt" };

    private static IEnumerable<(string Tile, int X, int Y, int Layer, string Fit)> Tiles(Layout room, Style style)
    {
        // The game draws moving doors over these, so they sit exactly where its own rooms have them.
        // "force" keeps the shape of the room as it is.
        if (room.Shelter)
        {
            yield return room.DoorOnLeft ? ("shelter gate E", 17, 18, 1, "force") : ("shelter gate W", 28, 18, 1, "force");
            yield return room.DoorOnLeft ? ("medium shelter W", 23, 18, 1, "force") : ("medium shelter E", 22, 18, 1, "force");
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

        foreach (var piece in room.Fittings) yield return (piece.Tile, piece.X, piece.Y, 1, "coil");

        if (style.Heaped && style.Signs)
        {
            // Pipes standing up out of the heaps, and old signs left on whatever is behind.
            for (int x = 3; x < room.Width - 3; x++)
                for (int y = 1; y < room.Height - 1; y++)
                {
                    if (Layout.At(room.Solid, x, y)) continue;
                    int roll = Hash(x, y, room.Name.Sum(c => c));
                    if (HeapedBehind(room, x, y, 1)) { if (roll % 45 == 0) yield return ("Small Asian Sign", x, y, 2, "geometry"); }
                    else if (HeapedBehind(room, x, y - 1, 1) && roll % 9 == 0)
                    {
                        int length = 4 + roll / 9 % 13;
                        for (int i = 0; i < length && y + i < room.Height && !room.Solid[x, y + i]; i++) yield return ("Vertical Pipe", x, y + i, 2, "geometry");
                    }
                    else if (HeapedBehind(room, x, y, 2) && roll % 70 == 0) yield return ("Small Asian Sign", x, y, 3, "geometry");
                }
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
                if (room.Solid[x, y] || room.Slope[x, y] || !room.Backing[x, y] || FromCoil(room, x, y) <= 4 || room.VerticalPole[x, y] || room.HorizontalPole[x, y]) return false;
        return true;
    }

    private static string Cell(Layout room, int x, int y) => $"{x + Left}, {room.Height - 1 - y + Top}";

    /// <summary>Rained's own numbers for shapes: 0 air, 1 solid, 2 to 5 slopes, 6 a thin floor, 7 a pipe opening.</summary>
    private static char Front(Layout room, int x, int y)
    {
        if (room.Pipes.Any(p => p.Mouth == (x, y))) return '7';
        if (Layout.At(room.Solid, x, y)) return '1';
        if (x < 0 || y < 0 || x >= room.Width || y >= room.Height) return '0';
        if (room.Thin[x, y]) return '6';
        if (!room.Slope[x, y]) return '0';
        bool wallLeft = Layout.At(room.Solid, x - 1, y), floor = Layout.At(room.Solid, x, y - 1);
        return floor ? (wallLeft ? '2' : '3') : (wallLeft ? '4' : '5');
    }

    /// <summary>The two layers behind: pillars and beams with panels missing, so the sky shows through in places.</summary>
    private static bool Behind(Layout room, int x, int y, int layer, bool clear)
    {
        if (Layout.At(room.Solid, x, y))
        {
            // Solid ground is solid all the way back, apart from round the gaps in its edges.
            return true;
        }
        bool backed = Layout.At(room.Backing, x, y);
        if (!backed)
        {
            // Open sky: only what is far off, and only in the farthest layer.
            if (layer == 1) return false;
            if (Layout.At(room.Distant, x, y)) return true;
            if (clear) return false;
            int tower = Floor(x, 9), height = 14 + Hash(tower, room.Name.Length, 2) % 22, width = 3 + Hash(tower, 3, 3) % 3;
            // Each one narrows towards the top, and about one in three is missing.
            if (y > height * 2 / 3) width -= 1 + Hash(tower, 9, 4) % 2;
            return Mod(tower, 3) != 1 && y < height && Mod(x, 9) < width;
        }
        // A strut one tile high is all beam. With panels missing it would hold nothing up.
        if (!Layout.At(room.Backing, x, y - 1) && !Layout.At(room.Backing, x, y + 1) && Layout.At(room.Backing, x - 1, y) | Layout.At(room.Backing, x + 1, y)) return true;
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

    /// <summary>Rubbish banked up behind the floors and hanging from the ceilings, with a cracked wall far behind if the room has a roof.</summary>
    private static bool HeapedBehind(Layout room, int x, int y, int layer)
    {
        if (Layout.At(room.Solid, x, y)) return true;
        int salt = room.Name.Sum(c => c) + layer * 31;
        int below = 1, above = 1;
        while (below < 40 && y - below >= 0 && !Layout.At(room.Solid, x, y - below)) below++;
        while (y + above < room.Height && !Layout.At(room.Solid, x, y + above)) above++;
        bool roofed = y + above < room.Height;

        double heap = layer == 1 ? 1 + 9 * Smooth(x / 6.0, (y - below) / 9.0, salt) : 3 + 16 * Smooth(x / 9.0, (y - below) / 9.0, salt);
        if (below <= heap) return true;
        if (roofed && above <= (layer == 1 ? 5 : 8) * Smooth(x / 5.0, (y + above) / 9.0, salt + 7)) return true;

        // Broken posts still standing in the rubbish.
        int post = Floor(x + salt, 17);
        if (Mod(x + salt, 17) < (layer == 1 ? 2 : 3) && Hash(post, layer, salt) % 5 < 2 && below < 9 + Hash(post, 3, salt) % 15) return true;
        if (!roofed || layer != 2 || Smooth(x / 10.0, y / 8.0, salt + 13) <= 0.42) return false;
        // The far wall crumbles away towards open sky, rather than stopping in a straight line.
        int ragged = 1 + (int)(10 * Smooth(y / 3.0, 0.5, salt + 21));
        for (int i = 1; i <= ragged; i++)
            if (UnderSky(room, x - i, y) || UnderSky(room, x + i, y)) return false;
        return true;
    }

    private static bool UnderSky(Layout room, int x, int y)
    {
        if (x < 0 || y < 0 || x >= room.Width) return false;
        while (y < room.Height && !room.Solid[x, y]) y++;
        return y >= room.Height;
    }

    /// <summary>How many tiles in from the nearest open space, up to 9. Open tiles are 0.</summary>
    private static int DepthInside(Layout room, int x, int y)
    {
        for (int depth = 0; depth < 9; depth++)
            for (int i = -depth; i <= depth; i++)
                if (!Layout.At(room.Solid, x + i, y + depth) || !Layout.At(room.Solid, x + i, y - depth)
                    || !Layout.At(room.Solid, x + depth, y + i) || !Layout.At(room.Solid, x - depth, y + i)) return depth;
        return 9;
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
        if (where == Where.DeepInside)
        {
            // Ragged at the edge, and complete a few tiles in.
            double inside = DepthInside(room, x, y) - 1 - 2.2 * Smooth(x / 3.0, y / 3.0, salt);
            return (char)('0' + (int)Math.Max(0, Math.Min(9, inside * 4)));
        }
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

    internal static double Smooth(double x, double y, int salt)
    {
        int left = (int)Math.Floor(x), bottom = (int)Math.Floor(y);
        double fx = x - left, fy = y - bottom;
        double At(int dx, int dy) => Hash(left + dx, bottom + dy, 50 + salt) % 1000 / 1000.0;
        return (At(0, 0) * (1 - fx) + At(1, 0) * fx) * (1 - fy) + (At(0, 1) * (1 - fx) + At(1, 1) * fx) * fy;
    }

    private static int Floor(int value, int size) => (int)Math.Floor(value / (double)size);
    private static int Mod(int value, int size) => ((value % size) + size) % size;

    internal static int Hash(int a, int b, int c)
    {
        unchecked
        {
            uint h = (uint)(a * 374761393 + b * 668265263 + c * 2147483029);
            h = (h ^ (h >> 13)) * 1274126177;
            return (int)((h ^ (h >> 16)) & 0x7fffffff);
        }
    }
}
