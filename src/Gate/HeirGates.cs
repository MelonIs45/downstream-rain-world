using System;
using System.Collections.Generic;

namespace Downstream.Gate;

/// <summary>What karma gates ask of the Heir. The game's own file has one set of numbers for everyone, and those are the Forebear's.</summary>
internal static class HeirGates
{
    /// <summary>What it costs from the left and from the right. Going back up is cheap, and going down isn't. The Middens and the West Wall are to the left of their gates.</summary>
    private static readonly Dictionary<string, (string FromLeft, string FromRight)> Costs = new(StringComparer.OrdinalIgnoreCase)
    {
        ["GATE_DGUT_DMID"] = ("2", "1"),
        ["GATE_DMID_DWWL"] = ("3", "1"),
        ["GATE_DGUT_DSLU"] = ("1", "2"),
        ["GATE_DSLU_DEWL"] = ("1", "3"),
        // The same for both of them, and listed so it stays that way if the file changes.
        ["GATE_DMID_DROT"] = ("1", "1"),
    };

    public static void Apply() => On.RegionGate.customKarmaGateRequirements += RegionGate_customKarmaGateRequirements;

    // The game calls this after reading its file and before it draws the symbols.
    private static void RegionGate_customKarmaGateRequirements(On.RegionGate.orig_customKarmaGateRequirements orig, RegionGate self)
    {
        orig(self);
        if (self.room.game is not { IsStorySession: true } game || game.StoryCharacter != Slugcats.Heir) return;
        if (!Costs.TryGetValue(self.room.abstractRoom.name, out (string FromLeft, string FromRight) cost)) return;

        self.karmaRequirements[0] = new RegionGate.GateRequirement(cost.FromLeft, false);
        self.karmaRequirements[1] = new RegionGate.GateRequirement(cost.FromRight, false);
    }
}
