using System;
using System.Linq;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;
using static Downstream.RoomBuilder.WestWall;

namespace Downstream.RoomBuilder;

/// <summary>
/// The Cable Canopy: what is left of the cables that were strung between the two iterators, and everything that got caught in them. 22 rooms and 3 shelters.
///   Moorings: A04 tie-down over the Middens, A03 slack, A02 bottlescrew and A01 mooring over the Gutterlands, A05 winch house.
///   Tangle: B01 nest, B03 core (inside the cable), B04 spool, B06 hut, B02 net.
///   X01 the crossing, where every cable meets, and both walls can be seen.
///   West, to the West Wall: C01 long span, C02 cable car, C03 birdcage, C04 saddle.
///   East, to the East Wall: D01 twin span, D02 insulators, D04 clamp, or up from the net by D03, a fallen pylon.
///   Over the top: B05 tackle, E01 high mast, which has to be climbed with gear, E02 the aerie.
/// It is the short way to either wall, and the expensive one. Everything above the moorings is open, with nothing under it.
/// The Heir's cables hang lower, and most of what hung from them has come down since. Thirteen rooms have another shape for him, and the moorings, which were on the ground already, don't.
/// Shelters: S01 off the tie-down, S02 in the middle over the hut, and S03 by the East Wall. The West Wall has one of its own near its gate.
/// </summary>
internal static class CableCanopy
{
    public static RegionPlan Region(Layout gutterlandsGate, Layout middensGate, Layout westGate, Layout eastGate)
    {
        // Colours go from the lowlands' to the walls' on the way up. The cold comes from the west, and stops at the crossing.
        Look[] middle = Eras("Fog-0.15-20-20, Flies-0.1-20-20, ", (5, 8)), west = Eras("Fog-0.2-20-20, Flies-0.1-20-20, ", (5, 8), Creeping, Deep), inside = Eras("", (5, 8));
        var region = new RegionPlan
        {
            Code = "DCAN",
            Title = "Cable Canopy",
            // The moorings are still on the ground. The name waits for the first cable with nothing under it.
            Quiet = new[] { "dcan_a01", "dcan_a02", "dcan_a03", "dcan_a04", "dcan_a05" },
            Style = Scenery.Canopy,
            Looks = middle,
            Districts =
            {
                (Scenery.Moorings, middle, new[] { "dcan_a01", "dcan_a02", "dcan_a03" }),
                (Scenery.Moorings, west, new[] { "dcan_a04" }),
                (Scenery.CanopyHalls, inside, new[] { "dcan_a05", "dcan_b03", "dcan_s01", "dcan_s02", "dcan_s03" }),
                (Scenery.CanopyWest, west, new[] { "dcan_b01", "dcan_c01", "dcan_c01down", "dcan_c02", "dcan_c03", "dcan_c04", "dcan_b01down", "dcan_c02down", "dcan_c03down" }),
                (Scenery.CanopyEast, middle, new[] { "dcan_d01", "dcan_d01down", "dcan_d02", "dcan_d03", "dcan_d04", "dcan_d02down", "dcan_d03down" }),
            },
            Rooms =
            {
                (gutterlandsGate, 28, -66), (A01(), 150, -66), (A02(), 150, 20), (A03(), 10, 10), (A04(), -130, 16), (middensGate, -210, -10), (A05(), 300, -60),
                (Shelter("dcan_s01", "DCAN_A04"), -200, 50),
                (B01(), -150, 100), (B03(), 60, 81), (B04(), 210, 110), (B06(), 290, 130), (Shelter("dcan_s02", "DCAN_B06"), 296, 180), (B02(), 420, 40),
                (X01(), 200, 236),
                (C01(), 0, 236), (C02(), -190, 200), (C03(), -300, 260), (C04(), -300, 360), (westGate, -380, 376),
                (D01(), 400, 236), (D02(), 590, 236), (D03(), 540, 136), (D04(), 710, 236), (eastGate, 790, 236), (Shelter("dcan_s03", "DCAN_D04"), 780, 290),
                (B05(), 200, 350), (E01(), 270, 470), (E02(), 420, 510),
            },
        };
        foreach ((string room, Layout instead) in new[]
        {
            ("DCAN_B01", B01(true)), ("DCAN_B02", B02(true)), ("DCAN_B04", B04(true)), ("DCAN_B05", B05(true)), ("DCAN_B06", B06(true)), ("DCAN_X01", X01(true)),
            ("DCAN_C01", C01(true)), ("DCAN_C02", C02(true)), ("DCAN_C03", C03(true)), ("DCAN_D01", D01(true)), ("DCAN_D02", D02(true)), ("DCAN_D03", D03(true)), ("DCAN_E01", E01(true)),
        })
            region.Changed.Add(($"{HeirWest},{HeirEast}", room, instead));
        foreach (Layout room in region.Rooms.Select(r => r.Room).Concat(region.Changed.Select(c => c.Instead)))
            if (!room.Gate && !room.Shelter) room.Tidy();

        void Live(string timelines, params (string Room, string Spawns)[] creatures)
        {
            foreach ((string room, string spawns) in creatures) region.Creatures.Add((timelines, room, spawns));
        }
        // Yellow lizards hunt in packs, and vultures nest here, so the open cables are watched from both sides.
        Live(Forebear, ("DCAN_A02", "{0}-Blue"), ("DCAN_A03", "{0}-Yellow-3"), ("DCAN_A04", "{0}-Blue"), ("DCAN_A05", "{0}-Centipede-2"), ("DCAN_B01", "{0}-Blue-2"),
            ("DCAN_B02", "{0}-Yellow-4"), ("DCAN_B03", "{0}-Centipede-2"), ("DCAN_B04", "{0}-Blue"), ("DCAN_C02", "{0}-Yellow-3"), ("DCAN_C04", "{0}-White"),
            ("DCAN_D02", "{0}-Centiwing"), ("DCAN_D03", "{0}-Yellow-3"), ("DCAN_D04", "{0}-Blue"), ("DCAN_E02", "{0}-Centiwing-2"), ("OFFSCREEN", "0-Vulture-4, 0-KingVulture-1"));
        // The packs have gone from the west, and so have most of the nests.
        Live(HeirWest, ("DCAN_A02", "{0}-Blue"), ("DCAN_A03", "{0}-Blue-2"), ("DCAN_A04", "{0}-White"), ("DCAN_A05", "{0}-DropBug-2"), ("DCAN_B01", "{0}-White"),
            ("DCAN_B02", "{0}-Blue-3"), ("DCAN_B03", "{0}-Small Centipede-3"), ("DCAN_B04", "{0}-Blue"), ("DCAN_C02", "{0}-White"), ("DCAN_C04", "{0}-White-2"),
            ("DCAN_D03", "{0}-Blue-2"), ("DCAN_D04", "{0}-Blue"), ("OFFSCREEN", "0-Vulture-2"));
        Live(HeirEast, ("DCAN_A02", "{0}-Blue-2"), ("DCAN_A03", "{0}-Blue-2"), ("DCAN_A04", "{0}-White"), ("DCAN_A05", "{0}-DropBug-3"), ("DCAN_B01", "{0}-White-2"),
            ("DCAN_B02", "{0}-Blue-3"), ("DCAN_B03", "{0}-Centipede-2"), ("DCAN_B04", "{0}-Cyan"), ("DCAN_C02", "{0}-White-2"), ("DCAN_C04", "{0}-White-2"),
            ("DCAN_D02", "{0}-Centiwing"), ("DCAN_D03", "{0}-Cyan-2"), ("DCAN_D04", "{0}-Blue-2"), ("OFFSCREEN", "0-Vulture-2"));
        return region;
    }

    // --- Pieces ---

    /// <summary>Open sky from edge to edge, with nothing under it, and other cables a long way off.</summary>
    private static Layout Air(string name, int across, int up)
    {
        Layout room = Screens(name, across, up);
        room.OpenBorder = true;
        Open(room, 0, 0, room.Width - 1, room.Height - 1);
        int salt = name.Sum(c => c);
        for (int i = 0; i < 2 + up; i++)
        {
            int from = room.Height * (i + 1) / (3 + up) + Scenery.Hash(salt, i, 1) % 9, to = room.Height * (i + 1) / (3 + up) + Scenery.Hash(salt, i, 2) % 15 - 4;
            Far(room, 0, from, room.Width - 1, to, 3 + Scenery.Hash(salt, i, 3) % 8, 1 + Scenery.Hash(salt, i, 4) % 2);
        }
        return room;
    }

    /// <summary>A cable, from one end of its top to the other. It hangs down in the middle by as much as the sag.</summary>
    private static void Strand(Layout room, int left, int fromTop, int right, int toTop, double sag, int thick, Func<int, bool>? missing = null)
    {
        for (int x = Math.Max(0, left); x <= Math.Min(room.Width - 1, right); x++)
        {
            if (missing != null && missing(x)) continue;
            int top = Top(left, fromTop, right, toTop, sag, x);
            for (int y = Math.Max(0, top - thick + 1); y <= Math.Min(room.Height - 1, top); y++) room.Solid[x, y] = room.Cable[x, y] = true;
        }
    }

    private static int Top(int left, int fromTop, int right, int toTop, double sag, int x)
    {
        double along = (x - left) / (double)(right - left);
        return (int)Math.Round(fromTop + (toTop - fromTop) * along - 4 * sag * along * (1 - along));
    }

    /// <summary>One too steep to walk up, from its left side at the bottom to its left side at the top.</summary>
    internal static void Stay(Layout room, int fromX, int bottom, int toX, int top, int thick)
    {
        for (int y = bottom; y <= top; y++)
        {
            int left = (int)Math.Round(fromX + (toX - fromX) * (y - bottom) / (double)(top - bottom));
            for (int x = Math.Max(0, left); x < Math.Min(room.Width, left + thick); x++) room.Solid[x, y] = room.Cable[x, y] = true;
        }
    }

    private static void Far(Layout room, int left, int fromTop, int right, int toTop, double sag, int thick)
    {
        for (int x = left; x <= right; x++)
        {
            int top = Top(left, fromTop, right, toTop, sag, x);
            for (int y = Math.Max(0, top - thick + 1); y <= Math.Min(room.Height - 1, top); y++) room.Distant[x, y] = true;
        }
    }

    /// <summary>Takes everything between two corners, turns it clockwise about a point and lets it drop. Poles don't go with it.</summary>
    private static void Tip(Layout room, int left, int bottom, int right, int top, double pivotX, double pivotY, double degrees, int dropX = 0, int dropY = 0)
    {
        var was = new (bool Solid, bool Cable, bool Backing)[room.Width, room.Height];
        for (int x = left; x <= right; x++)
            for (int y = bottom; y <= top; y++)
            {
                was[x, y] = (room.Solid[x, y], room.Cable[x, y], room.Backing[x, y]);
                room.Solid[x, y] = room.Cable[x, y] = room.Backing[x, y] = false;
            }
        double cos = Math.Cos(degrees * Math.PI / 180), sin = Math.Sin(degrees * Math.PI / 180);
        for (int x = 0; x < room.Width; x++)
            for (int y = 0; y < room.Height; y++)
            {
                double right2 = x - dropX - pivotX, up = y - dropY - pivotY;
                int wasX = (int)Math.Round(pivotX + right2 * cos - up * sin), wasY = (int)Math.Round(pivotY + right2 * sin + up * cos);
                if (wasX < left || wasX > right || wasY < bottom || wasY > top) continue;
                if (was[wasX, wasY].Solid) room.Solid[x, y] = true;
                if (was[wasX, wasY].Cable) room.Cable[x, y] = true;
                if (was[wasX, wasY].Backing) room.Backing[x, y] = true;
            }
    }

    /// <summary>Where something goes out through the bottom of the picture, leaves no slits along the edge.</summary>
    private static void Sink(Layout room, int left, int right)
    {
        for (int x = left; x <= right; x++)
            for (int y = 2; y >= 0; y--) if (room.Solid[x, y + 1]) room.Solid[x, y] = true;
    }

    /// <summary>One of the iterators' walls in the distance, on the left or the right, all the way up. It gets closer in ledges.</summary>
    internal static void FarWall(Layout room, bool left, int wide)
    {
        for (int y = 0; y < room.Height; y++)
        {
            int edge = wide + Scenery.Hash(y / 9, wide, 5) % 5 + (y % 9 == 8 ? 2 : 0);
            for (int i = 0; i < edge; i++) room.Distant[left ? i : room.Width - 1 - i, y] = true;
        }
    }

    /// <summary>Part of a loop, seen side on.</summary>
    internal static void Ring(Layout room, int x, int y, int radius, int thick, Func<int, int, bool>? keep = null)
    {
        for (int i = Math.Max(0, x - radius); i <= Math.Min(room.Width - 1, x + radius); i++)
            for (int j = Math.Max(0, y - radius); j <= Math.Min(room.Height - 1, y + radius); j++)
            {
                double away = Math.Sqrt((i - x) * (i - x) + (j - y) * (j - y));
                if (away <= radius + 0.4 && away > radius - thick + 0.4 && (keep == null || keep(i, j))) room.Solid[i, j] = room.Cable[i, j] = true;
            }
    }

    /// <summary>The first open row over whatever is at or under this spot.</summary>
    internal static int Foot(Layout room, int x, int near)
    {
        while (room.Solid[x, near]) near++;
        while (!room.Solid[x, near - 1]) near--;
        return near;
    }

    /// <summary>A pole from the ground near a spot up to a height, or to whatever it meets first.</summary>
    internal static void Rope(Layout room, int x, int near, int top)
    {
        for (int y = Foot(room, x, near); y <= top && !room.Solid[x, y]; y++) room.VerticalPole[x, y] = true;
    }

    // --- Moorings: concrete, rust and fallen cable, with ground underfoot ---

    /// <summary>Mooring: a wedge of concrete with the end of a cable set in it. Over it and under the cable, or through the hole for the pin.</summary>
    private static Layout A01()
    {
        Layout room = Screens("dcan_a01", 2, 1);
        Open(room, 0, 8, 135, 37);
        Far(room, 0, 30, 135, 22, 6, 2);
        room.Block(0, 8, 11, 37).Carve(4, 8, 11, 13);
        for (int x = 38; x <= 84; x++) room.Block(x, 8, x, 9 + (x - 38) * 18 / 46);
        room.Block(85, 8, 97, 24);
        Strand(room, 76, 27, 120, 47, 0, 7);
        room.Carve(74, 25, 98, 26);
        // For the pin.
        room.Carve(60, 8, 78, 14).Carve(38, 8, 59, 9).Carve(79, 8, 97, 9);
        Disc(room, room.Solid, 69, 13, 2);
        Open(room, 98, 4, 117, 7);
        room.WaterLevel = 5;
        room.Block(118, 8, 135, 37).Carve(118, 8, 131, 13);
        room.Block(18, 29, 36, 37).Block(22, 27, 33, 28);
        Pole(room, 100, 4, 28);
        Rope(room, 115, 4, 12);
        Chute(room, "DCAN_A02", 28, 27, 8);
        Exit(room, GateName(CanopyGate), 4, 8, -1, 0);
        Exit(room, "DCAN_A05", 131, 8, 1, 0);
        Gear(room, "TetherSpool", 76, 8);
        Spear(room, 94, 26);
        room.Fruit((20, 24), (35, 24), (62, 12), (128, 12));
        Weathered(room, 3);
        return room;
    }

    /// <summary>Bottlescrew: the thing that kept a cable tight, wound almost right out. Up between its frame and its threads.</summary>
    private static Layout A02()
    {
        Layout room = Air("dcan_a02", 1, 2);
        room.Block(14, 0, 45, 9).Block(12, 10, 55, 15);
        room.Block(14, 16, 17, 64).Block(50, 16, 53, 64).Block(12, 60, 55, 65).Block(24, 66, 55, 75);
        void Screw(int bottom, int top)
        {
            room.Block(31, bottom, 36, top);
            for (int y = bottom + 1; y + 3 <= top; y += 5) room.Block(28, y, 30, y + 1).Block(37, y + 2, 39, y + 3);
        }
        Screw(20, 33);
        Screw(44, 59);
        room.Block(25, 32, 44, 34);
        room.Block(43, 46, 49, 48).Block(18, 45, 21, 47);
        // The way out to the left.
        room.Block(0, 10, 11, 15).Block(0, 16, 3, 26).Block(4, 22, 13, 26).Carve(14, 16, 17, 20);
        Pole(room, 21, 16, 40);
        Pole(room, 40, 35, 54);
        Pole(room, 25, 35, 51);
        Pole(room, 47, 16, 31);
        Drop(room, "DCAN_A01", 19, 16);
        Exit(room, "DCAN_A03", 4, 16, -1, 0);
        Chute(room, "DCAN_B04", 46, 60, 49);
        Den(room, 42, 16, 0, -1);
        Gear(room, "SailSeed", 19, 48);
        room.Fruit((9, 18), (24, 56), (48, 57));
        room.Soften(2);
        return room;
    }

    /// <summary>Slack: three great loops of cable that came down in a heap. Over them, or in and out of them.</summary>
    private static Layout A03()
    {
        Layout room = Screens("dcan_a03", 2, 1);
        Open(room, 0, 7, 135, 37);
        Far(room, 0, 33, 135, 28, 7, 2);
        void Loop(int x, int y, int radius)
        {
            Disc(room, room.Solid, x, y, radius);
            for (int i = x - radius; i <= x + radius; i++) for (int j = 7; j < 38; j++) if (room.Solid[i, j]) room.Cable[i, j] |= (i - x) * (i - x) + (j - y) * (j - y) > (radius - 5) * (radius - 5);
            Disc(room, room.Solid, x, y, radius - 4, false);
            Disc(room, room.Backing, x, y, radius - 4);
        }
        Loop(30, 5, 18);
        Loop(98, 6, 21);
        Loop(63, 3, 18);
        room.Block(0, 0, 135, 6);
        room.Block(0, 7, 6, 24).Carve(4, 7, 6, 12);
        // Each has its way in at a different height.
        room.Carve(11, 7, 17, 9).Carve(43, 12, 54, 14).Carve(78, 7, 85, 8).Carve(112, 16, 119, 18);
        // One end of it, coiled up tight.
        Ring(room, 97, 12, 5, 5);
        room.Block(24, 7, 33, 7).Block(25, 8, 32, 8).Block(27, 9, 30, 9).Block(66, 7, 72, 7).Block(67, 8, 70, 8);
        room.Block(122, 7, 135, 15).Block(132, 16, 135, 37).Block(124, 25, 135, 37);
        room.Block(84, 32, 112, 37);
        Rope(room, 9, 7, 21);
        Pole(room, 43, 8, 16);
        Rope(room, 51, 7, 16);
        Rope(room, 111, 7, 20);
        Rope(room, 121, 7, 20);
        Rope(room, 78, 22, 29);
        Exit(room, "DCAN_A04", 4, 7, -1, 0);
        Exit(room, "DCAN_A02", 131, 16, 1, 0);
        Chute(room, "DCAN_B03", 98, 32, 28);
        Den(room, 58, 7, 0, -1);
        Gear(room, "TetherSpool", 104, 7);
        Gear(room, "TetherSpool", 105, 7);
        Spear(room, 69, 10);
        room.Fruit((22, 14), (38, 14), (56, 14), (88, 15), (108, 14), (90, 30));
        Weathered(room, 2);
        return room;
    }

    /// <summary>Tie-down: three cables run up out of one block and spread like a fan.</summary>
    private static Layout A04()
    {
        Layout room = Air("dcan_a04", 1, 2);
        room.Block(0, 0, 42, 9).Block(0, 10, 8, 26).Carve(4, 10, 8, 15);
        Strand(room, 24, 10, 58, 24, 2, 5);
        Stay(room, 18, 10, 52, 65, 5);
        Stay(room, 9, 26, 15, 66, 4);
        room.Block(10, 64, 60, 75);
        room.Block(56, 17, 67, 24).Block(64, 25, 67, 38).Block(56, 33, 63, 38);
        // Holes in the middle one, and a tie across.
        room.Carve(23, 22, 33, 24);
        room.Block(14, 44, 42, 46).Carve(33, 44, 35, 46);
        Rope(room, 36, 16, 27);
        Rope(room, 18, 11, 33);
        Rope(room, 34, 37, 50);
        // Someone's cabin, built onto the outermost.
        room.Block(0, 47, 13, 62).Carve(4, 50, 18, 54);
        Chute(room, "DCAN_B01", 26, 64, 47);
        Exit(room, GateName(MiddensCanopyGate), 4, 10, -1, 0);
        Exit(room, "DCAN_A03", 63, 25, 1, 0);
        Exit(room, "DCAN_S01", 4, 50, -1, 0);
        Den(room, 13, 10, 0, -1);
        Gear(room, "TetherSpool", 38, 47);
        Spear(room, 60, 25);
        room.Fruit((12, 24), (20, 40), (22, 60), (38, 58), (46, 44));
        room.Soften(2);
        return room;
    }

    /// <summary>Winch house: a drum and its gears, stopped with a cable still on them. In between the teeth.</summary>
    private static Layout A05()
    {
        Layout room = Screens("dcan_a05", 2, 1);
        room.Carve(8, 7, 127, 31).Carve(4, 7, 7, 12);
        void Cog(int x, int y, int radius)
        {
            Disc(room, room.Solid, x, y, radius);
            for (int i = 0; i < 8; i++)
            {
                double turn = Math.PI * i / 4 + 0.2;
                int toX = (int)Math.Round(x + Math.Cos(turn) * (radius + 1)), toY = (int)Math.Round(y + Math.Sin(turn) * (radius + 1));
                room.Block(toX - 1, toY - 1, toX + 1, toY + 1);
            }
            Disc(room, room.Solid, x, y, 1, false);
        }
        room.Block(8, 25, 24, 31).Block(18, 7, 22, 9);
        Disc(room, room.Solid, 44, 19, 10);
        Ring(room, 44, 19, 10, 3);
        Disc(room, room.Solid, 44, 19, 2, false);
        Strand(room, 48, 30, 66, 39, 0, 4);
        Cog(82, 18, 8);
        Cog(101, 24, 6);
        room.Block(108, 7, 127, 12).Block(92, 7, 96, 10).Block(64, 7, 66, 13);
        room.Block(112, 26, 127, 31).Block(72, 30, 90, 31);
        Rope(room, 31, 7, 26);
        Rope(room, 60, 7, 27);
        Rope(room, 70, 7, 24);
        Rope(room, 106, 7, 16);
        Chute(room, "DCAN_B02", 118, 26, 13);
        Exit(room, "DCAN_A01", 4, 7, -1, 0);
        Den(room, 127, 13, 1, 0);
        Gear(room, "ClingResin", 44, 30);
        Gear(room, "TetherSpool", 94, 11);
        Spear(room, 20, 10);
        room.Fruit((14, 21), (72, 27), (88, 27), (124, 22));
        room.Soften(3);
        return room;
    }

    // --- Tangle ---

    /// <summary>Nest: a bowl of bent metal on two cables, big enough for the thing that built it.</summary>
    private static Layout B01(bool down = false)
    {
        Layout room = Air(down ? "dcan_b01down" : "dcan_b01", 2, 1);
        room.Block(54, 0, 66, 8).Block(50, 4, 70, 7);
        Strand(room, 0, 16, 40, 21, 3, 4);
        // The Heir finds it tipped over. The cable on one side has slipped out from under it.
        if (!down) Strand(room, 80, 21, 126, 13, 3, 4);
        else
        {
            Strand(room, 79, 8, 91, 6, 0, 4);
            Strand(room, 97, 6, 107, 11, 0, 4);
            room.Block(108, 8, 126, 11);
            Pole(room, 80, 8, 19);
        }
        Ring(room, 60, 29, 23, 4, (x, y) => y <= (down ? 22 - (x - 60) * 0.42 : 22));
        room.Block(52, 9, 68, 10);
        // Whatever it could carry, stuck in the sides.
        if (!down)
        {
            room.Block(28, 17, 38, 18).Block(82, 16, 95, 17).Block(33, 22, 38, 23).Block(82, 21, 88, 22);
            foreach ((int x, int top) in new[] { (43, 31), (48, 25), (73, 27), (77, 32) }) Rope(room, x, 22, top);
        }
        else
        {
            room.Block(28, 17, 38, 18).Block(31, 29, 38, 30).Block(83, 13, 92, 14).Block(101, 11, 126, 12).Carve(36, 22, 43, 25);
            foreach ((int x, int top) in new[] { (44, 36), (49, 25), (89, 22) }) Rope(room, x, 22, top);
        }
        Rope(room, 30, 22, 27);
        room.Block(0, 8, 4, 27);
        room.Block(6, 28, 30, 37).Block(10, 26, 24, 27);
        room.Block(126, 6, 135, 13).Block(132, 14, 135, 27).Block(126, 22, 131, 27);
        Drop(room, "DCAN_A04", 60, 11);
        Chute(room, "DCAN_C02", 17, 26, Foot(room, 17, 20));
        Exit(room, "DCAN_B03", 131, 14, 1, 0);
        Den(room, 128, 14, 0, -1);
        foreach (int x in new[] { 55, 64, 67 }) Spear(room, x, 11);
        Gear(room, "SailSeed", 57, 11);
        room.Fruit((8, 24), (27, 24), (130, 18));
        room.Soften(2);
        return room;
    }

    /// <summary>Net: strung under the canopy to stop things falling on whoever was below. It has caught a carriage, a length of pipe and a wall.</summary>
    private static Layout B02(bool down = false)
    {
        Layout room = Air(down ? "dcan_b02down" : "dcan_b02", 2, 2);
        room.Block(0, 34, 13, 75).Block(4, 26, 13, 33).Carve(4, 52, 13, 57);
        room.Block(114, 0, 135, 75).Block(110, 8, 113, 30).Carve(114, 44, 127, 49);
        room.Block(90, 66, 113, 75);
        // What it caught.
        Ring(room, 43, 32, 9, 2, (x, y) => !(x > 43 && y is >= 30 and <= 34) && !(y > 32 && x is >= 41 and <= 45));
        for (int x = 34; x <= 52; x++) for (int y = 23; y <= 41; y++) room.Cable[x, y] = false;
        room.Block(66, 18, 92, 29).Carve(68, 21, 90, 27).Carve(66, 21, 67, 24).Carve(91, 23, 92, 26).Carve(76, 28, 78, 29);
        room.Block(80, 21, 83, 23);
        // What is left of a gangway over it. With enough food in him the Heir can run and jump the gaps. Otherwise he has to go down through the net.
        if (down)
        {
            room.Block(17, 50, 42, 51);
            Slab(room, 51, 48, 74, 46, 2);
            Pole(room, 22, 52, 63);
            Pole(room, 71, 49, 66);
        }
        // By the Heir's time most of it has torn, and the carriage has gone nose down through the bottom.
        if (down) Tip(room, 60, 16, 94, 31, 66, 24, 28, 0, 4);
        Slab(room, 84, 39, 108, 46, 3);
        // The net hangs lower in the middle.
        for (int x = 14; x <= 113; x++)
        {
            double low = Math.Sin(Math.PI * (x - 14) / 99);
            int top = (int)Math.Round(54 - 8 * low), bottom = (int)Math.Round(46 - 30 * low);
            for (int y = bottom; y <= top; y++)
            {
                bool wreck = (x is >= 66 and <= 92 && y is >= 18 and <= 29) || (x - 43) * (x - 43) + (y - 32) * (y - 32) < 56;
                if (room.Solid[x, y] || wreck) continue;
                // A stretch of it has torn.
                if (x is > 54 and < 62 && y > 30) continue;
                if (down && (x is > 47 and < 96 && y > 33 - Scenery.Hash(x / 9, 3, 7) % 6 || x is > 62 and < 96)) continue;
                if (x % 9 == 2) room.VerticalPole[x, y] = true;
                if (y % 8 == 0) room.HorizontalPole[x, y] = true;
            }
        }
        Pole(room, 15, 46, 55);
        Rope(room, 43, 26, 48);
        Rope(room, 111, 31, 46);
        if (down) Rope(room, 82, 28, 45);
        Exit(room, "DCAN_B06", 4, 52, -1, 0);
        Drop(room, "DCAN_A05", 122, 44);
        Chute(room, "DCAN_D03", 102, 66, Foot(room, 102, 48));
        Den(room, 127, 44, 1, 0);
        Gear(room, "TetherSpool", 72, down ? Foot(room, 72, 24) : 21);
        Gear(room, "TetherSpool", 73, down ? Foot(room, 73, 24) : 21);
        Spear(room, down ? 108 : 87, down ? Foot(room, 108, 48) : 21);
        room.Fruit((down ? 100 : 86, down ? 36 : 25), (48, 36), (98, 62), (120, 47), (10, 55));
        room.Soften(2);
        return room;
    }

    /// <summary>Core: inside the cable. Two hollow strands wind round each other from one end to the other, and cross where they touch.</summary>
    private static Layout B03()
    {
        Layout room = Screens("dcan_b03", 3, 1);
        double Middle(int x) => 22 - 8 * Math.Sin(Math.PI * x / 203);
        double Turn(int x) => 6.4 * Math.Sin(2 * Math.PI * x / (203 / 3.0));
        for (int x = 4; x <= 199; x++)
            foreach (int side in new[] { 1, -1 })
            {
                int floor = (int)Math.Round(Middle(x) + side * Turn(x)), tall = side > 0 ? 4 : 5;
                room.Carve(x, floor, x, floor + tall - 1);
                // Where a strand has worn through, there is only sky behind.
                if ((x + side * 20) % 57 < 9) room.Fill(room.Backing, x, floor, x, floor + tall - 1, false);
            }
        // The outside of it, with nothing above or below.
        for (int x = 0; x < 204; x++)
        {
            int top = (int)Math.Round(Middle(x)) + 15, bottom = (int)Math.Round(Middle(x)) - 11;
            for (int y = Math.Max(0, bottom); y <= Math.Min(37, top); y++) if (room.Solid[x, y]) room.Cable[x, y] = true;
        }
        // Between the strands, for anyone small.
        room.Carve(47, 16, 54, 19).Carve(49, 20, 49, 22).Platform(49, 49, 21).Carve(53, 13, 53, 15);
        room.Carve(150, 14, 156, 17).Carve(155, 18, 155, 20).Platform(155, 155, 19).Carve(151, 11, 151, 13);
        // Two places where the inner wires have pushed in.
        room.Block(17, 29, 20, 31).Block(118, 11, 121, 13).Block(184, 28, 187, 31);
        Exit(room, "DCAN_B01", 4, 22, -1, 0);
        Exit(room, "DCAN_X01", 199, 22, 1, 0);
        Drop(room, "DCAN_A03", 85, 8);
        Den(room, 116, 8, 0, -1);
        Gear(room, "TetherSpool", 51, 16);
        Gear(room, "ClingResin", 153, 14);
        Spear(room, 152, 14);
        room.Fruit((34, 19), (52, 24), (85, 22), (136, 17), (170, 20));
        room.Soften(2);
        return room;
    }

    /// <summary>Spool: a drum of cable on its side, hung in the middle of nowhere. Up the loose end, or through the hole in the middle.</summary>
    private static Layout B04(bool down = false)
    {
        Layout room = Air(down ? "dcan_b04down" : "dcan_b04", 1, 2);
        room.Block(20, 0, 47, 13);
        room.Block(8, 14, 59, 18).Block(8, 54, 59, 58);
        for (int y = 19; y <= 53; y++)
            for (int x = 21 + y / 2 % 2; x <= 46 - y / 2 % 2; x++) room.Solid[x, y] = room.Cable[x, y] = true;
        // Through the middle, on ledges.
        room.Carve(31, 19, 36, 58).Carve(20, 19, 47, 21);
        room.Block(31, 28, 33, 29).Block(34, 38, 36, 39).Block(31, 48, 33, 49);
        if (!down)
        {
            Pole(room, 35, 19, 31);
            Pole(room, 32, 30, 41);
            Pole(room, 35, 40, 51);
            Pole(room, 32, 50, 60);
            // The loose end, which has pulled through the top.
            room.Carve(12, 54, 15, 58);
            Pole(room, 14, 24, 61);
            Pole(room, 11, 19, 33);
        }
        else
        {
            // Most of the cable has run off it, and it has gone over until the top came to rest on the ledge.
            for (int y = 24; y <= 53; y++)
                for (int x = 20; x <= 47; x++)
                    if (x <= 24 + Scenery.Hash(y / 5, 2, 9) % 4 || x >= 43 - Scenery.Hash(y / 6, 4, 9) % 4) room.Solid[x, y] = room.Cable[x, y] = false;
            Tip(room, 6, 19, 61, 58, 34, 19, 11);
            Pole(room, 35, 19, 32);
            Pole(room, 35, 33, 42);
            Pole(room, 41, 40, 52);
            Pole(room, 41, 53, 62);
            Pole(room, 14, 19, 40);
            Pole(room, 24, 44, 65);
            Rope(room, 57, 54, 64);
        }
        room.Block(60, 50, 67, 58).Block(64, 59, 67, 75).Block(56, 66, 63, 75);
        room.Block(16, 66, 48, 75);
        Drop(room, "DCAN_A02", 34, 19);
        Chute(room, "DCAN_X01", 26, 66, 59);
        Exit(room, "DCAN_B06", 63, 59, 1, 0);
        Den(room, 52, 19, 0, -1);
        Gear(room, "SailSeed", 55, 19);
        Gear(room, "TetherSpool", down ? 11 : 35, down ? 19 : 40);
        room.Fruit((52, 48), (18, 50), (40, 62), (60, 62));
        room.Soften(2);
        return room;
    }

    /// <summary>Tackle: two pulleys, one over the other, and the ropes between them. Not all of the ropes go all the way.</summary>
    private static Layout B05(bool down = false)
    {
        Layout room = Air(down ? "dcan_b05down" : "dcan_b05", 1, 3);
        room.Block(29, 0, 54, 12).Block(29, 13, 39, 21);
        // The bottom one has come off by the Heir's time, and rolled as far as the plate. The top one hangs on by its edge.
        foreach ((int x, int y, int radius) in down ? new[] { (22, 33, 11), (38, 74, 12) } : new[] { (34, 32, 11), (34, 82, 12) })
        {
            Disc(room, room.Solid, x, y, radius);
            Ring(room, x, y, radius, 2);
            Disc(room, room.Solid, x, y, 2, false);
            Disc(room, room.Backing, x, y, 2);
        }
        // What is left of the plates that held them.
        if (!down)
        {
            Ring(room, 34, 32, 16, 2, (x, y) => x <= 22 && y >= 26);
            Ring(room, 34, 82, 18, 2, (x, y) => x >= 46 && y <= 90);
            room.Block(48, 66, 53, 69).Block(12, 24, 19, 27).Block(49, 88, 51, 100);
        }
        else
        {
            Stay(room, 47, 78, 49, 100, 3);
            Slab(room, 40, 40, 58, 47, 3);
            room.Block(8, 22, 11, 29).Block(12, 22, 15, 27);
            Pole(room, 10, 30, 47);
            Pole(room, 37, 22, 47);
        }
        room.Block(12, 22, 30, 23);
        room.Block(24, 100, 52, 113).Block(30, 95, 36, 99);
        Pole(room, down ? 45 : 48, 13, down ? 39 : 53);
        if (!down)
        {
            Rope(room, 27, 46, 71);
            Rope(room, 40, 46, 60);
            Pole(room, 21, 46, 92);
            Pole(room, 16, 28, 50);
        }
        else
        {
            Pole(room, 45, 45, 63);
            Pole(room, 25, 44, 94);
            Pole(room, 53, 48, 88);
        }
        Drop(room, "DCAN_X01", 51, 13);
        Chute(room, "DCAN_E01", 44, 100, Foot(room, 44, 96));
        Gear(room, "TetherSpool", down ? 36 : 15, down ? 22 : 28);
        Gear(room, "ClingResin", 51, down ? Foot(room, 51, 48) : 70);
        Gear(room, "TetherSpool", 42, 13);
        Gear(room, "TetherSpool", 43, 13);
        Spear(room, 45, 13);
        room.Fruit((28, 66), (39, 97), (50, 60));
        room.Soften(2);
        return room;
    }

    /// <summary>Hut: where whoever looked after the cables lived. Tied to two of them, and it has started to tip.</summary>
    private static Layout B06(bool down = false)
    {
        Layout room = Air(down ? "dcan_b06down" : "dcan_b06", 1, 1);
        room.Block(16, 9, 38, 13).Block(39, 8, 53, 12).Block(20, 7, 48, 8);
        room.Block(13, 26, 57, 28);
        Panel(room, 18, 14, 51, 25);
        room.Block(16, 19, 17, 25).Block(52, 13, 53, 14).Block(52, 21, 53, 25);
        // A sleeping loft over the stove.
        room.Block(38, 19, 51, 20).Carve(39, 13, 51, 13);
        room.Fill(room.Backing, 26, 17, 31, 21, false);
        room.Block(18, 14, 21, 15);
        // It did tip. The roof held, and the rest hangs from one corner of it.
        if (down)
        {
            room.Carve(52, 21, 53, 25);
            Tip(room, 13, 7, 53, 25, 17, 25, 13);
            Sink(room, 30, 52);
        }
        if (!down) Pole(room, 36, 14, 23);
        else
        {
            Rope(room, 38, 12, 25);
            Pole(room, 57, 3, 24);
        }
        Pole(room, 13, 13, 25);
        Pole(room, 20, 29, 37);
        Pole(room, 50, 29, 37);
        room.Block(24, 29, 40, 37);
        room.Block(0, 4, 10, 11).Block(0, 12, 3, 27).Block(4, 19, 8, 27);
        room.Block(60, 8, 67, 16).Block(64, 17, 67, 32).Block(61, 25, 63, 32);
        room.Block(54, 13, 56, 14);
        Chute(room, "DCAN_S02", 28, 26, down ? Foot(room, 28, 14) : 14);
        Exit(room, "DCAN_B04", 4, 12, -1, 0);
        Exit(room, "DCAN_B02", 63, 17, 1, 0);
        if (!down) room.Hearth(45, 13, 0);
        Gear(room, "TetherSpool", down ? 45 : 48, down ? Foot(room, 45, 9) : 21);
        Gear(room, "SailSeed", 42, down ? Foot(room, 42, 9) : 21);
        Spear(room, 22, down ? Foot(room, 22, 14) : 14);
        room.Fruit((24, 22), (34, 22), (56, 22), (7, 16));
        room.Soften(2);
        return room;
    }

    /// <summary>
    /// The crossing: every cable meets here, round one great knot. From the arms over it he can see both walls, one on either side.
    /// </summary>
    private static Layout X01(bool down = false)
    {
        Layout room = Air(down ? "dcan_x01down" : "dcan_x01", 2, 2);
        FarWall(room, true, 16);
        FarWall(room, false, 14);
        Strand(room, 0, 44, 54, 40, 3, 8);
        if (!down)
        {
            Strand(room, 82, 37, 135, 42, 3, 8);
            Strand(room, 0, 13, 60, 24, 4, 7);
        }
        else
        {
            // Two of the three have parted.
            Strand(room, 80, 37, 97, 31, 0, 8);
            Strand(room, 104, 32, 135, 42, 0, 8);
            Strand(room, 0, 13, 36, 6, 0, 7);
            Strand(room, 41, 7, 60, 24, 0, 7);
        }
        room.Block(58, 0, 78, 22).Block(58, 54, 80, 75);
        // The knot: a way round the inside of it, and a solid heart.
        Disc(room, room.Solid, 68, 38, 18);
        Ring(room, 68, 38, 18, 5);
        Disc(room, room.Solid, 68, 38, 13, false);
        Disc(room, room.Backing, 68, 38, 13);
        Disc(room, room.Solid, 68, 38, 7);
        Ring(room, 68, 38, 7, 7);
        // Its heart has split.
        if (down) for (int y = 30; y <= 46; y++) room.Carve(63 + (y - 30) / 2 + y / 4 % 2, y, 66 + (y - 30) / 2 + y / 4 % 2, y);
        // In from the cables.
        room.Carve(47, 41, 57, 45).Carve(79, 38, 89, 42).Carve(50, 25, 62, 28);
        Pole(room, 57, 31, 47);
        Pole(room, 79, 30, 47);
        // Arms over it, to look out from.
        if (!down)
        {
            room.Block(34, 60, 57, 62).Block(44, 58, 57, 59).Block(81, 64, 104, 66).Block(81, 61, 92, 63);
            Rope(room, 31, 44, 66);
            Rope(room, 107, 42, 58);
            Rope(room, 100, 67, 72);
            // One of them has let go of a piece, as far as its rope.
            room.Block(92, 48, 103, 50);
            Pole(room, 95, 51, 63);
        }
        else
        {
            // One arm has bent as far as it will go, and most of the other is lying on the cable.
            Slab(room, 33, 49, 57, 62, 4);
            room.Block(81, 64, 91, 66).Block(81, 61, 87, 63).Block(92, 65, 93, 66);
            Slab(room, 92, 38, 108, 35, 4);
            Rope(room, 96, 40, 71);
            room.Block(56, 8, 57, 16).Block(83, 26, 86, 30).Block(127, 28, 128, 34).Block(53, 11, 57, 16).Block(87, 27, 87, 27).Block(120, 27, 128, 31);
            Rope(room, 52, 24, 32);
        }
        room.Block(0, 30, 6, 44).Block(0, 45, 3, 62).Block(4, 52, 9, 62);
        room.Block(129, 28, 135, 42).Block(132, 43, 135, 60).Block(127, 50, 131, 60);
        room.Block(0, 4, 6, 13).Block(0, 14, 3, 28).Block(4, 21, 8, 28);
        Exit(room, "DCAN_C01", 4, 45, -1, 0);
        Exit(room, "DCAN_D01", 131, 43, 1, 0);
        Exit(room, "DCAN_B03", 4, 14, -1, 0);
        Drop(room, "DCAN_B04", 61, 25);
        Chute(room, "DCAN_B05", 72, 51, Foot(room, 72, 47));
        Gear(room, "TetherSpool", 53, 63);
        Gear(room, "TetherSpool", 54, 63);
        Gear(room, "SailSeed", 84, 67);
        Gear(room, "SailSeed", 85, 67);
        Spear(room, 64, 26);
        room.Fruit((38, down ? 47 : 55), (52, 55), (90, 58), (down ? 84 : 98, 60), (62, 48), (76, 30));
        room.Soften(2);
        return room;
    }

    // --- West: long drops and rust, and cold in the Heir's time ---

    /// <summary>
    /// Long span: the last whole cable to the west, and a thinner one over it to carry it. In the Heir's time it has parted, and both ends hang.
    /// </summary>
    private static Layout C01(bool down = false)
    {
        Layout room = Air(down ? "dcan_c01down" : "dcan_c01", 3, 1);
        FarWall(room, true, 9);
        room.Block(0, 8, 7, 21).Block(0, 22, 3, 37).Block(4, 29, 9, 37);
        room.Block(196, 6, 203, 17).Block(200, 18, 203, 37).Block(194, 25, 199, 30);
        // A clamp: iron bolted round the cable, with a way through it on top.
        void Clamp(int x, int top, int below, int above, bool through)
        {
            room.Block(x - 5, top - below, x + 5, top + above);
            if (!through) return;
            room.Carve(x - 5, top + 1, x + 5, top + 3);
            // The top half is held up by the thinner cable.
            for (int y = top + above + 1; y < room.Height && !room.Solid[x, y]; y++) room.Block(x - 1, y, x + 1, y);
        }
        if (!down)
        {
            Strand(room, 7, 21, 196, 17, 8, 6, x => x is >= 50 and <= 55 or >= 147 and <= 152);
            Strand(room, 7, 34, 196, 33, 3, 2, x => x is > 126 and < 140);
            Clamp(30, 17, 8, 3, false);
            Clamp(100, 11, 9, 11, true);
            Clamp(172, 14, 8, 9, true);
            room.Block(26, 21, 28, 22);
            foreach (int x in new[] { 46, 60, 84, 114, 143, 157, 182 }) Rope(room, x, 18, 33);
            room.Carve(83, 28, 85, 33).Carve(113, 28, 115, 33);
            room.Block(120, 18, 129, 19).Block(122, 20, 123, 31);
        }
        else
        {
            Strand(room, 7, 21, 93, 7, 0, 6, x => x is >= 48 and <= 52);
            Strand(room, 118, 9, 196, 17, 3, 6);
            Strand(room, 7, 34, 40, 30, 1, 2);
            Strand(room, 84, 31, 196, 33, 2, 2);
            // Torn ends.
            room.Block(94, 5, 95, 6).Block(116, 5, 117, 7).Block(41, 28, 42, 30);
            Clamp(30, 17, 8, 3, false);
            room.Block(99, 2, 111, 7).Block(101, 0, 109, 1);
            Rope(room, 105, 8, 29);
            Clamp(172, 14, 8, 9, true);
            Rope(room, 88, 12, 30);
            foreach (int x in new[] { 143, 182 }) Rope(room, x, 18, 33);
            room.Carve(87, 28, 89, 33);
        }
        Exit(room, "DCAN_C02", 4, 22, -1, 0);
        Exit(room, "DCAN_X01", 199, 18, 1, 0);
        Gear(room, "TetherSpool", down ? 107 : 98, down ? 8 : 12);
        Gear(room, "SailSeed", 170, 15);
        Spear(room, 34, 21);
        room.Fruit((14, 28), (24, 28), (166, 28), (190, 28), (down ? 124 : 126, 24));
        room.Soften(2);
        return room;
    }

    /// <summary>Cable car: it stopped halfway, and nobody ever came. Through it, or over its roof and along the cable.</summary>
    private static Layout C02(bool down = false)
    {
        Layout room = Air(down ? "dcan_c02down" : "dcan_c02", 2, 1);
        FarWall(room, true, 13);
        Strand(room, 0, 33, 135, 34, 2, 3);
        room.Block(0, 3, 18, 11).Block(3, 0, 12, 2).Block(0, 12, 3, 37);
        // The car, with a bench at either end and a bulkhead between.
        room.Block(42, 6, 90, 22).Block(47, 4, 85, 5).Carve(45, 9, 87, 19);
        room.Carve(42, 9, 44, 13).Carve(88, 12, 90, 16);
        room.Block(82, 9, 87, 11).Block(50, 9, 55, 10).Block(50, 11, 51, 13);
        room.Block(63, 9, 65, 19).Carve(63, 14, 65, 17).Block(60, 9, 62, 11).Block(66, 9, 69, 11);
        room.Carve(74, 20, 76, 22).Platform(74, 76, 22);
        foreach (int x in new[] { 47, 55, 68, 80 }) room.Fill(room.Backing, x, 13, x + 4, 17, false);
        // It hangs on by two arms. The third has gone.
        room.Block(50, 23, 52, 31).Block(82, 23, 84, 31).Block(48, 23, 54, 24).Block(80, 23, 86, 24);
        // Each arm is a pair of plates, with room to walk between them, so the roof can be crossed from end to end.
        foreach (int x in new[] { 50, 82 })
        {
            room.Carve(x, 25, x + 2, 27);
            room.Fill(room.Backing, x, 25, x + 2, 27);
        }
        if (!down)
        {
            Pole(room, 75, 9, 27);
            Pole(room, 24, 6, 30);
            Pole(room, 30, 10, 30);
            Pole(room, 37, 5, 21);
            Rail(room, 28, 41, 21);
            // A gangway that has dropped at one end.
            Slab(room, 91, 11, 106, 5, 2);
            Pole(room, 110, 7, 30);
        }
        else
        {
            // The second arm has gone as well, so it hangs from the first with its nose down.
            room.Carve(82, 23, 84, 31).Fill(room.Backing, 82, 23, 84, 31, false);
            for (int x = 74; x <= 76; x++) room.Thin[x, 22] = false;
            Tip(room, 40, 4, 92, 27, 51, 28, 15);
            Sink(room, 44, 66);
            Strand(room, 0, 33, 135, 34, 2, 3);
            room.Block(82, 27, 84, 31).Block(81, 26, 82, 28);
            Pole(room, 23, 6, 30);
            Pole(room, 32, 8, 30);
            Pole(room, 73, 4, 30);
            // From the roof it is a long jump to what is left of the gangway, and only a well-fed Heir will make it. The rest climb out of the bottom.
            Pole(room, 92, 2, 11);
            Pole(room, 110, 12, 24);
            room.Block(95, 9, 114, 10).Block(81, 13, 83, 15);
        }
        room.Block(115, 0, 135, 12).Block(132, 13, 135, 37).Block(126, 21, 131, 24);
        Exit(room, "DCAN_C03", 4, 12, -1, 0);
        Exit(room, "DCAN_C01", 131, 13, 1, 0);
        Drop(room, "DCAN_B01", 121, 13);
        Den(room, 126, 13, 0, -1);
        Gear(room, "TetherSpool", down ? 48 : 53, down ? Foot(room, 48, 12) : 11);
        Gear(room, "ClingResin", down ? 55 : 78, down ? Foot(room, 55, 12) : 9);
        Spear(room, down ? 117 : 67, down ? 13 : 12);
        room.Fruit((58, 16), (72, 16), (12, 28), (129, 18));
        room.Soften(2);
        return room;
    }

    /// <summary>Birdcage: a cable that was let go too fast. Its strands have sprung apart, and the way up is in between them.</summary>
    private static Layout C03(bool down = false)
    {
        Layout room = Air(down ? "dcan_c03down" : "dcan_c03", 1, 2);
        FarWall(room, true, 11);
        room.Block(18, 0, 67, 8).Block(64, 9, 67, 24).Block(58, 17, 63, 24);
        room.Block(16, 65, 56, 75);
        int At(int strand, int y) => 32 + (int)Math.Round(strand * 11 * Math.Sin(Math.PI * (y - 5) / 63));
        // By the Heir's time only two of them still go all the way up.
        bool Snapped(int strand, int y) => strand switch { -2 => y is >= 24 and <= 58, 0 => y is >= 31 and <= 45, 2 => y is >= 27 and <= 50, _ => false };
        for (int y = 9; y <= 64; y++)
            for (int strand = -2; strand <= 2; strand++)
                if (!down || !Snapped(strand, y))
                for (int x = At(strand, y) - 1; x <= At(strand, y) + 1; x++) room.Solid[x, y] = room.Cable[x, y] = true;
        void Hole(int strand, int bottom) { for (int y = bottom; y <= bottom + 3; y++) room.Carve(At(strand, bottom + 1) - 2, y, At(strand, bottom + 1) + 2, y); }
        // Bands that still hold them, between one strand and the next.
        void Band(int strand, int y) => room.Block(At(strand, y), y, At(strand + 1, y), y + 1);
        Band(1, 19); Band(0, 27); Band(0, 47); Band(-1, 22); Band(1, 53);
        if (!down) { Band(1, 38); Band(-1, 41); Band(-2, 30); }
        else
        {
            // What came off is hanging from a band, or lying across two strands.
            Slab(room, 22, 38, 36, 35, 3);
            room.Block(44, 40, 53, 41).Block(52, 42, 53, 44).Block(9, 25, 12, 27).Block(12, 23, 14, 25);
        }
        Hole(2, 21); Hole(1, 29); Hole(0, 36); Hole(-1, 43); Hole(0, 49); Hole(1, 55); Hole(-1, 24); Hole(2, 55);
        if (!down) room.Carve(25, 41, 27, 42);
        Rope(room, 57, 9, 28);
        Rope(room, 47, 24, 36);
        Rope(room, 35, 50, 59);
        if (!down) Rope(room, 16, 33, 47);
        Rope(room, 23, 20, 27);
        Rope(room, 38, 29, 45);
        Rope(room, 26, 25, 58);
        if (down) Rope(room, 49, 42, 52);
        if (down) Rope(room, 18, 20, 32);
        // There is no way back up from under the one that has bent outwards, so there is nothing to stand on there.
        if (down) Open(room, 18, 0, 26, 8);
        if (down) Rope(room, 28, 40, 57);
        Exit(room, "DCAN_C02", 63, 9, 1, 0);
        Chute(room, "DCAN_C04", 52, 65, Foot(room, 52, 58));
        Gear(room, "TetherSpool", 27, 24);
        Gear(room, "TetherSpool", down ? 28 : 16, down ? 24 : 32);
        Spear(room, down ? 46 : 44, down ? 42 : 40);
        room.Fruit((60, 14), (49, 34), (27, 38));
        room.Soften(2);
        return room;
    }

    /// <summary>Saddle: a post with a cradle on top for the cable to lie in, on its way to the wall. The keeper's cabin is on the back of it.</summary>
    private static Layout C04()
    {
        Layout room = Air("dcan_c04", 1, 2);
        FarWall(room, true, 20);
        room.Block(20, 0, 52, 12).Block(24, 13, 26, 14);
        room.Block(30, 13, 38, 42).Carve(30, 13, 38, 16);
        for (int y = 34; y <= 48; y++) { int half = (int)Math.Round(5 + 13 * Math.Sin(Math.PI / 2 * (y - 34) / 14.0)); room.Block(34 - half, y, 34 + half, y); }
        Strand(room, 7, 56, 35, 51, 1, 6);
        Strand(room, 35, 51, 67, 64, 1, 6);
        room.Block(0, 44, 7, 56).Block(0, 57, 3, 75).Block(4, 64, 10, 75);
        // The cabin.
        room.Block(12, 21, 29, 23).Block(10, 31, 29, 32).Block(12, 28, 13, 30);
        Panel(room, 14, 24, 29, 30);
        room.Carve(30, 24, 38, 27);
        Pole(room, 43, 13, 33);
        room.Carve(46, 34, 48, 62).Carve(49, 34, 53, 48);
        Pole(room, 47, 29, 60);
        Drop(room, "DCAN_C03", 48, 13);
        Exit(room, GateName(WestCanopyGate), 4, 57, -1, 0);
        Den(room, 28, 13, 0, -1);
        room.Hearth(18, 24, 0);
        Gear(room, "TetherSpool", 24, 24);
        Gear(room, "TetherSpool", 25, 24);
        Spear(room, 22, 24);
        room.Fruit((16, 28), (34, 26), (6, 61), (22, 35));
        room.Soften(2);
        return room;
    }

    // --- East: cleaner, greener and closer together ---

    /// <summary>
    /// Twin span: two cables held apart by iron spacers, with the way between them. In the Heir's time most of the lower one has gone, and its spacers dangle.
    /// </summary>
    private static Layout D01(bool down = false)
    {
        Layout room = Air(down ? "dcan_d01down" : "dcan_d01", 3, 1);
        FarWall(room, false, 8);
        room.Block(0, 4, 7, 14).Block(0, 15, 3, 37).Block(4, 22, 8, 28);
        room.Block(196, 2, 203, 12).Block(200, 13, 203, 37).Block(195, 20, 199, 26);
        int Low(int x) => Top(7, 14, 196, 12, 5, x);
        int High(int x) => Top(0, 33, 203, 32, down ? 7 : 4, x);
        Strand(room, 0, 33, 203, 32, down ? 7 : 4, 4);
        if (!down) Strand(room, 7, 14, 196, 12, 5, 5, x => x is >= 116 and <= 121);
        else Strand(room, 7, 14, 196, 12, 5, 5, x => x is > 39 and < 57 or > 80 and < 96 or > 107 and < 152);
        void Hanging(int x, int gap) => room.Block(x, Low(x) + 1 + gap, x + 4, High(x) - 3).Block(x - 2, High(x) - 6, x + 6, High(x) - 4);
        void Standing(int x, int tall) => room.Block(x, Low(x) + 1, x + 4, Low(x) + tall).Block(x - 2, Low(x) + 1, x + 6, Low(x) + 2);
        Hanging(28, 2);
        Hanging(100, down ? 0 : 3);
        Standing(60, 5);
        Hanging(158, 2);
        if (!down)
        {
            Standing(144, 6);
            Hanging(84, 4);
            Standing(178, 5);
            // One with a hole through it.
            room.Block(44, Low(44) + 1, 49, High(44) - 3).Carve(44, Low(44) + 5, 49, Low(44) + 7);
            Rope(room, 42, 14, Low(44) + 8);
            Rope(room, 51, 14, Low(44) + 8);
        }
        else
        {
            // A piece of the lower cable that a spacer kept hold of.
            room.Block(126, 7, 141, 11).Block(131, 12, 134, High(132) - 3);
            foreach ((int x, int bottom) in new[] { (44, 7), (50, 9), (86, 6), (91, 8), (113, 5), (119, 8), (147, 6), (58, Low(58) + 1), (79, Low(79) + 1) })
                for (int y = bottom; y < High(x) - 3; y++) room.VerticalPole[x, y] = true;
        }
        foreach (int x in new[] { 20, 72, 188 })
        {
            room.Carve(x - 1, High(x) - 5, x + 1, High(x) + 1);
            Rope(room, x, Low(x) + 1, High(x) + 4);
        }
        Exit(room, "DCAN_X01", 4, 15, -1, 0);
        Exit(room, "DCAN_D02", 199, 13, 1, 0);
        Gear(room, "TetherSpool", 104, High(104) + 1);
        Gear(room, "SailSeed", 63, Low(63) + 6);
        Spear(room, 166, Low(166) + 1);
        room.Fruit((14, 20), (76, 18), (108, 18), (170, 18), (192, 18));
        room.Soften(2);
        return room;
    }

    /// <summary>Insulators: two strings of glass discs, hung in a peak, and a third straight down from it. Warm air comes up between them.</summary>
    private static Layout D02(bool down = false)
    {
        Layout room = Air(down ? "dcan_d02down" : "dcan_d02", 2, 1);
        FarWall(room, false, 12);
        room.Block(0, 5, 6, 11).Block(0, 12, 3, 27).Block(4, 19, 7, 27);
        room.Block(129, 3, 135, 10).Block(132, 11, 135, 26).Block(127, 18, 131, 26);
        // Each has lost a few, and the gaps are the way down.
        // In the Heir's time the first has come down on the third.
        if (!down) Strand(room, 7, 11, 64, 23, 0, 3, x => x is >= 43 and <= 46);
        else Strand(room, 7, 11, 62, 6, 5, 3, x => x is >= 43 and <= 47);
        Strand(room, 72, 23, 128, 10, 0, 3, x => x < 80);
        foreach (int x in down ? new[] { 14, 26, 53 } : new[] { 14, 25, 36, 57 }) { int top = down ? Top(7, 11, 62, 6, 5, x) : Top(7, 11, 64, 23, 0, x); room.Block(x, Math.Max(0, top - 7), x + 1, top + 3).Block(x - 1, Math.Max(0, top - 5), x + 2, top + 2); }
        foreach (int x in new[] { 84, 95, 106, 117 }) { int top = Top(72, 23, 128, 10, 0, x); room.Block(x, top - 7, x + 1, top + 3).Block(x - 1, top - 5, x + 2, top + 2); }
        if (!down) room.Block(34, 14, 34, 14);
        // What they hang from.
        Disc(room, room.Solid, 68, 20, 6);
        room.Block(56, 31, 80, 37);
        foreach (int x in new[] { 61, 73 }) Pole(room, x, down && x == 61 ? 9 : Foot(room, x, 27), 30);
        // The one going down has a pocket at the bottom of it.
        room.Block(66, 0, 70, 13);
        foreach (int y in new[] { 2, 7 }) room.Block(60, y, 76, y + 1);
        room.Carve(66, 4, 70, 6);
        Pole(room, 77, 4, 26);
        Pole(room, 59, 4, 13);
        Chute(room, "DCAN_E02", 68, 31, 27);
        Exit(room, "DCAN_D01", 4, 12, -1, 0);
        Exit(room, "DCAN_D04", 131, 11, 1, 0);
        Den(room, 130, 11, 0, -1);
        room.PlaceUpdraft(42, 0, 46, 34);
        Gear(room, "SailSeed", down ? 73 : 62, 4);
        Gear(room, "ClingResin", 74, 4);
        Gear(room, "SailSeed", 65, 27);
        room.Fruit((58, 28), (79, 28), (6, 16));
        room.Soften(2);
        return room;
    }

    /// <summary>Pylon: it fell across the cables and they held it. The way is up the inside of its frame.</summary>
    private static Layout D03(bool down = false)
    {
        Layout room = Air(down ? "dcan_d03down" : "dcan_d03", 2, 2);
        // By the Heir's time it has broken in the middle, and the bottom half lies flatter than the top one.
        const int Break = 66;
        int Low(int x) => 10 + (int)Math.Round((x - 6) * (down && x < Break ? 20 : 42) / 122.0);
        int High(int x) => Low(x) + 18;
        // A cable under it and one over, holding on.
        Strand(room, 0, 44, 60, 40, 3, 3);
        Strand(room, 76, 26, 135, 32, 4, 4);
        if (!down)
        {
            Slab(room, 6, Low(6), 128, Low(128), 4);
            Slab(room, 6, High(6), 128, Low(128) + 18, 3);
        }
        else
        {
            Slab(room, 6, Low(6), Break - 3, Low(Break - 3), 4);
            Slab(room, Break + 2, Low(Break + 2), 128, Low(128), 4);
            Slab(room, 6, High(6), Break - 7, High(Break - 7), 3);
            Slab(room, Break + 5, High(Break + 5), 128, High(128), 3);
        }
        // Its arms.
        if (!down) Stay(room, 46, 40, 34, 66, 3);
        else Stay(room, 46, High(46) - 1, 25, 56, 3);
        Stay(room, 86, 54, 77, 73, 3);
        for (int x = 0; x < room.Width; x++) for (int y = 47; y < room.Height; y++) if (x < 100) room.Cable[x, y] = false;
        room.Block(down ? 20 : 28, down ? 54 : 63, down ? 31 : 40, down ? 56 : 65).Block(70, 71, 84, 73);
        // Braces, first one way and then the other, each broken in a different place.
        for (int i = 0; i < 6; i++)
        {
            int left = 18 + i * 18;
            if (down && i == 2) continue;
            int foot = i % 2 == 0 ? left : left + 13, from = i % 3 == 1 ? 3 : 0, to = i % 3 == 0 ? 5 : i % 3 == 1 ? 9 : 7;
            for (int step = 0; step <= 20; step++)
            {
                int x = i % 2 == 0 ? foot + step : foot - step, y = Low(foot) + 1 + step;
                if (y > High(x) - 2) break;
                // What is left of each is still fast to one side or the other.
                if (step < from || step > to) room.Block(x - 1, y, x + 1, y);
            }
        }
        room.Block(0, 0, 10, 28).Block(11, 0, 26, 9).Carve(7, Low(7) + 1, 10, 24);
        room.Block(126, 44, 135, 75).Block(106, 70, 125, 75);
        Drop(room, "DCAN_B02", 14, Foot(room, 14, 16));
        room.Block(112, High(116), 122, 75);
        Chute(room, "DCAN_D04", 117, High(116) - 2, Foot(room, 117, 56));
        foreach (int x in new[] { 34, 52, 88, 106 }) Rope(room, x, Low(x) + 4, High(x) - 3);
        Rope(room, 43, Low(43) + 4, 31);
        // Out through the side of it, onto the arms.
        if (!down)
        {
            room.Carve(57, High(58) - 4, 59, High(58) + 2);
            Rope(room, 58, Low(58) + 4, High(58) + 5);
        }
        else
        {
            Pole(room, 62, Low(62) + 1, 46);
            Pole(room, 69, 20, 31);
        }
        Den(room, 125, Low(125) + 1, 1, 0);
        Gear(room, "TetherSpool", down ? 29 : 37, down ? 57 : 66);
        Gear(room, "ClingResin", 74, 74);
        Spear(room, 80, down ? Foot(room, 80, 38) : 30);
        room.Fruit((down ? 26 : 20, down ? 22 : 28), (44, down ? 28 : 38), (down ? 80 : 70, 46), (98, 56), (120, 60));
        room.Soften(2);
        return room;
    }

    /// <summary>Clamp: the wall's own end of it. Everything runs into the mouth of a great funnel, and the gate is at the bottom of that.</summary>
    private static Layout D04()
    {
        Layout room = Air("dcan_d04", 1, 2);
        FarWall(room, false, 12);
        room.Block(58, 0, 67, 75).Block(54, 24, 57, 50);
        room.Carve(54, 33, 63, 38);
        Slab(room, 22, 13, 57, 31, 6);
        Slab(room, 24, 64, 57, 44, 5);
        room.Block(20, 60, 23, 66).Block(18, 0, 34, 12).Block(18, 13, 21, 17);
        // What it holds: one still whole, and what is left of two more.
        Strand(room, 0, 45, 40, 42, 2, 5);
        Strand(room, 46, 40, 57, 41, 1, 3);
        room.Block(0, 36, 6, 45).Block(0, 46, 3, 60).Block(4, 53, 9, 60);
        Rope(room, 43, 30, 48);
        Rope(room, 36, 24, 36);
        Rope(room, 17, 46, 67);
        room.Block(46, 62, 57, 64).Block(46, 71, 57, 75).Carve(46, 65, 63, 70);
        Rope(room, 44, 54, 68);
        Drop(room, "DCAN_D03", 27, Foot(room, 27, 17));
        Exit(room, "DCAN_D02", 4, 46, -1, 0);
        Exit(room, GateName(EastCanopyGate), 63, 33, 1, 0);
        Exit(room, "DCAN_S03", 63, 65, 1, 0);
        Den(room, 58, 34, 0, -1);
        Gear(room, "SailSeed", 50, 65);
        Gear(room, "TetherSpool", 38, 43);
        Spear(room, 54, 65);
        room.Fruit((30, 52), (50, 45), (54, 68), (60, 36), (8, 50));
        room.Soften(2);
        return room;
    }

    // --- Over the top ---

    /// <summary>High mast: the tallest thing in the canopy, and the one place in it that has to be climbed with gear.</summary>
    private static Layout E01(bool down = false)
    {
        Layout room = Air(down ? "dcan_e01down" : "dcan_e01", 1, 3);
        room.Block(31, 0, 36, 107);
        // It snapped in the storms. The bottom third stands, the top hangs from the lookout, and the piece between is caught slantwise.
        if (down)
        {
            room.Carve(31, 42, 36, 80);
            Slab(room, 31, 41, 36, 46, 6);
            Slab(room, 20, 72, 50, 47, 7);
            room.Block(33, 77, 36, 80).Block(35, 75, 36, 76);
        }
        room.Block(14, 0, 52, 8).Block(50, 9, 52, 9).Block(14, 9, 15, 9);
        // No two the same: some have dropped at the end, and some have been pulled up.
        void Yard(int mast, int tip, int top, int lift = 0, int deep = 3)
        {
            int side = tip > mast ? 1 : -1, length = Math.Abs(tip - mast);
            for (int i = 0; i <= length; i++) { int at = top + lift * i / length; room.Block(mast + side * i, at - 1 - deep * (length - i) / (length + 1), mast + side * i, at); }
        }
        Yard(37, 45, 28, 0, 7);
        if (!down) Yard(37, 56, 46, 5, 2);
        Yard(30, 17, 36, -6);
        if (!down) Yard(30, 10, 64, 6, 5);
        Yard(37, 58, 84, -7, 4);
        if (!down) Yard(30, 21, 76, 0, 9);
        else Yard(30, 23, 86, 2, 4);
        // A basket hung off the side for whoever kept watch, and a weight still on its rope.
        if (!down)
        {
            room.Block(37, 54, 50, 55).Block(49, 56, 50, 58).Block(37, 52, 42, 53).Block(46, 64, 50, 66).Block(49, 63, 50, 63);
            Pole(room, 48, 67, 77);
            room.Block(9, 44, 14, 51).Block(10, 52, 13, 53);
            for (int y = 54; y < 72 && !room.Solid[12, y]; y++) room.VerticalPole[12, y] = true;
        }
        // A rope still hangs from the roof on that side. It ends a long way up.
        else Pole(room, 18, 60, 106);
        room.Carve(31, 9, 36, 13).Carve(31, down ? 31 : 37, 36, down ? 34 : 40);
        if (!down) room.Carve(31, 56, 36, 59).Carve(31, 77, 36, 80);
        // The lookout, under a roof of its own.
        room.Block(28, 94, 67, 97).Block(37, 92, 60, 93).Block(64, 98, 67, 113);
        room.Block(14, 107, 46, 109).Block(20, 110, 40, 111).Carve(31, 98, 36, 102);
        Pole(room, 54, 98, 106);
        Drop(room, "DCAN_B05", 47, 9);
        Exit(room, "DCAN_E02", 63, 98, 1, 0);
        foreach (int x in new[] { 39, 40, 41 }) Gear(room, "TetherSpool", x, 9);
        foreach (int x in new[] { 20, 21 }) Gear(room, "TetherSpool", x, 37);
        foreach (int x in down ? new[] { 26, 27 } : new[] { 44, 45 }) Gear(room, "TetherSpool", x, down ? Foot(room, x, 72) : 56);
        Gear(room, "ClingResin", down ? 22 : 33, down ? Foot(room, 22, 88) : 77);
        Gear(room, "TetherSpool", 24, down ? Foot(room, 24, 88) : 77);
        Gear(room, "SailSeed", 42, 98);
        room.Fruit((42, 40), (20, 58), (48, 78), (42, 104), (22, 104));
        room.Soften(2);
        return room;
    }

    /// <summary>Aerie: the first and biggest of the nests, on top of everything. It has been collecting.</summary>
    private static Layout E02()
    {
        Layout room = Air("dcan_e02", 2, 1);
        room.Block(58, 0, 80, 7).Block(63, 0, 77, 9);
        room.Block(0, 3, 6, 12).Block(0, 13, 3, 28).Block(4, 21, 8, 28);
        int Bowl(int x) => 10 + (int)Math.Round((x - 67) * (x - 67) / 2100.0 * 13);
        for (int x = 22; x <= 112; x++) room.Block(x, Math.Max(0, Bowl(x) - 4), x, Bowl(x));
        // The cable comes in under it, and the way up is through a hole in the bottom.
        Strand(room, 7, 12, 46, 11, 1, 3);
        room.Carve(33, 12, 39, 14).Carve(37, 15, 39, 20);
        Pole(room, 38, 12, 22);
        // Spines round the rim, all pointing outward.
        Stay(room, 25, 22, 14, 36, 2);
        Stay(room, 33, 18, 27, 34, 2);
        Stay(room, 109, 22, 120, 37, 2);
        room.Block(14, 19, 23, 20).Block(111, 18, 122, 19).Block(106, 15, 116, 16);
        // A dish it dragged up here, for a roof.
        for (int i = 0; i <= 28; i++) room.Block(101 - i, 16 + i * i / 45, 101 - i, 18 + i * i / 45);
        Rope(room, 45, 16, 26);
        Drop(room, "DCAN_D02", 75, Foot(room, 75, 12));
        Exit(room, "DCAN_E01", 4, 13, -1, 0);
        Den(room, 63, 11, 0, -1);
        Gear(room, "SailSeed", 82, 16);
        Gear(room, "SailSeed", 84, 16);
        Gear(room, "ClingResin", 78, 14);
        Gear(room, "TetherSpool", 58, 13);
        Gear(room, "TetherSpool", 56, 13);
        foreach (int x in new[] { 50, 53, 88 }) Spear(room, x, 18);
        room.Fruit((76, 16), (86, 18), (7, 17));
        room.Soften(2);
        return room;
    }
}
