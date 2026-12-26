using System.Linq;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;
using static Downstream.RoomBuilder.WestWall;

namespace Downstream.RoomBuilder;

/// <summary>
/// The Twin Spires: the signal towers on top of the two iterators, one region in two halves that don't meet. 9 rooms and 21 screens each.
/// The walls have rock on one side and sky on the other. A spire is a thin mast with sky on both, so the way up goes round it and through it.
///   West, on Still Water, which has stopped answering: W01 causeway, W02 stays (ropes), or inside by W03 relays. W04 the bells.
///     W05 counterweights (ropes), or inside by W06 winding drums. W07 quarters, and T01 the lamp.
///   East, on Lantern, which still sends: E01 fins, E02 condensers (sails), or inside by E03 fuses. E04 the great dish.
///     E05 chimney (sails), or inside by E06 lens hall. E07 listening hall, and T02 the lamp.
/// As on the walls, the outside is the main way and needs gear, the inside doesn't and is harder, and nothing open has a floor.
/// Each half has one shelter, off its landmark. No rain gets this high.
/// In the Heir's time the Forebear's family lives at the top, so the quarters are lit and warm, and what hunts here keeps to the lower half.
/// </summary>
internal static class TwinSpires
{
    private const string Clouds = "AboveCloudsView-1-20-20, ", WeakGravity = "ZeroG-0.6-20-20, ZeroGSpecks-0.15-20-20, ";

    public static RegionPlan Region(Layout westGate, Layout eastGate)
    {
        Look[] West(string more, bool open = true) => new Look[]
        {
            new("", 29, $"Fog-0.1-20-20, {more}"),
            new("-downstreamheirwest", 13, $"Fog-0.2-20-20, Desaturation-0.2-20-20, {more}", Rain: LightRain, Cold: open ? Creeping : 0),
            new("-downstreamheireast", 14, $"Fog-0.15-20-20, {more}", Cold: open ? Deep : 0),
        };
        Look[] East(string more) => new Look[]
        {
            new("", 29, $"Fog-0.1-20-20, {more}", null, (5, 3)),
            new("-downstreamheirwest", 13, $"Fog-0.2-20-20, Desaturation-0.15-20-20, {more}", null, (5, 3), Rain: LightRain),
            new("-downstreamheireast", 14, $"Fog-0.2-20-20, {more}", null, (5, 3)),
        };
        Look[] dark = West("", false).Select(look => look with { Along = 10, Blend = 0.5f }).ToArray();

        var region = new RegionPlan
        {
            Code = "DSPR",
            Title = "Twin Spires",
            Style = Scenery.WestSpire,
            CloudsFrom = 10500,
            CloudsTo = 23500,
            Looks = West(Clouds),
            Districts =
            {
                (Scenery.WestSpireHalls, dark, new[] { "dspr_w03", "dspr_w06" }),
                (Scenery.WestSpireHalls, West("", false), new[] { "dspr_w07", "dspr_s01" }),
                (Scenery.EastSpire, East(Clouds), new[] { "dspr_e01", "dspr_e02", "dspr_e04", "dspr_e05", "dspr_t02" }),
                (Scenery.EastSpireHalls, East(""), new[] { "dspr_e03", "dspr_e07", "dspr_s02" }),
                (Scenery.EastSpireHalls, East(WeakGravity), new[] { "dspr_e06" }),
            },
            Rooms =
            {
                (westGate, 96, 1236), (W01(), 0, 1240), (W02(), -10, 1330), (W03(), 100, 1310), (W04(), 20, 1440), (Shelter("dspr_s01", "DSPR_W04"), 130, 1455),
                (W05(), 10, 1550), (W06(), 100, 1535), (W07(), 30, 1640), (T01(), 20, 1700),
                (eastGate, 360, 1236), (E01(), 460, 1240), (E02(), 475, 1330), (E03(), 570, 1310), (E04(), 480, 1440), (Shelter("dspr_s02", "DSPR_E04"), 600, 1455),
                (E05(), 470, 1550), (E06(), 590, 1535), (E07(), 500, 1640), (T02(), 490, 1700),
            },
        };
        // Everything on the west one hung, and for the Heir most of it has let go. The east one has stood in the wind.
        foreach ((string room, Layout instead) in new[] { ("DSPR_W01", W01(true)), ("DSPR_W02", W02(true)), ("DSPR_W04", W04(true)), ("DSPR_W05", W05(true)), ("DSPR_W07", W07(true)),
            ("DSPR_E01", E01(true)), ("DSPR_E02", E02(true)), ("DSPR_E04", E04(true)), ("DSPR_E05", E05(true)), ("DSPR_E06", E06(true)), ("DSPR_E07", E07(true)) })
            region.Changed.Add(($"{HeirWest},{HeirEast}", room, instead));
        foreach (Layout room in region.Rooms.Select(r => r.Room).Concat(region.Changed.Select(c => c.Instead)))
            if (!room.Gate && !room.Shelter) { room.AboveRain = true; room.Tidy(); }

        void Live(string timelines, params (string Room, string Spawns)[] creatures)
        {
            foreach ((string room, string spawns) in creatures) region.Creatures.Add((timelines, room, spawns));
        }
        // Bright and empty for the Forebear, apart from the first of the rot in the west, which nobody has admitted to.
        Live(Forebear, ("DSPR_W01", "{0}-White"), ("DSPR_W03", "{0}-Bro"), ("DSPR_W06", "{0}-DropBug-2"),
            ("DSPR_E01", "{0}-Cyan"), ("DSPR_E04", "{0}-Cyan-2"), ("DSPR_E07", "{0}-Mouse-2"), ("OFFSCREEN", "0-Vulture-1, 0-KingVulture-1"));
        Live(HeirWest, ("DSPR_W01", "{0}-White-2"), ("DSPR_W03", "{0}-Bro-2"), ("DSPR_W06", "{0}-DropBug"),
            ("DSPR_E01", "{0}-Blue"), ("DSPR_E04", "{0}-Cyan"), ("DSPR_E07", "{0}-Mouse"), ("OFFSCREEN", "0-Vulture-1"));
        Live(HeirEast, ("DSPR_W01", "{0}-White-2"), ("DSPR_W03", "{0}-Bro-2"), ("DSPR_W06", "{0}-DropBug-2"),
            ("DSPR_E01", "{0}-Cyan-2"), ("DSPR_E04", "{0}-Cyan-2"), ("DSPR_E07", "{0}-Mouse-3"), ("OFFSCREEN", "0-Vulture-1"));
        return region;
    }

    /// <summary>Open sky from edge to edge, with nothing under it.</summary>
    private static Layout Air(string name, int across, int up)
    {
        Layout room = Screens(name, across, up);
        room.OpenBorder = true;
        Open(room, 0, 0, room.Width - 1, room.Height - 1);
        return room;
    }

    /// <summary>A step out from the mast, tapered underneath so it looks held up by it. Give the end next to the mast first.</summary>
    private static void Step(Layout room, int mast, int tip, int top, int deep = 3)
    {
        int side = tip > mast ? 1 : -1, length = System.Math.Abs(tip - mast);
        for (int i = 0; i <= length; i++) room.Block(mast + side * i, top - 1 - deep * (length - i) / (length + 1), mast + side * i, top);
    }

    private static void Hoist(Layout room, int x, int y) => room.Place("DangleFruit", x, y, "0~0~2~3");

    // --- West: everything here hangs, and some of it has let go ---

    /// <summary>Causeway: from the gate across to the foot of the mast, on what is left of a hung bridge.</summary>
    private static Layout W01(bool down = false)
    {
        Layout room = Air(down ? "dspr_w01down" : "dspr_w01", 2, 1);
        room.Block(106, 0, 135, 37);
        room.Carve(106, 11, 131, 17);
        if (!down)
        {
            // Four lengths of deck. Two have lost a stay and sag.
            room.Block(92, 9, 105, 10).Block(95, 8, 105, 8);
            room.Block(74, 8, 86, 9);
            room.Block(60, 6, 69, 7).Block(65, 8, 69, 8);
            foreach (int x in new[] { 97, 80 }) Pole(room, x, 9, 37);
            Pole(room, 63, 8, 24);
        }
        else
        {
            // The yard has come down out of the stays and gone through the middle of it. That is the bridge now, with one stay left to swing across to it.
            room.Block(94, 9, 105, 10).Block(97, 8, 105, 8);
            Slab(room, 55, 9, 84, 5, 3);
            Open(room, 69, 0, 72, 12);
            Pole(room, 99, 11, 37);
            Pole(room, 89, 7, 37);
        }
        // The mast, with a way in at the foot.
        room.Block(24, 0, 46, 37).Block(20, 0, 23, 6).Block(47, 0, 54, 7).Block(47, 8, 51, 8);
        room.Carve(28, 9, 46, 15);
        // A collar round it, which is the way up the outside.
        room.Block(47, 29, 58, 37);
        room.Block(14, 26, 23, 31);
        Chute(room, "DSPR_W02", 52, 29, 9);
        Chute(room, "DSPR_W03", 32, 16, 9);
        Exit(room, GateName(WestSpireGate), 131, 11, 1, 0);
        Den(room, 44, 9, 0, -1);
        Gear(room, "TetherSpool", 38, 9);
        Gear(room, "TetherSpool", 39, 9);
        Spear(room, 102, 11);
        room.Fruit((112, 14), (42, 12), (56, 20));
        if (down) room.SmoothSteps();
        room.Soften(3);
        return room;
    }

    /// <summary>
    /// Stays: the mast leans here, and has snapped. The top half hangs beside the stump on what is left of the cables that held it up.
    /// </summary>
    private static Layout W02(bool down = false)
    {
        Layout room = Air(down ? "dspr_w02down" : "dspr_w02", 1, 3);
        // The stump, leaning right, with a splintered top.
        for (int y = 0; y <= 47; y++) room.Block(y < 22 ? 27 : 22 + y / 4, y, 31 + y / 4, y);
        for (int y = 48; y <= 53; y++) room.Block(34 + (y - 47) * 3 / 2, y, 43, y);
        room.Block(31, 0, 50, 7).Block(49, 8, 50, 8);
        // A lookout's cabin on the low side, with a way through to it.
        room.Block(11, 21, 27, 22).Block(14, 19, 27, 20).Block(9, 31, 29, 32).Block(11, 28, 12, 30);
        room.Carve(24, 23, 38, 28);
        Step(room, 36, 45, 22);
        if (down)
        {
            Fallen();
            return room;
        }
        // The half that hangs, leaning the other way, and torn off underneath.
        for (int y = 64; y <= 113; y++) room.Block(26 - (y - 64) / 5, y, 34 - (y - 64) / 5, y);
        room.Block(26, 61, 29, 63).Block(27, 58, 28, 60);
        // The yard it was rigged from has come down at an angle, and is still caught in it.
        for (int x = 6; x <= 48; x++) room.Block(x, 79 + (x - 6) / 6, x, 81 + (x - 6) / 6);
        room.Block(12, 103, 50, 113).Block(33, 100, 37, 102);
        Pole(room, 54, 11, 40);
        Pole(room, 49, 40, 59);
        Pole(room, 9, 33, 66);
        Pole(room, 5, 60, 84);
        // A way through behind the yard.
        Open(room, 20, 84, 32, 88);
        Pole(room, 53, 60, 90);
        Pole(room, 8, 84, 98);
        Rail(room, 4, 22, 58);
        Rail(room, 35, 52, 70);
        Chute(room, "DSPR_W04", 42, 103, 88);
        Drop(room, "DSPR_W01", 43, 8);
        Gear(room, "TetherSpool", 38, 8);
        Gear(room, "TetherSpool", 39, 8);
        Gear(room, "TetherSpool", 18, 23);
        Gear(room, "TetherSpool", 20, 23);
        Gear(room, "ClingResin", 40, 54);
        Gear(room, "TetherSpool", 41, 54);
        Gear(room, "SailSeed", 46, 90);
        Spear(room, 32, 23);
        room.Fruit((22, 29), (40, 66), (16, 76));
        room.Soften(2);
        return room;

        // For the Heir the last cables have gone. The top half has dropped on the stump and lies across the gap, and its point went through the cabin's roof.
        void Fallen()
        {
            Slab(room, 24, 45, 61, 82, 8);
            // It is thicker in the middle, and nothing about either end is straight.
            Slab(room, 39, 58, 50, 69, 11);
            room.Block(24, 40, 27, 44).Block(52, 63, 57, 67).Block(55, 60, 57, 62).Block(62, 76, 63, 79).Block(34, 47, 41, 52);
            Open(room, 59, 78, 61, 82);
            Open(room, 57, 80, 58, 82);
            Open(room, 17, 31, 20, 32);
            room.Block(12, 103, 50, 113).Block(33, 100, 37, 102);
            // One end of the yard, still on its cable.
            room.Block(20, 57, 23, 75).Block(21, 55, 22, 56);
            Pole(room, 21, 76, 102);
            Pole(room, 14, 72, 102);
            Pole(room, 54, 11, 40);
            Pole(room, 49, 38, 58);
            // Whatever is down there breathes, on both sides.
            room.PlaceUpdraft(2, 24, 7, 101);
            room.PlaceUpdraft(58, 0, 63, 100);
            Chute(room, "DSPR_W04", 42, 103, 74);
            Drop(room, "DSPR_W01", 43, 8);
            Gear(room, "TetherSpool", 38, 8);
            Gear(room, "TetherSpool", 39, 8);
            Gear(room, "TetherSpool", 14, 23);
            Gear(room, "TetherSpool", 23, 23);
            Gear(room, "ClingResin", 34, 54);
            Gear(room, "TetherSpool", 37, 57);
            Gear(room, "SailSeed", 52, 72);
            Spear(room, 32, 23);
            room.Fruit((24, 29), (22, 50), (47, 54));
            room.SmoothSteps();
            room.Soften(2);
        }
    }

    /// <summary>A rack of switches: a post with shelves on both sides.</summary>
    private static void Rack(Layout room, int x, int bottom, int top, int half)
    {
        room.Block(x, bottom, x + 1, top);
        for (int y = bottom; y <= top; y += 6) room.Block(x - half, y, x + 1 + half, y);
    }

    /// <summary>Relays: racks of dead switches in rows. One has gone over against its neighbour. The first of the rot has found its way up here.</summary>
    private static Layout W03()
    {
        Layout room = Screens("dspr_w03", 1, 2);
        room.Carve(16, 8, 51, 66);
        Rack(room, 23, 13, 25, 3);
        Rack(room, 43, 13, 25, 3);
        room.Block(16, 31, 33, 33).Block(35, 31, 51, 33);
        Rack(room, 45, 39, 57, 3);
        // The one that fell, shelves and all.
        for (int i = 0; i <= 18; i++) room.Block(21 + i, 37 + i, 21 + i, 39 + i);
        for (int i = 3; i <= 15; i += 6) for (int k = 1; k <= 3; k++) room.Block(21 + i - k, 39 + i + k, 22 + i - k, 39 + i + k);
        Pole(room, 18, 8, 28);
        Pole(room, 49, 8, 28);
        Pole(room, 34, 14, 42);
        Pole(room, 41, 34, 62);
        Pole(room, 18, 34, 60);
        Drop(room, "DSPR_W01", 34, 8);
        Chute(room, "DSPR_W04", 32, 67, 52);
        Den(room, 51, 8, 1, 0);
        Gear(room, "ClingResin", 20, 34);
        Spear(room, 47, 34);
        room.Fruit((28, 29), (24, 62), (47, 62));
        room.Soften(3);
        return room;
    }

    /// <summary>A bell: a dome with a flared skirt, hollow, with its crown knocked out for the rope.</summary>
    private static void Bell(Layout room, int x, int crown, int tall, int half)
    {
        for (int down = 0; down <= tall; down++)
        {
            double at = down / (double)tall;
            // Round at the shoulder, straight down the sides, then out at the lip.
            int wide = (int)System.Math.Round(half * (at < 0.35 ? 0.35 + 0.4 * System.Math.Sqrt(at / 0.35) : 0.75 + 0.25 * System.Math.Pow((at - 0.35) / 0.65, 3)));
            int y = crown - down;
            room.Block(x - wide, y, x + wide, y);
            if (down >= 3) Open(room, x - wide + 3, y, x + wide - 3, y);
        }
        Open(room, x - 1, crown - 3, x + 1, crown);
    }

    /// <summary>
    /// The bells: what this tower called with before it had lamps. The way up is inside the biggest, by the rope its clapper hung from.
    /// </summary>
    private static Layout W04(bool down = false)
    {
        Layout room = Air(down ? "dspr_w04down" : "dspr_w04", 2, 2);
        // The mast, and the yard across it that they hang from.
        room.Block(60, 0, 75, 75);
        room.Block(down ? 32 : 12, 53, 121, 55).Block(50, 50, 59, 52).Block(76, 50, 85, 52);
        if (!down) Bell(room, 32, 49, 26, 17);
        Bell(room, 98, 49, 17, 11);
        // The ropes come up through the yard.
        int rope = down ? 36 : 32;
        Open(room, rope - 1, 53, rope + 1, 55);
        Open(room, 97, 53, 99, 55);
        // What holds them to it.
        foreach (int x in down ? new[] { 32, 39, 94, 101 } : new[] { 28, 35, 94, 101 }) room.Block(x, 50, x + 1, 52);
        Pole(room, rope, down ? 31 : 13, 62);
        Pole(room, 98, 28, 62);
        Rail(room, rope - 6, rope + 6, 62);
        // Lower masts, a long way off, whose bells have gone.
        if (!down) EastWall.Remains(room, 8, 16, 14);
        EastWall.Remains(room, 88, 99, 25);
        EastWall.Remains(room, 106, 112, 15);
        EastWall.Remains(room, 120, 131, 30);
        // The way in, and the walk out to the first rope.
        room.Block(44, 0, 59, 9);
        room.Carve(60, 10, 75, 16);
        // It goes right through, to a stage under the other rope.
        room.Block(76, 8, 91, 9).Block(76, 6, 83, 7);
        Pole(room, 88, 10, 29);
        Rail(room, 84, 98, 28);
        if (!down)
        {
            room.Block(44, 10, 45, 10);
            Pole(room, 47, 10, 19);
            Rail(room, 31, 59, 18);
        }
        else
        {
            // The big one has come down, and the end of the yard with it. It lies on its side against the way in, so the way up is still through it:
            // in at its mouth, out by the crack it got when it landed, and on to what is left of its rope.
            for (int x = 14; x <= 40; x++)
            {
                double at = (x - 14) / 26.0;
                int wide = (int)System.Math.Round(17 * (at < 0.35 ? 0.35 + 0.4 * System.Math.Sqrt(at / 0.35) : 0.75 + 0.25 * System.Math.Pow((at - 0.35) / 0.65, 3))), middle = 12 + (x - 14) / 9;
                room.Block(x, System.Math.Max(0, middle - wide), x, middle + wide);
                if (x >= 17) Open(room, x, System.Math.Max(6, middle - wide + 3), x, middle + wide - 3);
                if (x >= 17) Panel(room, x, System.Math.Max(6, middle - wide + 3), x, middle + wide - 3);
            }
            room.Block(18, 0, 43, 5).Block(41, 6, 43, 7);
            Open(room, 27, 20, 29, 34);
            Pole(room, 28, 8, 29);
        }
        // Through the mast at the top.
        room.Carve(60, 56, 75, 62);
        room.Block(82, 66, 96, 75);
        // At the end of the yard, a cabin.
        room.Block(116, 46, 135, 70).Carve(116, 56, 131, 61);
        Drop(room, "DSPR_W02", 53, 10);
        Drop(room, "DSPR_W03", 62, 10);
        Chute(room, "DSPR_W05", 88, 66, 56);
        Chute(room, "DSPR_W06", 68, 63, 56);
        Exit(room, "DSPR_S01", 131, 56, 1, 0);
        Gear(room, "TetherSpool", 78, 56);
        Gear(room, "TetherSpool", 79, 56);
        Gear(room, "ClingResin", 110, 56);
        Gear(room, "SailSeed", 122, 56);
        Spear(room, 56, 56);
        room.Fruit((down ? 48 : 22, 48), (42, 48), (91, 44), (66, 13), (124, 58));
        Gear(room, "DriftCell", 124, 56);
        if (down) room.SmoothSteps();
        room.Soften(2);
        return room;
    }

    /// <summary>A weight on a cable, and as much of the cable as is left.</summary>
    private static void Weight(Layout room, int left, int bottom, int right, int top, int cable)
    {
        room.Block(left, bottom, right, top).Block(left + 2, bottom - 2, right - 2, bottom - 1).Block(left + 3, top + 1, right - 3, top + 2);
        Pole(room, (left + right) / 2, top + 3, cable);
    }

    /// <summary>Counterweights: they hang either side of the mast, each on what is left of its cable, so every one leads to the next.</summary>
    private static Layout W05(bool down = false)
    {
        Layout room = Air(down ? "dspr_w05down" : "dspr_w05", 1, 3);
        room.Block(31, 0, 36, 113);
        room.Block(37, 0, 50, 7).Block(49, 8, 50, 8);
        foreach (int y in new[] { 28, 55, 78 }) room.Carve(31, y, 36, y + 4);
        Step(room, 37, 45, 27);
        Step(room, 30, 24, 27, 2);
        if (!down)
        {
            Weight(room, 11, 23, 22, 31, 56);
            Weight(room, 42, 43, 56, 53, 78);
            Weight(room, 15, 68, 25, 80, 96);
        }
        else
        {
            // One has gone altogether. One has run its cable out and stopped a floor lower, and pulled a length of ladder out of the mast.
            Weight(room, 42, 34, 56, 44, 78);
            Pole(room, 39, 32, 56);
            // The last has come down on a step and is wedged there against the mast.
            Slab(room, 16, 64, 30, 68, 11);
            room.Block(18, 65, 23, 68).Block(20, 52, 21, 53);
            Pole(room, 26, 88, 99);
            Pole(room, 23, 40, 51);
        }
        Step(room, 30, 22, 54);
        Step(room, 37, 44, 77, 2);
        room.Block(24, 100, 46, 113).Block(28, 97, 30, 99);
        // The one that fell took its cable with it and is caught in the mast's side.
        for (int i = 0; i < 6; i++) room.Block(37 + i, 88 + i / 2, 37 + i, 93 + i / 2);
        // For anyone who would sooner ride than climb.
        room.PlaceUpdraft(59, 0, 64, 62);
        room.PlaceUpdraft(3, 30, 8, 100);
        room.PlaceUpdraft(58, 58, 63, 100);
        Chute(room, "DSPR_W07", 44, 100, 89);
        Drop(room, "DSPR_W04", 43, 8);
        Gear(room, "TetherSpool", 39, 8);
        Gear(room, "TetherSpool", 40, 8);
        Gear(room, "TetherSpool", 33, 28);
        Gear(room, "TetherSpool", down ? 28 : 34, down ? 69 : 55);
        Gear(room, "TetherSpool", down ? 53 : 55, down ? 45 : 54);
        Gear(room, "ClingResin", 33, 78);
        Gear(room, "SailSeed", 47, 98);
        if (down) room.Fruit((33, 32), (33, 82), (50, 28), (28, 92));
        else room.Fruit((33, 32), (33, 82), (52, 40), (18, 60));
        room.Soften(2);
        return room;
    }

    /// <summary>Winding drums: three of them, one over the other, and the narrow ways left round them.</summary>
    private static Layout W06()
    {
        Layout room = Screens("dspr_w06", 1, 2);
        room.Carve(16, 8, 51, 66);
        Disc(room, room.Solid, 27, 25, 7);
        Disc(room, room.Solid, 41, 36, 8);
        Disc(room, room.Solid, 26, 53, 6);
        room.Block(16, 38, 24, 40).Block(46, 30, 51, 32).Block(46, 52, 51, 54);
        foreach ((int x, int y) in new[] { (27, 25), (41, 36), (26, 53) }) Rail(room, x - 1, x + 1, y);
        Pole(room, 18, 8, 28);
        Pole(room, 38, 8, 24);
        Pole(room, 30, 33, 46);
        Pole(room, 50, 33, 45);
        Pole(room, 36, 47, 62);
        Drop(room, "DSPR_W04", 44, 8);
        Chute(room, "DSPR_W07", 36, 67, 47);
        Den(room, 51, 8, 1, 0);
        Gear(room, "TetherSpool", 20, 41);
        Spear(room, 49, 55);
        room.Fruit((40, 26), (20, 48));
        room.Soften(3);
        return room;
    }

    /// <summary>Quarters: bunks in the wall, over a long floor. Empty and cold for the Forebear. His family's home by the Heir's time.</summary>
    private static Layout W07(bool down = false)
    {
        Layout room = Screens(down ? "dspr_w07down" : "dspr_w07", 2, 1);
        room.Carve(8, 8, 127, 15);
        // Bunks, two rows of them, some knocked together into bigger ones.
        foreach ((int left, int right) in new[] { (12, 20), (26, 40), (76, 84), (90, 112) }) room.Carve(left, 18, right, 23);
        foreach (int x in new[] { 16, 33, 80, 94, 108 }) { room.Carve(x - 1, 16, x + 1, 17); Pole(room, x, 8, 21); }
        if (down)
        {
            // There are a lot of them by now. They have knocked the bunks through and dug out another row over them, and strung lines to dry things on.
            room.Carve(12, 18, 40, 23).Carve(76, 18, 112, 23).Carve(14, 27, 34, 31).Carve(90, 27, 110, 31);
            foreach (int x in new[] { 30, 101 }) { room.Carve(x - 1, 24, x + 1, 26); Pole(room, x, 18, 29); }
            room.Block(23, 18, 24, 19).Block(86, 18, 87, 20).Block(20, 27, 21, 28);
            Rail(room, 34, 39, 21);
            Rail(room, 88, 98, 21);
            Rail(room, 102, 108, 29);
            room.Hearth(17, 27, 0);
        }
        room.Block(46, 13, 50, 15).Block(66, 14, 69, 15).Block(118, 13, 121, 15);
        room.Block(60, 8, 64, 9).Block(98, 8, 102, 9);
        Drop(room, "DSPR_W05", 24, 8);
        Drop(room, "DSPR_W06", 88, 8);
        Chute(room, "DSPR_T01", 56, 16, 8);
        room.Hearth(38, 8, 0);
        room.Hearth(104, 18, 0);
        Gear(room, "TetherSpool", 14, 18);
        Gear(room, "ClingResin", 82, 18);
        Spear(room, 122, 8);
        room.Fruit((down ? 26 : 30, down ? 29 : 21), (down ? 96 : 98, down ? 29 : 21), (111, 12), (72, 12));
        room.Soften(2);
        return room;
    }

    /// <summary>The west lamp, out on its deck with nothing round it. The Heir wakes on the porch at the left, under the painting.</summary>
    private static Layout T01()
    {
        Layout room = Air("dspr_t01", 2, 1);
        room.Block(30, 8, 106, 9).Block(36, 6, 100, 7).Block(58, 0, 77, 5).Block(48, 4, 88, 5);
        // The game drops new players in at (15, 25).
        room.Keep(15, 25);
        room.Block(5, 21, 29, 22).Block(9, 19, 27, 20).Block(14, 17, 25, 18);
        room.Carve(7, 23, 27, 30).Block(5, 23, 6, 32).Block(5, 31, 29, 32);
        Pole(room, 31, 10, 25);
        // The lamp, under a hood on posts. It is well inside the first screen, so that it is never cut in half, and he can see it from his bed.
        room.Block(45, 10, 56, 11).Block(48, 12, 53, 12);
        room.Block(37, 28, 64, 29).Block(41, 30, 60, 31).Block(47, 32, 54, 34);
        foreach (int x in new[] { 39, 62 }) Pole(room, x, 10, 27);
        // The dish that should be listening has dropped on its mount.
        for (int i = 0; i <= 12; i++) room.Block(93 + i, 13 + i * i / 9, 93 + i, 15 + i * i / 9);
        foreach (int x in new[] { 94, 96 }) Pole(room, x, 10, 12);
        Drop(room, "DSPR_W07", 76, 10);
        room.Place("DownstreamBeacon", 51, 13);
        room.Place("DownstreamKeyPainting", 17, 28);
        room.Hearth(24, 23, 0);
        Gear(room, "SailSeed", 95, 16);
        Gear(room, "TetherSpool", 68, 10);
        room.Fruit((43, 24), (58, 24), (10, 28));
        room.Soften(2);
        return room;
    }

    // --- East: warm, level, and still at work ---

    /// <summary>Fins: rows of them, shedding heat, with nothing between. The way across is over their tops.</summary>
    private static Layout E01(bool down = false)
    {
        Layout room = Air(down ? "dspr_e01down" : "dspr_e01", 2, 1);
        room.Block(0, 0, 30, 37);
        room.Carve(4, 11, 30, 17);
        room.Block(31, 9, 46, 10).Block(31, 7, 40, 8);
        foreach ((int x, int top) in down ? new[] { (51, 11), (58, 13), (72, 9) } : new[] { (51, 11), (58, 13), (65, 12), (72, 9), (79, 11), (86, 13) }) room.Block(x, 0, x + 2, top).Block(x - 1, top - 2, x + 3, top - 1);
        if (down)
        {
            // They went over like dominoes, each against the next, and the last has lost its head.
            foreach ((int x, int top) in new[] { (65, 11), (79, 9) })
            {
                for (int y = 0; y <= top; y++) room.Block(x + 2 - (top - y) * 3 / 5, y, x + 4 - (top - y) * 3 / 5, y);
                room.Block(x + 1, top - 2, x + 5, top - 1);
            }
            room.Block(86, 0, 88, 10);
        }
        room.Block(93, 0, 116, 37);
        room.Carve(93, 12, 112, 18);
        room.Block(82, 29, 92, 37);
        room.Block(117, 5, 124, 9);
        if (!down) room.Block(117, 20, 122, 24);
        Chute(room, "DSPR_E02", 88, 29, 14);
        Chute(room, "DSPR_E03", 106, 19, 12);
        Exit(room, GateName(EastSpireGate), 4, 11, -1, 0);
        Den(room, 110, 12, 0, -1);
        // The air off them goes straight up.
        room.PlaceUpdraft(61, 0, 64, 34);
        room.PlaceUpdraft(75, 0, 78, 34);
        Gear(room, "SailSeed", 100, 12);
        Gear(room, "SailSeed", 101, 12);
        Spear(room, 34, 11);
        room.Fruit((24, 14), (98, 15));
        room.Soften(2);
        return room;
    }

    /// <summary>A round plate threaded on the mast, seen side on, with a drooping rim.</summary>
    private static void Plate(Layout room, int middle, int half, int top)
    {
        room.Block(middle - half, top - 1, middle + half, top);
        room.Block(middle - half, top - 3, middle - half + 1, top - 2).Block(middle + half - 1, top - 3, middle + half, top - 2);
        room.Block(middle - half / 2, top - 3, middle + half / 2, top - 2);
    }

    /// <summary>Condensers: plates threaded on the mast. The warm air goes up past their rims, so each has to be flown out round.</summary>
    private static Layout E02(bool down = false)
    {
        Layout room = Air(down ? "dspr_e02down" : "dspr_e02", 1, 3);
        room.Block(30, 0, 37, 113);
        room.Block(38, 0, 49, 7).Block(48, 8, 49, 8);
        foreach ((int half, int top) in down ? new[] { (13, 26), (19, 46), (11, 64) } : new[] { (13, 26), (19, 46), (11, 64), (17, 84) }) Plate(room, 33, half, top);
        foreach (int y in new[] { 27, 47, 65, 85 }) room.Carve(30, y, 37, y + 4);
        // Each has a gap in it, first on one side and then on the other, where a rope can go up.
        Open(room, 42, 22, 46, 26);
        Open(room, 23, 40, 25, 46);
        if (!down)
        {
            Open(room, 41, 60, 44, 64);
            Open(room, 24, 80, 26, 84);
        }
        if (down)
        {
            // The top one slid down the mast and stopped on the next. The bottom one has lost an end.
            Slab(room, 15, 75, 51, 63, 3);
            Open(room, 41, 23, 46, 26);
            Open(room, 21, 60, 23, 77);
        }
        // Struts behind the gaps, so the far ends don't float. Ropes go past in front of them.
        Panel(room, 20, 45, 28, 45);
        if (down) Panel(room, 19, 72, 25, 72);
        else Panel(room, 21, 83, 29, 83);
        room.Block(18, 101, 49, 113).Block(26, 98, 29, 100).Block(38, 98, 41, 100);
        Chute(room, "DSPR_E04", 22, 101, down ? 57 : 85);
        Drop(room, "DSPR_E01", 42, 8);
        room.PlaceUpdraft(54, 0, 59, 40);
        room.PlaceUpdraft(4, 22, 9, 62);
        room.PlaceUpdraft(54, 42, 59, 80);
        room.PlaceUpdraft(4, 58, 9, 100);
        Gear(room, "SailSeed", 40, 8);
        Gear(room, "SailSeed", 45, 8);
        Gear(room, "SailSeed", 33, 27);
        Gear(room, "SailSeed", 34, 47);
        Gear(room, "SailSeed", down ? 26 : 33, down ? 72 : 65);
        Gear(room, "TetherSpool", 34, 85);
        Gear(room, "TetherSpool", 32, 47);
        Spear(room, down ? 42 : 35, down ? 67 : 65);
        room.Fruit((33, 30), (down ? 27 : 33, down ? 66 : 68), (41, 40), (down ? 19 : 25, down ? 68 : 78));
        room.Soften(2);
        return room;
    }

    /// <summary>Fuses: up one side, across through the core between two live ones, and up the other.</summary>
    private static Layout E03()
    {
        Layout room = Screens("dspr_e03", 1, 2);
        room.Carve(16, 8, 51, 66);
        room.Block(29, 14, 38, 60).Carve(29, 31, 38, 36);
        room.Coil(13, 18, 15, 27);
        room.Coil(52, 41, 54, 54);
        room.Coil(32, 28, 35, 30);
        room.Coil(41, 5, 44, 7);
        room.Hub(6, 36, 37, 38, 39, 40);
        room.Hub(6, 45, 46, 47, 48, 49);
        room.Block(16, 38, 28, 39).Block(39, 30, 51, 31);
        room.Coil(44, 29, 47, 31);
        room.Hub(30, 39, 40, 41, 42, 43);
        room.Hub(30, 48, 49, 50, 51, 52);
        foreach (int y in new[] { 20, 50 }) room.Block(26, y, 28, y + 1).Block(39, y + 6, 41, y + 7);
        Pole(room, 22, 8, 36);
        Pole(room, 49, 33, 40);
        Pole(room, 24, 40, 64);
        Pole(room, 44, 34, 62);
        Drop(room, "DSPR_E01", 25, 8);
        Chute(room, "DSPR_E04", 34, 67, 61);
        Gear(room, "SailSeed", 24, 42);
        Spear(room, 18, 42);
        room.Fruit((34, 34), (20, 46));
        room.Soften(2);
        return room;
    }

    /// <summary>
    /// The great dish: two screens across, still facing up and still listening. The way up is through a hole in the bottom of it, then by the mast of its horn.
    /// </summary>
    private static Layout E04(bool down = false)
    {
        Layout room = Air(down ? "dspr_e04down" : "dspr_e04", 2, 2);
        const int X = 64, Half = 42;
        // It has tipped over in the wind, until its rim caught under the cabin.
        if (down) TippedDish(room, X, 22, Half, 15, along => System.Math.Abs(along) <= 18 ? -2 : along * along / 44 - 1, along => along * along / 44 + 1 + System.Math.Abs(along) / 12);
        for (int x = X - Half; x <= X + Half && !down; x++)
        {
            int up = (int)System.Math.Round((x - X) * (x - X) / 44.0);
            // Filled in underneath, near the middle.
            room.Block(x, System.Math.Abs(x - X) <= 18 ? 20 : 21 + up, x, 23 + up + System.Math.Abs(x - X) / 12);
        }
        // The mast under it, with ribs out to the bowl.
        room.Block(56, 0, 72, 22).Block(48, 20, 80, 22);
        for (int i = 0; i < 8; i++) room.Block(55 - i, 12 + i, 55 - i, 14 + i).Block(73 + i, 12 + i, 73 + i, 14 + i);
        room.Block(40, 0, 55, 7).Block(40, 8, 41, 8);
        room.Carve(56, 8, 69, 13);
        // The horn, held at the focus.
        if (!down)
        {
            Disc(room, room.Solid, X, 46, 6);
            Disc(room, room.Solid, X, 46, 3, false);
            Disc(room, room.Backing, X, 46, 3);
            Open(room, X - 1, 40, X + 1, 52);
            room.Fill(room.Backing, X - 1, 42, X + 1, 50);
        }
        else
        {
            // Or was. It is in the bottom of the bowl now.
            room.Block(74, 23, 82, 27);
            Disc(room, room.Solid, 78, 32, 6);
            Disc(room, room.Solid, 78, 32, 3, false);
            Disc(room, room.Backing, 78, 32, 3);
            room.Carve(70, 30, 86, 33);
            Pole(room, 70, 23, 34);
        }
        Open(room, X - 1, 20, X + 1, 25);
        room.Carve(X - 1, 14, X + 1, 22);
        Pole(room, X, 8, 71);
        if (!down)
        {
            Rail(room, 34, 57, 46);
            Rail(room, 71, 94, 46);
        }
        // What the horn hangs from.
        room.Block(56, 66, 72, 75).Block(60, 63, 63, 65).Block(65, 63, 68, 65);
        room.Carve(X - 1, 63, X + 1, 71);
        Exit(room, "DSPR_E05", X, 71, 0, 1);
        // The cabin behind the rim.
        room.Block(110, 48, 135, 57).Block(118, 65, 135, 75).Block(132, 58, 135, 64);
        room.Carve(118, 58, 131, 64);
        Pole(room, 112, 58, 70);
        if (down) Pole(room, 109, 49, 64);
        Drop(room, "DSPR_E02", 46, 8);
        Drop(room, "DSPR_E03", 59, 8);
        Chute(room, "DSPR_E06", 122, 65, 58);
        Exit(room, "DSPR_S02", 131, 58, 1, 0);
        Den(room, 114, 58, 0, -1);
        // The other dishes, or their masts, a long way down.
        EastWall.Remains(room, 4, 15, 19);
        EastWall.Remains(room, 24, 30, 11);
        EastWall.Remains(room, 88, 95, 13);
        EastWall.Remains(room, 104, 117, 28);
        EastWall.Remains(room, 124, 131, 17);
        room.PlaceUpdraft(100, 0, 105, 24);
        room.PlaceUpdraft(X - 12, 28, X - 7, 62);
        Gear(room, "SailSeed", 52, 8);
        Gear(room, "SailSeed", 60, 24);
        Gear(room, "SailSeed", 126, 58);
        Gear(room, "TetherSpool", 68, 24);
        Spear(room, 72, 25);
        room.Fruit((66, 11), (126, 61), (58, 60), (70, 60));
        Gear(room, "DriftCell", 121, 58);
        room.Soften(2);
        return room;
    }

    /// <summary>Chimney: here the mast is hollow, and the way up is inside it on the hot air. There is nothing at the bottom.</summary>
    private static Layout E05(bool down = false)
    {
        Layout room = Air(down ? "dspr_e05down" : "dspr_e05", 1, 3);
        room.Block(22, 0, 24, 113).Block(43, 0, 45, 113);
        room.Fill(room.Backing, 25, 0, 42, 113);
        room.Block(46, 0, 58, 7).Block(57, 8, 58, 8);
        if (down)
        {
            // Lightning has opened one side of it, and a piece of that is jammed across the inside.
            for (int y = 54; y <= 82; y++) Open(room, 43 + (y is 54 or 82 ? 1 : 0), y, 45, y);
            Slab(room, 25, 62, 35, 57, 3);
        }
        // Vents in its sides, on alternate floors.
        foreach (int y in new[] { 8, 50, 86 }) room.Carve(43, y, 45, y + 5);
        foreach (int y in new[] { 30, 68 }) room.Carve(22, y, 24, y + 5);
        Step(room, 42, 35, 7, 2);
        Step(room, 25, 33, 29);
        Step(room, 42, 36, 49);
        Step(room, 25, 33, 67);
        // Something for a rope to bite on from the floor.
        room.Block(36, 46, 37, 48);
        Step(room, 42, 35, 85);
        // And somewhere to stand outside each.
        Step(room, 21, 12, 29);
        Step(room, 46, 54, 49);
        Step(room, 21, 14, 67);
        Step(room, 46, 56, 85);
        room.Block(16, 102, 52, 113).Block(16, 99, 21, 101).Block(46, 99, 52, 101);
        Chute(room, "DSPR_E07", 40, 102, 86);
        Drop(room, "DSPR_E04", 51, 8);
        room.PlaceUpdraft(32, 0, 35, 44);
        room.PlaceUpdraft(33, 34, 35, down ? 54 : 80);
        if (down) room.PlaceUpdraft(36, 51, 39, 79);
        room.PlaceUpdraft(28, 70, 33, 100);
        Gear(room, "SailSeed", 48, 8);
        Gear(room, "SailSeed", 49, 8);
        Gear(room, "SailSeed", 16, 30);
        Gear(room, "TetherSpool", 27, 30);
        Gear(room, "SailSeed", 50, 50);
        Gear(room, "SailSeed", 18, 68);
        Gear(room, "TetherSpool", 48, 86);
        Spear(room, 51, 50);
        room.Fruit((14, 60), (52, 80), (50, 42));
        room.Soften(2);
        return room;
    }

    /// <summary>Lens hall: three great rings with the glass long gone. The floor between them is live and there is hardly any weight, so the way is through them.</summary>
    private static Layout E06(bool down = false)
    {
        Layout room = Screens(down ? "dspr_e06down" : "dspr_e06", 2, 1);
        room.Carve(6, 8, 129, 31);
        foreach (int x in down ? new[] { 98 } : new[] { 34, 66, 98 })
        {
            Disc(room, room.Solid, x, 19, 10);
            Disc(room, room.Solid, x, 19, 7, false);
            room.Block(x - 2, 30, x + 2, 31);
            // Open on both sides, but not at the same height.
            int lift = x == 66 ? 5 : 0;
            room.Carve(x - 10, 16 + lift, x - 6, 20 + lift).Carve(x + 6, 21 - lift, x + 10, 25 - lift);
        }
        if (down)
        {
            // The first has dropped and rolled back against the end. The middle one broke in half, and the bottom half rocks on the floor.
            Disc(room, room.Solid, 31, 18, 10);
            Disc(room, room.Solid, 31, 18, 7, false);
            room.Carve(21, 13, 25, 18).Carve(37, 15, 41, 20).Block(33, 29, 35, 31).Block(65, 29, 67, 31);
            for (int y = 7; y <= 18; y++)
                for (int x = 56; x <= 76; x++)
                    if ((x - 66) * (x - 66) + (y - 17) * (y - 17) is <= 108 and > 54) room.Block(x, y, x, y);
            Pole(room, 66, 10, 23);
        }
        room.Coil(48, 5, 53, 7);
        room.Coil(80, 5, 85, 7);
        room.Coil(48, 32, 53, 34);
        room.Coil(80, 32, 85, 34);
        foreach (int y in new[] { 6, 33 })
        {
            room.Hub(y, 43, 44, 45, 46, 47);
            room.Hub(y, 54, 55, 56, 57, 58);
            room.Hub(y, 75, 76, 77, 78, 79);
            room.Hub(y, 86, 87, 88, 89, 90);
        }
        Pole(room, 20, 8, 25);
        Pole(room, 50, 11, 25);
        Pole(room, 82, 11, 25);
        Pole(room, 112, 8, 25);
        Drop(room, "DSPR_E04", 14, 8);
        Chute(room, "DSPR_E07", 120, 32, 8);
        Gear(room, "SailSeed", 126, 8);
        Spear(room, 66, 12);
        room.Fruit((15, 26), (66, 24), (119, 26));
        room.Soften(2);
        return room;
    }

    /// <summary>The listening hall: seats in rings going down to the middle, under a dome. This is where they sat to hear what the dish brought in.</summary>
    private static Layout E07(bool down = false)
    {
        Layout room = Screens(down ? "dspr_e07down" : "dspr_e07", 2, 1);
        int Out(int x) => x < 68 ? 67 - x : x - 68;
        int Floor(int x) => 8 + 2 * (System.Math.Max(0, Out(x) - 7) / 9);
        for (int x = 7; x <= 128; x++)
        {
            int roof = 21 + (int)(11 * System.Math.Sqrt(1 - Out(x) * Out(x) / 3721.0));
            room.Carve(x, Floor(x), x, roof);
        }
        // A bench along the back of each.
        for (int row = 1; row <= 5; row++) foreach (int x in new[] { 61 - 9 * row, 62 - 9 * row, 73 + 9 * row, 74 + 9 * row }) room.Block(x, Floor(x), x, Floor(x));
        // Ribs of the dome.
        foreach (int x in down ? new[] { 30, 104 } : new[] { 30, 48, 86, 104 }) room.Block(x, 26, x + 1, 32);
        if (down)
        {
            // People have lived in here. There are lofts over the back seats, and one of the ribs lies where it fell.
            room.Ledge(24, 20, 45, 21).Ledge(92, 20, 113, 21);
            Pole(room, 44, 12, 25);
            Pole(room, 94, 12, 25);
            Slab(room, 52, 12, 60, 9, 2);
            room.Hearth(33, 22, 0);
        }
        Pole(room, 74, 8, 30);
        Drop(room, "DSPR_E05", 55, 8);
        Drop(room, "DSPR_E06", 80, Floor(80));
        Chute(room, "DSPR_T02", 61, 32, 8);
        Den(room, 121, Floor(121), 0, -1);
        room.Hearth(26, Floor(26), 0);
        room.Hearth(109, Floor(109), 0);
        Gear(room, "SailSeed", 10, Floor(10));
        Gear(room, "TetherSpool", 122, Floor(122));
        Spear(room, 38, Floor(38));
        room.Fruit((30, 24), (48, 24), (87, 24), (105, 24));
        room.Soften(2);
        return room;
    }

    /// <summary>The east lamp, inside its hoop. Everything on it matches, side to side.</summary>
    private static Layout T02()
    {
        Layout room = Air("dspr_t02", 2, 1);
        room.Block(28, 8, 107, 9).Block(34, 6, 101, 7).Block(56, 0, 79, 5).Block(44, 4, 91, 5);
        // Two hoops alike, each well inside a screen of its own: one for the lamp, and one for the lens it shines through.
        const int Lamp = 46, Lens = 89;
        foreach (int x in new[] { Lamp, Lens })
        {
            Disc(room, room.Solid, x, 22, 14);
            Disc(room, room.Solid, x, 22, 12, false);
            room.Block(28, 8, 107, 9);
            // Its feet stay, and people walk in between them and the hoop.
            Open(room, x - 15, 11, x - 9, 16);
            Open(room, x + 9, 11, x + 15, 16);
            foreach (int post in new[] { x - 14, x + 14 }) Pole(room, post, 10, 17);
            room.Block(x - 4, 10, x + 4, 10);
        }
        Disc(room, room.Solid, Lens, 20, 4);
        Pole(room, Lens, 11, 15);
        Rail(room, Lamp + 15, Lens - 15, 22);
        // A porch on each side. The game drops new players in at (15, 25), on the left one.
        room.Keep(15, 25);
        room.Block(6, 21, 27, 22).Block(10, 19, 25, 20);
        room.Carve(8, 23, 25, 29).Block(6, 23, 7, 31).Block(6, 30, 27, 31);
        room.Block(108, 21, 129, 22).Block(110, 19, 125, 20);
        room.Carve(110, 23, 127, 29).Block(128, 23, 129, 31).Block(108, 30, 129, 31);
        Pole(room, 29, 10, 25);
        Pole(room, 106, 10, 25);
        Drop(room, "DSPR_E07", 62, 10);
        room.Place("DownstreamBeacon", Lamp, 11);
        room.Place("DownstreamKeyPainting", 17, 27);
        room.Hearth(23, 23, 0);
        Gear(room, "SailSeed", 118, 23);
        Gear(room, "SailSeed", 119, 23);
        room.Fruit((42, 32), (50, 32), (113, 27));
        room.Soften(2);
        return room;
    }
}
