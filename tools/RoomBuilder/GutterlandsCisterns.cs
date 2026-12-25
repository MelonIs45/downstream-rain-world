using System;
using static Downstream.RoomBuilder.Middens;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The cisterns: where the drowned houses kept their water, over the east end. Tanks on legs up in the light, and a hall of pillars under them.
///   F01 off the stairwell, F02 the ball, F04 the fallen tower and F07 the lookout along the top. F03 the hall, F05 the water wheel and F06 the siphon underneath. F08 goes down to the marsh.
/// </summary>
internal static partial class Gutterlands
{
    /// <summary>Header tank: a square tank in a yard, on the street side of the wall. It was always the one that leaked.</summary>
    private static Layout F01()
    {
        Layout room = Screens("dgut_f01", 1, 1);
        room.Cave(new[] { (4, 8), (12, 8), (18, 6), (48, 6), (54, 9), (63, 9) }, new[] { (4, 13), (12, 20), (22, 30), (48, 30), (58, 24), (63, 14) });
        Iron(room, () =>
        {
            Box(room, 24, 14, 43, 25, false, false);
            room.Block(26, 6, 27, 13).Block(39, 9, 41, 13).Block(36, 6, 37, 8);
        });
        // Rusted through at one corner, and that is the way in.
        Through(room, 42, 14, 43, 17);
        Through(room, 28, 25, 30, 25);
        room.Block(25, 15, 33, 15).Block(25, 16, 28, 16).Block(36, 20, 42, 20);
        room.Tunnel(26, 7, 27, 7);
        Pole(room, 29, 17, 29);
        CableCanopy.Rope(room, 46, 6, 24);
        CableCanopy.Rope(room, 20, 6, 27);
        CableCanopy.Rope(room, 34, 6, 12);
        room.Carve(52, 24, 54, 33);
        Pole(room, 53, 9, 33);
        Exit(room, "DGUT_B03", 4, 8, -1, 0);
        Exit(room, "DGUT_F02", 53, 33, 0, 1);
        Exit(room, "DGUT_F03", 63, 9, 1, 0);
        Den(room, 32, 6, 0, -1);
        Spear(room, 38, 21);
        Gear(room, "TetherSpool", 27, 17);
        room.Fruit((12, 15), (38, 18), (22, 24), (48, 26), (32, 22));
        Weathered(room, 2);
        room.Way(2, (57, 22), (61, 18), (60, 12));
        return room;
    }

    /// <summary>The ball: a round tank on legs, over the roofs, with one side open to the weather.</summary>
    private static Layout F02()
    {
        Layout room = Land("dgut_f02", 2, 1, (0, 23), (3, 23), (4, 9), (20, 9), (21, 13), (34, 13), (35, 6), (45, 6), (48, 8), (76, 8), (80, 5), (84, 5), (85, 12), (110, 12), (111, 16), (131, 16), (132, 30), (135, 30));
        const int X = 57, Y = 25;
        Iron(room, () =>
        {
            Loop(room, X, Y, 9, 2, (x, y) => !(x > 63 && y > 21 && y < 26));
            // Legs, one of them a good deal more tired than the others.
            CableCanopy.Stay(room, 49, 8, 51, 19, 2);
            CableCanopy.Stay(room, 70, 8, 62, 19, 2);
            room.Block(56, 8, 57, 16);
            // The feed pipe, from next door.
            Slab(room, 67, 21, 88, 21, 2);
            room.Block(88, 12, 89, 21);
        });
        Through(room, 56, 8, 57, 9);
        Through(room, 88, 12, 89, 13);
        Through(room, 48, 9, 51, 10);
        Through(room, 68, 9, 71, 10);
        // A hatch in the top.
        room.Tunnel(53, 32, 53, 35);
        room.Block(50, 23, 55, 24);
        // Chimneys, a water butt and an aerial.
        room.Block(25, 13, 28, 18).Block(98, 12, 102, 20).Block(104, 12, 105, 15).Block(120, 16, 121, 23);
        Through(room, 120, 16, 121, 17);
        Pole(room, 53, 25, 36);
        CableCanopy.Rope(room, 41, 6, 25);
        CableCanopy.Rope(room, 47, 7, 30);
        CableCanopy.Rope(room, 80, 5, 18);
        CableCanopy.Rope(room, 80, 22, 32);
        CableCanopy.Rope(room, 95, 13, 28);
        CableCanopy.Rope(room, 116, 17, 30);
        Rail(room, 95, 116, 27);
        room.Way(5, (30, 5), (14, 5)).Way(4, (90, 6), (108, 6));
        room.Tunnel(32, 6, 36, 8).Tunnel(83, 6, 90, 7).Way(2, (108, 6), (116, 9), (118, 10));
        Drop(room, "DGUT_F01", 13, 5);
        Exit(room, "DGUT_F04", 131, 16, 1, 0);
        Den(room, 100, 6, 0, -1);
        Spear(room, 100, 21);
        Gear(room, "SailSeed", 27, 19);
        room.Fruit((59, 29), (24, 7), (98, 8), (104, 8), (76, 17));
        Weathered(room, 2);
        Burrow(room, 17, 5);
        Burrow(room, 118, 10);
        return room;
    }

    /// <summary>The hall: forty pillars once, holding up a roof over still water. Some of them have had enough.</summary>
    private static Layout F03()
    {
        Layout room = Dark("dgut_f03", 2, 1);
        room.Cave(new[] { (4, 11), (13, 11), (17, 5), (112, 5), (116, 12), (131, 12) }, new[] { (4, 17), (10, 26), (20, 30), (118, 30), (126, 24), (131, 18) });
        room.WaterLevel = 9;
        // Each pair of pillars holds up an arch, so the roof hangs lowest over the pillars.
        void Pillar(int x, int half, int bottom, int spread)
        {
            room.Block(x - half, bottom, x + half, 30);
            for (int i = 1; i <= spread; i++) room.Block(x - half - i, 24 + i, x + half + i, 30);
        }
        Pillar(26, 1, 5, 5);
        Pillar(41, 2, 19, 5);
        Pillar(57, 1, 5, 6);
        Pillar(74, 2, 22, 4);
        Pillar(88, 1, 5, 5);
        Pillar(103, 1, 5, 4);
        // What is left of the two that fell, and what they fell on.
        room.Block(39, 5, 43, 11).Block(40, 12, 42, 13);
        Slab(room, 62, 10, 80, 16, 4);
        room.Block(72, 5, 77, 11);
        // The keeper's way along the back, from ledge to ledge.
        room.Block(27, 15, 32, 16).Block(48, 17, 56, 18).Block(89, 18, 98, 19).Block(104, 13, 109, 14).Block(82, 13, 87, 13);
        CableCanopy.Rope(room, 21, 5, 24);
        CableCanopy.Rope(room, 34, 5, 25);
        CableCanopy.Rope(room, 50, 5, 14);
        CableCanopy.Rope(room, 65, 14, 25);
        CableCanopy.Rope(room, 82, 14, 25);
        CableCanopy.Rope(room, 95, 5, 15);
        CableCanopy.Rope(room, 111, 5, 24);
        Rail(room, 28, 38, 21);
        Rail(room, 58, 71, 23);
        // Doors through the pillars, at whatever height somebody needed one.
        foreach ((int x, int y) in new[] { (25, 12), (25, 20), (56, 12), (56, 6), (87, 15), (102, 16), (102, 6) }) Through(room, x, y, x + 2, y + 1);
        Exit(room, "DGUT_F01", 4, 11, -1, 0);
        Exit(room, "DGUT_F05", 131, 12, 1, 0);
        Drop(room, "DGUT_F06", 84, 5);
        Den(room, 36, 5, 0, -1);
        Den(room, 98, 5, 0, -1);
        Spear(room, 52, 19);
        Gear(room, "TetherSpool", 93, 20);
        room.Fruit((14, 20), (32, 25), (48, 25), (66, 26), (80, 26), (96, 26), (120, 22));
        Weathered(room, 2);
        return room;
    }

    /// <summary>The fallen tower: it came down across the gap between two roofs, and made a bridge. Through it or over it.</summary>
    private static Layout F04()
    {
        Layout room = Land("dgut_f04", 2, 1, (0, 29), (3, 29), (4, 15), (26, 15), (28, 11), (38, 8), (46, 6), (78, 5), (90, 7), (98, 13), (100, 19), (131, 19), (132, 32), (135, 32));
        Iron(room, () =>
        {
            // The tank, lying on its side, with one end stove in.
            Slab(room, 26, 25, 84, 21, 9);
            // Its legs, still bolted on.
            CableCanopy.Stay(room, 88, 5, 80, 14, 2);
            Slab(room, 84, 17, 102, 23, 2);
            Slab(room, 84, 22, 98, 29, 2);
        });
        for (int x = 29; x <= 84; x++)
        {
            int top = (int)Math.Round(25 - 4 * (x - 26) / 58.0);
            // Baffles inside it, holed in different places.
            bool baffle = x is 44 or 45 or 63 or 64;
            room.Fill(room.Backing, x, top - 8, x, top);
            if (!baffle) room.Fill(room.Solid, x, top - 6, x, top - 2, false);
            else room.Fill(room.Solid, x, x < 50 ? top - 3 : top - 6, x, x < 50 ? top - 2 : top - 5, false);
        }
        room.Fill(room.Solid, 26, 17, 28, 20, false);
        room.Fill(room.Solid, 51, 21, 54, 24, false);
        room.Fill(room.Solid, 74, 13, 76, 15, false);
        room.Block(36, 18, 40, 18);
        CableCanopy.Rope(room, 52, 15, 31);
        Pole(room, 75, 6, 19);
        CableCanopy.Rope(room, 41, 7, 14);
        CableCanopy.Rope(room, 22, 15, 29);
        CableCanopy.Rope(room, 88, 7, 14);
        CableCanopy.Rope(room, 96, 13, 19);
        // The roofs it lies between, and a stack it missed.
        room.Block(10, 15, 13, 22).Block(114, 19, 118, 27).Block(119, 19, 122, 21).Block(50, 6, 57, 8);
        Exit(room, "DGUT_F02", 4, 15, -1, 0);
        Exit(room, "DGUT_F07", 131, 19, 1, 0);
        Drop(room, "DGUT_F05", 80, 5);
        Den(room, 62, 6, 0, -1);
        Spear(room, 60, 17);
        Gear(room, "SailSeed", 116, 28);
        Gear(room, "TetherSpool", 34, 17);
        Weathered(room, 2);
        room.Way(4, (108, 11), (120, 11)).Way(2, (96, 11), (108, 11)).Way(2, (120, 11), (127, 14), (126, 18));
        room.Fruit((38, 21), (58, 18), (111, 13), (117, 13), (46, 12), (66, 11));
        Burrow(room, 111, 14);
        return room;
    }

    /// <summary>The wheel: what the cisterns turned on their way out. It doesn't go round any more, whoever stands on it.</summary>
    private static Layout F05()
    {
        Layout room = Screens("dgut_f05", 1, 2);
        room.Chimney(new[] { (5, 24), (9, 18), (16, 14), (28, 14), (36, 20), (44, 24), (52, 14), (68, 14) }, new[] { (5, 44), (9, 50), (16, 55), (28, 54), (36, 48), (44, 44), (52, 54), (68, 50) });
        room.Way(5, (6, 9), (22, 9)).Carve(6, 52, 24, 58);
        const int X = 34, Y = 20;
        Iron(room, () =>
        {
            Loop(room, X, Y, 13, 2, (x, y) => !(x < 26 && y < 14) && !(x > 40 && y > 27) && !(x > 44 && y < 20 && y > 16));
            WestWall.Disc(room, room.Solid, X, Y, 2);
            // Spokes.
            room.Block(X, 23, X, 30).Block(X, 11, X, 17).Block(37, Y, 45, Y);
            // Paddles.
            foreach ((int x, int y) in new[] { (20, 21), (34, 35), (48, 24), (40, 5) }) room.Block(x - 1, y, x + 1, y);
        });
        // The race that fed it.
        Slab(room, 14, 52, 32, 49, 2);
        room.Block(38, 47, 47, 48).Block(24, 43, 28, 44).Block(40, 39, 48, 40).Block(44, 58, 54, 60).Block(50, 33, 54, 34);
        // Where the wall was cut back for the wheel, and the cut left rough.
        room.Block(21, 34, 25, 39).Block(24, 30, 25, 33).Block(41, 33, 49, 34);
        Pole(room, 58, 33, 42);
        Pole(room, 34, 36, 64);
        Pole(room, 16, 9, 31);
        Pole(room, 51, 9, 32);
        Pole(room, 29, 8, 16);
        Pole(room, 40, 21, 28);
        Pole(room, 47, 49, 66);
        room.Carve(20, 66, 22, 71);
        Pole(room, 21, 53, 71);
        room.Block(34, 34, 34, 35);
        Exit(room, "DGUT_F03", 4, 9, -1, 0);
        Exit(room, "DGUT_F04", 21, 71, 0, 1);
        Den(room, 40, 6, 0, -1);
        Spear(room, 41, 49);
        Gear(room, "TetherSpool", 48, 61);
        room.Fruit((10, 12), (40, 26), (28, 40), (30, 62), (12, 57), (44, 55));
        room.Falls.Add((33, 47));
        Weathered(room, 3);
        room.Way(2, (55, 20), (59, 30), (58, 44), (54, 54)).Way(2, (15, 28), (10, 36), (11, 46), (12, 52));
        return room;
    }

    /// <summary>Siphon: the only way for the water was over the hump, and it managed. Two dives, with a breath between them.</summary>
    private static Layout F06()
    {
        Layout room = Dark("dgut_f06", 1, 1);
        room.Way(5, (6, 18), (12, 18), (17, 6), (25, 6), (31, 19), (38, 19), (43, 7), (50, 7), (55, 18), (56, 26)).Way(5, (44, 27), (56, 27)).Carve(43, 27, 45, 33);
        room.WaterLevel = 14;
        Pole(room, 44, 27, 33);
        Pole(room, 55, 18, 30);
        Exit(room, "DGUT_F03", 44, 33, 0, 1);
        Exit(room, "DGUT_F08", 4, 18, -1, 0);
        Den(room, 47, 7, 0, -1);
        Spear(room, 34, 19);
        room.Fruit((9, 21), (34, 22), (50, 30), (21, 9), (47, 10));
        Weathered(room, 3);
        // Over the top, for those who would rather stay dry.
        room.Way(2, (11, 22), (18, 28), (30, 28), (42, 28)).Way(3, (23, 28), (27, 28)).Way(2, (32, 23), (30, 28));
        return room;
    }

    /// <summary>Lookout: the last tank in the row, cut open on the side that faces the wall. Somebody liked to sit here.</summary>
    private static Layout F07()
    {
        Layout room = Land("dgut_f07", 1, 1, (0, 23), (3, 23), (4, 9), (16, 9), (18, 13), (30, 13), (31, 10), (50, 10), (63, 10), (64, 14), (67, 14));
        CableCanopy.FarWall(room, false, 14);
        Iron(room, () =>
        {
            room.Block(32, 10, 33, 13).Block(53, 10, 54, 13).Block(31, 14, 55, 15).Block(31, 16, 32, 29).Block(31, 28, 50, 29).Block(53, 16, 55, 18).Block(33, 22, 38, 23);
        });
        room.Fill(room.Solid, 31, 17, 32, 19, false);
        room.Fill(room.Backing, 31, 14, 50, 29);
        // The top came off, and is over there.
        Loop(room, 23, 13, 5, 1, (x, y) => y > 12);
        Through(room, 27, 13, 28, 14);
        CableCanopy.Rope(room, 30, 13, 26);
        CableCanopy.Rope(room, 47, 16, 26);
        CableCanopy.Rope(room, 58, 10, 25);
        CableCanopy.Rope(room, 43, 10, 13);
        room.Tunnel(43, 14, 43, 15).Platform(43, 43, 15);
        Through(room, 32, 10, 33, 11);
        Through(room, 53, 10, 54, 11);
        Exit(room, "DGUT_F04", 4, 9, -1, 0);
        Spear(room, 36, 24);
        Gear(room, "SailSeed", 51, 16);
        Gear(room, "ClingResin", 34, 16);
        room.Fruit((44, 26), (41, 26), (36, 20));
        Weathered(room, 2);
        return room;
    }

    /// <summary>Penstock: steep pipe, stepped inside so it could be mended. It lets out over the marsh.</summary>
    private static Layout F08()
    {
        Layout room = Screens("dgut_f08", 1, 1);
        room.Way(6, (61, 25), (50, 25), (38, 16), (24, 8), (12, 6)).Way(5, (22, 24), (32, 26)).Way(4, (46, 9), (54, 8));
        room.Block(42, 19, 44, 21).Block(29, 11, 30, 13).Block(17, 6, 18, 7);
        Pole(room, 47, 23, 30);
        Pole(room, 34, 13, 21);
        Pole(room, 14, 6, 11);
        Pole(room, 37, 12, 16);
        Exit(room, "DGUT_F06", 63, 25, 1, 0);
        Drop(room, "DGUT_G01", 10, 6);
        Den(room, 55, 8, 1, 0);
        Spear(room, 24, 24);
        Gear(room, "TetherSpool", 50, 8);
        room.Fruit((56, 29), (30, 29), (24, 12), (52, 11), (40, 21));
        Weathered(room, 3);
        room.Way(2, (45, 28), (38, 30), (32, 28)).Way(2, (21, 25), (14, 20), (13, 11)).Way(2, (36, 15), (40, 10), (46, 9));
        return room;
    }
}
