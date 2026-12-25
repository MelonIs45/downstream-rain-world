using static Downstream.RoomBuilder.Gutterlands;
using static Downstream.RoomBuilder.Middens;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The buried line: the Middens' railway went on, a long way further down than anybody remembers. This is the dry way.
///   D01 the last train, D02 the chasm, D03 where they stopped digging, and why. From there it is the temple's.
///   Down through the floor of D01 is the inside of a root, and at the bottom of D02 are the great roots.
/// </summary>
internal static partial class Rootdeep
{
    /// <summary>A root as wide as a house, from its left side at the bottom to its left side at the top.</summary>
    private static void Trunk(Layout room, int fromX, int bottom, int toX, int top, int thick)
    {
        for (int y = bottom; y <= top; y++)
        {
            int left = (int)System.Math.Round(fromX + (toX - fromX) * (y - bottom) / (double)(top - bottom));
            room.Block(left, y, left + thick - 1, y);
        }
    }

    /// <summary>A carriage, standing on its wheels: through it, over it, or underneath on your belly.</summary>
    private static void Carriage(Layout room, int left, int right, int rails) => Iron(room, () =>
    {
        room.Fill(room.Backing, left, rails, right, rails + 7);
        room.Block(left, rails + 1, right, rails + 2).Block(left, rails + 7, right, rails + 7).Block(left, rails + 6, left + 1, rails + 6).Block(right - 1, rails + 6, right, rails + 6);
    });

    /// <summary>The last train: it went in with its lamps lit, and the way out came down behind it. Then the way on did.</summary>
    private static Layout D01()
    {
        Layout room = Screens("drot_d01", 4, 1);
        room.Cave(new[] { (4, 12), (84, 12), (96, 8), (132, 8), (148, 9), (156, 16), (172, 16), (182, 12), (267, 12) }, new[] { (4, 22), (62, 22), (76, 24), (96, 30), (118, 32), (134, 25), (150, 26), (164, 21), (176, 24), (196, 31), (212, 27), (240, 22), (267, 20) });
        Carriage(room, 18, 40, 12);
        Carriage(room, 46, 60, 12);
        // Halfway along that one the floor has gone, and the next is on its side.
        room.Tunnel(52, 13, 54, 14);
        Iron(room, () =>
        {
            Slab(room, 78, 21, 100, 13, 2);
            room.Block(206, 13, 232, 14).Block(206, 19, 218, 19).Block(226, 19, 232, 19);
        });
        room.Fill(room.Backing, 206, 12, 232, 19);
        // Two roots have come through the roof, and one went on through the floor.
        Trunk(room, 124, 8, 118, 31, 4);
        Through(room, 120, 9, 128, 11);
        Trunk(room, 190, 18, 200, 30, 3);
        room.Block(248, 20, 254, 23);
        CableCanopy.Rope(room, 43, 12, 21);
        CableCanopy.Rope(room, 64, 12, 21);
        CableCanopy.Rope(room, 104, 8, 22);
        CableCanopy.Rope(room, 134, 8, 22);
        CableCanopy.Rope(room, 185, 12, 24);
        CableCanopy.Rope(room, 236, 12, 21);
        Exit(room, "DROT_A02", 4, 12, -1, 0);
        Exit(room, "DROT_D02", 267, 12, 1, 0);
        Drop(room, "DROT_F01", 112, 8);
        Den(room, 143, 9, 0, -1);
        Den(room, 242, 12, 0, -1);
        Spear(room, 30, 15);
        Spear(room, 164, 17);
        Gear(room, "TetherSpool", 215, 15);
        room.Fruit((12, 18), (54, 20), (90, 24), (110, 26), (146, 20), (180, 20), (208, 24), (260, 17));
        Weathered(room, 3);
        room.Way(2, (156, 15), (164, 11), (180, 11));
        Burrow(room, 172, 12);
        return room;
    }

    /// <summary>The chasm: the line went over it on a bridge. Some of the train still does.</summary>
    private static Layout D02()
    {
        Layout room = Screens("drot_d02", 2, 3);
        // The top: the two ends of the bridge, and what fell between them and stuck.
        room.Cave(new[] { (4, 86), (34, 86), (36, 77), (64, 76), (100, 77), (102, 86), (131, 86) }, new[] { (4, 94), (24, 97), (44, 106), (70, 109), (96, 105), (116, 97), (131, 94) });
        Iron(room, () =>
        {
            Slab(room, 35, 84, 52, 80, 2);
            Slab(room, 92, 82, 104, 86, 2);
        });
        // The middle: a drop with roots across it from side to side.
        room.Chimney(new[] { (40, 34), (50, 24), (62, 20), (71, 34) }, new[] { (40, 100), (50, 110), (62, 114), (71, 98) });
        Slab(room, 24, 62, 58, 56, 3);
        Slab(room, 72, 60, 112, 66, 3);
        Slab(room, 44, 47, 88, 51, 3);
        room.Way(5, (38, 78), (28, 77), (15, 72), (10, 69), (10, 64), (24, 64));
        // The bottom, where a stream has found its way.
        room.Cave(new[] { (4, 10), (18, 7), (40, 5), (64, 5), (90, 5), (112, 7), (131, 10) }, new[] { (4, 15), (16, 22), (40, 29), (66, 26), (92, 30), (116, 23), (131, 16) });
        room.Way(5, (106, 48), (116, 42), (118, 36), (110, 30), (102, 25));
        room.Block(56, 5, 62, 9).Block(84, 5, 88, 8);
        room.WaterLevel = 6;
        // Down through what is left of the train, and down through the rock.
        room.Tunnel(82, 70, 82, 75).Platform(82, 82, 75);
        Pole(room, 82, 61, 80);
        room.Tunnel(50, 26, 50, 39).Platform(50, 50, 39);
        Pole(room, 50, 6, 44);
        CableCanopy.Rope(room, 53, 77, 94);
        CableCanopy.Rope(room, 91, 77, 94);
        CableCanopy.Rope(room, 43, 40, 54);
        CableCanopy.Rope(room, 104, 40, 56);
        foreach (int x in new[] { 55, 63, 83, 89 }) CableCanopy.Rope(room, x, 5, 13);
        Pole(room, 62, 48, 66);
        CableCanopy.Rope(room, 104, 5, 27);
        CableCanopy.Rope(room, 28, 5, 20);
        Exit(room, "DROT_D01", 4, 86, -1, 0);
        Exit(room, "DROT_D03", 131, 86, 1, 0);
        Exit(room, "DROT_F02", 131, 10, 1, 0);
        Den(room, 4, 10, -1, 0);
        Den(room, 108, 53, 1, 0);
        Rail(room, 105, 111, 53);
        Spear(room, 74, 77);
        Spear(room, 60, 10);
        Gear(room, "SailSeed", 20, 86);
        room.Fruit((14, 91), (56, 100), (84, 100), (120, 92), (48, 66), (100, 62), (70, 44), (40, 24), (92, 24), (120, 18));
        room.Falls.Add((66, 105));
        Weathered(room, 4);
        room.Way(2, (20, 60), (14, 52), (22, 44), (35, 42));
        return room;
    }

    /// <summary>Where they stopped digging. The machine broke through into something that was already here, and nobody took it any further.</summary>
    private static Layout D03()
    {
        Layout room = Screens("drot_d03", 3, 1);
        // As far as they got: dead straight.
        room.Carve(4, 12, 104, 23).Cave(new[] { (92, 12), (106, 9), (112, 8) }, new[] { (92, 26), (104, 29), (112, 31) });
        // The other side of the wall, which is just as straight and a great deal older.
        room.Carve(108, 8, 199, 27).Carve(116, 28, 192, 31);
        Iron(room, () =>
        {
            // Body, neck and cutting wheel.
            Box(room, 58, 13, 82, 21, true, true);
            room.Block(83, 16, 88, 18);
            Loop(room, 94, 19, 7, 2);
            room.Block(94, 13, 95, 25).Block(88, 19, 100, 20);
        });
        room.Fill(room.Backing, 58, 12, 101, 21);
        Through(room, 86, 12, 102, 14);
        Through(room, 57, 14, 60, 16);
        Through(room, 80, 14, 83, 16);
        room.Tunnel(74, 21, 74, 21);
        Carriage(room, 20, 42, 12);
        // Pillars, in pairs, with a walk along the tops. One has gone.
        foreach (int x in new[] { 122, 146, 182 })
        {
            room.Block(x, 8, x + 4, 25).Block(x - 2, 24, x + 6, 25);
            Through(room, x, 10, x + 4, 13);
        }
        room.Block(164, 8, 168, 11).Block(171, 8, 178, 9);
        room.Platform(153, 160, 25);
        CableCanopy.Rope(room, 16, 12, 22);
        CableCanopy.Rope(room, 52, 12, 22);
        Pole(room, 74, 15, 22);
        CableCanopy.Rope(room, 118, 8, 29);
        CableCanopy.Rope(room, 133, 8, 22);
        CableCanopy.Rope(room, 157, 8, 28);
        CableCanopy.Rope(room, 194, 8, 24);
        Rail(room, 129, 143, 27);
        Exit(room, "DROT_D02", 4, 12, -1, 0);
        Exit(room, "DROT_H01", 199, 8, 1, 0);
        Den(room, 48, 12, 0, -1);
        Den(room, 139, 8, 0, -1);
        Spear(room, 30, 15);
        Spear(room, 66, 15);
        Gear(room, "ClingResin", 148, 26);
        room.Fruit((10, 19), (48, 20), (106, 24), (128, 28), (162, 28), (174, 28), (196, 22));
        Weathered(room, 2);
        room.Way(2, (103, 9), (96, 7), (86, 7), (80, 11));
        return room;
    }
}
