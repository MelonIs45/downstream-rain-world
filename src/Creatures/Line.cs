using System.Collections.Generic;
using Downstream.Gear;
using RWCustom;
using UnityEngine;

namespace Downstream.Creatures;

/// <summary>Something a linewalker can eat: a rope someone hung, or a long straight pole. It sits at the top, or anywhere along a level one.</summary>
internal sealed class Line
{
    /// <summary>The rope, or null if it is a pole.</summary>
    public readonly HangingRope? Rope;

    /// <summary>The top of an upright one, or the left end of a level one.</summary>
    private readonly IntVector2 from;
    private readonly int length;
    private readonly bool upright;

    /// <summary>Where it sits to eat.</summary>
    public readonly IntVector2 Seat;

    public Line(HangingRope rope)
    {
        Rope = rope;
        from = Seat = rope.Tile;
        upright = true;
    }

    private Line(IntVector2 from, int length, bool upright)
    {
        this.from = from;
        this.length = length;
        this.upright = upright;
        Seat = upright ? new IntVector2(from.x, from.y - 1) : new IntVector2(from.x + length / 2, from.y);
    }

    public bool Gone => Rope is { slatedForDeletetion: true };

    /// <summary>He is holding on to it, or standing on it.</summary>
    public bool Holds(Player player)
    {
        if (player.dead || player.inShortcut) return false;
        if (Rope != null) return player.animation == Player.AnimationIndex.VineGrab && player.vinePos?.vine == Rope;
        if (player.bodyMode != Player.BodyModeIndex.ClimbingOnBeam) return false;
        return Has(player.room.GetTilePosition(player.bodyChunks[0].pos)) || Has(player.room.GetTilePosition(player.bodyChunks[1].pos));
    }

    private bool Has(IntVector2 tile) => upright
        ? tile.x == from.x && tile.y <= from.y && tile.y > from.y - length
        : tile.y == from.y && tile.x >= from.x && tile.x < from.x + length;

    /// <summary>Every pole in a room that is long enough. They can carry on into the rock, where nothing can reach them, so that part doesn't count.</summary>
    public static List<Line> Poles(Room room)
    {
        var found = new List<Line>();
        for (int x = 0; x < room.TileWidth; x++)
        {
            int run = 0;
            for (int y = 0; y <= room.TileHeight; y++)
            {
                if (y < room.TileHeight && room.GetTile(x, y) is { Solid: false, verticalBeam: true }) run++;
                else
                {
                    if (run >= Dinner.Shortest) found.Add(new Line(new IntVector2(x, y - 1), run, true));
                    run = 0;
                }
            }
        }
        for (int y = 0; y < room.TileHeight; y++)
        {
            int run = 0;
            for (int x = 0; x <= room.TileWidth; x++)
            {
                if (x < room.TileWidth && room.GetTile(x, y) is { Solid: false, horizontalBeam: true }) run++;
                else
                {
                    if (run >= Dinner.Shortest) found.Add(new Line(new IntVector2(x - run, y), run, false));
                    run = 0;
                }
            }
        }
        return found;
    }
}
