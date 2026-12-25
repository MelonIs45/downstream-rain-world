using Menu;

namespace Downstream.History;

/// <summary>Keeps the Heir locked until the Forebear has reached a tower.</summary>
internal static class HeirUnlock
{
    private const string LockedText = "Reach the top of a tower as the Forebear to unlock.";

    /// <summary>Set when the Forebear's story ends, so the next time the campaign menu opens it shows who comes after him.</summary>
    public static bool OpenOnHeir;

    public static void Apply()
    {
        On.SlugcatStats.SlugcatUnlocked += SlugcatStats_SlugcatUnlocked;
        On.Menu.SlugcatSelectMenu.ctor += SlugcatSelectMenu_ctor;
    }

    private static bool SlugcatStats_SlugcatUnlocked(On.SlugcatStats.orig_SlugcatUnlocked orig, SlugcatStats.Name i, RainWorld rainWorld)
    {
        // Downpour's "unlock all campaigns" option is ignored on purpose:
        // the Heir's world is built from a finished Forebear run.
        return i == Slugcats.Heir ? SlotProgress.IsForebearFinished(rainWorld) : orig(i, rainWorld);
    }

    // Runs after every page is built, so it also replaces the description SlugBase fills in.
    private static void SlugcatSelectMenu_ctor(On.Menu.SlugcatSelectMenu.orig_ctor orig, SlugcatSelectMenu self, ProcessManager manager)
    {
        orig(self, manager);

        foreach (var slugcat in self.slugcatPages)
        {
            if (slugcat is SlugcatSelectMenu.SlugcatPageNewGame newGame && newGame.slugcatNumber == Slugcats.Heir
                && !self.SlugcatUnlocked(Slugcats.Heir))
            {
                newGame.infoLabel.text = self.Translate(LockedText);
            }
        }

        // The game does the same after the Hunter's statistics. Choosing a page any earlier doesn't work, because with only one save it always opens on that one.
        int page = OpenOnHeir ? self.indexFromColor(Slugcats.Heir) : -1;
        OpenOnHeir = false;
        if (page < 0) return;
        self.slugcatPageIndex = page;
        self.UpdateSelectedSlugcatInMiscProg();
    }
}
