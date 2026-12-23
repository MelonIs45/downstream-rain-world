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

    public static void Apply()
    {
        On.SaveState.LoadGame += SaveState_LoadGame;
    }

    // Runs for new saves as well as existing ones.
    private static void SaveState_LoadGame(On.SaveState.orig_LoadGame orig, SaveState self, string str, RainWorldGame game)
    {
        orig(self, str, game);

        if (self.saveStateNumber == Slugcats.Forebear)
        {
            self.currentTimelinePosition = Forebear;
        }
        else if (self.saveStateNumber == Slugcats.Heir)
        {
            ForebearHistory? history = HistoryStore.Inherit(self.progression.rainWorld, self);
            Tower tower = history?.Tower ?? Tower.West;
            self.currentTimelinePosition = tower == Tower.East ? HeirEast : HeirWest;
            self.denPosition = TowerRooms.Start(self.denPosition, tower);
        }
    }
}
