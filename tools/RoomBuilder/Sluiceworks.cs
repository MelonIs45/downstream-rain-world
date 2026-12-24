using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The Sluiceworks: locks, culverts and one great dam that holds back the water over the lowlands. 7 rooms and 2 shelters so far, out of about 40.
///   Through: A01 headgate, A02 locks, B01 the dam. Swimming from chamber to chamber, or along the top.
///   Over: A01, A03 gantry, B01. Dry, among the winding gear.
///   Under: A02, C01 culverts, C02 deep pool, B01. Long dives.
/// The wheel that works the sluice is on top of the dam. D01, beyond it, looks out to the east, and leads to the East Wall.
/// Every room has three water levels: what the Forebear finds, dried out, and flooded. check_rooms.py walks through all of them.
/// </summary>
internal static class Sluiceworks
{
    public static RegionPlan Region(Layout gutterlandsGate, Layout eastGate)
    {
        var region = new RegionPlan
        {
            Code = "DSLU",
            Title = "Sluiceworks",
            Style = Scenery.Locks,
            Looks = Eras("", (5, 3)),
            Districts =
            {
                (Scenery.Works, Eras("", (10, 15)), new[] { "dslu_a03", "dslu_s01", SluiceGate, EastGate }),
                (Scenery.Culverts, Eras("", (5, 3)), new[] { "dslu_c01", "dslu_c02", "dslu_s02" }),
            },
            Rooms =
            {
                (gutterlandsGate, 0, 0), (A01(), 72, 0), (A02(), 186, -4), (A03(), 180, 54), (B01(), 336, 16), (C01(), 190, -60), (C02(), 336, -82), (D01(), 452, 30), (eastGate, 528, 32),
                (Shelter("dslu_s01", "DSLU_A03"), 76, 58), (Shelter("dslu_s02", "DSLU_C02"), 410, -70),
            },
        };

        foreach ((Layout room, _, _) in region.Rooms)
            if (!room.Gate && !room.Shelter) room.Tidy();

        void Live(string timelines, params (string Room, string Spawns)[] creatures)
        {
            foreach ((string room, string spawns) in creatures) region.Creatures.Add((timelines, room, spawns));
        }
        Live(Forebear, ("DSLU_A01", "{0}-Green"), ("DSLU_A02", "{0}-Leech-6"), ("DSLU_A03", "{0}-CicadaA-2"), ("DSLU_B01", "{0}-JetFish-2"), ("DSLU_C01", "{0}-Snail-2"), ("DSLU_C02", "{0}-Salamander-2"));
        Live(HeirWest, ("DSLU_A01", "{0}-White"), ("DSLU_A03", "{0}-Blue"), ("DSLU_C01", "{0}-Snail"), ("DSLU_C02", "{0}-Salamander"));
        Live(HeirEast, ("DSLU_A01", "{0}-Green"), ("DSLU_A02", "{0}-Leech-6"), ("DSLU_A03", "{0}-CicadaA-2"), ("DSLU_B01", "{0}-JetFish"), ("DSLU_C01", "{0}-Snail-3"), ("DSLU_C02", "{0}-Salamander-2"));
        return region;
    }

    // What makes this region its own: everything here was built to move water, so walls are thick, chambers are deep and straight,
    // and the ways round them are where the workers went. Any chamber can be crossed wet or dry, because it may be either.

    /// <summary>Headgate: three floors of a keeper's house by the first lock.</summary>
    private static Layout A01()
    {
        Layout room = Screens("dslu_a01", 1, 1);
        room.Carve(4, 8, 63, 13).Carve(10, 18, 34, 22).Carve(30, 20, 58, 26).Carve(20, 14, 22, 17).Carve(50, 14, 53, 19).Carve(39, 27, 41, 33);
        room.Block(28, 8, 33, 9).Block(42, 20, 46, 21).Block(12, 21, 16, 22);
        room.Platform(20, 22, 17).Platform(50, 53, 19);
        Pole(room, 21, 8, 21);
        Pole(room, 52, 8, 24);
        Pole(room, 40, 20, 33);
        Exit(room, SluiceGate.ToUpperInvariant(), 4, 8, -1, 0);
        Exit(room, "DSLU_A02", 63, 8, 1, 0);
        Exit(room, "DSLU_A03", 40, 33, 0, 1);
        Den(room, 58, 20, 1, 0);
        Spear(room, 14, 18);
        room.Fruit((12, 12), (38, 12), (26, 20), (48, 24));
        Weathered(room, 2);
        room.Tunnel(8, 14, 8, 28).Tunnel(8, 28, 30, 28).Tunnel(30, 23, 30, 28).Platform(8, 8, 14);
        Pole(room, 8, 8, 13);
        room.Sluice(-1, 10);
        return room;
    }

    /// <summary>Locks: three chambers, one after another, joined at the bottom by culverts and at the top by a towpath.</summary>
    private static Layout A02()
    {
        Layout room = Screens("dslu_a02", 2, 1);
        room.Carve(4, 15, 131, 22).Carve(14, 5, 38, 14).Carve(48, 5, 84, 14).Carve(94, 5, 120, 14).Carve(39, 6, 47, 9).Carve(85, 6, 93, 9);
        // Lock gates left hanging, a control room up above, and where the roof has come down.
        room.Block(40, 19, 45, 22).Block(86, 18, 92, 22).Carve(54, 26, 80, 30).Block(62, 5, 68, 8).Block(24, 21, 32, 22).Block(106, 21, 114, 22);
        room.WaterLevel = 12;
        room.Platform(14, 24, 14).Platform(108, 120, 14).Platform(60, 72, 14);
        foreach (int x in new[] { 20, 34, 56, 78, 98, 116 }) Pole(room, x, 5, 18);
        Pole(room, 66, 15, 28);
        room.Carve(65, 23, 67, 25).Platform(65, 67, 25);
        Exit(room, "DSLU_A01", 4, 15, -1, 0);
        Exit(room, "DSLU_B01", 131, 15, 1, 0);
        Drop(room, "DSLU_C01", 74, 5);
        Den(room, 28, 5, 0, -1);
        Gear(room, "TetherSpool", 58, 26);
        Spear(room, 76, 26);
        room.Fruit((10, 20), (50, 20), (70, 28), (100, 20), (126, 20));
        Weathered(room, 3);
        room.Tunnel(54, 23, 54, 25).Tunnel(81, 27, 99, 27).Tunnel(99, 23, 99, 27);
        Pole(room, 99, 15, 24);
        room.Sluice(-1, 18);
        return room;
    }

    /// <summary>Gantry: over the locks, in among the winding gear. Along the walkway, over the housings, or through them.</summary>
    private static Layout A03()
    {
        Layout room = Screens("dslu_a03", 2, 1);
        room.Carve(4, 10, 131, 20).Carve(24, 21, 60, 28).Carve(72, 21, 118, 30);
        // The housings.
        room.Block(28, 10, 40, 15).Block(50, 10, 56, 13).Block(76, 10, 94, 17).Block(104, 10, 112, 14).Block(84, 26, 90, 30).Block(40, 25, 46, 28);
        room.Platform(41, 49, 15).Platform(95, 103, 20).Ledge(62, 17, 72, 18);
        Pole(room, 25, 10, 26);
        Pole(room, 45, 10, 22);
        Pole(room, 73, 10, 27);
        Pole(room, 99, 10, 28);
        Pole(room, 116, 10, 27);
        Rail(room, 100, 115, 25);
        Rail(room, 26, 44, 21);
        Exit(room, "DSLU_S01", 4, 10, -1, 0);
        Exit(room, "DSLU_B01", 131, 10, 1, 0);
        Drop(room, "DSLU_A01", 16, 10);
        Den(room, 122, 10, 0, -1);
        Spear(room, 34, 16);
        Gear(room, "SailSeed", 86, 18);
        Gear(room, "ClingResin", 101, 10);
        room.Fruit((10, 18), (52, 25), (66, 20), (80, 26), (108, 27), (126, 18));
        Weathered(room, 2);
        room.Tunnel(27, 12, 41, 12).Tunnel(75, 13, 95, 13).Tunnel(85, 14, 85, 17).Platform(85, 85, 17);
        return room;
    }

    /// <summary>The dam: deep water on both sides, with the great sluice at its foot and the wheel on top. Opening it lets the water out, and there is a way under.</summary>
    private static Layout B01()
    {
        Layout room = Screens("dslu_b01", 2, 2);
        // The rain never reaches in here, and the water moves only when the wheel does.
        room.Dry = true;
        room.Cave(new[] { (10, 6), (82, 6) }, new[] { (10, 54), (20, 62), (40, 67), (82, 67) }).Cave(new[] { (83, 41), (96, 41) }, new[] { (83, 67), (96, 66) }).Cave(new[] { (97, 6), (124, 6) }, new[] { (97, 66), (112, 62), (124, 55) });
        room.Carve(4, 40, 9, 46).Carve(125, 40, 131, 46).Carve(4, 55, 22, 60).Carve(83, 6, 96, 12);
        room.Ledge(34, 49, 48, 50).Ledge(58, 55, 72, 56).Block(10, 52, 20, 54).Block(10, 6, 16, 14).Block(30, 6, 44, 10).Ledge(58, 22, 66, 23).Block(118, 6, 124, 12);
        // The hall has a stone floor with a well on each side of the dam. A shelf lies just over the water under each, and a pole runs down past the end of it.
        room.Block(10, 37, 35, 39).Block(57, 37, 82, 39).Block(97, 37, 100, 39).Block(113, 37, 124, 39).Ledge(36, 31, 55, 32).Ledge(102, 31, 114, 32);
        room.WaterLevel = 32;
        Pole(room, 22, 40, 58);
        Pole(room, 22, 6, 36);
        Pole(room, 56, 6, 53);
        Pole(room, 76, 40, 60);
        Pole(room, 101, 6, 56);
        Pole(room, 40, 33, 47);
        Rail(room, 49, 57, 52);
        Exit(room, "DSLU_A02", 4, 40, -1, 0);
        Exit(room, "DSLU_A03", 4, 55, -1, 0);
        Exit(room, "DSLU_D01", 131, 40, 1, 0);
        Drop(room, "DSLU_C02", 109, 6);
        Den(room, 50, 6, 0, -1);
        room.Place("DownstreamSluiceWheel", 90, 41);
        room.PlaceArea("DownstreamSluiceGate", 88, 6, 90, 12);
        Spear(room, 42, 51);
        Gear(room, "SailSeed", 66, 57);
        room.Fruit((14, 58), (30, 60), (64, 64), (106, 60), (128, 44));
        Weathered(room, 4);
        // Inside the dam, for whoever kept it. It comes out just over the water on either side.
        room.Tunnel(83, 35, 96, 35).Tunnel(86, 36, 86, 40).Platform(86, 86, 40);
        // Opening it empties the basin, so here "flooded" is the lower of the two.
        room.Sluice(32, 10);
        return room;
    }

    /// <summary>Culverts: long pipes that dip under the water and out again. There is a dry crawl for those who find it.</summary>
    private static Layout C01()
    {
        Layout room = Screens("dslu_c01", 2, 1);
        room.Way(5, (10, 15), (22, 9), (40, 9), (52, 16), (78, 16), (90, 8), (106, 8), (118, 14), (129, 14)).Carve(64, 20, 66, 33).Way(5, (56, 26), (74, 26)).Way(4, (98, 22), (108, 22));
        room.WaterLevel = 12;
        room.Platform(64, 66, 25);
        Pole(room, 65, 16, 33);
        Exit(room, "DSLU_A02", 65, 33, 0, 1);
        Exit(room, "DSLU_C02", 131, 14, 1, 0);
        Den(room, 32, 9, 0, -1);
        Gear(room, "TetherSpool", 10, 15);
        Spear(room, 104, 22);
        room.Fruit((12, 18), (58, 19), (72, 29), (102, 24), (124, 17));
        Weathered(room, 3);
        room.Tunnel(77, 27, 88, 27).Tunnel(88, 23, 88, 27).Tunnel(88, 23, 97, 23).Tunnel(109, 23, 122, 23).Tunnel(122, 19, 122, 23);
        room.Tunnel(12, 20, 12, 27).Tunnel(12, 27, 54, 27);
        Pole(room, 122, 14, 20);
        Pole(room, 12, 15, 21);
        room.Sluice(-1, 19);
        return room;
    }

    /// <summary>Deep pool: under the race, and deeper than anyone could dive. Something large used to live here.</summary>
    private static Layout C02()
    {
        Layout room = Screens("dslu_c02", 1, 2);
        room.Chimney(new[] { (5, 24), (12, 16), (24, 12), (36, 10), (48, 12), (58, 20), (66, 28) }, new[] { (5, 46), (12, 52), (24, 56), (36, 58), (48, 56), (58, 48), (66, 40) }).Carve(32, 66, 34, 71);
        room.Carve(4, 42, 14, 47).Carve(54, 42, 63, 47);
        room.Ledge(24, 13, 34, 14).Ledge(38, 24, 51, 25).Ledge(17, 50, 27, 51);
        // The cave is nearly shut off from the pool. Under the gap is a shelf, and the long pole goes down past the end of it.
        room.Block(9, 38, 15, 40).Block(34, 37, 62, 41).Block(9, 31, 32, 32).Block(9, 29, 24, 30);
        room.WaterLevel = 34;
        Pole(room, 33, 15, 71);
        Pole(room, 20, 33, 48);
        Pole(room, 48, 26, 51);
        Pole(room, 42, 5, 22);
        Exit(room, "DSLU_C01", 4, 42, -1, 0);
        Exit(room, "DSLU_S02", 63, 42, 1, 0);
        Exit(room, "DSLU_B01", 33, 71, 0, 1);
        Den(room, 34, 5, 0, -1);
        Spear(room, 22, 52);
        Gear(room, "SailSeed", 28, 15);
        room.Fruit((8, 45), (26, 56), (44, 60), (60, 45));
        Weathered(room, 4);
        room.Way(2, (12, 48), (10, 54), (18, 58)).Way(2, (57, 41), (61, 34), (57, 28));
        room.Sluice(-1, 43);
        return room;
    }

    /// <summary>Spillway: out into the open, and the first sight of the wall in the east.</summary>
    private static Layout D01()
    {
        Layout room = Screens("dslu_d01", 1, 1);
        room.Cave(new[] { (4, 16), (16, 16), (26, 11), (40, 9), (54, 10), (63, 14) }, new[] { (4, 22), (14, 28), (22, 37), (63, 37) });
        // No wall behind it: only the sky and far-off towers.
        room.Fill(room.Backing, 17, 6, 63, 37, false);
        room.Ledge(30, 19, 40, 20).Ledge(48, 24, 58, 25);
        Pole(room, 34, 9, 18);
        Pole(room, 44, 9, 28);
        Exit(room, "DSLU_B01", 4, 16, -1, 0);
        Exit(room, EastGate.ToUpperInvariant(), 63, 14, 1, 0);
        Den(room, 51, 10, 0, -1);
        Spear(room, 54, 26);
        Gear(room, "SailSeed", 34, 21);
        room.Fruit((12, 24), (36, 16), (53, 21));
        Weathered(room, 3);
        // Hatches over both ends, so the ground is whole and nobody falls in.
        room.Way(2, (18, 15), (24, 7), (36, 5), (46, 8)).Platform(19, 20, 13).Platform(41, 46, 8);
        return room;
    }
}
