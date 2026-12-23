using System;
using System.Collections.Generic;
using System.Linq;

namespace Downstream.History;

/// <summary>What the scavengers of one region thought of the Forebear, from -1 to 1. An empty region means everywhere.</summary>
internal sealed class Standing
{
    public string Region = "";
    public float Like;

    public Standing Copy() => new() { Region = Region, Like = Like };
}

/// <summary>Scavengers tell stories. They start out treating the Heir the way they last felt about the Forebear.</summary>
internal static class ScavengerStanding
{
    // Too faint for anyone to have passed on.
    private const float Forgotten = 0.02f;

    public static void Apply()
    {
        On.StoryGameSession.ctor += StoryGameSession_ctor;
    }

    /// <summary>The raw opinions, before the game mixes regions together or allows for difficulty.</summary>
    public static List<Standing> Read(RainWorldGame game)
    {
        float[,,] opinions = game.session.creatureCommunities.playerOpinions;
        string[] regions = game.rainWorld.progression.regionNames;
        int scavengers = CreatureCommunities.CommunityID.Scavengers.Index - 1;

        // The first slot is everywhere, and then one for each region.
        return Enumerable.Range(0, opinions.GetLength(1))
            .Select(i => new Standing { Region = i == 0 ? "" : regions[i - 1], Like = opinions[scavengers, i, 0] })
            .Where(s => Math.Abs(s.Like) >= Forgotten)
            .ToList();
    }

    private static void StoryGameSession_ctor(On.StoryGameSession.orig_ctor orig, StoryGameSession self, SlugcatStats.Name saveStateNumber, RainWorldGame game)
    {
        orig(self, saveStateNumber, game);

        // Once he has hibernated the game has his own reputation saved, and this no longer applies.
        if (saveStateNumber != Slugcats.Heir || self.saveState.creatureCommunitiesString != null) return;
        if (HistoryStore.Inherited(self.saveState) is not ForebearHistory history) return;

        foreach (Standing standing in history.Scavengers)
        {
            int region = standing.Region == "" ? -1 : Array.IndexOf(game.rainWorld.progression.regionNames, standing.Region);
            if (region < 0 && standing.Region != "") continue;
            self.creatureCommunities.SetLikeOfPlayer(CreatureCommunities.CommunityID.Scavengers, region, 0, standing.Like);
        }
    }
}
