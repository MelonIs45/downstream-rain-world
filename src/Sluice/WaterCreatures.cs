using System;
using System.IO;

namespace Downstream.Sluice;

/// <summary>If the sluice left the lowlands dry, whatever could only live in their pools is gone by the Heir's time.</summary>
internal static class WaterCreatures
{
    public static void Apply() => On.WorldLoader.GeneratePopulation += WorldLoader_GeneratePopulation;

    private static void WorldLoader_GeneratePopulation(On.WorldLoader.orig_GeneratePopulation orig, WorldLoader self, bool fresh)
    {
        if (self.game is { IsStorySession: true } game && game.StoryCharacter == Slugcats.Heir && !SluiceWater.IsOpen(game))
        {
            try
            {
                Empty(self);
            }
            catch (Exception e)
            {
                Plugin.Log.LogError(e);
            }
        }
        orig(self, fresh);
    }

    // The dens stay in the list with nobody in them, so no other den's number changes.
    private static void Empty(WorldLoader loader)
    {
        foreach (World.CreatureSpawner spawner in loader.spawners)
            if (spawner is World.SimpleSpawner den && NeedsWater(den.creatureType) && loader.world.GetAbstractRoom(den.den) is AbstractRoom room && DriesOut(room.name)) den.amount = 0;
    }

    // Snails do well enough on land.
    private static bool NeedsWater(CreatureTemplate.Type type) =>
        type == CreatureTemplate.Type.Leech || type == CreatureTemplate.Type.JetFish || type == CreatureTemplate.Type.Salamander;

    // Rooms are not loaded yet at this point, so this reads the settings file itself.
    private static bool DriesOut(string room)
    {
        string region = room.Split('_')[0].ToLowerInvariant();
        string path = AssetManager.ResolveFilePath(Path.Combine("world", region + "-rooms", room.ToLowerInvariant() + "_settings.txt"));
        return File.Exists(path) && WaterLevels.TryFind(File.ReadAllText(path), out int drained, out _) && drained < 0;
    }
}
