using System;
using Downstream.History;

namespace Downstream.Towers;

/// <summary>Which room each tower's lamp is in. Kept apart from the game so it can be tested.</summary>
internal static class TowerRooms
{
    /// <summary>Also "start_room" in heir.json, which is where the game puts every new Heir at first.</summary>
    public const string West = "DSPR_T01";
    public const string East = "DSPR_T02";

    // The stand-in towers from before the spires were built. A save made then can still say he is in one, and those rooms are gone.
    private const string OldWest = "DWWL_T01", OldEast = "DEWL_T01";

    /// <summary>A lamp belongs to the tower it stands in.</summary>
    public static Tower At(string room) => Same(room, East) ? Tower.East : Tower.West;

    /// <summary>Where the Heir should be. He starts in the tower the Forebear climbed. Once he has slept anywhere, nothing changes.</summary>
    public static string Start(string den, Tower tower) =>
        Same(den, West) || Same(den, OldWest) || Same(den, OldEast) ? tower == Tower.East ? East : West : den;

    private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}
