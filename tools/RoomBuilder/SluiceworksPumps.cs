using static Downstream.RoomBuilder.Gutterlands;
using static Downstream.RoomBuilder.Middens;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The pump halls: under the spillway, where the engines are that lifted the water back up. Dark, and nearly all of it is machine.
///   F01 shaft head, then F02 the screws and F03 the beam engine, or F04 the valves and F05 the boilers. F06 is where it was all run from.
///   F07 the filter beds lead down to the drowned lock.
/// </summary>
internal static partial class Sluiceworks
{
    /// <summary>Shaft head: the winding gear stands over a shaft that has been filled in.</summary>
    private static Layout F01()
    {
        Layout room = Dark("dslu_f01", 1, 1);
        room.Cave(new[] { (4, 11), (12, 11), (18, 6), (45, 6), (51, 12), (63, 12) }, new[] { (4, 19), (10, 25), (26, 31), (48, 30), (56, 24), (63, 18) }).Carve(9, 25, 11, 33);
        Iron(room, () =>
        {
            Loop(room, 34, 24, 4, 1);
            CableCanopy.Stay(room, 25, 6, 32, 20, 2);
            CableCanopy.Stay(room, 42, 6, 36, 20, 2);
            room.Block(29, 13, 38, 13);
            // The cage, down off its rope.
            room.Block(32, 6, 36, 6).Block(32, 10, 36, 10);
        });
        room.Fill(room.Backing, 28, 6, 40, 24);
        Through(room, 24, 6, 28, 8);
        Through(room, 40, 6, 43, 8);
        // Where the engineman stood.
        room.Block(46, 17, 53, 18).Block(16, 18, 22, 19);
        Pole(room, 10, 11, 33);
        CableCanopy.Rope(room, 21, 6, 17);
        CableCanopy.Rope(room, 47, 7, 16);
        Pole(room, 34, 14, 22);
        room.Fill(room.VerticalPole, 34, 20, 34, 20, false);
        CableCanopy.Rope(room, 45, 6, 26);
        Exit(room, "DSLU_D01", 10, 33, 0, 1);
        Exit(room, "DSLU_F02", 63, 12, 1, 0);
        Drop(room, "DSLU_F04", 30, 6);
        Den(room, 38, 6, 0, -1);
        Spear(room, 50, 19);
        room.Fruit((18, 24), (52, 24), (28, 28), (58, 18), (19, 15));
        Weathered(room, 2);
        room.Way(2, (13, 14), (15, 21)).Way(2, (54, 18), (60, 20), (60, 15));
        return room;
    }

    /// <summary>The screws: two of them, as long as the hall, that walked the water uphill. Along the top from blade to blade, or down underneath.</summary>
    private static Layout F02()
    {
        Layout room = Dark("dslu_f02", 2, 1);
        room.Cave(new[] { (4, 11), (12, 11), (17, 5), (30, 5), (112, 18), (131, 18) }, new[] { (4, 17), (14, 26), (34, 30), (116, 33), (131, 25) });
        Iron(room, () =>
        {
            for (int x = 24; x <= 108; x++)
            {
                int y = 11 + (x - 24) * 13 / 84;
                // The join between the two, with nothing over it but a bearing.
                if (x is >= 64 and <= 71) continue;
                room.Block(x, y, x, y + 1);
                if ((x - 24) % 8 == 0) room.Block(x, y - 3, x, y + 4);
            }
            room.Block(66, 13, 69, 16);
        });
        // Walkways bolted to the roof.
        room.Block(38, 23, 50, 24).Block(82, 27, 94, 28);
        room.WaterLevel = 8;
        CableCanopy.Rope(room, 20, 5, 24);
        CableCanopy.Rope(room, 36, 14, 26);
        Pole(room, 52, 17, 27);
        CableCanopy.Rope(room, 65, 10, 23);
        CableCanopy.Rope(room, 80, 21, 30);
        Pole(room, 96, 23, 30);
        CableCanopy.Rope(room, 110, 17, 27);
        Exit(room, "DSLU_F01", 4, 11, -1, 0);
        Exit(room, "DSLU_F03", 131, 18, 1, 0);
        Den(room, 28, 5, 0, -1);
        Spear(room, 44, 25);
        Gear(room, "TetherSpool", 88, 29);
        room.Fruit((12, 18), (42, 20), (58, 24), (74, 26), (102, 28), (122, 24), (46, 11));
        room.Sluice(-1, 14);
        Weathered(room, 2);
        room.Way(2, (36, 5), (60, 5), (74, 9), (78, 11));
        return room;
    }

    /// <summary>The engine: one beam, as heavy as a house, that went up and down for longer than anyone can remember.</summary>
    private static Layout F03()
    {
        Layout room = Dark("dslu_f03", 1, 2);
        room.Carve(10, 6, 56, 31).Carve(8, 36, 58, 66).Carve(4, 8, 9, 12).Carve(57, 8, 63, 12).Carve(4, 37, 7, 42).Carve(16, 67, 50, 69);
        Iron(room, () =>
        {
            Slab(room, 13, 58, 53, 51, 3);
            room.Block(32, 36, 35, 52);
            WestWall.Disc(room, room.Solid, 33, 55, 2);
            // The cylinder, and the wheel it turned.
            Box(room, 17, 6, 30, 23, false, false);
            Loop(room, 44, 17, 9, 2, (x, y) => !(x > 49 && y > 12 && y < 19) && !(x < 40 && y > 20) && y > 7);
            WestWall.Disc(room, room.Solid, 44, 17, 1);
            room.Block(17, 12, 24, 13);
        });
        Through(room, 17, 7, 17, 9);
        Through(room, 30, 7, 30, 9);
        Through(room, 30, 17, 30, 19);
        Through(room, 32, 36, 35, 38);
        room.Tunnel(26, 23, 26, 23);
        // Galleries.
        room.Block(8, 45, 13, 46).Block(48, 43, 58, 44).Block(20, 62, 30, 63).Block(10, 24, 12, 25);
        room.Tunnel(14, 32, 14, 35).Tunnel(55, 32, 55, 35);
        Pole(room, 14, 6, 48);
        room.Tunnel(55, 43, 55, 44);
        Pole(room, 55, 6, 46);
        // The rods, which still hang from either end.
        Pole(room, 18, 36, 54);
        Pole(room, 46, 36, 50);
        Pole(room, 26, 14, 29);
        Pole(room, 31, 56, 68);
        Exit(room, "DSLU_F02", 4, 37, -1, 0);
        Exit(room, "DSLU_F05", 4, 8, -1, 0);
        Exit(room, "DSLU_F07", 63, 8, 1, 0);
        room.WaterLevel = 7;
        Den(room, 58, 55, 1, 0);
        Spear(room, 24, 64);
        Gear(room, "SailSeed", 53, 45);
        Gear(room, "ClingResin", 20, 14);
        room.Fruit((12, 42), (40, 46), (50, 64), (22, 20), (36, 28), (44, 14));
        room.Sluice(-1, 11);
        Weathered(room, 2);
        Pole(room, 58, 45, 56);
        return room;
    }

    /// <summary>Valves: every pipe in the works comes through this wall, and there is a wheel for each one.</summary>
    private static Layout F04()
    {
        Layout room = Dark("dslu_f04", 1, 1);
        room.Cave(new[] { (6, 7), (14, 5), (48, 5), (54, 9), (63, 9) }, new[] { (6, 24), (12, 30), (50, 30), (57, 22), (63, 15) }).Carve(29, 30, 31, 33);
        Iron(room, () =>
        {
            room.Block(6, 11, 25, 13).Block(18, 18, 46, 19).Block(6, 24, 21, 25).Block(36, 10, 47, 12);
            room.Block(41, 13, 43, 17).Block(12, 5, 13, 10).Block(36, 25, 52, 26);
            foreach ((int x, int y) in new[] { (22, 15), (38, 21), (18, 27) }) WestWall.Disc(room, room.Solid, x, y, 1);
        });
        Through(room, 12, 5, 13, 7);
        room.Tunnel(10, 11, 10, 13);
        room.Fill(room.Backing, 6, 5, 54, 30);
        room.WaterLevel = 6;
        Pole(room, 30, 5, 17);
        Pole(room, 32, 20, 28);
        Pole(room, 10, 6, 22);
        CableCanopy.Rope(room, 50, 7, 23);
        Pole(room, 30, 26, 33);
        Rail(room, 22, 31, 27);
        Rail(room, 26, 35, 23);
        CableCanopy.Rope(room, 27, 5, 16);
        Exit(room, "DSLU_F01", 30, 33, 0, 1);
        Exit(room, "DSLU_F05", 63, 9, 1, 0);
        Den(room, 20, 5, 0, -1);
        Spear(room, 40, 27);
        Gear(room, "TetherSpool", 9, 26);
        room.Fruit((9, 20), (34, 16), (56, 14), (24, 9), (43, 23));
        room.Sluice(-1, 10);
        Weathered(room, 1);
        room.Way(2, (53, 20), (59, 19), (60, 14));
        return room;
    }

    /// <summary>Boilers: three in a row, seen from the end. The middle one went off, and that is why it stopped.</summary>
    private static Layout F05()
    {
        Layout room = Dark("dslu_f05", 1, 1);
        room.Carve(6, 5, 61, 28).Carve(4, 8, 6, 12).Carve(61, 8, 63, 12).Carve(32, 29, 34, 33);
        room.Block(4, 5, 7, 7).Block(60, 5, 63, 7);
        Iron(room, () =>
        {
            Loop(room, 16, 14, 7, 2, (x, y) => !(x > 20 && y < 14 && y > 10));
            Loop(room, 33, 14, 7, 2, (x, y) => !(x > 34 && y > 13) && !(x < 30 && y < 13 && y > 9));
            Loop(room, 50, 14, 7, 2, (x, y) => !(x < 47 && y < 14 && y > 9));
            // What it threw, and the pipe it broke.
            Slab(room, 38, 23, 48, 25, 2);
            room.Block(8, 24, 27, 25);
        });
        room.Fill(room.Backing, 9, 7, 57, 21);
        // Ash.
        room.Block(28, 5, 38, 5).Block(30, 6, 35, 6);
        Pole(room, 24, 5, 23);
        CableCanopy.Rope(room, 42, 5, 21);
        Pole(room, 59, 8, 26);
        Pole(room, 8, 8, 22);
        Pole(room, 33, 11, 33);
        Rail(room, 24, 37, 27);
        Exit(room, "DSLU_F04", 4, 8, -1, 0);
        Exit(room, "DSLU_F03", 63, 8, 1, 0);
        Exit(room, "DSLU_F06", 33, 33, 0, 1);
        room.WaterLevel = 5;
        Den(room, 45, 5, 0, -1);
        Spear(room, 14, 10);
        Spear(room, 50, 11);
        Gear(room, "ClingResin", 20, 26);
        room.Fruit((16, 17), (50, 17), (56, 24), (11, 27), (29, 10));
        room.Sluice(-1, 9);
        Weathered(room, 1);
        return room;
    }

    /// <summary>Gauge room: everything was run from here, by somebody who liked to see out.</summary>
    private static Layout F06()
    {
        Layout room = Screens("dslu_f06", 1, 1);
        room.Carve(6, 9, 56, 26).Carve(44, 4, 46, 8).Carve(16, 27, 40, 31);
        // Three windows. One has been let in by the weather.
        foreach (int x in new[] { 14, 24, 34 }) room.Fill(room.Backing, x, 15, x + 7, 24, false);
        Iron(room, () =>
        {
            room.Block(12, 9, 20, 11).Block(21, 9, 33, 12).Block(50, 9, 56, 15).Block(6, 20, 11, 21).Block(43, 19, 56, 20);
            room.Block(52, 16, 56, 18);
        });
        Through(room, 24, 9, 30, 10);
        Through(room, 12, 9, 23, 10);
        Through(room, 31, 9, 33, 10);
        room.Platform(44, 46, 8);
        room.Tunnel(45, 19, 45, 20);
        Pole(room, 45, 4, 22);
        Pole(room, 9, 9, 18);
        Pole(room, 40, 9, 29);
        Rail(room, 12, 39, 26);
        Exit(room, "DSLU_F05", 45, 4, 0, -1);
        Den(room, 55, 21, 1, 0);
        Spear(room, 48, 21);
        Gear(room, "TetherSpool", 27, 13);
        Gear(room, "SailSeed", 8, 22);
        room.Fruit((22, 29), (34, 29), (48, 16), (52, 24), (8, 17));
        Weathered(room, 2);
        return room;
    }

    /// <summary>Filter beds: sand in bays, to make the water fit to drink. It has set, and things live in it.</summary>
    private static Layout F07()
    {
        Layout room = Dark("dslu_f07", 2, 1);
        room.Cave(new[] { (4, 13), (14, 13), (15, 5), (114, 5), (115, 13), (131, 13) }, new[] { (4, 19), (12, 26), (22, 26), (32, 29), (42, 25), (54, 29), (66, 25), (78, 29), (90, 25), (102, 29), (114, 25), (131, 19) });
        foreach (int x in new[] { 28, 42, 56, 78, 92, 104 }) room.Block(x, 5, x + 1, x is 42 or 92 ? 17 : 13);
        // Sand, drifted up against one wall or the other.
        Slab(room, 15, 5, 27, 10, 6);
        Slab(room, 30, 9, 41, 6, 5);
        Slab(room, 44, 6, 55, 7, 3);
        Slab(room, 58, 11, 66, 7, 7);
        Slab(room, 67, 7, 77, 7, 3);
        Slab(room, 80, 6, 91, 10, 5);
        Slab(room, 94, 7, 103, 5, 3);
        Slab(room, 106, 5, 114, 8, 4);
        // The pipe that rained on it, down at one end.
        Iron(room, () =>
        {
            Slab(room, 24, 22, 66, 22, 2);
            Slab(room, 70, 20, 90, 15, 2);
        });
        Through(room, 42, 11, 43, 12);
        room.WaterLevel = 9;
        CableCanopy.Rope(room, 16, 6, 23);
        CableCanopy.Rope(room, 32, 8, 20);
        CableCanopy.Rope(room, 40, 6, 20);
        CableCanopy.Rope(room, 46, 6, 20);
        CableCanopy.Rope(room, 54, 7, 19);
        CableCanopy.Rope(room, 76, 7, 16);
        CableCanopy.Rope(room, 81, 6, 15);
        CableCanopy.Rope(room, 89, 9, 13);
        CableCanopy.Rope(room, 96, 6, 22);
        CableCanopy.Rope(room, 113, 7, 22);
        CableCanopy.Rope(room, 67, 7, 23);
        Pole(room, 34, 23, 28);
        Exit(room, "DSLU_F03", 4, 13, -1, 0);
        Exit(room, "DSLU_G05", 131, 13, 1, 0);
        Den(room, 50, 6, 0, -1);
        Den(room, 98, 6, 0, -1);
        Spear(room, 48, 23);
        Gear(room, "SailSeed", 28, 23);
        room.Fruit((20, 23), (54, 26), (78, 26), (86, 24), (122, 18), (48, 18));
        room.Sluice(-1, 12);
        Weathered(room, 2);
        room.Way(2, (102, 6), (108, 6)).Way(2, (54, 5), (60, 5)).Way(2, (24, 5), (33, 5));
        return room;
    }
}
