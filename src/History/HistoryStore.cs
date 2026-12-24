using Downstream.Gate;
using SlugBase.SaveData;

namespace Downstream.History;

/// <summary>
/// The three places a history lives:
/// 1. Recording: in the Forebear's own save, so dying or quitting undoes it like anything else.
/// 2. Locked: shared by the save slot, once he reaches a tower.
/// 3. Inherited: the Heir's own copy, so a later Forebear can't change his world partway down.
/// </summary>
internal static class HistoryStore
{
    // SlugBase matches keys by how they start, so no key may begin with another one.
    private const string RecordingKey = "downstream_recording";
    private const string LockedKey = "downstream_locked_history";
    private const string InheritedKey = "downstream_inherited";

    public static ForebearHistory Recording(SaveState forebear)
    {
        var data = forebear.miscWorldSaveData.GetSlugBaseData();
        if (data.TryGet(RecordingKey, out ForebearHistory? history) && history != null) return history;

        history = new ForebearHistory();
        data.Set(RecordingKey, history);
        return history;
    }

    public static ForebearHistory? Locked(RainWorld rainWorld)
    {
        var data = rainWorld.progression?.miscProgressionData;
        return data != null && data.GetSlugBaseData().TryGet(LockedKey, out ForebearHistory? history) ? history : null;
    }

    public static ForebearHistory? Inherited(SaveState heir) =>
        heir.deathPersistentSaveData.GetSlugBaseData().TryGet(InheritedKey, out ForebearHistory? history) ? history : null;

    /// <summary>Copies the running Forebear's history to the save slot, and unlocks the Heir.</summary>
    /// <returns>False if the game refused to save.</returns>
    public static bool Lock(RainWorldGame game, Tower tower)
    {
        RainWorld rainWorld = game.rainWorld;
        SaveState forebear = game.GetStorySession.saveState;
        // Shelters are otherwise only recorded when he sleeps or leaves the region.
        StashKeeper.Record(forebear, game.world);

        ForebearHistory history = Recording(forebear).Copy();
        history.Tower = tower;
        history.Key = KeyPattern.For(forebear);
        history.Ropes = PlacedRopes.In(forebear).Ropes.ConvertAll(r => r.Copy());
        history.Scavengers = ScavengerStanding.Read(game);
        rainWorld.progression.miscProgressionData.GetSlugBaseData().Set(LockedKey, history);
        return SlotProgress.SetForebearFinished(rainWorld, true);
    }

    /// <summary>
    /// Gives a new Heir his copy. Only for a campaign that has never been saved:
    /// one that began without a history goes on without it, whatever is locked later.
    /// </summary>
    public static ForebearHistory? Inherit(RainWorld rainWorld, SaveState heir)
    {
        ForebearHistory? history = Inherited(heir);
        if (history != null) return history;

        history = Locked(rainWorld)?.Copy();
        if (history != null) heir.deathPersistentSaveData.GetSlugBaseData().Set(InheritedKey, history);
        return history;
    }
}
