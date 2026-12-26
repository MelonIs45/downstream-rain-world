using System;
using System.Collections.Generic;
using HUD;

namespace Downstream.Screens;

/// <summary>
/// A song as a region's name first appears: on coming through a gate, or at the start of a campaign, but not on waking up.
/// They are the game's own, mostly the ones it keeps for the same moment.
/// </summary>
internal static class ArrivalSongs
{
    public static readonly Dictionary<string, (string Song, float Volume)> Songs = new(StringComparer.OrdinalIgnoreCase)
    {
        ["DGUT"] = ("RW_52 - Garbage Worms", 0.28f),
        ["DMID"] = ("RW_14 - All Thats Left", 0.25f),
        ["DSLU"] = ("BM_HI_GATE", 0.3f),
        ["DROT"] = ("BM_SH_CRYPTS", 0.33f),
        ["DWWL"] = ("BM_UW_WALL", 0.32f),
        ["DEWL"] = ("BM_UW_UPPERWALL", 0.32f),
        ["DSPR"] = ("BM_SI_STRUT", 0.34f),
        ["DCAN"] = ("BM_CC_CANOPY", 0.33f),
    };

    public static void Apply() => On.HUD.SubregionTracker.Update += SubregionTracker_Update;

    private static void SubregionTracker_Update(On.HUD.SubregionTracker.orig_Update orig, SubregionTracker self)
    {
        orig(self);
        // The name comes up a moment after this. The game forgets which name it last showed when it changes region.
        if (!self.RegionBump || self.lastShownRegion != 0) return;
        if ((self.textPrompt.hud.owner as Player)?.room is not Room room || room.game is not { IsStorySession: true } game) return;
        if (game.StoryCharacter != Slugcats.Forebear && game.StoryCharacter != Slugcats.Heir) return;
        // The first name after waking comes with the number of the cycle.
        if (self.showCycleNumber && game.manager.menuSetup.startGameCondition == ProcessManager.MenuSetup.StoryGameInitCondition.Load) return;
        if (room.world.region == null || !Songs.TryGetValue(room.world.region.name, out var arrival)) return;
        if (!room.world.rainCycle.MusicAllowed && room.roomSettings.DangerType != RoomRain.DangerType.None) return;

        // With the game's usual rest of 5 cycles before the same song again.
        game.manager.musicPlayer?.GameRequestsSong(new MusicEvent { songName = arrival.Song, volume = arrival.Volume });
    }
}
