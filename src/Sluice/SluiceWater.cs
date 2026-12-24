using System.IO;
using Downstream.History;

namespace Downstream.Sluice;

/// <summary>Sets the water in each low room as it loads, by who is playing and whether the great sluice is open.</summary>
internal static class SluiceWater
{
    /// <summary>In room settings, with the levels to use instead of the room's own. The name is saved, so don't change it.</summary>
    public static PlacedObject.Type Placed = null!;

    internal sealed class Levels : PlacedObject.Data
    {
        public int Drained = -1;
        public int Flooded = -1;

        public Levels(PlacedObject owner) : base(owner) { }

        public override void FromString(string s) => WaterLevels.TryParse(s, out Drained, out Flooded);
        public override string ToString() => $"{Drained}~{Flooded}";
    }

    public static void Apply()
    {
        Placed = new PlacedObject.Type("DownstreamSluiceWater", true);
        On.PlacedObject.GenerateEmptyData += PlacedObject_GenerateEmptyData;
        On.Room.LoadFromDataString += Room_LoadFromDataString;
        On.WorldLoader.CreatingWorld += WorldLoader_CreatingWorld;
    }

    /// <summary>Whether the sluice is open in this campaign's world.</summary>
    public static bool IsOpen(RainWorldGame game)
    {
        if (!game.IsStorySession) return false;
        SaveState save = game.GetStorySession.saveState;
        if (game.StoryCharacter == Slugcats.Forebear) return HistoryStore.Recording(save).SluiceOpen;
        return game.StoryCharacter == Slugcats.Heir && HistoryStore.Inherited(save)?.SluiceOpen == true;
    }

    public static Levels? In(Room room)
    {
        if (room.roomSettings == null) return null;
        foreach (PlacedObject placed in room.roomSettings.placedObjects)
            if (placed.active && placed.type == Placed) return placed.data as Levels;
        return null;
    }

    private static void PlacedObject_GenerateEmptyData(On.PlacedObject.orig_GenerateEmptyData orig, PlacedObject self)
    {
        orig(self);
        if (self.type == Placed) self.data = new Levels(self);
    }

    /// <summary>The levels for a room that isn't loaded, from its settings file. They are the same in every era.</summary>
    public static (int Drained, int Flooded)? Of(string room)
    {
        string path = AssetManager.ResolveFilePath(Path.Combine("world", room.Split('_')[0].ToLowerInvariant() + "-rooms", room.ToLowerInvariant() + "_settings.txt"));
        return File.Exists(path) && WaterLevels.TryFind(File.ReadAllText(path), out int drained, out int flooded) ? (drained, flooded) : null;
    }

    public static int LevelNow(RainWorldGame game, int usual, int drained, int flooded) =>
        WaterLevels.Choose(game.StoryCharacter == Slugcats.Heir, IsOpen(game), usual, drained, flooded);

    private static bool Changes(RainWorldGame? game) => game is { IsStorySession: true } && (game.StoryCharacter == Slugcats.Forebear || game.StoryCharacter == Slugcats.Heir);

    // The game works out where the water is from the second line, and reads the creatures' routes from the same lines straight after this.
    // So this changes the lines themselves and not a copy of them.
    private static void Room_LoadFromDataString(On.Room.orig_LoadFromDataString orig, Room self, string[] lines)
    {
        if (Changes(self.game) && lines.Length > WaterPaths.TilesLine && In(self) is Levels levels)
        {
            int usual = WaterLevels.Read(lines[WaterPaths.SizeLine]), level = LevelNow(self.game, usual, levels.Drained, levels.Flooded);
            string name = self.abstractRoom.name;
            if (level != usual && !WaterPaths.Change(lines, level, WaterPaths.Read(name, level)))
                Plugin.Log.LogError($"{name} has no routes for water level {level}, so creatures can't find their way in it. Run tools/bake_rooms.py");
        }
        orig(self, lines);
    }

    // The rooms are listed by now, but nobody has been put in them yet.
    private static void WorldLoader_CreatingWorld(On.WorldLoader.orig_CreatingWorld orig, WorldLoader self)
    {
        if (Changes(self.game)) WaterPaths.Refresh(self.game, self.abstractRooms);
        orig(self);
    }
}
