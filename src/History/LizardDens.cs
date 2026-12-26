using System;
using System.Collections.Generic;
using System.Linq;

namespace Downstream.History;

/// <summary>How many lizards the Forebear killed out of the dens in one room, and how many lived there.</summary>
internal sealed class LizardDen
{
    public string Room = "";
    public int Lived;
    public int Killed;

    public bool WipedOut => Killed >= Lived;

    public LizardDen Copy() => new() { Room = Room, Lived = Lived, Killed = Killed };
}

/// <summary>
/// When the Forebear kills everything in a lizard den, no lizards return to it.
/// By the Heir's time their prey has overrun it, and drawn in something bigger.
/// </summary>
internal static class LizardDens
{
    /// <summary>The egg bugs that move into each empty den.</summary>
    private const int Prey = 2;

    public static void Apply()
    {
        On.PlayerSessionRecord.AddKill += PlayerSessionRecord_AddKill;
        On.WorldLoader.GeneratePopulation += WorldLoader_GeneratePopulation;
    }

    private static void PlayerSessionRecord_AddKill(On.PlayerSessionRecord.orig_AddKill orig, PlayerSessionRecord self, Creature victim)
    {
        int before = self.kills.Count;
        orig(self, victim);
        // The game ignores repeat kills of the same creature, so this does too.
        if (self.kills.Count == before || victim?.abstractCreature is not AbstractCreature dead || !dead.creatureTemplate.IsLizard) return;
        if (dead.world?.game is not { IsStorySession: true } game || game.StoryCharacter != Slugcats.Forebear) return;

        // Lizards that came from nowhere, such as from the console, have no den to empty.
        if (dead.ID.spawner < 0 || dead.world.GetSpawner(dead.ID) is not World.CreatureSpawner home) return;
        if (dead.world.GetAbstractRoom(home.den) is not AbstractRoom room) return;

        int lived = dead.world.spawners.Where(s => s != null && s.den.room == home.den.room && IsLizardDen(s, game.GetStorySession.saveState)).Sum(Amount);
        HistoryStore.Recording(game.GetStorySession.saveState).AddLizardKill(room.name, Math.Max(1, lived));
    }

    private static int Amount(World.CreatureSpawner spawner) => spawner is World.SimpleSpawner simple ? simple.amount : 1;

    private static bool IsLizardDen(World.CreatureSpawner spawner, SaveState save)
    {
        CreatureTemplate.Type? type = spawner switch
        {
            World.SimpleSpawner simple => simple.creatureType,
            World.Lineage lineage => lineage.CurrentType(save) ?? FirstType(lineage, save),
            _ => null,
        };
        return type != null && StaticWorld.GetCreatureTemplate(type) is { IsLizard: true };
    }

    // On the first load of a region the game hasn't started counting yet, so a lineage is still at its first creature.
    private static CreatureTemplate.Type? FirstType(World.Lineage lineage, SaveState save) =>
        save.regionStates[lineage.region]?.lineageCounters.ContainsKey(lineage.denString) != true && lineage.creatureTypes.Length > 0 && lineage.creatureTypes[0] >= 0
            ? new CreatureTemplate.Type(ExtEnum<CreatureTemplate.Type>.values.GetEntry(lineage.creatureTypes[0]))
            : null;

    // Every load makes the same swap, so the game's own counting of who should respawn still works.
    private static void WorldLoader_GeneratePopulation(On.WorldLoader.orig_GeneratePopulation orig, WorldLoader self, bool fresh)
    {
        if (self.game is { IsStorySession: true } game && game.StoryCharacter == Slugcats.Heir
            && HistoryStore.Inherited(game.GetStorySession.saveState) is ForebearHistory history)
        {
            try
            {
                Refill(self, game.GetStorySession.saveState, history);
            }
            catch (Exception e)
            {
                Plugin.Log.LogError(e);
            }
        }
        orig(self, fresh);
    }

    private static void Refill(WorldLoader loader, SaveState save, ForebearHistory history)
    {
        // The den the hunter took in each room.
        var bigger = new Dictionary<int, WorldCoordinate>();
        for (int i = 0; i < loader.spawners.Count; i++)
        {
            World.CreatureSpawner old = loader.spawners[i];
            if (loader.world.GetAbstractRoom(old.den) is not AbstractRoom room || !history.IsWipedOut(room.name) || !IsLizardDen(old, save)) continue;

            // One hunter to a room. Any other dens there fill up with prey.
            bool hunter = !bigger.ContainsKey(room.index);
            if (hunter) bigger.Add(room.index, old.den);
            World.SimpleSpawner moved = hunter
                ? new(old.region, old.inRegionSpawnerIndex, old.den, CreatureTemplate.Type.Centipede, null, 1)
                : new(old.region, old.inRegionSpawnerIndex, old.den, CreatureTemplate.Type.EggBug, null, Prey);
            loader.spawners[i] = moved;
            Plugin.Log.LogInfo($"{room.name}: the lizards never came back, so {moved.creatureType} moved in");
        }

        // The hunter's own den gets prey too, as an extra entry at the end so that no other den's number changes.
        foreach (WorldCoordinate den in bigger.Values)
            loader.spawners.Add(new World.SimpleSpawner(loader.world.region.regionNumber, loader.spawners.Count, den, CreatureTemplate.Type.EggBug, null, Prey));
        if (bigger.Count > 0) loader.world.spawners = loader.spawners.ToArray();
    }
}
