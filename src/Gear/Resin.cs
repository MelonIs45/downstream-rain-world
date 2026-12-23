namespace Downstream.Gear;

/// <summary>The numbers behind cling resin. Kept apart from the game so they can be tested.</summary>
internal static class Resin
{
    public const int Uses = 3;

    /// <summary>How long it holds him, in game steps. There are 40 in a second.</summary>
    public const int HoldTime = 200;

    /// <summary>For the last second it gives, and he slips a little.</summary>
    public const int GiveTime = 40;
    private const float Give = 9f;

    /// <summary>Straight up from the grip, enough for about four tiles. Kicking away from the wall uses his ordinary wall jump.</summary>
    public const float LeapSpeed = 12.5f;

    /// <summary>He can take a fresh grip while the old one is letting go, but not waste one while it holds.</summary>
    public static bool CanRenew(int left) => left <= GiveTime;

    /// <summary>How far below where he grabbed on he hangs, in pixels.</summary>
    public static float Sag(int left) => left >= GiveTime ? 0f : Give * (GiveTime - left) / GiveTime;
}
