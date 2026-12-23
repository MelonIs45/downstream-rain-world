using System.Collections.Generic;
using System.Linq;
using Downstream.History;

namespace Downstream.Gate;

/// <summary>The five symbols that open the deep gate. Every history has its own.</summary>
internal static class KeyPattern
{
    public const int Length = 5;
    public const int Symbols = 6;

    /// <summary>Which of the five each worn painting still shows. Between them they show every one.</summary>
    public static readonly int[][] WornCopies = { new[] { 0, 3 }, new[] { 1, 4 }, new[] { 0, 2, 4 } };

    /// <summary>The first five are karma 1 to 5, and the last is the game's highest karma.</summary>
    public static string Sprite(int symbol) => symbol == Symbols - 1 ? "smallKarma9-9" : "smallKarma" + symbol;

    /// <summary>The same number always gives the same pattern, so dying can't change what a Forebear has already seen.</summary>
    public static List<int> From(int seed)
    {
        var pattern = new List<int>();
        uint state = (uint)seed;
        for (int i = 0; i < Length; i++)
        {
            // SplitMix32, so that neighbouring seeds look nothing like each other.
            state += 0x9E3779B9;
            uint mixed = state;
            mixed = (mixed ^ (mixed >> 16)) * 0x21F0AAAD;
            mixed = (mixed ^ (mixed >> 15)) * 0x735A2D97;
            pattern.Add((int)((mixed ^ (mixed >> 15)) % Symbols));
        }
        return pattern;
    }

    public static bool IsWhole(List<int>? pattern) => pattern?.Count == Length && pattern.All(s => s is >= 0 and < Symbols);

    /// <summary>The pattern in this campaign. An Heir whose Forebear never recorded one gets his own.</summary>
    public static List<int> For(SaveState save)
    {
        List<int>? inherited = save.saveStateNumber == Slugcats.Heir ? HistoryStore.Inherited(save)?.Key : null;
        return IsWhole(inherited) ? inherited! : From(save.seed);
    }
}
