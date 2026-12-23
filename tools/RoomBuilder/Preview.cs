using System;
using System.Drawing;

namespace Downstream.RoomBuilder;

/// <summary>Colours a painted room with one of the game's palettes, so it can be looked at outside the game.</summary>
internal static class Preview
{
    public static Bitmap Colour(Bitmap painted, Bitmap palette, int step)
    {
        var image = new Bitmap(painted.Width / step, painted.Height / step);
        double fog = 1 - palette.GetPixel(9, 0).R / 255.0;
        Color sky = palette.GetPixel(0, 0), haze = palette.GetPixel(1, 0);

        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                Color pixel = painted.GetPixel(x * step, y * step);
                Color result = sky;
                if (pixel.R != 255 || pixel.G != 255)
                {
                    int value = Math.Max(0, pixel.R - 1);
                    bool lit = value >= 90;
                    value %= 90;
                    int depth = value % 30, facing = value / 30;
                    Color surface = palette.GetPixel(depth, lit ? 4 - facing : 7 - facing);
                    double k = Math.Min(1, depth / 30.0) * Math.Max(0, Math.Min(1, fog));
                    result = Color.FromArgb(Mix(surface.R, haze.R, k), Mix(surface.G, haze.G, k), Mix(surface.B, haze.B, k));
                }
                image.SetPixel(x, y, result);
            }
        }
        return image;
    }

    private static int Mix(int from, int to, double amount) => (int)(from * (1 - amount) + to * amount);
}
