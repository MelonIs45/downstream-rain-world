using System;

namespace Downstream.Gear;

/// <summary>The numbers behind gliding, kept apart from the game so they can be tested on their own. Speeds are pixels per tick, 40 ticks a second.</summary>
internal static class Glide
{
    public const float FallSpeed = 2.5f;
    public const float DiveSpeed = 9f;
    public const float RiseSpeed = 7.5f;
    public const float SideSpeed = 6.5f;
    public const float HardLanding = 18f;
    public const int MaxTears = 3;

    /// <summary>The vertical speed after one tick of holding the sail open. Positive is up.</summary>
    /// <param name="gravity">How much the game is about to take off again.</param>
    /// <param name="lift">How strong the updraft is here, from 0 to 1.</param>
    public static float Vertical(float speed, float gravity, float lift, bool diving, int tears)
    {
        // Each tear lets a little more air through.
        float fall = FallSpeed + 0.4f * tears;
        float target = diving ? -DiveSpeed : -fall + (RiseSpeed + fall) * Clamp01(lift);

        // Rising faster than the sail would carry him, such as mid-jump: leave him to it.
        if (speed > target && !diving) return speed;
        // Aim a little high, because the game takes gravity off afterwards.
        return speed + (target + gravity - speed) * 0.12f + gravity * 0.88f;
    }

    public static float Sideways(float speed, int input) =>
        input == 0 ? speed * 0.98f : speed + (input * SideSpeed - speed) * 0.09f;

    /// <summary>How strong an updraft is at a point: full in the middle, fading at the sides and near the top.</summary>
    public static float Lift(float x, float y, float left, float bottom, float right, float top)
    {
        if (x < left || x > right || y < bottom || y > top) return 0f;
        float side = Math.Min(x - left, right - x) / 30f;
        float above = (top - y) / 100f;
        return Clamp01(side) * Clamp01(above);
    }

    private static float Clamp01(float value) => Math.Max(0f, Math.Min(1f, value));
}
