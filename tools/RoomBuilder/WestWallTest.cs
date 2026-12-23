namespace Downstream.RoomBuilder;

/// <summary>
/// Milestone 4's test wall: one room, three screens tall. The wall is on the right and open sky on the left.
/// Two ways up: throw ropes through the gaps in each shelf, or ride the updrafts outside with a sail seed.
/// </summary>
internal static class WestWallTest
{
    public static Layout Build()
    {
        var room = new Layout("su_walltest", 68, 114);
        bool[,] solid = room.Solid;

        // The ground, and the wall itself.
        room.Fill(solid, 0, 0, 67, 5);
        room.Fill(solid, 46, 0, 67, 113);
        room.Fill(solid, 0, 6, 1, 7);

        // Screen 1: a shelf with a gap, and a block above it for a rope to bite into.
        room.Fill(solid, 28, 24, 35, 26);
        room.Fill(solid, 40, 24, 45, 26);
        room.Fill(solid, 33, 40, 41, 42);
        room.Fill(room.VerticalPole, 43, 27, 43, 45);

        // Screen 2: the same idea, higher and wider, with a nook in the wall to rest in.
        room.Fill(solid, 26, 60, 32, 62);
        room.Fill(solid, 37, 60, 45, 62);
        room.Fill(solid, 31, 77, 39, 79);
        room.Fill(solid, 46, 63, 56, 68, false);
        room.Fill(room.Backing, 46, 63, 56, 68);
        // A ladder up the wall.
        room.Fill(room.VerticalPole, 44, 63, 44, 89);
        foreach (int y in new[] { 67, 71, 75, 79, 83, 87 }) room.Fill(room.HorizontalPole, 43, y, 45, y);

        // Screen 3: a last block to stand on, then the deck at the top.
        room.Fill(solid, 36, 86, 41, 87);
        room.Fill(solid, 20, 100, 37, 102);
        room.Fill(solid, 42, 100, 45, 102);
        room.Fill(solid, 36, 110, 45, 113);
        room.Fill(room.VerticalPole, 22, 103, 22, 108);

        // Back walls: ribs and panels behind the climbing route, never behind the open sky.
        room.Fill(room.Backing, 42, 6, 45, 23);
        room.Fill(room.Backing, 36, 27, 45, 39);
        room.Fill(room.Backing, 42, 40, 45, 59);
        room.Fill(room.Backing, 40, 63, 45, 85);
        room.Fill(room.Backing, 40, 88, 45, 99);
        room.Fill(room.Backing, 38, 103, 45, 109);
        room.Fill(room.Backing, 37, 24, 39, 26);

        // The way in: a pipe at the foot of the wall.
        for (int x = 46; x <= 52; x++) room.Pipe.Add((x, 6));
        return room;
    }

    /// <summary>What lies where, as the pixel in the middle of each tile.</summary>
    public static readonly (string Type, int X, int Y)[] Gear =
    {
        ("DownstreamSailSeed", 22, 6), ("DownstreamSailSeed", 25, 6),
        ("DownstreamTetherSpool", 31, 6), ("DownstreamTetherSpool", 33, 6), ("DownstreamTetherSpool", 35, 6),
        ("DownstreamTetherSpool", 35, 43), ("DownstreamTetherSpool", 38, 43),
        ("DownstreamTetherSpool", 49, 63), ("DownstreamTetherSpool", 51, 63), ("DownstreamSailSeed", 54, 63),
        ("DownstreamTetherSpool", 37, 88), ("DownstreamTetherSpool", 40, 88),
        ("DownstreamSailSeed", 26, 103), ("DownstreamSailSeed", 29, 103), ("DownstreamSailSeed", 32, 103),
    };

    /// <summary>Columns of rising air. The first carries a sail to the second shelf, the second to the top.</summary>
    public static readonly (int Left, int Bottom, int Right, int Top)[] Updrafts = { (12, 6, 24, 72), (3, 62, 13, 112) };

    /// <summary>Colours for each era: the Forebear's dry and warm, then the Heir's cold west and stormy east.</summary>
    public static readonly (string Suffix, int Palette, string Effects)[] Eras =
    {
        ("", 29, "Fog-0.3-20-20, Flies-0.1-20-20, "),
        ("-downstreamheirwest", 13, "Fog-0.4-20-20, Desaturation-0.2-20-20, "),
        ("-downstreamheireast", 14, "Fog-0.35-20-20, "),
    };
}
