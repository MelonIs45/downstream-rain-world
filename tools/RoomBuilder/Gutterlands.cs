using System.Collections.Generic;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The Gutterlands: 46 rooms and 4 shelters. The start is in the middle, with a way out at either end.
///   West, to the Middens gate: over the heaps (A01 washout, A02 terraces, A06), or under them (A01, A05 undertow, A08 chimney). Both come out in the gatehouse, C01.
///   East, to the Sluiceworks gate in A09 (settling tank): through the drain (A02, A03, A04 camp), or below it (A05, A07 crawlways). Short and dry, or wet and tight.
/// Over the top of the east side, B01 (pipeyard), B02 (rooftops) and B03 (stairwell) lead from the heaps round to the camp, and C02 (valve house) joins them to the drain.
/// Round the outside of all that runs one long loop, in four parts:
///   D, the terraces, over the west side, from the gatehouse to the pipeyard (GutterlandsTerraces).
///   F, the cisterns, over the east side, from the stairwell (GutterlandsCisterns).
///   G, the marsh, below them, with a way up to the settling tank (GutterlandsMarsh).
///   E, the storm drains, under everything, from the marsh back to the chimney, with the way down to the Rootdeep (GutterlandsDrains).
/// </summary>
internal static partial class Gutterlands
{
    public static RegionPlan Region(Layout gate, Layout sluiceGate, Layout canopyGate, Layout rootGate)
    {
        var region = new RegionPlan
        {
            Code = "DGUT",
            Title = "Gutterlands",
            Named =
            {
                ("The Terraces", new[] { "dgut_d02", "dgut_d03", "dgut_d04" }),
                ("Storm Drains", new[] { "dgut_e02", "dgut_e03", "dgut_e04", "dgut_e05" }),
                ("The Cisterns", new[] { "dgut_f02", "dgut_f03", "dgut_f04", "dgut_f05", "dgut_f07" }),
                ("The Marsh", new[] { "dgut_g01", "dgut_g02", "dgut_g03", "dgut_g04" }),
            },
            // The ways into each part. The ladder comes out under the sky, the catchpit into the main, and the header tank into the hall.
            // D07 has nothing to say, because of whose it was. E07 and E08 belong to what is under them.
            Quiet = new[] { "dgut_d01", "dgut_d05", "dgut_d06", "dgut_d07", "dgut_d08", "dgut_e01", "dgut_e06", "dgut_e07", "dgut_e08", "dgut_f01", "dgut_f06", "dgut_f08", "dgut_g05", "dgut_g06", "dgut_g07" },
            Style = Scenery.Dump,
            Looks = Eras("Flies-0.2-20-20, ", (13, 18)),
            // The low road, the high road and the way to the gate are each built differently. Everything else is dump.
            Districts =
            {
                (Scenery.Drains, Eras("", (5, 3)), new[] { "dgut_a05", "dgut_a07", "dgut_a09", "dgut_s02" }),
                (Scenery.Rooftops, Eras("Flies-0.1-20-20, ", (6, 14)), new[] { "dgut_b01", "dgut_b02", "dgut_b03", "dgut_s03" }),
                (Scenery.Works, Eras("", (10, 15)), new[] { "dgut_a03", "dgut_a04", "dgut_c01", "dgut_c02", "dgut_s04", MiddensGate, SluiceGate, CanopyGate }),
                (Scenery.Terraces, Eras("Flies-0.2-20-20, ", (5, 3)), new[] { "dgut_d01", "dgut_d02", "dgut_d03", "dgut_d04", "dgut_d05", "dgut_d06", "dgut_d07", "dgut_d08" }),
                (Scenery.StormDrains, Eras("", (5, 3)), new[] { "dgut_e01", "dgut_e02", "dgut_e03", "dgut_e04", "dgut_e05", "dgut_e06", "dgut_e07", "dgut_e08", RootGate }),
                (Scenery.Cisterns, Eras("Flies-0.1-20-20, ", (6, 14)), new[] { "dgut_f01", "dgut_f02", "dgut_f03", "dgut_f04", "dgut_f05", "dgut_f06", "dgut_f07", "dgut_f08" }),
                (Scenery.Marsh, Eras("Flies-0.3-20-20, ", (5, 18)), new[] { "dgut_g01", "dgut_g02", "dgut_g03", "dgut_g04", "dgut_g05", "dgut_g06", "dgut_g07" }),
            },
            Rooms =
            {
                (A01(), 0, 0), (A02(), 112, 0), (A03(), 224, 14), (A04(), 304, 0), (A05(), 27, -50), (A06(), 10, 60), (A07(), 130, -54),
                (A08(), -76, 2), (A09(), 270, -62), (B01(), 152, 88), (B02(), 270, 118), (B03(), 372, 50), (B04(), -150, 0), (C01(), -136, 66), (C02(), 226, 74),
                (Shelter("dgut_s01", "DGUT_A02"), 160, 42), (Shelter("dgut_s02", "DGUT_A07"), 130, -100), (Shelter("dgut_s03", "DGUT_B02"), 370, 118), (Shelter("dgut_s04", "DGUT_C01"), -136, 112), (gate, -210, 58), (sluiceGate, 376, -46), (canopyGate, 270, 166), (rootGate, 200, -200),
                (D01(), -60, 130), (D02(), 50, 150), (D03(), 192, 215), (D04(), 334, 235), (D05(), 50, 195), (D06(), 50, 105), (D07(), -40, 195), (D08(), 160, 150),
                (E01(), -150, -70), (E02(), -40, -110), (E03(), -200, -140), (E04(), 66, -100), (E05(), -110, -170), (E06(), 220, -150), (E07(), 10, -190), (E08(), 130, -200),
                (F01(), 450, 60), (F02(), 484, 120), (F03(), 560, 60), (F04(), 630, 130), (F05(), 670, 60), (F06(), 560, 0), (F07(), 740, 130), (F08(), 450, 0),
                (G01(), 500, -50), (G02(), 650, -60), (G03(), 700, -110), (G04(), 620, -150), (G05(), 450, -110), (G06(), 540, -180), (G07(), 380, -170),
            },
        };

        // The older rooms had their crawlways cut without this, and are drawn that way.
        foreach ((Layout room, _, _) in region.Rooms)
            if (!room.Gate && !room.Shelter && room.Name[5] is >= 'd' and <= 'g') room.Tidy();

        void Live(string timelines, params (string Room, string Spawns)[] creatures)
        {
            foreach ((string room, string spawns) in creatures) region.Creatures.Add((timelines, room, spawns));
        }
        Live(Forebear, ("DGUT_A02", "{0}-Green"), ("DGUT_A03", "{0}-Pink"), ("DGUT_A05", "{0}-Snail-2"), ("DGUT_A06", "{0}-Pink"), ("DGUT_A07", "{0}-Small Centipede-2"),
            ("DGUT_A09", "{0}-Salamander"), ("DGUT_B01", "{0}-CicadaB-2"), ("DGUT_B03", "{0}-Green"), ("DGUT_C02", "{0}-Small Centipede-2"),
            ("DGUT_D01", "{0}-CicadaA"), ("DGUT_D02", "{0}-Green"), ("DGUT_D03", "{0}-Pink-2"), ("DGUT_D04", "{0}-CicadaA-3"), ("DGUT_D05", "{0}-Snail-2"), ("DGUT_D06", "{0}-Small Centipede-2"), ("DGUT_D08", "{0}-Blue"),
            ("DGUT_E01", "{0}-DropBug"), ("DGUT_E02", "{0}-Salamander"), ("DGUT_E03", "{0}-Small Centipede-2"), ("DGUT_E04", "{0}-Leech-6"), ("DGUT_E05", "{0}-Black"), ("DGUT_E06", "{0}-Small Centipede-3"), ("DGUT_E07", "{0}-Black"), ("DGUT_E08", "{0}-Spider-6"),
            ("DGUT_F01", "{0}-Blue"), ("DGUT_F02", "{0}-Blue-2"), ("DGUT_F03", "{0}-Salamander"), ("DGUT_F04", "{0}-Pink-2"), ("DGUT_F05", "{0}-Centipede"), ("DGUT_F06", "{0}-Leech-5"), ("DGUT_F08", "{0}-Green"),
            ("DGUT_G01", "{0}-Snail-3"), ("DGUT_G02", "{0}-Salamander-2"), ("DGUT_G03", "{0}-Pink"), ("DGUT_G04", "{0}-DropBug"), ("DGUT_G05", "{0}-Leech-5"), ("DGUT_G06", "{0}-Centipede"), ("DGUT_G07", "{0}-Leech-6"));
        Live(HeirWest, ("DGUT_A02", "{0}-White"), ("DGUT_A03", "{0}-Green"), ("DGUT_A05", "{0}-Snail"), ("DGUT_A07", "{0}-Small Centipede-2"), ("DGUT_A09", "{0}-Salamander"), ("DGUT_B03", "{0}-White"),
            ("DGUT_D02", "{0}-White"), ("DGUT_D03", "{0}-Green"), ("DGUT_D05", "{0}-Snail"), ("DGUT_D06", "{0}-Small Centipede-2"), ("DGUT_D08", "{0}-White"),
            ("DGUT_E01", "{0}-DropBug-2"), ("DGUT_E02", "{0}-Salamander"), ("DGUT_E03", "{0}-Small Centipede-2"), ("DGUT_E05", "{0}-Black"), ("DGUT_E06", "{0}-Centipede"), ("DGUT_E07", "{0}-Black-2"), ("DGUT_E08", "{0}-Spider-8"),
            ("DGUT_F01", "{0}-Blue"), ("DGUT_F02", "{0}-White"), ("DGUT_F03", "{0}-Salamander"), ("DGUT_F04", "{0}-White"), ("DGUT_F05", "{0}-Centipede"), ("DGUT_F06", "{0}-Leech-4"), ("DGUT_F08", "{0}-DropBug"),
            ("DGUT_G01", "{0}-Snail"), ("DGUT_G02", "{0}-Green"), ("DGUT_G03", "{0}-White"), ("DGUT_G04", "{0}-DropBug-2"), ("DGUT_G06", "{0}-Centipede"), ("DGUT_G07", "{0}-Small Centipede-3"));
        Live(HeirEast, ("DGUT_A02", "{0}-Green"), ("DGUT_A03", "{0}-Pink"), ("DGUT_A05", "{0}-Snail-3"), ("DGUT_A07", "{0}-Small Centipede-3"), ("DGUT_A09", "{0}-Salamander-2"), ("DGUT_B01", "{0}-CicadaB-2"),
            ("DGUT_D01", "{0}-CicadaA-2"), ("DGUT_D02", "{0}-Yellow-2"), ("DGUT_D03", "{0}-Pink-2"), ("DGUT_D04", "{0}-CicadaA-2"), ("DGUT_D05", "{0}-Snail-3"), ("DGUT_D06", "{0}-Small Centipede-3"), ("DGUT_D08", "{0}-Blue-2"),
            ("DGUT_E01", "{0}-DropBug-2"), ("DGUT_E02", "{0}-Salamander-2"), ("DGUT_E03", "{0}-Centipede"), ("DGUT_E04", "{0}-Leech-8"), ("DGUT_E05", "{0}-Black"), ("DGUT_E06", "{0}-Small Centipede-4"), ("DGUT_E07", "{0}-Black-2"), ("DGUT_E08", "{0}-Spider-8"),
            ("DGUT_F01", "{0}-Blue-2"), ("DGUT_F02", "{0}-Cyan"), ("DGUT_F03", "{0}-Salamander-2"), ("DGUT_F04", "{0}-Yellow-3"), ("DGUT_F05", "{0}-Centipede-2"), ("DGUT_F06", "{0}-Leech-8"), ("DGUT_F08", "{0}-Green"),
            ("DGUT_G01", "{0}-Leech-6"), ("DGUT_G02", "{0}-Salamander-3"), ("DGUT_G03", "{0}-Green"), ("DGUT_G04", "{0}-DropBug-2"), ("DGUT_G05", "{0}-Leech-8"), ("DGUT_G06", "{0}-Centipede-2"), ("DGUT_G07", "{0}-Leech-8"));
        Live($"{Forebear},{HeirWest},{HeirEast}", ("DGUT_A04", "{0}-Scavenger-2"), ("OFFSCREEN", "0-Scavenger-3"));
        return region;
    }

    // How these rooms are shaped, after studying the game's own:
    //   Passages come first. Rock is what is left between them, so there is always something to go round.
    //   How tight they are varies on purpose. A06, A09, B02 and C01 are open, A05, A07 and B03 are all squeezing through, and the rest are in between.
    //   Every room has a second way through, usually a crawlway, and a pocket or two worth finding.
    //   Exits open within 3 tiles of the edge of the screen, and nothing drops out of sight into the next screen. check_rooms.py insists on both.

    /// <summary>Washout: where the flood leaves the Forebear, dropped in at (15, 25). A gully winds down to the right, over a cellar with a way out below.</summary>
    private static Layout A01()
    {
        Layout room = Screens("dgut_a01", 1, 1);
        room.Way(8, (10, 23), (19, 23)).Way(8, (19, 23), (30, 17), (38, 13), (50, 13)).Way(4, (52, 13), (58, 16), (62, 16));
        room.Way(5, (28, 5), (46, 5)).Carve(45, 5, 47, 13).Carve(31, 27, 37, 31);
        Pole(room, 46, 5, 16);
        Exit(room, "DGUT_A02", 63, 16, 1, 0);
        Drop(room, "DGUT_A05", 31, 5);
        Spear(room, 10, 24);
        // The first rope, somewhere nothing lives, under a hollow in the roof with fruit in it.
        Gear(room, "TetherSpool", 36, 17);
        room.Fruit((12, 26), (34, 29), (41, 15), (38, 7));
        Weathered(room, 3);
        room.Sluice(-1, 8);
        // Over the top, and back up from the cellar to where he started.
        room.Tunnel(21, 28, 50, 28).Tunnel(50, 18, 50, 28);
        room.Tunnel(12, 7, 25, 7).Tunnel(12, 7, 12, 22).Platform(12, 12, 22);
        return room;
    }

    /// <summary>Terraces: down one side of a pool and up the other, with a gallery running over the top.</summary>
    private static Layout A02()
    {
        Layout room = Screens("dgut_a02", 2, 1);
        room.Way(5, (6, 20), (16, 20)).Way(6, (16, 20), (24, 14), (36, 14), (43, 9)).Way(9, (43, 9), (80, 9)).Way(6, (80, 9), (90, 14)).Way(5, (90, 14), (108, 14), (117, 8), (129, 8));
        room.Carve(50, 5, 62, 8);
        room.WaterLevel = 7;
        room.Way(5, (22, 27), (50, 27)).Way(4, (50, 27), (56, 24), (84, 24), (90, 27), (112, 27), (120, 22), (130, 22)).Way(4, (8, 29), (12, 29));
        room.Carve(29, 19, 31, 27).Carve(39, 31, 41, 33).Carve(99, 18, 101, 27);
        room.Platform(52, 60, 12).Platform(104, 110, 18);
        Pole(room, 30, 14, 30);
        Pole(room, 40, 27, 33);
        Pole(room, 100, 14, 29);
        Exit(room, "DGUT_A01", 4, 20, -1, 0);
        Exit(room, "DGUT_S01", 131, 22, 1, 0);
        Exit(room, "DGUT_A03", 131, 8, 1, 0);
        Exit(room, "DGUT_A06", 40, 33, 0, 1);
        Den(room, 32, 14, 0, -1);
        Spear(room, 95, 15);
        room.Fruit((10, 30), (26, 29), (46, 11), (70, 12), (94, 16), (124, 10));
        Weathered(room, 3);
        room.Sluice(-1, 12);
        room.Tunnel(14, 30, 20, 30).Tunnel(74, 16, 74, 23).Platform(74, 74, 23);
        return room;
    }

    /// <summary>Drain: an old pump house, two screens tall. Two shafts climb it side by side.</summary>
    private static Layout A03()
    {
        Layout room = Screens("dgut_a03", 1, 2);
        room.Carve(4, 6, 40, 11).Carve(18, 12, 34, 14).Carve(41, 6, 56, 9).Carve(52, 10, 55, 24).Carve(34, 22, 63, 26).Carve(14, 12, 17, 30).Carve(8, 28, 30, 33).Carve(23, 34, 25, 42);
        room.Carve(14, 42, 57, 47).Carve(54, 48, 57, 58).Carve(20, 57, 60, 62).Carve(14, 48, 17, 60).Carve(14, 58, 20, 62).Carve(43, 63, 45, 71);
        room.Block(22, 6, 25, 8).Block(30, 6, 32, 7).Block(34, 42, 37, 44).Block(26, 60, 34, 62).Block(42, 25, 47, 26);
        room.Platform(26, 29, 10).Platform(40, 46, 45).Platform(18, 24, 44).Platform(23, 25, 38).Platform(52, 55, 21);
        Pole(room, 16, 6, 32);
        Pole(room, 53, 6, 25);
        Pole(room, 24, 28, 46);
        Pole(room, 55, 42, 61);
        Pole(room, 15, 42, 61);
        Pole(room, 44, 57, 71);
        Exit(room, "DGUT_A02", 4, 6, -1, 0);
        Exit(room, "DGUT_A04", 63, 22, 1, 0);
        Exit(room, "DGUT_C02", 44, 71, 0, 1);
        Den(room, 56, 6, 1, 0);
        Gear(room, "TetherSpool", 38, 58);
        room.Fruit((36, 8), (28, 31), (58, 24), (50, 45), (22, 60));
        Weathered(room, 2);
        room.Sluice(-1, 8);
        room.Tunnel(31, 30, 38, 30).Tunnel(38, 27, 38, 30);
        room.Tunnel(49, 27, 49, 41).Platform(49, 49, 41);
        room.Tunnel(29, 48, 29, 56).Platform(29, 29, 56);
        return room;
    }

    /// <summary>Camp: three floors the scavengers have moved into, spears and a way down to the tank.</summary>
    private static Layout A04()
    {
        Layout room = Screens("dgut_a04", 1, 1);
        room.Carve(4, 8, 63, 12).Carve(12, 17, 63, 21).Carve(18, 26, 50, 30).Carve(33, 5, 39, 8);
        room.Carve(14, 13, 16, 16).Carve(50, 13, 52, 16).Carve(24, 22, 26, 25).Carve(44, 22, 46, 25);
        room.Block(20, 8, 23, 9).Block(30, 20, 40, 21).Block(33, 29, 37, 30);
        // The hatches keep every pole joined to the floors, because scavengers won't jump to one.
        room.Platform(54, 59, 11).Platform(28, 33, 28).Platform(14, 16, 16).Platform(50, 52, 16).Platform(24, 26, 25).Platform(44, 46, 25);
        Pole(room, 15, 8, 20);
        Pole(room, 51, 8, 20);
        Pole(room, 25, 17, 29);
        Pole(room, 45, 17, 29);
        Exit(room, "DGUT_A03", 4, 8, -1, 0);
        Exit(room, "DGUT_B03", 63, 17, 1, 0);
        Drop(room, "DGUT_A09", 36, 5);
        Den(room, 63, 8, 1, 0);
        room.Door(PipeKind.ScavengerHole, "", 18, 26, -1, 0);
        foreach ((int x, int y) in new[] { (28, 26), (40, 26), (56, 17) }) Spear(room, x, y);
        room.Fruit((10, 10), (46, 10), (42, 19), (48, 28));
        Weathered(room, 2);
        room.Tunnel(7, 13, 7, 19).Tunnel(7, 19, 11, 19);
        return room;
    }

    /// <summary>Undertow: flooded pipes with a pocket of air in the middle of each dive. Those who look up find a dry way over.</summary>
    private static Layout A05()
    {
        Layout room = Screens("dgut_a05", 2, 1);
        room.Way(5, (6, 18), (14, 18), (24, 9), (38, 9), (46, 14), (52, 9), (60, 17)).Way(6, (60, 17), (76, 17)).Way(5, (76, 17), (85, 8), (96, 8), (104, 14), (112, 8), (121, 17), (129, 17));
        room.Carve(63, 23, 65, 33).Way(4, (30, 3), (36, 3)).Way(5, (32, 26), (38, 26)).Way(5, (98, 27), (104, 27));
        room.WaterLevel = 15;
        Pole(room, 64, 17, 33);
        Exit(room, "DGUT_A08", 4, 18, -1, 0);
        Exit(room, "DGUT_A01", 64, 33, 0, 1);
        Exit(room, "DGUT_A07", 131, 17, 1, 0);
        Drop(room, "DGUT_E04", 92, 8);
        Den(room, 28, 3, -1, 0);
        room.Fruit((10, 20), (35, 28), (70, 20), (101, 29), (126, 19));
        Weathered(room, 3);
        room.Sluice(-1, 19);
        room.Tunnel(10, 23, 10, 28).Tunnel(10, 28, 58, 28).Tunnel(58, 22, 58, 28);
        room.Tunnel(77, 23, 77, 29).Tunnel(77, 29, 125, 29).Tunnel(125, 22, 125, 29);
        room.Tunnel(33, 7, 33, 8);
        return room;
    }

    /// <summary>Heaps: three screens of rubbish under open sky. Over the top is quick and exposed. Underneath, the heaps are hollow.</summary>
    private static Layout A06()
    {
        Layout room = Screens("dgut_a06", 3, 1);
        room.Cave(new[] { (4, 16), (14, 17), (28, 25), (38, 26), (50, 18), (62, 14), (74, 14), (84, 20), (96, 29), (106, 29), (118, 20), (128, 14), (146, 15), (160, 23), (172, 24), (186, 16), (199, 15) }, new[] { (4, 37), (199, 37) });
        room.Way(5, (24, 15), (36, 15)).Way(4, (36, 7), (44, 7)).Way(5, (60, 6), (76, 6)).Carve(70, 11, 72, 14);
        room.Way(5, (92, 20), (106, 20)).Way(5, (88, 9), (114, 9)).Carve(103, 14, 105, 19).Way(5, (160, 14), (172, 14));
        room.Ledge(54, 22, 62, 23).Ledge(130, 22, 140, 23).Platform(70, 72, 13);
        Pole(room, 64, 14, 26);
        Pole(room, 71, 6, 17);
        Pole(room, 104, 9, 24);
        Pole(room, 142, 15, 26);
        Exit(room, "DGUT_C01", 4, 16, -1, 0);
        Drop(room, "DGUT_A02", 61, 6);
        Exit(room, "DGUT_B01", 199, 15, 1, 0);
        Den(room, 166, 14, 0, -1);
        Spear(room, 100, 29);
        Spear(room, 33, 15);
        room.Fruit((28, 18), (40, 9), (96, 23), (110, 12), (170, 17));
        Weathered(room, 3);
        // In at the foot of each heap, and out at the other side.
        room.Tunnel(12, 12, 12, 16).Platform(12, 12, 16).Tunnel(12, 12, 22, 12).Tunnel(22, 12, 22, 15).Tunnel(38, 15, 60, 15).Tunnel(36, 11, 36, 14);
        room.Tunnel(46, 8, 58, 8).Tunnel(78, 9, 86, 9).Tunnel(80, 20, 90, 20).Tunnel(108, 20, 119, 20).Tunnel(98, 25, 98, 28).Platform(98, 98, 28);
        room.Tunnel(116, 10, 144, 10).Tunnel(144, 10, 144, 14).Platform(144, 144, 14).Tunnel(146, 15, 158, 15).Tunnel(174, 16, 187, 16);
        return room;
    }

    /// <summary>Crawlways: small chambers and the pipes between them. Too tight for lizards, not for centipedes.</summary>
    private static Layout A07()
    {
        Layout room = Screens("dgut_a07", 1, 1);
        room.Cave(new[] { (4, 16), (17, 14) }, new[] { (4, 20), (10, 23), (17, 19) });
        room.Cave(new[] { (45, 22), (63, 21) }, new[] { (45, 27), (54, 31), (63, 26) });
        room.Cave(new[] { (24, 5), (42, 5) }, new[] { (24, 9), (33, 11), (42, 8) });
        room.Way(4, (32, 20), (39, 20));
        Exit(room, "DGUT_A05", 4, 16, -1, 0);
        Exit(room, "DGUT_A09", 63, 21, 1, 0);
        Drop(room, "DGUT_S02", 38, 5);
        // Off the low road round the bottom.
        room.Carve(48, 6, 52, 9);
        Drop(room, "DGUT_E06", 50, 6);
        Den(room, 24, 5, -1, 0);
        room.Fruit((10, 18), (54, 26), (30, 7), (35, 22));
        Weathered(room, 2);
        // Low road, with a drop to the chamber above the shelter.
        room.Tunnel(15, 14, 51, 14).Tunnel(34, 12, 34, 14).Tunnel(51, 14, 51, 21);
        // High road, and a store between the two.
        room.Tunnel(12, 22, 12, 27).Tunnel(12, 27, 45, 27).Tunnel(24, 14, 24, 27).Tunnel(37, 14, 37, 19).Tunnel(32, 24, 32, 27);
        room.Tunnel(24, 21, 29, 21).Tunnel(41, 22, 44, 22);
        // Round the bottom, on both sides.
        room.Tunnel(43, 6, 58, 6).Tunnel(58, 6, 58, 20).Platform(58, 58, 20);
        room.Tunnel(8, 7, 23, 7).Tunnel(8, 7, 8, 14).Platform(8, 8, 14);
        return room;
    }

    /// <summary>Chimney: a crooked flue, two screens tall. It joins the gatehouse to the undertow, and something is tucked away halfway up.</summary>
    private static Layout A08()
    {
        Layout room = Screens("dgut_a08", 1, 2);
        room.Way(5, (61, 6), (40, 6)).Way(6, (40, 6), (24, 12)).Carve(20, 12, 25, 26).Way(6, (23, 25), (40, 29)).Carve(39, 29, 43, 46);
        room.Way(5, (41, 45), (28, 45), (18, 43), (6, 43)).Carve(28, 46, 32, 60).Way(6, (30, 60), (48, 64)).Way(5, (48, 64), (61, 64)).Way(4, (52, 24), (57, 24)).Way(4, (22, 13), (6, 14));
        room.Platform(39, 43, 38).Platform(28, 32, 54);
        Pole(room, 22, 12, 28);
        Pole(room, 41, 29, 47);
        Pole(room, 30, 45, 63);
        Exit(room, "DGUT_A05", 63, 6, 1, 0);
        Exit(room, "DGUT_B04", 4, 43, -1, 0);
        Exit(room, "DGUT_E01", 4, 14, -1, 0);
        WestWall.Chute(room, "DGUT_C01", 62, 68, 64);
        Gear(room, "TetherSpool", 56, 24);
        room.Fruit((50, 8), (32, 30), (12, 45), (40, 65));
        Weathered(room, 3);
        room.Tunnel(52, 11, 52, 23).Tunnel(55, 28, 55, 31).Tunnel(44, 31, 55, 31);
        room.Tunnel(44, 46, 55, 46).Tunnel(55, 46, 55, 63).Platform(55, 55, 63);
        return room;
    }

    /// <summary>Settling tank: one of the big open ones. A vault over two deep tanks, with a pump tower between them and a roof over each with a well in it.</summary>
    private static Layout A09()
    {
        Layout room = Screens("dgut_a09", 2, 2);
        room.Carve(18, 5, 58, 56).Carve(78, 5, 118, 56).Carve(59, 45, 77, 60).Carve(30, 57, 106, 61).Carve(4, 41, 17, 46).Carve(119, 41, 131, 46).Carve(99, 62, 101, 71);
        room.Carve(59, 16, 77, 20).Carve(59, 7, 77, 10).Carve(61, 25, 75, 29).Keep(62, 29).Keep(74, 25);
        room.Block(52, 11, 58, 15).Block(78, 11, 84, 15);
        // Each tank is roofed over but for a well beside the tower. A shelf lies under it, and a pole runs down past the end of that.
        room.Block(18, 38, 38, 40).Block(57, 30, 58, 44).Ledge(39, 32, 55, 33).Block(98, 38, 118, 40).Block(78, 30, 79, 44).Ledge(81, 32, 97, 33);
        room.WaterLevel = 14;
        Pole(room, 51, 5, 20);
        Pole(room, 44, 34, 47);
        Pole(room, 92, 34, 47);
        Pole(room, 56, 16, 48);
        Pole(room, 80, 16, 48);
        Pole(room, 85, 5, 20);
        Pole(room, 100, 41, 71);
        Exit(room, "DGUT_A07", 4, 41, -1, 0);
        Drop(room, "DGUT_G05", 74, 7);
        Exit(room, "DGUT_A04", 100, 71, 0, 1);
        Exit(room, SluiceGate.ToUpperInvariant(), 131, 41, 1, 0);
        Den(room, 42, 5, 0, -1);
        Spear(room, 64, 45);
        Gear(room, "TetherSpool", 72, 25);
        // By the way in, for the bare wall of the tower. Well back from the well, so that a bump can't drop it into the water.
        Gear(room, "ClingResin", 14, 41);
        room.Fruit((12, 44), (40, 52), (66, 28), (92, 52));
        Weathered(room, 4);
        room.Sluice(-1, 32);
        // Up through the middle of the tower, and out where both screens can see it.
        room.Tunnel(74, 21, 74, 24).Platform(74, 74, 24).Tunnel(62, 30, 62, 44).Platform(62, 62, 44);
        return room;
    }

    /// <summary>Pipeyard: a street with houses over it. The high road splits here, along the street to the valve house or up through the attics to the rooftops.</summary>
    private static Layout B01()
    {
        Layout room = Screens("dgut_b01", 1, 1);
        room.Carve(4, 6, 63, 10).Carve(8, 15, 24, 19).Carve(32, 15, 46, 18).Carve(14, 24, 40, 28).Carve(50, 22, 63, 28).Carve(47, 16, 55, 18);
        room.Carve(12, 11, 14, 14).Carve(42, 11, 44, 14).Carve(18, 20, 20, 23).Carve(53, 19, 55, 21);
        room.Block(24, 27, 30, 28).Block(56, 27, 60, 28).Carve(15, 29, 17, 33);
        room.Platform(26, 33, 9).Platform(32, 36, 26);
        Pole(room, 13, 6, 18);
        Pole(room, 43, 6, 17);
        Pole(room, 19, 15, 26);
        Pole(room, 54, 16, 25);
        Pole(room, 16, 24, 33);
        Exit(room, "DGUT_A06", 4, 6, -1, 0);
        Exit(room, "DGUT_D08", 16, 33, 0, 1);
        Exit(room, "DGUT_C02", 63, 6, 1, 0);
        Exit(room, "DGUT_B02", 63, 22, 1, 0);
        Den(room, 38, 28, 0, 1);
        Spear(room, 36, 15);
        room.Fruit((22, 8), (10, 17), (50, 8), (22, 26));
        Weathered(room, 2);
        room.Tunnel(25, 16, 31, 16).Tunnel(41, 25, 49, 25);
        return room;
    }

    /// <summary>Rooftops: over the top and jump the gaps, or go in through the windows. Two of the alleys lead somewhere. A cable comes down here from the canopy.</summary>
    private static Layout B02()
    {
        Layout room = Screens("dgut_b02", 2, 1);
        room.Carve(4, 17, 24, 37).Carve(25, 5, 31, 37).Carve(32, 21, 56, 37).Carve(57, 9, 60, 37).Carve(61, 18, 84, 37).Carve(85, 6, 88, 37).Carve(89, 23, 109, 37).Carve(110, 5, 116, 37).Carve(117, 19, 131, 37);
        room.Carve(36, 9, 52, 13).Carve(64, 6, 82, 11).Carve(92, 8, 106, 11).Carve(92, 15, 106, 18).Carve(98, 12, 100, 14);
        room.Block(10, 17, 13, 19).Block(42, 21, 45, 22).Block(100, 23, 102, 25).Block(72, 6, 75, 7);
        room.Ledge(66, 22, 78, 23).Platform(40, 48, 11);
        // The foot of the canopy, and the way up into it.
        room.Block(34, 31, 54, 37).Block(38, 29, 50, 30);
        WestWall.Chute(room, GateName(CanopyGate), 46, 29, 23);
        Pole(room, 26, 5, 19);
        Pole(room, 30, 8, 23);
        Pole(room, 58, 9, 23);
        Pole(room, 80, 18, 27);
        Pole(room, 86, 6, 25);
        Pole(room, 99, 8, 17);
        Pole(room, 111, 5, 25);
        Pole(room, 115, 5, 21);
        Exit(room, "DGUT_B01", 4, 17, -1, 0);
        Drop(room, "DGUT_C02", 28, 5);
        Drop(room, "DGUT_B03", 113, 5);
        Exit(room, "DGUT_S03", 131, 19, 1, 0);
        Spear(room, 50, 21);
        Gear(room, "SailSeed", 72, 24);
        Gear(room, "TetherSpool", 104, 15);
        room.Fruit((38, 11), (68, 9), (78, 9), (94, 10));
        Weathered(room, 2);
        room.Tunnel(32, 10, 35, 10).Tunnel(53, 10, 56, 10).Tunnel(61, 10, 63, 10).Tunnel(83, 8, 84, 8).Tunnel(89, 9, 91, 9).Tunnel(107, 9, 109, 9).Tunnel(107, 16, 109, 16);
        room.Tunnel(74, 12, 74, 17).Platform(74, 74, 17).Tunnel(95, 19, 95, 22).Platform(95, 95, 22);
        return room;
    }

    /// <summary>An opening right through something, with the back of it still there, so that whatever is above still looks held up.</summary>
    internal static void Through(Layout room, int left, int bottom, int right, int top)
    {
        room.Tunnel(left, bottom, right, top);
        room.Fill(room.Backing, left, bottom, right, top);
    }

    /// <summary>Stairwell: five floors down from the rooftops to the camp, or straight down the old chute behind them.</summary>
    private static Layout B03()
    {
        Layout room = Screens("dgut_b03", 1, 2);
        room.Carve(4, 6, 40, 10).Carve(36, 11, 40, 18).Carve(14, 19, 40, 23).Carve(14, 24, 18, 30).Carve(14, 31, 50, 35).Carve(46, 36, 50, 42).Carve(24, 43, 54, 47).Carve(24, 48, 28, 54).Carve(24, 55, 60, 60).Carve(51, 61, 53, 71);
        room.Carve(52, 7, 62, 11).Carve(8, 44, 14, 48).Carve(58, 43, 63, 47);
        room.Block(22, 6, 25, 6).Block(24, 22, 28, 23).Block(28, 31, 31, 32).Block(38, 46, 41, 47).Block(36, 55, 39, 56);
        room.Platform(46, 50, 38).Platform(30, 35, 21).Platform(20, 24, 33).Platform(42, 47, 57);
        Pole(room, 38, 6, 22);
        Pole(room, 16, 19, 34);
        Pole(room, 48, 31, 46);
        Pole(room, 26, 43, 59);
        Pole(room, 52, 55, 71);
        Exit(room, "DGUT_A04", 4, 6, -1, 0);
        Exit(room, "DGUT_B02", 52, 71, 0, 1);
        Exit(room, "DGUT_F01", 63, 43, 1, 0);
        Den(room, 62, 7, 1, 0);
        room.Fruit((12, 8), (34, 22), (42, 33), (11, 46), (34, 58), (58, 9));
        Weathered(room, 2);
        room.Tunnel(41, 7, 51, 7).Tunnel(56, 12, 56, 33).Tunnel(51, 33, 56, 33).Tunnel(15, 45, 23, 45);
        room.Tunnel(8, 11, 8, 21).Tunnel(8, 21, 13, 21).Tunnel(41, 20, 56, 20).Tunnel(55, 44, 57, 44).Tunnel(60, 48, 60, 54).Platform(60, 60, 54);
        return room;
    }

    /// <summary>Larder: nothing leads here but curiosity.</summary>
    private static Layout B04()
    {
        Layout room = Screens("dgut_b04", 1, 1);
        room.Way(5, (61, 8), (48, 9)).Way(7, (16, 9), (24, 7), (32, 10)).Way(5, (16, 21), (28, 22)).Carve(21, 14, 23, 21);
        Pole(room, 22, 8, 24);
        // A bare shaft with something worth having at the top. Spears, rope or resin will all do it.
        room.Carve(56, 11, 58, 22).Fruit((57, 21));
        Exit(room, "DGUT_A08", 63, 8, 1, 0);
        Spear(room, 15, 9);
        Gear(room, "SailSeed", 27, 22);
        // Somewhere quiet to find out what it does.
        Gear(room, "ClingResin", 18, 10);
        room.Fruit((15, 13), (19, 12), (27, 11), (31, 14), (17, 23), (54, 11));
        Weathered(room, 3);
        room.Tunnel(35, 11, 46, 11).Tunnel(31, 23, 50, 23).Tunnel(50, 13, 50, 23);
        return room;
    }

    /// <summary>Gatehouse: both ways west end up in this one great hall, in front of the gate.</summary>
    private static Layout C01()
    {
        Layout room = Screens("dgut_c01", 1, 1);
        room.Carve(4, 6, 49, 26).Carve(50, 17, 63, 21).Carve(53, 5, 62, 10).Carve(50, 6, 52, 9).Carve(56, 11, 58, 16).Carve(26, 27, 28, 33).Carve(40, 27, 42, 33);
        room.Block(43, 14, 49, 16).Block(4, 20, 10, 26);
        room.Platform(20, 34, 18).Platform(56, 58, 16);
        Pole(room, 57, 5, 19);
        Pole(room, 41, 6, 33);
        Pole(room, 27, 19, 33);
        Pole(room, 19, 6, 21);
        Drop(room, "DGUT_A08", 60, 5);
        Exit(room, "DGUT_A06", 63, 17, 1, 0);
        Exit(room, "DGUT_S04", 27, 33, 0, 1);
        Exit(room, "DGUT_D01", 41, 33, 0, 1);
        Exit(room, MiddensGate.ToUpperInvariant(), 4, 6, -1, 0);
        Spear(room, 46, 17);
        room.Fruit((60, 19), (37, 22), (14, 22));
        Weathered(room, 4);
        return room;
    }

    /// <summary>Valve house: galleries round a solid core, with a store shut up inside it. The street, the rooftops and the drain all meet here.</summary>
    private static Layout C02()
    {
        Layout room = Screens("dgut_c02", 1, 1);
        room.Carve(4, 10, 21, 15).Way(5, (20, 10), (27, 6)).Carve(26, 6, 50, 10).Carve(46, 11, 50, 20).Carve(12, 21, 54, 25).Carve(14, 16, 17, 20).Carve(29, 26, 31, 33);
        room.Carve(27, 14, 40, 17).Carve(55, 17, 62, 22);
        room.Block(38, 6, 41, 7).Block(22, 21, 26, 22).Block(38, 24, 44, 25).Block(8, 14, 13, 15);
        room.Platform(14, 17, 20).Platform(46, 50, 15).Platform(46, 50, 20);
        Pole(room, 15, 10, 23);
        Pole(room, 48, 6, 23);
        Pole(room, 30, 21, 33);
        Pole(room, 55, 17, 23);
        Exit(room, "DGUT_B01", 4, 10, -1, 0);
        Exit(room, "DGUT_B02", 30, 33, 0, 1);
        Drop(room, "DGUT_A03", 33, 6);
        Den(room, 62, 17, 1, 0);
        Spear(room, 30, 14);
        Gear(room, "TetherSpool", 37, 14);
        room.Fruit((10, 12), (34, 15), (43, 8), (52, 23));
        Weathered(room, 3);
        // Into the store from the shaft, or up through its floor. The way round the outside is for anyone in a hurry to get down.
        room.Tunnel(41, 15, 45, 15).Tunnel(28, 11, 28, 13).Platform(28, 28, 13);
        room.Tunnel(56, 9, 56, 16).Platform(56, 56, 16).Tunnel(51, 9, 56, 9);
        return room;
    }
}
