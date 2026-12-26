using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Downstream.Heir;

/// <summary>Gives the Heir the Saint's shaggy fur, and brightens it from rust to amber as he fills up.</summary>
internal static class HeirFur
{
    // The empty colour is "color" in mod/slugbase/heir.json.
    private static readonly Color FullColor = new(1f, 0.706f, 0.18f);

    /// <summary>An empty-to-full change takes 2 seconds, at 40 updates a second.</summary>
    private const float FadePerTick = 1f / 80f;

    private sealed class Shown { public float Fullness = -1f; }

    // What the fur is fading through, per slugcat, and what was last painted, per camera.
    private static readonly ConditionalWeakTable<Player, Shown> fading = new();
    private static readonly ConditionalWeakTable<RoomCamera.SpriteLeaser, Shown> painted = new();

    private const int HeadSprite = 3;
    /// <summary>The shaggy picture for each smooth head the game picks.</summary>
    private static readonly Dictionary<string, string> shaggy = new();

    // Set while the game is asking for one particular Heir's colour.
    private static Player? asking;

    public static void Apply()
    {
        On.PlayerGraphics.Update += PlayerGraphics_Update;
        On.PlayerGraphics.DrawSprites += PlayerGraphics_DrawSprites;
        On.PlayerGraphics.ApplyPalette += PlayerGraphics_ApplyPalette;
        On.PlayerGraphics.SlugcatColor += PlayerGraphics_SlugcatColor;
        On.Player.ShortCutColor += Player_ShortCutColor;
    }

    private static float ShownFullness(Player player)
    {
        Shown shown = fading.GetOrCreateValue(player);
        if (shown.Fullness < 0f) shown.Fullness = HeirSpeed.FullnessOf(player);
        return shown.Fullness;
    }

    private static void PlayerGraphics_Update(On.PlayerGraphics.orig_Update orig, PlayerGraphics self)
    {
        if (!HeirSpeed.IsHeir(self.player))
        {
            orig(self);
            return;
        }

        // His glow takes its colour from in here.
        asking = self.player;
        try { orig(self); }
        finally { asking = null; }

        float current = ShownFullness(self.player);
        fading.GetOrCreateValue(self.player).Fullness =
            Mathf.MoveTowards(current, HeirSpeed.FullnessOf(self.player), FadePerTick);
    }

    private static void PlayerGraphics_DrawSprites(On.PlayerGraphics.orig_DrawSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        // The game only repaints a slugcat when it has to, so ask for it while the colour is changing.
        if (HeirSpeed.IsHeir(self.player)
            && !sLeaser.deleteMeNextFrame
            && painted.GetOrCreateValue(sLeaser).Fullness != ShownFullness(self.player))
        {
            self.ApplyPalette(sLeaser, rCam, rCam.currentPalette);
        }
        orig(self, sLeaser, rCam, timeStacker, camPos);
        if (HeirSpeed.IsHeir(self.player) && !sLeaser.deleteMeNextFrame) Ruffle(sLeaser.sprites[HeadSprite]);
    }

    /// <summary>
    /// The Saint's fur is all in the head: the same 18 pictures under another letter. The game only loads them with Downpour or The Watcher, so without either he stays smooth.
    /// The game picks the head again every frame, and any other head (a pup's, or another mod's) is left alone.
    /// </summary>
    private static void Ruffle(FSprite head)
    {
        string smooth = head.element.name;
        if (!smooth.StartsWith("HeadA", System.StringComparison.Ordinal)) return;
        if (!shaggy.TryGetValue(smooth, out string fur)) shaggy[smooth] = fur = "HeadB" + smooth.Substring("HeadA".Length);
        if (Futile.atlasManager.DoesContainElementWithName(fur)) head.element = Futile.atlasManager.GetElementWithName(fur);
    }

    private static void PlayerGraphics_ApplyPalette(On.PlayerGraphics.orig_ApplyPalette orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        if (!HeirSpeed.IsHeir(self.player))
        {
            orig(self, sLeaser, rCam, palette);
            return;
        }

        painted.GetOrCreateValue(sLeaser).Fullness = ShownFullness(self.player);
        asking = self.player;
        try { orig(self, sLeaser, rCam, palette); }
        finally { asking = null; }
    }

    private static Color Player_ShortCutColor(On.Player.orig_ShortCutColor orig, Player self)
    {
        if (!HeirSpeed.IsHeir(self)) return orig(self);

        asking = self;
        try { return orig(self); }
        finally { asking = null; }
    }

    // Changing the colour here keeps the game's own starving, cold and poison tints on top of it.
    private static Color PlayerGraphics_SlugcatColor(On.PlayerGraphics.orig_SlugcatColor orig, SlugcatStats.Name i)
    {
        Color color = orig(i);
        if (asking == null) return color;

        // A colour the player picked for themselves wins.
        if (color != PlayerGraphics.DefaultSlugcatColor(Slugcats.Heir)) return color;

        return Color.Lerp(color, FullColor, ShownFullness(asking));
    }
}
