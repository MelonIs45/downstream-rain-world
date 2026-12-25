using System;
using static Downstream.RoomBuilder.Slice;

namespace Downstream.RoomBuilder;

/// <summary>Pieces that rooms in every region are built from.</summary>
internal static class Parts
{
    /// <summary>The west future: still deadly, but it takes longer.</summary>
    internal const float LightRain = 0.7f;
    /// <summary>How fast the west side freezes, next to Saint's own world: a little with Still Water standing dead, and hard with her fallen.</summary>
    internal const float Creeping = 0.35f, Deep = 0.6f;

    /// <summary>
    /// For the Forebear, every room mixes the brown of Garbage Wastes with the dusty colours of the West Wall, by how far along the way it is.
    /// For the Heir it is all cold and grey, with light rain, or all wet and green. Either can be cold enough to freeze him.
    /// </summary>
    internal static Look[] Eras(string effects, (int, int) plants, float coldWest = 0, float coldEast = 0) => new Look[]
    {
        new("", 74101, effects, 29, plants, true),
        new("-downstreamheirwest", 13, "Fog-0.3-20-20, Desaturation-0.2-20-20, ", null, plants, true, LightRain, coldWest),
        new("-downstreamheireast", 14, "Fog-0.35-20-20, ", null, plants, true, 1, coldEast),
    };

    /// <summary>Rounds off corners and turns single steps into slopes. Crawlways are cut afterwards, so they keep their shape.</summary>
    internal static Layout Weathered(Layout room, int largest = 4)
    {
        room.Soften(largest);
        room.SmoothSteps();
        return room;
    }

    internal static void Exit(Layout room, string target, int x, int y, int stepX, int stepY) => room.Door(PipeKind.Exit, target, x, y, stepX, stepY);
    internal static void Den(Layout room, int x, int y, int stepX, int stepY) => room.Door(PipeKind.Den, "", x, y, stepX, stepY);

    internal static void Spear(Layout room, int x, int y)
    {
        (x, y) = room.OnGround(x, y);
        room.PlaceSpear(x, y);
    }

    internal static void Gear(Layout room, string type, int x, int y)
    {
        (x, y) = room.OnGround(x, y);
        room.Place("Downstream" + type, x, y);
    }

    /// <summary>A way down out of the room, with a hatch over it so nobody falls in by accident. The floor is its first open row.</summary>
    internal static void Drop(Layout room, string target, int x, int floor)
    {
        room.Carve(x, 4, x, floor - 1).Platform(x, x, floor - 1);
        Exit(room, target, x, 4, 0, -1);
    }

    /// <summary>
    /// The same, through a floor that is well above the bottom of the room, or at the end of an alcove.
    /// Used where the room on the other end is left upward, so that a pipe comes out the way it went in.
    /// </summary>
    internal static void Hatch(Layout room, string target, int x, int floor)
    {
        room.Carve(x, floor - 4, x, floor + 2).Platform(x, x, floor - 1);
        Exit(room, target, x, floor - 4, 0, -1);
    }

    /// <summary>A crawlway from below up to whatever ground is overhead, with a hatch on top so nobody falls in.</summary>
    internal static void Burrow(Layout room, int x, int bottom)
    {
        int y = bottom;
        while (y < room.Height && !room.Solid[x, y]) y++;
        // Nothing overhead means the crawlway already comes out here.
        if (y >= room.Height) return;
        // A pole up to the hole, because creatures won't jump for it.
        (_, int ground) = room.OnGround(x, bottom);
        if (!room.Solid[x, bottom]) Pole(room, x, ground, y);
        int from = y;
        while (y < room.Height && room.Solid[x, y]) y++;
        if (y >= room.Height) throw new System.InvalidOperationException($"{room.Name}: no ground over the burrow at {x},{bottom}");
        room.Tunnel(x, from, x, y - 1).Platform(x, x, y - 1);
    }

    /// <summary>A slab of fallen wall. Its top runs straight from one end to the other.</summary>
    internal static void Slab(Layout room, int left, int fromTop, int right, int toTop, int thick)
    {
        for (int x = left; x <= right; x++)
        {
            int top = (int)System.Math.Round(fromTop + (toTop - fromTop) * (x - left) / (double)(right - left));
            room.Block(x, System.Math.Max(0, top - thick + 1), x, System.Math.Min(room.Height - 1, top));
        }
    }

    /// <summary>A pole standing on the ground with a small perch near the top.</summary>
    internal static void Perch(Layout room, int x, int near, int height)
    {
        (_, int ground) = room.OnGround(x, near);
        Pole(room, x, ground, ground + height);
        room.Platform(x - 2, x + 2, ground + height - 2);
    }

    /// <summary>Scaffolding: posts standing on the ground, with planks and rails between them at each height, turn about.</summary>
    internal static void Scaffold(Layout room, int[] posts, int near, params int[] heights)
    {
        int top = heights[heights.Length - 1] + 2;
        foreach (int x in posts)
        {
            (_, int ground) = room.OnGround(x, near);
            for (int y = ground; y <= top && !room.Solid[x, y]; y++) room.VerticalPole[x, y] = true;
        }
        for (int i = 0; i < heights.Length; i++)
            for (int bay = 1; bay < posts.Length; bay++)
                for (int x = posts[bay - 1] - (bay == 1 ? 1 : 0); x <= posts[bay] + (bay == posts.Length - 1 ? 1 : 0); x++)
                {
                    if (room.Solid[x, heights[i]]) continue;
                    if ((i + bay) % 2 == 1) room.Platform(x, x, heights[i]);
                    else room.HorizontalPole[x, heights[i]] = true;
                }
    }

    /// <summary>Takes everything between two corners, turns it clockwise about a point and lets it drop. Poles don't go with it.</summary>
    internal static void Tip(Layout room, int left, int bottom, int right, int top, double pivotX, double pivotY, double degrees, int dropX = 0, int dropY = 0)
    {
        var was = new (bool Solid, bool Cable, bool Backing)[room.Width, room.Height];
        for (int x = left; x <= right; x++)
            for (int y = bottom; y <= top; y++)
            {
                was[x, y] = (room.Solid[x, y], room.Cable[x, y], room.Backing[x, y]);
                room.Solid[x, y] = room.Cable[x, y] = room.Backing[x, y] = false;
            }
        double cos = Math.Cos(degrees * Math.PI / 180), sin = Math.Sin(degrees * Math.PI / 180);
        for (int x = 0; x < room.Width; x++)
            for (int y = 0; y < room.Height; y++)
            {
                double right2 = x - dropX - pivotX, up = y - dropY - pivotY;
                int wasX = (int)Math.Round(pivotX + right2 * cos - up * sin), wasY = (int)Math.Round(pivotY + right2 * sin + up * cos);
                if (wasX < left || wasX > right || wasY < bottom || wasY > top) continue;
                if (was[wasX, wasY].Solid) room.Solid[x, y] = true;
                if (was[wasX, wasY].Cable) room.Cable[x, y] = true;
                if (was[wasX, wasY].Backing) room.Backing[x, y] = true;
            }
    }

    /// <summary>A dish turned clockwise. Its underside and its face are heights over the middle, for each distance from the middle.</summary>
    internal static void TippedDish(Layout room, int x, int y, int half, double degrees, Func<double, double> under, Func<double, double> face)
    {
        double cos = Math.Cos(degrees * Math.PI / 180), sin = Math.Sin(degrees * Math.PI / 180);
        for (int tileX = 0; tileX < room.Width; tileX++)
            for (int tileY = 0; tileY < room.Height; tileY++)
            {
                double along = (tileX - x) * cos - (tileY - y) * sin, up = (tileX - x) * sin + (tileY - y) * cos;
                if (Math.Abs(along) <= half + 0.5 && up >= under(along) - 0.5 && up <= face(along) + 0.5) room.Solid[tileX, tileY] = true;
            }
    }

    /// <summary>Where something goes out through the bottom of the picture, leaves no slits along the edge.</summary>
    internal static void Sink(Layout room, int left, int right)
    {
        for (int x = left; x <= right; x++)
            for (int y = 2; y >= 0; y--) if (room.Solid[x, y + 1]) room.Solid[x, y] = true;
    }
}
