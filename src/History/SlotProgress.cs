using SlugBase.SaveData;

namespace Downstream.History;

/// <summary>
/// Data shared by every campaign in one save slot. Deleting a campaign doesn't clear it,
/// so the Heir can rely on it after the Forebear's save is gone.
/// </summary>
internal static class SlotProgress
{
    private const string ForebearFinishedKey = "downstream_forebear_finished";

    public static bool IsForebearFinished(RainWorld rainWorld)
    {
        var data = rainWorld.progression?.miscProgressionData;
        return data != null
            && data.GetSlugBaseData().TryGet(ForebearFinishedKey, out bool finished)
            && finished;
    }

    /// <returns>False if the game refused to save, for example because the mod list changed.</returns>
    public static bool SetForebearFinished(RainWorld rainWorld, bool finished)
    {
        rainWorld.progression.miscProgressionData.GetSlugBaseData().Set(ForebearFinishedKey, finished);
        // With the maps, as when he dies. Without them the game forgets the shelters he found this cycle.
        return rainWorld.progression.SaveProgression(saveMaps: true, saveMiscProg: true);
    }
}
