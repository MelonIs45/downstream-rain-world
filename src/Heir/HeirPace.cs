using UnityEngine;

namespace Downstream.Heir;

/// <summary>Speed multipliers for one moment, where 1 is Survivor's speed.</summary>
internal readonly struct HeirPace
{
    // Fed: Survivor's speeds when empty, Rivulet's when full.
    // Starving: the same two slugcats' starving speeds. A starving Heir has to fill his whole
    // meter to recover, so this keeps him from reaching top speed on the way.
    private static readonly HeirPace FedEmpty = new(1f, 1f, 1f);
    private static readonly HeirPace FedFull = new(1.75f, 1.8f, 1.6f);
    private static readonly HeirPace StarvingEmpty = new(0.875f, 0.8f, 0.86f);
    private static readonly HeirPace StarvingFull = new(1.27f, 1.1f, 1.2f);

    public readonly float Run;
    public readonly float Climb;
    public readonly float Crawl;

    private HeirPace(float run, float climb, float crawl)
    {
        Run = run;
        Climb = climb;
        Crawl = crawl;
    }

    /// <param name="fullness">0 when empty, 1 when full.</param>
    public static HeirPace At(float fullness, bool starving)
    {
        HeirPace empty = starving ? StarvingEmpty : FedEmpty;
        HeirPace full = starving ? StarvingFull : FedFull;
        return new HeirPace(
            Mathf.Lerp(empty.Run, full.Run, fullness),
            Mathf.Lerp(empty.Climb, full.Climb, fullness),
            Mathf.Lerp(empty.Crawl, full.Crawl, fullness));
    }

    /// <summary>How full the stomach is, from 0 to 1. Each pip is worth four quarters.</summary>
    public static float Fullness(int pips, int quarters, int maxPips) =>
        maxPips <= 0 ? 0f : Mathf.Clamp01((pips + quarters / 4f) / maxPips);
}
