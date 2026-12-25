using static Downstream.RoomBuilder.Gutterlands;
using static Downstream.RoomBuilder.Middens;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The tailrace: where the water was let go, and found its own way. Brick at one end and bare rock at the other.
///   H01 tailrace, then H02 the undercut and H04 the stilling pool, or H03 the broken culvert. Both come out in H05, the old river.
///   H06 is the last weir, and the way to the Rootdeep.
/// </summary>
internal static partial class Sluiceworks
{
    /// <summary>Tailrace: it left the works in a straight line. By the far end it had stopped taking orders.</summary>
    private static Layout H01()
    {
        Layout room = Dark("dslu_h01", 2, 1);
        // The culvert, dead straight, with a workmen's gallery over it.
        room.Carve(14, 6, 56, 18).Carve(4, 14, 13, 19).Way(4, (20, 24), (54, 24)).Carve(20, 19, 22, 24).Carve(52, 19, 54, 24);
        // Then the rock: low along the bottom, where the water went, and higher up, where it used to go.
        room.Way(7, (56, 6), (66, 7), (76, 7), (86, 5), (98, 6), (110, 11), (118, 13), (128, 13)).Way(5, (58, 13), (68, 18), (82, 22), (96, 21), (106, 24), (116, 20), (120, 15));
        room.Carve(89, 12, 91, 21).Way(3, (100, 26), (104, 29), (110, 28));
        // Piers, with their upstream edges worn sharp.
        room.Block(28, 6, 32, 13).Block(27, 6, 27, 10).Block(26, 6, 26, 8).Block(43, 6, 47, 18).Block(42, 6, 42, 10);
        Through(room, 43, 12, 47, 14);
        Through(room, 42, 6, 47, 8);
        // Past the brickwork it is only stones.
        room.Block(80, 6, 83, 8).Block(94, 21, 96, 23);
        room.WaterLevel = 9;
        CableCanopy.Rope(room, 21, 6, 26);
        CableCanopy.Rope(room, 35, 6, 17);
        CableCanopy.Rope(room, 40, 6, 17);
        CableCanopy.Rope(room, 53, 6, 26);
        CableCanopy.Rope(room, 90, 5, 24);
        CableCanopy.Rope(room, 63, 6, 19);
        Exit(room, "DSLU_G08", 4, 14, -1, 0);
        Exit(room, "DSLU_H02", 131, 13, 1, 0);
        room.Carve(37, 25, 39, 33);
        Pole(room, 38, 24, 33);
        Exit(room, "DSLU_G05", 38, 33, 0, 1);
        Drop(room, "DSLU_H03", 37, 6);
        Den(room, 74, 7, 0, -1);
        Spear(room, 30, 14);
        Gear(room, "SailSeed", 109, 28);
        room.Fruit((12, 17), (46, 26), (70, 21), (95, 25), (112, 16), (24, 15));
        room.Sluice(-1, 12);
        Weathered(room, 3);
        room.Way(2, (110, 12), (114, 7), (124, 7), (127, 12));
        return room;
    }

    /// <summary>Undercut: the outside of a bend. The river took the bottom of the bank away and left the top.</summary>
    private static Layout H02()
    {
        Layout room = Dark("dslu_h02", 1, 1);
        room.Cave(new[] { (4, 22), (20, 22), (28, 20) }, new[] { (4, 28), (18, 31), (28, 31) }).Cave(new[] { (29, 5), (50, 5), (56, 7), (63, 8) }, new[] { (29, 29), (38, 24), (48, 21), (56, 17), (63, 13) });
        room.Cave(new[] { (8, 9), (16, 6), (28, 5) }, new[] { (8, 13), (18, 15), (28, 16) });
        // Shelves of harder stone, sticking out where the soft went from under them.
        room.Block(29, 18, 32, 20).Block(41, 11, 51, 14).Block(43, 10, 49, 10).Block(44, 15, 50, 16).Block(29, 11, 32, 13);
        room.WaterLevel = 7;
        CableCanopy.Rope(room, 36, 5, 23);
        Pole(room, 22, 6, 12);
        CableCanopy.Rope(room, 54, 6, 17);
        // A bare shaft with something worth having at the top. Spears, rope or resin will all do it.
        room.Carve(5, 26, 7, 33).Fruit((6, 32));
        Exit(room, "DSLU_H01", 4, 22, -1, 0);
        Exit(room, "DSLU_H04", 63, 8, 1, 0);
        Den(room, 9, 9, -1, 0);
        Spear(room, 14, 7);
        room.Fruit((12, 27), (24, 28), (40, 21), (20, 12), (56, 14));
        room.Sluice(-1, 11);
        Weathered(room, 4);
        room.Way(2, (12, 13), (10, 18), (14, 21));
        return room;
    }

    /// <summary>Broken culvert: the pipe was laid straight. The ground wasn't having it.</summary>
    private static Layout H03()
    {
        Layout room = Dark("dslu_h03", 1, 1);
        room.Cave(new[] { (4, 13), (10, 13), (16, 8), (28, 5), (42, 5), (52, 8), (63, 8) }, new[] { (4, 18), (12, 22), (24, 25), (34, 26), (44, 24), (54, 20), (63, 14) }).Carve(35, 24, 37, 33);
        Iron(room, () =>
        {
            // Lengths of it, end on and side on.
            Loop(room, 24, 13, 6, 1, (x, y) => !(x > 27 && y < 14) && !(x < 20 && y > 11 && y < 16));
            Slab(room, 34, 18, 50, 14, 1);
            Slab(room, 32, 11, 46, 7, 1);
                    });
        room.Fill(room.Backing, 19, 8, 29, 18);
        room.WaterLevel = 7;
        Pole(room, 36, 19, 33);
        CableCanopy.Rope(room, 31, 5, 24);
        CableCanopy.Rope(room, 52, 8, 17);
        CableCanopy.Rope(room, 14, 10, 22);
        CableCanopy.Rope(room, 24, 9, 18);
        Exit(room, "DSLU_H01", 36, 33, 0, 1);
        Exit(room, "DSLU_H05", 63, 8, 1, 0);
        Exit(room, "DSLU_S04", 4, 13, -1, 0);
        Den(room, 40, 5, 0, -1);
        Spear(room, 26, 21);
        Gear(room, "TetherSpool", 23, 9);
        room.Fruit((12, 19), (20, 22), (42, 21), (44, 11), (58, 14));
        room.Sluice(-1, 11);
        Weathered(room, 3);
        room.Way(2, (54, 20), (59, 17), (60, 12));
        return room;
    }

    /// <summary>Stilling pool: teeth in the floor, to knock the strength out of it before it went any further.</summary>
    private static Layout H04()
    {
        Layout room = Dark("dslu_h04", 1, 1);
        room.Cave(new[] { (4, 17), (9, 17), (14, 12), (19, 6), (48, 6), (53, 10), (63, 10) }, new[] { (4, 22), (12, 24), (22, 27), (30, 22), (40, 21), (48, 24), (56, 21), (63, 16) });
        // Staggered, no two the same height now.
        room.Block(24, 6, 26, 10).Block(31, 6, 33, 14).Block(38, 6, 40, 11).Block(44, 6, 46, 8);
        room.Block(30, 13, 34, 14).Block(49, 15, 63, 18).Block(14, 18, 20, 20);
        room.WaterLevel = 9;
        CableCanopy.Rope(room, 22, 6, 17);
        CableCanopy.Rope(room, 29, 6, 23);
        CableCanopy.Rope(room, 35, 6, 21);
        CableCanopy.Rope(room, 42, 6, 24);
        CableCanopy.Rope(room, 47, 6, 14);
        Exit(room, "DSLU_H02", 4, 17, -1, 0);
        Exit(room, "DSLU_H05", 63, 10, 1, 0);
        Den(room, 36, 6, 0, -1);
        Spear(room, 32, 15);
        Gear(room, "ClingResin", 52, 19);
        room.Fruit((10, 21), (24, 23), (38, 19), (52, 21), (58, 13));
        room.Falls.Add((13, 22));
        room.Sluice(-1, 13);
        Weathered(room, 3);
        room.Way(2, (12, 14), (10, 8), (18, 6)).Way(2, (26, 23), (32, 27), (44, 27), (50, 21));
        return room;
    }

    /// <summary>The old river: this was here first. It went underground when the works were built, and hasn't come back up.</summary>
    private static Layout H05()
    {
        Layout room = Dark("dslu_h05", 2, 1);
        // Two beds, one over the other. It was in the top one first.
        room.Cave(new[] { (4, 15), (10, 14), (18, 8), (30, 5), (44, 7), (56, 11), (66, 12), (76, 11), (88, 6), (104, 4), (118, 7), (125, 12), (131, 12) }, new[] { (4, 20), (12, 21), (24, 15), (38, 17), (50, 16), (62, 16), (74, 16), (86, 15), (104, 14), (116, 17), (124, 19), (131, 17) });
        room.Way(5, (12, 18), (22, 22), (36, 24), (48, 22), (62, 24), (74, 23)).Way(5, (74, 23), (90, 23), (104, 25), (116, 21), (120, 15));
        room.Way(4, (32, 28), (42, 28)).Carve(34, 24, 36, 28).Carve(54, 15, 56, 24).Carve(96, 14, 98, 24);
        // Boulders, and a bank the current left in the middle.
        WestWall.Disc(room, room.Solid, 35, 7, 3);
        WestWall.Disc(room, room.Solid, 101, 5, 3);
        room.Block(44, 22, 47, 23).Block(108, 24, 111, 26);
        // The first of the roots.
        CableCanopy.Stay(room, 47, 7, 50, 20, 2);
        Through(room, 46, 8, 50, 10);
        CableCanopy.Stay(room, 82, 7, 79, 28, 3);
        Through(room, 80, 9, 86, 11);
        Through(room, 78, 22, 84, 24);
        room.WaterLevel = 8;
        Pole(room, 35, 24, 30);
        CableCanopy.Rope(room, 55, 10, 26);
        CableCanopy.Rope(room, 97, 5, 26);
        CableCanopy.Rope(room, 90, 6, 14);
        CableCanopy.Rope(room, 26, 6, 13);
        Exit(room, "DSLU_H04", 4, 15, -1, 0);
        room.Carve(61, 23, 63, 33).Carve(62, 15, 62, 22);
        Pole(room, 62, 12, 33);
        Exit(room, "DSLU_H03", 62, 33, 0, 1);
        Exit(room, "DSLU_H06", 131, 12, 1, 0);
        Den(room, 28, 5, 0, -1);
        Den(room, 108, 5, 0, -1);
        Spear(room, 40, 28);
        Gear(room, "SailSeed", 102, 25);
        room.Fruit((12, 18), (28, 25), (62, 16), (92, 26), (112, 13), (122, 16), (40, 14));
        room.Sluice(-1, 11);
        Weathered(room, 4);
        return room;
    }

    /// <summary>The last weir: as far as anyone built. Below it the water goes somewhere else, and doesn't say where.</summary>
    private static Layout H06()
    {
        Layout room = Dark("dslu_h06", 1, 1);
        room.Cave(new[] { (4, 19), (18, 19), (22, 17), (23, 11), (34, 9), (35, 5), (52, 5), (56, 7), (63, 7) }, new[] { (4, 24), (14, 28), (30, 30), (46, 24), (56, 16), (63, 12) });
        // The weir itself, in two steps, with a bite out of the lower one.
        room.Block(18, 17, 22, 21).Block(30, 9, 34, 13);
        Through(room, 18, 19, 22, 21);
        Through(room, 30, 10, 34, 11);
        CableCanopy.Stay(room, 48, 5, 40, 28, 3);
        Through(room, 44, 6, 50, 9);
        room.Block(36, 17, 42, 18);
        room.WaterLevel = 6;
        CableCanopy.Rope(room, 25, 10, 25);
        CableCanopy.Rope(room, 35, 5, 16);
        CableCanopy.Rope(room, 38, 19, 25);
        CableCanopy.Rope(room, 52, 5, 18);
        Exit(room, "DSLU_H05", 4, 19, -1, 0);
        Exit(room, GateName(SluiceRootGate), 63, 7, 1, 0);
        Den(room, 28, 10, 0, -1);
        Spear(room, 32, 14);
        room.Fruit((10, 24), (28, 26), (36, 24), (56, 12), (42, 12));
        for (int x = 19; x <= 21; x++) room.Falls.Add((x + 4, 23));
        room.Sluice(-1, 8);
        Weathered(room, 3);
        room.Way(2, (16, 18), (13, 11), (22, 10));
        return room;
    }
}
