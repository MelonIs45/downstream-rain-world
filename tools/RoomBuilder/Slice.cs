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
    /// <summary>Parts of the region with a name of their own, which the game shows on the way in. Every other room goes by the region's name.</summary>
    public List<(string Name, string[] Rooms)> Named = new();
    /// <summary>
    /// Rooms with no name, so that nothing is shown until the next room that has one. For places where the name should wait for the view.
    /// The game does this at about one gate in four: coming out of Five Pebbles, "The Wall" waits for the open air.
    /// </summary>
    public string[] Quiet = { };

    /// <summary>The name the game shows for a room. Gates and shelters never have one, as in the game's own regions.</summary>
    public string NameOf(Layout room)
    {
        if (room.Gate || room.Shelter || Quiet.Contains(room.Name)) return "";
        foreach ((string name, string[] rooms) in Named)
            if (rooms.Contains(room.Name)) return name;
        return Title;
    }

    /// <summary>Rooms, with the middle of each on the map, in tiles.</summary>
    public List<(Layout Room, int X, int Y)> Rooms = new();
    /// <summary>Rooms that are a different shape in one timeline. The game keeps the old name for them, so anything it remembers about the room still counts.</summary>
    public List<(string Timeline, string Room, Layout Instead)> Changed = new();
    /// <summary>For a region that reaches the clouds: how high they start, and where they are left behind. In pixels up the in-game map.</summary>
    public int? CloudsFrom, CloudsTo;
    /// <summary>What different creatures think of a room, in the form the game's own properties files use.</summary>
    public List<(string Room, string Opinions)> Attractions = new();
    /// <summary>Lines for the CREATURES section. {0} stands for the number of the room's first den.</summary>
    public List<(string Timelines, string Room, string Spawns)> Creatures = new();

    public (Style Style, Look[] Looks) Dressing(Layout room)
    {
        // A room where things have fallen looks like the one it replaces, unless it says otherwise.
        foreach (string known in new[] { room.Name, Slice.Before(room.Name) })
            foreach ((Style style, Look[] looks, string[] rooms) in Districts)
                if (rooms.Contains(known)) return (style, looks);
        return (Style, Looks);
    }
}

/// <summary>
/// Everything playable so far: the Gutterlands, the Middens, the first of the Sluiceworks and the Rootdeep, both walls, the canopy between them and the spires on top.
/// </summary>
internal static class Slice
{
    public const string MiddensGate = "gate_dgut_dmid", WallGate = "gate_dmid_dwwl", DeepwayGate = "gate_dmid_drot", SluiceGate = "gate_dgut_dslu", RootGate = "gate_dgut_drot", SluiceRootGate = "gate_dslu_drot", EastGate = "gate_dslu_dewl",
        WestSpireGate = "gate_dspr_dwwl", EastSpireGate = "gate_dewl_dspr",
        CanopyGate = "gate_dgut_dcan", MiddensCanopyGate = "gate_dmid_dcan", WestCanopyGate = "gate_dwwl_dcan", EastCanopyGate = "gate_dcan_dewl";
    internal static string GateName(string gate) => gate.ToUpperInvariant();
    /// <summary>
    /// Every karma gate, with what it costs to go through from the left and from the right.
    /// Swapped means the region named first is on the right. The in-game map needs telling, or it shows the wrong side's karma.
    /// </summary>
    public static readonly (string Name, int FromLeft, int FromRight, bool Swapped)[] Gates =
        { (MiddensGate, 1, 2, true), (WallGate, 2, 3, true), (DeepwayGate, 1, 1, false), (RootGate, 1, 1, false), (SluiceRootGate, 1, 1, false), (SluiceGate, 3, 1, false), (EastGate, 3, 2, false),
          (WestSpireGate, 1, 4, false), (EastSpireGate, 4, 1, false),
          (CanopyGate, 5, 2, false), (MiddensCanopyGate, 5, 2, false), (WestCanopyGate, 3, 3, false), (EastCanopyGate, 3, 3, false) };
    public const string Forebear = "DownstreamForebear", HeirWest = "DownstreamHeirWest", HeirEast = "DownstreamHeirEast";

    /// <summary>What the Heir finds fallen down has the old name with this on the end. Its cuts and its look are the old room's.</summary>
    private const string Fallen = "down";
    internal static string Before(string room) => room.EndsWith(Fallen) ? room.Substring(0, room.Length - Fallen.Length) : room;

    public static List<RegionPlan> Build()
    {
        Layout middensGate = Gate(MiddensGate, "DMID_A01", "DGUT_C01"), wallGate = Gate(WallGate, "DWWL_A01", "DMID_A06"), deepwayGate = Gate(DeepwayGate, "DMID_C03", "DROT_A01"), rootGate = Gate(RootGate, "DGUT_E08", "DROT_A03"), sluiceRootGate = Gate(SluiceRootGate, "DSLU_H06", "DROT_B01"),
            sluiceGate = Gate(SluiceGate, "DGUT_A09", "DSLU_A01"), eastGate = Gate(EastGate, "DSLU_D01", "DEWL_A01"),
            westSpireGate = Gate(WestSpireGate, "DSPR_W01", "DWWL_E02"), eastSpireGate = Gate(EastSpireGate, "DEWL_E02", "DSPR_E01"),
            canopyGate = Gate(CanopyGate, "DGUT_B02", "DCAN_A01"), middensCanopyGate = Gate(MiddensCanopyGate, "DMID_B02", "DCAN_A04"),
            westCanopyGate = Gate(WestCanopyGate, "DWWL_C06", "DCAN_C04"), eastCanopyGate = Gate(EastCanopyGate, "DCAN_D04", "DEWL_C06");
        var regions = new List<RegionPlan>
        {
            Gutterlands.Region(middensGate, sluiceGate, canopyGate, rootGate),
            Sluiceworks.Region(sluiceGate, eastGate, sluiceRootGate),
            EastWall.Region(eastGate, eastSpireGate, eastCanopyGate),
            Middens.Region(middensGate, wallGate, deepwayGate, middensCanopyGate),
            Rootdeep.Region(deepwayGate, rootGate, sluiceRootGate),
            WestWall.Region(wallGate, westSpireGate, westCanopyGate),
            TwinSpires.Region(westSpireGate, eastSpireGate),
            CableCanopy.Region(canopyGate, middensCanopyGate, westCanopyGate, eastCanopyGate),
        };
        foreach (RegionPlan region in regions.Where(r => r.TurnedRound)) TurnRound(region);
        foreach (Layout room in regions.SelectMany(r => r.Rooms.Select(p => p.Room).Concat(r.Changed.Select(c => c.Instead))).Distinct())
            if ((Framing.CutsIn(room.Name) ?? Framing.CutsIn(Before(room.Name))) is { } cuts) room.Cut(cuts);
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
}
