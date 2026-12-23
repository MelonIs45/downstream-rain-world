using Downstream.Eras;
using Downstream.History;

namespace Downstream.Futures;

/// <summary>Which of the two futures this is. The tower the Forebear climbed decides it.</summary>
internal static class Future
{
    /// <summary>The tower the Forebear reached, or nothing if this isn't the Heir's campaign.</summary>
    public static Tower? Of(RainWorldGame? game)
    {
        if (game is not { IsStorySession: true } || game.StoryCharacter != Slugcats.Heir) return null;
        return game.TimelinePoint == Era.HeirEast ? Tower.East : Tower.West;
    }

    /// <summary>
    /// How long a day lasts, next to the usual. Without Still Water the rain is lighter and comes later.
    /// Where Lantern still runs alone it comes early, and hard.
    /// </summary>
    public static float DayLength(Tower tower) => tower == Tower.East ? 0.78f : 1.1f;
}
