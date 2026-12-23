using Menu;
using UnityEngine;

namespace Downstream.CampaignMenu;

/// <summary>
/// Until they have art of their own, both slugcats borrow Survivor's campaign menu picture.
/// The game only positions that picture properly for Survivor, so without this it covers the text.
/// </summary>
internal static class StandInArt
{
    public static void Apply()
    {
        On.Menu.SlugcatSelectMenu.SlugcatPage.AddImage += SlugcatPage_AddImage;
    }

    private static void SlugcatPage_AddImage(On.Menu.SlugcatSelectMenu.SlugcatPage.orig_AddImage orig, SlugcatSelectMenu.SlugcatPage self, bool ascended)
    {
        orig(self, ascended);

        bool ours = self.slugcatNumber == Slugcats.Forebear || self.slugcatNumber == Slugcats.Heir;
        if (!ours || self.slugcatImage?.sceneID != MenuScene.SceneID.Slugcat_White) return;

        // Survivor's own values, from SlugcatPage.AddImage.
        self.sceneOffset += new Vector2(-10f, 100f);
        self.slugcatDepth = 3.1f;
        self.markOffset = new Vector2(-15f, -2f);
        self.glowOffset = new Vector2(-30f, -50f);
    }
}
