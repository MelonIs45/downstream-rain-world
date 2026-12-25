using System;
using System.Globalization;
using System.Linq;
using Downstream.History;
using UnityEngine;

namespace Downstream.Futures;

/// <summary>
/// The Heir's weather. Rooms marked as cold freeze him instead of drowning him, using the cold the game made for Saint.
/// That needs Downpour or The Watcher. Without either, those rooms keep the rain their settings ask for.
/// </summary>
internal static class ColdWeather
{
    /// <summary>In room settings, with how fast the room freezes next to Saint's own world. The name is saved, so don't change it.</summary>
    public static PlacedObject.Type Placed = null!;

    /// <summary>From here up it counts as deep cold, and the snow lies thick.</summary>
    public const float Deep = 0.5f;

    // Green and pink lizards can't keep warm.
    private const float Sluggish = 0.7f;

    internal sealed class Strength : PlacedObject.Data
    {
        public float Amount;

        public Strength(PlacedObject owner) : base(owner) { }

        public override void FromString(string s) => float.TryParse(s.Split('~')[0], NumberStyles.Float, CultureInfo.InvariantCulture, out Amount);
        public override string ToString() => Amount.ToString(CultureInfo.InvariantCulture);
    }

    public static void Apply()
    {
        Placed = new PlacedObject.Type("DownstreamCold", true);
        On.PlacedObject.GenerateEmptyData += PlacedObject_GenerateEmptyData;
        On.Room.Loaded += Room_Loaded;
        On.Creature.HypothermiaUpdate += Creature_HypothermiaUpdate;
        On.Lizard.FollowConnection += Lizard_FollowConnection;
        On.RainCycle.GetDesiredCycleLength += RainCycle_GetDesiredCycleLength;
    }

    /// <summary>How cold a room is, or 0 if it isn't or the game can't do cold.</summary>
    public static float In(Room? room)
    {
        if (!ModManager.HypothermiaModule || room?.roomSettings == null) return 0f;
        foreach (PlacedObject placed in room.roomSettings.placedObjects)
            if (placed.active && placed.type == Placed) return (placed.data as Strength)?.Amount ?? 0f;
        return 0f;
    }

    private static void PlacedObject_GenerateEmptyData(On.PlacedObject.orig_GenerateEmptyData orig, PlacedObject self)
    {
        orig(self);
        if (self.type == Placed) self.data = new Strength(self);
    }

    // The game builds a room's rain and snow in here, from its settings.
    private static void Room_Loaded(On.Room.orig_Loaded orig, Room self)
    {
        try
        {
            if (Future.Of(self.game) != null && In(self) is > 0f and float cold) Freeze(self, cold);
        }
        catch (Exception e)
        {
            Plugin.Log.LogError(e);
        }
        orig(self);
    }

    private static void Freeze(Room room, float cold)
    {
        bool deep = cold >= Deep;
        room.roomSettings.DangerType = DLCSharedEnums.RoomRainDangerType.Blizzard;
        // For a blizzard this is how hard it blows.
        room.roomSettings.RainIntensity = deep ? 1f : 0.6f;

        // One wide patch to each picture's width, however far the screens overlap. They go at the end, because the game remembers what was eaten by its place in this list.
        foreach (IGrouping<float, Vector2> row in room.cameraPositions.GroupBy(c => c.y))
        for (float x = row.Min(c => c.x); x <= row.Max(c => c.x) + 1f; x += 1360f)
        {
            var camera = new Vector2(x, row.Key);
            var snow = new PlacedObject(PlacedObject.Type.SnowSource, null) { pos = camera + new Vector2(700f, 400f), save = false };
            if (snow.data is not PlacedObject.SnowSourceData data) continue;
            data.handlePos = new Vector2(1000f, 0f);
            data.shape = PlacedObject.SnowSourceData.Shape.Radial;
            data.intensity = deep ? 0.9f : 0.45f;
            data.noisiness = deep ? 0.2f : 0.5f;
            room.roomSettings.placedObjects.Add(snow);
        }
    }

    // The game only knows Saint's cold. Take back whatever part of this step is too much for here.
    // It only hardens creatures against the cold in Saint's own world, so without this the locals would freeze at home.
    private static void Creature_HypothermiaUpdate(On.Creature.orig_HypothermiaUpdate orig, Creature self)
    {
        orig(self);
        if (self.HypothermiaGain > 0f && In(self.room) is > 0f and float cold) self.Hypothermia -= self.HypothermiaGain * (1f - (self is Player ? cold : 0f));
    }

    private static void Lizard_FollowConnection(On.Lizard.orig_FollowConnection orig, Lizard self, float runSpeed)
    {
        if ((self.Template.type == CreatureTemplate.Type.GreenLizard || self.Template.type == CreatureTemplate.Type.PinkLizard) && In(self.room) > 0f) runSpeed *= Sluggish;
        orig(self, runSpeed);
    }

    private static int RainCycle_GetDesiredCycleLength(On.RainCycle.orig_GetDesiredCycleLength orig, RainCycle self)
    {
        int length = orig(self);
        return Future.Of(self.world?.game) is Tower tower ? (int)(length * Future.DayLength(tower)) : length;
    }
}
