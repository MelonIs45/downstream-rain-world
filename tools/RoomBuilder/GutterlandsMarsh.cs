using System;
using static Downstream.RoomBuilder.Middens;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The marsh: the lowest ground there is, where everything that runs off the rest of the region stops. The great sluice decides how much of it is water.
///   G01 reeds, G02 the raft, G03 the snag and G04 the swallet, where it all goes underground. From there G05 leads back up to the settling tank, and G06 and G07 on into the drains.
/// </summary>
internal static partial class Gutterlands
{
    /// <summary>A half-drowned post. Things are tied to some of them.</summary>
    private static void Post(Layout room, int x, int near, int top) => CableCanopy.Rope(room, x, near, top);

    /// <summary>Reeds: hummocks and open water, and a wall somebody built to keep the two apart.</summary>
    private static Layout G01()
    {
        Layout room = Land("dgut_g01", 2, 1, (0, 37), (16, 37), (17, 12), (24, 11), (32, 5), (42, 6), (48, 11), (55, 12), (62, 7), (76, 5), (82, 10), (86, 11), (92, 5), (104, 4), (112, 9), (118, 13), (131, 13), (132, 27), (135, 27));
        room.WaterLevel = 9;
        room.Carve(4, 12, 16, 17).Carve(10, 18, 12, 33).Carve(4, 15, 9, 20);
        Pole(room, 11, 12, 33);
        room.Block(13, 26, 15, 27);
        // The wall. It kept the water out of here once, then in, and now it doesn't do either.
        room.Block(58, 5, 61, 17).Block(62, 5, 63, 9).Block(96, 4, 98, 12).Block(99, 4, 101, 8);
        Slab(room, 72, 9, 80, 14, 8);
        Slab(room, 80, 14, 85, 10, 4);
        room.Tunnel(56, 11, 57, 12);
        Through(room, 58, 11, 61, 12);
        // Planks somebody laid from tuft to tuft, before the tufts moved.
        Post(room, 28, 9, 16);
        Post(room, 37, 5, 20);
        Post(room, 45, 9, 15);
        Post(room, 74, 13, 23);
        Post(room, 90, 6, 17);
        Post(room, 107, 6, 19);
        room.Platform(36, 40, 14).Platform(88, 91, 13);
        Exit(room, "DGUT_F08", 11, 33, 0, 1);
        Exit(room, "DGUT_G02", 131, 13, 1, 0);
        Drop(room, "DGUT_G05", 20, 12);
        Den(room, 40, 6, 0, -1);
        Den(room, 93, 5, 0, -1);
        Spear(room, 60, 18);
        Gear(room, "TetherSpool", 6, 15);
        room.Fruit((14, 15), (7, 18), (60, 12));
        room.Sluice(-1, 14);
        Weathered(room, 3);
        room.Way(4, (108, 4), (116, 5)).Way(2, (102, 4), (108, 4)).Way(2, (116, 5), (124, 8), (126, 12));
        room.Fruit((113, 7));
        return room;
    }

    /// <summary>The raft: years of rubbish, floated together in the slack water until grass grew on it. It looks like land.</summary>
    private static Layout G02()
    {
        Layout room = Land("dgut_g02", 2, 1, (0, 27), (3, 27), (4, 13), (12, 13), (18, 7), (30, 4), (92, 4), (104, 7), (110, 12), (131, 13), (132, 26), (135, 26));
        room.WaterLevel = 10;
        // Thick in the middle and ragged at the edges, with nothing under it but water.
        foreach ((int from, int to, int bottom, int top) in new[] { (30, 33, 10, 11), (34, 39, 9, 12), (40, 46, 8, 13), (47, 50, 8, 15), (51, 58, 8, 14), (59, 63, 9, 13), (64, 69, 8, 12), (70, 76, 9, 15), (77, 83, 9, 13), (84, 87, 10, 12) }) room.Block(from, bottom, to, top);
        room.Block(50, 4, 51, 5).Block(72, 4, 75, 6).Block(38, 4, 39, 5);
        Iron(room, () =>
        {
            // The hull it all caught on, and a mast.
            Slab(room, 52, 14, 66, 21, 2);
            room.Block(65, 13, 66, 19).Block(73, 24, 81, 24);
        });
        room.Tunnel(65, 13, 66, 14);
        Post(room, 23, 7, 18);
        Post(room, 45, 14, 22);
        Pole(room, 77, 16, 23);
        Post(room, 70, 13, 25);
        Post(room, 95, 6, 19);
        Post(room, 100, 7, 15);
        room.Block(20, 14, 26, 14).Block(97, 13, 103, 13);
        room.Block(116, 11, 118, 20).Block(119, 11, 121, 16);
        Through(room, 116, 14, 121, 15);
        Exit(room, "DGUT_G01", 4, 13, -1, 0);
        Drop(room, "DGUT_G03", 126, 13);
        Den(room, 62, 4, 0, -1);
        Den(room, 90, 4, 0, -1);
        Spear(room, 72, 16);
        Gear(room, "SailSeed", 117, 21);
        Gear(room, "TetherSpool", 48, 16);
        room.Sluice(-1, 12);
        Weathered(room, 2);
        // Something has been living in it.
        room.Way(2, (41, 10), (55, 10)).Way(3, (52, 10), (57, 10)).Tunnel(44, 7, 44, 9).Tunnel(54, 13, 54, 14).Platform(54, 54, 14);
        room.Fruit((55, 11), (60, 16), (78, 20));
        return room;
    }

    /// <summary>The snag: one dead tree, the only one, standing in a hollow. Its roots are holding up more than it is.</summary>
    private static Layout G03()
    {
        Layout room = Screens("dgut_g03", 1, 1);
        room.Cave(new[] { (4, 10), (12, 9), (20, 5), (30, 6), (44, 5), (54, 9), (62, 11) }, new[] { (4, 15), (12, 25), (22, 31), (48, 32), (58, 25), (62, 16) });
        room.WaterLevel = 7;
        // Trunk and roots.
        CableCanopy.Stay(room, 31, 5, 33, 16, 4);
        CableCanopy.Stay(room, 33, 16, 29, 25, 3);
        CableCanopy.Stay(room, 24, 6, 31, 12, 2);
        CableCanopy.Stay(room, 42, 6, 35, 12, 2);
        CableCanopy.Stay(room, 37, 17, 43, 24, 2);
        Slab(room, 16, 24, 30, 21, 2);
        Slab(room, 43, 24, 45, 25, 2);
        Slab(room, 20, 15, 31, 18, 2);
        for (int x = 0; x < room.Width; x++) for (int y = 0; y < room.Height; y++) room.Cable[x, y] = false;
        CableCanopy.Rope(room, 18, 5, 21);
        CableCanopy.Rope(room, 38, 7, 13);
        CableCanopy.Rope(room, 46, 6, 22);
        CableCanopy.Rope(room, 27, 7, 13);
        Pole(room, 40, 25, 31);
        room.Carve(45, 30, 47, 33);
        Pole(room, 46, 24, 33);
        // A bare shaft with something worth having at the top. Spears, rope or resin will all do it.
        room.Way(3, (9, 22), (10, 33)).Fruit((10, 32));
        Exit(room, "DGUT_G02", 46, 33, 0, 1);
        Exit(room, "DGUT_G04", 4, 10, -1, 0);
        Den(room, 61, 11, 1, 0);
        Spear(room, 22, 25);
        Gear(room, "ClingResin", 25, 18);
        room.Fruit((14, 20), (24, 28), (34, 28), (54, 22), (28, 12), (49, 25));
        room.Sluice(-1, 12);
        Weathered(room, 3);
        room.Way(2, (13, 8), (18, 4), (30, 4), (46, 4));
        return room;
    }

    /// <summary>The swallet: the ground gave way here, and the marsh has been pouring into the hole since.</summary>
    private static Layout G04()
    {
        Layout room = Screens("dgut_g04", 1, 2);
        room.Chimney(new[] { (6, 20), (14, 15), (26, 19), (38, 24), (46, 18), (56, 14), (68, 16) }, new[] { (6, 46), (14, 52), (26, 49), (38, 45), (46, 50), (56, 54), (68, 50) });
        room.Way(5, (50, 57), (61, 57)).Way(5, (18, 55), (6, 54)).Way(5, (18, 8), (6, 9));
        room.WaterLevel = 8;
        // What went in with it. Every slab came to rest on the last one.
        Slab(room, 14, 51, 27, 47, 3);
        Slab(room, 37, 50, 53, 54, 3);
        Slab(room, 24, 42, 40, 38, 4);
        Slab(room, 40, 30, 49, 34, 3);
        Slab(room, 16, 26, 31, 29, 3);
        Slab(room, 34, 20, 53, 16, 3);
        room.Block(24, 6, 29, 12).Block(30, 6, 33, 9).Block(41, 33, 46, 38);
        room.Block(28, 45, 29, 46).Block(19, 36, 27, 37);
        Pole(room, 32, 40, 62);
        Pole(room, 39, 21, 33);
        Pole(room, 21, 13, 23);
        Pole(room, 28, 13, 26);
        Pole(room, 44, 7, 15);
        Pole(room, 36, 6, 17);
        Exit(room, "DGUT_G03", 63, 57, 1, 0);
        Exit(room, "DGUT_G05", 4, 54, -1, 0);
        Exit(room, "DGUT_G06", 4, 9, -1, 0);
        Den(room, 14, 9, 0, -1);
        Pole(room, 11, 31, 42);
        Spear(room, 44, 39);
        Gear(room, "TetherSpool", 20, 28);
        room.Fruit((56, 60), (12, 58), (24, 62), (42, 62), (36, 28), (24, 32), (44, 24));
        for (int x = 34; x <= 36; x++) room.Falls.Add((x, 52));
        Weathered(room, 3);
        room.Way(2, (48, 28), (55, 34), (57, 46), (54, 53)).Way(2, (18, 24), (11, 30), (12, 42), (15, 50));
        return room;
    }

    /// <summary>Siltway: what the tank lets out when it is too full. Mud has taken half of it.</summary>
    private static Layout G05()
    {
        Layout room = Screens("dgut_g05", 1, 1);
        room.Way(5, (6, 22), (18, 20)).Way(6, (18, 20), (26, 8), (38, 6)).Way(6, (38, 6), (46, 13), (54, 18)).Way(5, (54, 18), (61, 19)).Way(5, (32, 22), (44, 24)).Carve(43, 24, 45, 33).Carve(9, 24, 11, 33);
        room.WaterLevel = 11;
        room.Block(28, 7, 31, 8);
        Pole(room, 10, 22, 33);
        Pole(room, 44, 24, 33);
        Pole(room, 25, 8, 22);
        Pole(room, 43, 9, 16);
        Exit(room, "DGUT_A09", 10, 33, 0, 1);
        Exit(room, "DGUT_G01", 44, 33, 0, 1);
        Exit(room, "DGUT_G04", 63, 19, 1, 0);
        Den(room, 34, 6, 0, -1);
        Spear(room, 34, 22);
        room.Fruit((15, 25), (38, 27), (56, 22), (34, 11));
        room.Sluice(-1, 17);
        Weathered(room, 3);
        room.Way(2, (21, 23), (27, 25), (32, 23)).Way(2, (45, 24), (52, 26), (56, 22)).Way(2, (36, 21), (36, 15), (38, 12));
        Pole(room, 36, 8, 22);
        return room;
    }

    /// <summary>Silted pumps: two of them, up to the shoulders in mud. They worked until there was nothing left to pump.</summary>
    private static Layout G06()
    {
        Layout room = Dark("dgut_g06", 1, 1);
        room.Cave(new[] { (4, 9), (10, 9), (20, 13), (30, 7), (38, 6), (48, 12), (56, 10), (63, 10) }, new[] { (4, 14), (12, 24), (24, 29), (50, 28), (58, 20), (63, 15) });
        Iron(room, () =>
        {
            WestWall.Disc(room, room.Solid, 24, 13, 5);
            room.Block(22, 18, 25, 23).Block(16, 22, 21, 23);
            Loop(room, 44, 14, 6, 2, (x, y) => !(x < 40 && y > 14));
            room.Block(43, 20, 46, 28);
        });
        room.Block(25, 17, 37, 18);
        CableCanopy.Rope(room, 34, 7, 16);
        CableCanopy.Rope(room, 14, 10, 24);
        CableCanopy.Rope(room, 29, 9, 26);
        CableCanopy.Rope(room, 52, 11, 25);
        CableCanopy.Rope(room, 40, 19, 27);
        Exit(room, "DGUT_G04", 63, 10, 1, 0);
        Exit(room, "DGUT_G07", 4, 9, -1, 0);
        Spear(room, 24, 24);
        Gear(room, "TetherSpool", 44, 11);
        room.Fruit((10, 17), (32, 24), (48, 24), (57, 15), (18, 26));
        Weathered(room, 3);
        room.Way(2, (12, 8), (18, 5), (30, 5)).Way(2, (40, 5), (52, 5), (57, 9)).Tunnel(30, 5, 40, 6);
        Den(room, 46, 5, 0, -1);
        return room;
    }

    /// <summary>Low culvert: half full on a good day. There is a shelf along one side for the ones with dry feet.</summary>
    private static Layout G07()
    {
        Layout room = Dark("dgut_g07", 1, 1);
        room.Cave(new[] { (4, 13), (10, 13), (16, 5), (34, 4), (52, 6), (58, 14), (63, 14) }, new[] { (4, 18), (12, 22), (28, 20), (44, 23), (56, 21), (63, 19) });
        room.WaterLevel = 9;
        room.Block(10, 12, 27, 13).Block(30, 4, 33, 10).Block(34, 14, 46, 15).Block(34, 16, 36, 23).Block(47, 11, 49, 15);
        CableCanopy.Rope(room, 17, 5, 17);
        CableCanopy.Rope(room, 29, 5, 17);
        CableCanopy.Rope(room, 36, 5, 12);
        CableCanopy.Rope(room, 52, 6, 19);
        // A bare shaft with something worth having at the top. Spears, rope or resin will all do it.
        room.Carve(6, 17, 8, 31).Carve(9, 29, 13, 32).Fruit((12, 31));
        Exit(room, "DGUT_E06", 4, 13, -1, 0);
        Exit(room, "DGUT_G06", 63, 14, 1, 0);
        Den(room, 42, 5, 0, -1);
        Spear(room, 24, 14);
        room.Fruit((10, 18), (26, 17), (42, 19), (58, 18), (42, 10));
        room.Sluice(-1, 14);
        Weathered(room, 2);
        room.Way(2, (13, 21), (20, 27), (34, 28), (50, 27), (55, 20)).Way(3, (30, 28), (36, 28));
        return room;
    }
}
