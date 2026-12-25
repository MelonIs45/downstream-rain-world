using System;
using static Downstream.RoomBuilder.Middens;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The terraces: somebody's water gardens, over the west end. Green, open and full of fruit, and the first place anyone sees the sky from.
///   Up from the gatehouse by D01, the fish ladder, then D02 basins, D03 aqueduct, D04 the bowls, and down D08 to the pipeyard. D06 is the way along the bottom, and D05 the way under the aqueduct.
///   D07 is where the Forebear lived until the flood.
/// </summary>
internal static partial class Gutterlands
{
    /// <summary>Fish ladder: a stair for things that swim. Two flights, and the second one doubles back.</summary>
    private static Layout D01()
    {
        Layout room = Screens("dgut_d01", 1, 2);
        (int X, int Floor)[] lower = { (5, 7), (13, 9), (20, 10), (29, 13), (35, 14), (44, 16), (51, 17) }, upper = { (6, 34), (15, 33), (23, 31), (30, 30), (39, 27) };
        for (int i = 0; i < lower.Length; i++) room.Carve(lower[i].X, lower[i].Floor, i + 1 < lower.Length ? lower[i + 1].X - 1 : 63, lower[i].Floor + 7);
        for (int i = 0; i < upper.Length; i++) room.Carve(upper[i].X, upper[i].Floor, i + 1 < upper.Length ? upper[i + 1].X - 1 : 60, upper[i].Floor + 6 - i % 2);
        // Baffles, a tile proud of the pool above. The current took some of them.
        room.Block(13, 7, 13, 9).Block(20, 9, 20, 10).Block(35, 13, 35, 15).Block(51, 16, 51, 18).Block(23, 31, 23, 32).Block(39, 27, 39, 29).Block(40, 27, 41, 27).Block(40, 28, 40, 28);
        Rail(room, 54, 58, 27);
        // The turn at the end of the first flight.
        room.Carve(54, 24, 60, 27);
        CableCanopy.Rope(room, 58, 17, 31);
        // Out at the top, on to the lowest garden.
        room.Carve(6, 40, 11, 52);
        foreach ((int x, int floor) in new[] { (4, 53), (18, 51), (27, 48), (38, 50), (49, 54) })
            for (int i = x; i < (x == 49 ? 64 : x == 38 ? 49 : x == 27 ? 38 : x == 18 ? 27 : 18); i++) WestWall.Open(room, i, floor, i, 75);
        room.OpenBorder = true;
        room.Block(27, 48, 27, 49).Block(28, 48, 28, 48);
        Pole(room, 9, 34, 56);
        room.Block(6, 43, 7, 45).Block(10, 48, 11, 49).Block(10, 51, 11, 52).Block(10, 39, 11, 40).Platform(9, 9, 52);
        // A sluice gate, stuck half open over the last pool, with a way through each post.
        Iron(room, () => room.Block(23, 51, 24, 58).Block(41, 50, 42, 58).Block(22, 59, 43, 60).Block(30, 55, 35, 58));
        Through(room, 23, 51, 24, 52);
        Through(room, 41, 50, 42, 52);
        CableCanopy.Rope(room, 26, 51, 58);
        CableCanopy.Rope(room, 39, 50, 58);
        Drop(room, "DGUT_C01", 8, 7);
        Exit(room, "DGUT_D06", 63, 17, 1, 0);
        Exit(room, "DGUT_D02", 63, 54, 1, 0);
        Den(room, 33, 48, 0, -1);
        Spear(room, 32, 13);
        Gear(room, "TetherSpool", 26, 31);
        room.Fruit((10, 11), (24, 14), (48, 20), (34, 33), (19, 36), (33, 53));
        room.Falls.Add((39, 33));
        Weathered(room, 2);
        room.Way(2, (47, 32), (56, 36), (58, 43), (54, 52)).Platform(53, 54, 53);
        return room;
    }

    /// <summary>Basins: a hillside of ponds, each with a lip to hold the water in. Most have silted up.</summary>
    private static Layout D02()
    {
        Layout room = Land("dgut_d02", 2, 1, (0, 27), (3, 27), (4, 12), (9, 12), (12, 5), (27, 5), (30, 11), (33, 11), (36, 9), (50, 9), (53, 14), (57, 14), (60, 12), (76, 12), (81, 17), (84, 18), (87, 15), (98, 15), (106, 21), (110, 22), (113, 20), (131, 21), (132, 34), (135, 34));
        room.WaterLevel = 9;
        // Culverts from each to the next, wide enough for the gardener.
        Iron(room, () =>
        {
            // The boards that kept each pond at its height, and the pipe that filled them, which has come down across two.
            room.Block(31, 11, 32, 15).Block(82, 18, 83, 23);
            Slab(room, 58, 18, 82, 25, 6);
        });
        room.Way(2, (57, 15), (81, 22));
        // Down out of the end of the pipe, to the pocket that is left under it.
        room.Tunnel(81, 18, 81, 21);
        Loop(room, 118, 26, 5, 2, (x, y) => y > 19 && !(x < 116 && y < 27));
        CableCanopy.Rope(room, 46, 9, 22);
        CableCanopy.Rope(room, 92, 15, 29);
        CableCanopy.Rope(room, 100, 15, 25);
        Exit(room, "DGUT_D01", 4, 12, -1, 0);
        Exit(room, "DGUT_D03", 131, 21, 1, 0);
        Drop(room, "DGUT_D06", 74, 5);
        Den(room, 117, 20, 0, -1);
        Spear(room, 64, 12);
        Weathered(room, 3);
        room.Way(4, (62, 5), (74, 5)).Way(2, (28, 6), (44, 5), (62, 5)).Way(2, (74, 5), (86, 9), (98, 10), (108, 16));
        room.Way(4, (96, 9), (103, 10));
        room.Fruit((66, 7), (70, 7), (99, 11), (102, 12), (118, 28), (75, 16));
        Gear(room, "SailSeed", 118, 32);
        Burrow(room, 54, 6);
        Burrow(room, 107, 16);
        return room;
    }

    /// <summary>Aqueduct: it carried water over the valley on four arches. Three of them still stand.</summary>
    private static Layout D03()
    {
        Layout room = Land("dgut_d03", 2, 1, (0, 35), (3, 35), (4, 22), (13, 22), (15, 14), (24, 8), (38, 6), (52, 8), (70, 7), (88, 10), (100, 7), (112, 9), (120, 19), (131, 23), (132, 35), (135, 35));
        void Arch(int left, int right, int spring)
        {
            // Solid between the piers, but for a half circle.
            double middle = (left + right) / 2.0, half = (right - left) / 2.0 + 0.6;
            for (int x = left; x <= right; x++)
            {
                int under = spring + (int)Math.Round((21 - spring) * Math.Sqrt(Math.Max(0, 1 - (x - middle) * (x - middle) / (half * half))));
                room.Block(x, under, x, 25);
            }
        }
        room.Block(10, 14, 16, 25).Block(33, 5, 37, 25).Block(56, 5, 61, 25).Block(83, 7, 87, 25).Block(109, 7, 113, 21);
        Arch(17, 32, 13);
        Arch(38, 55, 11);
        Arch(62, 82, 12);
        room.Block(88, 20, 92, 25).Block(93, 22, 94, 25).Block(108, 17, 108, 23).Block(105, 20, 107, 23).Block(109, 21, 115, 23);
        // What came down.
        Slab(room, 92, 13, 104, 9, 4);
        room.Block(98, 12, 101, 14);
        // The channel along the top, covered over in places.
        room.Block(24, 28, 44, 29).Block(24, 26, 25, 27).Block(64, 26, 65, 27).Block(64, 28, 78, 29);
        room.Fill(room.Solid, 24, 26, 25, 27, false);
        room.Block(33, 26, 34, 27);
        room.Fill(room.Backing, 24, 26, 25, 27);
        Through(room, 33, 26, 34, 26);
        CableCanopy.Rope(room, 21, 10, 15);
        CableCanopy.Rope(room, 90, 10, 19);
        CableCanopy.Rope(room, 103, 10, 26);
        CableCanopy.Rope(room, 50, 26, 33);
        Exit(room, "DGUT_D02", 4, 22, -1, 0);
        Exit(room, "DGUT_D04", 131, 23, 1, 0);
        Drop(room, "DGUT_D05", 46, 7);
        Den(room, 74, 7, 0, -1);
        Spear(room, 72, 30);
        Gear(room, "TetherSpool", 40, 30);
        room.Fruit((24, 18), (47, 17), (74, 18), (30, 26), (70, 26), (91, 18));
        Weathered(room, 2);
        // Through the piers, and up inside one of them.
        Through(room, 33, 9, 37, 9);
        Through(room, 56, 9, 61, 9);
        Through(room, 83, 11, 87, 11);
        room.Tunnel(59, 9, 59, 25).Platform(59, 59, 25);
        Pole(room, 59, 9, 27);
        Through(room, 109, 10, 113, 10);
        room.Way(2, (113, 10), (120, 12), (125, 15), (125, 21));
        return room;
    }

    /// <summary>The bowls: the water ran over the lip of one into the next. The big one has cracked, and the small one never gets a drop.</summary>
    private static Layout D04()
    {
        Layout room = Land("dgut_d04", 2, 1, (0, 34), (3, 34), (4, 21), (14, 21), (17, 15), (26, 9), (44, 7), (92, 7), (108, 9), (118, 13), (131, 13), (132, 27), (135, 27));
        const int X = 60, Y = 33;
        Iron(room, () =>
        {
            Loop(room, X, Y, 19, 3, (x, y) => y <= 32 && !(x < 46 && y > 28));
            // What was put under it when it cracked.
            CableCanopy.Stay(room, 78, 6, 74, 21, 3);
            room.Block(56, 7, 64, 16).Block(53, 7, 67, 8).Block(54, 9, 66, 9);
            // The second, lower and off to one side, on a leg that leans.
            Loop(room, 97, 23, 9, 2, (x, y) => y <= 22);
            CableCanopy.Stay(room, 100, 6, 96, 15, 4);
        });
        room.Fill(room.Solid, 59, 8, 61, 16, false);
        room.Fill(room.Backing, 57, 8, 63, 16);
        Through(room, 56, 10, 58, 11);
        Through(room, 62, 10, 64, 11);
        Through(room, 96, 9, 103, 10);
        Through(room, 76, 7, 79, 8);
        Through(room, 67, 14, 69, 18);
        room.Block(59, 8, 61, 9);
        // Silt in the bottom of it, with a hole down the middle of the stem.
        room.Block(52, 17, 58, 18).Block(62, 17, 65, 17);
        Pole(room, 60, 10, 26);
        CableCanopy.Rope(room, 38, 8, 31);
        CableCanopy.Rope(room, 69, 8, 21);
        CableCanopy.Rope(room, 84, 8, 27);
        CableCanopy.Rope(room, 109, 9, 25);
        CableCanopy.Rope(room, 97, 15, 26);
        CableCanopy.Rope(room, 21, 13, 29);
        Exit(room, "DGUT_D03", 4, 21, -1, 0);
        Hatch(room, "DGUT_D08", 132, 13);
        Den(room, 78, 7, 0, -1);
        Spear(room, 54, 19);
        Gear(room, "SailSeed", 95, 16);
        room.Fruit((49, 15), (73, 16), (94, 11), (66, 14));
        room.Falls.Add((68, 16));
        room.Falls.Add((69, 16));
        Weathered(room, 3);
        room.Way(3, (28, 4), (42, 4)).Way(2, (20, 8), (28, 5)).Tunnel(20, 8, 20, 12).Platform(20, 20, 12);
        room.Fruit((34, 5));
        Burrow(room, 41, 4);
        return room;
    }

    /// <summary>Silt run: the old channel under the aqueduct, with an island of mud down the middle.</summary>
    private static Layout D05()
    {
        Layout room = Screens("dgut_d05", 1, 1);
        room.Cave(new[] { (4, 9), (12, 9), (18, 5), (48, 5), (55, 10), (63, 10) }, new[] { (4, 14), (14, 19), (24, 24), (42, 24), (54, 18), (63, 15) });
        room.WaterLevel = 7;
        room.Block(24, 5, 27, 8);
        foreach ((int x, int bottom, int top) in new[] { (24, 9, 11), (25, 9, 13), (26, 9, 14), (27, 9, 14), (28, 7, 15), (29, 7, 15), (30, 7, 16), (31, 7, 16), (32, 8, 16), (33, 9, 16), (34, 10, 15), (35, 10, 15), (36, 11, 14), (37, 11, 14), (38, 12, 13) }) room.Block(x, bottom, x, top);
        room.Carve(33, 25, 35, 33);
        Pole(room, 34, 17, 33);
        Pole(room, 44, 5, 21);
        Pole(room, 20, 6, 20);
        room.Block(48, 16, 51, 23);
        Exit(room, "DGUT_D03", 34, 33, 0, 1);
        Exit(room, "DGUT_D07", 4, 9, -1, 0);
        Exit(room, "DGUT_D08", 63, 10, 1, 0);
        Den(room, 40, 5, 0, -1);
        Spear(room, 30, 17);
        room.Fruit((12, 15), (30, 20), (38, 20), (56, 14), (48, 12));
        Weathered(room, 3);
        room.Way(2, (53, 11), (59, 21), (50, 27), (40, 24));
        return room;
    }

    /// <summary>Gauge house: a float in a well, as big as a room, that told somebody how much water there was. It says none.</summary>
    private static Layout D06()
    {
        Layout room = Screens("dgut_d06", 1, 1);
        room.Way(5, (6, 12), (18, 11)).Carve(17, 5, 38, 30).Carve(39, 8, 52, 13).Carve(39, 19, 56, 25).Way(5, (50, 9), (56, 14)).Carve(53, 13, 58, 25);
        room.WaterLevel = 6;
        Iron(room, () =>
        {
            Loop(room, 27, 11, 5, 5);
            room.Block(27, 17, 27, 17);
        });
        Pole(room, 27, 18, 30);
        // The scale it read against, and the walk round the top of the well.
        room.Block(17, 19, 21, 20).Block(37, 19, 41, 22).Block(33, 14, 35, 15).Block(17, 26, 19, 30);
        Pole(room, 36, 5, 13);
        Pole(room, 20, 6, 13);
        Pole(room, 56, 13, 24);
        room.Carve(47, 26, 49, 33);
        Pole(room, 48, 19, 33);
        Exit(room, "DGUT_D01", 4, 12, -1, 0);
        Exit(room, "DGUT_D02", 48, 33, 0, 1);
        room.Block(17, 9, 19, 10).Block(37, 5, 38, 7);
        Den(room, 46, 8, 0, -1);
        Spear(room, 44, 8);
        Gear(room, "TetherSpool", 44, 19);
        room.Fruit((10, 15), (22, 24), (36, 27), (46, 12), (52, 23));
        Weathered(room, 2);
        room.Way(2, (16, 21), (9, 23), (7, 16));
        Pole(room, 33, 16, 21);
        return room;
    }

    /// <summary>Burrow: four small round rooms, each big enough for one. The flood came in at the top and went out through the pantry.</summary>
    private static Layout D07()
    {
        Layout room = Screens("dgut_d07", 1, 1);
        foreach ((int x, int y, int radius) in new[] { (17, 23, 4), (28, 14, 5), (42, 24, 4), (15, 9, 3) })
            for (int up = -radius + 1; up <= radius; up++)
            {
                int half = (int)Math.Round(Math.Sqrt((radius + 0.4) * (radius + 0.4) - up * up));
                room.Carve(x - half, y + up, x + half, y + up);
            }
        // Straight through all of it, and it wasn't here before.
        room.Way(4, (46, 26), (54, 30)).Way(4, (42, 20), (31, 12)).Way(6, (31, 9), (44, 7)).Way(5, (44, 7), (61, 9));
        room.Block(38, 7, 40, 8).Block(51, 8, 52, 9);
        Exit(room, "DGUT_D05", 63, 9, 1, 0);
        Spear(room, 29, 11);
        Gear(room, "TetherSpool", 14, 21);
        room.Fruit((13, 10), (15, 11), (17, 10), (17, 26), (28, 18), (44, 27));
        Pole(room, 42, 11, 25);
        Weathered(room, 3);
        room.Way(2, (19, 21), (25, 17)).Way(2, (22, 24), (37, 25)).Way(2, (17, 9), (23, 11));
        return room;
    }

    /// <summary>Downspout: everything the gardens didn't want went down here. The elbow is wide enough to live in, and something does.</summary>
    private static Layout D08()
    {
        Layout room = Screens("dgut_d08", 1, 1);
        room.Way(6, (61, 25), (46, 24)).Way(8, (46, 24), (38, 21), (34, 14), (33, 8)).Carve(27, 6, 40, 13).Way(4, (6, 20), (16, 19), (26, 11)).Way(5, (52, 9), (59, 9)).Carve(40, 8, 50, 11);
        room.Block(39, 18, 41, 19).Block(50, 24, 52, 25).Block(46, 8, 47, 9);
        // Straps that held it to the wall.
        Pole(room, 36, 6, 25);
        Pole(room, 43, 21, 30);
        Pole(room, 18, 18, 22);
        Exit(room, "DGUT_D05", 4, 20, -1, 0);
        WestWall.Chute(room, "DGUT_D04", 61, 31, 25);
        Drop(room, "DGUT_B01", 30, 6);
        Den(room, 60, 9, 1, 0);
        Spear(room, 54, 9);
        room.Fruit((10, 23), (42, 27), (56, 29), (56, 12), (31, 11));
        Weathered(room, 3);
        room.Way(2, (57, 13), (58, 20), (55, 24)).Way(2, (12, 22), (18, 29), (34, 29), (42, 26));
        return room;
    }
}
