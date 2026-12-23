using System.Collections.Generic;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The Gutterlands: 17 rooms so far, out of about 50. Three ways lead from the start to the gatehouse, and they cross.
///   Middle: A01 washout, A02 terraces, A03 drain. Short, with lizards in both.
///   High: A02, A06 heaps, B01 pipeyard, then straight on or over the rooftops (B02). Open ground, with scavengers about.
///   Low: A01, A05 undertow, A07 crawlways, A09 settling tank, A04 camp. Long and wet, with few lizards.
/// A08 (chimney) joins the high road to the low one near the start, and B03 (chute) joins them again near the end.
/// </summary>
internal static class Gutterlands
{
    public static RegionPlan Region(Layout gate)
    {
        var region = new RegionPlan
        {
            Code = "DGUT",
            Title = "Gutterlands",
            Looks = new Look[]
            {
                // The palettes and colours most Garbage Wastes rooms use.
                new("", 9, "Flies-0.2-20-20, ", (8, 0.22), (13, 18), true),
                new("-downstreamheirwest", 13, "Fog-0.3-20-20, Desaturation-0.2-20-20, ", null, (13, 18), true),
                new("-downstreamheireast", 14, "Fog-0.35-20-20, ", null, (13, 18), true),
            },
            Rooms =
            {
                (A01(), 0, 0), (A02(), 112, 0), (A03(), 224, 14), (A04(), 304, 0), (A05(), 20, -50), (A06(), 10, 60), (A07(), 130, -54),
                (A08(), -76, 2), (A09(), 270, -62), (B01(), 152, 88), (B02(), 270, 118), (B03(), 372, 50), (B04(), -150, 0), (C01(), 226, 74),
                (Shelter("dgut_s01", "DGUT_A02"), 160, 42), (Shelter("dgut_s02", "DGUT_A07"), 130, -100), (Shelter("dgut_s03", "DGUT_B02"), 370, 118), (gate, 296, 74),
            },
        };

        void Live(string timelines, params (string Room, string Spawns)[] creatures)
        {
            foreach ((string room, string spawns) in creatures) region.Creatures.Add((timelines, room, spawns));
        }
        Live(Forebear, ("DGUT_A02", "{0}-Green"), ("DGUT_A03", "{0}-Pink"), ("DGUT_A05", "{0}-Snail-2"), ("DGUT_A06", "{0}-Pink"), ("DGUT_A07", "{0}-Small Centipede-2"),
            ("DGUT_A09", "{0}-Salamander"), ("DGUT_B01", "{0}-CicadaB-2"), ("DGUT_B03", "{0}-Green"));
        Live(HeirWest, ("DGUT_A02", "{0}-White"), ("DGUT_A03", "{0}-Green"), ("DGUT_A05", "{0}-Snail"), ("DGUT_A07", "{0}-Small Centipede-2"), ("DGUT_A09", "{0}-Salamander"), ("DGUT_B03", "{0}-White"));
        Live(HeirEast, ("DGUT_A02", "{0}-Green"), ("DGUT_A03", "{0}-Pink"), ("DGUT_A05", "{0}-Snail-3"), ("DGUT_A07", "{0}-Small Centipede-3"), ("DGUT_A09", "{0}-Salamander-2"), ("DGUT_B01", "{0}-CicadaB-2"));
        Live($"{Forebear},{HeirWest},{HeirEast}", ("DGUT_A04", "{0}-Scavenger-2"), ("OFFSCREEN", "0-Scavenger-3"));
        return region;
    }

    /// <summary>Rounds off corners and turns single steps into slopes. Crawlways are cut afterwards, so they keep their shape.</summary>
    private static Layout Weathered(Layout room, int largest = 4)
    {
        room.Soften(largest);
        room.SmoothSteps();
        return room;
    }

    private static void Exit(Layout room, string target, int x, int y, int stepX, int stepY) => room.Door(PipeKind.Exit, target, x, y, stepX, stepY);
    private static void Den(Layout room, int x, int y, int stepX, int stepY) => room.Door(PipeKind.Den, "", x, y, stepX, stepY);

    private static void Spear(Layout room, int x, int y)
    {
        (x, y) = room.OnGround(x, y);
        room.PlaceSpear(x, y);
    }

    private static void Gear(Layout room, string type, int x, int y)
    {
        (x, y) = room.OnGround(x, y);
        room.Place("Downstream" + type, x, y);
    }

    /// <summary>Washout: where the flood leaves the Forebear, dropped in at (15, 25). The way on is plain. The drain in the floor is not.</summary>
    private static Layout A01()
    {
        Layout room = Screens("dgut_a01", 1, 1);
        room.Cave(new[] { (5, 15), (13, 14), (20, 9), (28, 6), (34, 6), (42, 9), (50, 8), (62, 7) }, new[] { (5, 21), (10, 29), (22, 31), (40, 29), (50, 25), (57, 18), (62, 14) });
        room.Ledge(36, 18, 46, 19);
        Pole(room, 34, 8, 21);
        Exit(room, "DGUT_A02", 62, 7, 1, 0);
        Exit(room, "DGUT_A05", 30, 6, 0, -1);
        Spear(room, 9, 15);
        room.Fruit((22, 22), (41, 21), (52, 14));
        return Weathered(room);
    }

    /// <summary>Terraces: two screens round a pool, with ways off in every direction.</summary>
    private static Layout A02()
    {
        Layout room = Screens("dgut_a02", 2, 1);
        room.Cave(new[] { (4, 9), (24, 9), (31, 6), (54, 6), (58, 2), (76, 2), (81, 6), (98, 8), (112, 11), (124, 8), (131, 8) },
            new[] { (4, 19), (12, 28), (34, 30), (46, 32), (60, 27), (74, 26), (90, 31), (118, 32), (131, 29) });
        room.Ledge(13, 16, 26, 17).Ledge(37, 19, 52, 20).Ledge(84, 14, 97, 15).Block(108, 20, 131, 21);
        room.WaterLevel = 4;
        Pole(room, 32, 7, 22);
        Pole(room, 82, 7, 17);
        Pole(room, 103, 9, 24);
        Pole(room, 45, 21, 31);
        Rail(room, 55, 80, 11);
        Rail(room, 53, 83, 20);
        Exit(room, "DGUT_A01", 4, 9, -1, 0);
        Exit(room, "DGUT_S01", 131, 22, 1, 0);
        Exit(room, "DGUT_A03", 131, 8, 1, 0);
        Exit(room, "DGUT_A06", 45, 31, 0, 1);
        Den(room, 119, 9, 0, -1);
        Spear(room, 90, 16);
        room.Fruit((20, 10), (42, 10), (68, 21), (91, 9), (114, 13), (122, 25));
        return Weathered(room);
    }

    /// <summary>Drain: two screens tall, climbed by poles or by rope. The straight way to the gate.</summary>
    private static Layout A03()
    {
        Layout room = Screens("dgut_a03", 1, 2);
        room.Chimney(new[] { (6, 12), (18, 15), (32, 11), (46, 16), (60, 12), (69, 18) }, new[] { (6, 56), (18, 52), (34, 57), (50, 51), (62, 56), (69, 48) });
        room.Block(8, 15, 26, 16).Block(41, 24, 60, 25).Block(8, 34, 27, 35).Block(39, 44, 58, 45).Block(8, 54, 27, 55).Block(38, 62, 60, 62);
        Pole(room, 29, 6, 19);
        Pole(room, 37, 14, 28);
        Pole(room, 31, 23, 38);
        Pole(room, 35, 33, 48);
        Pole(room, 31, 43, 58);
        Pole(room, 34, 53, 66);
        Exit(room, "DGUT_A02", 14, 6, -1, 0);
        Exit(room, "DGUT_A04", 50, 26, 1, 0);
        Exit(room, "DGUT_C01", 44, 68, 0, 1);
        Pole(room, 44, 63, 69);
        Den(room, 52, 6, 1, 0);
        Gear(room, "TetherSpool", 20, 17);
        Gear(room, "TetherSpool", 24, 36);
        room.Fruit((20, 8), (48, 18), (20, 28), (46, 38));
        return Weathered(room);
    }

    /// <summary>Camp: scavengers, spears and a way down to the tank.</summary>
    private static Layout A04()
    {
        Layout room = Screens("dgut_a04", 1, 1);
        room.Cave(new[] { (6, 6), (18, 6), (24, 9), (35, 9), (41, 6), (61, 6) }, new[] { (6, 21), (16, 25), (40, 26), (61, 22) });
        room.Block(3, 14, 16, 15).Block(46, 13, 64, 14);
        // Right beside the ledges, because scavengers won't jump to a pole.
        Pole(room, 17, 6, 18);
        Pole(room, 45, 6, 17);
        Exit(room, "DGUT_A03", 6, 6, -1, 0);
        Exit(room, "DGUT_B03", 61, 15, 1, 0);
        Exit(room, "DGUT_A09", 53, 6, 0, -1);
        Den(room, 61, 6, 1, 0);
        room.Door(PipeKind.ScavengerHole, "", 6, 16, -1, 0);
        foreach ((int x, int y) in new[] { (28, 9), (31, 9), (56, 15) }) Spear(room, x, y);
        room.Fruit((12, 8), (56, 7), (40, 16));
        return Weathered(room);
    }

    /// <summary>Undertow: a flooded tunnel in three dips. From the island in the middle, left goes back up and right goes on.</summary>
    private static Layout A05()
    {
        Layout room = Screens("dgut_a05", 2, 1);
        room.Cave(new[] { (5, 19), (14, 17), (24, 8), (42, 6), (54, 12), (62, 19), (76, 19), (86, 11), (100, 7), (114, 9), (124, 19), (131, 19) },
            new[] { (5, 27), (16, 26), (28, 17), (42, 14), (54, 21), (62, 29), (74, 31), (86, 21), (100, 15), (114, 18), (124, 28), (131, 27) });
        room.WaterLevel = 17;
        Pole(room, 69, 20, 29);
        Exit(room, "DGUT_A08", 5, 19, -1, 0);
        Exit(room, "DGUT_A01", 69, 29, 0, 1);
        Exit(room, "DGUT_A07", 131, 19, 1, 0);
        Den(room, 44, 7, 0, -1);
        room.Fruit((12, 21), (72, 24), (126, 22));
        return Weathered(room, 3);
    }

    /// <summary>Heaps: three screens of open rubbish. Over the top is quick and exposed. A crawlway runs through the biggest heap.</summary>
    private static Layout A06()
    {
        Layout room = Screens("dgut_a06", 3, 1);
        var ground = new[] { (5, 8), (13, 9), (28, 20), (37, 22), (50, 12), (62, 8), (70, 8), (80, 14), (93, 25), (104, 26), (116, 17), (127, 8), (146, 9), (160, 18), (171, 19), (186, 10), (198, 9) };
        var sky = new[] { (5, 37), (198, 37) };
        room.Cave(ground, sky);
        room.Ledge(52, 20, 60, 21).Ledge(134, 19, 144, 20);
        Pole(room, 62, 9, 23);
        Pole(room, 132, 9, 22);
        Pole(room, 98, 26, 33);
        Exit(room, "DGUT_A08", 5, 8, -1, 0);
        Exit(room, "DGUT_A02", 66, 8, 0, -1);
        Exit(room, "DGUT_B01", 198, 9, 1, 0);
        Den(room, 137, 8, 0, -1);
        Spear(room, 100, 26);
        Spear(room, 170, 19);
        room.Fruit((56, 13), (139, 12));
        Weathered(room, 3);
        // Through the heap, out of sight.
        room.Tunnel(74, 11, 123, 11).Tunnel(96, 11, 102, 14);
        return room;
    }

    /// <summary>Crawlways: three small chambers and the tunnels between them. Too tight for lizards, not for centipedes.</summary>
    private static Layout A07()
    {
        Layout room = Screens("dgut_a07", 1, 1);
        room.Cave(new[] { (6, 14), (17, 13) }, new[] { (6, 19), (11, 21), (17, 18) });
        room.Cave(new[] { (45, 22), (61, 21) }, new[] { (45, 28), (52, 31), (61, 27) });
        room.Cave(new[] { (26, 6), (41, 6) }, new[] { (26, 10), (33, 12), (41, 9) });
        Exit(room, "DGUT_A05", 6, 14, -1, 0);
        Exit(room, "DGUT_A09", 61, 21, 1, 0);
        Exit(room, "DGUT_S02", 38, 6, 0, -1);
        Den(room, 26, 6, -1, 0);
        room.Fruit((12, 16), (53, 26), (33, 8));
        Weathered(room, 2);
        // Low road, with a drop to the chamber above the shelter.
        room.Tunnel(18, 14, 51, 14).Tunnel(34, 12, 34, 14).Tunnel(51, 14, 51, 21);
        // High road.
        room.Tunnel(12, 20, 12, 27).Tunnel(12, 27, 44, 27).Tunnel(24, 14, 24, 27);
        return room;
    }

    /// <summary>Chimney: two screens tall. It joins the heaps to the undertow, and something is tucked away halfway up.</summary>
    private static Layout A08()
    {
        Layout room = Screens("dgut_a08", 1, 2);
        room.Chimney(new[] { (6, 22), (20, 15), (40, 21), (58, 13), (69, 20) }, new[] { (6, 46), (20, 51), (40, 43), (58, 53), (69, 46) });
        room.Ledge(24, 15, 36, 16).Block(35, 27, 54, 28).Block(12, 39, 31, 40).Block(35, 51, 56, 52).Block(10, 61, 30, 62);
        Pole(room, 39, 7, 19);
        Pole(room, 32, 17, 31);
        Pole(room, 34, 26, 43);
        Pole(room, 32, 38, 55);
        Pole(room, 33, 50, 65);
        room.Block(44, 62, 56, 63);
        Rail(room, 31, 43, 64);
        Exit(room, "DGUT_A05", 46, 6, 1, 0);
        Exit(room, "DGUT_B04", 21, 41, -1, 0);
        Exit(room, "DGUT_A06", 49, 64, 1, 0);
        Gear(room, "TetherSpool", 46, 29);
        room.Fruit((29, 8), (44, 18), (22, 31), (45, 42));
        return Weathered(room);
    }

    /// <summary>Settling tank: a cavern four screens in size, half full of water. Cross on the cables, or swim with whatever lives there.</summary>
    private static Layout A09()
    {
        Layout room = Screens("dgut_a09", 2, 2);
        room.Cave(new[] { (6, 38), (17, 37), (19, 10), (34, 5), (62, 4), (90, 5), (112, 9), (117, 26), (130, 26) },
            new[] { (6, 46), (20, 58), (44, 68), (72, 70), (98, 65), (116, 52), (130, 40) });
        room.WaterLevel = 14;
        room.Block(38, 0, 46, 28).Block(76, 0, 86, 23);
        room.Ledge(55, 33, 67, 34).Ledge(96, 29, 106, 30).Ledge(40, 44, 54, 45);
        Rail(room, 18, 37, 35);
        Rail(room, 47, 75, 25);
        Rail(room, 87, 116, 25);
        Pole(room, 28, 8, 40);
        Pole(room, 57, 7, 32);
        Pole(room, 92, 7, 33);
        Pole(room, 37, 28, 48);
        Pole(room, 53, 25, 43);
        Pole(room, 124, 26, 46);
        Exit(room, "DGUT_A07", 6, 38, -1, 0);
        Exit(room, "DGUT_A04", 124, 40, 0, 1);
        Den(room, 58, 5, 0, -1);
        Spear(room, 48, 46);
        Gear(room, "TetherSpool", 82, 24);
        room.Fruit((12, 41), (50, 36), (61, 26), (82, 50), (101, 40), (112, 46));
        return Weathered(room);
    }

    /// <summary>Pipeyard: where the high road splits, low to the gatehouse or up to the rooftops.</summary>
    private static Layout B01()
    {
        Layout room = Screens("dgut_b01", 1, 1);
        room.Cave(new[] { (5, 6), (16, 9), (26, 8), (32, 6), (62, 6) }, new[] { (5, 20), (12, 29), (36, 31), (62, 29) });
        room.Ledge(14, 17, 26, 18).Ledge(34, 13, 46, 14).Block(50, 21, 64, 22);
        Pole(room, 30, 8, 21);
        Pole(room, 48, 7, 25);
        Rail(room, 27, 47, 19);
        Exit(room, "DGUT_A06", 5, 6, -1, 0);
        Exit(room, "DGUT_C01", 62, 6, 1, 0);
        Exit(room, "DGUT_B02", 62, 23, 1, 0);
        Den(room, 20, 27, 0, 1);
        Spear(room, 40, 15);
        room.Fruit((20, 12), (56, 14), (40, 23));
        return Weathered(room);
    }

    /// <summary>Rooftops: jump the gaps, or climb down into them. Two of them lead somewhere.</summary>
    private static Layout B02()
    {
        Layout room = Screens("dgut_b02", 2, 1);
        room.Cave(new[] { (4, 5), (131, 5) }, new[] { (4, 37), (131, 37) });
        room.Block(0, 0, 24, 12).Block(33, 0, 52, 16).Block(60, 0, 82, 13).Block(90, 0, 109, 18).Block(118, 0, 135, 15);
        Pole(room, 26, 6, 16);
        Pole(room, 58, 6, 20);
        Pole(room, 84, 6, 17);
        Pole(room, 88, 12, 22);
        Pole(room, 111, 6, 22);
        Rail(room, 25, 32, 14);
        Rail(room, 53, 59, 17);
        Exit(room, "DGUT_B01", 4, 13, -1, 0);
        Exit(room, "DGUT_C01", 29, 5, 0, -1);
        Exit(room, "DGUT_B03", 114, 5, 0, -1);
        Exit(room, "DGUT_S03", 131, 16, 1, 0);
        room.Ledge(66, 22, 78, 23);
        Pole(room, 64, 14, 26);
        Spear(room, 42, 17);
        Gear(room, "SailSeed", 72, 24);
        Gear(room, "TetherSpool", 100, 19);
        room.Fruit((70, 17), (76, 16));
        return Weathered(room, 3);
    }

    /// <summary>Chute: a slanting shaft that drops from the rooftops to the camp.</summary>
    private static Layout B03()
    {
        Layout room = Screens("dgut_b03", 1, 2);
        room.Chimney(new[] { (6, 8), (30, 18), (50, 33), (69, 35) }, new[] { (6, 31), (30, 43), (50, 57), (69, 60) });
        room.Ledge(15, 15, 25, 16).Ledge(31, 26, 38, 27).Ledge(27, 38, 36, 39).Ledge(45, 49, 53, 50).Ledge(38, 60, 46, 61);
        Pole(room, 28, 7, 30);
        Pole(room, 40, 27, 42);
        Pole(room, 42, 39, 53);
        Pole(room, 49, 52, 65);
        Exit(room, "DGUT_A04", 8, 6, -1, 0);
        Exit(room, "DGUT_B02", 42, 68, 0, 1);
        Pole(room, 42, 62, 69);
        Den(room, 31, 6, 1, 0);
        room.Fruit((20, 8), (34, 19), (32, 31), (49, 42));
        return Weathered(room);
    }

    /// <summary>Larder: nothing leads here but curiosity.</summary>
    private static Layout B04()
    {
        Layout room = Screens("dgut_b04", 1, 1);
        room.Cave(new[] { (10, 10), (20, 7), (32, 11), (44, 8), (58, 8) }, new[] { (10, 15), (22, 24), (40, 26), (52, 20), (58, 14) });
        room.Ledge(26, 17, 34, 18);
        Pole(room, 37, 10, 21);
        Exit(room, "DGUT_A08", 58, 8, 1, 0);
        Spear(room, 14, 9);
        Gear(room, "SailSeed", 30, 19);
        room.Fruit((16, 13), (22, 18), (40, 20), (45, 18), (50, 15));
        return Weathered(room);
    }

    /// <summary>Gatehouse: the middle and high roads meet in front of the gate.</summary>
    private static Layout C01()
    {
        Layout room = Screens("dgut_c01", 1, 1);
        room.Cave(new[] { (5, 6), (24, 6), (30, 8), (40, 8), (46, 6), (62, 6) }, new[] { (5, 27), (16, 30), (48, 31), (62, 26) });
        room.Block(3, 15, 15, 16).Ledge(26, 18, 42, 19);
        Pole(room, 17, 7, 20);
        Pole(room, 23, 13, 23);
        Pole(room, 44, 8, 23);
        Pole(room, 34, 20, 31);
        Exit(room, "DGUT_A03", 12, 6, 0, -1);
        Exit(room, "DGUT_B01", 5, 17, -1, 0);
        Exit(room, "DGUT_B02", 34, 29, 0, 1);
        Exit(room, GateName.ToUpperInvariant(), 62, 6, 1, 0);
        Spear(room, 38, 20);
        room.Fruit((9, 9), (35, 11), (54, 16));
        return Weathered(room);
    }
}
