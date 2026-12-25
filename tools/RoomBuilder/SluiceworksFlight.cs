using static Downstream.RoomBuilder.Gutterlands;
using static Downstream.RoomBuilder.Middens;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The flight: how boats got up past the dam, out in the open and over the top of everything else.
///   E01 lower pound, off the gantry, then E02 the locks, E03 the dry dock and E04 the lift, or straight through the hill by E05.
///   E06 the basin, E07 the swing bridge and E08 the byewash lead round to the spillway on the far side.
/// </summary>
internal static partial class Sluiceworks
{
    /// <summary>Lower pound: a barge has gone down at its moorings. Over the deck, or through the hold.</summary>
    private static Layout E01()
    {
        Layout room = Land("dslu_e01", 2, 1, (0, 24), (3, 24), (4, 14), (21, 14), (22, 5), (98, 5), (99, 14), (131, 14), (132, 25), (135, 25));
        Iron(room, () =>
        {
            room.Block(36, 5, 82, 6).Block(33, 7, 36, 13).Block(31, 10, 32, 13).Block(81, 7, 84, 15);
            room.Block(37, 12, 51, 13).Block(59, 12, 80, 13);
            // The cabin, and a hatch cover nobody put back.
            room.Block(69, 18, 82, 19).Block(69, 16, 70, 17);
            Slab(room, 45, 14, 51, 17, 1);
        });
        room.Fill(room.Backing, 33, 7, 82, 17);
        Through(room, 33, 7, 36, 9);
        Through(room, 81, 14, 84, 15);
        room.Block(46, 7, 51, 8);
        room.WaterLevel = 10;
        // A mast with a yard on it, mooring posts, and the ladders up the side.
        Pole(room, 56, 7, 27);
        Rail(room, 48, 66, 25);
        CableCanopy.Rope(room, 23, 5, 18);
        CableCanopy.Rope(room, 97, 5, 18);
        CableCanopy.Rope(room, 28, 5, 20);
        CableCanopy.Rope(room, 90, 5, 21);
        room.Block(112, 14, 117, 18).Block(118, 14, 119, 15);
        Pole(room, 8, 14, 26);
        CableCanopy.Rope(room, 110, 14, 22);
        // The canal goes on into the hill.
        room.Way(4, (99, 5), (116, 5), (124, 8), (130, 8));
        Drop(room, "DSLU_A03", 13, 14);
        Exit(room, "DSLU_E02", 131, 14, 1, 0);
        Exit(room, "DSLU_E05", 131, 8, 1, 0);
        Den(room, 74, 7, 0, -1);
        Spear(room, 48, 9);
        Gear(room, "SailSeed", 114, 19);
        Gear(room, "TetherSpool", 76, 14);
        room.Fruit((44, 10), (70, 10), (110, 7), (104, 7), (76, 15));
        room.Sluice(-1, 13);
        Weathered(room, 2);
        return room;
    }

    /// <summary>The flight: three locks one above another, all of them empty. What water there is runs down over the gates.</summary>
    private static Layout E02()
    {
        Layout room = Land("dslu_e02", 3, 1, (0, 26), (3, 26), (4, 12), (15, 12), (16, 5), (40, 5), (41, 14), (45, 14), (46, 8), (76, 8), (77, 19), (81, 19), (82, 13), (116, 13), (117, 23), (121, 23), (122, 17), (156, 17), (157, 27), (199, 27), (200, 33), (203, 33));
        Iron(room, () =>
        {
            // Lock gates. The first is ajar, the second came off, and the third has never been opened since.
            room.Block(26, 5, 27, 15);
            Slab(room, 60, 9, 72, 18, 2);
            room.Block(142, 17, 143, 28);
            // A boat that was on its way up, and is still in there.
            Slab(room, 88, 17, 110, 21, 2);
            room.Block(88, 13, 89, 20).Block(108, 13, 109, 25).Block(97, 20, 104, 24);
        });
        room.Fill(room.Backing, 90, 13, 109, 24);
        Through(room, 26, 5, 27, 7);
        Through(room, 142, 17, 143, 19);
        Through(room, 88, 13, 89, 14);
        Through(room, 108, 13, 109, 15);
        Through(room, 98, 21, 103, 23);
        Through(room, 97, 21, 97, 23);
        // The keeper's house, up at the top, where he could see all three.
        room.Block(170, 27, 186, 36);
        room.Fill(room.Solid, 172, 27, 184, 34, false);
        room.Fill(room.Backing, 170, 27, 186, 36);
        room.Fill(room.Solid, 170, 27, 171, 29, false);
        room.Fill(room.Solid, 185, 27, 186, 29, false);
        room.Block(178, 31, 184, 31);
        room.WaterLevel = 9;
        // The ladders, and the arms that swung the gates.
        CableCanopy.Rope(room, 16, 5, 15);
        CableCanopy.Rope(room, 40, 5, 17);
        CableCanopy.Rope(room, 46, 8, 20);
        CableCanopy.Rope(room, 76, 8, 22);
        CableCanopy.Rope(room, 82, 13, 24);
        CableCanopy.Rope(room, 116, 13, 27);
        CableCanopy.Rope(room, 122, 17, 28);
        CableCanopy.Rope(room, 156, 17, 30);
        Pole(room, 175, 27, 34);
        Rail(room, 28, 38, 13);
        Rail(room, 123, 141, 27);
        Exit(room, "DSLU_E01", 4, 12, -1, 0);
        Exit(room, "DSLU_E03", 199, 27, 1, 0);
        Den(room, 54, 8, 0, -1);
        Den(room, 146, 17, 0, -1);
        Spear(room, 66, 15);
        Spear(room, 180, 32);
        Gear(room, "TetherSpool", 100, 21);
        room.Fruit((94, 13), (106, 13), (101, 22), (174, 29), (182, 28));
        room.Falls.Add((42, 15));
        room.Falls.Add((79, 20));
        room.Falls.Add((119, 24));
        room.Sluice(-1, 11);
        Weathered(room, 2);
        // Culverts that filled the locks, through the stone at the side of each gate.
        room.Way(2, (36, 5), (47, 8)).Way(2, (113, 13), (125, 17));
        return room;
    }

    /// <summary>Dry dock: a hull up on props, half planked. Over it, under it, or in at the hole they never closed.</summary>
    private static Layout E03()
    {
        Layout room = Land("dslu_e03", 2, 1, (0, 27), (3, 27), (4, 16), (16, 16), (17, 6), (113, 6), (114, 15), (131, 15), (132, 28), (135, 28));
        Iron(room, () =>
        {
            // Keel, bow, stern and what there is of the decks.
            room.Block(36, 11, 77, 12).Block(82, 11, 96, 12);
            for (int i = 0; i < 12; i++) room.Block(25 + i, 23 - i, 28 + i, 24 - i);
            room.Block(95, 13, 97, 26);
            room.Block(28, 22, 53, 23).Block(60, 22, 83, 23).Block(88, 22, 94, 23);
            room.Block(41, 16, 50, 17).Block(64, 16, 76, 17);
            room.Block(56, 13, 57, 21).Block(84, 17, 85, 21);
            // The wheelhouse.
            room.Block(72, 28, 84, 29).Block(72, 24, 73, 27);
        });
        room.Fill(room.Backing, 38, 12, 95, 22);
        room.Fill(room.Backing, 72, 24, 83, 28);
        Through(room, 56, 13, 57, 15);
        Through(room, 56, 18, 57, 20);
        // Props, and the scaffolding on the far side.
        foreach (int x in new[] { 40, 52, 66, 90 }) CableCanopy.Rope(room, x, 6, 11);
        Pole(room, 79, 6, 20);
        Pole(room, 57, 21, 27);
        room.Fill(room.VerticalPole, 57, 21, 57, 21, false);
        Pole(room, 55, 13, 26);
        Pole(room, 86, 13, 26);
        Pole(room, 20, 6, 27);
        Pole(room, 47, 24, 32);
        Scaffold(room, new[] { 102, 107, 111 }, 6, 11, 16, 21);
        Exit(room, "DSLU_E02", 4, 16, -1, 0);
        Exit(room, "DSLU_E04", 131, 15, 1, 0);
        room.Way(3, (113, 6), (122, 5), (130, 5));
        Exit(room, "DSLU_S03", 131, 5, 1, 0);
        Den(room, 30, 6, 0, -1);
        Spear(room, 68, 18);
        Gear(room, "ClingResin", 44, 18);
        Gear(room, "SailSeed", 80, 24);
        room.Fruit((46, 14), (70, 14), (92, 19), (48, 20), (78, 26), (118, 6));
        room.Sluice(-1, 13);
        Weathered(room, 2);
        return room;
    }

    /// <summary>The lift: two tanks on chains, each with a boat's worth of water in, so that neither weighed anything. One is up and one is down, for good.</summary>
    private static Layout E04()
    {
        Layout room = Screens("dslu_e04", 1, 2);
        room.Carve(14, 6, 54, 31).Carve(14, 35, 54, 66).Carve(4, 8, 13, 12).Carve(4, 37, 13, 42).Carve(55, 60, 63, 65).Carve(22, 67, 46, 69);
        Iron(room, () =>
        {
            // The one that came down.
            room.Block(34, 6, 52, 7).Block(34, 8, 35, 13).Block(51, 8, 52, 13);
            // The one that went up.
            room.Block(16, 47, 32, 48).Block(16, 49, 17, 53).Block(31, 49, 32, 53);
            // The drum they both hung from.
            Loop(room, 42, 53, 5, 2);
            WestWall.Disc(room, room.Solid, 42, 53, 1);
            room.Block(48, 53, 54, 54);
        });
        room.Fill(room.Backing, 34, 6, 52, 13);
        // The pier between them, with its stair gone, and the ledges for greasing the rails.
        room.Block(26, 6, 30, 23).Block(14, 19, 17, 20).Block(47, 22, 54, 23).Block(49, 58, 54, 59).Block(14, 42, 18, 43);
        Through(room, 26, 6, 30, 8);
        Through(room, 26, 15, 30, 17);
        room.WaterLevel = 9;
        room.Tunnel(20, 32, 20, 34).Tunnel(44, 32, 44, 34);
        Pole(room, 20, 6, 46);
        Pole(room, 44, 8, 40);
        Pole(room, 24, 49, 68);
        Pole(room, 34, 35, 66);
        Pole(room, 32, 7, 25);
        Rail(room, 24, 48, 63);
        Exit(room, "DSLU_E05", 4, 8, -1, 0);
        Exit(room, "DSLU_E03", 4, 37, -1, 0);
        Exit(room, "DSLU_E06", 63, 60, 1, 0);
        Den(room, 16, 6, 0, -1);
        Spear(room, 28, 24);
        Gear(room, "TetherSpool", 28, 49);
        room.Fruit((40, 28), (24, 28), (30, 44), (50, 47), (10, 40), (28, 66));
        room.Falls.Add((33, 49));
        room.Sluice(-1, 17);
        Weathered(room, 2);
        room.Tunnel(54, 24, 59, 24).Tunnel(59, 24, 59, 46).Tunnel(52, 46, 59, 46);
        return room;
    }

    /// <summary>Legging: the old way, before the lift. No path in it, so they lay on their backs and walked along the roof.</summary>
    private static Layout E05()
    {
        Layout room = Dark("dslu_e05", 1, 1);
        room.Carve(4, 7, 63, 12);
        // The roof has come down in the middle, and somebody has dug round it.
        room.Block(29, 7, 41, 12);
        room.Way(3, (25, 12), (31, 17), (40, 17), (46, 12)).Way(2, (28, 7), (35, 9), (42, 7));
        // The horses went over the top.
        room.Way(4, (8, 21), (24, 22), (44, 25), (60, 25)).Carve(9, 13, 11, 21).Carve(55, 13, 57, 25).Carve(34, 26, 36, 32);
        room.WaterLevel = 9;
        Pole(room, 10, 7, 23);
        Pole(room, 57, 7, 27);
        Pole(room, 35, 20, 31);
        room.Tunnel(35, 20, 35, 24);
        room.Block(18, 7, 20, 8).Block(48, 7, 51, 7);
        // A bare shaft with something worth having at the top. Spears, rope or resin will all do it.
        room.Carve(16, 23, 18, 33).Carve(12, 30, 15, 33).Fruit((13, 32));
        Exit(room, "DSLU_E01", 4, 10, -1, 0);
        Exit(room, "DSLU_E04", 63, 10, 1, 0);
        room.Block(4, 7, 5, 9).Block(6, 7, 6, 8).Block(7, 7, 7, 7).Block(62, 7, 63, 9).Block(61, 7, 61, 8).Block(60, 7, 60, 7);
        Den(room, 61, 25, 1, 0);
        Spear(room, 22, 22);
        Gear(room, "ClingResin", 36, 17);
        room.Fruit((16, 10), (44, 28), (52, 10), (18, 24));
        room.Sluice(-1, 11);
        Weathered(room, 2);
        return room;
    }

    /// <summary>The basin: the water for all the locks waited up here. A dredger went on working after there was nobody to tell it to stop.</summary>
    private static Layout E06()
    {
        Layout room = Land("dslu_e06", 3, 1, (0, 26), (3, 26), (4, 17), (13, 17), (24, 9), (50, 5), (76, 6), (85, 12), (92, 18), (100, 18), (108, 9), (124, 5), (150, 6), (172, 8), (184, 14), (190, 17), (199, 17), (200, 27), (203, 27));
        // The gauge house, on its island.
        room.Block(92, 18, 101, 30);
        room.Fill(room.Solid, 94, 18, 99, 22, false);
        room.Fill(room.Solid, 94, 25, 99, 28, false);
        room.Fill(room.Backing, 92, 18, 101, 30);
        room.Fill(room.Solid, 92, 18, 93, 20, false);
        room.Fill(room.Solid, 100, 25, 101, 27, false);
        room.Tunnel(97, 23, 97, 24);
        Pole(room, 97, 18, 28);
        Iron(room, () =>
        {
            // The dredger: hull, house, and the arm with its buckets still on.
            Slab(room, 126, 13, 158, 15, 3);
            room.Block(126, 14, 127, 16).Block(141, 20, 153, 21).Block(141, 15, 142, 19).Block(151, 16, 153, 17);
            CableCanopy.Stay(room, 172, 6, 152, 26, 2);
            for (int i = 0; i < 5; i++) room.Block(156 + i * 4, 21 - i * 4, 157 + i * 4, 23 - i * 4);
            // One that sank before it.
            Slab(room, 40, 9, 62, 14, 2);
            room.Block(60, 5, 62, 13);
        });
        room.Fill(room.Backing, 141, 14, 153, 21);
        Through(room, 164, 9, 173, 12);
        Through(room, 60, 6, 62, 8);
        room.WaterLevel = 13;
        // Posts for tying up to.
        foreach ((int x, int top) in new[] { (22, 20), (32, 18), (34, 20), (54, 24), (76, 19), (114, 20), (123, 21), (184, 22) }) CableCanopy.Rope(room, x, 7, top);
        CableCanopy.Rope(room, 90, 16, 33);
        Pole(room, 103, 14, 28);
        CableCanopy.Rope(room, 163, 7, 14);
        Rail(room, 115, 122, 19);
        Exit(room, "DSLU_E04", 4, 17, -1, 0);
        Exit(room, "DSLU_E07", 199, 17, 1, 0);
        Den(room, 70, 6, 0, -1);
        Den(room, 118, 6, 0, -1);
        Spear(room, 96, 25);
        Spear(room, 50, 13);
        Gear(room, "TetherSpool", 146, 15);
        Gear(room, "SailSeed", 95, 31);
        room.Fruit((95, 20), (98, 26), (147, 17), (50, 7), (138, 9), (150, 9));
        room.Sluice(-1, 15);
        Weathered(room, 3);
        return room;
    }

    /// <summary>Swing bridge: it was open for a boat when the power went, and it has tipped since.</summary>
    private static Layout E07()
    {
        Layout room = Land("dslu_e07", 1, 1, (0, 25), (3, 25), (4, 14), (17, 14), (18, 5), (50, 5), (51, 13), (63, 13), (64, 24), (67, 24));
        room.Block(31, 5, 36, 12);
        Iron(room, () =>
        {
            Slab(room, 22, 12, 45, 18, 2);
            room.Block(32, 13, 35, 14);
            // The top rail of it, and the struts between.
            Slab(room, 26, 20, 43, 24, 1);
            CableCanopy.Stay(room, 26, 13, 26, 19, 1);
            CableCanopy.Stay(room, 34, 16, 34, 21, 1);
            CableCanopy.Stay(room, 43, 18, 43, 23, 1);
        });
        room.Fill(room.Backing, 26, 14, 43, 20);
        Through(room, 26, 14, 26, 16);
        Through(room, 34, 16, 34, 18);
        Through(room, 43, 18, 43, 20);
        Through(room, 31, 5, 36, 7);
        room.WaterLevel = 9;
        CableCanopy.Rope(room, 19, 5, 18);
        CableCanopy.Rope(room, 48, 5, 21);
        CableCanopy.Rope(room, 29, 5, 11);
        // The bridgeman's box, on the bank.
        room.Block(9, 20, 15, 21).Block(14, 17, 15, 19);
        room.Fill(room.Backing, 9, 14, 15, 21);
        Pole(room, 10, 14, 24);
        Exit(room, "DSLU_E06", 4, 14, -1, 0);
        Exit(room, "DSLU_E08", 63, 13, 1, 0);
        Den(room, 42, 5, 0, -1);
        Spear(room, 12, 22);
        Gear(room, "SailSeed", 56, 13);
        room.Fruit((12, 17), (28, 7), (40, 8), (30, 17), (38, 19));
        room.Sluice(-1, 12);
        Weathered(room, 2);
        return room;
    }

    /// <summary>Byewash: where the water went when the basin was full, down a stair of its own, and back under itself.</summary>
    private static Layout E08()
    {
        Layout room = Screens("dslu_e08", 1, 1);
        room.Carve(4, 26, 18, 32).Carve(14, 21, 32, 31).Carve(28, 15, 46, 27).Carve(42, 9, 61, 22);
        room.Way(5, (58, 9), (52, 5), (40, 5), (12, 5)).Way(4, (20, 12), (10, 12));
        room.Block(24, 21, 26, 23).Block(36, 15, 39, 18).Block(50, 9, 53, 11);
        Pole(room, 20, 21, 29);
        Pole(room, 34, 15, 25);
        Pole(room, 48, 5, 19);
        Pole(room, 11, 5, 13);
        room.WaterLevel = 6;
        Exit(room, "DSLU_E07", 4, 26, -1, 0);
        Drop(room, "DSLU_D01", 14, 5);
        Den(room, 10, 12, -1, 0);
        Spear(room, 38, 19);
        room.Fruit((10, 30), (42, 24), (56, 18), (30, 8), (16, 14));
        room.Falls.Add((17, 28));
        room.Falls.Add((31, 23));
        room.Falls.Add((45, 17));
        room.Sluice(-1, 8);
        Weathered(room, 3);
        room.Way(2, (19, 12), (24, 13), (29, 16)).Way(2, (11, 11), (13, 9)).Way(2, (30, 30), (44, 31), (56, 27), (58, 22));
        // It goes back towards the dam.
        room.TurnRound();
        return room;
    }
}
