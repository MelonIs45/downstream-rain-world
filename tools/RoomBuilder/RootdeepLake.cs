using static Downstream.RoomBuilder.Gutterlands;
using static Downstream.RoomBuilder.Middens;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The black lake: all the water that was ever let go ends up here. This is the wet way.
///   G01 the shore, G02 the lake, and G03 the hole in the bottom of it, where it goes next.
/// </summary>
internal static partial class Rootdeep
{
    /// <summary>The shore: black sand, and what the lake put back.</summary>
    private static Layout G01()
    {
        Layout room = Screens("drot_g01", 4, 1);
        room.Cave(new[] { (4, 15), (16, 14), (34, 9), (54, 5), (84, 5), (98, 9), (116, 12), (146, 12), (162, 8), (196, 7), (216, 8), (236, 12), (267, 13) }, new[] { (4, 20), (18, 27), (52, 31), (80, 25), (104, 30), (134, 26), (160, 32), (208, 32), (236, 26), (267, 18) });
        room.WaterLevel = 8;
        // Stacks, worn thin at the water.
        room.Block(50, 5, 56, 13).Block(48, 14, 57, 17).Block(80, 5, 84, 10);
        Trunk(room, 108, 11, 102, 30, 4);
        Through(room, 104, 12, 112, 14);
        // It was longer than the lake is deep. Backbone, ribs, and the skull by the water.
        Iron(room, () =>
        {
            Slab(room, 164, 19, 184, 22, 2);
            Slab(room, 185, 22, 214, 16, 2);
            for (int i = 0; i < 6; i++) CableCanopy.Stay(room, 166 + i * 7, i % 3 == 1 ? 11 : 8, 169 + i * 7, 18 - i / 4, 1);
            room.Block(222, 9, 234, 17);
        });
        room.Fill(room.Solid, 224, 12, 231, 15, false);
        room.Fill(room.Backing, 222, 9, 234, 17);
        Through(room, 220, 12, 235, 14);
        room.Block(226, 14, 227, 15);
        for (int i = 0; i < 6; i++) Through(room, 164 + i * 7, 8, 169 + i * 7, 10);
        CableCanopy.Rope(room, 46, 5, 21);
        CableCanopy.Rope(room, 59, 5, 21);
        CableCanopy.Rope(room, 88, 5, 21);
        CableCanopy.Rope(room, 122, 11, 24);
        CableCanopy.Rope(room, 158, 8, 25);
        CableCanopy.Rope(room, 221, 8, 22);
        CableCanopy.Rope(room, 240, 12, 20);
        Rail(room, 75, 87, 19);
        room.Carve(133, 24, 135, 33);
        Pole(room, 134, 12, 33);
        Exit(room, "DROT_B01", 4, 15, -1, 0);
        Exit(room, "DROT_F03", 134, 33, 0, 1);
        Exit(room, "DROT_G02", 267, 13, 1, 0);
        Den(room, 74, 5, 0, -1);
        Den(room, 142, 12, 0, -1);
        Den(room, 256, 13, 0, -1);
        Spear(room, 53, 18);
        Spear(room, 229, 18);
        Gear(room, "SailSeed", 190, 22);
        room.Fruit((12, 22), (40, 26), (74, 22), (96, 26), (118, 24), (148, 26), (176, 28), (200, 28), (228, 24), (258, 17));
        Weathered(room, 4);
        room.Way(2, (24, 12), (34, 5), (48, 4)).Way(2, (146, 13), (152, 6), (160, 7));
        return room;
    }

    /// <summary>The black lake: four stacks and a lot of water. Over it by the roots, across it, or along the bottom from one breath to the next.</summary>
    private static Layout G02()
    {
        Layout room = Screens("drot_g02", 4, 2);
        room.Cave(new[] { (4, 50), (14, 50), (20, 44), (23, 32), (27, 18), (34, 9), (58, 7), (92, 6), (130, 8), (146, 8), (190, 6), (212, 7), (232, 9), (241, 18), (247, 32), (251, 44), (258, 50), (267, 50) }, new[] { (4, 55), (18, 63), (50, 69), (88, 63), (110, 70), (150, 65), (180, 71), (228, 68), (252, 66), (262, 61), (267, 55) });
        room.WaterLevel = 44;
        // Stacks: narrow at the water, and some of them hollow lower down.
        room.Block(48, 8, 60, 40).Block(50, 41, 58, 47).Block(94, 5, 110, 36).Block(97, 37, 107, 48).Block(158, 5, 174, 34).Block(161, 35, 171, 46).Block(212, 8, 224, 38).Block(214, 39, 221, 48);
        Through(room, 48, 22, 60, 25);
        Through(room, 94, 12, 110, 16);
        Through(room, 94, 28, 110, 31);
        Through(room, 158, 18, 174, 22);
        Through(room, 212, 26, 224, 29);
        // Somebody stood pillars here before there was a lake.
        foreach (int x in new[] { 122, 144, 184 }) room.Block(x, 5, x + 3, 24 + x % 5 * 2).Block(x - 1, 22 + x % 5 * 2, x + 4, 24 + x % 5 * 2);
        Slab(room, 188, 9, 206, 14, 3);
        room.Block(70, 28, 82, 29).Block(66, 48, 72, 49).Block(124, 50, 131, 51).Block(190, 48, 196, 49);
        Rail(room, 24, 49, 51);
        Rail(room, 73, 94, 52);
        Rail(room, 110, 123, 54);
        Rail(room, 138, 158, 53);
        Rail(room, 174, 189, 51);
        Rail(room, 197, 212, 52);
        Rail(room, 224, 244, 52);
        CableCanopy.Rope(room, 54, 48, 60);
        CableCanopy.Rope(room, 128, 52, 62);
        CableCanopy.Rope(room, 166, 47, 62);
        CableCanopy.Rope(room, 218, 49, 60);
        Pole(room, 47, 30, 52);
        Pole(room, 95, 38, 53);
        Pole(room, 111, 38, 55);
        Pole(room, 159, 36, 54);
        Pole(room, 175, 36, 52);
        Pole(room, 211, 36, 53);
        Pole(room, 225, 36, 53);
        room.Carve(101, 66, 103, 71);
        Pole(room, 102, 49, 71);
        Exit(room, "DROT_G01", 4, 50, -1, 0);
        Exit(room, "DROT_F03", 102, 71, 0, 1);
        Exit(room, "DROT_H02", 267, 50, 1, 0);
        Drop(room, "DROT_G03", 80, 7);
        Den(room, 116, 7, 0, -1);
        Den(room, 180, 6, 0, -1);
        Den(room, 64, 8, 0, -1);
        Spear(room, 99, 49);
        Spear(room, 216, 49);
        Spear(room, 166, 18);
        Gear(room, "SailSeed", 104, 12);
        Gear(room, "TetherSpool", 76, 30);
        Gear(room, "ClingResin", 163, 47);
        room.Fruit((12, 56), (36, 62), (70, 60), (90, 58), (126, 62), (150, 60), (178, 64), (206, 64), (236, 60), (260, 54));
        Weathered(room, 4);
        return room;
    }

    /// <summary>The leak: the bottom of the lake is the roof of this. It has been about to give way for a thousand years.</summary>
    private static Layout G03()
    {
        Layout room = Screens("drot_g03", 2, 2);
        room.Cave(new[] { (10, 46), (24, 43), (44, 41), (82, 41), (104, 43), (131, 45) }, new[] { (10, 52), (22, 63), (46, 67), (74, 63), (100, 66), (120, 58), (131, 50) });
        room.Cave(new[] { (6, 20), (20, 12), (44, 6), (76, 5), (94, 6), (112, 13), (128, 20) }, new[] { (6, 25), (22, 30), (48, 34), (72, 30), (98, 33), (128, 25) });
        room.WaterLevel = 15;
        // What has come down so far.
        room.Block(52, 41, 58, 46).Block(78, 41, 86, 44).Block(50, 5, 58, 18).Block(84, 5, 90, 11);
        Through(room, 50, 8, 58, 10);
        Trunk(room, 72, 5, 76, 31, 4);
        Through(room, 70, 14, 80, 18);
        room.Way(5, (30, 42), (16, 35), (8, 31), (8, 25), (22, 24));
        Rail(room, 20, 33, 45);
        room.Tunnel(100, 32, 100, 42).Platform(100, 100, 42);
        Pole(room, 100, 9, 47);
        CableCanopy.Rope(room, 34, 9, 30);
        CableCanopy.Rope(room, 60, 6, 26);
        CableCanopy.Rope(room, 64, 41, 58);
        CableCanopy.Rope(room, 48, 41, 56);
        room.Ledge(76, 53, 88, 54).Block(106, 22, 114, 23);
        room.Carve(33, 62, 35, 71);
        Pole(room, 34, 43, 71);
        Exit(room, "DROT_G02", 34, 71, 0, 1);
        WestWall.Chute(room, "DROT_H02", 129, 50, 45);
        Den(room, 10, 46, -1, 0);
        Den(room, 66, 6, 0, -1);
        Den(room, 128, 20, 1, 0);
        Spear(room, 82, 55);
        Spear(room, 54, 19);
        Gear(room, "TetherSpool", 110, 24);
        Gear(room, "ClingResin", 14, 45);
        room.Fruit((18, 56), (52, 62), (88, 60), (114, 56), (40, 30), (92, 28), (118, 24));
        foreach (int x in new[] { 40, 41, 74, 95, 110 }) room.Falls.Add((x, Under(room, x, 50)));
        foreach (int x in new[] { 44, 86, 87 }) room.Falls.Add((x, Under(room, x, 24)));
        Weathered(room, 4);
        return room;
    }

    /// <summary>The last open row under whatever is overhead.</summary>
    private static int Under(Layout room, int x, int from)
    {
        while (room.Solid[x, from]) from++;
        while (!room.Solid[x, from + 1]) from++;
        return from;
    }
}
