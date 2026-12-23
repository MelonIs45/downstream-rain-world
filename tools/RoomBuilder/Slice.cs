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
    /// <summary>Parts of the region built and coloured differently from the rest, and the rooms in each.</summary>
    public List<(Style Style, Look[] Looks, string[] Rooms)> Districts = new();
    /// <summary>Rooms, with the middle of each on the map, in tiles.</summary>
    public List<(Layout Room, int X, int Y)> Rooms = new();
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
/// The playable slice: the Gutterlands, one karma gate, and the foot of the West Wall with a stand-in tower on top.
/// The gate joins them directly for now. The Middens will go in between in milestone 6.
/// </summary>
internal static class Slice
{
    public const string GateName = "gate_dgut_dwwl";
    public const string Forebear = "DownstreamForebear", HeirWest = "DownstreamHeirWest", HeirEast = "DownstreamHeirEast";

    public static List<RegionPlan> Build()
    {
        Layout gate = Gate();
        var regions = new List<RegionPlan>
        {
            Gutterlands.Region(gate),
            new()
            {
                Code = "DWWL",
                Title = "West Wall",
                Looks = new Look[]
                {
                    new("", 29, "Fog-0.3-20-20, Flies-0.1-20-20, "),
                    new("-downstreamheirwest", 13, "Fog-0.4-20-20, Desaturation-0.2-20-20, "),
                    new("-downstreamheireast", 14, "Fog-0.35-20-20, "),
                },
                Rooms = { (gate, 0, 0), (Foot(), 72, 0), (Climb(), 152, 40), (Shelter("dwwl_s01", "DWWL_B01"), 222, 40), (Tower(), 232, 92) },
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
        foreach (RegionPlan region in regions) FaceShelters(region);
        return regions;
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
    private static Layout Gate()
    {
        var room = new Layout(GateName, 48, 35) { Gate = true };
        room.Block(0, 0, 47, 34).Carve(4, 8, 43, 16);
        // Shallow recesses between the doors, above and below, and a shaft over each chamber for the machinery.
        foreach ((int left, int right) in new[] { (9, 13), (16, 22), (25, 31), (34, 38) }) room.Carve(left, 17, right, 17).Carve(left, 7, right, 7);
        room.Carve(18, 18, 20, 21).Carve(27, 18, 29, 21);
        room.AddPipe(PipeKind.Exit, "DGUT_C01", 3, 8, -1, 0, 4);
        room.AddPipe(PipeKind.Exit, "DWWL_A01", 44, 8, 1, 0, 4);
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
        Fruit(room, (24, 11), (41, 18), (42, 10));
        room.PlaceSpear(27, 16);
        room.AddPipe(PipeKind.Exit, GateName.ToUpperInvariant(), 3, 6, -1, 0, 4);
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
        return room;
    }

    /// <summary>The stand-in for the west tower.</summary>
    private static Layout Tower()
    {
        Layout room = Screens("dwwl_t01", 1, 1);
        // The Heir starts here, and the game drops new players in at (15, 25).
        room.Carve(8, 6, 53, 31).Block(29, 6, 38, 8).Block(8, 27, 20, 31).Block(47, 26, 53, 31).Block(44, 14, 53, 15);
        Pole(room, 42, 6, 17);
        room.Place("DownstreamBeacon", 33, 9);
        room.Place("DownstreamSailSeed", 49, 16);
        Fruit(room, (22, 28), (45, 28));
        room.AddPipe(PipeKind.Exit, "DWWL_B01", 7, 6, -1, 0, 6);
        room.Soften(5);
        return room;
    }
}
