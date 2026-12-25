using System;
using System.Linq;
using Downstream.Creatures;
using Downstream.History;

namespace Downstream.Futures;

/// <summary>Who lives where, for the parts the world files can't say: creatures of our own, and what depends on more than which tower was climbed.</summary>
internal static class Newcomers
{
    // Strawberry lizards took these dens over once it froze. They come from Downpour, so the world files can't name them.
    private static readonly string[] ColdDens = { "DMID_A02", "DWWL_A01" };

    // Rimecoats came with the snow. The deeper it lies, the more of them there are.
    private const string RimecoatDen = "DMID_B01";

    // Linewalkers live on the cables. Each of these rooms can be got through without gear, so an eaten rope never leaves anyone stuck.
    // There is ground under the first, so that is where to find out what they do. By the Heir's time the west is too cold for them.
    private static readonly string[] CableDens = { "DCAN_A02", "DCAN_B04", "DCAN_C02", "DCAN_D03" }, FallenCableDens = { "DCAN_A02", "DCAN_B02", "DCAN_D03" };

    public static string[] Linewalkers(bool heir) => heir ? FallenCableDens : CableDens;

    // Sailbacks live where the air rises, mostly in the east. All of these can be climbed without one.
    // The first has a long floor for one to pass over, so that is where to find out that it can be ridden. Centuries on there are fewer, and none in the cold west.
    private static readonly (string Room, int Amount)[] AiryDens = { ("DEWL_A02", 2), ("DEWL_C06", 2), ("DWWL_B01", 1), ("DWWL_D02", 1) }, LaterAiryDens = { ("DEWL_A02", 1), ("DEWL_C06", 1) };

    public static (string Room, int Amount)[] Sailbacks(bool heir) => heir ? LaterAiryDens : AiryDens;

    public static int Rimecoats(Tower tower) => tower == Tower.East ? 2 : 1;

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
                int before = self.spawners.Count;
                LetThrough(self);
                if (ModManager.HypothermiaModule && Future.Of(self.game) is Tower tower) AddTo(self, RimecoatDen, Rimecoat.Type, Rimecoats(tower));
                if (self.spawners.Count > before) self.world.spawners = self.spawners.ToArray();
            }
            catch (Exception e)
            {
                Plugin.Log.LogError(e);
            }
        }
        if (self.game?.StoryCharacter == Slugcats.Forebear || self.game?.StoryCharacter == Slugcats.Heir)
        {
            int before = self.spawners.Count;
            foreach (string room in Linewalkers(self.game.StoryCharacter == Slugcats.Heir)) AddTo(self, room, Linewalker.Type, 1);
            foreach ((string room, int amount) in Sailbacks(self.game.StoryCharacter == Slugcats.Heir)) AddTo(self, room, Sailback.Type, amount);
            if (self.spawners.Count > before) self.world.spawners = self.spawners.ToArray();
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

    private static void LetThrough(WorldLoader loader)
    {
        foreach (FailedGates.Failure failure in FailedGates.In(loader.game))
            foreach ((string room, CreatureTemplate.Type creature) in failure.Prowlers) AddTo(loader, room, creature, 1);
    }

    // Always at the end, so that no other den's number changes.
    private static void AddTo(WorldLoader loader, string name, CreatureTemplate.Type creature, int amount)
    {
        AbstractRoom? room = Array.Find(loader.world.abstractRooms, r => string.Equals(r?.name, name, StringComparison.OrdinalIgnoreCase));
        // It may be in another region, such as the far side of a gate.
        if (room == null) return;
        int den = Array.FindIndex(room.nodes, n => n.type == AbstractRoomNode.Type.Den);
        if (den < 0) Plugin.Log.LogWarning($"{name}: no den for a {creature}");
        else loader.spawners.Add(new World.SimpleSpawner(loader.world.region.regionNumber, loader.spawners.Count, new WorldCoordinate(room.index, -1, -1, den), creature, null, amount));
    }
}
