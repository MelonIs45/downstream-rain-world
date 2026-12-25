using System;
using MonoMod.RuntimeDetour;
using MoreSlugcats;

namespace Downstream.Screens;

/// <summary>
/// Above the clouds the rain can't reach the Forebear, so the cycle timer turns to empty circles, as it does at the top of the original wall.
/// The game draws it. This only tells it where. The time itself still runs.
/// </summary>
internal static class HighTimer
{
    private static Hook? hides;

    public static void Apply() =>
        hides ??= new Hook(typeof(RainCycle).GetProperty(nameof(RainCycle.RegionHidesTimer))!.GetGetMethod(), new Func<Func<RainCycle, bool>, RainCycle, bool>(RainCycle_RegionHidesTimer));

    private static bool RainCycle_RegionHidesTimer(Func<RainCycle, bool> orig, RainCycle self)
    {
        if (orig(self)) return true;
        // The game's own setting for this comes with Remix, and turns it off everywhere. The weather up there can still kill the Heir.
        if (!ModManager.MMF || !MMF.cfgHideRainMeterNoThreat.Value || !self.world.game.IsStorySession || self.world.game.StoryCharacter != Slugcats.Forebear) return false;
        return AboveTheClouds(self.world.game.cameras[0].room?.abstractRoom.name);
    }

    /// <summary>All of the Twin Spires with the ways into them, and the tops of both walls. No rain falls in any of these.</summary>
    public static bool AboveTheClouds(string? room)
    {
        if (room == null) return false;
        string name = room.ToUpperInvariant();
        return name.StartsWith("DSPR_") || name is "GATE_DEWL_DSPR" or "GATE_DSPR_DWWL" || name.StartsWith("DEWL_E") || name.StartsWith("DWWL_E");
    }
}
