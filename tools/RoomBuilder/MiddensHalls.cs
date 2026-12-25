using System;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The halls: where the old line ran to, under everything. Built for engines, and tall enough for Miros birds, which come in through the tunnels at either end.
///   G01 vault and G02 roundhouse are theirs. G05 shaft, G03 sidings, G04 signal box, G06 bone hall and G07 flooded cutting are the ways round them.
/// </summary>
internal static partial class Middens
{
    /// <summary>A round vault: high in the middle and lower at the sides.</summary>
    private static int Arch(int x, int left, int right, int spring, int crown)
    {
        double across = (x - left) / (double)(right - left) * 2 - 1;
        return spring + (int)Math.Round((crown - spring) * Math.Sqrt(Math.Max(0, 1 - across * across)));
    }

    /// <summary>The vault: three great arches, and birds in it. The drain under the floor is the safe way, and it isn't all there.</summary>
    private static Layout G01()
    {
        Layout room = Dark("dmid_g01", 3, 1);
        room.OpenBorder = true;
        for (int x = 0; x < room.Width; x++)
        {
            // The floor climbs in big steps to the tunnels at the ends.
            int floor = x < 8 || x > 195 ? 19 : x < 13 || x > 190 ? 16 : x < 18 || x > 186 ? 13 : 10;
            int bay = x < 68 ? 0 : x < 136 ? 1 : 2;
            int top = Math.Max(Arch(x, bay * 68, bay * 68 + 67, 24, new[] { 33, 35, 32 }[bay]), 29);
            room.Carve(x, floor, x, Math.Min(35, top));
        }
        // The feet of the arches. They stick out enough to stand behind.
        room.Block(66, 27, 69, 35).Block(134, 26, 137, 35);
        room.Block(66, 10, 69, 11).Block(133, 10, 137, 12).Block(30, 10, 34, 11).Block(98, 10, 101, 11).Block(160, 10, 162, 11);
        // The drain, with its roof down in two places.
        room.Carve(4, 5, 8, 7).Carve(195, 5, 199, 7).Way(3, (6, 5), (56, 5)).Way(3, (78, 5), (122, 5)).Way(3, (146, 5), (197, 5));
        foreach (int x in new[] { 24, 52, 82, 118, 150, 176 }) { room.Tunnel(x, 8, x, 9).Platform(x, x, 9); Pole(room, x, 5, 11); }
        // Holes in the wall to get into, and a walk under the crown of the middle one.
        Rail(room, 88, 114, 27);
        Pole(room, 90, 10, 33);
        Pole(room, 112, 10, 34);
        Pole(room, 44, 10, 31);
        Pole(room, 170, 10, 30);
        room.Block(92, 21, 97, 22);
        Pole(room, 94, 23, 34);
        Exit(room, "DMID_F07", 4, 5, -1, 0);
        Exit(room, "DMID_G02", 199, 5, 1, 0);
        room.Block(98, 33, 108, 37);
        Up(room, "DMID_G05", 103, 33, 28);
        Drop(room, "DMID_G06", 126, 10);
        Den(room, 114, 6, 0, -1);
        Spear(room, 38, 10);
        Spear(room, 94, 23);
        Gear(room, "TetherSpool", 188, 5);
        room.Fruit((14, 6), (40, 6), (88, 6), (108, 6), (160, 6), (56, 24), (146, 24));
        Weathered(room, 2);
        return room;
    }

    /// <summary>Roundhouse: a table to turn engines on, with one still on it, half way round.</summary>
    private static Layout G02()
    {
        Layout room = Dark("dmid_g02", 2, 2);
        room.OpenBorder = true;
        for (int x = 6; x <= 129; x++) room.Carve(x, 34, x, Arch(x, 2, 133, 46, 70));
        // The tunnel the birds use. Its sill is higher than anyone would walk off by accident.
        room.Carve(124, 44, 135, 58).Block(120, 34, 129, 39).Block(124, 40, 135, 43);
        // The pit, with the works of the table in it.
        for (int x = 22; x <= 106; x++) room.Carve(x, 33 - (Arch(x, 20, 108, 0, 24)), x, 33);
        Iron(room, () =>
        {
            // Thick enough to fill the join between the screens, so nobody drops through it blind.
            Slab(room, 18, 45, 110, 39, 8);
            WestWall.Disc(room, room.Solid, 64, 20, 5);
            room.Block(62, 25, 66, 41).Block(68, 17, 74, 19);
            // The engine.
            Slab(room, 34, 52, 78, 49, 5);
            room.Block(34, 46, 52, 59).Block(68, 48, 71, 56);
        });
        room.Fill(room.Solid, 37, 49, 50, 56, false);
        room.Fill(room.Solid, 51, 52, 54, 55, false);
        room.Fill(room.Backing, 34, 46, 52, 59);
        // Through the table, down either side of the engine.
        room.Tunnel(28, 37, 28, 44).Platform(28, 28, 44);
        room.Tunnel(98, 33, 98, 40).Platform(98, 98, 40);
        Pole(room, 28, 17, 48);
        Pole(room, 98, 15, 44);
        Pole(room, 80, 13, 37);
        Pole(room, 48, 14, 39);
        // Galleries round the wall, broken in different places.
        room.Block(6, 52, 18, 53).Block(26, 56, 32, 57).Block(84, 58, 104, 59).Block(110, 55, 118, 56);
        room.Tunnel(14, 52, 14, 53);
        Pole(room, 14, 34, 62);
        Pole(room, 88, 42, 57);
        Pole(room, 30, 58, 63);
        Pole(room, 114, 34, 63);
        Pole(room, 21, 54, 63);
        Rail(room, 32, 84, 63);
        Pole(room, 58, 53, 68);
        room.Carve(4, 34, 6, 38);
        Exit(room, "DMID_G01", 4, 34, -1, 0);
        room.Way(4, (62, 9), (44, 6), (6, 7));
        Exit(room, "DMID_G06", 4, 7, -1, 0);
        room.Block(94, 68, 108, 75);
        Up(room, "DMID_G03", 101, 67, 60);
        Den(room, 58, 11, 0, -1);
        Den(room, 8, 54, -1, 0);
        Spear(room, 44, 49);
        Spear(room, 72, 14);
        Gear(room, "TetherSpool", 92, 60);
        Gear(room, "SailSeed", 28, 58);
        room.Fruit((44, 53), (36, 28), (90, 26), (100, 62), (20, 57), (70, 60), (18, 9));
        Weathered(room, 3);
        return room;
    }

    /// <summary>Sidings: tank wagons, shunted together so hard that some are on top of the others.</summary>
    private static Layout G03()
    {
        Layout room = Dark("dmid_g03", 2, 1);
        room.Cave(new[] { (4, 7), (131, 7) }, new[] { (4, 14), (12, 24), (30, 30), (70, 31), (96, 27), (116, 29), (131, 18) });
        void Tank(int x, int y, int half, int radius, bool openLeft, bool openRight)
        {
            for (int i = -half; i <= half; i++)
            {
                int end = Math.Max(0, Math.Abs(i) - half + 2), r = radius - end;
                room.Block(x + i, y - r, x + i, y + r);
                if (Math.Abs(i) <= half - 2) room.Fill(room.Solid, x + i, y - radius + 2, x + i, y + radius - 2, false);
                if (Math.Abs(i) <= half) room.Fill(room.Backing, x + i, y - r, x + i, y + r);
            }
            if (openLeft) room.Fill(room.Solid, x - half, y - 1, x - half + 1, y + 1, false);
            if (openRight) room.Fill(room.Solid, x + half - 1, y - 1, x + half, y + 1, false);
        }
        Iron(room, () =>
        {
            Tank(26, 13, 11, 4, true, false);
            Tank(52, 12, 10, 3, true, true);
            Tank(42, 21, 12, 4, false, true);
            Tank(84, 13, 12, 5, true, false);
            Tank(112, 12, 9, 3, false, true);
            // Wheels.
            foreach (int x in new[] { 19, 33, 46, 58, 76, 92, 106, 118 }) room.Block(x - 1, 7, x + 1, 9);
        });
        room.Fill(room.Solid, 26, 16, 27, 17, false);
        room.Fill(room.Solid, 38, 24, 39, 25, false);
        room.Fill(room.Solid, 86, 17, 87, 18, false);
        room.Fill(room.Solid, 110, 14, 111, 15, false);
        Pole(room, 27, 11, 28);
        Pole(room, 39, 19, 28);
        Pole(room, 86, 10, 21);
        Pole(room, 110, 11, 19);
        CableCanopy.Rope(room, 67, 7, 20);
        CableCanopy.Rope(room, 61, 16, 26);
        CableCanopy.Rope(room, 99, 7, 25);
        CableCanopy.Rope(room, 9, 7, 16);
        // The walk the shunters used, up under the roof.
        room.Block(62, 21, 80, 22).Block(94, 22, 98, 23).Block(104, 21, 124, 22);
        Rail(room, 80, 94, 24);
        CableCanopy.Rope(room, 122, 7, 20);
        room.Block(56, 7, 64, 7);
        Exit(room, "DMID_G05", 4, 7, -1, 0);
        Exit(room, "DMID_G04", 131, 7, 1, 0);
        Drop(room, "DMID_G02", 62, 8);
        Den(room, 71, 7, 0, -1);
        Spear(room, 48, 19);
        Spear(room, 80, 10);
        Gear(room, "TetherSpool", 114, 23);
        room.Fruit((30, 14), (54, 13), (74, 27), (92, 15), (116, 13), (16, 20));
        Weathered(room, 2);
        return room;
    }

    /// <summary>Signal box: a row of levers, a stove, and a window on to the dark.</summary>
    private static Layout G04()
    {
        Layout room = Dark("dmid_g04", 1, 1);
        room.Way(5, (6, 9), (18, 8)).Carve(16, 8, 52, 13).Carve(22, 17, 50, 27).Way(5, (50, 9), (61, 12));
        room.Carve(18, 14, 20, 24).Carve(21, 21, 21, 24);
        Pole(room, 19, 8, 24);
        // The frame, with some of the levers pulled.
        room.Block(28, 17, 42, 17);
        foreach ((int x, int y) in new[] { (29, 21), (31, 21), (33, 20), (35, 21), (38, 21), (40, 19) }) Pole(room, x, 18, y);
        room.Block(45, 17, 47, 20).Block(30, 8, 33, 10).Block(40, 12, 46, 13);
        room.Tunnel(49, 14, 49, 16).Platform(49, 49, 16);
        Pole(room, 49, 9, 19);
        room.Block(24, 25, 27, 27);
        // A bare shaft with something worth having at the top. Spears, rope or resin will all do it.
        room.Carve(9, 12, 12, 24).Carve(4, 22, 8, 25).Fruit((6, 24));
        Exit(room, "DMID_G03", 4, 9, -1, 0);
        Exit(room, "DMID_S05", 63, 12, 1, 0);
        Den(room, 37, 8, 0, -1);
        Spear(room, 43, 18);
        Gear(room, "ClingResin", 46, 21);
        room.Fruit((26, 11), (36, 24), (56, 14));
        Weathered(room, 2);
        room.Way(2, (51, 22), (58, 26), (60, 17));
        return room;
    }

    /// <summary>Shaft: the fan that cleared the smoke. One blade is off, and that is the gap to go through.</summary>
    private static Layout G05()
    {
        Layout room = Dark("dmid_g05", 1, 2);
        room.Chimney(new[] { (7, 18), (20, 16), (27, 20), (48, 20), (56, 24), (66, 27) }, new[] { (7, 48), (18, 52), (27, 48), (48, 48), (56, 44), (66, 40) });
        room.Way(5, (48, 8), (61, 8));
        Iron(room, () =>
        {
            Loop(room, 34, 38, 15, 3, (x, y) => !(y < 26 && x > 36 && x < 42) && !(y > 48 && x > 26 && x < 32) && !(x > 46 && y > 36 && y < 40));
            WestWall.Disc(room, room.Solid, 34, 38, 3);
            // Blades.
            CableCanopy.Stay(room, 25, 27, 32, 36, 3);
            CableCanopy.Stay(room, 35, 41, 41, 49, 3);
            for (int i = 0; i <= 9; i++) room.Block(37 + i, 35 - i / 2, 37 + i, 37 - i / 2);
        });
        // Ducts round the outside of it.
        room.Way(4, (18, 14), (10, 20), (9, 40), (14, 52), (24, 56)).Way(3, (48, 22), (57, 28), (58, 46), (46, 54));
        Pole(room, 9, 22, 46);
        Pole(room, 57, 28, 48);
        room.Block(18, 7, 26, 9).Block(42, 14, 47, 15);
        Pole(room, 39, 8, 28);
        Pole(room, 29, 40, 60);
        Pole(room, 22, 10, 22);
        Pole(room, 17, 11, 17);
        room.Block(10, 34, 11, 35).Block(6, 30, 8, 31).Block(56, 33, 56, 34).Block(58, 31, 58, 32).Block(27, 7, 27, 8).Block(28, 7, 28, 7).Block(25, 28, 30, 31);
        Pole(room, 34, 54, 70);
        Pole(room, 40, 48, 61);
        room.Block(30, 52, 37, 53);
        Up(room, "DMID_C03", 34, 66, 54);
        Exit(room, "DMID_G03", 63, 8, 1, 0);
        Drop(room, "DMID_G01", 32, 7);
        Den(room, 15, 16, -1, 0);
        Spear(room, 45, 16);
        Gear(room, "TetherSpool", 12, 52);
        room.Fruit((24, 18), (10, 24), (56, 32), (30, 46), (46, 24));
        Weathered(room, 2);
        return room;
    }

    /// <summary>Bone hall: where the birds leave what they don't want. Low, and heaped.</summary>
    private static Layout G06()
    {
        Layout room = Dark("dmid_g06", 2, 1);
        room.Cave(new[] { (4, 12), (14, 8), (26, 14), (34, 15), (46, 7), (60, 9), (72, 16), (80, 16), (90, 8), (104, 6), (116, 13), (131, 12) }, new[] { (4, 19), (18, 27), (40, 29), (60, 24), (76, 31), (100, 28), (118, 21), (131, 18) });
        // Ribs: they were not all birds' suppers.
        foreach ((int x, int y, int radius) in new[] { (52, 7, 11), (96, 6, 12), (20, 6, 9) })
            for (int i = 0; i < 3; i++)
                Loop(room, x + i * 5 - 5, y, radius - i, 1, (tx, ty) => ty > y + 2 && tx > x + i * 5 - 5);
        room.Block(60, 20, 62, 24).Block(84, 25, 86, 29);
        CableCanopy.Rope(room, 30, 15, 24);
        CableCanopy.Rope(room, 76, 17, 28);
        CableCanopy.Rope(room, 90, 9, 24);
        CableCanopy.Rope(room, 13, 10, 19);
        room.Block(38, 24, 48, 37);
        Up(room, "DMID_G01", 42, 24, 9);
        Exit(room, "DMID_G07", 4, 12, -1, 0);
        Exit(room, "DMID_G02", 131, 12, 1, 0);
        Den(room, 38, 12, 0, -1);
        Den(room, 15, 8, 0, -1);
        Spear(room, 48, 7);
        Spear(room, 74, 16);
        Spear(room, 106, 6);
        Gear(room, "SailSeed", 78, 16);
        Gear(room, "TetherSpool", 32, 15);
        room.Fruit((14, 18), (66, 20), (100, 20), (122, 16));
        Weathered(room, 3);
        room.Way(3, (66, 5), (80, 6)).Way(2, (54, 7), (66, 5)).Way(2, (80, 6), (90, 7));
        Burrow(room, 76, 7);
        return room;
    }

    /// <summary>Flooded cutting: the line goes down into the water, and so did the last train on it.</summary>
    private static Layout G07()
    {
        Layout room = Dark("dmid_g07", 2, 1);
        room.Cave(new[] { (4, 20), (14, 19), (26, 13), (44, 6), (90, 5), (108, 11), (120, 17), (131, 17) }, new[] { (4, 26), (20, 28), (40, 24), (58, 28), (84, 26), (104, 30), (131, 23) });
        room.WaterLevel = 14;
        Iron(room, () =>
        {
            // Three wagons, each further down than the one behind.
            Slab(room, 26, 19, 44, 14, 6);
            Box(room, 48, 7, 66, 14, true, true);
            Box(room, 72, 6, 90, 12, true, false);
        });
        room.Fill(room.Solid, 29, 15, 33, 16, false);
        room.Fill(room.Solid, 56, 14, 58, 14, false);
        room.Fill(room.Solid, 80, 12, 81, 12, false);
        // The signal bridge over it, broken, and the wires.
        room.Block(56, 21, 72, 22).Block(82, 20, 88, 21).Block(62, 23, 63, 28).Block(98, 22, 104, 23);
        Pole(room, 24, 14, 23);
        Pole(room, 47, 7, 22);
        Pole(room, 69, 7, 20);
        Pole(room, 94, 7, 24);
        Pole(room, 101, 10, 21);
        Pole(room, 101, 24, 31);
        Pole(room, 85, 14, 19);
        Rail(room, 72, 82, 20);
        Exit(room, "DMID_F05", 4, 20, -1, 0);
        Exit(room, "DMID_G06", 131, 17, 1, 0);
        Den(room, 68, 5, 0, -1);
        Den(room, 112, 13, 0, -1);
        Spear(room, 60, 8);
        Gear(room, "TetherSpool", 78, 7);
        room.Fruit((34, 22), (76, 23), (100, 26), (118, 22), (54, 18));
        Weathered(room, 2);
        return room;
    }
}
