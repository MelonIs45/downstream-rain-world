using System.Linq;
using System.Runtime.CompilerServices;
using DevConsole;
using DevConsole.Commands;
using Downstream.Futures;
using Downstream.Gate;
using Downstream.Gear;
using Downstream.History;
using RWCustom;

namespace Downstream.Debugging;

/// <summary>Commands for the Dev Console mod. Only touched when that mod is enabled.</summary>
internal static class DebugCommands
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void Register()
    {
        new CommandBuilder("downstream_forebear")
            .Help("downstream_forebear [finished|unfinished] [west|east]  Ends the Forebear's story, as if he reached that tower")
            .AutoComplete(new[] { new[] { "finished", "unfinished" }, new[] { "west", "east" } })
            .Run(SetForebear)
            .Register();

        new CommandBuilder("downstream_history")
            .Help("downstream_history  Lists everything being recorded, locked and inherited")
            .Run(_ => ShowHistory())
            .Register();

        new CommandBuilder("downstream_key")
            .Help("downstream_key  Shows the five symbols that open the deep gate in this campaign")
            .Run(_ => ShowKey())
            .Register();

        new CommandBuilder("downstream_sluice")
            .Help("downstream_sluice [open|shut]  Sets the great sluice in this campaign. Rooms change the next time they load")
            .AutoComplete(new[] { new[] { "open", "shut" } })
            .Run(SetSluice)
            .Register();

        new CommandBuilder("downstream_future")
            .Help("downstream_future  Shows the Heir's weather, which gates have failed and what became of the scavengers")
            .Run(_ => ShowFuture())
            .Register();

        new CommandBuilder("downstream_middens")
            .Help("downstream_middens [town|camp|ruin]  Sets how the Forebear last stood with the scavengers. The Middens change the next time they load")
            .AutoComplete(new[] { new[] { "town", "camp", "ruin" } })
            .Run(SetMiddens)
            .Register();

        new CommandBuilder("downstream_wall")
            .Help("downstream_wall  Takes you to the climbing test wall. Its pipe leads back to Outskirts")
            .Run(_ => EnterWall())
            .Register();

        new CommandBuilder("downstream_give")
            .Help("downstream_give [rope|sail|resin|cell]  Drops a tether spool, a sail seed, cling resin or a drift cell at your feet")
            .AutoComplete(new[] { new[] { "rope", "sail", "resin", "cell" } })
            .Run(Give)
            .Register();
    }

    private static SaveState? CurrentSave(SlugcatStats.Name slugcat) =>
        Custom.rainWorld.processManager.currentMainLoop is RainWorldGame { IsStorySession: true } game && game.StoryCharacter == slugcat
            ? game.GetStorySession.saveState
            : null;

    private static void SetForebear(string[] args)
    {
        var rainWorld = Custom.rainWorld;
        string choice = args.Length > 0 ? args[0] : "";
        string towerName = args.Length > 1 ? args[1] : "west";

        if (choice is not ("finished" or "unfinished") || towerName is not ("west" or "east"))
        {
            GameConsole.WriteLine("Use: downstream_forebear finished west, finished east, or unfinished");
            return;
        }

        bool saved;
        if (choice == "finished" && CurrentSave(Slugcats.Forebear) != null)
        {
            saved = HistoryStore.Lock((RainWorldGame)rainWorld.processManager.currentMainLoop, towerName == "east" ? Tower.East : Tower.West);
            Describe("Locked his history", HistoryStore.Locked(rainWorld));
            GameConsole.WriteLine("An Heir who has already slept once keeps the world he has. Restart his game to use this one.");
        }
        else
        {
            saved = SlotProgress.SetForebearFinished(rainWorld, choice == "finished");
            if (choice == "finished")
                GameConsole.WriteLine("Unlocked the Heir, but recorded nothing. Run this while playing the Forebear to lock his history.");
        }

        if (!saved) GameConsole.WriteLine("The game refused to save this. Restart it if you just changed mods.");
        GameConsole.WriteLine($"Forebear finished: {SlotProgress.IsForebearFinished(rainWorld)}. Reopen the campaign menu to see the change.");
    }

    private static void EnterWall()
    {
        string? problem = Custom.rainWorld.processManager.currentMainLoop is RainWorldGame game ? TestWall.Enter(game) : "Start a game first.";
        GameConsole.WriteLine(problem ?? "Off to the wall. Take its pipe to come back.");
    }

    private static void Give(string[] args)
    {
        string choice = args.Length > 0 ? args[0] : "";
        if (choice is not ("rope" or "sail" or "resin" or "cell"))
        {
            GameConsole.WriteLine("Use: downstream_give rope, downstream_give sail, downstream_give resin, or downstream_give cell");
            return;
        }
        if (Custom.rainWorld.processManager.currentMainLoop is not RainWorldGame { Players: { Count: > 0 } players }
            || players[0].realizedCreature is not Player { room: Room room } player)
        {
            GameConsole.WriteLine("You need to be in a room.");
            return;
        }

        AbstractPhysicalObject gear = GearHooks.Create(room, choice switch { "rope" => GearTypes.TetherSpool, "sail" => GearTypes.SailSeed, "cell" => GearTypes.DriftCell, _ => GearTypes.ClingResin }, player.mainBodyChunk.pos);
        room.abstractRoom.AddEntity(gear);
        gear.RealizeInRoom();
    }

    private static void ShowKey()
    {
        SaveState? save = CurrentSave(Slugcats.Forebear) ?? CurrentSave(Slugcats.Heir);
        // Counted from 1, left to right, as they stand in the gate's chamber.
        GameConsole.WriteLine(save == null
            ? "Start one of the two campaigns first."
            : "Stand under these symbols, counting from the left: " + string.Join(", ", KeyPattern.For(save).Select(s => (s + 1).ToString()).ToArray()));
    }

    private static void SetSluice(string[] args)
    {
        string choice = args.Length > 0 ? args[0] : "";
        if (choice is not ("open" or "shut"))
        {
            GameConsole.WriteLine("Use: downstream_sluice open, or downstream_sluice shut");
            return;
        }
        ForebearHistory? history = CurrentSave(Slugcats.Forebear) is SaveState forebear ? HistoryStore.Recording(forebear)
            : CurrentSave(Slugcats.Heir) is SaveState heir ? HistoryStore.Inherited(heir) : null;
        if (history == null)
        {
            GameConsole.WriteLine("Start one of the two campaigns first. An Heir needs a Forebear's history too.");
            return;
        }
        history.SluiceOpen = choice == "open";
        GameConsole.WriteLine($"The great sluice is {choice}. Leave this room and come back a few rooms later to see it.");
    }

    private static void ShowFuture()
    {
        if (Custom.rainWorld.processManager.currentMainLoop is not RainWorldGame game || Future.Of(game) is not Tower tower)
        {
            GameConsole.WriteLine("Start the Heir's campaign first.");
            return;
        }
        string failed = string.Join(", ", FailedGates.In(game).Select(f => f.Gate).ToArray());
        GameConsole.WriteLine($"The {tower} tower's future. Days are {Future.DayLength(tower):0.00}x as long. Failed gates: {(failed == "" ? "none" : failed)}. The Middens: {Settlement.In(game)}");
        Room? room = game.cameras[0].room;
        GameConsole.WriteLine(!ModManager.HypothermiaModule ? "The cold needs Downpour or The Watcher, so it rains everywhere instead."
            : $"This room's cold: {ColdWeather.In(room):0.00}. His own: {game.Players.FirstOrDefault()?.Hypothermia ?? 0f:0.00}. He goes numb at 0.80.");
    }

    private static void SetMiddens(string[] args)
    {
        float? like = (args.Length > 0 ? args[0] : "") switch { "town" => 0.6f, "camp" => 0f, "ruin" => -0.6f, _ => null };
        if (like == null)
        {
            GameConsole.WriteLine("Use: downstream_middens town, downstream_middens camp, or downstream_middens ruin");
            return;
        }
        if (CurrentSave(Slugcats.Heir) is not SaveState heir || HistoryStore.Inherited(heir) is not ForebearHistory history)
        {
            GameConsole.WriteLine("Start the Heir's campaign first, with a Forebear's history.");
            return;
        }
        history.Scavengers.RemoveAll(s => s.Region == Settlement.Region);
        history.Scavengers.Add(new Standing { Region = Settlement.Region, Like = like.Value });
        GameConsole.WriteLine($"The Middens are now a {args[0]}. Go through a gate into them to see it. How scavengers treat him doesn't change.");
    }

    private static void ShowHistory()
    {
        SaveState? forebear = CurrentSave(Slugcats.Forebear);
        SaveState? heir = CurrentSave(Slugcats.Heir);
        if (forebear != null) Describe("Recording now", HistoryStore.Recording(forebear));
        Describe("Locked in this save slot", HistoryStore.Locked(Custom.rainWorld));
        if (heir != null) Describe("Inherited by this Heir", HistoryStore.Inherited(heir));
        if ((forebear ?? heir) is SaveState save) GameConsole.WriteLine($"Ropes hung in this campaign: {PlacedRopes.In(save).Ropes.Count}");
    }

    private static void Describe(string label, ForebearHistory? history)
    {
        if (history == null)
        {
            GameConsole.WriteLine($"{label}: nothing yet");
            return;
        }
        string spears = string.Join(", ", history.Spears.Select(s => $"{s.Room} ({s.X}, {s.Y})").ToArray());
        GameConsole.WriteLine($"{label}: {history.Tower} tower, {history.Spears.Count} spears, {history.Ropes.Count} ropes, {history.Resin.Count} resin handholds, sluice {(history.SluiceOpen ? "open" : "shut")}. {spears}");
        foreach (Stash stash in history.Stashes) GameConsole.WriteLine($"  Stash in {stash.Room}: {stash.Items.Count} items");
        foreach (LizardDen den in history.Dens) GameConsole.WriteLine($"  Lizards in {den.Room}: {den.Killed} killed of {den.Lived}{(den.WipedOut ? ", wiped out" : "")}");
        foreach (Standing standing in history.Scavengers) GameConsole.WriteLine($"  Scavengers {(standing.Region == "" ? "everywhere" : "in " + standing.Region)}: {standing.Like:0.00}");
    }
}
