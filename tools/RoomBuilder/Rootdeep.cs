using System.Linq;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The Rootdeep: caves under everything, held up by roots, with the deep gate at the bottom. 6 rooms and a shelter so far, out of about 20.
/// The way in is through the Middens.
///   Dry: A01 threshold, A02 root hall, C01 the deep gate.
///   Wet: A01, A03 crawls, B01 drowned gallery, C01.
/// Past the gate, E01 is where the Heir's story ends.
/// </summary>
internal static class Rootdeep
{
    public static RegionPlan Region(Layout middensGate)
    {
        // The game's own gold shimmer, a little at the gate and a lot beyond it.
        Look[] Glowing(string amount) => Eras("", (13, 8)).Select(look => look with { Effects = look.Effects + $"VoidMelt-{amount}-20-20, " }).ToArray();
        var region = new RegionPlan
        {
            Code = "DROT",
            Title = "The Rootdeep",
            Style = Scenery.Roots,
            Looks = Eras("", (13, 8)),
            Districts =
            {
                (Scenery.Temple, Glowing("0.12"), new[] { "drot_c01" }),
                (Scenery.Beyond, Glowing("0.4"), new[] { "drot_e01" }),
            },
            Rooms =
            {
                (middensGate, 0, 0), (A01(), 72, -20), (A02(), 186, -36), (A03(), 90, -88), (B01(), 204, -98), (C01(), 318, -76), (E01(), 402, -100),
                (Shelter("drot_s01", "DROT_A02"), 188, 14),
            },
        };

        foreach ((Layout room, _, _) in region.Rooms)
            if (!room.Gate && !room.Shelter) room.Tidy();

        void Live(string timelines, params (string Room, string Spawns)[] creatures)
        {
            foreach ((string room, string spawns) in creatures) region.Creatures.Add((timelines, room, spawns));
        }
        Live(Forebear, ("DROT_A01", "{0}-Black"), ("DROT_A02", "{0}-Spider-6"), ("DROT_B01", "{0}-Salamander"));
        Live(HeirWest, ("DROT_A01", "{0}-Black"), ("DROT_A02", "{0}-Red Centipede"), ("DROT_B01", "{0}-Salamander"));
        Live(HeirEast, ("DROT_A01", "{0}-Black-2"), ("DROT_A02", "{0}-Red Centipede"), ("DROT_B01", "{0}-Salamander-2"));
        return region;
    }

    // What makes this region its own: nothing down here was built, except round the gate. Caves lean and narrow, roots stand in for poles,
    // and each room leads further down.

    /// <summary>Threshold: the last of the railway above, and a crooked way down round the first great root.</summary>
    private static Layout A01()
    {
        Layout room = Screens("drot_a01", 1, 2);
        room.Way(6, (7, 62), (20, 61), (34, 58), (50, 52), (52, 42), (38, 40)).Way(7, (38, 38), (25, 34)).Way(5, (25, 33), (14, 32), (10, 26)).Way(7, (10, 25), (11, 18), (18, 12)).Way(6, (18, 10), (36, 8), (52, 9), (61, 9));
        room.Way(5, (34, 24), (48, 25)).Way(5, (12, 47), (24, 48));
        Exit(room, DeepwayGate.ToUpperInvariant(), 4, 62, -1, 0);
        Exit(room, "DROT_A02", 63, 9, 1, 0);
        Drop(room, "DROT_A03", 42, 8);
        Den(room, 48, 25, 1, 0);
        Spear(room, 36, 25);
        Gear(room, "TetherSpool", 16, 48);
        room.Fruit((28, 63), (44, 57), (18, 51), (42, 28), (30, 13));
        Pole(room, 52, 42, 57);
        Pole(room, 10, 14, 34);
        Weathered(room, 3);
        room.Way(2, (24, 48), (32, 46), (38, 43)).Way(2, (12, 47), (10, 43), (20, 36)).Way(2, (14, 20), (28, 24), (34, 25));
        Burrow(room, 41, 9);
        return room;
    }

    /// <summary>Root hall: a long cave with one enormous root down through the middle of it. Over the shoulder of it, or in between.</summary>
    private static Layout A02()
    {
        Layout room = Screens("drot_a02", 2, 1);
        room.Cave(new[] { (4, 12), (16, 11), (30, 7), (50, 6), (66, 10), (80, 8), (98, 6), (114, 9), (131, 13) }, new[] { (4, 18), (14, 25), (30, 31), (52, 29), (68, 33), (90, 32), (108, 27), (122, 22), (131, 19) });
        // The root, with a gap through it.
        room.Block(60, 5, 74, 34).Carve(60, 14, 74, 18).Carve(64, 26, 70, 33).Way(3, (56, 25), (66, 26), (78, 25));
        room.Ledge(20, 17, 32, 18).Ledge(92, 16, 106, 17).Block(52, 5, 59, 9).Block(75, 5, 82, 9);
        room.Carve(66, 26, 68, 33);
        Pole(room, 67, 26, 33);
        Pole(room, 56, 10, 27);
        Pole(room, 79, 10, 27);
        Pole(room, 34, 7, 20);
        Pole(room, 90, 7, 20);
        Exit(room, "DROT_A01", 4, 12, -1, 0);
        Exit(room, "DROT_C01", 131, 13, 1, 0);
        Exit(room, "DROT_S01", 67, 33, 0, 1);
        Den(room, 95, 7, 0, -1);
        room.Place("DownstreamWornPainting3", 45, 17);
        Spear(room, 98, 18);
        room.Fruit((14, 20), (26, 27), (40, 25), (86, 26), (100, 25), (118, 19));
        Weathered(room, 4);
        room.Way(2, (10, 18), (16, 14)).Tunnel(60, 11, 74, 11);
        return room;
    }

    /// <summary>Crawls: no room to stand. Every way through is a squeeze, and they all cross in the middle.</summary>
    private static Layout A03()
    {
        Layout room = Screens("drot_a03", 1, 1);
        room.Way(5, (30, 27), (40, 28)).Way(6, (30, 16), (38, 16)).Way(4, (10, 20), (18, 21)).Way(5, (10, 7), (20, 7)).Way(4, (52, 20), (58, 19)).Way(5, (52, 8), (61, 8)).Carve(34, 28, 36, 33);
        Pole(room, 35, 27, 33);
        Exit(room, "DROT_A01", 35, 33, 0, 1);
        Exit(room, "DROT_B01", 63, 8, 1, 0);
        Gear(room, "TetherSpool", 12, 7);
        Spear(room, 56, 19);
        room.Fruit((12, 23), (16, 10), (34, 20), (54, 23), (38, 31));
        Weathered(room, 2);
        room.Way(2, (28, 28), (18, 23)).Way(2, (42, 28), (52, 22)).Way(2, (10, 19), (7, 14), (12, 10)).Way(2, (18, 20), (29, 17)).Way(2, (21, 8), (30, 15)).Way(2, (40, 17), (51, 20)).Way(2, (39, 15), (46, 9), (52, 8)).Way(2, (59, 18), (61, 12));
        room.Way(2, (22, 7), (36, 5), (46, 8));
        return room;
    }

    /// <summary>Drowned gallery: two pools with a dry hump between, and roots to climb along over the water.</summary>
    private static Layout B01()
    {
        Layout room = Screens("drot_b01", 2, 1);
        room.Cave(new[] { (4, 13), (12, 13), (22, 5), (46, 4), (58, 13), (74, 14), (84, 6), (108, 4), (118, 14), (131, 15) }, new[] { (4, 19), (14, 24), (34, 27), (56, 22), (72, 24), (96, 28), (116, 25), (131, 21) });
        room.WaterLevel = 11;
        room.Ledge(30, 15, 38, 16).Ledge(92, 16, 100, 17);
        // The way round under the hump, for anyone who can hold his breath.
        room.Way(3, (46, 5), (66, 5), (86, 6));
        Rail(room, 16, 29, 18);
        Rail(room, 39, 56, 18);
        Rail(room, 76, 91, 19);
        Rail(room, 101, 114, 19);
        Exit(room, "DROT_A03", 4, 13, -1, 0);
        Exit(room, "DROT_C01", 131, 15, 1, 0);
        Den(room, 100, 5, 0, -1);
        Spear(room, 66, 14);
        room.Fruit((22, 22), (34, 24), (48, 21), (82, 23), (96, 25), (122, 21));
        Weathered(room, 3);
        Pole(room, 25, 6, 18);
        Pole(room, 44, 5, 18);
        Pole(room, 88, 6, 19);
        Pole(room, 104, 5, 19);
        room.Way(2, (62, 20), (68, 27), (78, 27), (84, 24));
        Pole(room, 63, 14, 21);
        return room;
    }

    /// <summary>The deep gate: six symbols to stand under, and one door. All on one screen, so the answer can be seen while it is being given.</summary>
    private static Layout C01()
    {
        Layout room = Screens("drot_c01", 1, 1);
        // Rain never gets down here, and the chamber has a flood of its own.
        room.Dry = true;
        room.Cave(new[] { (4, 8), (53, 8) }, new[] { (4, 25), (10, 29), (20, 32), (36, 32), (47, 28), (53, 22) }).Carve(54, 8, 63, 13);
        room.Ledge(4, 19, 12, 20);
        Pole(room, 14, 8, 24);
        Rail(room, 13, 15, 21);
        Exit(room, "DROT_A02", 4, 21, -1, 0);
        Exit(room, "DROT_B01", 4, 8, -1, 0);
        Exit(room, "DROT_E01", 63, 8, 1, 0);
        for (int i = 0; i < 6; i++) room.Place("DownstreamGateSymbol", 19 + i * 6, 8);
        room.PlaceArea("DownstreamDeepGate", 55, 8, 56, 13);
        room.Fruit((9, 25), (30, 30));
        return room;
    }

    /// <summary>Beyond the gate: a stair of roots going down into the light. There is no way back up to look for, and none is needed.</summary>
    private static Layout E01()
    {
        Layout room = Screens("drot_e01", 1, 2);
        room.Dry = true;
        room.Way(7, (7, 62), (18, 61), (30, 55), (44, 52)).Way(8, (44, 51), (50, 42), (38, 34)).Way(6, (36, 33), (18, 32)).Way(8, (16, 30), (12, 20), (22, 12), (30, 12)).Cave(new[] { (22, 7), (30, 6), (52, 6), (60, 8) }, new[] { (22, 16), (32, 23), (48, 23), (60, 14) });
        Exit(room, "DROT_C01", 4, 62, -1, 0);
        Pole(room, 48, 42, 57);
        Pole(room, 44, 36, 48);
        Pole(room, 13, 18, 35);
        Pole(room, 23, 7, 15);
        room.PlaceArea("DownstreamEnding", 38, 6, 56, 13);
        Weathered(room, 4);
        return room;
    }
}
