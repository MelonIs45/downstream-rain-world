using System.Collections.Generic;
using System.Linq;

namespace Downstream.History;

internal enum Tower { West = 0, East = 1 }

/// <summary>A spear stuck in a wall: the open tile it sits in, and which way it lies.</summary>
internal sealed class WallSpear
{
    // Room names, because room numbers can change when the map does.
    public string Room = "";
    public int X;
    public int Y;
    public bool Horizontal;

    public bool IsAt(string room, int x, int y) =>
        X == x && Y == y && string.Equals(Room, room, System.StringComparison.OrdinalIgnoreCase);

    /// <summary>The region code at the start of the room name, such as SU in SU_C04.</summary>
    public string Region => Room.Split('_')[0].ToUpperInvariant();
}

/// <summary>What one Forebear left behind. This is saved, so change it with care and raise Version.</summary>
internal sealed class ForebearHistory
{
    public const int CurrentVersion = 1;

    /// <summary>Until walls are regions of their own, the limit applies to each region.</summary>
    public const int MaxSpearsPerRegion = 30;

    public int Version = CurrentVersion;
    public Tower Tower;
    public List<WallSpear> Spears = new();
    /// <summary>Filled in when he reaches a tower. Until then his ropes are kept in <see cref="PlacedRopes"/>.</summary>
    public List<WallRope> Ropes = new();

    /// <summary>Adds a spear, dropping the oldest in that region once it is over the limit.</summary>
    public void AddSpear(string room, int x, int y, bool horizontal)
    {
        RemoveSpear(room, x, y);
        var added = new WallSpear { Room = room, X = x, Y = y, Horizontal = horizontal };
        Spears.Add(added);

        while (Spears.Count(s => s.Region == added.Region) > MaxSpearsPerRegion)
            Spears.RemoveAt(Spears.FindIndex(s => s.Region == added.Region));
    }

    public bool RemoveSpear(string room, int x, int y) => Spears.RemoveAll(s => s.IsAt(room, x, y)) > 0;

    /// <summary>A separate copy, so two saves never share one list.</summary>
    public ForebearHistory Copy() => new()
    {
        Version = Version,
        Tower = Tower,
        Spears = Spears.Select(s => new WallSpear { Room = s.Room, X = s.X, Y = s.Y, Horizontal = s.Horizontal }).ToList(),
        Ropes = Ropes.Select(r => r.Copy()).ToList(),
    };
}
