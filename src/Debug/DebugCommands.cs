using System.Linq;
using System.Runtime.CompilerServices;
using DevConsole;
using DevConsole.Commands;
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
            .Help("downstream_history  Lists the spears being recorded, locked and inherited")
            .Run(_ => ShowHistory())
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
        if (choice == "finished" && CurrentSave(Slugcats.Forebear) is SaveState forebear)
        {
            saved = HistoryStore.Lock(rainWorld, forebear, towerName == "east" ? Tower.East : Tower.West);
            GameConsole.WriteLine($"Locked his history with {HistoryStore.Locked(rainWorld)?.Spears.Count ?? 0} spears, at the {towerName} tower.");
            GameConsole.WriteLine("An Heir who already has a history keeps his old one. Restart his game to use this one.");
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

    private static void ShowHistory()
    {
        SaveState? forebear = CurrentSave(Slugcats.Forebear);
        SaveState? heir = CurrentSave(Slugcats.Heir);
        if (forebear != null) Describe("Recording now", HistoryStore.Recording(forebear));
        Describe("Locked in this save slot", HistoryStore.Locked(Custom.rainWorld));
        if (heir != null) Describe("Inherited by this Heir", HistoryStore.Inherited(heir));
    }

    private static void Describe(string label, ForebearHistory? history)
    {
        if (history == null)
        {
            GameConsole.WriteLine($"{label}: nothing yet");
            return;
        }
        string spears = string.Join(", ", history.Spears.Select(s => $"{s.Room} ({s.X}, {s.Y})").ToArray());
        GameConsole.WriteLine($"{label}: {history.Tower} tower, {history.Spears.Count} spears. {spears}");
    }
}
