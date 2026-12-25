using static Downstream.RoomBuilder.Gutterlands;
using static Downstream.RoomBuilder.Middens;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The great roots: whatever they belong to, nobody has ever seen the top of it.
///   F01 is the inside of a hollow one, F02 the hall they all come down into, and F03 the tangle under that, which comes out over the lake.
/// </summary>
internal static partial class Rootdeep
{
    /// <summary>Hollow root: straight down the middle of one. It has been dead a long time, and it is still the strongest thing here.</summary>
    private static Layout F01()
    {
        Layout room = Screens("drot_f01", 1, 3);
        room.Chimney(new[] { (6, 22), (20, 16), (36, 27), (40, 27), (58, 13), (74, 29), (78, 29), (98, 17), (107, 30) }, new[] { (6, 46), (20, 52), (36, 35), (40, 35), (58, 54), (74, 37), (78, 37), (98, 51), (107, 38) });
        // Under each narrow part there is a knot, so the way goes round it.
        room.Block(27, 30, 36, 33).Block(29, 68, 38, 71);
        // Shelves, where branches went off.
        room.Block(14, 49, 24, 51).Block(41, 57, 54, 59).Block(16, 91, 27, 93).Block(40, 85, 48, 87).Block(17, 17, 24, 18).Block(40, 21, 50, 22);
        room.Way(4, (50, 60), (59, 61)).Way(4, (18, 94), (8, 95)).Way(5, (42, 6), (61, 7));
        room.Carve(33, 107, 35, 109);
        Pole(room, 34, 72, 109);
        Pole(room, 27, 52, 72);
        Pole(room, 40, 46, 72);
        Rail(room, 28, 28, 72);
        Rail(room, 39, 39, 72);
        Rail(room, 26, 26, 34);
        Rail(room, 54, 58, 60);
        Pole(room, 32, 34, 66);
        Pole(room, 25, 19, 34);
        Pole(room, 37, 6, 34);
        Exit(room, "DROT_D01", 34, 109, 0, 1);
        Exit(room, "DROT_F02", 63, 7, 1, 0);
        Den(room, 59, 61, 1, 0);
        Spear(room, 11, 95);
        Gear(room, "TetherSpool", 19, 52);
        room.Fruit((27, 100), (46, 98), (20, 60), (42, 64), (22, 26), (44, 28), (56, 10));
        Weathered(room, 4);
        room.Way(2, (8, 94), (7, 84), (12, 74), (24, 66)).Way(2, (55, 60), (58, 50), (50, 42), (36, 38));
        return room;
    }

    /// <summary>The hall of roots: they come in through the roof and go out through the floor, as if the room wasn't there.</summary>
    private static Layout F02()
    {
        Layout room = Screens("drot_f02", 3, 2);
        room.Cave(new[] { (4, 9), (20, 7), (44, 5), (62, 8), (76, 8), (94, 6), (124, 6), (134, 8), (146, 8), (166, 5), (186, 8), (199, 10) }, new[] { (4, 14), (18, 22), (44, 29), (70, 25), (100, 30), (134, 26), (160, 30), (186, 22), (199, 16) });
        room.Cave(new[] { (4, 47), (16, 45), (34, 40), (62, 41), (76, 41), (100, 39), (130, 41), (144, 41), (166, 39), (184, 46), (194, 49) }, new[] { (4, 52), (16, 60), (44, 68), (72, 64), (104, 70), (138, 65), (166, 68), (184, 60), (194, 53) });
        // One of them is hollow, and there is a way down the inside.
        room.Block(82, 4, 92, 71);
        room.Tunnel(87, 9, 87, 45).Platform(87, 87, 40);
        Through(room, 82, 9, 92, 12);
        Through(room, 82, 41, 92, 45);
        Through(room, 82, 58, 92, 61);
        Trunk(room, 28, 4, 36, 69, 6);
        Through(room, 28, 7, 37, 10);
        room.Cave(new[] { (26, 42), (44, 40) }, new[] { (26, 46), (44, 45) });
        Trunk(room, 122, 5, 114, 70, 7);
        Through(room, 118, 8, 130, 11);
        room.Cave(new[] { (108, 40), (130, 41) }, new[] { (108, 44), (130, 45) });
        Trunk(room, 172, 4, 180, 66, 5);
        Through(room, 170, 8, 182, 11);
        room.Cave(new[] { (168, 40), (188, 47) }, new[] { (168, 46), (188, 52) });
        // Smaller ones, that never made it to the ground.
        Slab(room, 42, 54, 62, 51, 2);
        Slab(room, 96, 54, 110, 58, 2);
        Slab(room, 124, 55, 150, 50, 2);
        Slab(room, 42, 16, 60, 19, 2);
        Slab(room, 98, 19, 112, 16, 2);
        Slab(room, 146, 17, 164, 20, 2);
        // The way between the two floors for anyone who doesn't look inside.
        room.Way(5, (152, 41), (160, 36), (154, 33), (151, 32), (146, 26));
        Pole(room, 87, 9, 48);
        CableCanopy.Rope(room, 148, 7, 31);
        CableCanopy.Rope(room, 50, 5, 23);
        CableCanopy.Rope(room, 106, 6, 24);
        CableCanopy.Rope(room, 47, 40, 60);
        CableCanopy.Rope(room, 78, 41, 62);
        CableCanopy.Rope(room, 96, 39, 62);
        CableCanopy.Rope(room, 135, 41, 58);
        CableCanopy.Rope(room, 162, 39, 60);
        CableCanopy.Rope(room, 20, 7, 18);
        CableCanopy.Rope(room, 192, 9, 15);
        Exit(room, "DROT_F01", 4, 9, -1, 0);
        Exit(room, "DROT_D02", 4, 47, -1, 0);
        Exit(room, "DROT_H01", 199, 10, 1, 0);
        Drop(room, "DROT_F03", 100, 6);
        Den(room, 194, 49, 1, 0);
        Rail(room, 187, 192, 48);
        Rail(room, 148, 161, 42);
        Rail(room, 9, 14, 46);
        Den(room, 158, 6, 0, -1);
        Spear(room, 54, 20);
        Spear(room, 104, 57);
        Gear(room, "SailSeed", 140, 54);
        Gear(room, "TetherSpool", 188, 48);
        room.Fruit((12, 56), (54, 62), (70, 58), (106, 64), (142, 60), (168, 62), (14, 16), (62, 22), (76, 20), (112, 24), (140, 22), (166, 25), (188, 18));
        Weathered(room, 4);
        room.Way(2, (12, 46), (8, 38), (14, 28), (22, 22)).Way(2, (190, 48), (196, 38), (190, 28), (184, 21));
        return room;
    }

    /// <summary>The tangle: the ends of them. No two people have ever come out of it by the same hole.</summary>
    private static Layout F03()
    {
        Layout room = Screens("drot_f03", 2, 2);
        // Pockets, some of them big enough to stand up in.
        room.Cave(new[] { (50, 58), (62, 57), (76, 57), (86, 59) }, new[] { (50, 64), (62, 68), (76, 67), (86, 64) }).Cave(new[] { (10, 48), (18, 46), (34, 48) }, new[] { (10, 54), (20, 60), (34, 55) });
        room.Cave(new[] { (100, 48), (112, 46), (126, 48) }, new[] { (100, 55), (112, 60), (126, 54) }).Cave(new[] { (44, 41), (56, 40), (66, 41) }, new[] { (44, 46), (56, 49), (66, 46) });
        room.Cave(new[] { (8, 22), (20, 20), (32, 22) }, new[] { (8, 28), (20, 32), (32, 27) }).Cave(new[] { (46, 8), (60, 6), (76, 6), (90, 9) }, new[] { (46, 14), (60, 20), (76, 21), (90, 15) });
        room.Cave(new[] { (84, 26), (96, 24), (108, 26) }, new[] { (84, 31), (96, 34), (108, 31) }).Cave(new[] { (108, 12), (120, 11), (131, 12) }, new[] { (108, 17), (120, 20), (131, 17) });
        // The ways between them, all of them crooked.
        room.Way(4, (52, 57), (42, 55), (32, 48)).Way(4, (84, 58), (94, 55), (102, 48)).Way(3, (60, 57), (60, 46)).Way(3, (34, 48), (40, 43), (46, 42)).Way(3, (64, 42), (76, 46), (90, 45), (102, 48));
        room.Way(4, (12, 48), (7, 42), (7, 38), (11, 35), (18, 30)).Way(4, (120, 47), (126, 40), (120, 34), (106, 27)).Way(4, (30, 22), (40, 18), (50, 8)).Way(4, (86, 26), (76, 22), (68, 17)).Way(3, (104, 25), (112, 21), (116, 15)).Way(4, (88, 9), (98, 8), (110, 12));
        room.Way(3, (52, 40), (46, 33), (38, 28), (30, 23));
        room.Carve(67, 66, 69, 71);
        Pole(room, 68, 57, 71);
        Pole(room, 60, 40, 60);
        Pole(room, 46, 8, 13);
        // Threads across the holes, for whatever lives here.
        Rail(room, 47, 54, 42);
        Rail(room, 74, 80, 46);
        Rail(room, 58, 62, 58);
        Pole(room, 20, 46, 57);
        Pole(room, 112, 46, 57);
        Pole(room, 68, 6, 22);
        Pole(room, 116, 12, 24);
        Pole(room, 14, 22, 36);
        Exit(room, "DROT_F02", 68, 71, 0, 1);
        Drop(room, "DROT_G01", 60, 6);
        Exit(room, "DROT_G02", 131, 12, 1, 0);
        Den(room, 57, 41, 0, -1);
        Den(room, 116, 47, 0, -1);
        Den(room, 27, 21, 0, -1);
        Spear(room, 78, 58);
        Gear(room, "TetherSpool", 24, 22);
        Gear(room, "ClingResin", 96, 25);
        room.Fruit((54, 62), (80, 63), (16, 54), (28, 53), (106, 54), (120, 54), (52, 46), (100, 31), (24, 28), (54, 15), (84, 15), (126, 17));
        Weathered(room, 3);
        room.Way(2, (34, 56), (44, 64), (54, 65)).Way(2, (108, 58), (98, 66), (84, 64)).Way(2, (92, 32), (88, 38), (78, 44)).Way(2, (18, 21), (26, 12), (46, 8));
        return room;
    }
}
