using static Downstream.RoomBuilder.Gutterlands;
using static Downstream.RoomBuilder.Middens;
using static Downstream.RoomBuilder.Parts;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>
/// The buried temple: built round the deep gate by whoever built the gate, and older than the iterators over it. Every way down ends here.
///   H01 the long steps, for the dry way. H02 the drowned court, for the wet one. H03 is what works the gate.
/// </summary>
internal static partial class Rootdeep
{
    /// <summary>The long steps: made for somebody with longer legs. Down them and through the pillars, or in underneath with the dead.</summary>
    private static Layout H01()
    {
        Layout room = Screens("drot_h01", 3, 2);
        room.Carve(4, 62, 11, 70);
        for (int i = 0; i < 7; i++) room.Carve(12 + i * 8, 59 - i * 3, 19 + i * 8, 70);
        room.Carve(68, 41, 149, 70);
        // Pillars, joined over the top.
        foreach (int x in new[] { 82, 100, 142 })
        {
            room.Block(x, 41, x + 5, 70).Block(x - 2, 62, x + 7, 64);
            Through(room, x, 41, x + 5, 44);
            Through(room, x, 65, x + 5, 67);
        }
        // Someone sat here to be looked at. The head went a long time ago.
        room.Block(114, 41, 128, 43).Block(116, 44, 126, 48).Block(118, 49, 126, 55).Block(116, 53, 117, 55);
        Through(room, 112, 41, 129, 42);
        // Over the last pillar the steps go down to another seat, but nobody sits there.
        for (int i = 0; i < 5; i++) room.Carve(150 + i * 6, 65 - i * 3, 155 + i * 6, 70);
        room.Carve(180, 53, 196, 69).Block(178, 53, 182, 56).Block(178, 64, 182, 70).Block(176, 64, 184, 65);
        room.Block(188, 53, 196, 55).Block(193, 56, 196, 63);
        // The steps go on, under a lower roof.
        for (int i = 0; i < 6; i++) room.Carve(150 + i * 6, 38 - i * 3, 155 + i * 6, 46 - i * 3);
        room.Carve(186, 20, 194, 31);
        // Underneath: rows of places for the dead, most of them taken.
        room.Carve(4, 10, 40, 16).Carve(41, 8, 150, 22).Carve(151, 10, 199, 17).Carve(187, 18, 193, 19);
        foreach (int x in new[] { 54, 78, 104, 128 })
        {
            room.Block(x, 8, x + 5, 22).Block(x - 2, 21, x + 7, 22);
            Through(room, x, x % 4 == 2 ? 8 : 12, x + 5, x % 4 == 2 ? 10 : 15);
        }
        foreach (int x in new[] { 12, 22, 32, 158, 168 }) room.Carve(x, 17, x + 5, 19);
        room.Block(64, 8, 72, 9).Block(90, 13, 97, 14).Block(114, 8, 121, 10);
        room.WaterLevel = 5;
        room.Tunnel(96, 23, 96, 40).Platform(96, 96, 40);
        Pole(room, 96, 15, 46);
        CableCanopy.Rope(room, 111, 41, 60);
        Pole(room, 190, 10, 28);
        CableCanopy.Rope(room, 30, 53, 66);
        CableCanopy.Rope(room, 78, 41, 68);
        CableCanopy.Rope(room, 92, 41, 60);
        CableCanopy.Rope(room, 130, 41, 60);
        CableCanopy.Rope(room, 51, 8, 18);
        CableCanopy.Rope(room, 75, 8, 19);
        CableCanopy.Rope(room, 100, 8, 19);
        CableCanopy.Rope(room, 125, 8, 19);
        Rail(room, 106, 115, 60);
        Exit(room, "DROT_D03", 4, 62, -1, 0);
        Exit(room, "DROT_F02", 4, 10, -1, 0);
        Exit(room, "DROT_H03", 199, 10, 1, 0);
        Drop(room, "DROT_H02", 88, 8);
        Den(room, 46, 8, 0, -1);
        Den(room, 144, 8, 0, -1);
        Den(room, 178, 10, 0, -1);
        Spear(room, 122, 56);
        Spear(room, 94, 15);
        Gear(room, "SailSeed", 102, 65);
        Gear(room, "ClingResin", 34, 10);
        room.Fruit((8, 67), (40, 66), (72, 66), (96, 58), (134, 62), (164, 37), (24, 18), (62, 18), (118, 18), (160, 18));
        Weathered(room, 3);
        room.Tunnel(24, 20, 24, 30).Tunnel(24, 30, 62, 30).Tunnel(62, 23, 62, 30);
        Pole(room, 62, 8, 30);
        Pole(room, 24, 10, 30);
        return room;
    }

    /// <summary>The drowned court: it had a floor, and a row of kings. The lake has had most of both.</summary>
    private static Layout H02()
    {
        Layout room = Screens("drot_h02", 4, 1);
        room.Carve(4, 14, 30, 24).Carve(12, 25, 30, 30).Carve(31, 11, 40, 30).Carve(41, 5, 148, 32).Carve(149, 11, 214, 32).Carve(215, 9, 267, 15).Carve(215, 16, 232, 30);
        room.WaterLevel = 9;
        // The kings: some standing, some up to the waist, one lying down.
        void King(int x, int foot, int height)
        {
            room.Block(x - 3, foot, x + 5, foot + 2).Block(x, foot + 3, x + 4, foot + height).Block(x - 1, foot + height - 3, x + 5, foot + height - 1);
        }
        King(54, 5, 17);
        King(78, 5, 13);
        King(104, 5, 19);
        King(166, 11, 9);
        King(190, 11, 9);
        Slab(room, 114, 8, 130, 16, 4);
        Through(room, 101, 6, 110, 7);
        // A gallery, for whoever came to look at them.
        room.Block(140, 5, 146, 26).Block(147, 24, 184, 25).Block(196, 24, 214, 25);
        Through(room, 140, 11, 146, 14);
        Through(room, 140, 19, 146, 21);
        room.Block(215, 16, 218, 21).Block(240, 14, 243, 15);
        room.Fill(room.Backing, 196, 24, 232, 30);
        CableCanopy.Rope(room, 36, 11, 28);
        CableCanopy.Rope(room, 49, 5, 24);
        CableCanopy.Rope(room, 73, 5, 22);
        CableCanopy.Rope(room, 90, 5, 24);
        CableCanopy.Rope(room, 138, 5, 28);
        CableCanopy.Rope(room, 148, 11, 22);
        CableCanopy.Rope(room, 162, 11, 23);
        CableCanopy.Rope(room, 172, 11, 23);
        CableCanopy.Rope(room, 196, 11, 23);
        CableCanopy.Rope(room, 185, 11, 28);
        CableCanopy.Rope(room, 224, 9, 26);
        Rail(room, 59, 71, 23);
        Rail(room, 84, 100, 24);
        Rail(room, 109, 131, 25);
        room.Carve(153, 31, 155, 33).Carve(207, 31, 209, 33);
        Pole(room, 154, 26, 33);
        Pole(room, 208, 26, 33);
        Exit(room, "DROT_G02", 4, 14, -1, 0);
        Exit(room, "DROT_H01", 154, 33, 0, 1);
        Exit(room, "DROT_S02", 208, 33, 0, 1);
        Exit(room, "DROT_C01", 267, 9, 1, 0);
        Drop(room, "DROT_G03", 22, 14);
        Den(room, 96, 5, 0, -1);
        Den(room, 176, 11, 0, -1);
        Den(room, 248, 9, 0, -1);
        Spear(room, 56, 23);
        Spear(room, 168, 25);
        Gear(room, "TetherSpool", 80, 19);
        room.Fruit((16, 28), (44, 28), (66, 28), (96, 28), (120, 28), (164, 30), (180, 20), (200, 20), (228, 27), (256, 13));
        Weathered(room, 3);
        room.Way(2, (12, 14), (8, 8), (22, 5), (42, 5));
        return room;
    }

    /// <summary>The weights: the deep gate is stone, and this is what lifts it. Each one is as big as a house, and hangs by a root.</summary>
    private static Layout H03()
    {
        Layout room = Screens("drot_h03", 2, 3);
        room.Carve(4, 84, 20, 92).Cave(new[] { (21, 80), (114, 80) }, new[] { (21, 97), (42, 107), (94, 107), (114, 96) }).Cave(new[] { (24, 42), (112, 42) }, new[] { (24, 62), (38, 70), (98, 70), (112, 60) }).Cave(new[] { (16, 8), (120, 8) }, new[] { (16, 24), (34, 32), (96, 32), (120, 20) }).Carve(121, 9, 131, 15);
        // The wheel everything ran over.
        Loop(room, 88, 91, 10, 3);
        room.Block(87, 84, 89, 98).Block(81, 90, 95, 92);
        room.Fill(room.Backing, 78, 81, 98, 101);
        Through(room, 76, 80, 100, 83);
        // Weights, wherever they were when it stopped.
        void Weight(int left, int bottom, int wide, int high, int roof)
        {
            // A bell of stone: narrow at the ring, wide at the shoulder, and dished underneath.
            for (int row = 0; row <= high; row++)
            {
                int near = row < 2 ? 2 - row : System.Math.Max(0, row - high * 2 / 3) * 3 / 2;
                room.Block(left + near, bottom + row, left + wide - 1 - near, bottom + row);
            }
            Pole(room, left + wide / 2, bottom + high + 1, roof);
        }
        Weight(38, 88, 15, 9, 107);
        Weight(34, 48, 16, 9, 70);
        Weight(74, 55, 17, 8, 70);
        Weight(30, 13, 13, 8, 32);
        Weight(80, 8, 15, 13, 32);
        // The one that fell, and the floor it didn't quite go through.
        room.Block(54, 42, 62, 44).Block(96, 42, 102, 43).Block(56, 8, 64, 10);
        // The way down: round the outside, or by the holes the roots used.
        Slab(room, 21, 83, 27, 80, 5);
        room.Tunnel(30, 65, 30, 79).Platform(30, 30, 79);
        Pole(room, 30, 42, 84);
        room.Way(5, (110, 80), (121, 72), (127, 67), (127, 61), (108, 57));
        room.Tunnel(106, 25, 106, 41).Platform(106, 106, 41);
        Pole(room, 106, 8, 46);
        room.Way(5, (30, 42), (16, 35), (8, 31), (8, 24), (20, 22));
        CableCanopy.Rope(room, 58, 80, 100);
        CableCanopy.Rope(room, 72, 80, 100);
        CableCanopy.Rope(room, 104, 80, 100);
        CableCanopy.Rope(room, 104, 44, 62);
        CableCanopy.Rope(room, 58, 45, 66);
        CableCanopy.Rope(room, 22, 8, 28);
        CableCanopy.Rope(room, 50, 8, 28);
        CableCanopy.Rope(room, 74, 8, 28);
        CableCanopy.Rope(room, 97, 8, 26);
        Exit(room, "DROT_H01", 4, 84, -1, 0);
        Exit(room, "DROT_C01", 131, 9, 1, 0);
        Den(room, 62, 80, 0, -1);
        Den(room, 112, 42, 1, 0);
        Den(room, 114, 8, 0, -1);
        Spear(room, 44, 98);
        Spear(room, 82, 64);
        Gear(room, "TetherSpool", 40, 58);
        Gear(room, "SailSeed", 60, 11);
        room.Fruit((12, 90), (28, 96), (66, 102), (106, 96), (28, 62), (66, 66), (98, 66), (24, 24), (62, 28), (112, 20), (126, 13));
        Weathered(room, 3);
        return room;
    }
}
