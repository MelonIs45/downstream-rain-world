using System.Collections.Generic;

namespace Downstream.RoomBuilder;

/// <summary>A region: its rooms, where they sit on the map, what lives there and how each era looks.</summary>
internal sealed class RegionPlan
{
    public string Code = "";
    public string Title = "";
    public Look[] Looks = { };
    /// <summary>Rooms, with the middle of each on the map, in tiles.</summary>
    public List<(Layout Room, int X, int Y)> Rooms = new();
    /// <summary>Lines for the CREATURES section. {0} stands for the number of the room's first den.</summary>
    public List<(string Timelines, string Room, string Spawns)> Creatures = new();
}

/// <summary>
/// Milestone 5's small slice: the Gutterlands, one karma gate, and the foot of the West Wall with a stand-in tower on top.
/// The gate joins them directly for now. The Middens will go in between in milestone 6.
/// </summary>
internal static class Slice
{
    public const string GateName = "gate_dgut_dwwl";
    private const string Forebear = "DownstreamForebear", HeirWest = "DownstreamHeirWest", HeirEast = "DownstreamHeirEast";

    public static List<RegionPlan> Build()
    {
        Layout gate = Gate();
        return new List<RegionPlan>
        {
            new()
            {
                Code = "DGUT",
                Title = "Gutterlands",
                Looks = new Look[]
                {
                    new("", 9, "Flies-0.3-20-20, "),
                    new("-downstreamheirwest", 13, "Fog-0.3-20-20, Desaturation-0.2-20-20, "),
                    new("-downstreamheireast", 14, "Fog-0.35-20-20, "),
                },
                Rooms = { (Washout(), 0, 0), (Terraces(), 112, 0), (Shelter("dgut_s01", "DGUT_A02"), 158, 50), (Shaft(), 224, 10), (Camp(), 302, -4), (gate, 296, 46) },
                Creatures =
                {
                    (Forebear, "DGUT_A02", "{0}-Green"),
                    (Forebear, "DGUT_A03", "{0}-Pink"),
                    (Forebear, "DGUT_A04", "{0}-Scavenger-2"),
                    (Forebear, "OFFSCREEN", "0-Scavenger-3"),
                    (HeirWest, "DGUT_A02", "{0}-White"),
                    (HeirWest, "DGUT_A03", "{0}-Green"),
                    (HeirEast, "DGUT_A02", "{0}-Green"),
                    (HeirEast, "DGUT_A03", "{0}-Pink"),
                    ($"{HeirWest},{HeirEast}", "DGUT_A04", "{0}-Scavenger-2"),
                    ($"{HeirWest},{HeirEast}", "OFFSCREEN", "0-Scavenger-3"),
                },
            },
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
    }

    /// <summary>One screen of solid rock, ready to be carved into.</summary>
    private static Layout Screens(string name, int across, int up)
    {
        var room = new Layout(name, 68 * across, 38 * up);
        room.Block(0, 0, room.Width - 1, room.Height - 1);
        for (int y = 0; y < up; y++)
            for (int x = 0; x < across; x++)
                room.Cameras.Add((-20 + 1360 * x, -20 + 760 * y));
        return room;
    }

    private static void Pole(Layout room, int x, int bottom, int top) => room.Fill(room.VerticalPole, x, bottom, x, top);
    private static void Rail(Layout room, int left, int right, int y) => room.Fill(room.HorizontalPole, left, y, right, y);

    /// <summary>Fruit hangs from whatever is overhead.</summary>
    private static void Fruit(Layout room, params (int X, int Y)[] spots)
    {
        foreach ((int x, int y) in spots) room.Place("DangleFruit", x, y, "0~0~2~3");
    }

    /// <summary>Where the flood leaves the Forebear.</summary>
    private static Layout Washout()
    {
        Layout room = Screens("dgut_a01", 1, 1);
        room.Carve(5, 6, 62, 29).Block(5, 6, 16, 12).Block(17, 6, 26, 9).Ledge(34, 19, 46, 20).Block(5, 24, 11, 29).Block(54, 25, 62, 29);
        Pole(room, 40, 6, 18);
        Pole(room, 32, 14, 24);
        Rail(room, 47, 62, 14);
        Fruit(room, (20, 26), (37, 16), (50, 26));
        room.PlaceSpear(13, 13);
        room.AddPipe(PipeKind.Exit, "DGUT_A02", 63, 6, 1, 0, 5);
        room.Soften(5);
        return room;
    }

    /// <summary>Two screens of green drainage terraces around a pool.</summary>
    private static Layout Terraces()
    {
        Layout room = Screens("dgut_a02", 2, 1);
        room.Carve(4, 6, 131, 30).Block(4, 6, 30, 8).Ledge(14, 14, 28, 15).Ledge(36, 19, 50, 20).Ledge(84, 12, 98, 13).Block(104, 18, 131, 19).Block(60, 26, 74, 30);
        // The pool, with rails above it for anyone who would rather stay dry.
        room.Carve(55, 2, 78, 5);
        room.WaterLevel = 4;
        Pole(room, 32, 6, 20);
        Pole(room, 82, 6, 14);
        Pole(room, 101, 6, 21);
        Rail(room, 55, 78, 11);
        Fruit(room, (21, 11), (43, 16), (67, 23), (91, 9), (112, 15), (124, 27));
        room.PlaceSpear(90, 14);
        room.AddPipe(PipeKind.Exit, "DGUT_A01", 3, 9, -1, 0, 4);
        room.AddPipe(PipeKind.Exit, "DGUT_S01", 132, 20, 1, 0, 4);
        room.AddPipe(PipeKind.Exit, "DGUT_A03", 132, 6, 1, 0, 4);
        room.AddPipe(PipeKind.Den, "", 30, 6, -1, 0, 5);
        room.Soften(5);
        return room;
    }

    /// <summary>A drain two screens tall, climbed by poles or by rope.</summary>
    private static Layout Shaft()
    {
        Layout room = Screens("dgut_a03", 1, 2);
        room.Carve(14, 6, 54, 69).Block(14, 16, 26, 17).Block(40, 24, 54, 25).Block(14, 34, 28, 35).Block(38, 44, 54, 45).Block(14, 54, 28, 55).Block(38, 62, 54, 63);
        Pole(room, 30, 6, 19);
        Pole(room, 36, 16, 27);
        Pole(room, 31, 24, 37);
        Pole(room, 35, 34, 47);
        Pole(room, 31, 44, 57);
        Pole(room, 35, 54, 65);
        Fruit(room, (20, 13), (47, 21), (21, 31), (46, 41));
        room.Place("DownstreamTetherSpool", 18, 18);
        room.Place("DownstreamTetherSpool", 22, 36);
        room.AddPipe(PipeKind.Exit, "DGUT_A02", 13, 6, -1, 0, 6);
        room.AddPipe(PipeKind.Exit, "DGUT_A04", 55, 26, 1, 0, 6);
        room.AddPipe(PipeKind.Exit, GateName.ToUpperInvariant(), 55, 64, 1, 0, 6);
        room.AddPipe(PipeKind.Den, "", 55, 6, 1, 0, 5);
        room.Soften(5);
        return room;
    }

    /// <summary>A small scavenger camp, off the main path.</summary>
    private static Layout Camp()
    {
        Layout room = Screens("dgut_a04", 1, 1);
        room.Carve(6, 6, 61, 24).Block(24, 6, 36, 8).Block(46, 13, 61, 14).Block(12, 15, 22, 16).Block(6, 21, 18, 24);
        Pole(room, 44, 6, 16);
        Pole(room, 23, 9, 18);
        Fruit(room, (17, 12), (54, 10), (40, 21));
        foreach ((int x, int y) in new[] { (28, 9), (31, 9), (55, 15) }) room.PlaceSpear(x, y);
        room.AddPipe(PipeKind.Exit, "DGUT_A03", 5, 6, -1, 0, 5);
        room.AddPipe(PipeKind.Den, "", 62, 6, 1, 0, 4);
        room.AddPipe(PipeKind.ScavengerHole, "", 62, 15, 1, 0, 4);
        room.Soften(5);
        return room;
    }

    /// <summary>The door machinery needs this exact shape: a chamber, a short corridor, then the pipe.</summary>
    private static Layout Shelter(string name, string target)
    {
        var room = new Layout(name, 48, 35) { Shelter = true };
        room.Block(0, 0, 47, 34).Carve(20, 16, 25, 20).Carve(26, 18, 30, 18);
        room.AddPipe(PipeKind.Exit, target, 31, 18, 1, 0, 7);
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
        room.AddPipe(PipeKind.Exit, "DGUT_A03", 3, 8, -1, 0, 4);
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
