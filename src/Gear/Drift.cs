namespace Downstream.Gear;

/// <summary>The numbers behind the drift cell. Kept apart from the game so they can be tested. Speeds are pixels per tick, 40 ticks a second.</summary>
internal static class Drift
{
    /// <summary>How long a full cell burns, in ticks. It is also how much charge it holds.</summary>
    public const int Full = 320;

    /// <summary>How long an empty one has to lie in the sun, in ticks: a minute and a half, as long as a rest is worth taking up there.</summary>
    public const int ChargeTime = 3600;

    /// <summary>For the last second and a half it flickers, which is the only warning he gets.</summary>
    public const int Failing = 60;

    /// <summary>What is left of his weight. It is 0.9 without the cell.</summary>
    public const float Gravity = 0.12f;

    private const float FloatSpeed = 4f;
    private const float Ease = 0.06f;

    /// <summary>
    /// The vertical speed after one tick of drifting. Anything faster than a float is eased off, up as well as down.
    /// So a jump goes about four times as high, a whole charge is never worth more than two screens, and lighting it halfway down a fall takes a while to help.
    /// </summary>
    public static float Vertical(float speed) =>
        speed > FloatSpeed ? speed - (speed - FloatSpeed) * Ease : speed < -FloatSpeed ? speed - (speed + FloatSpeed) * Ease : speed;

    /// <summary>It only lights when it is full.</summary>
    public static bool CanLight(float charge) => charge >= Full;

    public static float Charged(float charge) => System.Math.Min(Full, charge + Full / (float)ChargeTime);
}
