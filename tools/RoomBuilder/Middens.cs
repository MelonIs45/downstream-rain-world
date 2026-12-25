using System.Linq;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The Middens: scavenger country. 44 rooms and 6 shelters. The gates to the Gutterlands and the West Wall are at either end.
///   Over: A01 landfall, A02 switchbacks, B01 ridge, B02 stilts, B03 lookout, A06 toll. High and exposed.
///   Through: A02, A04 camp, A05 press, A06. Short, and scavengers all the way.
///   Under: A01, A03 burrows, C01 old line, C02 sump, C03 depot, A05. Dark, with nobody to pay.
/// They cross at the camp and the press. D01, off the press, is the merchant.
/// Then there is a longer way round each of them:
///   E, the diggings, over the east end (MiddensDiggings).
///   H, the crane yard, over the west end (MiddensYard).
///   F, the buried street, under the east end (MiddensStreet).
///   G, the halls, under the west end, with Miros birds in them (MiddensHalls).
/// This region is west of the start, so Slice swaps left and right for all of it. What is on the right here is on the left in the game.
/// </summary>
internal static partial class Middens
{
    public static RegionPlan Region(Layout gutterlandsGate, Layout wallGate, Layout deepwayGate, Layout canopyGate)
    {
        Look[] open = Eras("Flies-0.15-20-20, ", (13, 8), Creeping, Deep), yard = Eras("", (10, 8), Creeping, Deep);
        // Under the ground it is always the same weather.
        Look[] street = Eras("", (13, 8)).Select(look => look with { Along = 10, Blend = 0.35f }).ToArray(), halls = Eras("", (13, 8)).Select(look => look with { Along = 10, Blend = 0.5f }).ToArray();
        var region = new RegionPlan
        {
            Code = "DMID",
            Title = "The Middens",
            Named =
            {
                ("The Diggings", new[] { "dmid_e01", "dmid_e02", "dmid_e04", "dmid_e05", "dmid_e06" }),
                ("The Crane Yard", new[] { "dmid_h02", "dmid_h03", "dmid_h05", "dmid_h06" }),
                ("The Buried Street", new[] { "dmid_f02", "dmid_f04", "dmid_f06" }),
                ("The Engine Halls", new[] { "dmid_g01", "dmid_g02", "dmid_g06" }),
            },
            // The names wait for the crane, the street itself and the first of the vaults. Up from the Rootdeep, they wait for daylight.
            Quiet = new[] { "dmid_c01", "dmid_c02", "dmid_c03", "dmid_e03", "dmid_e07", "dmid_e08", "dmid_f01", "dmid_f03", "dmid_f05", "dmid_f07", "dmid_f08", "dmid_g03", "dmid_g04", "dmid_g05", "dmid_g07", "dmid_h01", "dmid_h04", "dmid_h07", "dmid_h08" },
            Style = Scenery.Midden,
            TurnedRound = true,
            Looks = Eras("Flies-0.15-20-20, ", (13, 8), Creeping, Deep),
            Districts =
            {
                (Scenery.OldLine, Eras("", (13, 8)), new[] { "dmid_c01", "dmid_c02", "dmid_c03", DeepwayGate }),
                (Scenery.Works, Eras("", (10, 8), Creeping, Deep), new[] { "dmid_a05", WallGate, MiddensCanopyGate }),
                (Scenery.FallenWall, Eras("Flies-0.15-20-20, ", (13, 8), Creeping, Deep), new[] { "dmid_a06east", "dmid_b01east", "dmid_h07east" }),
                (Scenery.Diggings, open, new[] { "dmid_e01", "dmid_e02", "dmid_e03", "dmid_e04", "dmid_e05", "dmid_e06", "dmid_e07", "dmid_s03" }),
                (Scenery.Yard, yard, new[] { "dmid_h01", "dmid_h02", "dmid_h02east", "dmid_h03", "dmid_h04", "dmid_h05", "dmid_h06", "dmid_h07", "dmid_h08", "dmid_s06" }),
                (Scenery.Street, street, new[] { "dmid_f01", "dmid_f02", "dmid_f03", "dmid_f04", "dmid_f05", "dmid_f06", "dmid_f07", "dmid_f08", "dmid_s04" }),
                (Scenery.Halls, halls, new[] { "dmid_g01", "dmid_g02", "dmid_g03", "dmid_g04", "dmid_g05", "dmid_g06", "dmid_g07", "dmid_s05" }),
            },
            Rooms =
            {
                (gutterlandsGate, 0, 0), (A01(), 112, 0), (A02(), 226, 20), (A03(), 112, -52), (A04(), 340, 12), (A05(), 454, 10), (A06(), 568, -8),
                (B01(), 256, 86), (B02(), 404, 96), (B03(), 484, 90), (C01(), 262, -74), (C02(), 410, -72), (C03(), 524, -62), (D01(), 534, 40),
                (Shelter("dmid_s01", "DMID_A03"), 112, -98), (Shelter("dmid_s02", "DMID_B03"), 554, 90), (wallGate, 674, -8), (deepwayGate, 560, -112), (canopyGate, 404, 160),
                (E01(), 160, 180), (E02(), 50, 190), (E03(), 300, 154), (E04(), 160, 250), (E05(), 330, 205), (E06(), 310, 270), (E07(), 450, 205), (E08(), 60, 60), (Shelter("dmid_s03", "DMID_E07"), 512, 205),
                (F01(), 20, -90), (F02(), 170, -160), (F03(), 180, -225), (F04(), 350, -160), (F05(), 340, -225), (F06(), 200, -118), (F07(), 460, -170), (F08(), 50, -235), (Shelter("dmid_s04", "DMID_F08"), -20, -235),
                (G01(), 620, -215), (G02(), 810, -235), (G03(), 770, -165), (G04(), 890, -165), (G05(), 640, -150), (G06(), 640, -265), (G07(), 490, -265), (Shelter("dmid_s05", "DMID_G04"), 954, -165),
                (H01(), 500, 270), (H02(), 690, 280), (H03(), 780, 200), (H04(), 572, 190), (H05(), 700, 345), (H06(), 760, 120), (H07(), 720, 60), (H08(), 870, 115), (Shelter("dmid_s06", "DMID_H08"), 934, 115),
            },
            Changed = { (HeirEast, "DMID_A06", A06(true)), (HeirEast, "DMID_B01", B01(true)), (HeirEast, "DMID_H02", H02(true)), (HeirEast, "DMID_H07", H07(true)) },
            Attractions = { ("DMID_G01", MirosTunnel), ("DMID_G02", MirosTunnel) },
        };

        // What gave way with age did so in both futures.
        foreach ((string room, Layout instead) in new[] { ("DMID_B02", B02(true)), ("DMID_C02", C02(true)), ("DMID_C03", C03(true)), ("DMID_E02", E02(true)), ("DMID_E05", E05(true)), ("DMID_H06", H06(true)) })
            region.Changed.Add(($"{HeirWest},{HeirEast}", room, instead));
        foreach (Layout room in region.Rooms.Select(r => r.Room).Concat(region.Changed.Select(c => c.Instead)))
            if (!room.Gate && !room.Shelter) room.Tidy();

        void Live(string timelines, params (string Room, string Spawns)[] creatures)
        {
            foreach ((string room, string spawns) in creatures) region.Creatures.Add((timelines, room, spawns));
        }
        Live(Forebear, ("DMID_A02", "{0}-Pink"), ("DMID_A05", "{0}-Green"), ("DMID_B01", "{0}-CicadaB-2"), ("DMID_C01", "{0}-Centipede"), ("DMID_C02", "{0}-Salamander"), ("DMID_C03", "{0}-Black"),
            ("DMID_A04", "{0}-Scavenger-3"), ("DMID_A06", "{0}-Scavenger-2"), ("OFFSCREEN", "0-Scavenger-14, 0-Miros Bird-7"),
            ("DMID_E01", "{0}-Scavenger-3"), ("DMID_E02", "{0}-DropBug-2"), ("DMID_E03", "{0}-Blue-2"), ("DMID_E04", "{0}-Green"), ("DMID_E05", "{0}-Salamander"), ("DMID_E06", "{0}-Pink-2"), ("DMID_E08", "{0}-Small Centipede-3"),
            ("DMID_F01", "{0}-DropBug-2"), ("DMID_F02", "{0}-Big Spider-2"), ("DMID_F03", "{0}-Salamander"), ("DMID_F04", "{0}-Black"), ("DMID_F05", "{0}-Salamander-2"), ("DMID_F06", "{0}-Spider-8"), ("DMID_F07", "{0}-Centipede-2"), ("DMID_F08", "{0}-Big Spider-2"),
            ("DMID_G01", "{0}-Lantern Mouse-3"), ("DMID_G02", "{0}-Lantern Mouse-2"), ("DMID_G03", "{0}-Black-2"), ("DMID_G04", "{0}-DropBug"), ("DMID_G05", "{0}-Centipede"), ("DMID_G06", "{0}-Big Spider-2"), ("DMID_G07", "{0}-Salamander-2"),
            ("DMID_H01", "{0}-White"), ("DMID_H02", "{0}-CicadaB-3"), ("DMID_H03", "{0}-Blue-2"), ("DMID_H04", "{0}-Centipede"), ("DMID_H06", "{0}-Yellow-3"), ("DMID_H07", "{0}-Green"), ("DMID_H08", "{0}-DropBug"));
        // By the Heir's time the birds have moved into Still Water's wreck, and other things have the halls.
        Live(HeirWest, ("DMID_A02", "{0}-White"), ("DMID_C01", "{0}-Centipede"), ("DMID_C02", "{0}-Salamander"), ("DMID_C03", "{0}-Black"),
            ("DMID_A04", "{0}-Scavenger-2"), ("OFFSCREEN", "0-Scavenger-9"),
            ("DMID_E01", "{0}-Scavenger-2"), ("DMID_E02", "{0}-DropBug-2"), ("DMID_E03", "{0}-White"), ("DMID_E04", "{0}-White"), ("DMID_E05", "{0}-Salamander"), ("DMID_E06", "{0}-Blue-2"), ("DMID_E08", "{0}-Small Centipede-2"),
            ("DMID_F01", "{0}-DropBug-2"), ("DMID_F02", "{0}-Big Spider-3"), ("DMID_F03", "{0}-Salamander"), ("DMID_F04", "{0}-Black"), ("DMID_F05", "{0}-Salamander-2"), ("DMID_F06", "{0}-Spider-10"), ("DMID_F07", "{0}-Centipede-2"), ("DMID_F08", "{0}-Big Spider-2"),
            ("DMID_G01", "{0}-Black-3"), ("DMID_G02", "{0}-Lantern Mouse-2"), ("DMID_G03", "{0}-Black-2"), ("DMID_G04", "{0}-DropBug-2"), ("DMID_G05", "{0}-Centipede"), ("DMID_G06", "{0}-Spitter Spider"), ("DMID_G07", "{0}-Salamander-2"),
            ("DMID_H01", "{0}-White-2"), ("DMID_H03", "{0}-Blue"), ("DMID_H04", "{0}-Centipede"), ("DMID_H06", "{0}-White"), ("DMID_H08", "{0}-DropBug-2"));
        Live(HeirEast, ("DMID_A02", "{0}-Green"), ("DMID_A05", "{0}-Yellow-2"), ("DMID_B01", "{0}-CicadaB-3"), ("DMID_C01", "{0}-Centipede-2"), ("DMID_C02", "{0}-Salamander-2"),
            ("DMID_A04", "{0}-Scavenger-3"), ("OFFSCREEN", "0-Scavenger-11"),
            ("DMID_E01", "{0}-Scavenger-2"), ("DMID_E02", "{0}-DropBug-3"), ("DMID_E03", "{0}-Yellow-3"), ("DMID_E04", "{0}-Green"), ("DMID_E05", "{0}-Salamander-2"), ("DMID_E06", "{0}-Cyan"), ("DMID_E08", "{0}-Centipede"),
            ("DMID_F01", "{0}-DropBug-3"), ("DMID_F02", "{0}-Big Spider-3"), ("DMID_F03", "{0}-Salamander-2"), ("DMID_F04", "{0}-Black-2"), ("DMID_F05", "{0}-Salamander-2"), ("DMID_F06", "{0}-Spider-10"), ("DMID_F07", "{0}-Centipede-3"), ("DMID_F08", "{0}-Spitter Spider"),
            ("DMID_G01", "{0}-Red Centipede"), ("DMID_G02", "{0}-Black-2"), ("DMID_G03", "{0}-Black-2"), ("DMID_G04", "{0}-DropBug-2"), ("DMID_G05", "{0}-Centipede-2"), ("DMID_G06", "{0}-Spitter Spider"), ("DMID_G07", "{0}-Salamander-3"),
            ("DMID_H01", "{0}-White-2"), ("DMID_H02", "{0}-CicadaB-4"), ("DMID_H03", "{0}-Yellow-3"), ("DMID_H04", "{0}-Centipede-2"), ("DMID_H06", "{0}-Cyan"), ("DMID_H07", "{0}-Green-2"), ("DMID_H08", "{0}-DropBug-2"));
        return region;
    }

    /// <summary>Miros birds only go where a region says they may. Nothing that hunts by hiding wants to be there with them.</summary>
    private const string MirosTunnel = "MirosBird-Stay,BigSpider-Forbidden,SpitterSpider-Forbidden,DropBug-Forbidden,";

    // What makes this region its own, after studying the game's scavenger rooms:
    //   Above ground it is wide and rolling, under open sky, with scaffolding and perches built on top. There is little rock to hide behind.
    //   Below ground are burrows dug by hand: narrow, crooked and never quite level, where the drains next door are straight.
    //   Every camp can be gone around, over or under.

    /// <summary>Landfall: the first look at the heaps. Over them, or in at the foot of one.</summary>
    private static Layout A01()
    {
        Layout room = Screens("dmid_a01", 2, 1);
        room.Cave(new[] { (4, 9), (18, 8), (30, 14), (40, 19), (50, 20), (60, 15), (70, 12), (84, 11), (96, 18), (108, 26), (118, 27), (131, 23) }, new[] { (4, 24), (12, 30), (22, 37), (131, 37) });
        room.Way(4, (36, 9), (46, 11)).Way(5, (98, 9), (110, 11));
        Exit(room, MiddensGate.ToUpperInvariant(), 4, 9, -1, 0);
        Exit(room, "DMID_A02", 131, 23, 1, 0);
        Drop(room, "DMID_A03", 78, 12);
        // A shelf over the gate, for the way up to the diggings.
        room.Block(3, 17, 10, 19).Block(3, 15, 6, 16);
        Pole(room, 12, 9, 23);
        Exit(room, "DMID_E08", 4, 20, -1, 0);
        Spear(room, 46, 20);
        Weathered(room, 3);
        room.Way(2, (24, 6), (36, 9)).Way(2, (47, 11), (56, 8), (66, 8)).Way(2, (110, 12), (120, 17));
        room.Fruit((40, 12), (103, 13), (107, 13));
        Burrow(room, 24, 6);
        Burrow(room, 66, 8);
        room.Tunnel(88, 9, 96, 9);
        Burrow(room, 88, 9);
        Burrow(room, 120, 17);
        Perch(room, 72, 13, 10);
        Perch(room, 90, 15, 9);
        return room;
    }

    /// <summary>Switchbacks: a crooked path trodden up through the inside of a heap.</summary>
    private static Layout A02()
    {
        Layout room = Screens("dmid_a02", 1, 2);
        room.Way(6, (7, 8), (18, 7), (34, 11), (50, 9), (61, 10)).Way(6, (50, 10), (54, 18), (44, 24), (24, 26)).Way(5, (24, 26), (12, 32), (12, 40), (26, 45)).Way(7, (26, 45), (46, 44)).Way(5, (46, 44), (56, 52), (50, 60), (61, 63));
        room.Way(5, (16, 58), (28, 60)).Platform(10, 14, 38);
        Pole(room, 53, 10, 24);
        Pole(room, 12, 32, 43);
        Pole(room, 54, 48, 63);
        Exit(room, "DMID_A01", 4, 8, -1, 0);
        Exit(room, "DMID_A04", 63, 10, 1, 0);
        Exit(room, "DMID_B01", 63, 63, 1, 0);
        WestWall.Chute(room, "DMID_E01", 24, 62, 60);
        Den(room, 34, 26, 0, -1);
        Spear(room, 40, 45);
        Gear(room, "TetherSpool", 20, 59);
        room.Fruit((12, 11), (40, 14), (30, 30), (36, 49), (24, 63));
        Weathered(room, 3);
        room.Platform(49, 52, 19);
        room.Way(2, (18, 13), (16, 19), (18, 26)).Way(2, (30, 60), (40, 57), (49, 60)).Way(2, (18, 57), (14, 50), (18, 45));
        return room;
    }

    /// <summary>Burrows: dug by hand, and nothing in here is level.</summary>
    private static Layout A03()
    {
        Layout room = Screens("dmid_a03", 1, 1);
        room.Underground = true;
        room.Way(5, (32, 26), (40, 25)).Way(6, (12, 20), (19, 21)).Way(5, (54, 18), (59, 19)).Way(5, (16, 7), (25, 6)).Way(4, (38, 12), (46, 13)).Way(5, (56, 7), (61, 7)).Carve(35, 27, 37, 33);
        Pole(room, 36, 26, 33);
        Exit(room, "DMID_A01", 36, 33, 0, 1);
        Exit(room, "DMID_C01", 63, 7, 1, 0);
        Drop(room, "DMID_S01", 20, 7);
        room.Way(4, (13, 21), (6, 23));
        Exit(room, "DMID_F01", 4, 23, -1, 0);
        Spear(room, 58, 20);
        room.Fruit((15, 24), (56, 22), (42, 15), (24, 9), (38, 28));
        Weathered(room, 2);
        room.Way(2, (30, 26), (20, 22)).Way(2, (42, 26), (54, 19)).Way(2, (12, 20), (9, 14), (14, 8)).Way(2, (27, 7), (38, 13)).Way(2, (47, 14), (55, 18));
        room.Way(2, (46, 13), (56, 8)).Way(2, (21, 21), (30, 16), (37, 13)).Way(2, (60, 19), (62, 14), (59, 11));
        return room;
    }

    /// <summary>Camp: a great bowl with scaffolding up one side. The way up is through whatever is hanging over it.</summary>
    private static Layout A04()
    {
        Layout room = Screens("dmid_a04", 2, 1);
        room.Cave(new[] { (4, 16), (14, 15), (26, 9), (44, 8), (62, 7), (84, 7), (100, 9), (112, 15), (122, 21), (131, 21) }, new[] { (4, 24), (12, 32), (22, 37), (116, 37), (124, 32), (131, 28) });
        room.Block(78, 27, 90, 37).Carve(83, 27, 85, 33);
        Pole(room, 84, 7, 33);
        Exit(room, "DMID_A02", 4, 16, -1, 0);
        Exit(room, "DMID_A05", 131, 21, 1, 0);
        Exit(room, "DMID_B02", 84, 33, 0, 1);
        Drop(room, "DMID_C02", 48, 8);
        Den(room, 120, 21, 0, -1);
        room.Door(PipeKind.ScavengerHole, "", 18, 15, 0, -1);
        foreach ((int x, int y) in new[] { (36, 9), (70, 7), (104, 11) }) Spear(room, x, y);
        room.Fruit((80, 25), (88, 24), (126, 26));
        room.Painting(50, 9, 1);
        Weathered(room, 3);
        Scaffold(room, new[] { 90, 98, 106 }, 9, 14, 18, 22);
        Scaffold(room, new[] { 28, 36 }, 9, 14, 19);
        Perch(room, 58, 8, 12);
        Perch(room, 75, 7, 9);
        // One fire in a camp, and one for every few steps of a town.
        room.Hearth(66, 7, 1);
        room.Hearth(32, 9, 2);
        room.Hearth(80, 7, 2);
        room.Hearth(102, 9, 2);
        room.Hearth(124, 21, 2);
        return room;
    }

    /// <summary>Press: whatever crushed the rubbish into heaps, stopped halfway down. Go round it on either side.</summary>
    private static Layout A05()
    {
        Layout room = Screens("dmid_a05", 1, 2);
        room.Carve(16, 6, 52, 64).Block(24, 26, 44, 44).Block(31, 45, 37, 64).Carve(4, 50, 15, 55).Carve(53, 6, 63, 11).Carve(53, 52, 63, 57);
        room.Block(16, 58, 21, 64).Block(47, 60, 52, 64).Block(16, 6, 19, 9).Block(27, 24, 41, 25);
        room.Platform(16, 23, 38).Platform(45, 52, 38).Platform(16, 23, 20).Platform(45, 52, 24);
        Pole(room, 20, 10, 53);
        Pole(room, 48, 6, 55);
        Rail(room, 24, 44, 14);
        Exit(room, "DMID_A04", 4, 50, -1, 0);
        Exit(room, "DMID_A06", 63, 6, 1, 0);
        Exit(room, "DMID_D01", 63, 52, 1, 0);
        Drop(room, "DMID_C03", 30, 6);
        Den(room, 40, 6, 0, -1);
        Gear(room, "TetherSpool", 34, 6);
        room.Place("DownstreamWornPainting2", 34, 11);
        room.Fruit((34, 20), (10, 53), (57, 9), (58, 55));
        Weathered(room, 3);
        // Through the head of the press.
        room.Tunnel(24, 32, 44, 32).Tunnel(28, 33, 28, 44).Platform(28, 28, 44);
        room.Tunnel(53, 30, 58, 30).Tunnel(58, 12, 58, 30);
        return room;
    }

    /// <summary>Toll: the scavengers want paying before anyone goes near the gate. The careful can crawl underneath.</summary>
    private static Layout A06(bool fallen = false)
    {
        Layout room = Screens(fallen ? "dmid_a06east" : "dmid_a06", 2, 1);
        room.Tag = "SCAVOUTPOST";
        room.Cave(new[] { (4, 14), (18, 13), (34, 18), (48, 19), (60, 13), (76, 11), (98, 12), (116, 11), (131, 10) }, new[] { (4, 24), (14, 32), (24, 37), (131, 37) });
        room.Block(38, 29, 50, 37).Carve(43, 29, 45, 33);
        Pole(room, 44, 19, 33);
        room.Way(4, (84, 5), (94, 5));
        // The totem marks the middle of the toll. The numbers after it are its reach, then settings the game's own rooms carry.
        room.Place("ScavengerOutpost", 100, 13, "0~220~-300~250~0.55~31~64");
        Exit(room, "DMID_A05", 4, 14, -1, 0);
        Exit(room, "DMID_B03", 44, 33, 0, 1);
        Exit(room, WallGate.ToUpperInvariant(), 131, 10, 1, 0);
        room.Block(78, 31, 91, 37).Block(81, 28, 87, 30);
        WestWall.Chute(room, "DMID_H07", 84, 28, 12);
        Den(room, 112, 12, 0, -1);
        Spear(room, 26, 16);
        room.Fruit((40, 27), (48, 27), (89, 7));
        room.Painting(122, 11, 2);
        Weathered(room, 3);
        // Still Water's upper wall, lying on the gate. There is just room to get in underneath.
        if (fallen)
        {
            Slab(room, 103, 62, 131, 42, 27);
            Slab(room, 58, 15, 73, 19, 8);
            room.SmoothSteps();
        }
        // The way in underneath is well inside the first screen, so that nobody walks on without seeing it.
        room.Way(2, (74, 6), (84, 5)).Way(2, (95, 5), (108, 5)).Tunnel(108, 5, 124, 5);
        Burrow(room, 74, 6);
        Burrow(room, 124, 5);
        // It took one side of the scaffolding with it.
        Scaffold(room, fallen ? new[] { 90, 97, 104 } : new[] { 90, 97, 104, 111 }, 12, fallen ? new[] { 17, 21 } : new[] { 17, 21, 25 });
        Perch(room, 77, 12, 11);
        room.Hearth(94, 12, 1);
        return room;
    }

    /// <summary>Ridge: three screens along the top of the heaps, with the wall in the distance. The heaps are riddled with holes.</summary>
    private static Layout B01(bool fallen = false)
    {
        Layout room = Screens(fallen ? "dmid_b01east" : "dmid_b01", 3, 1);
        room.Cave(new[] { (4, 12), (16, 13), (32, 25), (42, 27), (54, 20), (66, 12), (80, 11), (94, 19), (108, 29), (120, 28), (132, 18), (146, 12), (160, 16), (174, 22), (186, 21), (199, 15) }, new[] { (4, 22), (12, 30), (22, 37), (199, 37) });
        room.Way(5, (34, 14), (44, 15)).Way(5, (104, 17), (116, 16)).Way(4, (96, 8), (108, 8)).Way(4, (170, 13), (180, 13));
        Exit(room, "DMID_A02", 4, 12, -1, 0);
        Exit(room, "DMID_B02", 199, 15, 1, 0);
        // A lump of the diggings, coming through from above.
        room.Block(122, 33, 139, 37).Block(126, 28, 134, 32);
        WestWall.Chute(room, "DMID_E03", 130, 28, 20);
        Den(room, 40, 15, 0, -1);
        Spear(room, 114, 29);
        Gear(room, "SailSeed", 38, 26);
        room.Fruit((36, 17), (108, 19), (112, 19), (102, 10), (174, 15), (178, 15));
        Weathered(room, 3);
        if (fallen)
        {
            // One slab slumped across the dip, cracked across the middle. The crack is the way down to what is under it.
            Slab(room, 44, 28, 98, 20, 5);
            Slab(room, 82, 26, 90, 24, 5);
            room.Carve(76, 13, 78, 30);
            // Another is propped on its own broken end, so it makes a ramp with a hollow under it.
            Slab(room, 138, 13, 166, 28, 5);
            room.Block(163, 14, 167, 27);
            room.SmoothSteps();
            Pole(room, 169, 19, 29);
        }
        room.Way(2, (20, 11), (33, 14)).Way(2, (45, 15), (58, 11)).Way(2, (92, 12), (104, 17)).Way(2, (117, 16), (134, 12)).Way(2, (108, 9), (118, 10), (124, 14)).Way(2, (160, 11), (170, 13)).Way(2, (181, 13), (190, 13));
        Burrow(room, 20, 11);
        Burrow(room, 58, 11);
        Burrow(room, 92, 12);
        Burrow(room, 134, 12);
        Burrow(room, 160, 11);
        Burrow(room, 190, 13);
        Burrow(room, 111, 20);
        if (fallen) Pole(room, 77, 11, 26);
        else
        {
            Perch(room, 76, 12, 13);
            Perch(room, 84, 14, 9);
            Perch(room, 146, 13, 14);
            Scaffold(room, new[] { 150, 157 }, 15, 20, 24);
        }
        return room;
    }

    /// <summary>Stilts: a hole through the heaps, two screens deep, with a village of planks and poles built down the inside.</summary>
    private static Layout B02(bool down = false)
    {
        Layout room = Screens(down ? "dmid_b02down" : "dmid_b02", 1, 2);
        room.Chimney(new[] { (6, 22), (14, 16), (28, 19), (40, 14), (52, 12), (66, 24) }, new[] { (6, 44), (16, 50), (26, 54), (38, 49), (52, 54), (60, 50), (66, 42) });
        room.Way(5, (6, 50), (18, 49)).Way(5, (48, 20), (61, 20)).Way(5, (52, 45), (59, 46));
        // A waist where the screens meet, with a shelf close under it. The way on down is the long pole, or off the other end of the shelf.
        room.Block(12, 38, 26, 40).Block(12, 36, 20, 37).Block(47, 38, 52, 40);
        room.Ledge(27, 31, 45, 32);
        if (!down) room.Ledge(36, 52, 44, 53);
        else room.Block(39, 52, 44, 53).Block(41, 51, 44, 51);
        Exit(room, "DMID_B01", 4, 50, -1, 0);
        Exit(room, "DMID_B03", 63, 20, 1, 0);
        Drop(room, "DMID_A04", 32, 6);
        Spear(room, 58, 46);
        Spear(room, down ? 36 : 32, 33);
        // For the bare side of the shaft. Things fall through planks, so it lies on the ledge below them.
        Gear(room, "ClingResin", down ? 40 : 34, 33);
        room.Fruit((33, 27), (40, 49), (34, 64), (55, 48));
        Weathered(room, 3);
        if (!down)
        {
            Scaffold(room, new[] { 24, 32, 41 }, 7, 12, 17, 22);
            Scaffold(room, new[] { 30, 34 }, 33, 38, 42, 46, 51);
        }
        else
        {
            // The village has come down, and lies in a heap at the bottom. A few of the posts are still up.
            Slab(room, 38, 7, 52, 16, 9);
            room.SmoothSteps();
            Pole(room, 30, 7, 19);
            Rail(room, 28, 35, 15);
            Pole(room, 36, 33, 51);
            Rail(room, 33, 39, 43);
        }
        Pole(room, 22, 16, 35);
        Pole(room, 17, 41, 53);
        Pole(room, 46, 20, 50);
        // Up out of the top of it, to the canopy.
        WestWall.Chute(room, GateName(MiddensCanopyGate), 40, 67, 54);
        return room;
    }

    /// <summary>Lookout: a hollow with a view over the toll, and somewhere to sleep behind it.</summary>
    private static Layout B03()
    {
        Layout room = Screens("dmid_b03", 1, 1);
        room.Way(6, (7, 18), (20, 17), (32, 12), (44, 12)).Way(6, (44, 12), (54, 19), (61, 20)).Way(5, (24, 25), (40, 27)).Carve(29, 16, 31, 26);
        Pole(room, 30, 13, 29);
        Exit(room, "DMID_B02", 4, 18, -1, 0);
        Exit(room, "DMID_S02", 63, 20, 1, 0);
        Drop(room, "DMID_A06", 40, 12);
        WestWall.Chute(room, "DMID_H04", 38, 30, 27);
        Gear(room, "SailSeed", 36, 27);
        room.Place("DownstreamWornPainting1", 33, 28);
        room.Fruit((14, 21), (38, 16), (26, 28), (58, 24));
        Weathered(room, 3);
        room.Way(2, (42, 27), (50, 26), (54, 21)).Way(2, (22, 25), (14, 22)).Way(2, (16, 17), (22, 9), (32, 7), (39, 8));
        return room;
    }

    /// <summary>Old line: a railway tunnel from before the rubbish. The train never left. Through the carriages, or over them.</summary>
    private static Layout C01()
    {
        Layout room = Screens("dmid_c01", 3, 1);
        room.Carve(4, 6, 199, 18).Way(4, (60, 25), (72, 26)).Way(4, (150, 25), (160, 25));
        foreach (int left in new[] { 24, 46, 92, 140 })
        {
            // A carriage: a hollow box with a door at each end and a hatch in the roof.
            room.Block(left, 6, left + 20, 13).Carve(left + 1, 8, left + 19, 11).Carve(left, 8, left, 10).Carve(left + 20, 8, left + 20, 10);
            room.Block(left - 1, 6, left - 1, 6).Block(left + 21, 6, left + 21, 6);
            room.Carve(left + 9, 12, left + 11, 13).Platform(left + 9, left + 11, 13);
        }
        // Where the roof came down.
        room.Block(118, 6, 130, 7).Block(121, 8, 128, 9).Block(116, 16, 132, 18).Block(170, 6, 176, 7).Block(166, 17, 180, 18).Block(80, 17, 88, 18);
        Rail(room, 72, 90, 12);
        Pole(room, 102, 8, 16);
        Pole(room, 150, 8, 16);
        Exit(room, "DMID_A03", 4, 6, -1, 0);
        Exit(room, "DMID_C02", 199, 6, 1, 0);
        Drop(room, "DMID_F07", 165, 6);
        Den(room, 186, 6, 0, -1);
        Spear(room, 56, 8);
        Gear(room, "TetherSpool", 154, 25);
        room.Fruit((18, 16), (36, 10), (66, 27), (98, 10), (146, 10), (156, 27), (190, 16));
        Weathered(room, 2);
        // Service ways above the tunnel.
        room.Way(2, (40, 19), (46, 24), (60, 25)).Way(2, (73, 26), (84, 24), (92, 19)).Way(2, (134, 19), (140, 25), (150, 25)).Way(2, (161, 25), (176, 24), (184, 19));
        Pole(room, 40, 14, 21);
        Pole(room, 93, 14, 21);
        Pole(room, 134, 6, 21);
        Pole(room, 184, 6, 21);
        return room;
    }

    /// <summary>Sump: where the water under the heaps collects. A long climb out to the camp.</summary>
    private static Layout C02(bool down = false)
    {
        Layout room = Screens(down ? "dmid_c02down" : "dmid_c02", 1, 2);
        room.Chimney(new[] { (5, 24), (10, 16), (18, 14), (26, 20), (36, 26), (48, 22), (56, 28), (62, 31) }, new[] { (5, 44), (10, 52), (18, 50), (26, 42), (33, 46), (37, 46), (38, 42), (48, 46), (56, 40), (62, 37) });
        room.Way(5, (6, 14), (18, 14)).Way(5, (48, 14), (61, 14)).Carve(33, 62, 35, 71).Way(4, (12, 45), (22, 46)).Way(4, (46, 50), (56, 51));
        room.Ledge(27, 18, 35, 19);
        // It has gone on collecting. By the Heir's time both ways through are well under, and half of the shelf has rusted off.
        if (down) room.Block(25, 31, 41, 32).Block(29, 30, 36, 30);
        else room.Block(17, 31, 41, 32).Block(22, 30, 36, 30);
        room.WaterLevel = down ? 22 : 11;
        Pole(room, 24, 9, 27);
        Pole(room, 34, 33, 71);
        // Past the end of the shelf, which is the way down.
        Pole(room, 42, 9, 44);
        Exit(room, "DMID_C01", 4, 14, -1, 0);
        Exit(room, "DMID_C03", 63, 14, 1, 0);
        Exit(room, "DMID_A04", 34, 71, 0, 1);
        Den(room, 36, 5, 0, -1);
        Spear(room, 52, 51);
        room.Fruit((12, 17), (56, 17), (36, 26), (16, 48), (30, 60));
        Weathered(room, 3);
        Scaffold(room, new[] { 28, 40 }, 40, 44, 49, 54);
        room.Way(2, (12, 44), (10, 34), (14, 24), (16, 19)).Way(2, (57, 51), (60, 40), (57, 28), (58, 19));
        Pole(room, 58, 30, 44);
        Pole(room, 10, 33, 41);
        return room;
    }

    /// <summary>Depot: the end of the line, and as dark as it gets. One more carriage, hanging where the floor gave way.</summary>
    private static Layout C03(bool down = false)
    {
        Layout room = Screens(down ? "dmid_c03down" : "dmid_c03", 2, 1);
        room.Carve(4, 10, 40, 22).Carve(41, 5, 96, 26).Carve(97, 8, 126, 18).Carve(107, 19, 109, 33);
        room.Block(14, 10, 20, 12).Block(30, 20, 40, 22).Block(52, 5, 58, 8).Block(86, 5, 96, 7);
        // The hanging carriage.
        if (!down) room.Block(60, 14, 80, 20).Carve(61, 16, 79, 18).Carve(60, 16, 60, 18).Carve(80, 16, 80, 18).Block(63, 21, 64, 26).Block(76, 21, 77, 26);
        else
        {
            // It has come down in the pit, with its back broken over the edge of the hole. There is still a way through it.
            Slab(room, 59, 14, 82, 10, 8);
            room.Way(3, (59, 9), (66, 8), (82, 5));
            room.Block(63, 24, 64, 26).Block(76, 22, 77, 26);
        }
        room.Platform(41, 48, 12).Platform(81, 90, 14);
        Pole(room, 46, 5, 21);
        Pole(room, 57, 9, 22);
        Pole(room, 83, 5, 21);
        Pole(room, 108, 8, 33);
        Exit(room, "DMID_C02", 4, 10, -1, 0);
        Exit(room, "DMID_A05", 108, 33, 0, 1);
        Drop(room, DeepwayGate.ToUpperInvariant(), 28, 10);
        Drop(room, "DMID_G05", 55, 9);
        Den(room, 126, 8, 1, 0);
        Spear(room, down ? 64 : 72, down ? 9 : 16);
        Gear(room, "TetherSpool", 120, 8);
        room.Fruit((26, 16), (50, 22), (66, down ? 19 : 17), (92, 20), (116, 15));
        Weathered(room, 3);
        room.Way(2, (20, 23), (28, 27), (44, 29)).Tunnel(44, 27, 44, 30).Tunnel(44, 30, 70, 30).Tunnel(70, 21, 70, 30);
        room.Tunnel(97, 24, 106, 24).Tunnel(97, 6, 118, 6).Tunnel(118, 6, 118, 7);
        return room;
    }

    /// <summary>Merchant: a warm little hollow at the end of a crooked passage. Bring pearls.</summary>
    private static Layout D01()
    {
        Layout room = Screens("dmid_d01", 1, 1);
        room.Tag = "SCAVTRADER";
        room.Way(5, (6, 12), (18, 12), (26, 16)).Cave(new[] { (26, 16), (34, 14), (50, 14), (58, 17) }, new[] { (26, 21), (32, 27), (44, 29), (54, 26), (58, 21) });
        room.Place("TradeOutpost", 44, 15, "0~130");
        room.Ledge(48, 21, 54, 22);
        // A bare shaft with something worth having at the top. Spears, rope or resin will all do it.
        room.Carve(7, 15, 10, 27).Block(10, 20, 10, 21).Fruit((8, 26));
        Exit(room, "DMID_A05", 4, 12, -1, 0);
        room.Door(PipeKind.ScavengerHole, "", 58, 17, 1, 0);
        Spear(room, 32, 15);
        room.Fruit((14, 15), (38, 26), (51, 18));
        Weathered(room, 3);
        Perch(room, 33, 15, 9);
        room.Way(2, (12, 16), (18, 24), (32, 26));
        return room;
    }
}
