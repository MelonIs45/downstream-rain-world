using System;
using System.Collections.Generic;

namespace Downstream.Gate;

/// <summary>What karma gates ask of the Heir. The game's own file has one set of numbers for everyone, and those are the Forebear's.</summary>
internal static class HeirGates
{
    /// <summary>What it costs from the left and from the right, and which region is on the left. Going back up is cheap, and going down isn't.</summary>
    private static readonly Dictionary<string, (string FromLeft, string FromRight, string Left)> Costs = new(StringComparer.OrdinalIgnoreCase)
    {
        ["GATE_DGUT_DMID"] = ("2", "1", "DMID"),
        ["GATE_DMID_DWWL"] = ("3", "1", "DWWL"),
        ["GATE_DGUT_DSLU"] = ("1", "2", "DGUT"),
        ["GATE_DSLU_DEWL"] = ("1", "3", "DSLU"),
        // His first gate, whichever tower he starts in. He starts hungry at karma 1, so it must never cost more.
        ["GATE_DSPR_DWWL"] = ("1", "1", "DSPR"),
        ["GATE_DEWL_DSPR"] = ("1", "1", "DEWL"),
        // The short way to the walls, and dear for him to come back down by.
        ["GATE_DGUT_DCAN"] = ("1", "4", "DGUT"),
        ["GATE_DMID_DCAN"] = ("1", "4", "DMID"),
        ["GATE_DWWL_DCAN"] = ("2", "2", "DWWL"),
        ["GATE_DCAN_DEWL"] = ("2", "2", "DCAN"),
        // The same for both of them, and listed so it stays that way if the file changes.
        ["GATE_DMID_DROT"] = ("1", "1", "DMID"),
        ["GATE_DGUT_DROT"] = ("1", "1", "DGUT"),
        ["GATE_DSLU_DROT"] = ("1", "1", "DSLU"),
    };

    public static void Apply()
    {
        On.RegionGate.customKarmaGateRequirements += RegionGate_customKarmaGateRequirements;
        On.HUD.Map.MapData.KarmaOfGate += MapData_KarmaOfGate;
    }

    /// <summary>What a gate asks of the Heir when he comes from this region, or nothing if it isn't one of ours.</summary>
    public static string? From(string region, string gate) =>
        !Costs.TryGetValue(gate, out (string FromLeft, string FromRight, string Left) cost) ? null
        : string.Equals(region, cost.Left, StringComparison.OrdinalIgnoreCase) ? cost.FromLeft : cost.FromRight;

    // The map reads the game's file for itself, so it has to be told as well.
    private static RegionGate.GateRequirement? MapData_KarmaOfGate(On.HUD.Map.MapData.orig_KarmaOfGate orig, HUD.Map.MapData self, PlayerProgression progression, World initWorld, string roomName)
    {
        RegionGate.GateRequirement? usual = orig(self, progression, initWorld, roomName);
        // Nothing means the gate is already open for good.
        if (usual == null || progression.PlayingAsSlugcat != Slugcats.Heir || initWorld.region is not Region region || From(region.name, roomName) is not string cost) return usual;
        return ModManager.MMF && MoreSlugcats.MMF.cfgDisableGateKarma.Value ? usual : new RegionGate.GateRequirement(cost, false);
    }

    // The game calls this after reading its file and before it draws the symbols. Its own part comes last,
    // because that is where it makes every gate cost 1 for players who chose that in its settings.
    private static void RegionGate_customKarmaGateRequirements(On.RegionGate.orig_customKarmaGateRequirements orig, RegionGate self)
    {
        if (self.room.game is { IsStorySession: true } game && game.StoryCharacter == Slugcats.Heir
            && Costs.TryGetValue(self.room.abstractRoom.name, out (string FromLeft, string FromRight, string Left) cost))
        {
            self.karmaRequirements[0] = new RegionGate.GateRequirement(cost.FromLeft, false);
            self.karmaRequirements[1] = new RegionGate.GateRequirement(cost.FromRight, false);
        }
        orig(self);
    }
}
