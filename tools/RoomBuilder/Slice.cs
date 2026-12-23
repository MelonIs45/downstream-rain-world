using System;
using System.Collections.Generic;
using System.Linq;

namespace Downstream.RoomBuilder;

/// <summary>A region: its rooms, where they sit on the map, what lives there and how each era looks.</summary>
internal sealed class RegionPlan
{
    public string Code = "";
    public string Title = "";
    public Look[] Looks = { };
    public Style Style = Scenery.WestWall;
    /// <summary>
    /// For the regions west of the start. Their rooms are written as if they ran from left to right, then Slice swaps left and right for all of it.
    /// So in the code for these, "right" is west in the game.
    /// </summary>
    public bool TurnedRound;
    /// <summary>Parts of the region built and coloured differently from the rest, and the rooms in each.</summary>
    public List<(Style Style, Look[] Looks, string[] Rooms)> Districts = new();
    /// <summary>Rooms, with the middle of each on the map, in tiles.</summary>
    public List<(Layout Room, int X, int Y)> Rooms = new();
    /// <summary>Rooms that are a different shape in one timeline. The game keeps the old name for them, so anything it remembers about the room still counts.</summary>
    public List<(string Timeline, string Room, Layout Instead)> Changed = new();
    /// <summary>Lines for the CREATURES section. {0} stands for the number of the room's first den.</summary>
    public List<(string Timelines, string Room, string Spawns)> Creatures = new();

    public (Style Style, Look[] Looks) Dressing(Layout room)
    {
        foreach ((Style style, Look[] looks, string[] rooms) in Districts)
            if (rooms.Contains(room.Name)) return (style, looks);
        return (Style, Looks);
    }
}

/// <summary>
/// Everything playable so far: the Gutterlands, the Middens, the first of the Sluiceworks and the Rootdeep, and the start of both walls, each with a stand-in tower on top.
/// </summary>
internal static class Slice
{
    public const string MiddensGate = "gate_dgut_dmid", WallGate = "gate_dmid_dwwl", DeepwayGate = "gate_dmid_drot", SluiceGate = "gate_dgut_dslu", EastGate = "gate_dslu_dewl";
    /// <summary>
    /// Every karma gate, with what it costs to go through from the left and from the right.
    /// Swapped means the region named first is on the right. The in-game map needs telling, or it shows the wrong side's karma.
    /// </summary>
    public static readonly (string Name, int FromLeft, int FromRight, bool Swapped)[] Gates =
        { (MiddensGate, 1, 2, true), (WallGate, 2, 3, true), (DeepwayGate, 1, 1, false), (SluiceGate, 3, 1, false), (EastGate, 3, 2, false) };
    public const string Forebear = "DownstreamForebear", HeirWest = "DownstreamHeirWest", HeirEast = "DownstreamHeirEast";

    public static List<RegionPlan> Build()
    {
        Layout middensGate = Gate(MiddensGate, "DMID_A01", "DGUT_C01"), wallGate = Gate(WallGate, "DWWL_A01", "DMID_A06"), deepwayGate = Gate(DeepwayGate, "DMID_C03", "DROT_A01"),
            sluiceGate = Gate(SluiceGate, "DGUT_A09", "DSLU_A01"), eastGate = Gate(EastGate, "DSLU_D01", "DEWL_A01");
        var regions = new List<RegionPlan>
        {
            Gutterlands.Region(middensGate, sluiceGate),
            Sluiceworks.Region(sluiceGate, eastGate),
            EastWall.Region(eastGate),
            Middens.Region(middensGate, wallGate, deepwayGate),
            Rootdeep.Region(deepwayGate),
            new()
            {
                Code = "DWWL",
                Title = "West Wall",
                TurnedRound = true,
                Looks = new Look[]
                {
                    new("", 29, "Fog-0.3-20-20, Flies-0.1-20-20, "),
                    new("-downstreamheirwest", 13, "Fog-0.4-20-20, Desaturation-0.2-20-20, ", Rain: Parts.LightRain, Cold: Parts.Creeping),
                    new("-downstreamheireast", 14, "Fog-0.35-20-20, ", Cold: Parts.Deep),
                },
                Rooms = { (wallGate, 0, 0), (Foot(), 72, 0), (Climb(), 152, 40), (Shelter("dwwl_s01", "DWWL_B01"), 222, 40), (Tower(), 232, 92) },
                Creatures =
                {
                    (Forebear, "DWWL_A01", "{0}-Blue"),
                    (Forebear, "DWWL_B01", "{0}-Blue"),
                    (HeirWest, "DWWL_A01", "{0}-White"),
                    (HeirWest, "DWWL_B01", "{0}-White"),
                    (HeirEast, "DWWL_A01", "{0}-Blue"),
                    (HeirEast, "DWWL_B01", "{0}-Blue"),
                },
            },
        };
        foreach (RegionPlan region in regions.Where(r => r.TurnedRound)) TurnRound(region);
        foreach (RegionPlan region in regions) FaceShelters(region);
        Journey.Measure(regions, "dgut_a01", "dwwl_a01", "dewl_a01");
        foreach (RegionPlan region in regions)
            foreach ((_, string name, Layout instead) in region.Changed)
                instead.Progress.AddRange(region.Rooms.First(r => string.Equals(r.Room.Name, name, StringComparison.OrdinalIgnoreCase)).Room.Progress);
        return regions;
    }

    /// <summary>Swaps left and right for a whole region. Gates belong to both of their regions, so they are written the right way round to begin with.</summary>
    private static void TurnRound(RegionPlan region)
    {
        foreach (Layout room in region.Rooms.Select(r => r.Room).Concat(region.Changed.Select(c => c.Instead)))
            if (!room.Gate && !room.Shelter) room.TurnRound();
        for (int i = 0; i < region.Rooms.Count; i++) region.Rooms[i] = (region.Rooms[i].Room, -region.Rooms[i].X, region.Rooms[i].Y);
    }

    /// <summary>Puts each shelter's door on the side you arrive from. A pipe heading right leads to a door on the left. Any other leads to one on the right.</summary>
    private static void FaceShelters(RegionPlan region)
    {
        for (int i = 0; i < region.Rooms.Count; i++)
        {
            (Layout room, int x, int y) = region.Rooms[i];
            if (!room.Shelter) continue;
            Pipe way = region.Rooms.SelectMany(r => r.Room.Pipes).First(p => string.Equals(p.Target, room.Name, StringComparison.OrdinalIgnoreCase));
            region.Rooms[i] = (Shelter(room.Name, room.Pipes[0].Target, way.End.X > way.Mouth.X), x, y);
        }
    }

    /// <summary>One screen of solid rock, ready to be carved into.</summary>
    internal static Layout Screens(string name, int across, int up)
    {
        var room = new Layout(name, 68 * across, 38 * up);
        room.Block(0, 0, room.Width - 1, room.Height - 1);
        for (int y = 0; y < up; y++)
            for (int x = 0; x < across; x++)
                room.Cameras.Add((-20 + 1360 * x, -20 + 760 * y));
        return room;
    }

    internal static void Pole(Layout room, int x, int bottom, int top) => room.Fill(room.VerticalPole, x, bottom, x, top);
    internal static void Rail(Layout room, int left, int right, int y) => room.Fill(room.HorizontalPole, left, y, right, y);

    /// <summary>Fruit hangs from whatever is overhead.</summary>
    private static void Fruit(Layout room, params (int X, int Y)[] spots)
    {
        foreach ((int x, int y) in spots) room.Place("DangleFruit", x, y, "0~0~2~3");
    }

    /// <summary>
    /// The door machinery needs this exact shape: a chamber, a short corridor, then the pipe. FaceShelters picks the side.
    /// The chamber stays put either way, so anything stored in it is still inside.
    /// </summary>
    internal static Layout Shelter(string name, string target, bool doorOnLeft = false)
    {
        var room = new Layout(name, 48, 35) { Shelter = true, DoorOnLeft = doorOnLeft };
        room.Block(0, 0, 47, 34).Carve(20, 16, 25, 20);
        if (doorOnLeft) room.Carve(15, 18, 19, 18).AddPipe(PipeKind.Exit, target, 14, 18, -1, 0, 7);
        else room.Carve(26, 18, 30, 18).AddPipe(PipeKind.Exit, target, 31, 18, 1, 0, 7);
        room.Cameras.Add((-220, -30));
        return room;
    }

    /// <summary>Karma gates are drawn by the game at fixed places, so every gate has the same corridor and three doorways.</summary>
    private static Layout Gate(string name, string leftRoom, string rightRoom)
    {
        var room = new Layout(name, 48, 35) { Gate = true };
        room.Block(0, 0, 47, 34).Carve(4, 8, 43, 16);
        // Shallow recesses between the doors, above and below, and a shaft over each chamber for the machinery.
        foreach ((int left, int right) in new[] { (9, 13), (16, 22), (25, 31), (34, 38) }) room.Carve(left, 17, right, 17).Carve(left, 7, right, 7);
        room.Carve(18, 18, 20, 21).Carve(27, 18, 29, 21);
        room.AddPipe(PipeKind.Exit, leftRoom, 3, 8, -1, 0, 4);
        room.AddPipe(PipeKind.Exit, rightRoom, 44, 8, 1, 0, 4);
        room.Cameras.Add((-220, -1));
        room.Soften(1);
        return room;
    }

    /// <summary>The foot of the West Wall, open to the sky.</summary>
    private static Layout Foot()
    {
        Layout room = Screens("dwwl_a01", 1, 1);
        room.OpenBorder = true;
        room.Fill(room.Solid, 4, 6, 45, 37, false);
        room.Fill(room.Backing, 38, 6, 45, 37);
        room.Ledge(18, 14, 30, 15).Block(38, 13, 45, 14).Block(38, 21, 45, 22).Block(0, 22, 9, 37);
        Pole(room, 34, 6, 17);
        Pole(room, 36, 13, 24);
        room.Place("DownstreamTetherSpool", 24, 16);
        // Practice before the wall: a seed by the door, and a gentle ride up to the first ledge. Falling only costs a few steps.
        room.Place("DownstreamSailSeed", 9, 6);
        room.PlaceUpdraft(12, 6, 17, 21);
        room.Place("DownstreamSailSeed", 42, 23);
        room.Hearth(20, 6, 0);
        Fruit(room, (24, 11), (41, 18), (42, 10));
        room.PlaceSpear(27, 16);
        room.AddPipe(PipeKind.Exit, WallGate.ToUpperInvariant(), 3, 6, -1, 0, 4);
        room.AddPipe(PipeKind.Exit, "DWWL_B01", 46, 23, 1, 0, 6);
        room.AddPipe(PipeKind.Den, "", 46, 15, 1, 0, 5);
        room.Soften(5);
        return room;
    }

    /// <summary>Milestone 4's test wall, with a shelter in the nook and the tower above.</summary>
    private static Layout Climb()
    {
        Layout room = WestWallTest.Build("dwwl_b01");
        room.Pipes.Clear();
        room.AddPipe(PipeKind.Exit, "DWWL_A01", 46, 6, 1, 0, 7);
        room.AddPipe(PipeKind.Exit, "DWWL_S01", 57, 63, 1, 0, 6);
        room.AddPipe(PipeKind.Exit, "DWWL_T01", 46, 103, 1, 0, 7);
        room.AddPipe(PipeKind.Den, "", 46, 27, 1, 0, 6);
        Fruit(room, (30, 57), (42, 21), (24, 97), (35, 37));
        room.Hearth(52, 63, 0);
        return room;
    }

    /// <summary>The stand-in for the west tower.</summary>
    private static Layout Tower()
    {
        Layout room = Screens("dwwl_t01", 1, 1);
        // The Heir starts here, and the game drops new players in at (15, 25). That is (52, 25) before the region is turned round.
        room.Keep(52, 25);
        room.Carve(8, 6, 53, 31).Block(29, 6, 38, 8).Block(8, 27, 20, 31).Block(47, 26, 53, 31).Block(44, 14, 53, 15);
        Pole(room, 42, 6, 17);
        room.Place("DownstreamBeacon", 33, 9);
        room.Place("DownstreamKeyPainting", 33, 16);
        room.Place("DownstreamSailSeed", 49, 16);
        Fruit(room, (22, 28), (45, 28));
        room.AddPipe(PipeKind.Exit, "DWWL_B01", 7, 6, -1, 0, 6);
        room.Soften(5);
        return room;
    }
}
