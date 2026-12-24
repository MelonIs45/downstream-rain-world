using System;
using System.Collections.Generic;
using Downstream.History;
using Downstream.Sluice;
using UnityEngine;

namespace Downstream.Futures;

/// <summary>Gates that broke between the two eras. They ask for no karma, and something from the far side has already come through.</summary>
internal static class FailedGates
{
    internal sealed class Failure
    {
        public string Gate = "";
        /// <summary>Whether it was water that broke it.</summary>
        public bool Burst;
        /// <summary>If it wasn't water: the tower that was climbed, because the other iterator's side of the world is what gave way.</summary>
        public Tower Climbed = Tower.East;
        /// <summary>The room on each side, and what now hunts there.</summary>
        public (string Room, CreatureTemplate.Type Creature)[] Prowlers = { };
    }

    private static readonly Failure[] All =
    {
        // Still Water's upper wall came down on it.
        new() { Gate = "GATE_DMID_DWWL", Prowlers = new[] { ("DMID_A06", CreatureTemplate.Type.WhiteLizard), ("DWWL_A01", CreatureTemplate.Type.PinkLizard) } },
        // Still Water stands dead and leaning, and the cable pulled it open.
        new() { Gate = "GATE_DWWL_DCAN", Climbed = Tower.West, Prowlers = new[] { ("DWWL_C06", CreatureTemplate.Type.BlueLizard), ("DCAN_C04", CreatureTemplate.Type.YellowLizard) } },
        // The Gutterlands flooded, and the water had to go somewhere.
        new() { Gate = "GATE_DGUT_DSLU", Burst = true, Prowlers = new[] { ("DGUT_A09", CreatureTemplate.Type.Salamander), ("DSLU_A01", CreatureTemplate.Type.PinkLizard) } },
    };

    public static void Apply()
    {
        On.RegionGate.ctor += RegionGate_ctor;
        On.HUD.Map.MapData.KarmaOfGate += MapData_KarmaOfGate;
    }

    /// <summary>What broke, for one Forebear's choices.</summary>
    public static List<Failure> For(Tower tower, bool sluiceOpen)
    {
        var failed = new List<Failure>();
        foreach (Failure failure in All)
            if (failure.Burst ? sluiceOpen : tower == failure.Climbed) failed.Add(failure);
        return failed;
    }

    /// <summary>What has broken in this game. Nothing has yet for the Forebear.</summary>
    public static List<Failure> In(RainWorldGame? game) =>
        Future.Of(game) is Tower tower ? For(tower, SluiceWater.IsOpen(game!)) : new List<Failure>();

    private static Failure? At(RainWorldGame? game, string gate) => In(game).Find(f => string.Equals(f.Gate, gate, StringComparison.OrdinalIgnoreCase));

    // Nothing is how the map marks a gate that is open for good.
    private static RegionGate.GateRequirement? MapData_KarmaOfGate(On.HUD.Map.MapData.orig_KarmaOfGate orig, HUD.Map.MapData self, PlayerProgression progression, World initWorld, string roomName) =>
        At(initWorld.game, roomName) == null ? orig(self, progression, initWorld, roomName) : null;

    private static void RegionGate_ctor(On.RegionGate.orig_ctor orig, RegionGate self, Room room)
    {
        orig(self, room);
        Failure? failure = At(room.game, room.abstractRoom.name);
        if (failure == null) return;

        // The doors still have to close behind you, because that is when the game loads the next region.
        self.unlocked = true;
        // A broken gate never runs dry, even if you came through it once today.
        if (self is WaterGate water) water.waterLeft = 1f;
        if (self is ElectricGate electric) electric.batteryLeft = 1f;
        room.AddObject(new GateDamage(room, failure.Burst));
    }
}

/// <summary>Sparks from the broken doors, and water if that is what broke them.</summary>
internal sealed class GateDamage : UpdatableAndDeletable
{
    private static readonly Color Spark = new(1f, 0.75f, 0.45f);

    private readonly bool wet;
    private int wait = 40;

    public GateDamage(Room room, bool wet)
    {
        this.room = room;
        this.wet = wet;
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        if (!room.BeingViewed) return;
        // Every gate has its doors at the same three places.
        if (wet && UnityEngine.Random.value < 0.25f) room.AddObject(new WaterDrip(Door(16.8f), new Vector2(UnityEngine.Random.Range(-1f, 1f), -2f), false));
        if (--wait > 0) return;

        wait = UnityEngine.Random.Range(30, 260);
        Vector2 from = Door(UnityEngine.Random.Range(9f, 16f));
        for (int i = UnityEngine.Random.Range(4, 12); i > 0; i--)
            room.AddObject(new Spark(from, RWCustom.Custom.RNV() * UnityEngine.Random.Range(3f, 11f), Spark, null, 8, 20));
        room.PlaySound(SoundID.Zapper_Zap, from, 0.35f, UnityEngine.Random.Range(0.8f, 1.3f));
    }

    private static Vector2 Door(float y) => new((15f + 9f * UnityEngine.Random.Range(0, 3)) * 20f, y * 20f);
}
