using System;
using System.Linq;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;
using static Downstream.RoomBuilder.WestWall;

namespace Downstream.RoomBuilder;

/// <summary>
/// The East Wall: the side of the iterator that still works. 21 rooms in four bands, with the east spire on top.
///   Foot: A01 runoff, then A02 downpipes outside, or A03 lamp gallery and A04 lift shaft inside. B01 gutters is where they meet.
///   Shed: C01 weir, then C02 the long glide outside, or C03 switch room and C04 coil shaft inside. C05 aqueduct, and C06 the ring out over the drop.
///   Cloudline: D01 rain steps, then D02 spouts outside, or D03 pumps inside. They come into D04 reservoir from opposite ends.
///   Crown: E01 vent stack, which has to be climbed with gear, E03 conduit, E02 signal deck, with the gate to the spire. No rain gets this high.
/// The outside is the way most people should go. It is a wall for flying up: warm air comes off it all the way, and ropes are for when that goes wrong.
/// The inside needs no gear but is the harder way. It is lit and level, and still switched on: coils that kill at a touch, and weak gravity.
/// From C01 up the open rooms have no floor. Shelters: S01 off the downpipes, S02 off the gutters and S03 at the top.
/// The gate to the Cable Canopy is at C06, where a cable runs in under the rim of the ring.
/// The iterator is further east, so the wall is on the right and the sky on the left.
/// </summary>
internal static class EastWall
{
    private const string Clouds = "AboveCloudsView-1-20-20, ", WeakGravity = "ZeroG-0.6-20-20, ZeroGSpecks-0.15-20-20, ";

    public static RegionPlan Region(Layout sluiceworksGate, Layout spireGate, Layout canopyGate)
    {
        var region = new RegionPlan
        {
            Code = "DEWL",
            Title = "East Wall",
            // Nothing is shown until the first open air, whichever way they climb.
            Quiet = new[] { "dewl_a01", "dewl_a03", "dewl_a04" },
            Style = Scenery.EastWall,
            CloudsFrom = 10500,
            CloudsTo = 22500,
            Looks = new Look[]
            {
                new("", 29, "Fog-0.2-20-20, ", null, (5, 3)),
                new("-downstreamheirwest", 13, "Fog-0.35-20-20, Desaturation-0.15-20-20, ", null, (5, 3), Rain: LightRain),
                new("-downstreamheireast", 14, "Fog-0.4-20-20, ", null, (5, 3)),
            },
            Rooms =
            {
                (sluiceworksGate, 0, 0), (A01(), 106, 2), (A03(), 252, -8), (A02(), 212, 78), (A04(), 360, 58), (B01(), 290, 184),
                (C01(), 300, 246), (C02(), 250, 364), (C03(), 442, 250), (C04(), 420, 330), (C05(), 340, 502), (C06(), 196, 520),
                (D01(), 330, 600), (D02(), 290, 718), (D03(), 420, 670), (D04(), 350, 856),
                (E01(), 310, 974), (E03(), 400, 970), (E02(), 330, 1074), (spireGate, 300, 1120), (canopyGate, 98, 530), (Shelter("dewl_s03", "DEWL_E02"), 430, 1074),
                (Shelter("dewl_s01", "DEWL_A02"), 286, 78), (Shelter("dewl_s02", "DEWL_B01"), 396, 190),
            },
        };
        // Dark enough for the lantern mice to light it, wherever there are any. Their glow, and how dark the game thinks a room is, both come
        // from the palette, and the game's own mouse rooms use 10, which is as dark as it gets.
        region.Districts.Add((Scenery.EastHalls, region.Looks.Select(look => look.Suffix == "-downstreamheirwest" ? look : look with { Along = 10, Blend = 0.5f }).ToArray(), new[] { "dewl_a03" }));
        region.Districts.Add((Scenery.EastHalls, region.Looks, new[] { "dewl_a04", "dewl_c03", "dewl_d04", "dewl_s01", "dewl_s02", "dewl_s03" }));
        Look[] With(string more) => region.Looks.Select(look => look with { Effects = look.Effects + more }).ToArray();
        region.Districts.Add((Scenery.EastHalls, With(WeakGravity), new[] { "dewl_c04", "dewl_d03", "dewl_e03" }));
        region.Districts.Add((Scenery.EastHeights, With(Clouds), new[] { "dewl_d01", "dewl_d02", "dewl_e01", "dewl_e02" }));
        region.Districts.Add((Scenery.EastHeights, region.Looks, new[] { "dewl_c01", "dewl_c02", "dewl_c05", "dewl_c06" }));

        // By the Heir's time the water has had its way with it, and storms with the rest.
        foreach ((string room, Layout instead) in new[]
        {
            ("DEWL_A02", A02(true)), ("DEWL_A03", A03(true)), ("DEWL_A04", A04(true)), ("DEWL_B01", B01(true)),
            ("DEWL_C01", C01(true)), ("DEWL_C02", C02(true)), ("DEWL_C03", C03(true)), ("DEWL_C05", C05(true)), ("DEWL_C06", C06Fallen()),
            ("DEWL_D01", D01(true)), ("DEWL_D02", D02(true)), ("DEWL_D03", D03(true)), ("DEWL_D04", D04(true)), ("DEWL_E01", E01(true)), ("DEWL_E02", E02(true)),
        })
            region.Changed.Add(($"{HeirWest},{HeirEast}", room, instead));
        foreach (Layout room in region.Rooms.Select(r => r.Room).Concat(region.Changed.Select(c => c.Instead)))
            if (!room.Gate && !room.Shelter) room.Tidy();

        void Live(string timelines, params (string Room, string Spawns)[] creatures)
        {
            foreach ((string room, string spawns) in creatures) region.Creatures.Add((timelines, room, spawns));
        }
        Live(Forebear, ("DEWL_A01", "{0}-Blue"), ("DEWL_A02", "{0}-CicadaA-2"), ("DEWL_A03", "{0}-Mouse-3"), ("DEWL_A04", "{0}-Blue"), ("DEWL_B01", "{0}-Cyan"),
            ("DEWL_C01", "{0}-Blue-2"), ("DEWL_C02", "{0}-CicadaA-2"), ("DEWL_C05", "{0}-Cyan"), ("DEWL_C06", "{0}-CicadaB-3"), ("DEWL_D01", "{0}-White"),
            ("DEWL_D02", "{0}-CicadaB-2"), ("DEWL_D03", "{0}-Bro"), ("DEWL_D04", "{0}-Salamander-2"), ("OFFSCREEN", "0-Vulture-2"));
        Live(HeirWest, ("DEWL_A01", "{0}-Blue"), ("DEWL_A03", "{0}-Salamander"), ("DEWL_A04", "{0}-Mouse"), ("DEWL_B01", "{0}-Blue"),
            ("DEWL_C01", "{0}-White"), ("DEWL_C05", "{0}-White-2"), ("DEWL_C06", "{0}-CicadaB"), ("DEWL_D01", "{0}-White"), ("DEWL_D03", "{0}-Bro"),
            ("DEWL_D04", "{0}-Salamander"), ("OFFSCREEN", "0-Vulture-1"));
        Live(HeirEast, ("DEWL_A01", "{0}-Blue-2"), ("DEWL_A02", "{0}-CicadaA"), ("DEWL_A03", "{0}-Salamander-2"), ("DEWL_A04", "{0}-Blue"), ("DEWL_B01", "{0}-Cyan"),
            ("DEWL_C01", "{0}-Blue-2"), ("DEWL_C02", "{0}-CicadaA-2"), ("DEWL_C05", "{0}-Cyan-2"), ("DEWL_C06", "{0}-CicadaB-3"), ("DEWL_D01", "{0}-White-2"),
            ("DEWL_D02", "{0}-CicadaB"), ("DEWL_D03", "{0}-Bro-2"), ("DEWL_D04", "{0}-Salamander-3"), ("OFFSCREEN", "0-Vulture-2"));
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
        // On foot it is a pole, a hatch and another pole. With a sail it is one ride.
        room.Carve(108, 19, 110, 20).Platform(108, 110, 20);
        Pole(room, 109, 11, 22);
        Pole(room, 117, 21, 30);
        // A dry way over the pool, along what is left of a rail.
        room.Carve(41, 15, 43, 16).Platform(41, 43, 16);
        Pole(room, 42, 5, 21);
        Pole(room, 24, 6, 20);
        Rail(room, 24, 86, 20);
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
    private static Layout A02(bool down = false)
    {
        var room = new Layout(down ? "dewl_a02down" : "dewl_a02", 68, 114) { OpenBorder = true };
        room.Block(0, 0, 67, 113);
        room.Cameras.AddRange(new[] { (-20, -20), (-20, 740), (-20, 1500) });
        room.Fill(room.Solid, 0, 6, 47, 113, false);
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
        // Someone on a rope can swing across to this and over the gutter.
        Pole(room, 39, 95, 103);
        room.Block(22, 98, 36, 99).Block(41, 98, 47, 99);
        room.Carve(48, 100, 63, 105);

        if (down)
        {
            // The pipe has burst in the middle, one gutter hangs by its end, and the one along the top came down on the ledge by the shelter.
            room.Fill(room.VerticalPole, 45, 13, 45, 18, false);
            room.Fill(room.Solid, 36, 40, 43, 41, false);
            Slab(room, 30, 33, 43, 41, 2);
            room.Fill(room.Solid, 22, 98, 30, 99, false);
            Slab(room, 25, 68, 36, 61, 3);
            Falls(room, 38, 40, 98);
            Falls(room, 27, 29, 33);
            room.WaterLevel = 7;
        }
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
        room.PlaceUpdraft(4, 60, 11, down ? 112 : 110);
        room.Soften(3);
        return room;
    }

    /// <summary>Lamp gallery: straight halls inside the wall, one over the other, with the pillars all the same distance apart.</summary>
    private static Layout A03(bool down = false)
    {
        Layout room = Screens(down ? "dewl_a03down" : "dewl_a03", 2, 1);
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
        if (down)
        {
            // The lower hall has flooded, and the floor between the two has given way.
            room.WaterLevel = 9;
            room.Carve(57, 13, 64, 19);
            Slab(room, 53, 7, 64, 12, 3);
            Pole(room, 62, 13, 22);
        }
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
    private static Layout A04(bool down = false)
    {
        Layout room = Screens(down ? "dewl_a04down" : "dewl_a04", 1, 2);
        room.Carve(26, 8, 45, 68);
        // The lift, and what it hung from.
        room.Block(29, 27, 42, 28).Block(29, 34, 42, 35).Block(29, 29, 30, 31);
        room.Carve(8, 8, 25, 13).Carve(4, 44, 25, 49).Carve(46, 20, 60, 25).Carve(46, 52, 62, 57).Carve(10, 58, 25, 63);
        Pole(room, 27, 8, 32);
        Pole(room, 44, 8, 46);
        Pole(room, 35, down ? 46 : 36, 71);
        Pole(room, 28, 40, 62);
        room.Platform(26, 28, 38).Platform(43, 45, 38).Platform(29, 34, 44).Platform(36, 45, 52).Platform(26, 34, 58);
        room.Carve(34, 69, 36, 71);
        if (down)
        {
            // The rope went at last. The lift got stuck on its corner, over the water.
            Tip(room, 29, 27, 42, 35, 35.5, 31, 32, 0, -4);
            room.Platform(26, 31, 38).Platform(39, 45, 38);
            room.Fill(room.Backing, 26, 8, 45, 68);
            room.WaterLevel = 12;
        }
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
    private static Layout B01(bool down = false)
    {
        Layout room = Screens(down ? "dewl_b01down" : "dewl_b01", 2, 2);
        room.OpenBorder = true;
        room.Fill(room.Solid, 0, 8, 127, 75, false);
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
        if (!down) Scaffold(room, new[] { 44, 48, 53 }, 8, 15, 23, 31, 38, 46, 54, 61);
        else
        {
            // A storm snapped it, and it lies from the stump to the second step. Columns 70 to 75 are cut out of this room later.
            Scaffold(room, new[] { 44, 48, 53 }, 8, 15, 23);
            Slab(room, 54, 24, 69, 32, 2);
            Slab(room, 76, 33, 85, 38, 2);
            Open(room, 98, 54, 103, 56);
            room.WaterLevel = 9;
        }
        Gear(room, "SailSeed", down ? 64 : 46, down ? 31 : 62);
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
        Exit(room, "DEWL_C01", 116, 71, 0, 1);
        Den(room, 122, 57, 1, 0);
        Gear(room, "SailSeed", 24, 8);
        Gear(room, "TetherSpool", 66, 20);
        Gear(room, "TetherSpool", 67, 20);
        Gear(room, "TetherSpool", 92, 38);
        Gear(room, "SailSeed", 96, 38);
        Spear(room, 50, 8);
        Spear(room, 112, 57);
        room.Fruit((9, 13), (57, 16), (80, down ? 28 : 34), (112, 41), (down ? 106 : 101, down ? 50 : 53), (112, 62));
        room.PlaceUpdraft(30, 9, 38, 44);
        room.PlaceUpdraft(87, 38, 93, 68);
        Weathered(room, 3);
        // Drains behind the faces. Each comes up through a grating on the next step.
        room.Tunnel(62, 10, 74, 10).Tunnel(74, 10, 74, 19).Platform(74, 74, 19);
        room.Tunnel(86, 22, 98, 22).Tunnel(98, 22, 98, 37).Platform(98, 98, 37);
        room.Tunnel(112, 42, 112, 56).Platform(112, 112, 56);
        // And the cistern they all emptied into, behind the second step.
        room.Tunnel(99, 22, 101, 22).Carve(102, 22, 128, 31).Block(104, 30, 107, 31).Block(110, 22, 112, 23).Block(119, 22, 121, 24).Block(122, 22, 122, 22);
        Pole(room, 115, 25, 31);
        Pole(room, 112, 38, 43);
        return room;
    }

    // --- Shed: where the water goes over the edge, and there stops being a floor ---

    private static void Falls(Layout room, int left, int right, int y)
    {
        for (int x = left; x <= right; x++) room.Falls.Add((x, y));
    }

    /// <summary>Something to hook a rope on, just above a step and in the gap between it and the wall, so it can be climbed past.</summary>
    private static void Bracket(Layout room, int wall, int step) => room.Block(wall - 1, step + 5, wall, step + 6);

    /// <summary>A stump of the same wall a long way off, with its top broken. Only to look at.</summary>
    internal static void Remains(Layout room, int left, int right, int top)
    {
        for (int x = Math.Max(0, left); x <= Math.Min(room.Width - 1, right); x++)
        {
            int edge = Math.Min(x - left, right - x), high = top - Math.Max(0, 3 - edge) * 3 - Scenery.Hash(x / 2, top, 5) % 4;
            for (int y = 0; y <= Math.Min(room.Height - 1, high); y++) if (y % 13 != 9 || (x - left) % 5 == 1) room.Distant[x, y] = true;
        }
    }

    /// <summary>Weir: one long channel out from the wall, spilling off the end.</summary>
    private static Layout C01(bool down = false)
    {
        Layout room = Screens(down ? "dewl_c01down" : "dewl_c01", 2, 1);
        room.OpenBorder = true;
        Open(room, 0, 0, 88, 37);
        room.Block(down ? 64 : 30, 9, 88, 10).Block(74, 5, 88, 8).Block(80, 0, 88, 4);
        if (!down)
        {
            room.Block(30, 11, 31, 12);
            Falls(room, 27, 29, 10);
            // A roof over part of it, on posts.
            room.Ledge(44, 23, 62, 24);
            Pole(room, 47, 11, 22);
            Pole(room, 59, 11, 22);
        }
        else
        {
            // It snapped, and the end hangs down out of sight. The roof slid along and stopped against what is left.
            Slab(room, 42, 0, 64, 10, 3);
            Sink(room, 42, 64);
            Slab(room, 61, 18, 73, 11, 2);
            Falls(room, 16, 18, 31);
        }
        room.Block(68, 28, 88, 37);
        // Over the top: off the roof and along a cable to the pipe. Behind the wall, a duct runs above the passage.
        Pole(room, down ? 60 : 64, down ? 9 : 11, 26);
        Rail(room, down ? 60 : 63, 76, 25);
        // What is left of the next channel up, broken off over the drop.
        room.Block(0, 27, 15, 37).Block(0, 24, 10, 26).Block(0, 20, 5, 23).Block(16, 32, 22, 37);
        Remains(room, 4, 15, 13);
        Panel(room, 80, 11, 88, 27);
        room.Carve(89, 11, 131, 17).Block(106, 17, 113, 17).Tunnel(89, 23, 125, 23).Tunnel(125, 18, 125, 23);
        Chute(room, "DEWL_C02", 76, 28, 11);
        Drop(room, "DEWL_B01", 98, 11);
        Exit(room, "DEWL_C03", 131, 11, 1, 0);
        Den(room, 118, 11, 0, -1);
        Gear(room, "SailSeed", down ? 68 : 36, down ? 14 : 11);
        Gear(room, "TetherSpool", 84, 11);
        Gear(room, "TetherSpool", 85, 11);
        Spear(room, 66, 11);
        room.Fruit((down ? 74 : 52, 18), (84, 20), (104, 14));
        room.Soften(3);
        return room;
    }

    /// <summary>The long glide: five screens of warm air. Each updraft stops short of the next, so every step has to be flown to.</summary>
    private static Layout C02(bool down = false)
    {
        Layout room = Tall(down ? "dewl_c02down" : "dewl_c02", 5);
        Sheer(room, 34, 47, 189);
        foreach ((int bottom, int top) in new[] { (8, 36), (42, 58), (66, 80), (94, 112), (118, 142), (148, 167) }) Panel(room, 42, bottom, 47, top);
        // A gutter, a vent hood, a spout, another hood, a cistern hung clear of the wall, and a deck.
        if (!down)
        {
            room.Block(30, 38, 44, 39).Block(30, 40, 31, 40);
            Falls(room, 28, 29, 39);
        }
        else
        {
            room.Block(39, 38, 44, 39);
            Slab(room, 28, 31, 39, 39, 3);
            Falls(room, 25, 27, 30);
        }
        Slab(room, 34, 59, 44, 63, 3);
        if (!down)
        {
            room.Block(22, 82, 44, 84).Block(20, 81, 21, 86);
            Falls(room, 17, 19, 83);
        }
        else
        {
            // The cistern let go, and bent this one when it landed.
            room.Block(12, 124, 24, 126).Block(13, 118, 23, 123).Block(16, 116, 20, 117);
            Tip(room, 12, 116, 24, 126, 18, 121, 35, 7, -32);
            room.Block(34, 82, 44, 84);
            Slab(room, 18, 77, 34, 84, 3);
            Falls(room, 15, 17, 76);
        }
        Slab(room, 36, 113, 44, 116, 3);
        if (!down)
        {
            room.Block(12, 124, 24, 126).Block(13, 118, 23, 123).Block(16, 116, 20, 117);
            Rail(room, 25, 47, 125);
            room.Block(24, 145, 44, 146).Block(30, 142, 40, 144);
        }
        else
        {
            Rail(room, 38, 47, 125);
            Pole(room, 38, 117, 125);
            room.Block(35, 145, 44, 146).Block(36, 143, 41, 144);
        }
        foreach (int step in new[] { 39, 63, 84, 116, 146 }) Bracket(room, 47, step);
        room.Carve(48, 85, 63, 90);
        // A service shaft behind the wall, for whoever would rather be out of the wind.
        room.Tunnel(56, 64, 56, 84).Tunnel(48, 64, 56, 64).Tunnel(52, 91, 52, 117).Tunnel(48, 117, 52, 117);
        room.Block(28, 168, 47, 189);
        Chute(room, "DEWL_C05", 42, 168, 147);
        Drop(room, "DEWL_C01", 40, 8);
        Exit(room, "DEWL_C04", 63, 85, 1, 0);
        Den(room, 47, 30, 1, 0);
        room.PlaceUpdraft(20, 0, 26, 50);
        room.PlaceUpdraft(8, 20, 14, down ? 110 : 92);
        room.PlaceUpdraft(28, down ? 94 : 85, 34, 134);
        room.PlaceUpdraft(4, 110, 9, down ? 166 : 160);
        Gear(room, "SailSeed", 37, 8);
        Gear(room, "SailSeed", 38, 8);
        Gear(room, "TetherSpool", 44, 8);
        Gear(room, "TetherSpool", 45, 8);
        Gear(room, "SailSeed", 35, 40);
        Gear(room, "TetherSpool", 42, 40);
        Gear(room, "SailSeed", 58, 85);
        Gear(room, "SailSeed", 59, 85);
        Gear(room, "TetherSpool", 54, 85);
        Gear(room, "TetherSpool", 55, 85);
        Gear(room, "SailSeed", down ? 25 : 18, down ? 100 : 127);
        Gear(room, "TetherSpool", down ? 38 : 34, 147);
        Spear(room, 42, 8);
        Spear(room, 61, 85);
        room.Fruit((38, 30), (54, 88), (30, 76), (down ? 40 : 18, 110), (down ? 38 : 35, 138));
        room.Soften(3);
        return room;
    }

    /// <summary>Switch room: one straight hall with live strips across the floor, and a gallery over the middle of it.</summary>
    private static Layout C03(bool down = false)
    {
        Layout room = Screens(down ? "dewl_c03down" : "dewl_c03", 2, 1);
        room.Carve(4, 8, 131, 14).Carve(44, 21, 100, 27);
        foreach (int x in new[] { 34, 58, 84, 106 }) room.Block(x, 13, x + 3, 14);
        room.Carve(50, 15, 54, 20).Carve(90, 15, 94, 20);
        Pole(room, 52, 8, 24);
        Pole(room, 92, 8, 24);
        // None by the way in on the left: nobody could see it before it had them.
        foreach (int x in new[] { 66, 77, 112 }) room.Coil(x, 5, x + 3, 7);
        room.Coil(69, 15, 76, 17);
        room.Coil(47, 15, 49, 20);
        room.Coil(95, 15, 97, 20);
        room.Coil(70, 18, 73, 20);
        // The first two share one.
        foreach (int x in down ? new[] { 71, 81, 107, 116 } : new[] { 61, 71, 81, 107, 116 }) room.Hub(6, x, x + 1, x + 2, x + 3, x + 4);
        if (down)
        {
            // Under water, and nobody has switched it off. Swim, and don't put a foot down. Part of the gallery is in it too.
            room.WaterLevel = 11;
            room.Carve(60, 15, 65, 20);
            room.Block(59, 6, 64, 9).Block(60, 10, 62, 10);
        }
        if (down) room.Carve(114, 14, 116, 28).Fruit((115, 27));
        Exit(room, "DEWL_C01", 4, 8, -1, 0);
        Chute(room, "DEWL_C04", 124, 15, 8);
        Spear(room, 86, 21);
        Gear(room, "ClingResin", down ? 57 : 60, 21);
        room.Fruit((82, 24), (30, 12));
        room.Soften(2);
        return room;
    }

    /// <summary>Coil shaft: hardly any weight in here, so every jump goes further than it should, and half of every landing is live.</summary>
    private static Layout C04()
    {
        Layout room = Screens("dewl_c04", 1, 3);
        room.Carve(22, 8, 45, 104);
        foreach (int y in new[] { 19, 47, 76 })
        {
            room.Block(36, y, 45, y + 1);
            room.Coil(41, y - 1, 44, y + 1);
            room.Block(45, y - 1, 45, y + 1).Hub(y, 36, 37, 38, 39, 40);
            Pole(room, 37, y + 3, y + 17);
        }
        foreach (int y in new[] { 33, 62, 90 })
        {
            room.Block(22, y, 31, y + 1);
            room.Coil(23, y - 1, 26, y + 1);
            room.Block(22, y - 1, 22, y + 1).Hub(y, 27, 28, 29, 30, 31);
            Pole(room, 30, y + 3, y == 90 ? 100 : y + 16);
        }
        Pole(room, 35, 8, 22);
        room.Coil(46, 52, 48, 71);
        room.Coil(19, 39, 21, 56);
        room.Coil(19, 73, 21, 86);
        // Behind the coils there is just room to crawl.
        room.Tunnel(50, 8, 50, 96).Tunnel(46, 8, 50, 8).Tunnel(46, 49, 50, 49).Tunnel(46, 78, 50, 78).Tunnel(46, 96, 50, 96);
        room.Block(41, 94, 45, 95);
        Rail(room, 30, 40, 96);
        room.Carve(4, 64, 21, 69);
        Exit(room, "DEWL_C02", 4, 64, -1, 0);
        Drop(room, "DEWL_C03", 32, 8);
        Chute(room, "DEWL_C05", 30, 105, 92);
        room.Fruit((10, 67));
        room.Soften(1);
        return room;
    }

    /// <summary>Aqueduct: two channels, one over the other. The lower one runs right across the open to the ring, or it did.</summary>
    private static Layout C05(bool down = false)
    {
        Layout room = Screens(down ? "dewl_c05down" : "dewl_c05", 2, 2);
        room.OpenBorder = true;
        Sheer(room, 62, 84, 75);
        foreach ((int bottom, int top) in new[] { (8, 24), (30, 47), (52, 66) }) Panel(room, 76, bottom, 84, top);
        // Arches under it, with nothing left for them to stand on.
        foreach (int x in down ? new[] { 18 } : new[] { 18, 40, 56 }) for (int i = 0; i < 4; i++) room.Block(x - 3 + i, 26 - i, x + 5 - i, 26 - i);
        if (!down)
        {
            room.Block(13, 27, 84, 29);
            Open(room, 29, 23, 33, 29);
            Falls(room, 30, 32, 28);
        }
        else
        {
            // It sagged in the middle until it split, and that is where the water goes now.
            room.Block(13, 27, 26, 29).Block(66, 27, 84, 29);
            Slab(room, 26, 29, 42, 21, 3);
            Slab(room, 48, 21, 66, 29, 3);
            Falls(room, 43, 44, 20);
        }
        room.Carve(67, 27, 69, 29);
        Pole(room, 68, 8, 33);
        if (!down)
        {
            room.Block(58, 49, 84, 51).Block(58, 52, 59, 52);
            Falls(room, 55, 57, 50);
            Pole(room, 54, 30, 55);
        }
        else
        {
            room.Block(72, 49, 84, 51).Block(70, 50, 71, 51);
            Falls(room, 67, 69, 50);
        }
        // More of it overhead, and nothing under that either.
        room.Block(0, 64, 22, 75).Block(0, 60, 14, 63).Block(23, 69, 34, 75).Block(4, 57, 9, 59);
        // The far end, where the ring's own walkway starts.
        room.Block(0, 18, 12, 50).Block(0, 14, 7, 17).Carve(4, 30, 12, 36);
        // Three halls behind the wall, straight over one another.
        room.Carve(85, 8, 126, 13).Carve(85, 30, 126, 35).Carve(85, 52, 126, 57).Carve(116, 14, 117, 29).Carve(93, 36, 94, 51);
        Pole(room, 117, 8, 32);
        Pole(room, 93, 30, 54);
        room.Coil(93, 5, 96, 7);
        room.Coil(107, 5, 110, 7);
        room.Coil(104, 27, 107, 29);
        // Columns 86 to 91 and 98 to 102 aren't in the finished room.
        room.Hub(6, 82, 83, 84, 85, 92);
        room.Hub(6, 97, 103, 104, 105, 106);
        room.Hub(6, 111, 112, 113, 114, 115);
        room.Hub(28, 94, 95, 96, 97, 103);
        room.Hub(28, 108, 109, 110, 111, 112);
        Drop(room, "DEWL_C02", 74, 8);
        Drop(room, "DEWL_C04", 122, 8);
        Exit(room, "DEWL_C06", 4, 30, -1, 0);
        Chute(room, "DEWL_D01", 106, 58, 52);
        Den(room, 126, 30, 1, 0);
        room.PlaceUpdraft(down ? 43 : 42, down ? 0 : 30, down ? 47 : 49, 66);
        Gear(room, "SailSeed", down ? 30 : 46, down ? 28 : 30);
        Gear(room, "SailSeed", 70, 8);
        Gear(room, "TetherSpool", down ? 76 : 64, 52);
        Spear(room, 80, 30);
        room.Fruit((down ? 74 : 62, 40), (74, 20), (9, 33), (80, 44));
        room.Soften(3);
        return room;
    }

    /// <summary>
    /// The ring: part of something that turned, once, and the one thing on this side that has come down. Two pieces are gone from it and warm air goes
    /// straight up through the gaps, so it can be flown through. One of them fell as far as the wall and stuck there, under the walkway.
    /// Rails run in from the rim to a hub, and squidcadas have it.
    /// </summary>
    private static Layout C06()
    {
        Layout room = Screens("dewl_c06", 2, 3);
        room.OpenBorder = true;
        Open(room, 0, 0, 107, 113);
        const int X = 58, Y = 58;
        Disc(room, room.Solid, X, Y, 31);
        Disc(room, room.Solid, X, Y, 27, false);
        // The breaks are ragged: each row stops somewhere a little different.
        for (int y = 24; y <= 44; y++) Open(room, 67 + y * 5 % 4, y, 80 - y * 3 % 5 / 2, y);
        for (int y = 74; y <= 92; y++) Open(room, 68 + y * 3 % 5, y, 80 - y * 7 % 4, y);
        // The piece that stuck.
        for (int x = 86; x <= 107; x++)
            for (int y = 28; y <= 43; y++)
                if ((x - 84) * (x - 84) + (y - 62) * (y - 62) is <= 31 * 31 and > 27 * 27) room.Block(x, y, x, y);
        room.Block(105, 36, 107, 42).Block(100, 34, 107, 40);
        Disc(room, room.Solid, X, Y, 6);
        Disc(room, room.Backing, X, Y, 2);
        // The walkway in from the wall, through the rim.
        room.Block(84, 54, 107, 56).Block(96, 50, 107, 53).Block(102, 44, 107, 49);
        Open(room, 84, 57, 91, 62);
        Rail(room, 65, 83, 57);
        Rail(room, 30, 51, 58);
        Pole(room, 66, 44, 66);
        Pole(room, 50, 44, 66);
        // The cable that caught it, which is hollow, and goes all the way out to the canopy.
        for (int x = 0; x <= 30; x++)
        {
            int floor = 52 + x / 6;
            room.Block(x, floor - 4, x, floor + 7);
            if (x >= 4) room.Carve(x, floor, x, floor + 3);
        }
        room.Carve(31, 57, 33, 60);
        Exit(room, GateName(EastCanopyGate), 4, 52, -1, 0);
        // A hatch down to it.
        Open(room, 90, 54, 91, 56);
        Pole(room, 91, 36, 59);
        Pole(room, X, 30, 51);
        Open(room, X - 1, 84, X + 1, 90);
        // What it hangs from.
        room.Block(38, 102, 68, 113).Block(44, 99, 50, 101);
        // Nothing but sky was at the far sides, above and below. A pier carries the end of the cable, the wall comes out to meet the piece that stuck, and both lean in overhead.
        for (int y = 0; y < 53; y++)
            for (int x = 0; x <= (y > 26 ? 24 : 25 - y / 9 % 2); x++)
                if (y < 52 + x / 6 - 4) room.Block(x, y, x, y);
        for (int x = 90; x <= 107; x++)
            for (int y = x < 92 ? 6 * (92 - x) : 0; y < 44 && !room.Solid[x, y]; y++) room.Block(x, y, x, y);
        for (int y = 76; y <= 113; y++)
        {
            int step = Math.Min(3, (y - 76) / 8);
            room.Block(0, y, 23 + step, y).Block(94 - step, y, 107, y);
        }
        Pole(room, 47, 88, 98);
        Chute(room, "DEWL_D01", X, 102, 65);
        room.Carve(108, 57, 131, 63);
        Exit(room, "DEWL_C05", 131, 57, 1, 0);
        Den(room, 120, 57, 0, -1);
        room.PlaceUpdraft(71, 0, 78, 100);
        Gear(room, "SailSeed", 88, 57);
        Gear(room, "SailSeed", 56, 32);
        Gear(room, "TetherSpool", 60, 66);
        Gear(room, "ClingResin", 95, 40);
        Spear(room, 62, 32);
        Spear(room, 97, 42);
        room.Fruit((57, 50), (50, 82), (42, 78), (112, 60), (64, 98));
        room.Soften(2);
        // Three screens across, with the ring in the middle of the one between.
        room.Widen((14, 27), (112, 7));
        return room;
    }

    /// <summary>
    /// The same after it lost its hanger. It dropped twenty tiles, until the end of the cable caught it on one side and the walkway on the other.
    /// So the way to the canopy is over the top of the wheel, and the hub lies loose in the bottom of it.
    /// </summary>
    private static Layout C06Fallen()
    {
        Layout room = Screens("dewl_c06down", 2, 3);
        room.OpenBorder = true;
        Open(room, 0, 0, 107, 113);
        const int X = 58, Y = 38;
        Disc(room, room.Solid, X, Y, 31);
        Disc(room, room.Solid, X, Y, 27, false);
        for (int y = 0; y <= 20; y++) Open(room, 69 + y * 5 % 4, y, 80 - y * 3 % 5 / 2, y);
        for (int y = 56; y <= 70; y++) Open(room, 71 + y % 2, y, 77 - y * 3 % 5 / 3, y);
        // The piece that fell first is still where it stuck, and the rest now leans on it.
        for (int x = 86; x <= 107; x++)
            for (int y = 28; y <= 43; y++)
                if ((x - 84) * (x - 84) + (y - 62) * (y - 62) is <= 31 * 31 and > 27 * 27) room.Block(x, y, x, y);
        room.Block(105, 36, 107, 42).Block(100, 34, 107, 40);
        Disc(room, room.Solid, 53, 17, 6);
        Disc(room, room.Backing, 53, 17, 2);
        Pole(room, 61, 11, 27);
        Pole(room, 45, 16, 26);
        room.Block(84, 54, 107, 56).Block(96, 50, 107, 53).Block(102, 44, 107, 49);
        Open(room, 84, 57, 91, 62);
        for (int x = 0; x <= 30; x++)
        {
            int floor = 52 + x / 6;
            room.Block(x, floor - 4, x, floor + 7);
            if (x >= 4) room.Carve(x, floor, x, floor + 3);
        }
        room.Carve(31, 57, 33, 60);
        Exit(room, GateName(EastCanopyGate), 4, 52, -1, 0);
        Open(room, 90, 54, 91, 56);
        Pole(room, 91, 38, 59);
        // What it hung from.
        room.Block(38, 102, 68, 113).Block(44, 99, 50, 101);
        for (int y = 0; y < 53; y++)
            for (int x = 0; x <= (y > 26 ? 24 : 25 - y / 9 % 2); x++)
                if (y < 52 + x / 6 - 4) room.Block(x, y, x, y);
        // It has jammed hard against the pier.
        room.Block(25, 30, 29, 51);
        for (int x = 90; x <= 107; x++)
            for (int y = x < 92 ? 6 * (92 - x) : 0; y < 44 && !room.Solid[x, y]; y++) room.Block(x, y, x, y);
        for (int y = 76; y <= 113; y++)
        {
            int step = Math.Min(3, (y - 76) / 8);
            room.Block(0, y, 23 + step, y).Block(94 - step, y, 107, y);
        }
        Pole(room, 47, 88, 98);
        // Its own mast is still there, up through a hole in the rim.
        Open(room, X - 1, 63, X + 1, 70);
        Chute(room, "DEWL_D01", X, 102, 24);
        room.Carve(108, 57, 131, 63);
        Exit(room, "DEWL_C05", 131, 57, 1, 0);
        Den(room, 120, 57, 0, -1);
        room.PlaceUpdraft(72, 0, 76, 100);
        Gear(room, "SailSeed", 88, 57);
        Gear(room, "SailSeed", 64, 14);
        Gear(room, "TetherSpool", 50, 70);
        Gear(room, "ClingResin", 95, 47);
        Spear(room, 62, 14);
        Spear(room, 97, 47);
        room.Fruit((50, 58), (42, 50), (66, 58), (112, 60), (64, 98));
        room.Soften(2);
        room.Widen((14, 27), (112, 7));
        return room;
    }

    // --- Cloudline: the thick of the rain ---

    /// <summary>Rain steps: three basins, each one filling the next.</summary>
    private static Layout D01(bool down = false)
    {
        Layout room = Screens(down ? "dewl_d01down" : "dewl_d01", 2, 1);
        room.OpenBorder = true;
        Open(room, 0, 0, 84, 37);
        room.Block(60, 10, 84, 11).Block(62, 12, 63, 12).Block(66, 8, 84, 9).Block(74, 0, 84, 7);
        if (down) Slab(room, 39, 7, 56, 10, 3);
        else room.Block(38, 7, 56, 8).Block(38, 9, 39, 9).Block(43, 5, 51, 6);
        room.Block(12, 5, 34, 6).Block(12, 7, 13, 7).Block(17, 0, 25, 4);
        Falls(room, 57, 59, 10);
        Falls(room, 35, 37, 7);
        Falls(room, 9, 11, 5);
        // A stay still runs from out here to the pipe, over all of it.
        Pole(room, down ? 44 : 36, down ? 6 : 4, 27);
        Rail(room, down ? 44 : 36, 72, 27);
        // A long hood keeps the worst of it off the last one.
        Pole(room, 16, 7, 18);
        if (!down)
        {
            Slab(room, 10, 19, 34, 25, 2);
            Pole(room, 30, 7, 22);
        }
        else
        {
            // Or did. More than half of it is in the basin.
            Slab(room, 10, 19, 20, 22, 2);
            Slab(room, 25, 12, 33, 8, 3);
        }
        room.Block(64, 29, 84, 37);
        Panel(room, 78, 12, 84, 28);
        room.Carve(85, 13, 131, 19).Block(104, 19, 112, 19).Way(2, (85, 25), (97, 24), (120, 26), (126, 24), (127, 19));
        Drop(room, "DEWL_C06", 21, 7);
        Drop(room, "DEWL_C05", 96, 13);
        Exit(room, "DEWL_D03", 131, 13, 1, 0);
        Chute(room, "DEWL_D02", 72, 29, 12);
        Den(room, 118, 13, 0, -1);
        Gear(room, "TetherSpool", 80, 13);
        Gear(room, "TetherSpool", 81, 13);
        Gear(room, "SailSeed", 48, 10);
        Spear(room, 28, down ? 11 : 7);
        room.Fruit((down ? 14 : 24, 12), (80, 22), (100, 16));
        room.Soften(3);
        return room;
    }

    /// <summary>Spouts: everything the cloud leaves on the wall comes out here. The warm air is further out than below, and the water falls between.</summary>
    private static Layout D02(bool down = false)
    {
        Layout room = Tall(down ? "dewl_d02down" : "dewl_d02", 5);
        Sheer(room, 36, 47, 189);
        foreach ((int bottom, int top) in new[] { (8, 30), (38, 56), (66, 84), (95, 110), (120, 138), (148, 167) }) Panel(room, 41, bottom, 47, top);
        if (!down)
        {
            room.Block(26, 33, 44, 34).Block(24, 31, 25, 36);
            Falls(room, 21, 23, 33);
        }
        else
        {
            room.Block(36, 33, 44, 34);
            Slab(room, 25, 27, 36, 34, 3);
            Falls(room, 22, 24, 26);
        }
        // A bowl, a long beam with a tank slung under it, a hood and a deck.
        for (int x = 32; x <= 44; x++) room.Block(x, 57 + (x - 38) * (x - 38) / 12, x, 61);
        room.Block(32, 62, 33, 62);
        if (!down)
        {
            room.Block(18, 87, 44, 88).Block(20, 77, 27, 84).Block(22, 85, 22, 86).Block(25, 85, 25, 86);
            Falls(room, 15, 17, 87);
        }
        else
        {
            // The beam broke under the tank, and the bowl caught it.
            room.Block(33, 87, 44, 88);
            Slab(room, 20, 79, 33, 88, 3);
            Falls(room, 17, 19, 78);
            Disc(room, room.Solid, 36, 65, 4);
            room.Block(32, 62, 39, 64);
        }
        Slab(room, 36, 112, 44, 115, 3);
        if (down) room.Block(34, 144, 44, 145).Block(36, 141, 42, 143);
        else room.Block(26, 144, 44, 145).Block(26, 146, 27, 146).Block(32, 140, 42, 143);
        Falls(room, down ? 31 : 23, down ? 33 : 25, 145);
        foreach (int step in new[] { 34, 61, 88, 115, 145 }) Bracket(room, 47, step);
        room.Carve(48, 89, 60, 94);
        // The damp has opened a crack behind it, above and below.
        room.Way(2, (54, 95), (58, 104), (52, 113), (47, 117)).Way(2, (55, 88), (52, 76), (56, 68), (48, 63));
        room.Block(24, 168, 47, 189);
        Chute(room, "DEWL_D04", 42, 168, 146);
        Drop(room, "DEWL_D01", 42, 8);
        Den(room, 60, 89, 1, 0);
        room.PlaceUpdraft(12, 0, 18, 46);
        room.PlaceUpdraft(26, 35, 31, 72);
        room.PlaceUpdraft(6, 40, 11, 98);
        room.PlaceUpdraft(26, 89, 32, 126);
        room.PlaceUpdraft(14, 96, 20, 156);
        Gear(room, "SailSeed", 39, 8);
        Gear(room, "SailSeed", 40, 8);
        Gear(room, "TetherSpool", 44, 8);
        Gear(room, "TetherSpool", 45, 8);
        Gear(room, "SailSeed", down ? 43 : 38, 62);
        Gear(room, "TetherSpool", down ? 42 : 41, 62);
        Gear(room, "SailSeed", 54, 89);
        Gear(room, "SailSeed", 55, 89);
        Gear(room, "TetherSpool", 52, 89);
        Gear(room, "TetherSpool", down ? 37 : 34, 146);
        Spear(room, 57, 89);
        room.Fruit((34, 26), (38, 50), (52, 92), (down ? 42 : 24, down ? 80 : 72), (down ? 38 : 30, down ? 136 : 138));
        room.Soften(3);
        return room;
    }

    /// <summary>Pumps: four cylinders the size of rooms, stopped at different heights. Whatever has got in from the iterator has room to spread out here.</summary>
    private static Layout D03(bool down = false)
    {
        Layout room = Screens(down ? "dewl_d03down" : "dewl_d03", 2, 2);
        room.Carve(6, 8, 129, 66).Carve(4, 8, 5, 13);
        room.Block(20, 8, 34, 30).Block(46, 8, 60, 44).Block(100, 8, 114, 40);
        // None of the tops is level with the join between the two rows of screens, or whoever stands there is half out of the picture.
        // Oil ways, drilled right through them.
        room.Tunnel(20, 8, 34, 8).Tunnel(46, 8, 60, 8).Tunnel(100, 8, 114, 8);
        // The rods they ran on.
        room.Block(24, 50, 30, 66).Block(50, 60, 56, 66).Block(118, 44, 124, 66);
        if (!down) room.Block(76, 24, 90, 66).Block(80, 18, 86, 23);
        else
        {
            // One dropped off its rod and cracked the floor, and the sump came up through it.
            room.Block(76, 8, 90, 32).Block(75, 54, 91, 57).Block(78, 58, 90, 66).Carve(110, 33, 114, 40);
            room.Tunnel(76, 8, 90, 8);
            room.WaterLevel = 18;
        }
        Pole(room, 19, 8, 33);
        Pole(room, 35, 8, 33);
        Pole(room, 45, 8, 47);
        Pole(room, 61, 8, 47);
        Pole(room, 99, 8, 43);
        Pole(room, 115, 8, 43);
        Rail(room, 57, 75, 50);
        Exit(room, "DEWL_D01", 4, 8, -1, 0);
        Chute(room, "DEWL_D04", 107, 67, 41);
        Den(room, 129, 8, 1, 0);
        Gear(room, "ClingResin", 122, 8);
        Spear(room, 68, 8);
        room.Fruit((27, 46), (70, 60), (121, 40));
        room.Soften(3);
        return room;
    }

    /// <summary>Reservoir: all the water that hasn't gone over the side yet. The ways in are at opposite ends, and the way on is over the middle.</summary>
    private static Layout D04(bool down = false)
    {
        // One screen high, so that swimming and diving never change the picture. Both ways in come up through the floor, since both leave upward.
        Layout room = Screens(down ? "dewl_d04down" : "dewl_d04", 2, 1);
        room.Carve(3, 23, 20, 28).Carve(98, 23, 115, 28).Carve(19, 4, 102, 29).Carve(40, 30, 92, 30);
        room.WaterLevel = down ? 14 : 18;
        for (int i = 0; i < 4; i++) room.Block(19, 4 + i, 25 - i * 2, 4 + i).Block(96 + i * 2, 4 + i, 102, 4 + i);
        // The island, with the way up over it, in the middle of the second screen.
        room.Block(81, 4, 87, 13).Block(77, 14, 91, 20);
        // Baffles. The ones that hang from the roof have to be dived under, from either end.
        room.Block(94, 10, 96, 30);
        room.Block(51, 4, 53, 12);
        // The hopper that fed it, in the middle of the first screen.
        for (int i = 0; i < 9; i++) room.Block(24 + i, 29 - i, 44 - i, 29 - i);
        if (!down)
        {
            room.Block(69, 10, 71, 30);
            Falls(room, 33, 35, 20);
        }
        else
        {
            // It leaks somewhere, so it never fills. The hopper is on the bottom under the hole it left, and one baffle leans on the island.
            Tip(room, 24, 21, 44, 29, 34, 25, 160, 1, -17);
            room.Carve(27, 30, 41, 31).Carve(30, 32, 38, 32);
            Falls(room, 33, 35, 32);
            Slab(room, 58, 6, 78, 21, 4);
        }
        Pole(room, 20, down ? 9 : 13, 26);
        Pole(room, 101, down ? 9 : 13, 26);
        Pole(room, 75, down ? 21 : 13, 25);
        Pole(room, 93, down ? 9 : 13, 25);
        Hatch(room, "DEWL_D02", 3, 23);
        Hatch(room, "DEWL_D03", 115, 23);
        Chute(room, "DEWL_E01", 84, 31, 21);
        Den(room, 102, 11, 1, 0);
        Gear(room, "TetherSpool", 79, 21);
        Gear(room, "TetherSpool", 80, 21);
        Gear(room, "SailSeed", 88, 21);
        Spear(room, 14, 23);
        room.Fruit((12, 27), (56, 28), (106, 27), (64, 28));
        room.Soften(3);
        return room;
    }

    // --- Crown: over the clouds, where the warm air comes out ---

    /// <summary>Vent stack: chimneys, one over the other. Nobody gets up here on foot.</summary>
    private static Layout E01(bool down = false)
    {
        Layout room = Tall(down ? "dewl_e01down" : "dewl_e01", 4);
        room.AboveRain = true;
        Sheer(room, 26, 41, 151);
        foreach ((int bottom, int top) in new[] { (8, 32), (40, 62), (74, 94), (102, 131) }) Panel(room, 35, bottom, 41, top);
        // Each vent flares at the mouth. They get narrower on the way up.
        room.Block(16, 34, 38, 35).Block(19, 30, 34, 33).Block(22, 22, 31, 29);
        if (down) Open(room, 16, 30, 23, 35);
        room.Block(26, 65, 38, 66).Block(29, 58, 37, 64);
        room.Block(18, 97, 38, 98).Block(21, 94, 33, 96).Block(24, 86, 30, 93);
        // The biggest broke off at the wall, and lies on its side on the one under it.
        if (down) Tip(room, 18, 86, 32, 98, 25, 92, 100, 1, -19);
        if (down) room.Block(29, 115, 38, 116).Block(31, 112, 36, 114);
        else room.Block(25, 115, 38, 116).Block(29, 111, 36, 114);
        foreach (int step in new[] { 35, 66, 98, 116 }) Bracket(room, 41, step);
        room.Block(22, 132, 41, 151);
        room.Carve(42, 67, 63, 72);
        Chute(room, "DEWL_E02", 34, 132, 117);
        Drop(room, "DEWL_D04", 32, 8);
        Exit(room, "DEWL_E03", 63, 67, 1, 0);
        room.PlaceUpdraft(8, 0, 14, 48);
        room.PlaceUpdraft(down ? 14 : 18, 36, down ? 18 : 24, down ? 90 : 78);
        room.PlaceUpdraft(8, 50, 13, 110);
        room.PlaceUpdraft(19, 99, 23, 128);
        Gear(room, "SailSeed", 29, 8);
        Gear(room, "SailSeed", 30, 8);
        Gear(room, "TetherSpool", 38, 8);
        Gear(room, "TetherSpool", 39, 8);
        Gear(room, "SailSeed", down ? 37 : 30, 67);
        Gear(room, "TetherSpool", 48, 67);
        Gear(room, "SailSeed", 54, 67);
        Gear(room, "TetherSpool", down ? 36 : 30, 99);
        Spear(room, 35, 8);
        room.Fruit((27, 16), (56, 70), (down ? 36 : 27, down ? 90 : 80));
        room.Soften(3);
        return room;
    }

    /// <summary>Conduit: up one side of a live core, through the gap in it, and up the other.</summary>
    private static Layout E03()
    {
        Layout room = Screens("dewl_e03", 1, 2);
        room.AboveRain = true;
        room.Carve(24, 8, 42, 64).Carve(4, 8, 23, 13);
        room.Coil(32, 16, 34, 29);
        room.Coil(32, 45, 34, 56);
        room.Block(24, 26, 31, 27).Block(35, 47, 42, 48);
        foreach (int y in new[] { 13, 32, 42, 59 }) room.Hub(y, 31, 32, 33, 34, 35);
        Pole(room, 39, 8, 40);
        Pole(room, 27, 28, 60);
        Exit(room, "DEWL_E01", 4, 8, -1, 0);
        Chute(room, "DEWL_E02", 34, 65, 62);
        Pole(room, 41, 49, 62);
        Gear(room, "TetherSpool", 38, 49);
        room.Fruit((12, 11), (26, 22));
        // Two steps from the live core.
        Gear(room, "DriftCell", 29, 28);
        room.Soften(1);
        return room;
    }

    /// <summary>A dish on a mast, facing up.</summary>
    private static void Dish(Layout room, int x, int y, int half, int foot)
    {
        for (int dx = -half; dx <= half; dx++)
        {
            int up = (int)System.Math.Round(dx * dx / (half * 1.6));
            room.Block(x + dx, y + up - 1, x + dx, y + up);
        }
        Pole(room, x, foot, y - 2);
    }

    /// <summary>Signal deck: three dishes, all still pointed the same way, and the walk past them to the tower.</summary>
    private static Layout E02(bool down = false)
    {
        Layout room = Screens(down ? "dewl_e02down" : "dewl_e02", 2, 1);
        room.OpenBorder = true;
        room.AboveRain = true;
        Open(room, 0, 0, 84, 37);
        room.Block(8, 7, 84, 8).Block(12, 5, 30, 6).Block(46, 5, 84, 6).Block(70, 0, 84, 4);
        Open(room, 36, 0, 40, 8);
        Dish(room, 39 + 8, 17, 5, 9);
        if (!down)
        {
            Dish(room, 76, 21, 7, 9);
            Dish(room, 60, 19, 6, 9);
        }
        else
        {
            // One blew off its mast and landed in the gap, and another has let go of its aim.
            Open(room, 34, 0, 42, 8);
            for (int dx = -7; dx <= 7; dx++) room.Block(38 + dx, 4 + dx * dx / 11, 38 + dx, 5 + dx * dx / 11);
            // The cable that held them all is still up, from the first dish to the last.
            Pole(room, 60, 9, 22);
            Pole(room, 76, 9, 19);
            Rail(room, 19, 68, 22);
            TippedDish(room, 76, 21, 7, 24, along => along * along / 11.2 - 1, along => along * along / 11.2);
        }
        room.Block(8, 27, 28, 37).Block(8, 23, 11, 26);
        room.Carve(85, 9, 131, 15);
        foreach (int x in new[] { 90, 104, 118 }) room.Block(x, 14, x + 3, 15);
        Chute(room, GateName(EastSpireGate), 18, 27, 9);
        Drop(room, "DEWL_E01", 97, 9);
        Drop(room, "DEWL_E03", 112, 9);
        Exit(room, "DEWL_S03", 131, 9, 1, 0);
        Gear(room, "SailSeed", 32, 9);
        Spear(room, 66, 9);
        room.Fruit((24, 14), (100, 12), (126, 12), (down ? 76 : 60, 12));
        room.Soften(2);
        return room;
    }
}
