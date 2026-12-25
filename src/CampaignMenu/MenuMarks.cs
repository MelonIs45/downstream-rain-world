using Menu;

namespace Downstream.CampaignMenu;

/// <summary>
/// The mark above our slugcats and the neuron glow behind them in the campaign menu, for a save that has them.
/// The game adds the glow itself for its own pictures. SlugBase shows ours, but leaves the glow out.
/// </summary>
internal static class MenuMarks
{
    public static void Apply()
    {
        On.Menu.SlugcatSelectMenu.SlugcatPage.AddImage += SlugcatPage_AddImage;
    }

    private static void SlugcatPage_AddImage(On.Menu.SlugcatSelectMenu.SlugcatPage.orig_AddImage orig, SlugcatSelectMenu.SlugcatPage self, bool ascended)
    {
        orig(self, ascended);
        if ((self.slugcatNumber != Slugcats.Forebear && self.slugcatNumber != Slugcats.Heir) || self.glowSpriteA != null) return;

        // The game paints the mark in a very pale version of their colour, which can't be seen against the Heir's bright sky.
        if (self.slugcatNumber == Slugcats.Heir && self.markSquare != null) self.markSquare.color = self.effectColor;

        // The slugcat's own layer is named after them. There are no layers when the game is set to flat pictures.
        MenuDepthIllustration? slugcat = self.slugcatImage.depthIllustrations.Find(layer => layer.fileName.EndsWith("forebear") || layer.fileName.EndsWith("heir"));
        if (slugcat == null) return;
        self.AddGlow();
        self.glowSpriteB?.MoveBehindOtherNode(slugcat.sprite);
        self.glowSpriteA?.MoveBehindOtherNode(slugcat.sprite);
    }
}
