using System.Runtime.CompilerServices;

namespace Downstream.Heir;

/// <summary>Makes the Heir faster the more he has eaten.</summary>
internal static class HeirSpeed
{
    private sealed class Applied
    {
        public SlugcatStats? Stats;
        public float Fullness;
        public bool Starving;
    }

    private static readonly ConditionalWeakTable<Player, Applied> lastApplied = new();

    public static void Apply()
    {
        On.Player.Update += Player_Update;
    }

    public static bool IsHeir(Player player) => player.SlugCatClass == Slugcats.Heir;

    public static float FullnessOf(Player player) => HeirPace.Fullness(
        player.playerState.foodInStomach,
        player.playerState.quarterFoodPoints,
        player.slugcatStats.maxFood);

    private static void Player_Update(On.Player.orig_Update orig, Player self, bool eu)
    {
        if (IsHeir(self)) UpdateSpeed(self);
        orig(self, eu);
    }

    private static void UpdateSpeed(Player player)
    {
        SlugcatStats stats = player.slugcatStats;
        float fullness = FullnessOf(player);
        bool starving = player.Malnourished;
        Applied last = lastApplied.GetOrCreateValue(player);

        // Write only when something changed. The game adjusts run speed itself in a few places,
        // and builds new stats when starving starts or ends.
        if (last.Stats == stats && last.Fullness == fullness && last.Starving == starving) return;
        last.Stats = stats;
        last.Fullness = fullness;
        last.Starving = starving;

        HeirPace pace = HeirPace.At(fullness, starving);
        stats.runspeedFac = pace.Run;
        stats.poleClimbSpeedFac = pace.Climb;
        stats.corridorClimbSpeedFac = pace.Crawl;

        // Levitating resets run speed to this value when it ends.
        player.initRunSpeedFac = pace.Run;
    }
}
