using System;
using System.Collections.Generic;
using System.Linq;
using SlugBase.SaveData;

namespace Downstream.History;

/// <summary>A hung rope: the open tile its hook sits in, and which way the solid tile holding it is.</summary>
internal sealed class WallRope
{
    public string Room = "";
    public int X;
    public int Y;
    public int WallX;
    public int WallY;

    public bool IsAt(string room, int x, int y) =>
        X == x && Y == y && string.Equals(Room, room, StringComparison.OrdinalIgnoreCase);

    public string Region => Room.Split('_')[0].ToUpperInvariant();

    public WallRope Copy() => new() { Room = Room, X = X, Y = Y, WallX = WallX, WallY = WallY };
}

/// <summary>
/// The ropes hung in one campaign, by either slugcat. Kept with the world, so dying or quitting undoes them.
/// The Forebear's are copied into his history when he reaches a tower.
/// </summary>
internal sealed class PlacedRopes
{
    public const int MaxRopesPerRegion = 30;

    // SlugBase matches keys by how they start, so no key may begin with another one.
    private const string Key = "downstream_hung_ropes";

    public List<WallRope> Ropes = new();

    /// <summary>Adds a rope, dropping the oldest in that region once it is over the limit.</summary>
    public void Add(WallRope rope)
    {
        Ropes.RemoveAll(r => r.IsAt(rope.Room, rope.X, rope.Y));
        Ropes.Add(rope);
        while (Ropes.Count(r => r.Region == rope.Region) > MaxRopesPerRegion)
            Ropes.RemoveAt(Ropes.FindIndex(r => r.Region == rope.Region));
    }

    public static PlacedRopes In(SaveState save)
    {
        var data = save.miscWorldSaveData.GetSlugBaseData();
        if (data.TryGet(Key, out PlacedRopes? ropes) && ropes != null) return ropes;

        ropes = new PlacedRopes();
        data.Set(Key, ropes);
        return ropes;
    }
}
