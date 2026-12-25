using System;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The crane yard: where the big things were broken up, before there was anybody to do it by hand. Rust, plate and open sky, with the wall getting close.
///   H01 stacks, H02 the crane, H05 its cab. H04 smelter comes up from the lookout, H03 belt, H06 breakers and H07 windrows go on down to the far side of the toll. H08 is the weigh house.
/// </summary>
internal static partial class Middens
{
    /// <summary>The West Wall, in the distance, and the rest of the yard in front of it: heaps, and cranes that will never lift anything again.</summary>
    private static void WallAhead(Layout room, int wide, int ground = 6)
    {
        CableCanopy.FarWall(room, false, wide);
        void Far(int x, int y) { if (x >= 0 && y >= 0 && x < room.Width && y < room.Height) room.Distant[x, y] = true; }
        int seed = room.Name[6] * 7 + room.Name[7];
        for (int heap = -1; heap * 21 < room.Width; heap++)
        {
            int middle = heap * 21 + Scenery.Hash(heap, seed, 1) % 15, top = 9 + Scenery.Hash(heap, seed, 2) % 11;
            for (int x = middle - 30; x <= middle + 30; x++)
                for (int y = 0; y < ground + top - Math.Abs(x - middle) * 3 / 4 - Scenery.Hash(x / 3, seed, 3) % 2; y++) Far(x, y);
        }
        for (int crane = 0; crane * 58 < room.Width; crane++)
        {
            int mast = crane * 58 + 14 + Scenery.Hash(crane, seed, 4) % 26, top = ground + 21 + Scenery.Hash(crane, seed, 5) % 7, way = Scenery.Hash(crane, seed, 6) % 2 * 2 - 1, reach = 15 + Scenery.Hash(crane, seed, 7) % 9;
            for (int y = 0; y <= top; y++) { Far(mast, y); Far(mast + 1, y); }
            for (int i = -6; i <= reach; i++)
            {
                // Some jibs droop at the end.
                int y = top - (Scenery.Hash(crane, seed, 8) % 3 == 0 ? Math.Max(0, i - 6) / 2 : 0);
                Far(mast + way * i, y);
                Far(mast + way * i, y - 1);
                if (i < -3) { Far(mast + way * i, y - 2); Far(mast + way * i, y - 3); }
                if (i == reach - 2) for (int drop = 1; drop < 8; drop++) Far(mast + way * i, y - drop);
            }
        }
    }

    /// <summary>A shipping box: a hollow shell with whichever ends open.</summary>
    internal static void Box(Layout room, int left, int bottom, int right, int top, bool openLeft, bool openRight)
    {
        room.Block(left, bottom, right, top);
        room.Fill(room.Solid, left + 1, bottom + 1, right - 1, top - 1, false);
        room.Fill(room.Backing, left, bottom, right, top);
        if (openLeft) room.Fill(room.Solid, left, bottom + 1, left, top - 1, false);
        if (openRight) room.Fill(room.Solid, right, bottom + 1, right, top - 1, false);
    }

    /// <summary>Stacks: boxes piled three and four high, in streets, and some of the streets have fallen in.</summary>
    private static Layout H01()
    {
        Layout room = Land("dmid_h01", 3, 1, (0, 22), (3, 22), (4, 8), (60, 8), (61, 7), (130, 7), (131, 6), (180, 6), (190, 10), (199, 11), (200, 26), (203, 26));
        WallAhead(room, 5);
        Iron(room, () =>
        {
            Box(room, 16, 8, 36, 14, true, true);
            Box(room, 20, 15, 40, 21, true, false);
            Box(room, 14, 22, 30, 28, false, true);
            Box(room, 46, 8, 60, 14, false, true);
            Box(room, 74, 7, 92, 13, true, false);
            Box(room, 78, 14, 100, 20, true, true);
            Box(room, 90, 21, 106, 28, false, true);
            Box(room, 97, 7, 113, 13, true, true);
            // One on its end, one dropped across the street, and one that never got put down straight.
            Box(room, 122, 7, 129, 24, false, false);
            Slab(room, 112, 21, 122, 26, 3);
            Box(room, 146, 6, 166, 12, true, true);
            Slab(room, 140, 27, 168, 13, 5);
            Box(room, 172, 6, 186, 13, true, false);
        });
        // Hatches cut in them.
        void Cut(int x, int y, int up = 0) { room.Carve(x, y, x + 1, y + up); }
        Cut(24, 14, 1); Cut(28, 21, 1); Cut(82, 13, 1); Cut(96, 20, 1); Cut(52, 14); Cut(178, 13); Cut(156, 12);
        room.Carve(122, 8, 122, 10).Carve(129, 8, 129, 10).Carve(125, 24, 126, 24);
        Pole(room, 24, 9, 18);
        Pole(room, 29, 16, 25);
        Pole(room, 82, 8, 17);
        Pole(room, 97, 15, 25);
        Pole(room, 53, 9, 18);
        Pole(room, 125, 8, 28);
        Pole(room, 178, 7, 17);
        Pole(room, 157, 7, 15);
        CableCanopy.Rope(room, 43, 9, 25);
        CableCanopy.Rope(room, 68, 8, 23);
        CableCanopy.Rope(room, 110, 14, 26);
        CableCanopy.Rope(room, 134, 7, 26);
        CableCanopy.Rope(room, 194, 11, 22);
        Rail(room, 41, 72, 23);
        // Under the street.
        room.Tunnel(40, 5, 66, 5).Tunnel(40, 5, 40, 7).Tunnel(66, 5, 66, 6).Platform(40, 40, 7).Platform(66, 66, 6);
        Exit(room, "DMID_E06", 4, 8, -1, 0);
        Exit(room, "DMID_H02", 199, 11, 1, 0);
        Drop(room, "DMID_H04", 142, 6);
        Den(room, 105, 7, 0, -1);
        Den(room, 176, 6, 0, -1);
        Spear(room, 26, 23);
        Spear(room, 85, 8);
        Spear(room, 160, 7);
        Gear(room, "TetherSpool", 93, 22);
        Gear(room, "SailSeed", 125, 25);
        room.Fruit((22, 18), (34, 18), (50, 11), (88, 17), (150, 9), (184, 10), (102, 25));
        room.Hearth(70, 7, 2);
        Weathered(room, 2);
        return room;
    }

    /// <summary>The crane: it stands over a pit with something still on the hook. After an east ending it has gone over, and lies across the pit instead.</summary>
    private static Layout H02(bool fallen = false)
    {
        Layout room = Land(fallen ? "dmid_h02east" : "dmid_h02", 2, 2, (0, 58), (3, 58), (4, 41), (22, 40), (50, 39), (100, 39), (118, 43), (131, 44), (132, 60), (135, 60));
        WallAhead(room, 9, 40);
        // The pit, roofed over with plate apart from the slot the chain goes down.
        room.Cave(new[] { (20, 8), (34, 6), (70, 6), (88, 8), (108, 14), (116, 15) }, new[] { (20, 22), (30, 30), (64, 32), (86, 30), (104, 25), (116, 20) });
        room.Way(5, (12, 14), (20, 9));
        Iron(room, () =>
        {
            // What it was lifting out: half of an engine.
            Loop(room, 60, 15, 8, 3, (x, y) => !(x < 56 && y > 12 && y < 18) && !(x > 63 && y < 12));
            room.Block(69, 6, 73, 12).Block(70, 13, 73, 13).Block(40, 6, 46, 9).Block(76, 7, 84, 11).Block(79, 12, 84, 14);
            if (!fallen)
            {
                // Legs, tower, jib and the weights on the back of it.
                room.Block(80, 39, 83, 52).Block(98, 39, 101, 52).Block(78, 52, 103, 54).Block(88, 55, 93, 66);
                Slab(room, 40, 70, 90, 66, 3);
                room.Block(91, 64, 112, 66).Block(106, 58, 111, 63);
            }
            else
            {
                room.Block(80, 39, 83, 46).Block(98, 39, 101, 49);
                Slab(room, 14, 43, 80, 50, 3);
                Slab(room, 84, 47, 108, 58, 4);
                room.Block(106, 44, 112, 55);
            }
        });
        room.Tunnel(60, 31, 60, 38);
        room.Platform(60, 60, 38);
        if (fallen) Pole(room, 60, 24, 45);
        else Pole(room, 60, 24, 65);
        // Stairs down the end of it, for whoever worked there.
        room.Tunnel(110, 21, 110, 41).Platform(110, 110, 41);
        Pole(room, 110, 14, 41);
        room.Tunnel(26, 27, 26, 39).Platform(26, 26, 39);
        Pole(room, 26, 8, 39);
        CableCanopy.Rope(room, 48, 7, 27);
        CableCanopy.Rope(room, 74, 7, 27);
        if (!fallen)
        {
            Pole(room, 90, 40, 51);
            Pole(room, 95, 55, 63);
            room.Tunnel(90, 52, 90, 54).Platform(90, 90, 54);
            CableCanopy.Rope(room, 86, 55, 63);
            CableCanopy.Rope(room, 104, 41, 57);
            Pole(room, 114, 45, 70);
            Pole(room, 34, 40, 58);
            // The jib is braced, and the braces can be climbed.
            room.Platform(94, 98, 59);
        }
        else
        {
            CableCanopy.Rope(room, 90, 40, 45);
            CableCanopy.Rope(room, 96, 53, 60);
            CableCanopy.Rope(room, 114, 45, 58);
            Pole(room, 40, 47, 56);
            room.SmoothSteps();
        }
        // The hut on the back of it is where the cab is reached from.
        room.Block(114, 68, 126, 75);
        room.Carve(119, 68, 121, 71);
        Pole(room, 120, 44, 71);
        Exit(room, "DMID_H05", 120, 71, 0, 1);
        Exit(room, "DMID_H01", 4, 41, -1, 0);
        Exit(room, "DMID_H03", 131, 44, 1, 0);
        Den(room, 12, 15, -1, 0);
        Den(room, 87, 9, 0, -1);
        Spear(room, 43, 10);
        Spear(room, 100, 13);
        Gear(room, "TetherSpool", 81, 15);
        room.Fruit((36, 26), (54, 28), (80, 27), (102, 21), (60, 14));
        room.Hearth(16, 41, 1);
        Weathered(room, 3);
        return room;
    }

    /// <summary>Belt: it ran uphill from the pit to the furnace, and still does if you walk.</summary>
    private static Layout H03()
    {
        Layout room = Land("dmid_h03", 2, 1, (0, 32), (3, 32), (4, 20), (14, 19), (24, 8), (60, 6), (90, 7), (112, 10), (131, 10), (132, 28), (135, 28));
        WallAhead(room, 7);
        Iron(room, () =>
        {
            Slab(room, 12, 19, 66, 31, 2);
            Slab(room, 74, 28, 116, 17, 2);
            // Rollers, where the belt is worn through.
            foreach ((int x, int y) in new[] { (30, 21), (44, 24), (58, 27), (84, 23), (100, 19) }) WestWall.Disc(room, room.Solid, x, y, 1);
            // The hopper between the two, and the frames that hold them.
            room.Block(64, 17, 66, 29).Block(75, 7, 77, 27).Block(110, 10, 112, 17).Block(66, 16, 73, 18).Block(36, 7, 38, 20).Block(94, 8, 96, 19).Block(50, 7, 51, 11);
        });
        room.Fill(room.Solid, 48, 26, 50, 29, false);
        room.Fill(room.Solid, 104, 18, 106, 21, false);
        room.Tunnel(36, 7, 38, 9).Tunnel(94, 8, 96, 10).Tunnel(75, 7, 77, 9).Tunnel(110, 10, 112, 11);
        // What came off it.
        room.Block(70, 7, 72, 8).Block(68, 7, 74, 7).Block(28, 8, 32, 9);
        CableCanopy.Rope(room, 49, 7, 32);
        CableCanopy.Rope(room, 71, 9, 15);
        CableCanopy.Rope(room, 71, 19, 32);
        CableCanopy.Rope(room, 105, 10, 24);
        CableCanopy.Rope(room, 26, 9, 18);
        CableCanopy.Rope(room, 88, 8, 20);
        Exit(room, "DMID_H02", 4, 20, -1, 0);
        // Down past the first frame to the furnace, or out along the ground to the weigh house.
        room.Way(4, (26, 8), (16, 5), (6, 6));
        Exit(room, "DMID_H04", 4, 6, -1, 0);
        Exit(room, "DMID_H08", 131, 10, 1, 0);
        Drop(room, "DMID_H06", 58, 6);
        Den(room, 82, 7, 0, -1);
        Spear(room, 42, 8);
        Gear(room, "SailSeed", 68, 19);
        room.Fruit((34, 16), (56, 22), (80, 20), (92, 17), (107, 14));
        Weathered(room, 2);
        room.Way(2, (110, 7), (100, 4), (88, 5));
        Burrow(room, 110, 7);
        Burrow(room, 89, 5);
        return room;
    }

    /// <summary>Smelter: a furnace two screens tall, gone cold with the last pour still in the ladle.</summary>
    private static Layout H04()
    {
        Layout room = Screens("dmid_h04", 1, 2);
        room.Carve(10, 8, 56, 32).Carve(16, 33, 52, 66).Way(5, (10, 9), (6, 9)).Way(6, (52, 46), (61, 46));
        room.Block(10, 26, 17, 32).Block(16, 33, 21, 40).Block(50, 28, 56, 32).Block(46, 60, 52, 66).Block(16, 58, 20, 66);
        // The furnace, with its mouth open and a way up the inside.
        room.Block(34, 8, 50, 25).Carve(38, 10, 46, 25).Carve(34, 10, 37, 14).Block(36, 26, 38, 37).Block(47, 26, 49, 34).Block(39, 34, 42, 37).Block(44, 33, 49, 36).Block(27, 31, 35, 33);
        Iron(room, () =>
        {
            // The ladle, tipped, on two chains.
            Slab(room, 22, 47, 34, 50, 2);
            room.Block(21, 48, 22, 55).Block(34, 50, 35, 55).Block(24, 64, 40, 65).Block(28, 35, 31, 36);
        });
        Pole(room, 24, 9, 34);
        Pole(room, 43, 10, 41);
        Pole(room, 35, 56, 63);
        Pole(room, 22, 56, 63);
        Pole(room, 45, 37, 57);
        Pole(room, 30, 37, 46);
        Pole(room, 18, 41, 50);
        room.Ledge(20, 22, 27, 23);
        room.Platform(22, 26, 37);
        room.Ledge(39, 53, 46, 54);
        Rail(room, 36, 43, 59);
        Up(room, "DMID_H01", 32, 66, 66);
        Pole(room, 32, 51, 71);
        room.Solid[32, 64] = room.Solid[32, 65] = false;
        Exit(room, "DMID_H03", 63, 46, 1, 0);
        Drop(room, "DMID_B03", 14, 8);
        Den(room, 44, 10, 0, -1);
        Spear(room, 28, 9);
        Gear(room, "TetherSpool", 41, 55);
        room.Fruit((20, 20), (30, 26), (52, 24), (48, 50), (28, 52));
        Weathered(room, 3);
        room.Way(2, (54, 22), (60, 30), (58, 44));
        Pole(room, 59, 28, 44);
        return room;
    }

    internal static void Up(Layout room, string target, int x, int from, int foot) => WestWall.Chute(room, target, x, from, foot);

    /// <summary>The cab: a seat, some levers and the best view in the Middens.</summary>
    private static Layout H05()
    {
        Layout room = Screens("dmid_h05", 1, 1);
        room.OpenBorder = true;
        WestWall.Open(room, 0, 0, 67, 37);
        WallAhead(room, 14, 0);
        Iron(room, () =>
        {
            room.Block(18, 0, 56, 7).Block(12, 8, 58, 9).Block(20, 10, 22, 24).Block(18, 25, 52, 27).Block(50, 17, 52, 24).Block(24, 28, 30, 31);
            Slab(room, 0, 16, 16, 9, 3);
            room.Block(54, 10, 56, 13).Block(46, 17, 49, 18);
        });
        WestWall.Panel(room, 20, 10, 52, 27);
        room.Fill(room.Backing, 34, 14, 44, 21, false);
        room.Carve(20, 10, 22, 14);
        // The seat and the levers.
        room.Block(30, 10, 34, 11).Block(29, 10, 29, 14);
        Pole(room, 38, 10, 14);
        Pole(room, 41, 10, 13);
        Pole(room, 48, 10, 23);
        Pole(room, 16, 10, 30);
        room.Block(0, 14, 1, 34).Block(2, 26, 4, 34);
        Drop(room, "DMID_H02", 26, 10);
        Gear(room, "SailSeed", 46, 19);
        Gear(room, "TetherSpool", 27, 32);
        Spear(room, 43, 10);
        room.Fruit((36, 20), (45, 14));
        room.Hearth(36, 10, 1);
        Weathered(room, 2);
        return room;
    }

    /// <summary>Breakers: a hull with the plates off it, so that only the ribs are left, and a slope of what they took off.</summary>
    private static Layout H06(bool down = false)
    {
        Layout room = Land(down ? "dmid_h06down" : "dmid_h06", 2, 1, (0, 28), (3, 28), (4, 12), (16, 11), (26, 6), (98, 6), (112, 10), (131, 12), (132, 28), (135, 28));
        WallAhead(room, 6);
        Iron(room, () =>
        {
            // Keel, then ribs. No two are left to the same height.
            room.Block(28, 6, 96, 7);
            // Nobody stopped taking it apart while there was plate to take.
            int[] left = { 32, 45, 57, 68, 79, 89 }, height = down ? new[] { 6, 15, 4, 19, 9, 3 } : new[] { 13, 24, 17, 27, 20, 11 };
            for (int i = 0; i < left.Length; i++)
                for (int y = 8; y <= 8 + height[i]; y++)
                {
                    int bend = (int)Math.Round(6 * Math.Sin((y - 8) / 27.0 * Math.PI)) * (i < 3 ? -1 : 1);
                    room.Block(left[i] + bend, y, left[i] + bend + 1, y);
                }
            // Two decks still in it, and some plate along the top.
            if (!down) room.Block(46, 17, 55, 18).Block(66, 12, 74, 13).Block(47, 32, 71, 33).Block(76, 24, 84, 25).Block(36, 13, 41, 14);
            else
            {
                room.Block(66, 14, 74, 15);
                // One rib lies where it was cut, and the rest is stacked by the door.
                Slab(room, 47, 17, 62, 10, 2);
                room.Block(80, 8, 90, 9).Block(82, 10, 91, 11).Block(81, 12, 88, 12);
            }
        });
        // Doors cut through the ribs at the bottom, for getting the plate out.
        foreach (int x in new[] { 30, 43, 55, 68, 79, 89 }) room.Tunnel(x, 8, Math.Min(x + 4, 95), 10);
        room.Block(98, 26, 114, 37).Block(110, 22, 114, 25);
        Up(room, "DMID_H03", 104, 26, 8);
        if (!down)
        {
            CableCanopy.Rope(room, 38, 8, 12);
            CableCanopy.Rope(room, 51, 8, 16);
            CableCanopy.Rope(room, 50, 19, 31);
            CableCanopy.Rope(room, 63, 8, 31);
            CableCanopy.Rope(room, 83, 8, 23);
        }
        CableCanopy.Rope(room, 72, 8, down ? 13 : 12);
        CableCanopy.Rope(room, 94, 8, 23);
        CableCanopy.Rope(room, 20, 9, 24);
        Exit(room, "DMID_H08", 131, 12, 1, 0);
        Drop(room, "DMID_H07", 116, 10);
        Den(room, 97, 6, 0, -1);
        Spear(room, down ? 86 : 50, down ? 13 : 19);
        Spear(room, 70, 8);
        Gear(room, "TetherSpool", down ? 69 : 60, down ? 16 : 34);
        if (down) room.Fruit((67, 11), (73, 11), (54, 10), (108, 20));
        else room.Fruit((52, 28), (70, 20), (80, 20), (49, 12), (108, 20));
        Weathered(room, 2);
        room.Way(2, (24, 5), (14, 5), (6, 8), (5, 11));
        Burrow(room, 24, 5);
        return room;
    }

    /// <summary>Windrows: the last of the heaps, in lines, with the foot of the wall behind them. After an east ending, some of the wall is on top of them.</summary>
    private static Layout H07(bool fallen = false)
    {
        Layout room = Land(fallen ? "dmid_h07east" : "dmid_h07", 2, 1, (0, 26), (3, 26), (4, 10), (14, 10), (26, 22), (31, 22), (38, 13), (46, 12), (56, 19), (62, 19), (68, 12), (80, 10), (94, 25), (99, 25), (108, 14), (122, 12), (131, 12), (132, 32), (135, 32));
        WallAhead(room, fallen ? 4 : 16);
        room.Block(112, 28, 128, 37);
        if (fallen)
        {
            Slab(room, 18, 34, 62, 26, 5);
            Slab(room, 62, 23, 90, 36, 6);
            CableCanopy.Rope(room, 34, 18, 21);
        }
        Up(room, "DMID_H06", 120, 28, 12);
        Drop(room, "DMID_A06", 8, 10);
        Den(room, 74, 11, 0, -1);
        Spear(room, 58, 20);
        Gear(room, "SailSeed", 97, 26);
        Weathered(room, 3);
        room.Way(3, (24, 11), (36, 8), (50, 8)).Way(2, (14, 9), (24, 11)).Way(2, (50, 8), (66, 9), (70, 11)).Way(3, (88, 10), (100, 12)).Way(2, (82, 9), (88, 10)).Way(2, (100, 12), (109, 13));
        room.Fruit((30, 11), (42, 10), (94, 13));
        Burrow(room, 28, 10);
        Burrow(room, 58, 9);
        Burrow(room, 96, 14);
        if (!fallen) Perch(room, 44, 13, 14);
        Perch(room, 76, 11, 10);
        return room;
    }

    /// <summary>Weigh house: whatever went out through here was weighed, and somebody slept in the back.</summary>
    private static Layout H08()
    {
        Layout room = Screens("dmid_h08", 1, 1);
        room.Carve(4, 10, 40, 24).Way(4, (40, 16), (61, 16));
        room.Block(4, 21, 12, 24).Block(30, 22, 40, 24).Block(38, 10, 40, 14);
        Iron(room, () =>
        {
            // The scale, still down on one side.
            Slab(room, 12, 17, 32, 13, 1);
            room.Block(21, 10, 23, 14);
        });
        room.Tunnel(21, 10, 23, 10);
        room.Carve(60, 16, 63, 19);
        Pole(room, 9, 10, 20);
        CableCanopy.Rope(room, 40, 15, 21);
        CableCanopy.Rope(room, 36, 10, 21);
        CableCanopy.Rope(room, 16, 17, 23);
        room.Way(4, (44, 24), (54, 25)).Way(2, (40, 20), (45, 25));
        Up(room, "DMID_H03", 26, 25, 18);
        Exit(room, "DMID_H06", 4, 10, -1, 0);
        Exit(room, "DMID_S06", 63, 16, 1, 0);
        Den(room, 52, 25, 1, 0);
        Spear(room, 27, 10);
        Gear(room, "ClingResin", 48, 25);
        room.Fruit((26, 20), (34, 19), (47, 27), (56, 18));
        room.Hearth(31, 10, 1);
        Weathered(room, 2);
        return room;
    }
}
