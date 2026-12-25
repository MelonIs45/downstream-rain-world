using Downstream.History;
using RWCustom;
using UnityEngine;

namespace Downstream.Gear;

/// <summary>Remembers where ropes hang, and puts them back when a room loads.</summary>
internal static class RopeStore
{
    /// <summary>One screen, the longest a rope can be. In tiles.</summary>
    public const int MaxLength = 38;
    private const int MinLength = 3;

    /// <summary>Records and hangs a fresh rope.</summary>
    /// <param name="tile">The open tile just below or beside whatever the hook bit into.</param>
    /// <returns>False if there is no room for a rope to hang there.</returns>
    public static bool Hang(Room room, IntVector2 tile, IntVector2 towardAnchor)
    {
        if (!room.IsPositionInsideBoundries(tile) || room.GetTile(tile).Solid || !room.GetTile(tile + towardAnchor).Solid) return false;
        int length = LengthBelow(room, tile);
        if (length < MinLength) return false;

        if (room.game.IsStorySession)
        {
            PlacedRopes.In(room.game.GetStorySession.saveState)
                .Add(new WallRope { Room = room.abstractRoom.name, X = tile.x, Y = tile.y, WallX = towardAnchor.x, WallY = towardAnchor.y });
        }
        room.AddObject(new HangingRope(room, tile, Anchor(room, tile, towardAnchor), length, false));
        return true;
    }

    /// <summary>Forgets a rope that has been eaten. If he dies before he next sleeps, it is back.</summary>
    public static void TakeDown(Room room, HangingRope rope)
    {
        if (!room.game.IsStorySession) return;
        PlacedRopes.In(room.game.GetStorySession.saveState).Ropes.RemoveAll(r => r.IsAt(room.abstractRoom.name, rope.Tile.x, rope.Tile.y));
    }

    public static void HangRopesIn(Room room)
    {
        if (room.game is not { IsStorySession: true } game) return;
        SaveState save = game.GetStorySession.saveState;

        foreach (WallRope rope in PlacedRopes.In(save).Ropes) TryHang(room, rope, false);
        if (game.StoryCharacter == Slugcats.Heir && HistoryStore.Inherited(save) is ForebearHistory history)
            foreach (WallRope rope in history.Ropes) TryHang(room, rope, true);
    }

    private static void TryHang(Room room, WallRope rope, bool overgrown)
    {
        var tile = new IntVector2(rope.X, rope.Y);
        var wall = new IntVector2(rope.WallX, rope.WallY);
        if (!rope.IsAt(room.abstractRoom.name, rope.X, rope.Y) || !room.IsPositionInsideBoundries(tile)) return;

        // Skip it if the room has changed and there is no longer anything to hang from.
        if (room.GetTile(tile).Solid || !room.GetTile(tile + wall).Solid) return;
        room.AddObject(new HangingRope(room, tile, Anchor(room, tile, wall), LengthBelow(room, tile), overgrown));
    }

    private static Vector2 Anchor(Room room, IntVector2 tile, IntVector2 towardAnchor)
    {
        // Ropes on a side wall hang a little way out, so there is room to climb.
        Vector2 middle = room.MiddleOfTile(tile);
        return towardAnchor.y != 0 ? middle + new Vector2(0f, 10f * towardAnchor.y) : middle + new Vector2(4f * towardAnchor.x, 0f);
    }

    /// <summary>Down to the first solid tile, or one screen.</summary>
    private static int LengthBelow(Room room, IntVector2 tile)
    {
        int length = 0;
        while (length < MaxLength && tile.y - length - 1 >= 0 && !room.GetTile(tile.x, tile.y - length - 1).Solid) length++;
        return length;
    }
}
