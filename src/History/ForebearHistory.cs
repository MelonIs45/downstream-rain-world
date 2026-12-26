using System;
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
        X == x && Y == y && string.Equals(Room, room, StringComparison.OrdinalIgnoreCase);

    /// <summary>The region code at the start of the room name, such as SU in SU_C04.</summary>
    public string Region => Room.Split('_')[0].ToUpperInvariant();
}

/// <summary>Where cling resin was used: the open tile beside the wall, and which side the wall is on, 1 for right and -1 for left.</summary>
internal sealed class WallResin
{
    public string Room = "";
    public int X;
    public int Y;
    public int Wall;

    public bool IsAt(string room, int x, int y) =>
        X == x && Y == y && string.Equals(Room, room, StringComparison.OrdinalIgnoreCase);

    public string Region => Room.Split('_')[0].ToUpperInvariant();
}

/// <summary>What one Forebear left behind. This is saved, so change it with care and raise Version.</summary>
internal sealed class ForebearHistory
{
    public const int CurrentVersion = 5;

    /// <summary>Until walls are regions of their own, the limit applies to each region.</summary>
    public const int MaxSpearsPerRegion = 30;

    public const int MaxResinPerRegion = 30;

    public int Version = CurrentVersion;
    public Tower Tower;
    public List<WallSpear> Spears = new();
    /// <summary>Filled in when he reaches a tower. Until then his ropes are kept in <see cref="PlacedRopes"/>.</summary>
    public List<WallRope> Ropes = new();
    /// <summary>The five symbols that open the deep gate, filled in when he reaches a tower. Added in version 3.</summary>
    public List<int> Key = new();
    /// <summary>Whether he left the great sluice open, which floods the low regions. Added in version 4.</summary>
    public bool SluiceOpen;
    /// <summary>One for each shelter where he left something. Added in version 2.</summary>
    public List<Stash> Stashes = new();
    /// <summary>Rooms where he killed lizards. Added in version 2.</summary>
    public List<LizardDen> Dens = new();
    /// <summary>Filled in when he reaches a tower. Added in version 2.</summary>
    public List<Standing> Scavengers = new();

    /// <summary>Handholds the Heir will find. Added in version 5.</summary>
    public List<WallResin> Resin = new();

    private const int MaxItemsPerStash = 12;

    /// <summary>Adds a spear, dropping the oldest in that region once it is over the limit.</summary>
    public void AddSpear(string room, int x, int y, bool horizontal)
    {
        RemoveSpear(room, x, y);
        var added = new WallSpear { Room = room, X = x, Y = y, Horizontal = horizontal };
        Spears.Add(added);

        while (Spears.Count(s => s.Region == added.Region) > MaxSpearsPerRegion)
            Spears.RemoveAt(Spears.FindIndex(s => s.Region == added.Region));
    }

    public bool HasSpear(string room, int x, int y) => Spears.Exists(s => s.IsAt(room, x, y));

    public bool RemoveSpear(string room, int x, int y) => Spears.RemoveAll(s => s.IsAt(room, x, y)) > 0;

    /// <summary>Adds a handhold, dropping the oldest in that region once it is over the limit.</summary>
    public void AddResin(string room, int x, int y, int wall)
    {
        Resin.RemoveAll(r => r.IsAt(room, x, y));
        var added = new WallResin { Room = room, X = x, Y = y, Wall = wall };
        Resin.Add(added);

        while (Resin.Count(r => r.Region == added.Region) > MaxResinPerRegion)
            Resin.RemoveAt(Resin.FindIndex(r => r.Region == added.Region));
    }

    /// <summary>Replaces whatever was recorded for a shelter. An empty one is forgotten.</summary>
    public void SetStash(string room, IEnumerable<string> items)
    {
        Stashes.RemoveAll(s => string.Equals(s.Room, room, StringComparison.OrdinalIgnoreCase));
        List<string> kept = items.Take(MaxItemsPerStash).ToList();
        if (kept.Count > 0) Stashes.Add(new Stash { Room = room, Items = kept });
    }

    public void AddLizardKill(string room, int lived)
    {
        LizardDen? den = Dens.Find(d => string.Equals(d.Room, room, StringComparison.OrdinalIgnoreCase));
        if (den == null) Dens.Add(den = new LizardDen { Room = room, Lived = lived });
        den.Killed++;
    }

    public bool IsWipedOut(string room) => Dens.Exists(d => d.WipedOut && string.Equals(d.Room, room, StringComparison.OrdinalIgnoreCase));

    /// <summary>A separate copy, so two saves never share one list.</summary>
    public ForebearHistory Copy() => new()
    {
        Version = Version,
        Tower = Tower,
        Spears = Spears.Select(s => new WallSpear { Room = s.Room, X = s.X, Y = s.Y, Horizontal = s.Horizontal }).ToList(),
        Ropes = Ropes.Select(r => r.Copy()).ToList(),
        Key = Key.ToList(),
        SluiceOpen = SluiceOpen,
        Stashes = Stashes.Select(s => s.Copy()).ToList(),
        Dens = Dens.Select(d => d.Copy()).ToList(),
        Scavengers = Scavengers.Select(s => s.Copy()).ToList(),
        Resin = Resin.Select(r => new WallResin { Room = r.Room, X = r.X, Y = r.Y, Wall = r.Wall }).ToList(),
    };
}
