using System;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The buried street: people lived here before the rubbish came, and it came over the roofs. Dark, dry in most places, and nobody's.
///   F01 stairwell down from the burrows, F02 the street, F04 arcade, F07 clock tower and up to the old line. F08 lightwell, F03 cellars and F05 baths go under it all. F06 attic goes over.
/// </summary>
internal static partial class Middens
{
    internal static Layout Dark(string name, int across, int up)
    {
        Layout room = Screens(name, across, up);
        room.Underground = true;
        return room;
    }

    /// <summary>Stairwell: five floors of somebody's stairs. Two of the flights are still there.</summary>
    private static Layout F01()
    {
        Layout room = Dark("dmid_f01", 1, 2);
        room.Carve(18, 7, 50, 68);
        // Floors, each with its own gap.
        room.Block(18, 17, 36, 18).Block(28, 28, 50, 29).Block(28, 30, 35, 31).Block(18, 37, 27, 39).Block(35, 38, 50, 39).Block(18, 48, 40, 49).Block(30, 58, 50, 59);
        // Flights: one whole, one with its foot gone, and rubbish down the bottom two.
        for (int i = 0; i < 9; i++) room.Block(40 - i, 19 + i, 42 - i, 19 + i);
        for (int i = 3; i < 9; i++) room.Block(24 + i, 50 + i, 26 + i, 50 + i);
        for (int i = 0; i < 8; i++) room.Block(18, 7 + i, 30 - i * 3 / 2, 7 + i);
        // The rooms off the landings.
        room.Way(5, (50, 60), (61, 60)).Carve(7, 40, 17, 45).Carve(17, 40, 17, 43).Carve(6, 19, 17, 25).Carve(51, 30, 60, 36).Way(5, (50, 7), (61, 7));
        room.Block(12, 40, 14, 41).Block(53, 30, 60, 31).Block(6, 19, 8, 19);
        Pole(room, 46, 8, 27);
        Pole(room, 31, 30, 47);
        Pole(room, 44, 40, 57);
        Pole(room, 22, 50, 64);
        Pole(room, 22, 19, 34);
        Pole(room, 25, 40, 44);
        Rail(room, 28, 34, 35);
        Pole(room, 37, 8, 19);
        Pole(room, 54, 32, 42);
        Exit(room, "DMID_A03", 63, 60, 1, 0);
        Exit(room, "DMID_F02", 63, 7, 1, 0);
        Drop(room, "DMID_F08", 36, 7);
        Den(room, 6, 20, -1, 0);
        Spear(room, 10, 41);
        Gear(room, "TetherSpool", 58, 32);
        room.Fruit((24, 24), (34, 33), (12, 44), (56, 34), (40, 45));
        Weathered(room, 2);
        room.Way(2, (8, 26), (12, 34), (10, 39)).Way(2, (54, 37), (58, 46), (54, 59));
        Pole(room, 57, 36, 56);
        Pole(room, 11, 26, 41);
        return room;
    }

    /// <summary>A house: ground floor, upstairs, and a flat roof that is holding up the rubbish.</summary>
    private static void House(Layout room, int left, int right, int ground, int upstairs, int roof, bool backDoor)
    {
        room.Block(left, ground, right, roof);
        room.Carve(left + 2, ground, right - 2, upstairs - 2).Carve(left + 2, upstairs, right - 2, roof - 2);
        room.Carve(left, ground, left + 1, ground + 3);
        if (backDoor) room.Carve(right - 1, ground, right, ground + 3);
    }

    /// <summary>The street: three houses, some lamp posts, and a sky made of rubbish.</summary>
    private static Layout F02()
    {
        Layout room = Dark("dmid_f02", 3, 1);
        room.Cave(new[] { (4, 8), (199, 8) }, new[] { (4, 17), (16, 25), (24, 29), (40, 31), (58, 29), (66, 22), (74, 24), (86, 33), (112, 32), (122, 24), (132, 27), (140, 31), (170, 30), (182, 21), (199, 15) });
        House(room, 28, 54, 8, 17, 25, true);
        House(room, 84, 116, 8, 19, 28, false);
        House(room, 146, 174, 8, 16, 26, true);
        // Windows, with sills to climb by, and stairs or what is left of them.
        room.Carve(28, 18, 29, 21).Carve(53, 19, 54, 22).Carve(84, 21, 85, 24).Carve(115, 21, 116, 25).Carve(146, 18, 147, 21).Carve(173, 18, 174, 22);
        room.Block(26, 16, 27, 17).Block(55, 17, 57, 18).Block(117, 19, 119, 20).Block(82, 19, 83, 20).Block(144, 16, 145, 17).Block(175, 15, 178, 16);
        room.Carve(44, 15, 46, 16).Carve(92, 17, 94, 18).Carve(166, 14, 168, 15).Carve(34, 24, 36, 25).Carve(106, 27, 108, 28).Carve(152, 25, 154, 26);
        Pole(room, 45, 8, 21);
        Pole(room, 93, 8, 23);
        Pole(room, 167, 8, 20);
        Pole(room, 35, 17, 28);
        Pole(room, 107, 19, 31);
        Pole(room, 153, 16, 29);
        // What is inside them: a counter, a wall down, a bed.
        room.Block(35, 8, 39, 8).Block(36, 9, 38, 9).Block(98, 19, 99, 22).Block(104, 8, 105, 8).Block(158, 8, 162, 9).Block(48, 17, 51, 18);
        // Lamp posts, awnings, and a cart nobody came back for.
        foreach (int x in new[] { 22, 62, 78, 122, 134, 184 }) CableCanopy.Rope(room, x, 8, 19);
        room.Platform(60, 64, 17).Platform(76, 80, 16);
        room.Block(136, 8, 142, 10).Block(8, 8, 13, 8).Block(9, 9, 12, 9).Block(188, 8, 192, 10).Block(189, 11, 190, 11).Block(68, 8, 71, 9);
        Rail(room, 58, 82, 20);
        Exit(room, "DMID_F01", 4, 8, -1, 0);
        Exit(room, "DMID_F04", 199, 8, 1, 0);
        Drop(room, "DMID_F03", 124, 8);
        room.Block(94, 32, 104, 37);
        Up(room, "DMID_F06", 100, 32, 29);
        Den(room, 90, 8, 0, -1);
        Spear(room, 50, 8);
        Spear(room, 148, 17);
        Gear(room, "TetherSpool", 110, 20);
        room.Fruit((40, 22), (100, 15), (112, 25), (158, 22), (136, 24), (70, 18), (50, 12));
        room.Hearth(131, 8, 2);
        Weathered(room, 2);
        return room;
    }

    /// <summary>Cellars: arches, each knocked through into the next. The low ones hold water.</summary>
    private static Layout F03()
    {
        Layout room = Dark("dmid_f03", 2, 1);
        void Vault(int left, int right, int floor, int top)
        {
            for (int x = left; x <= right; x++)
            {
                double across = (x - left) / (double)(right - left) * 2 - 1;
                room.Carve(x, floor, x, floor + 4 + (int)Math.Round((top - floor - 4) * Math.Sqrt(1 - across * across)));
            }
        }
        Vault(4, 24, 13, 25);
        Vault(29, 47, 5, 19);
        Vault(44, 72, 22, 33);
        Vault(52, 78, 6, 17);
        Vault(83, 98, 10, 27);
        Vault(102, 131, 6, 19);
        room.WaterLevel = 8;
        // The holes between them.
        room.Way(4, (22, 13), (32, 9)).Way(4, (45, 7), (54, 8)).Way(4, (76, 9), (85, 11)).Way(4, (96, 11), (104, 9)).Way(3, (24, 16), (44, 23)).Way(3, (70, 23), (84, 20)).Carve(126, 11, 131, 14);
        room.Block(59, 6, 64, 10).Block(110, 6, 113, 11).Block(118, 6, 120, 9).Block(36, 5, 39, 9).Block(88, 10, 90, 13).Block(128, 6, 131, 10);
        // Wine racks.
        room.Block(56, 22, 57, 26).Block(62, 22, 63, 24).Platform(58, 61, 26);
        room.Block(84, 15, 86, 16);
        Pole(room, 68, 7, 13);
        Pole(room, 94, 11, 24);
        Pole(room, 41, 6, 16);
        Pole(room, 123, 7, 16);
        Pole(room, 49, 22, 28);
        Pole(room, 106, 7, 15);
        room.Block(50, 34, 58, 37);
        Up(room, "DMID_F02", 66, 31, 23);
        Exit(room, "DMID_F08", 4, 13, -1, 0);
        Exit(room, "DMID_F05", 131, 11, 1, 0);
        Den(room, 74, 6, 0, -1);
        Den(room, 16, 13, 0, -1);
        Spear(room, 60, 27);
        Gear(room, "ClingResin", 90, 14);
        room.Fruit((10, 20), (52, 30), (38, 15), (62, 14), (112, 16), (88, 24));
        Weathered(room, 2);
        room.Tunnel(60, 17, 60, 21).Platform(60, 60, 21);
        Pole(room, 60, 11, 24);
        return room;
    }

    /// <summary>Arcade: a glass roof with the rubbish on top of it, two floors of shops, and a lamp that took a piece of the gallery with it.</summary>
    private static Layout F04()
    {
        Layout room = Dark("dmid_f04", 2, 1);
        for (int x = 8; x <= 127; x++)
        {
            double across = (x - 8) / 119.0 * 2 - 1;
            room.Carve(x, 7, x, 20 + (int)Math.Round(14 * Math.Pow(1 - across * across, 0.6)));
        }
        room.Way(5, (6, 8), (12, 7)).Way(5, (124, 7), (129, 7)).Carve(4, 18, 10, 22);
        // Shops under the gallery, and what is left of the gallery. The two sides are not alike.
        room.Block(4, 15, 34, 17).Block(44, 16, 56, 17).Block(90, 15, 131, 17).Block(76, 18, 80, 18);
        room.Block(22, 7, 23, 9).Block(22, 13, 23, 14).Block(33, 11, 34, 14).Block(54, 12, 56, 15).Block(90, 13, 91, 14).Block(104, 7, 105, 8).Block(104, 13, 105, 14).Block(118, 11, 119, 14);
        room.Block(26, 7, 30, 8).Block(108, 7, 112, 9).Block(94, 7, 95, 7);
        // The way up from each shop.
        room.Carve(16, 15, 18, 17).Carve(114, 15, 115, 17).Carve(98, 15, 99, 17);
        // The lamp.
        Loop(room, 67, 11, 6, 2, (x, y) => !(y > 14 && x > 65) && !(x < 64 && y < 11));
        room.Block(66, 7, 68, 8);
        Pole(room, 67, 24, 35);
        Pole(room, 17, 8, 21);
        Pole(room, 115, 8, 22);
        Pole(room, 46, 8, 15);
        Pole(room, 50, 18, 29);
        Pole(room, 84, 8, 27);
        Pole(room, 38, 8, 24);
        Rail(room, 50, 84, 24);
        // Signs, hung out over the walk.
        room.Block(97, 22, 103, 23).Block(28, 24, 32, 25).Block(74, 19, 82, 19);
        CableCanopy.Rope(room, 100, 24, 31);
        Pole(room, 75, 20, 35);
        Pole(room, 81, 20, 34);
        CableCanopy.Rope(room, 30, 26, 30);
        CableCanopy.Rope(room, 106, 18, 28);
        Exit(room, "DMID_F02", 4, 8, -1, 0);
        Exit(room, "DMID_F07", 131, 7, 1, 0);
        Exit(room, "DMID_F06", 4, 18, -1, 0);
        Drop(room, "DMID_F05", 60, 7);
        Den(room, 121, 7, 0, -1);
        Den(room, 126, 18, 1, 0);
        room.Place("DownstreamWornPainting3", 53, 21);
        Spear(room, 101, 18);
        Gear(room, "TetherSpool", 78, 20);
        room.Fruit((24, 11), (40, 28), (62, 30), (92, 26), (112, 13), (72, 28));
        room.Hearth(88, 7, 2);
        Weathered(room, 3);
        return room;
    }

    /// <summary>Baths: hot once, and full. The pool has found its own level since.</summary>
    private static Layout F05()
    {
        Layout room = Dark("dmid_f05", 2, 1);
        room.Cave(new[] { (4, 16), (22, 16), (23, 12), (34, 12), (35, 7), (62, 4), (88, 4), (104, 8), (105, 13), (116, 13), (117, 17), (131, 17) }, new[] { (4, 21), (14, 26), (24, 26), (25, 33), (60, 33), (61, 28), (72, 28), (73, 30), (106, 31), (107, 27), (131, 22) });
        room.WaterLevel = 11;
        // Columns, some standing, one across the pool.
        room.Block(40, 22, 42, 33).Block(41, 7, 42, 13).Block(54, 5, 56, 25).Block(84, 4, 86, 8).Block(84, 25, 86, 34).Block(98, 7, 100, 20);
        Slab(room, 66, 15, 82, 11, 3);
        // The high boards, and the walk to them.
        room.Ledge(44, 25, 53, 26).Block(24, 22, 33, 23).Block(57, 19, 62, 20).Block(101, 19, 108, 20).Block(87, 25, 92, 26);
        Pole(room, 32, 13, 28);
        Pole(room, 48, 8, 24);
        Pole(room, 59, 6, 25);
        Pole(room, 94, 6, 30);
        Pole(room, 104, 21, 30);
        Pole(room, 78, 14, 24);
        Rail(room, 78, 94, 22);
        Pole(room, 112, 14, 23);
        // Pipes under the floor.
        room.Way(3, (12, 7), (28, 6)).Way(2, (28, 6), (36, 8)).Tunnel(12, 10, 12, 15).Platform(12, 12, 15);
        Pole(room, 12, 7, 17);
        room.Way(3, (108, 6), (122, 7)).Way(2, (102, 8), (108, 6));
        room.Tunnel(122, 9, 122, 16).Platform(122, 122, 16);
        Pole(room, 122, 7, 18);
        room.Block(94, 31, 104, 33);
        Up(room, "DMID_F04", 98, 31, 21);
        Exit(room, "DMID_F03", 4, 16, -1, 0);
        Exit(room, "DMID_G07", 131, 17, 1, 0);
        Den(room, 74, 4, 0, -1);
        Den(room, 18, 16, 0, -1);
        Spear(room, 50, 27);
        Gear(room, "TetherSpool", 118, 8);
        room.Fruit((28, 18), (50, 29), (66, 24), (90, 30), (110, 22), (20, 22));
        Weathered(room, 3);
        return room;
    }

    /// <summary>Attic: two roofs back to back, full of the things people keep in them.</summary>
    private static Layout F06()
    {
        Layout room = Dark("dmid_f06", 1, 1);
        room.Cave(new[] { (6, 12), (33, 12), (34, 16), (61, 16) }, new[] { (6, 15), (20, 31), (33, 19), (34, 20), (46, 33), (61, 20) });
        room.Carve(62, 16, 63, 19);
        // Rafters.
        Rail(room, 12, 28, 21);
        Rail(room, 39, 53, 25);
        room.Block(10, 12, 13, 13).Block(17, 12, 19, 16).Block(24, 12, 26, 14).Block(47, 16, 51, 21).Block(43, 16, 45, 17).Block(34, 16, 35, 17);
        Pole(room, 21, 13, 28);
        Pole(room, 42, 17, 27);
        Pole(room, 53, 17, 25);
        room.Way(3, (18, 6), (30, 7)).Way(2, (12, 10), (18, 6)).Way(2, (30, 7), (38, 10), (46, 9)).Tunnel(46, 11, 46, 15).Platform(46, 46, 15);
        Pole(room, 46, 9, 17);
        Exit(room, "DMID_F04", 63, 16, 1, 0);
        Drop(room, "DMID_F02", 29, 12);
        Den(room, 17, 6, -1, 0);
        Spear(room, 18, 17);
        Gear(room, "TetherSpool", 49, 22);
        room.Fruit((15, 22), (24, 24), (48, 28), (57, 18), (22, 8));
        Weathered(room, 2);
        return room;
    }

    /// <summary>A wheel with teeth.</summary>
    private static void Gearwheel(Layout room, int x, int y, int radius)
    {
        WestWall.Disc(room, room.Solid, x, y, radius);
        int teeth = Math.Max(6, radius * 2);
        for (int i = 0; i < teeth; i++)
        {
            double angle = 2 * Math.PI * i / teeth;
            int tx = x + (int)Math.Round((radius + 1) * Math.Cos(angle)), ty = y + (int)Math.Round((radius + 1) * Math.Sin(angle));
            if (tx > 0 && ty > 0 && tx < room.Width - 1 && ty < room.Height - 1) room.Solid[tx, ty] = true;
        }
        if (radius >= 5) WestWall.Disc(room, room.Solid, x, y, 1, false);
    }

    /// <summary>Clock tower: three screens of it, full of the works. The hands are still where they stopped.</summary>
    private static Layout F07()
    {
        Layout room = Dark("dmid_f07", 1, 3);
        room.Carve(14, 8, 54, 34).Carve(18, 35, 50, 76).Carve(10, 77, 58, 107);
        room.Way(5, (54, 9), (61, 9)).Way(5, (15, 58), (6, 58)).Way(5, (54, 26), (60, 26));
        Iron(room, () =>
        {
            Gearwheel(room, 26, 18, 6);
            Gearwheel(room, 42, 26, 8);
            Gearwheel(room, 24, 46, 5);
            Gearwheel(room, 41, 53, 7);
            Gearwheel(room, 25, 69, 7);
            Gearwheel(room, 44, 72, 4);
            // The face, from behind, with its hands.
            Loop(room, 34, 92, 15, 2, (x, y) => !(y < 82 && x > 26 && x < 38) && !(x > 44 && y > 88 && y < 95) && !(x < 22 && y > 95 && y < 101));
            Slab(room, 34, 92, 44, 97, 2);
            room.Block(33, 92, 34, 101);
        });
        // The pendulum hangs down the middle of it all.
        Pole(room, 34, 8, 90);
        Iron(room, () => WestWall.Disc(room, room.Solid, 34, 41, 2));
        room.Block(18, 35, 20, 38).Block(22, 33, 33, 34).Block(35, 73, 39, 75).Block(47, 38, 50, 40).Block(18, 75, 22, 76).Block(46, 77, 58, 78).Block(10, 77, 20, 78);
        room.Block(48, 8, 50, 10).Block(14, 24, 17, 25);
        Pole(room, 21, 8, 41);
        Pole(room, 16, 26, 34);
        Pole(room, 48, 41, 66);
        Pole(room, 45, 35, 43);
        Pole(room, 20, 53, 74);
        Pole(room, 30, 77, 82);
        Pole(room, 54, 9, 32);
        Pole(room, 54, 79, 104);
        Pole(room, 14, 79, 100);
        Rail(room, 47, 55, 90);
        Rail(room, 13, 21, 98);
        Exit(room, "DMID_F04", 4, 58, -1, 0);
        Exit(room, "DMID_G01", 63, 9, 1, 0);
        Up(room, "DMID_C01", 48, 108, 98);
        Den(room, 60, 26, 1, 0);
        Den(room, 12, 58, 0, -1);
        Spear(room, 42, 35);
        Spear(room, 18, 79);
        Gear(room, "ClingResin", 56, 79);
        Gear(room, "TetherSpool", 27, 8);
        room.Fruit((24, 30), (44, 14), (30, 58), (44, 64), (50, 104), (18, 104), (34, 104));
        Weathered(room, 2);
        return room;
    }

    /// <summary>Lightwell: the yard in the middle of a block of flats. There is no light in it now, but the washing is still out.</summary>
    private static Layout F08()
    {
        Layout room = Dark("dmid_f08", 1, 2);
        room.Carve(20, 6, 46, 67);
        // Flats, some with the wall gone.
        room.Carve(4, 12, 19, 18).Carve(9, 24, 17, 31).Carve(18, 25, 19, 28).Carve(47, 19, 60, 25).Carve(49, 31, 60, 36).Carve(47, 32, 48, 35).Carve(6, 41, 19, 47).Carve(47, 45, 56, 52).Carve(10, 54, 19, 60);
        room.Way(5, (47, 7), (61, 7));
        // Balconies.
        room.Block(20, 10, 24, 11).Ledge(41, 17, 46, 18).Block(20, 22, 27, 23).Block(37, 29, 46, 30).Block(20, 32, 34, 34).Block(20, 39, 21, 40).Block(38, 43, 46, 44).Block(20, 52, 25, 53);
        room.Block(36, 37, 46, 38);
        // What the people had.
        room.Block(8, 12, 10, 14).Block(54, 19, 57, 21).Block(12, 24, 14, 25).Block(56, 31, 60, 33).Block(6, 41, 8, 43).Block(52, 45, 53, 45);
        // Washing lines.
        Rail(room, 20, 46, 14);
        Rail(room, 28, 46, 25);
        Rail(room, 22, 46, 48);
        Rail(room, 20, 46, 58);
        Pole(room, 30, 6, 22);
        Pole(room, 43, 19, 28);
        Pole(room, 24, 24, 31);
        Pole(room, 35, 26, 47);
        Pole(room, 41, 45, 57);
        Pole(room, 29, 49, 63);
        Pole(room, 34, 6, 13);
        Up(room, "DMID_F01", 29, 66, 49);
        Exit(room, "DMID_F03", 63, 7, 1, 0);
        Exit(room, "DMID_S04", 4, 12, -1, 0);
        Den(room, 50, 45, 0, -1);
        Den(room, 12, 54, 0, -1);
        Spear(room, 15, 41);
        Gear(room, "TetherSpool", 55, 22);
        room.Fruit((14, 16), (56, 23), (13, 29), (53, 34), (14, 45), (26, 30), (42, 40));
        room.Painting(15, 41, 4);
        Weathered(room, 2);
        room.Way(2, (7, 19), (7, 30), (9, 40)).Way(2, (58, 26), (62, 34), (57, 44));
        Pole(room, 7, 15, 42);
        Pole(room, 60, 27, 43);
        Pole(room, 24, 54, 59);
        return room;
    }
}
