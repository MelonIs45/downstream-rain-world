using System;
using System.Collections.Generic;
using System.IO;

namespace Downstream.Sluice;

/// <summary>
/// Each room file holds the routes creatures take through it, worked out for one water level. The rooms the sluice changes have a copy of that for every other level,
/// made by tools/bake_rooms.py. Routes for the wrong level don't fit: leeches, for one, have none at all in a dry room, and the game fails reading them for a flooded one.
/// </summary>
internal static class WaterPaths
{
    public const int SizeLine = 1;
    public const int NodesLine = 9;
    public const int MapsLine = 10;
    public const int TilesLine = 11;
    /// <summary>What the game marks a room with once its routes are worked out. It redoes anything lower.</summary>
    private const int Finished = 20;

    public static string FileName(string room, int level) =>
        Path.Combine("world", "downstream-water", $"{room.ToLowerInvariant()}_{(level < 0 ? "dry" : level.ToString(System.Globalization.CultureInfo.InvariantCulture))}.txt");

    /// <summary>Changes a room's lines to another water level, along with the routes that go with it.</summary>
    /// <returns>False if there are none that fit. The creatures then have no routes in that room, but it still loads.</returns>
    public static bool Change(string[] lines, int level, string[]? baked)
    {
        lines[SizeLine] = WaterLevels.Rewrite(lines[SizeLine], level);
        bool fits = baked != null && Fits(lines, baked);
        if (fits) lines[NodesLine] = baked![NodesLine];
        // The game makes empty maps when there is nothing to read.
        lines[MapsLine] = fits ? baked![MapsLine] : null!;
        return fits;
    }

    /// <summary>Whether the copy was made from this very room at this level, and is finished.</summary>
    public static bool Fits(string[] room, string[] baked) =>
        baked.Length > TilesLine && room.Length > TilesLine && baked[SizeLine] == room[SizeLine] && baked[TilesLine] == room[TilesLine] && baked[MapsLine] != ""
        && int.TryParse(baked[NodesLine].Split('|')[0], out int generation) && generation >= Finished;

    public static string[]? Read(string room, int level)
    {
        string path = AssetManager.ResolveFilePath(FileName(room, level));
        return File.Exists(path) ? File.ReadAllLines(path) : null;
    }

    /// <summary>Gives every room the sluice changes the routes between its exits for the water it has now. Creatures out of sight travel by these.</summary>
    public static void Refresh(RainWorldGame game, IEnumerable<AbstractRoom> rooms)
    {
        foreach (AbstractRoom room in rooms)
        {
            if (room.offScreenDen || room.nodes == null) continue;
            try
            {
                if (SluiceWater.Of(room.name) is not { } levels) continue;
                string[] lines = File.ReadAllLines(WorldLoader.FindRoomFile(room.FileName, false, ".txt"));
                int usual = WaterLevels.Read(lines[SizeLine]), level = SluiceWater.LevelNow(game, usual, levels.Drained, levels.Flooded);
                // Room_LoadFromDataString reports it if these are missing.
                if (level != usual && !Change(lines, level, Read(room.name, level))) continue;
                AbstractRoomNode[] nodes = RoomPreprocessor.StringToConnMap(lines[NodesLine]);
                if (nodes.Length == room.nodes.Length) room.nodes = nodes;
            }
            catch (Exception e)
            {
                Plugin.Log.LogError(e);
            }
        }
    }
}
