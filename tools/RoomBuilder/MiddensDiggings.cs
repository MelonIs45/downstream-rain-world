using System;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The diggings: where the scavengers mine the heaps for what is worth having. Open sky, big steps and big machines, over the east end of the Middens.
///   E08 adit up from the landfall, E01 terraces, E02 hoist, E04 spoil, E06 the digger. E03 riddles and E05 tailings are the way through the middle, and E07 is where they keep the best of it.
/// </summary>
internal static partial class Middens
{
    /// <summary>Open ground under the sky, as a line of points. Two points side by side make a step.</summary>
    internal static Layout Land(string name, int across, int up, params (int X, int Y)[] ground)
    {
        Layout room = Screens(name, across, up);
        room.OpenBorder = true;
        for (int x = 0; x < room.Width; x++) WestWall.Open(room, x, Layout.Along(ground, x), x, room.Height - 1);
        return room;
    }

    /// <summary>Whatever this adds is a machine, and is drawn in metal rather than rubbish.</summary>
    internal static void Iron(Layout room, Action build)
    {
        var before = (bool[,])room.Solid.Clone();
        build();
        for (int x = 0; x < room.Width; x++)
            for (int y = 0; y < room.Height; y++)
                if (room.Solid[x, y] && !before[x, y]) room.Cable[x, y] = true;
    }

    internal static void Loop(Layout room, int x, int y, int radius, int thick, Func<int, int, bool>? keep = null) => CableCanopy.Ring(room, x, y, radius, thick, keep);

    /// <summary>Terraces: they have dug down in steps, and at the bottom is something too big to lift out.</summary>
    private static Layout E01()
    {
        Layout room = Land("dmid_e01", 2, 2, (0, 70), (3, 70), (4, 57), (17, 57), (18, 47), (31, 47), (32, 40), (41, 39), (42, 25), (50, 24), (54, 11), (84, 11), (96, 21), (110, 24), (111, 35), (121, 37), (122, 49), (131, 50), (132, 64), (135, 64));
        // Each step has a different way up it: a ladder, a tunnel behind the face, props, and a road.
        CableCanopy.Rope(room, 19, 47, 60);
        room.Way(3, (30, 43), (24, 43), (26, 40), (33, 40)).Tunnel(24, 44, 24, 46).Platform(24, 24, 46);
        Pole(room, 24, 42, 48);
        Scaffold(room, new[] { 44, 49 }, 26, 29, 34);
        CableCanopy.Rope(room, 42, 25, 40);
        CableCanopy.Rope(room, 53, 12, 27);
        // A wheel as big as a house, half out of the ground.
        Iron(room, () =>
        {
            Loop(room, 68, 12, 13, 3, (x, y) => !(x > 74 && y > 14 && y < 20) && !(x < 60 && y < 16));
            WestWall.Disc(room, room.Solid, 68, 12, 3);
            room.Block(67, 15, 69, 23);
        });
        CableCanopy.Rope(room, 64, 12, 21);
        CableCanopy.Rope(room, 72, 12, 21);
        CableCanopy.Rope(room, 83, 12, 27);
        // The crane that did the lifting, astride the road. The last load never came down. Its mast is smooth, so the top is only for someone with a rope.
        Iron(room, () =>
        {
            room.Block(103, 31, 106, 60).Block(101, 31, 108, 32).Block(61, 61, 114, 62).Block(110, 57, 114, 60).Block(103, 63, 106, 66);
            for (int i = 0; i < 8; i++) room.Block(95 + i, 53 + i, 96 + i, 53 + i);
            room.Block(64, 47, 73, 55).Block(65, 46, 72, 46).Carve(66, 49, 71, 54).Carve(67, 55, 70, 55);
        });
        Pole(room, 68, 49, 60);
        CableCanopy.Rope(room, 102, 23, 30);
        CableCanopy.Rope(room, 107, 24, 30);
        // The hole they gave up on, under the road.
        room.Way(4, (96, 14), (108, 13)).Way(2, (86, 12), (96, 14)).Way(2, (108, 14), (114, 20), (113, 34));
        Pole(room, 113, 21, 37);
        Scaffold(room, new[] { 113, 119 }, 37, 41, 45, 49);
        Exit(room, "DMID_E02", 4, 57, -1, 0);
        Exit(room, "DMID_E03", 131, 50, 1, 0);
        Drop(room, "DMID_E08", 58, 11);
        Drop(room, "DMID_A02", 82, 11);
        Den(room, 102, 13, 0, -1);
        Spear(room, 36, 41);
        Spear(room, 104, 14);
        Gear(room, "TetherSpool", 106, 14);
        room.Fruit((99, 15), (105, 15), (66, 19), (70, 19), (25, 43));
        room.Hearth(60, 11, 2);
        Weathered(room, 3);
        return room;
    }

    /// <summary>Hoist: a bucket on a chain in a shaft. It stopped halfway, which is as good as a floor.</summary>
    private static Layout E02(bool down = false)
    {
        Layout room = Screens(down ? "dmid_e02down" : "dmid_e02", 1, 2);
        room.Chimney(new[] { (8, 20), (16, 16), (26, 22), (40, 20), (54, 24), (62, 20), (70, 22) }, new[] { (8, 44), (14, 50), (26, 46), (40, 48), (54, 44), (70, 47) });
        room.Way(5, (44, 9), (61, 8)).Way(5, (44, 61), (61, 62)).Way(5, (10, 22), (20, 20)).Way(4, (8, 33), (10, 24)).Way(4, (8, 33), (22, 42));
        // The shaft is timbered where the screens meet.
        room.Block(18, 31, 27, 32).Block(43, 32, 50, 34).Block(18, 29, 23, 30);
        Iron(room, () =>
        {
            // For the Heir the chain has gone. It turned over as it dropped, and jammed a little lower down. The weight went up to the wheel.
            if (down) room.Block(29, 22, 41, 31);
            else room.Block(29, 32, 41, 41);
            room.Solid[29, 32] = room.Solid[41, 32] = false;
            // The wheel it hangs from, and the weight on the other end.
            Loop(room, 35, 66, 4, 2);
            if (down) room.Block(41, 57, 43, 64);
            else room.Block(44, 48, 46, 55);
        });
        if (down)
        {
            room.Fill(room.Solid, 32, 22, 38, 28, false);
            room.Fill(room.Solid, 29, 22, 31, 24, false);
        }
        else
        {
            room.Fill(room.Solid, 32, 35, 38, 41, false);
            room.Fill(room.Solid, 39, 35, 41, 38, false);
        }
        Pole(room, 35, down ? 40 : 35, 61);
        Pole(room, 28, 14, 46);
        Pole(room, 42, 20, 46);
        if (!down) Pole(room, 45, 56, 66);
        Pole(room, 24, 9, 28);
        room.Block(9, 38, 9, 39);
        Pole(room, 10, 27, 42);
        Rail(room, 26, 44, 52);
        Pole(room, 27, 52, 62);
        Pole(room, 40, 58, 70);
        room.Ledge(24, 47, 29, 48);
        Exit(room, "DMID_E01", 63, 8, 1, 0);
        Exit(room, "DMID_E04", 63, 62, 1, 0);
        Den(room, 40, 8, 0, -1);
        Spear(room, 34, down ? 32 : 35);
        Gear(room, "ClingResin", 12, 24);
        room.Fruit((12, 26), (46, 20), (26, 56), (54, 65), (36, 20));
        Weathered(room, 3);
        room.Way(2, (12, 26), (8, 30));
        return room;
    }

    /// <summary>Riddles: two great sieves, tipped to shake the rubbish down, and the bins under them with everything sorted.</summary>
    private static Layout E03()
    {
        Layout room = Land("dmid_e03", 2, 1, (0, 27), (3, 27), (4, 14), (20, 13), (30, 9), (104, 9), (112, 12), (124, 24), (131, 25), (132, 35), (135, 35));
        void Riddle(int left, int from, int right, int to, params int[] holes)
        {
            for (int x = left; x <= right; x++)
            {
                int top = (int)Math.Round(from + (to - from) * (x - left) / (double)(right - left));
                if (Array.IndexOf(holes, x) < 0) room.Block(x, top - 1, x, top);
            }
        }
        Iron(room, () =>
        {
            Riddle(22, 31, 62, 17, 32, 33, 47, 48, 49);
            Riddle(76, 19, 112, 29, 88, 89, 101);
            // What they stand on, and what shook them.
            room.Block(23, 10, 25, 29).Block(38, 9, 39, 24).Block(61, 14, 63, 16).Block(77, 9, 78, 18).Block(107, 10, 109, 26).Block(26, 18, 29, 21);
        });
        room.Tunnel(23, 12, 25, 13).Tunnel(38, 11, 39, 12).Tunnel(77, 9, 78, 10).Tunnel(107, 11, 109, 12);
        // Bins, and what they hold, in every size.
        room.Block(52, 9, 53, 13).Block(40, 9, 45, 10).Block(46, 9, 51, 9);
        room.Block(62, 9, 71, 14).Block(68, 15, 69, 20).Block(84, 9, 85, 14).Block(86, 9, 91, 11).Block(97, 9, 98, 17).Block(92, 9, 93, 9);
        // A hole knocked through the end of the bin.
        room.Tunnel(68, 16, 69, 17);
        room.Fill(room.Backing, 68, 16, 69, 17);
        CableCanopy.Rope(room, 20, 13, 30);
        CableCanopy.Rope(room, 36, 10, 24);
        CableCanopy.Rope(room, 55, 10, 24);
        CableCanopy.Rope(room, 61, 10, 25);
        CableCanopy.Rope(room, 73, 10, 27);
        CableCanopy.Rope(room, 95, 10, 25);
        CableCanopy.Rope(room, 48, 10, 25);
        CableCanopy.Rope(room, 82, 10, 17);
        CableCanopy.Rope(room, 100, 10, 24);
        Exit(room, "DMID_E01", 4, 14, -1, 0);
        Exit(room, "DMID_E05", 131, 25, 1, 0);
        Drop(room, "DMID_B01", 60, 9);
        Den(room, 101, 9, 0, -1);
        Spear(room, 43, 11);
        Gear(room, "TetherSpool", 88, 12);
        room.Fruit((30, 20), (42, 16), (58, 12), (80, 14), (104, 18));
        room.Hearth(76, 9, 2);
        Weathered(room, 2);
        return room;
    }

    /// <summary>Spoil: what was left over, in cones as steep as it will lie, and the arm that tipped it.</summary>
    private static Layout E04()
    {
        Layout room = Land("dmid_e04", 2, 1, (0, 24), (3, 24), (4, 9), (12, 9), (27, 24), (30, 24), (42, 10), (50, 8), (58, 14), (64, 14), (76, 7), (86, 8), (104, 27), (107, 27), (118, 15), (131, 16), (132, 30), (135, 30));
        Iron(room, () =>
        {
            Slab(room, 44, 22, 84, 34, 3);
            room.Block(56, 14, 60, 25).Block(80, 28, 84, 31);
        });
        // Under the leg of it, or up the back and over.
        room.Tunnel(56, 14, 60, 14);
        Pole(room, 82, 14, 27);
        CableCanopy.Rope(room, 86, 9, 36);
        CableCanopy.Rope(room, 47, 9, 20);
        CableCanopy.Rope(room, 63, 14, 25);
        Exit(room, "DMID_E02", 4, 9, -1, 0);
        Exit(room, "DMID_E06", 131, 16, 1, 0);
        Den(room, 78, 7, 0, -1);
        Spear(room, 28, 25);
        Gear(room, "SailSeed", 105, 28);
        Weathered(room, 3);
        // Through the cones as well as over them.
        room.Way(2, (13, 9), (24, 13), (40, 10)).Way(3, (24, 13), (29, 13)).Way(2, (90, 9), (104, 13), (117, 15)).Way(3, (100, 12), (106, 13));
        room.Fruit((26, 14), (103, 14), (53, 17), (73, 24));
        Burrow(room, 28, 14);
        return room;
    }

    /// <summary>Tailings: a pond of what they washed the dirt off with. The dredger went down at its moorings.</summary>
    private static Layout E05(bool down = false)
    {
        Layout room = Land(down ? "dmid_e05down" : "dmid_e05", 2, 1, (0, 30), (3, 30), (4, 16), (17, 16), (30, 7), (44, 4), (74, 5), (92, 8), (101, 17), (131, 18), (132, 32), (135, 32));
        // The dam has gone by the Heir's time and most of the pond with it, so the loose things sit on the bottom.
        room.WaterLevel = down ? 6 : 12;
        int fell = down ? 4 : 0;
        Iron(room, () =>
        {
            // The dredger, nose down, with its deckhouse still dry.
            Slab(room, 56, 6, 84, 19, 3);
            room.Block(68, 13, 69, 23).Block(62, 23, 80, 24).Block(79, 20, 80, 22).Block(74, 25, 76, 29);
            // Pontoons, loose.
            if (down) Slab(room, 24, 13, 30, 9, 2);
            else room.Block(24, 11, 29, 13);
            room.Block(36, 10 - fell, 45, 12 - fell).Block(48, 11 - fell, 51, 13 - fell);
            // The pump house, on its legs.
            room.Block(100, 28, 116, 37);
            room.Block(101, 18, 102, 21).Block(113, 25, 114, 27).Block(100, 26, 103, 27);
        });
        room.Fill(room.Solid, 72, 22, 75, 22, false);
        // Holed, which is why it is down there, and the way past it.
        room.Fill(room.Solid, 58, 7, 67, 9, false);
        CableCanopy.Rope(room, 61, 11, 27);
        CableCanopy.Rope(room, 82, 19, 27);
        CableCanopy.Rope(room, 92, 9, 22);
        Pole(room, 54, 5, 20);
        WestWall.Chute(room, "DMID_E06", 108, 28, 17);
        Exit(room, "DMID_E07", 131, 18, 1, 0);
        Exit(room, "DMID_E03", 4, 16, -1, 0);
        Den(room, 48, 4, 0, -1);
        Spear(room, 74, 21);
        room.Fruit((73, 20), (112, 24), (105, 24));
        Gear(room, "TetherSpool", 40, 13 - fell);
        Weathered(room, 2);
        return room;
    }

    /// <summary>The digger: a wheel of buckets on an arm, and a cab behind it with more rooms in it than some camps. It ate its way to here and stopped.</summary>
    private static Layout E06()
    {
        Layout room = Land("dmid_e06", 2, 2, (0, 66), (3, 66), (4, 52), (12, 52), (24, 40), (30, 32), (46, 32), (54, 33), (80, 34), (86, 37), (120, 37), (131, 39), (132, 54), (135, 54));
        Iron(room, () =>
        {
            const int X = 37, Y = 54;
            Loop(room, X, Y, 15, 3, (x, y) => !(x > 47 && y > 44 && y < 50) && !(x > 33 && x < 40 && y > 60) && !(x < 28 && y > 57 && y < 63));
            // Buckets round the rim, some of them gone.
            foreach ((int x, int y) in new[] { (52, 60), (46, 67), (26, 67), (20, 51), (53, 52), (44, 38) }) room.Block(x - 1, y - 1, x + 1, y + 1);
            WestWall.Disc(room, room.Solid, X, Y, 4);
            room.Block(X - 11, Y, X - 5, Y + 1).Block(X, Y - 12, X + 1, Y - 5);
            // The arm.
            Slab(room, 41, 55, 92, 65, 3);
            room.Block(84, 61, 86, 72).Block(80, 72, 90, 73);
            // The cab, on tracks sunk in the ground.
            room.Block(88, 38, 124, 41).Block(125, 38, 126, 40).Block(127, 38, 128, 39).Block(92, 42, 120, 66);
            room.Block(121, 58, 131, 60).Block(127, 52, 131, 57);
        });
        room.Fill(room.Solid, 95, 44, 105, 50, false);
        room.Fill(room.Solid, 108, 44, 117, 54, false);
        room.Fill(room.Solid, 95, 54, 105, 63, false);
        room.Fill(room.Solid, 108, 58, 117, 63, false);
        room.Fill(room.Backing, 92, 42, 120, 66);
        room.Carve(106, 44, 107, 47).Carve(106, 59, 107, 61).Carve(112, 55, 113, 57).Carve(97, 51, 98, 53).Carve(118, 44, 120, 47).Carve(118, 60, 120, 62).Carve(92, 44, 94, 46).Carve(100, 64, 101, 66);
        Pole(room, 98, 44, 57);
        Pole(room, 113, 44, 61);
        Pole(room, 101, 59, 69);
        CableCanopy.Rope(room, 43, 36, 50);
        CableCanopy.Rope(room, 31, 36, 52);
        CableCanopy.Rope(room, 60, 38, 56);
        Pole(room, 36, 59, 72);
        Pole(room, 18, 47, 64);
        // Up out of the crook of the arm, on to the rim.
        Pole(room, 53, 59, 70);
        Pole(room, 120, 20, 25);
        Pole(room, 118, 25, 28);
        CableCanopy.Rope(room, 87, 38, 60);
        CableCanopy.Rope(room, 126, 39, 50);
        // The old workings it broke into, under the ground.
        room.Way(6, (18, 12), (34, 9), (48, 12)).Way(5, (48, 12), (62, 22), (76, 23)).Way(6, (76, 23), (96, 14), (112, 14)).Way(4, (18, 12), (12, 20), (18, 26)).Way(4, (18, 26), (34, 25)).Way(3, (112, 14), (122, 22), (116, 29));
        room.Tunnel(33, 28, 33, 31).Platform(33, 33, 31);
        Pole(room, 33, 25, 37);
        room.Tunnel(74, 28, 74, 33).Platform(74, 74, 33);
        Pole(room, 74, 23, 39);
        room.Block(66, 23, 68, 24).Block(38, 9, 42, 10).Block(90, 14, 93, 18);
        CableCanopy.Rope(room, 96, 15, 19);
        Exit(room, "DMID_E04", 4, 52, -1, 0);
        Exit(room, "DMID_H01", 131, 39, 1, 0);
        Drop(room, "DMID_E05", 108, 14);
        Den(room, 20, 12, 0, -1);
        Den(room, 116, 30, -1, 0);
        room.Door(PipeKind.ScavengerHole, "", 30, 25, 0, -1);
        Spear(room, 110, 44);
        Spear(room, 32, 25);
        Gear(room, "TetherSpool", 97, 44);
        Gear(room, "SailSeed", 85, 74);
        room.Fruit((112, 50), (96, 60), (111, 60), (26, 28), (56, 21), (102, 18), (70, 56));
        room.Hearth(62, 38, 1);
        room.Hearth(103, 44, 2);
        Weathered(room, 3);
        return room;
    }

    /// <summary>Hoard: they keep what they like best up here, and they count it.</summary>
    private static Layout E07()
    {
        Layout room = Screens("dmid_e07", 1, 1);
        room.Way(5, (6, 14), (18, 13)).Cave(new[] { (18, 13), (24, 10), (46, 10), (54, 14), (58, 15) }, new[] { (18, 18), (22, 25), (34, 30), (48, 28), (58, 21) });
        room.Way(5, (58, 15), (61, 15));
        // Shelves, propped on whatever was the right height.
        room.Block(28, 10, 31, 17).Ledge(24, 18, 32, 18).Block(42, 10, 44, 12).Block(38, 21, 50, 22).Block(48, 17, 49, 20);
        CableCanopy.Rope(room, 35, 11, 27);
        CableCanopy.Rope(room, 53, 14, 24);
        Exit(room, "DMID_E05", 4, 14, -1, 0);
        Exit(room, "DMID_S03", 63, 15, 1, 0);
        room.Door(PipeKind.ScavengerHole, "", 50, 12, 0, -1);
        foreach ((int x, int y) in new[] { (26, 19), (29, 16), (43, 13), (46, 23) }) Spear(room, x, y);
        Gear(room, "TetherSpool", 40, 23);
        Gear(room, "ClingResin", 31, 19);
        room.Fruit((37, 24), (12, 16));
        room.Painting(42, 14, 3);
        room.Hearth(34, 10, 1);
        room.Hearth(47, 11, 2);
        Weathered(room, 3);
        room.Way(2, (20, 24), (12, 27), (8, 20), (10, 16));
        return room;
    }

    /// <summary>Adit: the way they carry it out, held up with whatever was to hand.</summary>
    private static Layout E08()
    {
        Layout room = Screens("dmid_e08", 1, 1);
        room.Underground = true;
        room.Way(5, (61, 7), (48, 8), (38, 14), (24, 13)).Way(4, (24, 13), (12, 19), (14, 27)).Way(5, (14, 27), (30, 26), (44, 28)).Carve(47, 26, 49, 33);
        room.Way(4, (42, 28), (48, 27)).Way(4, (30, 6), (42, 6)).Way(2, (24, 12), (30, 7)).Way(2, (42, 6), (48, 9));
        // Props.
        Pole(room, 48, 27, 33);
        CableCanopy.Rope(room, 12, 19, 30);
        CableCanopy.Rope(room, 28, 13, 17);
        CableCanopy.Rope(room, 36, 26, 30);
        CableCanopy.Rope(room, 54, 8, 12);
        room.Block(20, 13, 21, 14).Block(34, 26, 34, 27);
        // A bare shaft with something worth having at the top. Spears, rope or resin will all do it.
        room.Way(3, (59, 10), (57, 17), (58, 23)).Fruit((58, 22));
        Exit(room, "DMID_A01", 63, 7, 1, 0);
        Exit(room, "DMID_E01", 48, 33, 0, 1);
        Den(room, 32, 6, 0, -1);
        Spear(room, 40, 6);
        room.Fruit((34, 16), (20, 29), (36, 8), (57, 10));
        Weathered(room, 2);
        room.Way(2, (31, 14), (34, 21), (28, 25));
        Pole(room, 34, 15, 22);
        return room;
    }
}
