using System.Linq;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The East Wall: the side of the iterator that still works. 6 rooms and 2 shelters so far, out of about 25, with a stand-in tower on top.
///   Outside: A01 runoff, A02 downpipes, B01 gutters. Ropes, or a sail in the updrafts.
///   Inside: A01, A03 lamp gallery, A04 lift shaft, B01. Longer, but all of it on foot.
/// The two meet halfway up (A02 and A04), so either can be left for the other.
/// The iterator is further east, so the wall is on the right and the sky on the left.
/// </summary>
internal static class EastWall
{
    public static RegionPlan Region(Layout sluiceworksGate)
    {
        var region = new RegionPlan
        {
            Code = "DEWL",
            Title = "East Wall",
            Style = Scenery.EastWall,
            Looks = new Look[]
            {
                new("", 29, "Fog-0.2-20-20, ", null, (5, 3)),
                new("-downstreamheirwest", 13, "Fog-0.35-20-20, Desaturation-0.15-20-20, ", null, (5, 3), Rain: LightRain),
                new("-downstreamheireast", 14, "Fog-0.4-20-20, ", null, (5, 3)),
            },
            Rooms =
            {
                (sluiceworksGate, 0, 0), (A01(), 106, 2), (A03(), 252, -8), (A02(), 212, 78), (A04(), 360, 58), (B01(), 290, 184), (T01(), 312, 252),
                (Shelter("dewl_s01", "DEWL_A02"), 286, 78), (Shelter("dewl_s02", "DEWL_B01"), 396, 190),
            },
        };
        // Dark enough for the lantern mice to light it, wherever there are any. Their glow, and how dark the game thinks a room is, both come
        // from the palette, and the game's own mouse rooms use 10, which is as dark as it gets.
        region.Districts.Add((Scenery.EastHalls, region.Looks.Select(look => look.Suffix == "-downstreamheirwest" ? look : look with { Along = 10, Blend = 0.5f }).ToArray(), new[] { "dewl_a03" }));
        region.Districts.Add((Scenery.EastHalls, region.Looks, new[] { "dewl_a04", "dewl_t01", "dewl_s01", "dewl_s02" }));

        foreach ((Layout room, _, _) in region.Rooms)
            if (!room.Gate && !room.Shelter) room.Tidy();

        void Live(string timelines, params (string Room, string Spawns)[] creatures)
        {
            foreach ((string room, string spawns) in creatures) region.Creatures.Add((timelines, room, spawns));
        }
        Live(Forebear, ("DEWL_A01", "{0}-Blue"), ("DEWL_A02", "{0}-CicadaA-2"), ("DEWL_A03", "{0}-Mouse-3"), ("DEWL_A04", "{0}-Blue"), ("DEWL_B01", "{0}-Cyan"));
        Live(HeirWest, ("DEWL_A01", "{0}-Blue"), ("DEWL_A03", "{0}-White"), ("DEWL_A04", "{0}-Mouse"), ("DEWL_B01", "{0}-Blue"));
        Live(HeirEast, ("DEWL_A01", "{0}-Blue-2"), ("DEWL_A02", "{0}-CicadaA"), ("DEWL_A03", "{0}-Mouse-2"), ("DEWL_A04", "{0}-Blue"), ("DEWL_B01", "{0}-Cyan"));
        return region;
    }

    // What makes this region its own: it was built to shed water and somebody still looks after it. Outside there are gutters, downpipes and
    // steady updrafts off the wet stone. Inside everything is level, evenly spaced and lit.

    /// <summary>Takes the back wall away, so there is only sky and far-off towers behind.</summary>
    private static void Sky(Layout room, int left, int bottom, int right, int top) => room.Fill(room.Backing, left, bottom, right, top, false);

    /// <summary>Runoff: where everything the wall sheds ends up. Shallow water, then the first steps up, with an updraft to practise on.</summary>
    private static Layout A01()
    {
        Layout room = Screens("dewl_a01", 2, 1);
        room.Cave(new[] { (4, 10), (18, 10), (26, 6), (52, 5), (60, 9), (70, 9), (80, 11), (118, 11) }, new[] { (4, 15), (12, 20), (18, 37), (118, 37) });
        Sky(room, 19, 5, 113, 37);
        // The wall, with the way in at its foot and a gutter over it.
        room.Carve(119, 11, 131, 16).Carve(119, 27, 131, 33);
        room.Ledge(106, 19, 118, 20).Ledge(36, 15, 48, 16).Block(84, 11, 92, 13);
        room.WaterLevel = 8;
        Pole(room, 109, 11, 22);
        Pole(room, 117, 21, 30);
        Pole(room, 42, 5, 14);
        Exit(room, "GATE_DSLU_DEWL", 4, 10, -1, 0);
        Exit(room, "DEWL_A03", 131, 11, 1, 0);
        Exit(room, "DEWL_A02", 131, 27, 1, 0);
        Den(room, 74, 10, 0, -1);
        // Falling out of this one only costs a few steps.
        Gear(room, "SailSeed", 88, 14);
        room.PlaceUpdraft(96, 11, 103, 30);
        Gear(room, "TetherSpool", 112, 21);
        Spear(room, 42, 17);
        room.Fruit((8, 14), (110, 17), (124, 32), (126, 15));
        Weathered(room, 3);
        return room;
    }

    /// <summary>Downpipes: the outside of the wall, three screens of it. Poles where the pipes are whole, and gaps where they are not.</summary>
    private static Layout A02()
    {
        var room = new Layout("dewl_a02", 68, 114) { OpenBorder = true };
        room.Block(0, 0, 67, 113);
        room.Cameras.AddRange(new[] { (-20, -20), (-20, 740), (-20, 1500) });
        room.Fill(room.Solid, 2, 6, 47, 113, false);
        // A buttress at the foot, which is where the pipe from below comes out.
        room.Block(0, 6, 3, 30).Block(4, 13, 11, 26).Block(12, 13, 13, 20);
        room.Fill(room.Backing, 4, 6, 11, 12);
        // Panels behind the climb, never behind the open sky.
        foreach ((int bottom, int top) in new[] { (6, 21), (24, 39), (42, 63), (66, 81), (86, 97), (100, 113) }) room.Fill(room.Backing, 42, bottom, 47, top);

        // Screen 1: a whole downpipe, then a gutter, then nothing for a rope's length.
        Pole(room, 45, 6, 24);
        room.Ledge(35, 22, 43, 23).Block(46, 22, 47, 23);
        room.Ledge(36, 40, 43, 41).Block(46, 40, 47, 41);
        Pole(room, 45, 38, 48);
        // Screen 2: a nook with a shelter, more pipe, and the way in to the lift shaft.
        room.Carve(48, 44, 63, 49);
        Pole(room, 40, 42, 60);
        room.Ledge(26, 58, 35, 59).Ledge(39, 64, 47, 65);
        Pole(room, 46, 66, 75);
        room.Carve(48, 71, 63, 76);
        // Screen 3: another gap, with a stub to hook on the way, then the gutter along the top.
        room.Ledge(33, 84, 42, 85);
        Pole(room, 38, 86, 91);
        room.Block(22, 98, 36, 99).Block(41, 98, 47, 99);
        room.Carve(48, 100, 63, 105);

        Exit(room, "DEWL_A01", 4, 6, -1, 0);
        Exit(room, "DEWL_S01", 63, 44, 1, 0);
        Exit(room, "DEWL_A04", 63, 71, 1, 0);
        Exit(room, "DEWL_B01", 63, 100, 1, 0);
        Den(room, 47, 28, 1, 0);
        Gear(room, "SailSeed", 9, 6);
        Gear(room, "SailSeed", 30, 60);
        Gear(room, "TetherSpool", 39, 24);
        Gear(room, "ClingResin", 13, 21);
        Gear(room, "TetherSpool", 38, 24);
        Gear(room, "TetherSpool", 54, 44);
        Gear(room, "TetherSpool", 53, 71);
        Gear(room, "TetherSpool", 54, 71);
        Gear(room, "SailSeed", 56, 100);
        Spear(room, 30, 6);
        Spear(room, 58, 71);
        room.Fruit((38, 20), (38, 38), (57, 49), (43, 63), (57, 76), (55, 105));
        // The first carries a sail to the ledge outside the shelter, the second to the top. They are apart, so changing over takes a glide.
        room.PlaceUpdraft(16, 6, 24, 66);
        room.PlaceUpdraft(4, 60, 11, 110);
        room.Soften(3);
        return room;
    }

    /// <summary>Lamp gallery: straight halls inside the wall, one over the other, with the pillars all the same distance apart.</summary>
    private static Layout A03()
    {
        Layout room = Screens("dewl_a03", 2, 1);
        room.Carve(4, 6, 124, 12).Carve(12, 18, 58, 24).Carve(76, 18, 124, 28).Carve(59, 20, 75, 22);
        foreach (int x in new[] { 22, 48, 86, 112 }) room.Block(x, 6, x + 5, 6).Block(x, 11, x + 5, 12);
        foreach (int x in new[] { 26, 42 }) room.Block(x, 18, x + 4, 19);
        room.Carve(16, 13, 18, 17).Carve(66, 13, 68, 19).Carve(116, 13, 118, 17);
        room.Platform(16, 18, 17).Platform(66, 68, 19).Platform(116, 118, 17);
        Pole(room, 17, 6, 20);
        Pole(room, 67, 6, 22);
        Pole(room, 117, 6, 20);
        room.Ledge(92, 23, 104, 24);
        Pole(room, 90, 18, 26);
        room.Carve(99, 29, 101, 33);
        Pole(room, 100, 25, 33);
        Exit(room, "DEWL_A01", 4, 6, -1, 0);
        Exit(room, "DEWL_A04", 100, 33, 0, 1);
        Den(room, 124, 6, 1, 0);
        Spear(room, 52, 18);
        Gear(room, "SailSeed", 80, 18);
        room.Fruit((34, 12), (60, 12), (78, 12), (36, 24), (108, 28), (122, 28));
        Weathered(room, 2);
        // Service crawlways, over the first hall and under the second.
        room.Tunnel(8, 13, 8, 28).Tunnel(8, 28, 52, 28).Tunnel(52, 25, 52, 28).Tunnel(74, 13, 74, 16).Tunnel(74, 16, 82, 16).Tunnel(82, 16, 82, 17).Platform(82, 82, 17).Platform(8, 8, 13);
        Pole(room, 8, 6, 12);
        Pole(room, 52, 18, 26);
        Pole(room, 74, 6, 14);
        return room;
    }

    /// <summary>Lift shaft: a lift that stopped halfway, with landings on either side.</summary>
    private static Layout A04()
    {
        Layout room = Screens("dewl_a04", 1, 2);
        room.Carve(26, 8, 45, 68);
        // The lift, and what it hung from.
        room.Block(29, 27, 42, 28).Block(29, 34, 42, 35).Block(29, 29, 30, 31);
        room.Carve(8, 8, 25, 13).Carve(4, 44, 25, 49).Carve(46, 20, 60, 25).Carve(46, 52, 62, 57).Carve(10, 58, 25, 63);
        Pole(room, 27, 8, 32);
        Pole(room, 44, 8, 46);
        Pole(room, 35, 36, 71);
        Pole(room, 28, 40, 62);
        room.Platform(26, 28, 38).Platform(43, 45, 38).Platform(29, 34, 44).Platform(36, 45, 52).Platform(26, 34, 58);
        room.Carve(34, 69, 36, 71);
        Drop(room, "DEWL_A03", 14, 8);
        Exit(room, "DEWL_A02", 4, 44, -1, 0);
        Exit(room, "DEWL_B01", 35, 71, 0, 1);
        Den(room, 60, 20, 1, 0);
        Spear(room, 36, 29);
        Gear(room, "TetherSpool", 51, 52);
        Gear(room, "SailSeed", 14, 58);
        room.Fruit((20, 13), (54, 25), (12, 49), (50, 57), (18, 63));
        Weathered(room, 2);
        room.Tunnel(56, 26, 56, 51).Platform(56, 56, 51).Tunnel(10, 50, 10, 57).Platform(10, 10, 57);
        Pole(room, 56, 20, 27);
        Pole(room, 10, 44, 51);
        return room;
    }

    /// <summary>Gutters: the wall steps back here, and each step has a channel along it. Up the faces with gear, or through the drains behind.</summary>
    private static Layout B01()
    {
        Layout room = Screens("dewl_b01", 2, 2);
        room.OpenBorder = true;
        room.Fill(room.Solid, 2, 8, 127, 75, false);
        room.Block(0, 8, 3, 34).Block(4, 14, 14, 28).Block(15, 14, 17, 21);
        room.Fill(room.Backing, 4, 8, 14, 13);
        // The steps.
        room.Block(62, 8, 135, 19).Block(86, 20, 135, 37).Block(108, 38, 135, 75);
        room.Ledge(54, 18, 61, 19).Ledge(78, 36, 85, 37).Ledge(98, 55, 107, 56);
        room.Block(60, 20, 61, 20).Block(84, 38, 85, 38);
        room.Fill(room.Backing, 70, 20, 85, 32);
        room.Fill(room.Backing, 94, 38, 107, 54);
        room.Fill(room.Backing, 100, 57, 107, 75);
        // A signal mast, standing clear of the wall. Slow to climb, but a sail from the top reaches the second step or the third.
        Scaffold(room, new[] { 44, 48, 53 }, 8, 15, 23, 31, 38, 46, 54, 61);
        Gear(room, "SailSeed", 46, 62);
        Gear(room, "ClingResin", 17, 22);
        // Downpipes, whole on the first step and broken on the others.
        Pole(room, 58, 8, 17);
        Pole(room, 83, 20, 30);
        Pole(room, 105, 45, 54);
        room.Carve(118, 38, 131, 43).Carve(108, 38, 117, 41).Carve(108, 57, 122, 62);
        Exit(room, "DEWL_A02", 4, 8, -1, 0);
        Drop(room, "DEWL_A04", 40, 8);
        Exit(room, "DEWL_S02", 131, 38, 1, 0);
        room.Carve(115, 63, 117, 71);
        Pole(room, 116, 57, 71);
        Exit(room, "DEWL_T01", 116, 71, 0, 1);
        Den(room, 122, 57, 1, 0);
        Gear(room, "SailSeed", 24, 8);
        Gear(room, "TetherSpool", 66, 20);
        Gear(room, "TetherSpool", 67, 20);
        Gear(room, "TetherSpool", 92, 38);
        Gear(room, "SailSeed", 96, 38);
        Spear(room, 50, 8);
        Spear(room, 112, 57);
        room.Fruit((9, 13), (57, 16), (80, 34), (112, 41), (101, 53), (112, 62));
        room.PlaceUpdraft(30, 9, 38, 44);
        room.PlaceUpdraft(87, 38, 93, 68);
        Weathered(room, 3);
        // Drains behind the faces. Each comes up through a grating on the next step.
        room.Tunnel(62, 10, 74, 10).Tunnel(74, 10, 74, 19).Platform(74, 74, 19);
        room.Tunnel(86, 22, 98, 22).Tunnel(98, 22, 98, 37).Platform(98, 98, 37);
        room.Tunnel(112, 42, 112, 56).Platform(112, 112, 56);
        Pole(room, 112, 38, 43);
        return room;
    }

    /// <summary>The stand-in for the east tower. Everything in it is even, clean and in its place, unlike the other one.</summary>
    private static Layout T01()
    {
        Layout room = Screens("dewl_t01", 1, 1);
        // The Heir starts here, and the game drops new players in at (15, 25).
        room.Carve(9, 8, 58, 30);
        room.Block(28, 8, 39, 9).Block(9, 28, 18, 30).Block(49, 28, 58, 30).Block(9, 17, 13, 18).Block(54, 17, 58, 18);
        Pole(room, 20, 8, 27);
        Pole(room, 47, 8, 27);
        room.Platform(14, 19, 18).Platform(48, 53, 18);
        room.Place("DownstreamBeacon", 34, 10);
        room.Place("DownstreamKeyPainting", 34, 19);
        room.Place("DownstreamSailSeed", 56, 19);
        room.Fruit((24, 30), (43, 30));
        Drop(room, "DEWL_B01", 52, 8);
        room.Soften(3);
        return room;
    }
}
