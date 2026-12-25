using System;
using static Downstream.RoomBuilder.Middens;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The storm drains: big round pipes under everything, built for a flood that has already been. Dark, wet and loud.
///   E01 catchpit, from the chimney, then E02 the main and E04 the junction to the undertow and the marsh, or down through E03 and E05 to E07, where the brick gives out.
///   E08 is the way to the Rootdeep.
/// </summary>
internal static partial class Gutterlands
{
    /// <summary>Cuts a round pipe, seen end on.</summary>
    private static void Bore(Layout room, int x, int y, int radius)
    {
        for (int up = -radius; up <= radius; up++)
        {
            int half = (int)Math.Round(Math.Sqrt((radius + 0.4) * (radius + 0.4) - up * up));
            room.Carve(x - half, y + up, x + half, y + up);
        }
    }

    /// <summary>Catchpit: a well with what is left of a ramp winding down the inside of it.</summary>
    private static Layout E01()
    {
        Layout room = Dark("dgut_e01", 1, 2);
        room.Chimney(new[] { (6, 22), (12, 18), (30, 20), (44, 17), (60, 21), (69, 27) }, new[] { (6, 46), (14, 49), (28, 47), (44, 50), (58, 47), (69, 40) });
        room.Way(5, (47, 60), (61, 62)).Way(5, (46, 8), (61, 10)).Way(5, (20, 13), (6, 15));
        // The ramp. It ran right round, so half of it is only ever seen from the side.
        Slab(room, 18, 55, 34, 59, 3);
        Slab(room, 34, 50, 50, 46, 3);
        Slab(room, 17, 36, 37, 41, 4);
        Slab(room, 36, 34, 48, 29, 3);
        Slab(room, 19, 20, 33, 24, 3);
        room.Block(42, 38, 50, 40).Block(40, 39, 41, 40);
        // The grating that was over the top of it, on its way down.
        Iron(room, () => { Slab(room, 21, 60, 34, 67, 1); room.Block(40, 14, 50, 14); });
        room.WaterLevel = 7;
        Pole(room, 38, 35, 57);
        Pole(room, 12, 28, 37);
        Pole(room, 32, 25, 36);
        Pole(room, 34, 6, 30);
        Pole(room, 26, 56, 60);
        Pole(room, 45, 47, 62);
        Exit(room, "DGUT_A08", 63, 62, 1, 0);
        Exit(room, "DGUT_E02", 63, 10, 1, 0);
        Exit(room, "DGUT_E03", 4, 15, -1, 0);
        Den(room, 19, 22, -1, 0);
        Spear(room, 22, 58);
        Gear(room, "TetherSpool", 46, 42);
        room.Fruit((54, 64), (24, 45), (42, 25), (12, 17), (22, 32), (54, 12));
        room.Falls.Add((49, 58));
        Weathered(room, 3);
        room.Way(2, (47, 30), (55, 32), (56, 44), (49, 48)).Way(2, (20, 25), (12, 28), (12, 36), (18, 41));
        return room;
    }

    /// <summary>The main: a drain as wide as a street, with everything the last flood carried still jammed in the middle of it.</summary>
    private static Layout E02()
    {
        Layout room = Dark("dgut_e02", 2, 1);
        room.Cave(new[] { (4, 12), (14, 12), (18, 8), (30, 5), (108, 5), (118, 9), (122, 14), (131, 14) }, new[] { (4, 17), (12, 24), (24, 29), (112, 29), (124, 24), (131, 19) });
        room.WaterLevel = 8;
        // Ribs of the brickwork, where the roof is thickest.
        room.Block(38, 24, 42, 29).Block(70, 26, 73, 29).Block(98, 23, 102, 29);
        // The jam.
        foreach ((int from, int to, int bottom, int top) in new[] { (50, 54, 5, 9), (55, 58, 5, 14), (59, 66, 5, 18), (67, 71, 5, 21), (72, 77, 5, 17), (78, 80, 5, 12), (81, 86, 5, 8) }) room.Block(from, bottom, to, top);
        Iron(room, () => { Slab(room, 48, 12, 62, 20, 2); room.Block(73, 18, 82, 19).Block(81, 14, 82, 17); });
        // The walk the workmen had, along one side.
        room.Block(24, 17, 39, 18).Block(38, 19, 39, 24).Block(88, 17, 102, 18).Block(101, 19, 102, 23).Block(109, 12, 121, 13);
        Through(room, 38, 19, 39, 21);
        Through(room, 101, 19, 102, 21);
        CableCanopy.Rope(room, 22, 7, 14);
        CableCanopy.Rope(room, 36, 5, 21);
        CableCanopy.Rope(room, 44, 5, 24);
        CableCanopy.Rope(room, 87, 5, 21);
        CableCanopy.Rope(room, 106, 5, 21);
        Rail(room, 103, 117, 21);
        Exit(room, "DGUT_E01", 4, 12, -1, 0);
        Exit(room, "DGUT_E04", 131, 14, 1, 0);
        Drop(room, "DGUT_E05", 32, 5);
        Den(room, 94, 5, 0, -1);
        Spear(room, 69, 22);
        Spear(room, 98, 19);
        Gear(room, "TetherSpool", 63, 19);
        room.Fruit((12, 20), (30, 24), (56, 26), (78, 24), (92, 24), (112, 24), (84, 13));
        room.Sluice(-1, 12);
        Weathered(room, 3);
        // Through the bottom of it.
        room.Tunnel(48, 10, 60, 10).Way(2, (60, 9), (70, 12), (82, 9)).Tunnel(65, 11, 65, 18).Platform(65, 65, 18);
        room.Way(3, (68, 12), (73, 13));
        return room;
    }

    /// <summary>Strainers: combs of iron, each finer than the one before.</summary>
    private static Layout E03()
    {
        Layout room = Dark("dgut_e03", 1, 1);
        room.Cave(new[] { (4, 9), (12, 9), (18, 5), (50, 5), (56, 8), (63, 8) }, new[] { (4, 16), (10, 23), (24, 30), (46, 29), (56, 24), (63, 23) });
        room.Block(52, 14, 63, 17);
        Iron(room, () =>
        {
            foreach ((int x, int bottom, int top) in new[] { (17, 10, 30), (21, 5, 17), (21, 21, 30), (33, 8, 30), (37, 14, 30), (37, 5, 10), (47, 5, 11), (47, 15, 29) }) room.Block(x, bottom, x, top);
        });
        // Rags and mud, on the side they came from.
        room.Block(18, 14, 19, 16).Block(22, 5, 25, 7).Block(38, 14, 42, 15).Block(34, 8, 34, 10).Block(43, 5, 46, 8);
        room.WaterLevel = 6;
        CableCanopy.Rope(room, 28, 5, 26);
        CableCanopy.Rope(room, 14, 7, 21);
        CableCanopy.Rope(room, 50, 5, 23);
        CableCanopy.Rope(room, 41, 16, 26);
        Exit(room, "DGUT_E01", 63, 18, 1, 0);
        Exit(room, "DGUT_E05", 63, 8, 1, 0);
        Pole(room, 20, 5, 22);
        Den(room, 58, 8, 0, -1);
        Spear(room, 19, 17);
        Gear(room, "ClingResin", 40, 16);
        room.Fruit((10, 18), (30, 26), (42, 24), (24, 24), (55, 12));
        Weathered(room, 2);
        return room;
    }

    /// <summary>Junction: four pipes meet in a ring. Whichever way the water comes in, it goes round.</summary>
    private static Layout E04()
    {
        Layout room = Dark("dgut_e04", 1, 1);
        Bore(room, 33, 19, 14);
        WestWall.Disc(room, room.Solid, 33, 19, 8);
        // The middle was a pump, until somebody took it.
        Bore(room, 33, 19, 4);
        room.Carve(25, 17, 29, 19).Carve(38, 20, 42, 22).Carve(32, 11, 34, 15);
        room.Way(5, (6, 17), (20, 17)).Way(5, (46, 11), (61, 13)).Carve(31, 31, 33, 33);
        room.WaterLevel = 9;
        room.Block(18, 16, 21, 16).Block(40, 29, 43, 31).Block(22, 26, 24, 28);
        Pole(room, 32, 24, 33);
        room.Fill(room.VerticalPole, 32, 24, 32, 26, false);
        Pole(room, 33, 6, 20);
        Pole(room, 44, 9, 25);
        Pole(room, 22, 7, 24);
        Rail(room, 25, 41, 29);
        Exit(room, "DGUT_E02", 4, 17, -1, 0);
        Exit(room, "DGUT_E06", 63, 13, 1, 0);
        Exit(room, "DGUT_A05", 32, 33, 0, 1);
        Den(room, 29, 6, 0, -1);
        Spear(room, 35, 16);
        room.Fruit((12, 20), (30, 21), (52, 16), (38, 26));
        room.Sluice(-1, 16);
        Weathered(room, 2);
        room.Way(2, (47, 20), (55, 24), (57, 17)).Way(2, (17, 22), (12, 27), (20, 31), (27, 29));
        return room;
    }

    /// <summary>The whirl: a funnel in the floor, worn smooth. It hasn't turned for years, but nobody likes the middle.</summary>
    private static Layout E05()
    {
        Layout room = Dark("dgut_e05", 1, 1);
        room.Cave(new[] { (4, 19), (12, 19), (20, 14), (27, 8), (31, 5), (35, 5), (40, 9), (50, 13), (62, 14) }, new[] { (4, 24), (14, 29), (30, 31), (48, 28), (62, 21) });
        // It went round, and so did the walls.
        room.Block(40, 19, 53, 20).Block(44, 17, 50, 18).Block(41, 21, 43, 31).Block(18, 21, 29, 22).Block(18, 23, 20, 31);
        CableCanopy.Rope(room, 33, 5, 29);
        CableCanopy.Rope(room, 22, 13, 20);
        CableCanopy.Rope(room, 54, 14, 24);
        room.Carve(48, 28, 50, 33);
        Pole(room, 49, 21, 33);
        Exit(room, "DGUT_E02", 49, 33, 0, 1);
        Exit(room, "DGUT_E03", 4, 19, -1, 0);
        Through(room, 41, 21, 43, 23);
        Drop(room, "DGUT_E07", 34, 5);
        Den(room, 9, 19, 0, -1);
        Spear(room, 28, 23);
        room.Fruit((14, 25), (38, 26), (46, 15), (56, 18), (27, 17));
        Weathered(room, 3);
        room.Way(2, (13, 18), (16, 8), (26, 6)).Way(2, (42, 9), (52, 6), (57, 13));
        return room;
    }

    /// <summary>Overflow: small pipes, for when the big ones were full. Nothing larger than a centipede can turn round in here.</summary>
    private static Layout E06()
    {
        Layout room = Dark("dgut_e06", 1, 1);
        room.Way(4, (6, 16), (14, 15)).Cave(new[] { (24, 8), (30, 6), (36, 9) }, new[] { (24, 13), (30, 15), (36, 12) }).Way(5, (28, 23), (38, 24)).Way(5, (50, 13), (61, 11)).Way(4, (52, 25), (58, 26)).Carve(43, 23, 45, 33).Way(4, (10, 26), (16, 26)).Way(4, (48, 4), (54, 4));
        room.Block(45, 23, 45, 25);
        Pole(room, 44, 23, 33);
        Exit(room, "DGUT_E04", 4, 16, -1, 0);
        Exit(room, "DGUT_A07", 44, 33, 0, 1);
        Exit(room, "DGUT_G07", 63, 11, 1, 0);
        Den(room, 52, 25, 0, -1);
        Spear(room, 11, 26);
        Gear(room, "TetherSpool", 34, 24);
        room.Fruit((30, 11), (12, 28), (32, 26), (56, 14), (51, 6));
        Weathered(room, 2);
        room.Way(2, (15, 15), (24, 9)).Way(2, (14, 18), (20, 21), (28, 24)).Way(2, (36, 9), (42, 14), (50, 14)).Way(2, (39, 25), (46, 26), (52, 26)).Way(2, (57, 25), (60, 20), (58, 15));
        room.Way(2, (13, 19), (11, 26)).Way(2, (36, 9), (42, 5), (48, 5)).Way(2, (54, 5), (58, 8), (59, 11)).Tunnel(32, 15, 32, 22).Platform(32, 32, 22);
        Pole(room, 32, 7, 24);
        return room;
    }

    /// <summary>Outfall: the brick stops, and what is under it starts. The water goes on down without waiting for anyone.</summary>
    private static Layout E07()
    {
        Layout room = Dark("dgut_e07", 2, 1);
        room.Way(8, (8, 21), (30, 21)).Cave(new[] { (30, 21), (36, 20), (39, 12), (46, 6), (62, 5), (74, 8), (86, 6), (104, 5), (114, 10), (131, 11) }, new[] { (30, 28), (44, 31), (60, 33), (76, 29), (92, 32), (110, 27), (122, 20), (131, 17) });
        // Broken pipe, lying where it fell.
        Iron(room, () => { Loop(room, 58, 8, 7, 2, (x, y) => !(x > 62 && y < 9) && !(x < 54 && y > 11)); room.Block(36, 18, 41, 19); });
        // Roots, as thick as the pipes were.
        CableCanopy.Stay(room, 78, 9, 72, 29, 4);
        CableCanopy.Stay(room, 97, 14, 103, 30, 3);
        room.Block(80, 17, 92, 18).Block(83, 15, 88, 16).Block(99, 17, 109, 18);
        room.WaterLevel = 7;
        CableCanopy.Rope(room, 43, 8, 25);
        CableCanopy.Rope(room, 68, 6, 25);
        CableCanopy.Rope(room, 90, 6, 14);
        CableCanopy.Rope(room, 94, 6, 26);
        CableCanopy.Rope(room, 112, 8, 24);
        CableCanopy.Rope(room, 58, 15, 28);
        room.Carve(11, 27, 13, 33);
        Pole(room, 12, 21, 33);
        Exit(room, "DGUT_E05", 12, 33, 0, 1);
        Exit(room, "DGUT_E08", 131, 11, 1, 0);
        Den(room, 104, 5, 0, -1);
        Den(room, 4, 21, -1, 0);
        Spear(room, 84, 19);
        Gear(room, "TetherSpool", 58, 7);
        Gear(room, "SailSeed", 26, 21);
        room.Fruit((20, 26), (48, 28), (66, 28), (86, 28), (108, 23), (122, 16));
        for (int x = 38; x <= 40; x++) room.Falls.Add((x, 24));
        Weathered(room, 3);
        room.Way(2, (24, 19), (28, 11), (40, 11)).Way(3, (26, 11), (32, 10));
        return room;
    }

    /// <summary>Root door: roots have come through the wall, and made a better door than the one that was here.</summary>
    private static Layout E08()
    {
        Layout room = Dark("dgut_e08", 1, 1);
        room.Way(5, (6, 21), (16, 20)).Cave(new[] { (16, 20), (22, 14), (30, 8), (42, 7), (50, 7), (63, 7) }, new[] { (16, 26), (26, 30), (40, 27), (50, 16), (63, 12) });
        // An arch of roots, and the door frame it pushed over.
        CableCanopy.Stay(room, 44, 7, 34, 28, 4);
        room.Carve(40, 8, 47, 11);
        CableCanopy.Stay(room, 24, 18, 28, 30, 2);
        room.Block(25, 19, 31, 20);
        CableCanopy.Rope(room, 21, 15, 25);
        CableCanopy.Rope(room, 31, 8, 17);
        CableCanopy.Rope(room, 47, 8, 17);
        Exit(room, "DGUT_E07", 4, 21, -1, 0);
        Exit(room, GateName(RootGate), 63, 7, 1, 0);
        Den(room, 36, 7, 0, -1);
        Spear(room, 30, 21);
        room.Fruit((12, 24), (22, 24), (44, 20), (56, 10), (33, 14));
        Weathered(room, 3);
        room.Way(2, (17, 19), (12, 12), (20, 7), (30, 8));
        return room;
    }
}
