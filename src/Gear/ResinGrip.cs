using System;
using System.Runtime.CompilerServices;
using RWCustom;
using UnityEngine;

namespace Downstream.Gear;

/// <summary>
/// Holds a slugcat to a wall. He can throw or eat with a free hand while he hangs there.
/// Jump leaps straight up the wall, jump and away kicks off it, and down lets go.
/// </summary>
internal sealed class ResinGrip
{
    private static readonly ConditionalWeakTable<Player, ResinGrip> Grips = new();

    private readonly Room room;
    private readonly Vector2 at;
    private readonly int wall;
    private readonly ResinMark mark;
    private int left = Resin.HoldTime;

    private ResinGrip(Room room, Vector2 at, int wall, ResinMark mark)
    {
        this.room = room;
        this.at = at;
        this.wall = wall;
        this.mark = mark;
    }

    public static void Apply() => On.Player.MovementUpdate += Player_MovementUpdate;

    /// <summary>What throwing the resin does.</summary>
    /// <returns>False if there is no wall to stick to, so it should be tossed instead.</returns>
    public static bool Use(Player player, int grasp, bool eu)
    {
        if (player.room is not Room room || player.grasps[grasp]?.grabbed is not ClingResin resin) return false;
        if (Grips.TryGetValue(player, out ResinGrip? held) && !Resin.CanRenew(held.left))
        {
            // Already stuck. The throw is meant for whatever is in the other hand.
            int other = 1 - grasp;
            if (other < player.grasps.Length && player.grasps[other]?.grabbed is PhysicalObject thing and not ClingResin && player.IsObjectThrowable(thing))
                player.ThrowObject(other, eu);
            return true;
        }

        int wall = FindWall(player);
        if (wall == 0) return false;

        BodyChunk chest = player.bodyChunks[0];
        IntVector2 tile = room.GetTilePosition(chest.pos);
        var at = new Vector2(room.MiddleOfTile(tile).x + wall * (10f - chest.rad), chest.pos.y);
        ResinMark mark = ResinMark.Leave(room, tile, wall);
        Grips.Remove(player);
        Grips.Add(player, new ResinGrip(room, at, wall, mark));

        room.PlaySound(SoundID.Red_Lizard_Spit_Hit_Wall, chest, false, 0.7f, 1.3f);
        for (int i = 0; i < 5; i++)
            room.AddObject(new WaterDrip(at + new Vector2(wall * 8f, 0f), new Vector2(-wall * UnityEngine.Random.Range(0.5f, 3f), UnityEngine.Random.Range(-1f, 3f)), false));
        resin.Spend(player);
        return true;
    }

    /// <summary>Which side the wall he can stick to is on, or 0 if there is none or he doesn't need it.</summary>
    private static int FindWall(Player player)
    {
        if (!player.Consious || player.enteringShortCut.HasValue || player.Submersion > 0.5f) return 0;
        bool inAir = player.bodyMode == Player.BodyModeIndex.Default || player.bodyMode == Player.BodyModeIndex.WallClimb;
        if (!inAir || player.bodyChunks[1].ContactPoint.y < 0 || player.IsTileSolid(1, 0, -1)) return 0;

        // The way he is pushing comes first, then whichever wall he touches, then the way he faces.
        foreach (int side in new[] { player.input[0].x, player.bodyChunks[0].ContactPoint.x, player.flipDirection })
            if (side != 0 && player.IsTileSolid(0, side, 0) && !player.IsTileSolid(0, 0, 0)) return side;
        return 0;
    }

    private static void Player_MovementUpdate(On.Player.orig_MovementUpdate orig, Player self, bool eu)
    {
        if (!Grips.TryGetValue(self, out ResinGrip? grip))
        {
            orig(self, eu);
            return;
        }

        bool held = grip.Holds(self);
        if (held && self.wantToJump > 0)
        {
            held = false;
            grip.Jump(self);
        }
        orig(self, eu);
        // The game's own ledge and pole grabs win, because they are where he was going.
        if (held && (self.animation == Player.AnimationIndex.LedgeGrab || self.bodyMode == Player.BodyModeIndex.ClimbingOnBeam)) held = false;

        if (held) grip.Hold(self);
        else grip.LetGo(self);
    }

    private bool Holds(Player player) =>
        left > 0 && player.room == room && player.Consious && !player.enteringShortCut.HasValue && player.dangerGrasp == null
        && !(player.input[0].y < 0 && player.input[1].y >= 0);

    private void Hold(Player player)
    {
        left--;
        mark.Pull(Resin.Sag(left));
        Vector2 target = at + new Vector2(0f, -Resin.Sag(left));
        Pin(player.bodyChunks[0], target, player.gravity);
        Pin(player.bodyChunks[1], target + new Vector2(0f, -17f), player.gravity);

        // Hands and feet on the wall.
        player.bodyMode = Player.BodyModeIndex.WallClimb;
        player.flipDirection = wall;
        player.standing = true;
        player.canJump = 0;
        player.canWallJump = 0;
    }

    // Eased instead of set, so being shoved or shot at still looks right.
    // A player's gravity already allows for the room's.
    private static void Pin(BodyChunk chunk, Vector2 target, float gravity) =>
        chunk.vel = Vector2.ClampMagnitude((target - chunk.pos) * 0.5f, 6f) + new Vector2(0f, gravity);

    private void Jump(Player player)
    {
        player.wantToJump = 0;
        player.canJump = 0;
        if (player.input[0].x == -wall)
        {
            player.WallJump(-wall);
            return;
        }
        player.canWallJump = 0;
        player.jumpBoost = 0f;
        player.bodyChunks[0].vel = new Vector2(0f, Resin.LeapSpeed);
        player.bodyChunks[1].vel = new Vector2(0f, Resin.LeapSpeed - 1f);
        room.PlaySound(SoundID.Slugcat_Wall_Jump, player.mainBodyChunk, false, 1f, 1f);
    }

    private void LetGo(Player player)
    {
        mark.Pull(0f);
        Grips.Remove(player);
    }

    /// <summary>For tests and the debug console: how long the grip has left, or 0.</summary>
    public static int Left(Player player) => Grips.TryGetValue(player, out ResinGrip? grip) ? Math.Max(0, grip.left) : 0;
}
