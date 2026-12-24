using System.Collections.Generic;
using Downstream.History;
using Downstream.Towers;

namespace Downstream.Eras;

/// <summary>
/// Picks which version of the world each save uses. Room settings, creatures and connections can
/// all differ by timeline. Each value matches the "id" in its file under mod/slugbase/timelines.
/// </summary>
internal static class Era
{
    public static readonly SlugcatStats.Timeline Forebear = new("DownstreamForebear");
    public static readonly SlugcatStats.Timeline HeirWest = new("DownstreamHeirWest");
    public static readonly SlugcatStats.Timeline HeirEast = new("DownstreamHeirEast");

    /// <summary>
    /// The number each new campaign began with. The game saves nothing until the first sleep and starts again from scratch
    /// after every death before it, which would roll a new number, and with it a new key.
    /// </summary>
    private static readonly Dictionary<SlugcatStats.Name, int> Seeds = new();

    public static void Apply()
    {
        On.SaveState.LoadGame += SaveState_LoadGame;
        On.PlayerProgression.WipeSaveState += PlayerProgression_WipeSaveState;
    }

    // The campaign menu always does this for a new game, and dying never does.
    private static void PlayerProgression_WipeSaveState(On.PlayerProgression.orig_WipeSaveState orig, PlayerProgression self, SlugcatStats.Name saveStateNumber)
    {
        Seeds.Remove(saveStateNumber);
        orig(self, saveStateNumber);
    }

    // Runs for new saves, which have nothing to read yet, as well as existing ones.
    private static void SaveState_LoadGame(On.SaveState.orig_LoadGame orig, SaveState self, string str, RainWorldGame game)
    {
        orig(self, str, game);
        bool isNew = string.IsNullOrEmpty(str);
        if (isNew && (self.saveStateNumber == Slugcats.Forebear || self.saveStateNumber == Slugcats.Heir))
        {
            if (Seeds.TryGetValue(self.saveStateNumber, out int seed)) self.seed = seed;
            else Seeds[self.saveStateNumber] = self.seed;
        }

        if (self.saveStateNumber == Slugcats.Forebear)
        {
            self.currentTimelinePosition = Forebear;
        }
        else if (self.saveStateNumber == Slugcats.Heir)
        {
            ForebearHistory? history = isNew ? HistoryStore.Inherit(self.progression.rainWorld, self) : HistoryStore.Inherited(self);
            Tower tower = history?.Tower ?? Tower.West;
            self.currentTimelinePosition = tower == Tower.East ? HeirEast : HeirWest;
            self.denPosition = TowerRooms.Start(self.denPosition, tower);
        }
    }
}
