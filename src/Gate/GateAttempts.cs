using System.Collections.Generic;
using System.Linq;

namespace Downstream.Gate;

internal enum GateAnswer { Waiting, Wrong, Flooded, Opened }

/// <summary>What has been tried at the deep gate this cycle.</summary>
internal sealed class GateAttempts
{
    public const int Tries = 3;

    public readonly List<int> Entered = new();
    public int Wrong { get; private set; }
    public bool Open { get; private set; }
    public bool Flooded => Wrong >= Tries;

    /// <param name="canOpen">False for the Forebear, whose gate never opens whatever he enters.</param>
    public GateAnswer Enter(int symbol, IList<int> key, bool canOpen)
    {
        if (Open) return GateAnswer.Opened;
        if (Flooded) return GateAnswer.Flooded;

        Entered.Add(symbol);
        // Wrong symbols are only turned down once all five are in, so each try costs a whole guess.
        if (Entered.Count < key.Count) return GateAnswer.Waiting;

        Open = canOpen && Entered.SequenceEqual(key);
        if (Open) return GateAnswer.Opened;
        Entered.Clear();
        Wrong++;
        return Flooded ? GateAnswer.Flooded : GateAnswer.Wrong;
    }
}
