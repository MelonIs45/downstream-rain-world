using System;
using Downstream.History;

namespace Downstream.Towers;

/// <summary>Which room each tower is. Kept apart from the game so it can be tested.</summary>
internal static class TowerRooms
{
    /// <summary>Also "start_room" in heir.json, which is where the game puts every new Heir at first.</summary>
    public const string West = "DWWL_T01";
    public const string East = "DEWL_T01";

    /// <summary>A lamp belongs to the tower on its own side of the world.</summary>
    public static Tower At(string room) => room.StartsWith("DEWL_", StringComparison.OrdinalIgnoreCase) ? Tower.East : Tower.West;

    /// <summary>Where the Heir should be. He starts in the tower the Forebear climbed. Once he has slept anywhere, nothing changes.</summary>
    public static string Start(string den, Tower tower) =>
        tower == Tower.East && string.Equals(den, West, StringComparison.OrdinalIgnoreCase) ? East : den;
}
