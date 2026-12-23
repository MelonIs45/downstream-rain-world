using System;
using System.Linq;

namespace Downstream.Futures;

/// <summary>Who lives where in the Heir's time, for the parts that depend on more than which tower was climbed.</summary>
internal static class Newcomers
{
    // Strawberry lizards took these dens over once it froze. They come from Downpour, so the world files can't name them.
    private static readonly string[] ColdDens = { "DMID_A02", "DWWL_A01" };

    public static void Apply() => On.WorldLoader.GeneratePopulation += WorldLoader_GeneratePopulation;

    // Every load makes the same changes, so the game's own counting of who should respawn still works.
    private static void WorldLoader_GeneratePopulation(On.WorldLoader.orig_GeneratePopulation orig, WorldLoader self, bool fresh)
    {
        if (Future.Of(self.game) != null)
        {
            try
            {
                Settle(self);
                if (ModManager.DLCShared && ModManager.HypothermiaModule) MoveIn(self);
                LetThrough(self);
            }
            catch (Exception e)
            {
                Plugin.Log.LogError(e);
            }
        }
        orig(self, fresh);
    }

    private static void Settle(WorldLoader loader)
    {
        if (!string.Equals(loader.world.name, Settlement.Region, StringComparison.OrdinalIgnoreCase)) return;
        Settled settled = Settlement.In(loader.game);
        foreach (World.SimpleSpawner den in loader.spawners.OfType<World.SimpleSpawner>())
            if (den.creatureType == CreatureTemplate.Type.Scavenger) den.amount = Settlement.Scavengers(settled, den.amount);
    }

    private static void MoveIn(WorldLoader loader)
    {
        foreach (World.SimpleSpawner den in loader.spawners.OfType<World.SimpleSpawner>())
            if (loader.world.GetAbstractRoom(den.den) is AbstractRoom room && ColdDens.Contains(room.name, StringComparer.OrdinalIgnoreCase)
                && StaticWorld.GetCreatureTemplate(den.creatureType) is { IsLizard: true })
                den.creatureType = DLCSharedEnums.CreatureTemplateType.ZoopLizard;
    }

    // Added at the end, so that no other den's number changes.
    private static void LetThrough(WorldLoader loader)
    {
        int before = loader.spawners.Count;
        foreach (FailedGates.Failure failure in FailedGates.In(loader.game))
            foreach ((string name, CreatureTemplate.Type creature) in failure.Prowlers)
            {
                AbstractRoom? room = Array.Find(loader.world.abstractRooms, r => string.Equals(r?.name, name, StringComparison.OrdinalIgnoreCase));
                // Only one side of a gate is loaded at a time.
                if (room == null) continue;
                int den = Array.FindIndex(room.nodes, n => n.type == AbstractRoomNode.Type.Den);
                if (den < 0)
                {
                    Plugin.Log.LogWarning($"{name}: no den for the {creature} that came through {failure.Gate}");
                    continue;
                }
                loader.spawners.Add(new World.SimpleSpawner(loader.world.region.regionNumber, loader.spawners.Count, new WorldCoordinate(room.index, -1, -1, den), creature, null, 1));
            }
        if (loader.spawners.Count > before) loader.world.spawners = loader.spawners.ToArray();
    }
}
