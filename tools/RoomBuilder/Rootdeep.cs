using System;
using System.Linq;
using System.Text.RegularExpressions;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The Rootdeep: caves under everything, held up by roots, with the deep gate at the bottom. 18 rooms and 2 shelters.
/// The ways in are from the Middens, the Gutterlands and the Sluiceworks, and all three meet at the gate.
///   Dry: A01 threshold, A02 root hall, then the buried line (D), and through the temple by H01 and H03 to C01, the deep gate.
///   Wet: A01, A03 crawls, B01 drowned gallery, then the black lake (G), and through the temple by H02 to C01.
///   Between them: the great roots (F).
/// Past the gate, E01 is where the Heir's story ends.
/// </summary>
internal static partial class Rootdeep
{
    public static RegionPlan Region(Layout middensGate, Layout gutterlandsGate, Layout sluiceworksGate)
    {
        // No daylight gets down here. It is dark from the way in, and darker the further down.
        // The effect doesn't touch the water, so these are the same colours with darker water, from tools/palettes.py.
        int Murky(int palette) => palette switch { 74101 => 74102, 29 => 74103, 13 => 74104, 14 => 74105, _ => throw new ArgumentException($"no dark water for palette {palette}") };
        Look[] Dark(string amount) => Eras("", (13, 8)).Select(look => look with
        {
            Palette = Murky(look.Palette), Along = look.Along is { } along ? Murky(along) : null,
            // The Heir's fog has a seam across the middle of the screen, which only shows in the dark.
            Effects = Regex.Replace(look.Effects, @"Fog-[^,]*, ", "") + $"Darkness-{amount}-20-20, ",
        }).ToArray();
        // The game's own gold shimmer, a little at the gate and a lot beyond it. Rooms with it ignore the darkness, so their colours are dark themselves.
        Look[] Glowing(string amount) => Dark("0").Select(look => look with
        {
            Palette = look.Palette + 4, Along = look.Along + 4, Effects = look.Effects.Replace("Darkness-0-", $"VoidMelt-{amount}-"),
        }).ToArray();
        var region = new RegionPlan
        {
            Code = "DROT",
            Title = "The Rootdeep",
            // The name waits for the root hall, or for the drowned gallery on the wet way. The Heir's last room says nothing at all.
            Quiet = new[] { "drot_a01", "drot_a03", "drot_d01", "drot_f01", "drot_f03", "drot_g03", "drot_e01" },
            // The lake is named where it opens out, and the temple from the first room that is all its own.
            Named = { ("The Black Lake", new[] { "drot_g01", "drot_g02" }), ("The Buried Temple", new[] { "drot_h01", "drot_h02", "drot_h03", "drot_c01" }) },
            Style = Scenery.Roots,
            Looks = Dark("0.55"),
            Districts =
            {
                (Scenery.BuriedLine, Dark("0.6"), new[] { "drot_d01", "drot_d02", "drot_d03" }),
                (Scenery.Lakeside, Dark("0.6"), new[] { "drot_g01", "drot_g02", "drot_g03" }),
                (Scenery.Temple, Dark("0.65"), new[] { "drot_h01", "drot_h02", "drot_s02" }),
                // The nearer the gate, the more of it.
                (Scenery.Temple, Glowing("0.06"), new[] { "drot_h03" }),
                (Scenery.Temple, Glowing("0.12"), new[] { "drot_c01" }),
                (Scenery.Beyond, Glowing("0.4"), new[] { "drot_e01" }),
            },
            Rooms =
            {
                (middensGate, 0, 0), (gutterlandsGate, 20, -92), (sluiceworksGate, 290, -36), (A01(), 72, -20), (A02(), 186, -36), (A03(), 90, -88), (B01(), 204, -98),
                (D01(), 470, -6), (D02(), 684, -40), (D03(), 866, -10), (F01(), 470, -100), (F02(), 634, -160), (F03(), 460, -232),
                (G01(), 250, -180), (G02(), 400, -326), (G03(), 380, -412), (H01(), 866, -130), (H02(), 690, -300), (H03(), 1050, -200), (C01(), 1190, -290), (E01(), 1274, -387),
                (Shelter("drot_s01", "DROT_A02"), 188, 14), (Shelter("drot_s02", "DROT_H02"), 760, -240),
            },
        };

        foreach ((Layout room, _, _) in region.Rooms)
            if (!room.Gate && !room.Shelter) room.Tidy();

        void Live(string timelines, params (string Room, string Spawns)[] creatures)
        {
            foreach ((string room, string spawns) in creatures) region.Creatures.Add((timelines, room, spawns));
        }
        Live(Forebear, ("DROT_A01", "{0}-Black"), ("DROT_A02", "{0}-Spider-6"), ("DROT_B01", "{0}-Salamander"), ("DROT_D01", "{0}-DropBug-2, {1}-Small Centipede-3"), ("DROT_D02", "{0}-Black, {1}-Centipede"), ("DROT_D03", "{0}-Big Spider-2"), ("DROT_F01", "{0}-Spider-6"), ("DROT_F02", "{0}-Black, {1}-Centipede-2"), ("DROT_F03", "{0}-Small Centipede-3, {1}-Black, {2}-DropBug"), ("DROT_G01", "{2}-Salamander, {2}-Snail-2"), ("DROT_G02", "{0}-Salamander-2, {1}-JetFish-3, {2}-Leech-6"), ("DROT_G03", "{0}-Black, {2}-Leech-6"), ("DROT_H01", "{0}-Big Spider, {1}-Black, {2}-Spider-6"), ("DROT_H02", "{2}-Salamander-2, {0}-Big Spider"), ("DROT_H03", "{0}-DropBug-2, {1}-Black, {2}-Red"));
        Live(HeirWest, ("DROT_A01", "{0}-Black"), ("DROT_A02", "{0}-Red Centipede"), ("DROT_B01", "{0}-Salamander"), ("DROT_D01", "{0}-DropBug-2, {1}-Centipede"), ("DROT_D02", "{0}-Black, {1}-Red Centipede"), ("DROT_D03", "{0}-Big Spider-2"), ("DROT_F01", "{0}-Spider-8"), ("DROT_F02", "{0}-Black-2, {1}-Red Centipede"), ("DROT_F03", "{0}-Small Centipede-4, {1}-Black, {2}-DropBug"), ("DROT_G01", "{2}-Salamander, {0}-Black"), ("DROT_G02", "{0}-Salamander-2, {1}-Salamander, {2}-Leech-8"), ("DROT_G03", "{0}-Black, {2}-Leech-8"), ("DROT_H01", "{0}-Spitter Spider, {1}-Big Spider-2, {2}-Spider-8"), ("DROT_H02", "{2}-Salamander-2, {0}-Big Spider-2"), ("DROT_H03", "{0}-DropBug-2, {1}-Red, {2}-Red"));
        Live(HeirEast, ("DROT_A01", "{0}-Black-2"), ("DROT_A02", "{0}-Red Centipede"), ("DROT_B01", "{0}-Salamander-2"), ("DROT_D01", "{0}-DropBug-2, {1}-Centipede-2"), ("DROT_D02", "{0}-Black-2, {1}-Red Centipede"), ("DROT_D03", "{0}-Big Spider-3"), ("DROT_F01", "{0}-Spider-8"), ("DROT_F02", "{0}-Black-2, {1}-Red Centipede"), ("DROT_F03", "{0}-Small Centipede-4, {1}-Black-2, {2}-DropBug-2"), ("DROT_G01", "{2}-Salamander-2, {0}-Black"), ("DROT_G02", "{0}-Salamander-3, {1}-JetFish-3, {2}-Leech-9"), ("DROT_G03", "{2}-Salamander, {2}-Leech-9, {0}-Black"), ("DROT_H01", "{0}-Spitter Spider, {1}-Big Spider-2, {2}-Spider-8"), ("DROT_H02", "{2}-Salamander-3, {0}-Big Spider-2"), ("DROT_H03", "{0}-DropBug-2, {1}-Red, {2}-Red"));
        return region;
    }

    // What makes this region its own: nothing down here was built, except round the gate. Caves lean and narrow, roots stand in for poles,
    // and each room leads further down.

    /// <summary>Threshold: the last of the railway above, and a crooked way down round the first great root.</summary>
    private static Layout A01()
    {
        Layout room = Screens("drot_a01", 1, 2);
        room.Way(6, (7, 62), (20, 61), (34, 58), (50, 52), (52, 42), (38, 40)).Way(7, (38, 38), (25, 34)).Way(5, (25, 33), (14, 32), (10, 26)).Way(7, (10, 25), (11, 18), (18, 12)).Way(6, (18, 10), (36, 8), (52, 9), (61, 9));
        room.Way(5, (34, 24), (48, 25)).Way(5, (12, 47), (24, 48));
        Exit(room, DeepwayGate.ToUpperInvariant(), 4, 62, -1, 0);
        Exit(room, "DROT_A02", 63, 9, 1, 0);
        Drop(room, "DROT_A03", 42, 8);
        Den(room, 48, 25, 1, 0);
        Spear(room, 36, 25);
        Gear(room, "TetherSpool", 16, 48);
        room.Fruit((28, 63), (44, 57), (18, 51), (42, 28), (30, 13));
        Pole(room, 52, 42, 57);
        Pole(room, 10, 14, 34);
        Weathered(room, 3);
        room.Way(2, (24, 48), (32, 46), (38, 43)).Way(2, (12, 47), (10, 43), (20, 36)).Way(2, (14, 20), (28, 24), (34, 25));
        Burrow(room, 41, 9);
        return room;
    }

    /// <summary>Root hall: a long cave with one enormous root down through the middle of it. Over the shoulder of it, or in between.</summary>
    private static Layout A02()
    {
        Layout room = Screens("drot_a02", 2, 1);
        room.Cave(new[] { (4, 12), (16, 11), (30, 7), (50, 6), (66, 10), (80, 8), (98, 6), (114, 9), (131, 13) }, new[] { (4, 18), (14, 25), (30, 31), (52, 29), (68, 33), (90, 32), (108, 27), (122, 22), (131, 19) });
        // The root, with a gap through it.
        room.Block(60, 5, 74, 34).Carve(60, 14, 74, 18).Carve(64, 26, 70, 33).Way(3, (56, 25), (66, 26), (78, 25));
        room.Ledge(20, 17, 32, 18).Ledge(92, 16, 106, 17).Block(52, 5, 59, 9).Block(75, 5, 82, 9);
        room.Carve(66, 26, 68, 33);
        Pole(room, 67, 26, 33);
        Pole(room, 56, 10, 27);
        Pole(room, 79, 10, 27);
        Pole(room, 34, 7, 20);
        Pole(room, 90, 7, 20);
        Exit(room, "DROT_A01", 4, 12, -1, 0);
        Exit(room, "DROT_D01", 131, 13, 1, 0);
        Exit(room, "DROT_S01", 67, 33, 0, 1);
        Den(room, 95, 7, 0, -1);
        room.Place("DownstreamWornPainting3", 45, 17);
        Spear(room, 98, 18);
        room.Fruit((14, 20), (26, 27), (40, 25), (86, 26), (100, 25), (118, 19));
        Weathered(room, 4);
        room.Way(2, (10, 18), (16, 14)).Tunnel(60, 11, 74, 11);
        return room;
    }

    /// <summary>Crawls: no room to stand. Every way through is a squeeze, and they all cross in the middle.</summary>
    private static Layout A03()
    {
        Layout room = Screens("drot_a03", 1, 1);
        room.Way(5, (30, 27), (40, 28)).Way(6, (30, 16), (38, 16)).Way(4, (10, 20), (18, 21)).Way(5, (10, 7), (20, 7)).Way(4, (52, 20), (58, 19)).Way(5, (52, 8), (61, 8)).Carve(34, 28, 36, 33).Carve(4, 7, 8, 11);
        Pole(room, 35, 27, 33);
        Exit(room, GateName(RootGate), 4, 7, -1, 0);
        Exit(room, "DROT_A01", 35, 33, 0, 1);
        Exit(room, "DROT_B01", 63, 8, 1, 0);
        Gear(room, "TetherSpool", 12, 7);
        Spear(room, 56, 19);
        room.Fruit((12, 23), (16, 10), (34, 20), (54, 23), (38, 31));
        Weathered(room, 2);
        room.Way(2, (28, 28), (18, 23)).Way(2, (42, 28), (52, 22)).Way(2, (10, 19), (7, 14), (12, 10)).Way(2, (18, 20), (29, 17)).Way(2, (21, 8), (30, 15)).Way(2, (40, 17), (51, 20)).Way(2, (39, 15), (46, 9), (52, 8)).Way(2, (59, 18), (61, 12));
        room.Way(2, (22, 7), (36, 5), (46, 8));
        return room;
    }

    /// <summary>Drowned gallery: two pools with a dry hump between, and roots to climb along over the water.</summary>
    private static Layout B01()
    {
        Layout room = Screens("drot_b01", 2, 1);
        room.Cave(new[] { (4, 13), (12, 13), (22, 5), (46, 4), (58, 13), (74, 14), (84, 6), (108, 4), (118, 14), (131, 15) }, new[] { (4, 19), (14, 24), (34, 27), (56, 22), (72, 24), (96, 28), (116, 25), (131, 21) });
        room.WaterLevel = 11;
        room.Ledge(30, 15, 38, 16).Ledge(92, 16, 100, 17);
        // The way round under the hump, for anyone who can hold his breath.
        room.Way(3, (46, 5), (66, 5), (86, 6));
        Rail(room, 16, 29, 18);
        Rail(room, 39, 56, 18);
        Rail(room, 76, 91, 19);
        Rail(room, 101, 114, 19);
        Exit(room, "DROT_A03", 4, 13, -1, 0);
        Exit(room, "DROT_G01", 131, 15, 1, 0);
        // From the Sluiceworks: down through the roof, by the crawl over the hump.
        room.Carve(72, 24, 74, 33);
        Pole(room, 73, 14, 33);
        Exit(room, GateName(SluiceRootGate), 73, 33, 0, 1);
        Den(room, 100, 5, 0, -1);
        Spear(room, 66, 14);
        room.Fruit((22, 22), (34, 24), (48, 21), (82, 23), (96, 25), (122, 21));
        Weathered(room, 3);
        Pole(room, 25, 6, 18);
        Pole(room, 44, 5, 18);
        Pole(room, 88, 6, 19);
        Pole(room, 104, 5, 19);
        room.Way(2, (62, 20), (68, 27), (78, 27), (84, 24));
        Pole(room, 63, 14, 21);
        return room;
    }

    /// <summary>The deep gate: six symbols to stand under, and one door. All on one screen, so the answer can be seen while it is being given.</summary>
    private static Layout C01()
    {
        Layout room = Screens("drot_c01", 1, 1);
        // Rain never gets down here, and the chamber has a flood of its own.
        room.Dry = true;
        room.Cave(new[] { (4, 8), (53, 8) }, new[] { (4, 25), (10, 29), (20, 32), (36, 32), (47, 28), (53, 22) }).Carve(54, 8, 63, 13);
        room.Ledge(4, 19, 12, 20);
        Pole(room, 14, 8, 24);
        Rail(room, 13, 15, 21);
        Exit(room, "DROT_H03", 4, 21, -1, 0);
        Exit(room, "DROT_H02", 4, 8, -1, 0);
        Exit(room, "DROT_E01", 63, 8, 1, 0);
        for (int i = 0; i < 6; i++) room.Place("DownstreamGateSymbol", 19 + i * 6, 8);
        room.PlaceArea("DownstreamDeepGate", 55, 8, 56, 13);
        room.Fruit((9, 25), (30, 30));
        return room;
    }

    /// <summary>
    /// Beyond the gate: a broken balcony over a shaft five screens deep, with light at the bottom. The mod makes the fall slow, lights the five symbols of the key on the way past,
    /// and has someone waiting on the far shore. There is no way back up, and nothing here can hurt him.
    /// </summary>
    private static Layout E01()
    {
        Layout room = Screens("drot_e01", 1, 5);
        room.Dry = true;
        // Down from the door through a last tight way, and out under the roof of the shaft.
        room.Way(4, (6, 181), (15, 181), (19, 176), (16, 171), (22, 168));
        // How wide it is and where its middle is, from the top down. No two bays are alike, and it opens out the deeper it goes.
        var bays = new (int Y, int Middle, int Half)[]
        {
            (178, 40, 5), (174, 38, 14), (166, 36, 19), (157, 37, 18), (150, 40, 9), (146, 41, 8), (138, 38, 15), (129, 34, 20), (121, 32, 18), (114, 29, 9), (110, 29, 9),
            (102, 33, 19), (94, 37, 22), (86, 39, 17), (80, 40, 10), (76, 40, 10), (68, 36, 21), (58, 33, 25), (50, 31, 19), (45, 30, 13), (41, 30, 13), (34, 32, 24), (26, 34, 29), (10, 34, 30), (3, 34, 30),
        };
        for (int i = 1; i < bays.Length; i++)
            for (int y = bays[i].Y; y <= bays[i - 1].Y; y++)
            {
                double t = (y - bays[i].Y) / (double)(bays[i - 1].Y - bays[i].Y);
                t = t * t * (3 - 2 * t);
                int middle = (int)Math.Round(bays[i].Middle + (bays[i - 1].Middle - bays[i].Middle) * t), half = (int)Math.Round(bays[i].Half + (bays[i - 1].Half - bays[i].Half) * t);
                room.Carve(middle - half, y, middle + half, y);
            }
        // The balcony, broken off short, and what is left of the other end of it.
        room.Block(14, 153, 26, 166).Block(27, 157, 28, 166).Block(29, 161, 30, 166).Block(52, 155, 58, 163).Carve(16, 167, 27, 172);
        // Roots hang in it. The first can be climbed down, for anyone who would rather look before letting go.
        Pole(room, 34, 141, 175);
        Pole(room, 52, 124, 137);
        Pole(room, 19, 118, 128);
        Pole(room, 18, 92, 101);
        Pole(room, 51, 82, 95);
        Pole(room, 14, 56, 66);
        Pole(room, 46, 62, 72);
        Pole(room, 56, 20, 30);
        Pole(room, 12, 22, 32);
        // The bottom: still water he comes down in, a beach, and a low step on the far side.
        for (int x = 0; x < 68; x++) room.Block(x, 0, x, x < 10 ? 9 - x / 2 : x < 34 ? 3 : x < 42 ? 3 + (x - 33) * 5 / 8 : x < 60 ? 8 : 11);
        room.WaterLevel = 6;
        room.Bare = true;
        // Darker the further he falls, until the light at the bottom.
        room.Dusk = new[] { 0.15, 0.5, 0.72, 0.86, 0.72 };
        Exit(room, "DROT_C01", 4, 181, -1, 0);
        foreach ((int x, int y) in new[] { (38, 138), (33, 102), (38, 86), (35, 60), (32, 32) }) room.Place("DownstreamLastSymbol", x, y);
        room.PlaceArea("DownstreamEnding", 47, 9, 53, 13);
        Weathered(room, 4);
        return room;
    }
}
