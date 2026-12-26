using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Downstream.Looks;
using RWCustom;
using UnityEngine;

namespace Downstream.Forebear;

/// <summary>Dresses the Forebear in a scarf of old rope with a loose end that swings, and darkens the hands.</summary>
internal static class ForebearScarf
{
    internal static readonly Color Cord = new(0.87f, 0.80f, 0.63f);
    internal static readonly Color CordShade = new(0.60f, 0.51f, 0.38f);

    /// <summary>How far down from the chest it is tied. The head covers anything higher.</summary>
    internal const float NeckDrop = 6f;
    internal const int EndPoints = 7;
    internal const float EndLink = 3.6f;

    // Where the game keeps each part of a slugcat among its sprites.
    private const int Body = 0, Hips = 1, Head = 3, LeftArm = 5, RightHand = 8;

    /// <summary>The loose end, and which side it hangs on: -1 to 1, so that it comes round when they turn instead of jumping across.</summary>
    private sealed class LooseEnd
    {
        public Vector2[]? Pos;
        public Vector2[] Last = new Vector2[EndPoints];
        public float Side, LastSide;
    }

    /// <summary>Everything drawn on top of one slugcat for one camera.</summary>
    private sealed class Dress
    {
        public readonly List<FSprite> Strands = new();
        public int Used;
    }

    private static readonly ConditionalWeakTable<PlayerGraphics, LooseEnd> ends = new();
    private static readonly ConditionalWeakTable<RoomCamera.SpriteLeaser, Dress> dresses = new();

    public static void Apply()
    {
        On.PlayerGraphics.Update += PlayerGraphics_Update;
        On.PlayerGraphics.DrawSprites += PlayerGraphics_DrawSprites;
        On.RoomCamera.SpriteLeaser.RemoveAllSpritesFromContainer += SpriteLeaser_RemoveAllSpritesFromContainer;
    }

    private static bool Wears(PlayerGraphics graphics) => graphics.player.SlugCatClass == Slugcats.Forebear;

    private static void PlayerGraphics_Update(On.PlayerGraphics.orig_Update orig, PlayerGraphics self)
    {
        orig(self);
        if (Wears(self) && self.player.room != null) Swing(self.player, ends.GetOrCreateValue(self));
    }

    private static void Swing(Player player, LooseEnd end)
    {
        Vector2 chest = player.bodyChunks[0].pos, up = (chest - player.bodyChunks[1].pos).normalized;
        end.LastSide = end.Side;
        end.Side = end.Side == 0f ? player.flipDirection : Mathf.MoveTowards(end.Side, player.flipDirection, 0.25f);
        Vector2 tie = Knot(chest, up, end.Side);

        if (end.Pos == null || !Custom.DistLess(end.Pos[0], tie, 60f))
        {
            // New, or somewhere else altogether, such as out of a pipe.
            end.Pos = new Vector2[EndPoints];
            for (int i = 0; i < EndPoints; i++) end.Pos[i] = end.Last[i] = tie + Vector2.down * i * EndLink;
        }

        float water = player.mainBodyChunk.submersion;
        Vector2 weight = Vector2.down * 0.7f * player.EffectiveRoomGravity * (1f - 0.85f * water);
        for (int i = 1; i < EndPoints; i++)
        {
            Vector2 moved = (end.Pos[i] - end.Last[i]) * Mathf.Lerp(0.88f, 0.75f, water);
            end.Last[i] = end.Pos[i];
            end.Pos[i] += moved + weight;
        }
        end.Last[0] = end.Pos[0];
        end.Pos[0] = tie;

        for (int pass = 0; pass < 6; pass++)
            for (int i = 1; i < EndPoints; i++)
            {
                Vector2 between = end.Pos[i] - end.Pos[i - 1];
                float distance = between.magnitude;
                if (distance <= EndLink) continue;
                Vector2 pull = between / distance * (distance - EndLink);
                if (i == 1) { end.Pos[i] -= pull; continue; }
                end.Pos[i] -= pull * 0.5f;
                end.Pos[i - 1] += pull * 0.5f;
            }

        // Lie on the ground instead of hanging through it.
        for (int i = 1; i < EndPoints; i++)
        {
            Room.Tile tile = player.room.GetTile(end.Pos[i]);
            if (!tile.Solid || player.room.GetTile(end.Pos[i] + new Vector2(0f, 20f)).Solid) continue;
            end.Pos[i].y = player.room.MiddleOfTile(end.Pos[i]).y + 11f;
        }
    }

    internal static Vector2 Knot(Vector2 chest, Vector2 up, float side) => chest - up * NeckDrop - Across(up) * 5.5f * side;

    internal static Vector2 Across(Vector2 up) => new(up.y, -up.x);

    private static void PlayerGraphics_DrawSprites(On.PlayerGraphics.orig_DrawSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        orig(self, sLeaser, rCam, timeStacker, camPos);
        if (!Wears(self) || sLeaser.deleteMeNextFrame) return;

        Dress dress = dresses.GetOrCreateValue(sLeaser);
        Color dark = DarkTail.Of(sLeaser);
        for (int i = LeftArm; i <= RightHand; i++) sLeaser.sprites[i].color = dark;

        dress.Used = 0;
        if (sLeaser.sprites[Body].isVisible && ends.TryGetValue(self, out LooseEnd end) && end.Pos != null)
            DrawRope(self, sLeaser, dress, end, timeStacker, camPos);
        for (int i = dress.Used; i < dress.Strands.Count; i++) dress.Strands[i].isVisible = false;
    }

    private static void DrawRope(PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, Dress dress, LooseEnd end, float timeStacker, Vector2 camPos)
    {
        BodyChunk[] chunks = self.player.bodyChunks;
        // The drawn body is a little off from the real one when breathing or curled up, and the scarf has to stay on it.
        Vector2 chest = sLeaser.sprites[Body].GetPosition();
        Vector2 hips = Vector2.Lerp(chunks[1].lastPos, chunks[1].pos, timeStacker) - camPos;
        Vector2 up = (chest - hips).normalized, across = Across(up);
        float side = Mathf.Lerp(end.LastSide, end.Side, timeStacker);

        // Three turns, a little lower at the back. The last one drawn is on top.
        Vector2 neck = chest - up * NeckDrop;
        for (int turn = 0; turn < 3; turn++)
        {
            Vector2 at = neck + up * (turn * 1.8f - 2f);
            float half = 6.6f - 0.2f * turn;
            Strand(sLeaser, dress, at - across * half * side - up * 0.5f, at + across * half * side + up * 0.5f, 1.9f, turn == 1 ? Cord : CordShade, Head);
        }

        Vector2 Point(int i) => Vector2.Lerp(end.Last[i], end.Pos![i], timeStacker) - camPos;
        Vector2 from = Knot(chest, up, side);
        for (int i = 1; i < EndPoints; i++)
        {
            Vector2 to = Point(i);
            Strand(sLeaser, dress, from, to, 1.7f, Cord, LeftArm);
            from = to;
        }
        Vector2 way = (from - Point(EndPoints - 2)).normalized, apart = Custom.PerpendicularVector(way) * 1.8f;
        Strand(sLeaser, dress, from, from + way * 3f + apart, 1f, CordShade, LeftArm);
        Strand(sLeaser, dress, from, from + way * 3f - apart, 1f, Cord, LeftArm);
    }

    /// <summary>One straight piece of rope, just behind another part of the slugcat.</summary>
    private static void Strand(RoomCamera.SpriteLeaser sLeaser, Dress dress, Vector2 from, Vector2 to, float width, Color color, int behind)
    {
        if (dress.Used == dress.Strands.Count) dress.Strands.Add(new FSprite("pixel"));
        FSprite strand = dress.Strands[dress.Used++];
        DarkTail.Attach(strand, sLeaser.sprites[Hips]);
        strand.MoveBehindOtherNode(sLeaser.sprites[behind]);
        Stretch(strand, from, to, width, color);
        strand.alpha = sLeaser.sprites[Body].alpha;
        strand.isVisible = true;
    }

    internal static void Stretch(FSprite strand, Vector2 from, Vector2 to, float width, Color color)
    {
        strand.SetPosition((from + to) / 2f);
        strand.scaleX = width;
        strand.scaleY = Vector2.Distance(from, to) + 0.6f;
        strand.rotation = Custom.AimFromOneVectorToAnother(from, to);
        strand.color = color;
    }

    // Both when the slugcat is gone from the camera and when it changes layers. Drawing it again puts everything back.
    private static void SpriteLeaser_RemoveAllSpritesFromContainer(On.RoomCamera.SpriteLeaser.orig_RemoveAllSpritesFromContainer orig, RoomCamera.SpriteLeaser self)
    {
        orig(self);
        if (!dresses.TryGetValue(self, out Dress dress)) return;
        foreach (FSprite strand in dress.Strands) strand.RemoveFromContainer();
    }
}
