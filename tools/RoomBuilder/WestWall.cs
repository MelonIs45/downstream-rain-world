using System.Linq;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The West Wall: Still Water's side, dry and rusting. All 22 rooms, in four bands, with the west spire on top.
///   Skirt: A01 foot, B01 climb (ropes or sails), or inside by A02 boilers, A03 flue, A04 grilles.
///   Face: C01 lip, C02 sheer (ropes or sails), or inside by C03 ribs, C04 fan hall. C05 overhang, and C06 cable anchor out over the drop.
///   Cloudline: D05 weathervane, D01 cloud step, D02 blind climb (ropes or sails), or inside by D03 ducts. D04 is where a piece is missing.
///   Crown: E01 above the clouds, which has to be climbed with gear, E03 relay, E02 colonnade, with the gate to the spire. No rain gets this high.
/// The outside is the way most people should go, for the view: open sky, nothing underneath, and most of the food and gear.
/// The inside needs no gear, but it is the harder way: longer, dark, and full of things that wait for you. It is out of the cold. Every band can be left for the other way at its top.
/// Shelters: S01 off the climb, S02 partway up the sheer and S03 at the top. Only three, because the game's own Wall has two for half the size.
/// The gate to the Cable Canopy is at C06, along the cable that is still made fast to it.
/// This region is west of the start, so Slice swaps left and right for all of it. The wall is on the right here, and on the left in the game.
/// </summary>
internal static class WestWall
{
    private const string Clouds = "AboveCloudsView-1-20-20, ";

    public static RegionPlan Region(Layout middensGate, Layout spireGate, Layout canopyGate)
    {
        // The haze thickens up to the clouds and is gone above them.
        Look[] Outside(float fog, string more = "") => new Look[]
        {
            new("", 29, $"Fog-{fog}-20-20, Flies-0.1-20-20, {more}"),
            new("-downstreamheirwest", 13, $"Fog-{(float)System.Math.Round(fog + 0.1, 2)}-20-20, Desaturation-0.2-20-20, {more}", Rain: LightRain, Cold: Creeping),
            new("-downstreamheireast", 14, $"Fog-{(float)System.Math.Round(fog + 0.05, 2)}-20-20, {more}", Cold: Deep),
        };
        // Behind the panels it never freezes.
        Look[] inside = Outside(0.2f).Select(look => look with { Cold = 0, Effects = look.Effects.Replace("Flies-0.1-20-20, ", "") }).ToArray();

        // And hardly any light gets in: half mixed with the palette of the game's own mouse rooms, as in the East Wall.
        Look[] dark = inside.Select(look => look with { Along = 10, Blend = 0.5f }).ToArray();

        var region = new RegionPlan
        {
            Code = "DWWL",
            Title = "West Wall",
            // Nothing is shown until the first open air, whichever way they climb.
            Quiet = new[] { "dwwl_a01", "dwwl_a02", "dwwl_a03", "dwwl_a04" },
            TurnedRound = true,
            CloudsFrom = 10500,
            CloudsTo = 23500,
            Looks = Outside(0.3f),
            Districts =
            {
                (Scenery.WestHalls, dark, new[] { "dwwl_a02", "dwwl_a03", "dwwl_a04", "dwwl_c03", "dwwl_c04", "dwwl_d03" }),
                (Scenery.WestHalls, inside, new[] { "dwwl_e03", "dwwl_s02", "dwwl_s03" }),
                (Scenery.WestHeights, Outside(0.55f, Clouds), new[] { "dwwl_d01", "dwwl_d02", "dwwl_d04", "dwwl_d05" }),
                (Scenery.WestHeights, Outside(0.1f, Clouds), new[] { "dwwl_e01", "dwwl_e02" }),
            },
            Rooms =
            {
                (middensGate, 0, 0), (A01(), 72, 0), (B01(), 152, 40), (Shelter("dwwl_s01", "DWWL_B01"), 222, 40),
                (A02(), 190, -50), (A03(), 300, 0), (A04(), 408, 66),
                (C01(), 300, 150), (C02(), 266, 310), (C03(), 452, 240), (C04(), 452, 330), (Shelter("dwwl_s02", "DWWL_C02"), 326, 290),
                (C05(), 340, 490), (C06(), 190, 525),
                (D05(), 180, 604), (D01(), 340, 600), (D02(), 270, 745), (D03(), 430, 700), (D04(), 370, 890),
                (E01(), 330, 1020), (E03(), 410, 1040), (E02(), 380, 1130), (Shelter("dwwl_s03", "DWWL_E02"), 480, 1125), (spireGate, 480, 1180), (canopyGate, 92, 560),
            },
        };
        // Sections of it are missing by the Heir's time, whichever way she fell.
        foreach ((string room, Layout instead) in new[]
        {
            ("DWWL_C01", C01(true)), ("DWWL_C02", C02(true)), ("DWWL_C04", C04(true)), ("DWWL_C05", C05(true)), ("DWWL_C06", C06Fallen()),
            ("DWWL_D02", D02(true)), ("DWWL_D04", D04(true)), ("DWWL_D05", D05(true)), ("DWWL_E01", E01(true)), ("DWWL_E02", E02(true)),
        })
            region.Changed.Add(($"{HeirWest},{HeirEast}", room, instead));
        foreach (Layout room in region.Rooms.Select(r => r.Room).Concat(region.Changed.Select(c => c.Instead)))
            if (!room.Gate && !room.Shelter && room.Name is not ("dwwl_a01" or "dwwl_b01")) room.Tidy();

        void Live(string timelines, params (string Room, string Spawns)[] creatures)
        {
            foreach ((string room, string spawns) in creatures) region.Creatures.Add((timelines, room, spawns));
        }
        // What lives inside mostly waits in the dark for something to come by, and is worse than what climbs about outside.
        Live(Forebear, ("DWWL_A01", "{0}-Blue"), ("DWWL_B01", "{0}-Blue"), ("DWWL_A02", "{0}-Pink-2"), ("DWWL_A03", "{0}-DropBug-2"), ("DWWL_A04", "{0}-BigSpider-2"),
            ("DWWL_C01", "{0}-Blue"), ("DWWL_C02", "{0}-White"), ("DWWL_C03", "{0}-BigSpider-3"), ("DWWL_C04", "{0}-Centipede-2"), ("DWWL_C05", "{0}-White"), ("DWWL_C06", "{0}-Yellow-4"),
            ("DWWL_D01", "{0}-Blue"), ("DWWL_D02", "{0}-White"), ("DWWL_D03", "{0}-SpitterSpider-2"), ("DWWL_D04", "{0}-Red"), ("OFFSCREEN", "0-Vulture-3"));
        // White lizards rule it once it freezes, and there is hardly anything left for vultures.
        Live(HeirWest, ("DWWL_A01", "{0}-White"), ("DWWL_B01", "{0}-White"), ("DWWL_A02", "{0}-Pink-2"), ("DWWL_A04", "{0}-BigSpider-2"),
            ("DWWL_C01", "{0}-White"), ("DWWL_C02", "{0}-White-2"), ("DWWL_C03", "{0}-BigSpider-2"), ("DWWL_C04", "{0}-White-3"), ("DWWL_C05", "{0}-White"), ("DWWL_C06", "{0}-Yellow-2"),
            ("DWWL_D02", "{0}-White"), ("DWWL_D03", "{0}-DropBug-2"), ("DWWL_D04", "{0}-White-2"), ("OFFSCREEN", "0-Vulture-1"));
        Live(HeirEast, ("DWWL_A01", "{0}-Blue"), ("DWWL_B01", "{0}-Blue"), ("DWWL_A02", "{0}-Pink-2"), ("DWWL_A03", "{0}-DropBug-2"), ("DWWL_A04", "{0}-BigSpider-2"),
            ("DWWL_C01", "{0}-White"), ("DWWL_C02", "{0}-White-2"), ("DWWL_C03", "{0}-BigSpider-3"), ("DWWL_C04", "{0}-Centipede-2"), ("DWWL_C05", "{0}-White-2"), ("DWWL_C06", "{0}-Yellow-3"),
            ("DWWL_D01", "{0}-White"), ("DWWL_D02", "{0}-White"), ("DWWL_D03", "{0}-SpitterSpider-2"), ("DWWL_D04", "{0}-White-2"), ("OFFSCREEN", "0-Vulture-1"));
        return region;
    }

    /// <summary>Takes the back wall away, so there is only sky behind.</summary>
    internal static void Open(Layout room, int left, int bottom, int right, int top)
    {
        room.Fill(room.Solid, left, bottom, right, top, false);
        room.Fill(room.Backing, left, bottom, right, top, false);
    }

    /// <summary>The same, right out to the edge of the picture on the side away from the wall. A kerb at the foot keeps anyone from walking off it.</summary>
    private static void Sky(Layout room, int bottom, int right, int top)
    {
        Open(room, 0, bottom, right, top);
        room.Block(0, bottom, 1, bottom + 1);
    }

    /// <summary>Open sky with nothing under it. All that is left at the foot of the wall is a ledge from this column inwards, so falling past it is the end.</summary>
    internal static void Sheer(Layout room, int edge, int right, int top)
    {
        Open(room, 0, 8, right, top);
        Open(room, 0, 0, edge - 1, 7);
        // It is broken off underneath, and has a kerb.
        for (int i = 0; i < 4; i++) Open(room, edge + i, 0, edge + i, 5 - i);
        room.Block(edge, 8, edge + 1, 8);
    }

    internal static void Panel(Layout room, int left, int bottom, int right, int top) => room.Fill(room.Backing, left, bottom, right, top);

    /// <summary>A chute up through whatever is overhead, with a pole in it, to a room above.</summary>
    internal static void Chute(Layout room, string target, int x, int from, int foot)
    {
        room.Carve(x - 1, from, x + 1, room.Height - 5);
        Pole(room, x, foot, room.Height - 5);
        Exit(room, target, x, room.Height - 5, 0, 1);
    }

    internal static Layout Tall(string name, int up)
    {
        Layout room = Screens(name, 1, up);
        room.OpenBorder = true;
        return room;
    }

    // --- Skirt: lizards, pipes and runoff ---

    /// <summary>The foot of the wall, open to the sky.</summary>
    private static Layout A01()
    {
        Layout room = Screens("dwwl_a01", 1, 1);
        room.OpenBorder = true;
        room.Fill(room.Solid, 4, 6, 45, 37, false);
        room.Fill(room.Backing, 38, 6, 45, 37);
        room.Ledge(18, 14, 30, 15).Block(38, 13, 45, 14).Block(38, 21, 45, 22).Block(0, 22, 9, 37).Block(37, 30, 45, 37);
        // The way in behind the panels.
        room.Carve(46, 6, 63, 10);
        Pole(room, 34, 6, 17);
        Pole(room, 36, 13, 24);
        room.Place("DownstreamTetherSpool", 24, 16);
        // Practice before the wall: a seed by the door, and a gentle ride up to the first ledge. Falling only costs a few steps.
        room.Place("DownstreamSailSeed", 9, 6);
        room.PlaceUpdraft(12, 6, 17, 21);
        room.Place("DownstreamSailSeed", 42, 23);
        room.Hearth(20, 6, 0);
        Hang(room, (24, 11), (41, 18), (42, 10));
        room.PlaceSpear(27, 16);
        room.AddPipe(PipeKind.Exit, WallGate.ToUpperInvariant(), 3, 6, -1, 0, 4);
        Chute(room, "DWWL_B01", 43, 30, 23);
        room.AddPipe(PipeKind.Den, "", 46, 15, 1, 0, 5);
        Exit(room, "DWWL_A02", 63, 6, 1, 0);
        room.Soften(5);
        return room;
    }

    /// <summary>Milestone 4's test wall, with a shelter in the nook.</summary>
    private static Layout B01()
    {
        Layout room = WestWallTest.Build("dwwl_b01");
        room.Pipes.Clear();
        Drop(room, "DWWL_A01", 44, 6);
        room.AddPipe(PipeKind.Exit, "DWWL_S01", 57, 63, 1, 0, 6);
        room.AddPipe(PipeKind.Exit, "DWWL_C01", 46, 103, 1, 0, 7);
        room.AddPipe(PipeKind.Den, "", 46, 27, 1, 0, 6);
        Hang(room, (30, 57), (42, 21), (24, 97), (35, 37));
        room.Hearth(52, 63, 0);
        return room;
    }

    /// <summary>These rooms are older than Layout.Fruit, and say exactly where each fruit hangs.</summary>
    private static void Hang(Layout room, params (int X, int Y)[] spots)
    {
        foreach ((int x, int y) in spots) room.Place("DangleFruit", x, y, "0~0~2~3");
    }

    /// <summary>Boilers: what kept her warm, gone cold. Over the tanks or under the pipes.</summary>
    private static Layout A02()
    {
        Layout room = Screens("dwwl_a02", 2, 1);
        room.Cave(new[] { (4, 6), (18, 6), (28, 9), (48, 9), (58, 5), (82, 5), (94, 11), (131, 11) }, new[] { (4, 11), (16, 12), (28, 15), (48, 14), (58, 12), (82, 12), (96, 17), (131, 17) });
        room.Block(65, 5, 74, 7);
        room.Way(4, (32, 14), (40, 21), (62, 24), (84, 21), (98, 16)).Way(4, (112, 16), (118, 23), (128, 24));
        Pole(room, 32, 9, 18);
        Pole(room, 99, 11, 19);
        Pole(room, 114, 11, 22);
        Exit(room, "DWWL_A01", 4, 6, -1, 0);
        Exit(room, "DWWL_A03", 131, 11, 1, 0);
        Den(room, 62, 27, 0, 1);
        Spear(room, 70, 8);
        room.Fruit((120, 25));
        Weathered(room, 3);
        room.Way(2, (77, 12), (77, 21)).Way(2, (18, 12), (24, 20), (38, 21));
        Pole(room, 77, 5, 21);
        Pole(room, 18, 6, 14);
        return room;
    }

    /// <summary>Flue: up through the inside of the skirt, from side to side past the baffles.</summary>
    private static Layout A03()
    {
        Layout room = Screens("dwwl_a03", 1, 3);
        room.Way(6, (7, 8), (32, 8), (46, 13), (56, 20), (52, 29)).Way(5, (52, 29), (36, 33), (20, 42)).Way(6, (20, 42), (12, 52), (28, 58), (46, 61))
            .Way(5, (46, 61), (58, 68), (46, 72), (28, 83)).Way(6, (28, 83), (13, 91), (24, 100), (61, 103));
        Pole(room, 57, 20, 33);
        Pole(room, 11, 52, 60);
        Pole(room, 12, 91, 101);
        Pole(room, 19, 91, 98);
        Exit(room, "DWWL_A02", 4, 8, -1, 0);
        Exit(room, "DWWL_A04", 63, 103, 1, 0);
        Den(room, 50, 102, 0, -1);
        Spear(room, 30, 58);
        Gear(room, "ClingResin", 40, 103);
        room.Fruit((34, 60));
        Weathered(room, 3);
        // Service pipes that cut the corners off.
        room.Way(2, (28, 13), (24, 21), (36, 26), (46, 30)).Way(2, (40, 66), (34, 70), (36, 78)).Way(2, (30, 63), (20, 70), (14, 80), (16, 90));
        Pole(room, 28, 8, 15);
        CableCanopy.Rope(room, 54, 68, 75);
        return room;
    }

    /// <summary>Grilles: two long galleries, one doubled back over the other.</summary>
    private static Layout A04()
    {
        Layout room = Screens("dwwl_a04", 2, 1);
        room.Cave(new[] { (4, 8), (36, 8), (46, 5), (88, 5), (98, 9), (128, 9) }, new[] { (4, 13), (36, 13), (46, 11), (88, 11), (98, 14), (128, 14) });
        room.Way(6, (124, 10), (127, 17), (116, 21));
        room.Cave(new[] { (14, 21), (58, 21), (70, 24), (92, 24), (102, 21), (118, 21) }, new[] { (14, 26), (22, 28), (58, 26), (70, 30), (92, 30), (102, 27), (118, 27) });
        room.Block(30, 21, 34, 22).Block(80, 24, 84, 26);
        Pole(room, 128, 9, 20);
        Exit(room, "DWWL_A03", 4, 8, -1, 0);
        Chute(room, "DWWL_C01", 20, 27, 21);
        Den(room, 60, 5, 0, -1);
        Spear(room, 82, 27);
        room.Fruit((48, 24), (96, 28));
        Weathered(room, 3);
        room.Way(2, (62, 11), (58, 16), (64, 22)).Way(2, (34, 13), (38, 20));
        Pole(room, 62, 5, 13);
        Pole(room, 34, 8, 15);
        return room;
    }

    // --- Face: sheer and open, and hunted ---

    /// <summary>Lip: a ledge as wide as a street, where the ways up from the skirt meet and part again.</summary>
    private static Layout C01(bool down = false)
    {
        Layout room = Screens(down ? "dwwl_c01down" : "dwwl_c01", 2, 2);
        room.OpenBorder = true;
        Sky(room, 8, 70, 75);
        room.Block(0, 8, 3, 40).Block(4, 14, 11, 27).Block(12, 14, 14, 21);
        Panel(room, 4, 8, 11, 13);
        foreach ((int bottom, int top) in new[] { (8, 24), (29, 43), (47, 63) }) Panel(room, 58, bottom, 70, top);
        // Up the outside: past the end of the first shelf by one rope, and past the end of the second by another.
        if (!down) room.Ledge(44, 27, 65, 28).Ledge(50, 45, 70, 46);
        else
        {
            // Both shelves have lost their ends. One end is still leaning where it landed, with room to crawl under it.
            room.Block(52, 27, 65, 28).Block(55, 26, 63, 26).Block(56, 45, 70, 46);
            Slab(room, 44, 10, 51, 17, 3);
            room.Block(43, 8, 46, 9).Carve(43, 8, 48, 9);
            Open(room, 43, 8, 48, 9);
        }
        room.Block(46, 64, 70, 75);
        // The end of the ledge above, which stops over nothing.
        if (!down) room.Block(4, 66, 25, 75).Block(8, 61, 19, 65).Block(12, 58, 16, 60).Block(26, 71, 34, 75);
        else
        {
            // Until it dropped into the street. It can be crawled under as well.
            room.Block(4, 71, 13, 75).Block(4, 67, 8, 70);
            room.Block(14, 8, 26, 16).Block(16, 17, 24, 21).Block(19, 22, 22, 24).Block(12, 8, 13, 11);
            Open(room, 12, 8, 26, 9);
        }
        Chute(room, "DWWL_C02", 58, 64, 47);
        // Behind the panels.
        room.Carve(71, 8, 123, 13).Block(88, 8, 92, 9).Block(108, 12, 112, 13);
        room.Way(5, (102, 9), (108, 18), (96, 26), (86, 33), (78, 41), (84, 47), (102, 53), (118, 59), (121, 65)).Carve(71, 47, 84, 51);
        Pole(room, 106, 8, 22);
        Chute(room, "DWWL_C03", 121, 66, 60);
        Exit(room, "DWWL_B01", 4, 8, -1, 0);
        Drop(room, "DWWL_A04", 118, 8);
        Den(room, 81, 8, 0, -1);
        Gear(room, "SailSeed", down ? 35 : 24, 8);
        Gear(room, "TetherSpool", down ? 62 : 48, 8);
        Gear(room, "TetherSpool", down ? 63 : 49, 8);
        Gear(room, "TetherSpool", 60, 29);
        Spear(room, 34, 8);
        room.Hearth(down ? 9 : 20, 8, 0);
        room.Fruit((8, 11), (down ? 56 : 52, 24), (98, 11), (64, 42), (110, 57));
        Weathered(room, 3);
        room.Way(2, (90, 14), (88, 22), (92, 28));
        Pole(room, 90, 10, 16);
        CableCanopy.Rope(room, 80, 40, 52);
        return room;
    }

    /// <summary>Sheer: six screens of wall and very little to stand on. Ropes from shelf to shelf, or a sail if the wind is kind.</summary>
    private static Layout C02(bool down = false)
    {
        Layout room = Tall(down ? "dwwl_c02down" : "dwwl_c02", 6);
        Sheer(room, 32, 47, 227);
        foreach ((int bottom, int top) in new[] { (8, 23), (27, 42), (46, 58), (66, 79), (84, 114), (118, 130), (154, 168), (174, 187), (190, 205) }) Panel(room, 41, bottom, 47, top);
        // No two of these alike: a tank, a bay, a bent girder, a bracket, a gondola, a balcony, a ring, an awning, and two lumps of what fell.
        if (!down)
        {
            room.Block(33, 22, 40, 22).Block(31, 23, 42, 28).Block(33, 29, 40, 29);
            Rail(room, 43, 47, 26);
            room.Block(36, 43, 47, 44).Block(36, 45, 36, 46).Block(33, 53, 43, 54);
            Slab(room, 28, 59, 42, 64, 2);
            room.Block(36, 80, 47, 81).Block(40, 77, 47, 79).Block(44, 73, 47, 76);
            room.Block(20, 97, 33, 98).Block(20, 99, 21, 103).Block(33, 99, 33, 100);
            Rail(room, 22, 31, 103);
            Pole(room, 31, 99, 108);
            room.Block(26, 116, 47, 117).Block(26, 118, 27, 118).Block(36, 113, 47, 115).Block(44, 101, 47, 112);
            Pole(room, 30, 110, 115);
            room.Block(22, 131, 32, 133).Block(29, 134, 32, 138).Block(22, 139, 32, 141).Block(40, 131, 47, 146);
            Slab(room, 34, 150, 47, 153, 2);
            room.Block(37, 169, 42, 171).Block(24, 173, 31, 176).Block(26, 172, 29, 172).Block(45, 173, 47, 182);
            room.Block(38, 188, 47, 189).Block(43, 184, 47, 187).Block(43, 12, 47, 14);
            // Two lengths of pipe are still whole.
            Pole(room, 45, 45, 68);
            Pole(room, 46, 154, 172);
        }
        else
        {
            // The Heir finds fewer, and none where it was. The tank has dropped to the foot, the gondola hangs from its own balcony, and the ring came down on that and broke it in two.
            Slab(room, 24, 19, 34, 22, 7);
            Rail(room, 43, 47, 26);
            room.Block(36, 43, 47, 44).Block(36, 45, 36, 46).Block(33, 53, 43, 54);
            Slab(room, 28, 59, 42, 64, 2);
            room.Block(35, 80, 47, 81).Block(40, 77, 47, 79).Block(44, 73, 47, 76);
            room.Block(28, 93, 32, 103).Block(26, 93, 27, 95).Block(33, 100, 33, 103);
            Pole(room, 30, 104, 115);
            room.Block(22, 116, 32, 117).Block(36, 116, 47, 117).Block(37, 113, 47, 115).Block(44, 101, 47, 112);
            Pole(room, 34, 88, 131);
            room.Block(21, 118, 32, 119).Block(21, 120, 24, 125).Block(22, 126, 28, 127).Block(30, 120, 32, 121).Block(40, 131, 47, 146);
            Slab(room, 34, 150, 47, 153, 2);
            Pole(room, 32, 140, 172);
            room.Block(37, 169, 42, 171).Block(26, 173, 33, 175).Block(28, 172, 31, 172).Block(45, 173, 47, 182);
            room.Block(38, 188, 47, 189).Block(43, 184, 47, 187).Block(43, 12, 47, 14);
            Pole(room, 45, 45, 68);
            Pole(room, 46, 154, 172);
        }
        // Panels have come away here, and the space behind makes a fair place to hide.
        room.Carve(48, 82, 63, 87).Carve(48, 118, 63, 123).Carve(48, 154, 57, 158);
        // A cable duct joins all three. It is a long crawl, and something sleeps at the top of it.
        room.Tunnel(59, 88, 59, 117).Tunnel(54, 124, 54, 153);
        room.Block(28, 206, 47, 227);
        Chute(room, "DWWL_C05", 43, 206, 190);
        Drop(room, "DWWL_C01", 38, 8);
        Exit(room, "DWWL_S02", 63, 82, 1, 0);
        Exit(room, "DWWL_C04", 63, 118, 1, 0);
        Den(room, 57, 154, 1, 0);
        room.PlaceUpdraft(11, 0, 17, 98);
        room.PlaceUpdraft(3, 90, 8, 205);
        Gear(room, "SailSeed", 35, 8);
        Gear(room, "TetherSpool", 44, 8);
        Gear(room, "TetherSpool", 45, 8);
        Gear(room, "TetherSpool", down ? 29 : 37, down ? 21 : 30);
        Gear(room, "TetherSpool", 56, 82);
        Gear(room, "TetherSpool", 57, 82);
        Gear(room, "TetherSpool", 58, 118);
        Gear(room, "TetherSpool", 59, 118);
        Gear(room, "SailSeed", 54, 118);
        Gear(room, "ClingResin", 25, down ? 128 : 142);
        Gear(room, "TetherSpool", 28, down ? 176 : 177);
        Spear(room, 41, 8);
        Spear(room, 52, 82);
        Spear(room, 44, 154);
        if (down) room.Fruit((40, 38), (44, 9), (61, 85), (59, 122), (53, 82), (30, 88), (39, 108), (40, 186));
        else room.Fruit((40, 38), (35, 11), (61, 85), (59, 122), (53, 82), (26, 94), (30, 128), (40, 186));
        room.Soften(3);
        return room;
    }

    /// <summary>Ribs: the frame the panels hang on, bay after bay of it.</summary>
    private static Layout C03()
    {
        Layout room = Screens("dwwl_c03", 2, 2);
        room.Cave(new[] { (12, 8), (48, 8), (58, 11), (88, 11), (98, 8), (126, 8) }, new[] { (12, 13), (20, 19), (118, 19), (126, 15) });
        foreach (int x in new[] { 26, 44, 62, 80, 98 }) room.Block(x, 14, x + 3, 19);
        room.Block(35, 8, 38, 9).Block(71, 11, 74, 12).Block(108, 8, 111, 10);
        room.Way(5, (122, 9), (127, 18), (118, 28), (106, 33), (94, 42)).Way(5, (94, 42), (72, 45), (46, 42), (24, 46), (15, 54)).Way(5, (15, 54), (28, 60), (58, 62), (92, 60), (110, 64));
        Pole(room, 124, 8, 22);
        Pole(room, 14, 54, 61);
        Drop(room, "DWWL_C01", 20, 8);
        Chute(room, "DWWL_C04", 110, 65, 64);
        Den(room, 13, 9, -1, 0);
        Spear(room, 54, 10);
        Gear(room, "ClingResin", 18, 55);
        room.Fruit((60, 46));
        Weathered(room, 3);
        // Through the frame itself.
        room.Way(2, (54, 19), (56, 30), (52, 42)).Way(2, (84, 47), (88, 54), (84, 60)).Way(2, (36, 48), (40, 60));
        Pole(room, 54, 10, 21);
        return room;
    }

    /// <summary>Fan hall: one fan the size of a house, stopped. All the way round it, or through the bearing in the middle.</summary>
    private static Layout C04(bool down = false)
    {
        Layout room = Screens(down ? "dwwl_c04down" : "dwwl_c04", 2, 2);
        room.Carve(40, 14, 96, 62).Block(50, 21, 86, 54);
        // The corners of the housing are cut off.
        for (int i = 0; i < 6; i++)
        {
            room.Block(40, 57 + i, 40 + i, 57 + i).Block(96 - i, 57 + i, 96, 57 + i);
            room.Fill(room.Solid, 50, 54 - i, 55 - i, 54 - i, false);
            room.Fill(room.Solid, 81 + i, 54 - i, 86, 54 - i, false);
            Panel(room, 50, 54 - i, 55 - i, 54 - i);
            Panel(room, 81 + i, 54 - i, 86, 54 - i);
        }
        // For the Heir it has come off its bearing and tipped. There is no getting under it any more, only over or through.
        if (down)
            for (int x = 50; x <= 86; x++)
            {
                int top = 54 - (x - 50) / 3, foot = x < 60 ? 21 : System.Math.Max(14, 21 - (x - 59) / 2);
                room.Fill(room.Solid, x, top + 1, x, 54, false);
                Panel(room, x, top + 1, x, 54);
                room.Block(x, foot, x, top - System.Math.Max(0, 53 - x));
            }
        // Creatures don't jump, so there is something between each pole and the shelf beside it.
        if (down)
        {
            Rail(room, 93, 94, 34);
            Rail(room, 90, 91, 40);
            Rail(room, 96, 96, 50);
        }
        // Each side closes up at the join between screens, with a shelf just under the gap and the way on past its end.
        room.Block(40, 38, 45, 39).Block(44, 32, 49, 33).Block(91, 38, 96, 39).Block(87, 32, 92, 33);
        Pole(room, 47, 34, 55);
        Pole(room, 42, 14, 36);
        Pole(room, 89, 34, 55);
        Pole(room, 95, 40, 54);
        Pole(room, 94, 14, 36);
        room.Carve(4, 20, 39, 25).Block(18, 20, 24, 21).Block(28, 24, 32, 25);
        room.Carve(97, 14, 131, 19).Block(108, 14, 114, 14);
        room.Carve(97, 50, 122, 55);
        room.Carve(60, 34, 76, 41);
        Exit(room, "DWWL_C02", 4, 20, -1, 0);
        Drop(room, "DWWL_C03", 56, 14);
        Chute(room, "DWWL_C05", 120, 56, 50);
        Den(room, 131, 14, 1, 0);
        Spear(room, 100, 50);
        room.Fruit((64, 38), (102, 17));
        Weathered(room, 3);
        room.Tunnel(50, 35, 59, 35).Tunnel(77, 35, 86, 35);
        return room;
    }

    /// <summary>Overhang: the wall leans out over the drop. A gantry runs from it to the first of the cables.</summary>
    private static Layout C05(bool down = false)
    {
        Layout room = Screens(down ? "dwwl_c05down" : "dwwl_c05", 2, 3);
        room.OpenBorder = true;
        Sheer(room, 60, 80, 113);
        foreach ((int bottom, int top) in new[] { (8, 36), (41, 62), (66, 76), (79, 95) }) Panel(room, 70, bottom, 80, top);
        room.Ledge(62, 39, 74, 40).Block(78, 39, 80, 40).Block(73, 46, 80, 47);
        // The gantry, with what it was hung from, and the tower at its far end.
        if (!down) room.Block(0, 66, 11, 92).Block(12, 77, 80, 78).Block(26, 74, 33, 76).Block(48, 75, 53, 76);
        else
        {
            // Its middle has gone. What is left of one half sags from the tower, and the way across is by the two cables between them.
            room.Block(0, 66, 11, 92).Block(62, 77, 80, 78).Block(62, 65, 63, 76).Block(64, 71, 64, 76);
            Slab(room, 12, 78, 32, 77, 2);
            Slab(room, 32, 77, 48, 70, 2);
            room.Block(44, 70, 47, 71).Block(46, 66, 47, 69);
            // A length of it landed on the shelf.
            Slab(room, 54, 45, 68, 41, 3);
        }
        room.Carve(4, 79, 11, 84);
        // Its tower goes all the way down.
        room.Block(0, 0, 7, 65).Block(8, 44, 10, 65);
        if (!down) room.Block(8, 14, 9, 22);
        EastWall.Remains(room, 18, 29, 30);
        room.Block(68, 90, 80, 113).Block(56, 97, 67, 113).Block(46, 105, 55, 113);
        if (!down)
        {
            Pole(room, 30, 79, 91);
            Pole(room, 50, 79, 89);
            room.Platform(28, 32, 89);
        }
        else
        {
            Pole(room, 53, 70, 104);
            Pole(room, 58, 72, 96);
        }
        // Behind the panels.
        room.Carve(81, 8, 126, 13).Block(94, 12, 98, 13).Block(100, 8, 104, 9);
        room.Way(5, (110, 9), (120, 17), (108, 27), (94, 33), (84, 41), (96, 50), (112, 55), (121, 63), (106, 70), (90, 79), (100, 87), (115, 93), (120, 101)).Carve(81, 41, 86, 45).Carve(81, 79, 90, 83);
        Pole(room, 113, 8, 19);
        Pole(room, 121, 16, 25);
        Pole(room, 122, 62, 71);
        Pole(room, 93, 79, 86);
        Drop(room, "DWWL_C02", 75, 8);
        Drop(room, "DWWL_C04", 122, 8);
        Exit(room, "DWWL_C06", 4, 79, -1, 0);
        Chute(room, "DWWL_D01", 120, 102, 101);
        Den(room, 91, 8, 0, -1);
        room.PlaceUpdraft(40, 0, 47, 70);
        room.PlaceUpdraft(16, 60, 22, 76);
        Gear(room, "SailSeed", 69, 8);
        Gear(room, "TetherSpool", 78, 8);
        Gear(room, "TetherSpool", 79, 8);
        Gear(room, "TetherSpool", 66, 41);
        Spear(room, down ? 75 : 58, 79);
        Spear(room, 88, 8);
        room.Fruit((66, 36), (74, 11), (73, 87), (90, 11), (62, 94), (104, 57), (7, 82));
        Weathered(room, 3);
        room.Way(2, (112, 60), (108, 63), (106, 70));
        CableCanopy.Rope(room, 86, 42, 49);
        return room;
    }

    internal static void Disc(Layout room, bool[,] layer, int x, int y, int radius, bool value = true)
    {
        for (int up = -radius; up <= radius; up++)
        {
            int half = (int)System.Math.Round(System.Math.Sqrt((radius + 0.4) * (radius + 0.4) - up * up));
            if (y + up >= 0 && y + up < room.Height) room.Fill(layer, x - half, y + up, x + half, y + up, value);
        }
    }

    /// <summary>
    /// Cable anchor: an orb high over the drop, on one arm and a strut, where a cable runs out to the canopy. A pack of yellow lizards has it now.
    /// It can't be reached from the ledge below, not even by rope. The way in is up through the wall and out along the arm, or down from above.
    /// </summary>
    private static Layout C06()
    {
        Layout room = Screens("dwwl_c06", 2, 3);
        room.OpenBorder = true;
        // Nothing under it but sky, so a fall is the end. All there is to stand on outside is a broken ledge at the door, with a kerb.
        Open(room, 0, 0, 107, 113);
        room.Ledge(94, 6, 107, 7).Block(94, 8, 95, 8);
        // The orb, with four floors. Each has its way up in a different place.
        const int X = 42, Y = 80;
        Disc(room, room.Solid, X, Y, 21);
        Disc(room, room.Solid, X, Y, 18, false);
        Disc(room, room.Backing, X, Y, 18);
        foreach ((int floor, int gap) in OrbFloors)
        {
            room.Block(floor is 68 or 92 ? 27 : 23, floor, 62, floor + 1);
            room.Carve(gap - 1, floor, gap + 1, floor + 1);
            Pole(room, gap, floor - 6, floor + 5);
            // Gratings either side, because creatures can't jump to the pole.
            room.Platform(gap - 1, gap - 1, floor + 1).Platform(gap + 1, gap + 1, floor + 1);
        }
        // Portholes.
        foreach ((int x, int y) in Portholes) Disc(room, room.Backing, x, y, 2, false);
        // What the cable is made fast to, on the far side, and the end of it. It is hollow, and the gate is along it.
        room.Block(8, 72, 23, 89).Block(0, 74, 7, 86).Carve(4, 78, 25, 81);
        // A mast up to the underside of the platform above.
        room.Carve(X - 1, 97, X + 1, 101);
        Pole(room, X, 94, 108);
        Rail(room, X - 3, X + 3, 103);
        room.Block(28, 105, 58, 113).Block(24, 109, 62, 113);
        Chute(room, "DWWL_D05", X, 105, 94);
        Arm(room);
        // The strut under it is only that.
        for (int x = 57; x <= 107; x++) room.Block(x, 66 - (x - 57) / 3, x, 68 - (x - 57) / 3);
        ThroughTheWall(room);
        Den(room, 25, 86, -1, 0);
        Exit(room, GateName(WestCanopyGate), 4, 78, -1, 0);
        Spear(room, 38, 86);
        Gear(room, "TetherSpool", 52, 94);
        Gear(room, "TetherSpool", 53, 94);
        Gear(room, "SailSeed", 31, 70);
        room.Fruit((56, 74), (27, 88), (36, 65), (114, 89), (124, 45));
        Weathered(room, 3);
        return room;
    }

    /// <summary>
    /// What the Heir finds of it. The strut snapped, the top of the arm tore out of the wall and the bottom of it bent, so the orb swung down until half of the strut jammed against the wall and caught it.
    /// It is the same orb, turned about the place where the arm still holds: the arm is a ramp down into it, and none of its floors are level.
    /// The end of the cable is still out where it was, with the gate in it and nothing to walk there on. That takes a sail.
    /// </summary>
    private static Layout C06Fallen()
    {
        Layout whole = C06Shell(new Layout("dwwl_c06", 136, 114)), room = Screens("dwwl_c06down", 2, 3);
        room.OpenBorder = true;
        Open(room, 0, 0, 107, 113);
        const double HingeX = 107.5, HingeY = 84.5, Turn = 37 * System.Math.PI / 180;
        double cos = System.Math.Cos(Turn), sin = System.Math.Sin(Turn);
        // Columns 73 to 78 are cut out of this room later, so nothing in them counts, and everything beyond them is six nearer to the wall than it looks here.
        for (int x = 30; x <= 107; x++)
            for (int y = 10; y <= 100; y++)
            {
                double right = (x >= 79 ? x : x > 72 ? 79 : x + 6) - HingeX, up = y - HingeY;
                int wasX = (int)System.Math.Round(HingeX + right * cos + up * sin), wasY = (int)System.Math.Round(HingeY - right * sin + up * cos);
                if (wasX < 79) wasX -= 6;
                bool arm = wasX is >= 58 and <= 107 && wasY is >= 81 and <= 92 && (wasY < 91 || wasX < 102), orb = (wasX - 42) * (wasX - 42) + (wasY - 80) * (wasY - 80) <= 21.5 * 21.5;
                if (!arm && !orb) continue;
                room.Solid[x, y] = whole.Solid[wasX, wasY];
                room.Backing[x, y] = whole.Backing[wasX, wasY];
            }
        // Turning it leaves nicks one tile wide in the underside.
        for (int x = 31; x <= 106; x++)
            for (int y = 11; y <= 99; y++)
                if (room.Solid[x - 1, y] && room.Solid[x + 1, y] && room.Solid[x, y + 1]) room.Block(x, y, x, y);
        // Poles through the gaps in its floors, which nobody could climb up to otherwise.
        foreach ((int x, int low, int high) in new[] { (58, 25, 37), (67, 42, 55), (46, 35, 49), (54, 51, 64) })
            for (int y = low; y <= high; y++) room.VerticalPole[x, y] = !room.Solid[x, y];
        room.Ledge(94, 6, 107, 7).Block(94, 8, 95, 8);
        // A mast, snapped where it left the orb, with a collar still on the end.
        room.Block(28, 105, 58, 113).Block(24, 109, 62, 113);
        room.Block(38, 90, 46, 91).Block(40, 88, 43, 89);
        Chute(room, "DWWL_D05", 42, 105, 92);
        Rail(room, 39, 45, 103);
        // One mooring line is still tied at both ends.
        room.Carve(42, 88, 42, 91).Carve(42, 50, 42, 66);
        Pole(room, 42, 47, 93);
        Rail(room, 28, 42, 79);
        // The end of the cable, with a scrap of the orb.
        room.Block(8, 72, 23, 89).Block(0, 74, 7, 86).Carve(4, 78, 23, 81);
        room.Block(24, 76, 29, 77).Block(24, 84, 26, 85).Block(24, 86, 24, 89).Block(24, 74, 27, 75);
        Pole(room, 27, 78, 93);
        // The strut, in two halves. The top one is wedged between the orb and the wall, on the stump of the other.
        Slab(room, 82, 48, 107, 55, 3);
        Slab(room, 86, 41, 107, 51, 3);
        room.PlaceUpdraft(30, 0, 34, 101);
        ThroughTheWall(room);
        Den(room, 25, 86, -1, 0);
        Exit(room, GateName(WestCanopyGate), 4, 78, -1, 0);
        Gear(room, "TetherSpool", 40, 92);
        Gear(room, "TetherSpool", 44, 92);
        Gear(room, "SailSeed", 112, 86);
        Gear(room, "SailSeed", 26, 78);
        Spear(room, 104, 8);
        room.Fruit((25, 80), (56, 40), (60, 50), (114, 89), (124, 45));
        Weathered(room, 3);
        return room;
    }

    /// <summary>The orb and its arm, without the poles in it, for turning on its side.</summary>
    private static Layout C06Shell(Layout room)
    {
        const int X = 42, Y = 80;
        Disc(room, room.Solid, X, Y, 21);
        Disc(room, room.Solid, X, Y, 18, false);
        Disc(room, room.Backing, X, Y, 18);
        foreach ((int floor, int gap) in OrbFloors)
        {
            room.Block(floor is 68 or 92 ? 27 : 23, floor, 62, floor + 1);
            room.Carve(gap - 2, floor, gap + 2, floor + 1);
        }
        // Where the cable came out of it.
        room.Carve(18, 78, 26, 81);
        foreach ((int x, int y) in Portholes) Disc(room, room.Backing, x, y, 2, false);
        Arm(room);
        return room;
    }

    private static readonly (int Floor, int Gap)[] OrbFloors = { (68, 34), (76, 51), (84, 31), (92, 47) };
    private static readonly (int X, int Y)[] Portholes = { (43, 72), (32, 81), (43, 89), (55, 81) };

    /// <summary>The arm is a passage, with windows.</summary>
    private static void Arm(Layout room)
    {
        room.Block(60, 83, 107, 85).Block(62, 91, 107, 92).Block(84, 81, 92, 82);
        room.Carve(58, 86, 107, 90);
        foreach (int x in new[] { 70, 79, 88, 97 }) room.Fill(room.Backing, x, 87, x + 4, 89, false);
    }

    /// <summary>Up through the wall, from the door at the bottom to the arm.</summary>
    private static void ThroughTheWall(Layout room)
    {
        room.Carve(108, 86, 122, 90).Carve(108, 8, 131, 14).Block(112, 8, 115, 9);
        room.Way(5, (124, 10), (127, 18), (117, 28), (126, 41), (119, 52), (127, 61), (118, 70), (124, 77), (121, 85));
        Pole(room, 127, 8, 22);
        Pole(room, 126, 40, 48);
        Pole(room, 127, 60, 68);
        Pole(room, 123, 74, 88);
        Pole(room, 119, 71, 80);
        Pole(room, 121, 52, 60);
        Exit(room, "DWWL_C05", 131, 8, 1, 0);
    }

    // --- Cloudline: wind, and not much to see ---

    /// <summary>
    /// Weathervane: the top of the mast that comes up out of the orb. A curved cap with a great vane turning on it, and a footbridge sagging back to the wall.
    /// The bridge has lost its middle. Nothing is under any of it.
    /// </summary>
    private static Layout D05(bool down = false)
    {
        Layout room = Screens(down ? "dwwl_d05down" : "dwwl_d05", 2, 1);
        room.OpenBorder = true;
        Open(room, 0, 0, 113, 37);
        // The cap: shallow on top, deep underneath, with the mast going down out of the picture.
        const int X = 42, Half = 21;
        for (int x = X - Half; x <= X + Half; x++)
        {
            double out2 = (x - X) * (x - X) / (double)(Half * Half);
            room.Block(x, 11 - (int)System.Math.Round(7 * System.Math.Sqrt(1 - out2)), x, 13 - (int)System.Math.Round(3 * out2));
        }
        room.Block(X - 3, 0, X + 3, 6);
        int Deck(int x) => 6 + (int)System.Math.Round(4 * ((x - 87) / 26.0) * ((x - 87) / 26.0));
        if (!down)
        {
            // The bridge hangs in one long curve from two posts.
            for (int x = X + Half; x <= 113; x++) if (x is < 84 or > 88) room.Block(x, Deck(x) - 1, x, Deck(x));
            Pole(room, 66, Deck(66) + 1, 21);
            Pole(room, 107, Deck(107) + 1, 21);
            // The vane, seen side on: a long arm across the spindle, with a head at one end and a tail at the other.
            Pole(room, 34, 13, 33);
            Rail(room, 17, 50, 28);
            Rail(room, 30, 38, 20);
            for (int k = 0; k < 5; k++)
            {
                room.Block(12 + k, 28 - k / 2 - 1, 12 + k, 28 + k / 2 + 1);
                room.Block(55 - k, 28 - k / 2, 55 - k, 28 + k / 2);
            }
        }
        else
        {
            // Both posts still stand, but there is hardly any bridge between them. Only someone with a sail gets across, on what blows up through the gap.
            for (int x = X + Half; x <= 113; x++) if (x is < 74 or > 101) room.Block(x, Deck(x) - 1, x, Deck(x));
            room.Block(73, Deck(73) - 4, 74, Deck(73)).Block(101, Deck(102) - 4, 102, Deck(102));
            // The handrail outlasted the bridge, apart from one length. It holds, but there is nothing under it.
            Rail(room, 66, 84, 11);
            Rail(room, 90, 107, 11);
            // No pockets underneath it.
            room.Block(62, 8, 62, 8).Block(112, 8, 113, 8);
            for (int x = X + Half; x <= 113; x++)
                for (int y = 1; y < 12; y++)
                    if (room.Solid[x - 1, y] && room.Solid[x + 1, y] && room.Solid[x, y + 1]) room.Block(x, y, x, y);
            Pole(room, 66, Deck(66) + 1, 21);
            Pole(room, 107, Deck(107) + 1, 21);
            room.PlaceUpdraft(84, 0, 91, 27);
            // The vane has come off its spindle and landed on its nose, with its tail in the air.
            Pole(room, 34, 13, 22);
            Rail(room, 31, 37, 20);
            Pole(room, 50, 13, 30);
            Rail(room, 48, 52, 24);
            for (int k = 0; k < 4; k++) room.Block(50 - k / 2 - 1, 31 + k, 50 + k / 2 + 1, 31 + k);
            room.Block(48, 13, 52, 14);
            Gear(room, "SailSeed", 111, 12);
        }
        // The door in the wall, under a hood.
        room.Carve(114, 11, 131, 16).Block(109, 18, 113, 19);
        Drop(room, "DWWL_C06", 42, 14);
        Exit(room, "DWWL_D01", 131, 11, 1, 0);
        Gear(room, "TetherSpool", down ? 56 : 13, down ? 14 : 30);
        Gear(room, "TetherSpool", down ? 57 : 14, down ? 14 : 30);
        Gear(room, "SailSeed", 28, 14);
        Spear(room, down ? 45 : 52, 14);
        room.Fruit((112, 16), (122, 15));
        Weathered(room, 2);
        return room;
    }

    /// <summary>Cloud step: the last wide ledge before the wall goes into the cloud.</summary>
    private static Layout D01()
    {
        Layout room = Screens("dwwl_d01", 2, 2);
        room.OpenBorder = true;
        // A tower top on the far side, and what is left of a bridge to it, with nothing under it.
        Open(room, 0, 8, 64, 75);
        Open(room, 14, 0, 48, 7);
        room.Block(14, 6, 26, 7).Block(31, 6, 44, 7).Block(20, 5, 24, 5).Block(34, 4, 40, 5);
        room.Block(0, 8, 3, 34).Block(4, 14, 10, 25).Block(11, 14, 13, 18);
        Panel(room, 4, 8, 10, 13);
        foreach ((int bottom, int top) in new[] { (8, 22), (27, 38), (43, 61) }) Panel(room, 54, bottom, 64, top);
        room.Ledge(32, 25, 57, 26).Ledge(44, 41, 64, 42);
        room.Block(36, 62, 64, 75);
        // The underside of the cloud ledges, and one block still held by its cables.
        room.Block(0, 64, 17, 75).Block(0, 58, 9, 63).Block(18, 70, 26, 75);
        EastWall.Remains(room, 20, 31, 34);
        Chute(room, "DWWL_D02", 51, 62, 43);
        room.Carve(65, 8, 108, 13).Block(76, 12, 80, 13).Block(84, 8, 87, 8);
        room.Way(5, (102, 9), (112, 17), (100, 27), (86, 34), (76, 43), (90, 50), (110, 51), (129, 54)).Carve(65, 43, 78, 47);
        Pole(room, 105, 8, 17);
        Pole(room, 114, 17, 24);
        Exit(room, "DWWL_D05", 4, 8, -1, 0);
        Exit(room, "DWWL_D03", 131, 54, 1, 0);
        Drop(room, "DWWL_C05", 98, 8);
        Den(room, 70, 8, 0, -1);
        Gear(room, "TetherSpool", 50, 8);
        Gear(room, "TetherSpool", 60, 43);
        Gear(room, "SailSeed", 40, 27);
        Spear(room, 22, 8);
        room.Fruit((7, 11), (40, 11), (48, 29), (72, 11), (56, 58), (104, 53));
        Weathered(room, 3);
        room.Way(2, (104, 32), (110, 42), (108, 50));
        // The only way up into the crawlway.
        room.Tunnel(103, 30, 103, 33);
        CableCanopy.Rope(room, 103, 26, 33);
        return room;
    }

    /// <summary>Blind climb: five screens in the thick of it. The next shelf is only there once the rope has found it.</summary>
    private static Layout D02(bool down = false)
    {
        Layout room = Tall(down ? "dwwl_d02down" : "dwwl_d02", 5);
        Sheer(room, 29, 43, 189);
        foreach ((int bottom, int top) in new[] { (8, 22), (26, 41), (62, 77), (80, 94), (97, 112), (132, 146), (149, 165) }) Panel(room, 36, bottom, 43, top);
        // Gangways, rails and a dish, with little under them. A rope goes through a gangway, and needs something solid higher up.
        if (!down)
        {
            room.Block(24, 24, 25, 25).Block(36, 24, 37, 25).Platform(26, 35, 25);
            Rail(room, 24, 37, 29);
            Pole(room, 24, 26, 31);
            Pole(room, 37, 26, 31);
            room.Block(39, 42, 43, 43);
            Rail(room, 27, 38, 43);
            Pole(room, 29, 37, 48);
            room.Block(18, 59, 23, 62).Block(33, 60, 36, 61);
            Rail(room, 24, 32, 61);
            Pole(room, 28, 52, 71);
            Rail(room, 25, 31, 68);
            room.Block(37, 77, 43, 79);
            Slab(room, 22, 92, 38, 97, 1);
            Pole(room, 25, 94, 104);
            room.Block(36, 113, 43, 114).Platform(29, 35, 114);
            Rail(room, 29, 35, 110);
            Pole(room, 30, 106, 113);
            room.Block(20, 132, 21, 134).Block(22, 130, 24, 132).Block(25, 129, 29, 130).Block(30, 130, 32, 132).Block(33, 132, 34, 134);
            Pole(room, 27, 131, 140);
            room.Block(35, 147, 43, 148).Platform(27, 34, 148);
            Pole(room, 28, 141, 154);
            room.Block(41, 61, 43, 72).Block(39, 132, 43, 141).Block(41, 28, 43, 35);
            Pole(room, 42, 80, 102);
        }
        else
        {
            // Half of it hangs by one end now, and the dish has dropped a floor. The long pole is what most of it was bolted to.
            Slab(room, 25, 15, 37, 25, 2);
            Pole(room, 24, 18, 36);
            room.Block(39, 42, 43, 43).Block(41, 28, 43, 35).Block(41, 61, 43, 72);
            Rail(room, 27, 38, 43);
            Pole(room, 29, 37, 48);
            room.Block(33, 60, 36, 61);
            Rail(room, 24, 32, 61);
            Pole(room, 28, 52, 71);
            Rail(room, 25, 31, 68);
            room.Block(37, 77, 43, 79);
            // The slab lies across the ledge that used to be under it, in two pieces.
            Slab(room, 21, 88, 29, 86, 5);
            Slab(room, 33, 85, 41, 81, 5);
            Pole(room, 31, 76, 104);
            Pole(room, 42, 82, 102);
            room.Block(36, 113, 43, 114);
            Rail(room, 28, 35, 110);
            Pole(room, 33, 105, 119);
            room.Block(14, 119, 15, 121).Block(16, 117, 18, 119).Block(19, 115, 25, 117).Block(26, 117, 28, 119).Block(29, 119, 30, 121);
            Pole(room, 22, 118, 129);
            room.Block(35, 147, 43, 148).Block(39, 132, 43, 141);
            Rail(room, 28, 34, 148);
            Pole(room, 33, 137, 153);
        }
        room.Carve(44, 44, 55, 48).Carve(44, 115, 57, 120);
        room.Block(20, 166, 43, 189);
        Chute(room, "DWWL_D04", 39, 166, 149);
        Drop(room, "DWWL_D01", 35, 8);
        Den(room, 57, 115, 1, 0);
        room.PlaceUpdraft(10, 0, 15, 78);
        room.PlaceUpdraft(14, 70, 17, 158);
        Gear(room, "SailSeed", 32, 8);
        Gear(room, "TetherSpool", 38, 8);
        Gear(room, "TetherSpool", 39, 8);
        Gear(room, "TetherSpool", 53, 44);
        Gear(room, "TetherSpool", 54, 44);
        Gear(room, "ClingResin", down ? 35 : 21, down ? 62 : 63);
        Gear(room, "TetherSpool", down ? 38 : 34, down ? 83 : 98);
        Gear(room, "TetherSpool", down ? 39 : 35, down ? 83 : 98);
        Spear(room, 50, 44);
        Spear(room, 40, 115);
        room.Fruit((50, 46), (down ? 34 : 31, down ? 56 : 28), (47, 118), (down ? 26 : 28, down ? 78 : 91), (52, 118));
        room.Soften(3);
        return room;
    }

    /// <summary>Ducts: hardly anywhere in here to stand up, and more than one way to go at every turn.</summary>
    private static Layout D03()
    {
        Layout room = Screens("dwwl_d03", 2, 2);
        room.Carve(26, 9, 42, 15).Carve(78, 10, 92, 17).Carve(12, 50, 28, 57).Carve(72, 48, 90, 56);
        room.Way(4, (6, 10), (26, 10)).Way(3, (42, 8), (58, 5), (78, 10)).Way(3, (92, 10), (110, 14), (118, 14));
        room.Way(3, (36, 15), (32, 23), (46, 30), (54, 40), (42, 47), (28, 50)).Way(3, (28, 52), (52, 57), (72, 50)).Way(3, (90, 50), (106, 56), (100, 63));
        Pole(room, 35, 9, 24);
        Exit(room, "DWWL_D01", 4, 10, -1, 0);
        Chute(room, "DWWL_D04", 100, 64, 63);
        Den(room, 119, 14, 1, 0);
        Spear(room, 30, 9);
        room.Fruit((18, 54));
        Weathered(room, 2);
        room.Way(2, (84, 17), (90, 27), (78, 36), (80, 48)).Way(2, (58, 8), (62, 20), (46, 31)).Way(2, (50, 59), (58, 66), (84, 65), (99, 66)).Way(2, (110, 16), (114, 34), (106, 46), (104, 57));
        Pole(room, 84, 10, 19);
        return room;
    }

    /// <summary>Missing section: a hole clean through the wall, with what came out of it heaped in the gap.</summary>
    private static Layout D04(bool down = false)
    {
        Layout room = Screens(down ? "dwwl_d04down" : "dwwl_d04", 2, 2);
        room.OpenBorder = true;
        room.Cave(new[] { (2, 8), (26, 8), (36, down ? 15 : 14), (52, down ? 23 : 20), (68, down ? 19 : 17), (82, 9), (104, 9), (118, 15), (131, 15) }, new[] { (2, 75), (100, 75), (101, 26), (112, 21), (131, 20) });
        Open(room, 2, 24, 99, 75);
        Open(room, 0, 10, 1, 75);
        // What is left of the back wall is torn, and gone altogether towards the drop.
        int[] torn = { 0, 0, 0, 0, 10, 13, 11, 16, 14, 21, 18, 23, 19, 22, 17, 23, 20 };
        for (int i = 0; i < torn.Length; i++) room.Fill(room.Backing, i * 6, System.Math.Max(8, torn[i]), i * 6 + 5, 23, false);
        // The floor went with it. The top of the climb stands by itself, and the rest juts out from the wall.
        Open(room, 0, 0, 17, 23);
        if (down) room.Fill(room.Backing, 0, 24, 99, 75, false);
        Open(room, 27, 0, 29, 23);
        Open(room, 30, 0, 44, 5);
        Open(room, 45, 0, 62, 3);
        // What still hangs from above, and one pillar under it.
        if (!down) room.Block(38, 50, 66, 75).Block(44, 46, 58, 49).Block(47, 20, 57, 33);
        else
        {
            // The pillar has gone from under it, and half of it went too. The lump over the drop has landed across the way to the climb.
            room.Block(47, 48, 66, 75).Block(49, 44, 57, 47).Block(43, 60, 46, 75).Block(39, 69, 42, 75);
            Slab(room, 27, 11, 40, 20, 7);
        }
        if (!down) room.Block(0, 66, 16, 75).Block(0, 60, 8, 65).Block(17, 71, 23, 75);
        else room.Block(0, 72, 9, 75).Block(0, 68, 4, 71);
        EastWall.Remains(room, 4, 15, 40);
        EastWall.Remains(room, 20, 26, 27);
        room.Ledge(86, 29, 100, 30);
        if (!down) room.Ledge(90, 47, 100, 48);
        room.Block(94, 62, 100, 64);
        if (!down)
        {
            Pole(room, 45, 16, 35);
            Pole(room, 59, 16, 35);
        }
        Pole(room, 98, 14, 34);
        Chute(room, "DWWL_E01", 52, down ? 44 : 46, down ? 26 : 34);
        Drop(room, "DWWL_D02", 22, 8);
        Drop(room, "DWWL_D03", 92, 9);
        Den(room, 131, 15, 1, 0);
        Gear(room, "TetherSpool", 94, 31);
        Gear(room, "TetherSpool", 95, 31);
        Gear(room, "SailSeed", down ? 60 : 55, down ? 22 : 34);
        Gear(room, "SailSeed", 24, 8);
        Spear(room, 76, 13);
        room.PlaceUpdraft(68, 20, 74, 54);
        room.Fruit((96, 26), (62, 47), (122, 18));
        Weathered(room, 3);
        room.Way(2, (40, 14), (54, 10), (82, 9));
        return room;
    }

    // --- Crown: clear air, no rain and nothing to eat ---

    /// <summary>Above the clouds. Nobody gets past here on foot from below.</summary>
    private static Layout E01(bool down = false)
    {
        Layout room = Tall(down ? "dwwl_e01down" : "dwwl_e01", 4);
        room.AboveRain = true;
        Sheer(room, 24, 41, 151);
        foreach ((int bottom, int top) in new[] { (8, 24), (28, 43), (46, 61), (81, 96), (99, 113), (116, 131) }) Panel(room, 35, bottom, 41, top);
        // Only huge pieces up here: a block, a wedge hanging by its wide end, and a pillar that has come to rest at a slant.
        if (!down) room.Block(20, 26, 34, 38).Block(23, 23, 30, 25);
        else
        {
            // This one has only slipped, and split.
            Slab(room, 17, 30, 34, 40, 12);
            Open(room, 22, 20, 23, 28);
        }
        room.Block(36, 46, 41, 50).Block(38, 51, 41, 58);
        // The gap beside this one is wide enough to throw a rope up through, from the end of the block below.
        room.Block(16, 68, 32, 71).Block(19, 64, 31, 67).Block(22, 59, 28, 63);
        room.Block(28, 77, 41, 80).Block(37, 71, 41, 76);
        if (!down) Slab(room, 12, 93, 30, 100, 6);
        else
        {
            // For the Heir the pillar has slipped its cables, come down on the ledge below and broken its back. One cable hangs through the break, a long jump out from the ledge at the top.
            Slab(room, 10, 90, 21, 86, 5);
            Slab(room, 25, 85, 36, 81, 5);
            Pole(room, 23, 76, 131);
            Pole(room, 14, 90, 116);
        }
        room.Block(30, 111, 41, 115).Block(30, 106, 32, 110).Block(37, 98, 41, 107);
        room.Block(18, 132, 41, 151);
        room.Carve(42, 81, 63, 86).Block(50, 81, 54, 82);
        Chute(room, "DWWL_E02", 35, 132, 116);
        Drop(room, "DWWL_D04", 30, 8);
        Exit(room, "DWWL_E03", 63, 81, 1, 0);
        room.PlaceUpdraft(4, 0, 9, 128);
        Gear(room, "TetherSpool", 36, 8);
        Gear(room, "TetherSpool", 37, 8);
        Gear(room, "TetherSpool", 28, 39);
        Gear(room, "TetherSpool", 46, 81);
        // The last throw, from the wedge to the foot of the shaft.
        Gear(room, "TetherSpool", down ? 31 : 22, down ? 84 : 98);
        Gear(room, "SailSeed", 27, 8);
        Gear(room, "SailSeed", 58, 81);
        Spear(room, 33, 8);
        room.Fruit((34, 75), (56, 84));
        room.Soften(3);
        return room;
    }

    /// <summary>Relay: where the tower's messages came down, wound tightly round its own machinery.</summary>
    private static Layout E03()
    {
        Layout room = Screens("dwwl_e03", 1, 2);
        room.AboveRain = true;
        room.Way(6, (7, 8), (40, 8), (56, 14)).Way(5, (56, 14), (52, 23), (32, 27), (14, 36), (22, 44)).Way(5, (22, 44), (46, 47), (57, 55), (40, 60));
        room.Block(24, 8, 28, 9);
        Pole(room, 57, 14, 27);
        Pole(room, 16, 36, 43);
        Pole(room, 58, 54, 61);
        // What is left of the next one along. Nobody gets across to the ledge without it.
        for (int y = 56; !room.Solid[54, y]; y++) room.VerticalPole[54, y] = true;
        Exit(room, "DWWL_E01", 4, 8, -1, 0);
        Chute(room, "DWWL_E02", 38, 61, 60);
        Spear(room, 50, 48);
        Gear(room, "ClingResin", 18, 36);
        Gear(room, "TetherSpool", 58, 15);
        room.Fruit((36, 11), (34, 47));
        // In the corner past the way out, for anyone who came all the way up inside.
        Gear(room, "DriftCell", 57, 57);
        Weathered(room, 3);
        room.Way(2, (32, 14), (28, 20), (32, 28)).Way(2, (40, 31), (44, 40), (42, 47));
        Pole(room, 32, 8, 16);
        return room;
    }

    /// <summary>Colonnade: the last walk before the tower, with half its roof gone.</summary>
    private static Layout E02(bool down = false)
    {
        Layout room = Screens(down ? "dwwl_e02down" : "dwwl_e02", 2, 1);
        room.OpenBorder = true;
        room.AboveRain = true;
        room.Cave(new[] { (8, 10), (54, 10), (62, 13), (92, 13), (102, 10), (131, 10) }, new[] { (8, 15), (13, 28), (54, 28), (58, 37), (94, 37), (98, 26), (118, 26), (124, 15), (131, 15) });
        room.Fill(room.Backing, 56, 10, 96, 37, false);
        room.Block(28, 15, 31, 28).Block(104, 15, 107, 28);
        // Somebody has knocked through the columns high up, and strung a line between them.
        room.Carve(28, 23, 31, 26).Carve(104, 20, 107, 23);
        Pole(room, 25, 10, 25);
        Pole(room, 110, 10, 22);
        Rail(room, 79, 103, 20);
        if (!down)
        {
            room.Block(44, 15, 47, 28).Block(72, 13, 76, 20).Block(86, 13, 90, 16);
            Pole(room, 70, 13, 23);
            Pole(room, 78, 13, 22);
            Pole(room, 36, 10, 22);
            room.Block(32, 21, 34, 22).Block(38, 21, 43, 22).Carve(44, 23, 47, 26);
            Rail(room, 48, 70, 23);
        }
        else
        {
            // Another length of the roof is down by the Heir's time, and two of the columns with it. One left its foot behind, and one lies where it fell.
            Open(room, 40, 22, 60, 37);
            Open(room, 46, 15, 60, 21);
            room.Block(36, 25, 39, 28);
            Slab(room, 33, 10, 43, 15, 6);
            room.Block(44, 10, 47, 12);
            room.Block(71, 13, 76, 16);
            Slab(room, 57, 13, 70, 18, 3);
            Pole(room, 78, 13, 22);
            Rail(room, 32, 58, 23);
            Pole(room, 58, 17, 25);
        }
        Drop(room, "DWWL_E01", 20, 10);
        Drop(room, "DWWL_E03", 50, 10);
        Exit(room, "DWWL_S03", 131, 10, 1, 0);
        Chute(room, GateName(WestSpireGate), 114, 26, 10);
        Gear(room, "SailSeed", 74, down ? 17 : 21);
        Spear(room, 40, down ? 15 : 23);
        room.Fruit((24, 25), (120, 18));
        Weathered(room, 3);
        return room;
    }
}
