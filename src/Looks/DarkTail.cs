using System.Runtime.CompilerServices;
using UnityEngine;

namespace Downstream.Looks;

/// <summary>Both slugcats' tails get darker towards the tip. The game's own tail has one colour, so a copy with a fade goes on top.</summary>
internal static class DarkTail
{
    private static readonly Color Dust = new(0.13f, 0.12f, 0.15f);

    // Where the game keeps the body and the tail among a slugcat's sprites, and the points of the tail where the fade starts and ends.
    private const int Body = 0, Tail = 2;
    private const float FadeFrom = 4f, FadeTo = 11f;

    private static readonly ConditionalWeakTable<RoomCamera.SpriteLeaser, TriangleMesh> copies = new();

    public static void Apply()
    {
        On.PlayerGraphics.DrawSprites += PlayerGraphics_DrawSprites;
        On.RoomCamera.SpriteLeaser.RemoveAllSpritesFromContainer += SpriteLeaser_RemoveAllSpritesFromContainer;
    }

    /// <summary>
    /// The dark version of whatever colour was just painted on the slugcat.
    /// That way starving, cold, poison and the Heir's fullness show in it too, and so does a colour the player picked.
    /// </summary>
    public static Color Of(RoomCamera.SpriteLeaser sLeaser) => Of(sLeaser.sprites[Body].color);

    public static Color Of(Color fur) => Color.Lerp(fur, Dust, 0.55f);

    private static void PlayerGraphics_DrawSprites(On.PlayerGraphics.orig_DrawSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        orig(self, sLeaser, rCam, timeStacker, camPos);
        SlugcatStats.Name who = self.player.SlugCatClass;
        if ((who != Slugcats.Forebear && who != Slugcats.Heir) || sLeaser.deleteMeNextFrame) return;

        var tail = (TriangleMesh)sLeaser.sprites[Tail];
        TriangleMesh copy = copies.GetValue(sLeaser, _ => new TriangleMesh("Futile_White", tail.triangles, true));
        Attach(copy, tail);
        copy.MoveInFrontOfOtherNode(tail);
        copy.isVisible = tail.isVisible;
        Color fur = sLeaser.sprites[Body].color, dark = Of(sLeaser);
        for (int i = 0; i < tail.vertices.Length; i++)
        {
            copy.MoveVertice(i, tail.vertices[i]);
            copy.verticeColors[i] = Color.Lerp(fur, dark, Mathf.InverseLerp(FadeFrom, FadeTo, i));
        }
    }

    /// <summary>Puts something extra in the layer a part of the slugcat is in. The game moves them between layers now and then.</summary>
    public static void Attach(FNode extra, FNode part)
    {
        if (extra.container == part.container || part.container == null) return;
        extra.RemoveFromContainer();
        part.container.AddChild(extra);
    }

    // Both when the slugcat is gone from the camera and when it changes layers. Drawing it again puts the copy back.
    private static void SpriteLeaser_RemoveAllSpritesFromContainer(On.RoomCamera.SpriteLeaser.orig_RemoveAllSpritesFromContainer orig, RoomCamera.SpriteLeaser self)
    {
        orig(self);
        if (copies.TryGetValue(self, out TriangleMesh copy)) copy.RemoveFromContainer();
    }
}
