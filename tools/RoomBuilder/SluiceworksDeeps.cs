using System;
using static Downstream.RoomBuilder.Gutterlands;
using static Downstream.RoomBuilder.Middens;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The deeps: tanks and pools at the bottom of the works, under everything that still holds water.
///   G01 siphon and G02 settling hall, from the culverts and the deep pool, then G04, the deepest there is, and G05 the drowned lock.
///   G03 the bell, G06 the grids, G07 mussels and G08 the sump go round underneath, and out to the tailrace.
/// </summary>
internal static partial class Sluiceworks
{
    /// <summary>Siphon: down, along and up again, in a pipe wide enough to swim.</summary>
    private static Layout G01()
    {
        Layout room = Dark("dslu_g01", 1, 1);
        room.Carve(18, 8, 23, 33).Carve(18, 6, 44, 11).Carve(39, 6, 44, 28).Carve(39, 23, 63, 28).Way(4, (18, 14), (12, 15), (6, 15));
        room.Block(27, 6, 29, 8).Block(35, 10, 37, 11).Block(18, 21, 19, 22);
        room.WaterLevel = 14;
        Pole(room, 21, 7, 33);
        Pole(room, 41, 6, 26);
        Exit(room, "DSLU_C01", 21, 33, 0, 1);
        Exit(room, "DSLU_G02", 63, 23, 1, 0);
        Exit(room, "DSLU_G03", 4, 15, -1, 0);
        Den(room, 32, 6, 0, -1);
        Spear(room, 28, 9);
        room.Fruit((9, 17), (54, 26), (43, 26), (32, 9));
        room.Sluice(-1, 20);
        Weathered(room, 3);
        // An inspection crawl, over the hump.
        room.Way(2, (23, 22), (30, 27), (38, 24)).Way(3, (29, 27), (32, 27)).Way(2, (45, 13), (54, 15), (58, 22));
        return room;
    }

    /// <summary>Settling hall: walls from the floor and walls from the roof, turn about, so that anything heavy got tired and sank.</summary>
    private static Layout G02()
    {
        Layout room = Dark("dslu_g02", 2, 1);
        room.Cave(new[] { (4, 15), (12, 15), (16, 5), (118, 5), (123, 15), (131, 15) }, new[] { (4, 21), (14, 29), (50, 30), (120, 28), (131, 21) }).Carve(23, 28, 25, 33);
        room.Block(32, 5, 34, 14).Block(58, 5, 61, 17).Block(90, 5, 92, 15);
        room.Block(45, 11, 47, 30).Block(76, 10, 78, 30).Block(104, 12, 106, 30);
        // Mud, and how high it got.
        Slab(room, 35, 8, 57, 6, 4);
        Slab(room, 62, 9, 75, 6, 5);
        Slab(room, 79, 6, 89, 8, 4);
        // Ways through, for whoever had to shovel it.
        Through(room, 45, 19, 47, 21);
        Through(room, 76, 22, 78, 24);
        Through(room, 104, 20, 106, 22);
        room.Block(48, 17, 52, 18).Block(70, 20, 75, 21).Block(79, 19, 84, 21).Block(98, 18, 103, 19).Block(107, 18, 110, 19);
        room.WaterLevel = 11;
        Pole(room, 24, 5, 33);
        CableCanopy.Rope(room, 18, 5, 18);
        CableCanopy.Rope(room, 30, 5, 17);
        CableCanopy.Rope(room, 37, 7, 24);
        CableCanopy.Rope(room, 55, 6, 23);
        CableCanopy.Rope(room, 64, 8, 25);
        CableCanopy.Rope(room, 87, 7, 24);
        CableCanopy.Rope(room, 95, 5, 22);
        CableCanopy.Rope(room, 116, 5, 24);
        // A bare shaft with something worth having at the top. Spears, rope or resin will all do it.
        room.Carve(5, 19, 7, 33).Carve(8, 31, 12, 33).Fruit((11, 32));
        Exit(room, "DSLU_C02", 24, 33, 0, 1);
        Exit(room, "DSLU_G01", 4, 15, -1, 0);
        Exit(room, "DSLU_G04", 131, 15, 1, 0);
        Drop(room, "DSLU_G07", 112, 5);
        Den(room, 50, 6, 0, -1);
        Den(room, 21, 5, 0, -1);
        Spear(room, 60, 18);
        Gear(room, "TetherSpool", 81, 22);
        room.Fruit((10, 20), (40, 26), (66, 26), (84, 26), (98, 25), (122, 23));
        room.Sluice(-1, 17);
        Weathered(room, 2);
        return room;
    }

    /// <summary>The bell: for mending the bottom of things without letting the water out. There is still air in it.</summary>
    private static Layout G03()
    {
        Layout room = Dark("dslu_g03", 1, 1);
        room.Cave(new[] { (4, 22), (12, 22), (15, 13), (22, 5), (46, 5), (51, 12), (54, 22), (63, 22) }, new[] { (4, 26), (14, 31), (50, 31), (63, 27) });
        Iron(room, () =>
        {
            room.Block(25, 18, 42, 19).Block(27, 20, 40, 20).Block(24, 9, 25, 18).Block(42, 9, 43, 18);
            // The seat inside it.
            room.Block(26, 12, 29, 13).Block(39, 12, 41, 13);
        });
        room.Fill(room.Backing, 24, 9, 43, 20);
        room.WaterLevel = 17;
        // What it hangs from, and the ladders down to it.
        Pole(room, 34, 21, 31);
        CableCanopy.Rope(room, 20, 8, 28);
        CableCanopy.Rope(room, 47, 7, 28);
        CableCanopy.Rope(room, 34, 5, 16);
        // A bare shaft with something worth having at the top. Spears, rope or resin will all do it.
        room.Carve(5, 24, 7, 33).Fruit((6, 32));
        Exit(room, "DSLU_G01", 63, 22, 1, 0);
        Drop(room, "DSLU_G06", 38, 5);
        Den(room, 28, 5, 0, -1);
        Spear(room, 27, 14);
        Gear(room, "TetherSpool", 40, 14);
        room.Fruit((10, 24), (24, 29), (44, 29), (58, 26));
        room.Sluice(-1, 21);
        Weathered(room, 3);
        return room;
    }

    /// <summary>
    /// The deepest pool: it has never been dry. The tower in the middle is how they let the water in, from whatever height was clean.
    /// Past the tower there is no bottom, and that is the way the Leviathan comes in. The game wants more than 20 tiles of open edge under water for one, and 4 clear on each side.
    /// Nobody has to swim there: the way across is over the top.
    /// </summary>
    private static Layout G04()
    {
        Layout room = Dark("dslu_g04", 2, 2);
        room.Cave(new[] { (4, 56), (12, 56), (14, 46), (18, 28), (30, 14), (50, 7), (84, 5), (108, 12), (118, 30), (121, 46), (123, 56), (131, 56) }, new[] { (4, 62), (16, 68), (50, 70), (100, 71), (120, 68), (131, 62) });
        room.Carve(77, 0, 108, 30);
        // The tower, its doors at different depths, and the stub of its bridge.
        room.Block(57, 0, 76, 56).Block(59, 57, 74, 57);
        room.Fill(room.Solid, 62, 11, 70, 53, false);
        Through(room, 57, 14, 61, 17);
        Through(room, 71, 27, 76, 30);
        Through(room, 57, 38, 61, 41);
        Through(room, 71, 49, 76, 52);
        room.Block(62, 33, 66, 34);
        Iron(room, () =>
        {
            Box(room, 57, 57, 76, 66, true, true);
            room.Block(44, 56, 56, 57).Block(77, 56, 82, 57);
        });
        room.Tunnel(62, 54, 62, 57);
        // Something died here, and it was longer than the tower is wide.
        Iron(room, () =>
        {
            for (int i = 0; i < 6; i++) CableCanopy.Stay(room, 32 + i * 4, 14 - i, 35 + i * 4, 21 - i - i / 3, 1);
            Slab(room, 30, 22, 54, 14, 1);
        });
        // Ledges round the sides, where the stone was cut.
        room.Block(20, 47, 28, 48).Block(108, 40, 119, 41).Block(24, 26, 34, 27).Block(100, 24, 112, 25);
        room.WaterLevel = 50;
        Pole(room, 62, 35, 64);
        Pole(room, 17, 32, 60);
        Pole(room, 118, 42, 60);
        CableCanopy.Rope(room, 27, 49, 66);
        Rail(room, 28, 43, 60);
        Rail(room, 83, 117, 60);
        Pole(room, 100, 36, 64);
        Exit(room, "DSLU_G02", 4, 56, -1, 0);
        Exit(room, "DSLU_G05", 131, 56, 1, 0);
        room.Way(4, (20, 24), (12, 21), (6, 21));
        Exit(room, "DSLU_G06", 4, 21, -1, 0);
        Den(room, 48, 8, 0, -1);
        Den(room, 28, 17, 0, -1);
        Den(room, 110, 26, 1, 0);
        Spear(room, 50, 58);
        Spear(room, 64, 35);
        Gear(room, "SailSeed", 72, 58);
        Gear(room, "TetherSpool", 25, 49);
        room.Fruit((10, 60), (40, 66), (92, 68), (124, 62), (64, 63), (64, 50));
        room.Sluice(36, 54);
        Weathered(room, 4);
        return room;
    }

    /// <summary>Drowned lock: the lowest of them all, and the only one with a boat still in it the right way up. It is full of water, but so is everything.</summary>
    private static Layout G05()
    {
        Layout room = Dark("dslu_g05", 2, 1);
        room.Cave(new[] { (4, 16), (14, 16), (15, 6), (58, 6), (60, 10), (75, 10), (77, 5), (116, 5), (118, 15), (127, 15) }, new[] { (4, 22), (12, 29), (60, 31), (118, 29), (127, 23) }).Carve(33, 28, 35, 33);
        Iron(room, () =>
        {
            // Gates, one pair at each end of the sill.
            room.Block(56, 6, 57, 21).Block(80, 5, 81, 20);
            // The boat. It has a lid on it, so it stayed dry inside for a while.
            room.Block(22, 8, 48, 9).Block(20, 10, 22, 14).Block(48, 10, 50, 14).Block(23, 15, 47, 16);
            room.Block(92, 5, 93, 12).Block(92, 13, 106, 14);
        });
        room.Fill(room.Backing, 20, 8, 50, 16);
        Through(room, 56, 6, 57, 8);
        Through(room, 80, 5, 81, 8);
        Through(room, 56, 14, 57, 16);
        Through(room, 80, 14, 81, 16);
        Through(room, 48, 10, 50, 12);
        room.Tunnel(28, 15, 29, 16);
        Through(room, 92, 5, 93, 7);
        room.WaterLevel = 13;
        Pole(room, 34, 17, 33);
        CableCanopy.Rope(room, 17, 6, 20);
        CableCanopy.Rope(room, 52, 6, 24);
        CableCanopy.Rope(room, 59, 8, 25);
        CableCanopy.Rope(room, 78, 5, 24);
        CableCanopy.Rope(room, 84, 5, 24);
        CableCanopy.Rope(room, 109, 5, 24);
        CableCanopy.Rope(room, 115, 5, 19);
        CableCanopy.Rope(room, 29, 10, 20);
        Rail(room, 60, 77, 22);
        Exit(room, "DSLU_G04", 4, 16, -1, 0);
        Exit(room, "DSLU_F07", 34, 33, 0, 1);
        Drop(room, "DSLU_H01", 104, 5);
        Den(room, 40, 6, 0, -1);
        Den(room, 113, 5, 0, -1);
        Spear(room, 42, 10);
        Spear(room, 100, 15);
        Gear(room, "ClingResin", 68, 10);
        room.Fruit((10, 21), (24, 25), (48, 27), (68, 27), (98, 26), (122, 20));
        room.Sluice(-1, 19);
        Weathered(room, 3);
        return room;
    }

    /// <summary>Grids: racks to keep out whatever came down with the water. They have kept out a great deal.</summary>
    private static Layout G06()
    {
        Layout room = Dark("dslu_g06", 1, 1);
        room.Cave(new[] { (6, 10), (12, 6), (22, 5), (50, 5), (55, 14), (63, 14) }, new[] { (6, 18), (14, 26), (30, 29), (52, 27), (63, 20) }).Carve(11, 24, 13, 33);
        Iron(room, () =>
        {
            foreach ((int x, int gap) in new[] { (20, 12), (31, 18), (42, 9) })
            {
                CableCanopy.Stay(room, x, 5, x + 8, 29, 1);
                int at = (int)Math.Round(x + 8 * (gap - 5) / 24.0);
                room.Fill(room.Solid, at - 1, gap, at + 2, gap + 3, false);
            }
        });
        // What they kept out.
        room.Block(16, 5, 20, 8).Block(17, 9, 19, 10).Block(26, 5, 31, 10).Block(28, 11, 32, 13).Block(38, 5, 42, 6);
        Through(room, 19, 5, 21, 7);
        Through(room, 26, 5, 32, 6);
        room.WaterLevel = 9;
        Pole(room, 12, 8, 33);
        CableCanopy.Rope(room, 23, 5, 11);
        CableCanopy.Rope(room, 36, 5, 26);
        CableCanopy.Rope(room, 49, 5, 24);
        CableCanopy.Rope(room, 25, 5, 24);
        // A bare shaft with something worth having at the top. Spears, rope or resin will all do it.
        room.Way(3, (60, 16), (59, 24), (61, 31)).Fruit((60, 30));
        Exit(room, "DSLU_G03", 12, 33, 0, 1);
        Exit(room, "DSLU_G04", 63, 14, 1, 0);
        Drop(room, "DSLU_G08", 46, 5);
        Den(room, 34, 5, 0, -1);
        Spear(room, 30, 14);
        room.Fruit((20, 24), (34, 27), (56, 22), (46, 22), (12, 20));
        room.Sluice(-1, 16);
        Weathered(room, 2);
        room.Way(2, (13, 24), (22, 30), (34, 32), (48, 30), (56, 22));
        return room;
    }

    /// <summary>Mussels: these pipes were wide once. Now there is a way through only where something has kept eating.</summary>
    private static Layout G07()
    {
        Layout room = Dark("dslu_g07", 1, 1);
        room.Way(3, (46, 26), (34, 24), (26, 17), (36, 11), (50, 12), (58, 18), (56, 26), (47, 27)).Way(3, (26, 17), (14, 20), (10, 12), (18, 6), (32, 5)).Way(2, (36, 11), (32, 6)).Way(2, (14, 21), (20, 28), (32, 25));
        room.Way(5, (42, 26), (50, 26)).Carve(45, 28, 47, 33).Way(5, (18, 6), (28, 5)).Way(4, (12, 20), (16, 20));
        Pole(room, 46, 26, 33);
        Pole(room, 57, 17, 27);
        Pole(room, 27, 16, 21);
        room.WaterLevel = 9;
        // A bare shaft with something worth having at the top. Spears, rope or resin will all do it.
        room.Way(3, (10, 19), (9, 25), (11, 32)).Fruit((10, 31));
        Exit(room, "DSLU_G02", 46, 33, 0, 1);
        Drop(room, "DSLU_G08", 24, 5);
        Den(room, 50, 12, 0, -1);
        Spear(room, 14, 21);
        Gear(room, "ClingResin", 58, 18);
        room.Fruit((48, 30), (20, 9), (15, 23));
        room.Sluice(-1, 15);
        room.SmoothSteps();
        return room;
    }

    /// <summary>The sump: everything drains to here, and there were pumps to take it away again. The pipes still hang in it, with their mouths open.</summary>
    private static Layout G08()
    {
        Layout room = Dark("dslu_g08", 2, 1);
        room.Cave(new[] { (6, 16), (12, 14), (18, 6), (40, 5), (62, 7), (78, 7), (92, 5), (112, 6), (118, 14), (131, 14) }, new[] { (6, 22), (14, 28), (40, 31), (72, 28), (104, 31), (122, 27), (131, 20) }).Carve(23, 28, 25, 33).Carve(96, 28, 98, 33);
        Iron(room, () =>
        {
            foreach ((int x, int bottom) in new[] { (32, 11), (50, 15), (86, 10), (106, 13) })
            {
                room.Block(x, bottom, x + 2, 32);
                room.Block(x - 1, bottom, x + 3, bottom + 1).Block(x - 2, bottom, x + 4, bottom);
            }
            // The gallery between them.
            room.Block(35, 20, 47, 21).Block(60, 17, 84, 18);
            room.Block(53, 19, 56, 20);
        });
        Through(room, 32, 22, 34, 24);
        Through(room, 50, 21, 52, 23);
        Through(room, 86, 19, 88, 21);
        Through(room, 106, 19, 108, 21);
        room.Block(12, 20, 20, 21).Block(68, 7, 74, 9);
        room.WaterLevel = 10;
        Pole(room, 24, 6, 33);
        Pole(room, 97, 6, 33);
        CableCanopy.Rope(room, 16, 10, 19);
        CableCanopy.Rope(room, 44, 5, 19);
        CableCanopy.Rope(room, 58, 7, 24);
        CableCanopy.Rope(room, 78, 7, 16);
        CableCanopy.Rope(room, 112, 7, 24);
        CableCanopy.Rope(room, 82, 19, 26);
        Exit(room, "DSLU_G06", 24, 33, 0, 1);
        Exit(room, "DSLU_G07", 97, 33, 0, 1);
        Exit(room, "DSLU_H01", 131, 14, 1, 0);
        Den(room, 56, 7, 0, -1);
        Spear(room, 16, 22);
        Spear(room, 72, 19);
        Gear(room, "TetherSpool", 40, 22);
        room.Fruit((14, 25), (28, 28), (42, 28), (66, 26), (92, 28), (118, 26));
        room.Sluice(-1, 17);
        Weathered(room, 3);
        return room;
    }
}
