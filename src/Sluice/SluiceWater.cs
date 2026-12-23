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

    // The game works everything else about the water out from this one line, so changing it here is enough.
    private static void Room_LoadFromDataString(On.Room.orig_LoadFromDataString orig, Room self, string[] lines)
    {
        if (self.game is { IsStorySession: true } game && (game.StoryCharacter == Slugcats.Forebear || game.StoryCharacter == Slugcats.Heir)
            && lines.Length > 1 && In(self) is Levels levels)
        {
            int level = WaterLevels.Choose(game.StoryCharacter == Slugcats.Heir, IsOpen(game), WaterLevels.Read(lines[1]), levels.Drained, levels.Flooded);
            // A copy, in case the game keeps the original.
            lines = (string[])lines.Clone();
            lines[1] = WaterLevels.Rewrite(lines[1], level);
        }
        orig(self, lines);
    }
}
