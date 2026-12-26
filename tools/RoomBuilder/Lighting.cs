using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;

namespace Downstream.RoomBuilder;

/// <summary>
/// Paints where sunlight falls, as a black and white picture that Rained reads beside each level.
/// Without one, every surface counts as sunlit and the room looks flat.
/// </summary>
internal static class Lighting
{
    // The picture reaches this many pixels past the top and left of the level.
    private const int Margin = 300;
    private const int Tile = 20;

    /// <summary>One slanted beam: its middle, which way it leans, and its size, all in tiles.</summary>
    private readonly record struct Beam(double X, double Y, double Lean, double HalfWidth, double HalfLength, int Salt);

    public static void Write(Layout room, int borderLeft, int borderTop, int levelWidth, int levelHeight, string path, bool sunlit)
    {
        int width = levelWidth * Tile + Margin, height = levelHeight * Tile + Margin;
        int salt = room.Name.Sum(c => c);
        Beam[] beams = sunlit ? Beams(room, salt) : new Beam[0];
        int[,] ground = Ground(room);

        int stride = (width * 3 + 3) / 4 * 4;
        var pixels = new byte[stride * height];
        // Two pixels at a time is as fine as the game's own.
        for (int py = 0; py < height; py += 2)
            for (int px = 0; px < width; px += 2)
            {
                double x = (px - Margin) / (double)Tile - borderLeft, y = room.Height - ((py - Margin) / (double)Tile - borderTop);
                if (!IsLit(room, ground, beams, x, y, salt)) continue;
                for (int i = 0; i < 2 && py + i < height; i++)
                    for (int j = 0; j < 6 && px * 3 + j < width * 3; j++) pixels[(py + i) * stride + px * 3 + j] = 255;
            }

        using var picture = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        BitmapData data = picture.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
        for (int row = 0; row < height; row++) Marshal.Copy(pixels, row * stride, data.Scan0 + row * data.Stride, stride);
        picture.UnlockBits(data);
        picture.Save(path, ImageFormat.Png);
    }

    private static bool IsLit(Layout room, int[,] ground, Beam[] beams, double x, double y, int salt)
    {
        // Coils are always lit, so that their pattern shows in the dark halls they are in.
        if (room.Fittings.Any(f => x >= f.X - f.Left && x < f.X + f.Right + 1 && y >= f.Y - f.Down && y < f.Y + f.Up + 1)) return true;
        int tx = Math.Max(0, Math.Min(room.Width - 1, (int)Math.Floor(x))), ty = Math.Max(0, Math.Min(room.Height - 1, (int)Math.Floor(y)));
        if (ground[tx, ty] >= 0)
        {
            // Open to the sky: bright above, breaking up into streaks near the ground.
            double above = y - ground[tx, ty];
            if (above > 11) return true;
            double streaks = Scenery.Smooth(x * 1.3, y / 3.5, salt) * 0.65 + Scenery.Smooth(x / 3.0, y / 2.0, salt + 3) * 0.35;
            return streaks < 0.22 + Math.Max(0, above) * 0.06;
        }
        foreach (Beam beam in beams)
        {
            double dx = x - beam.X, dy = y - beam.Y, cos = Math.Cos(beam.Lean), sin = Math.Sin(beam.Lean);
            double across = dx * cos + dy * sin, along = -dx * sin + dy * cos;
            double side = Math.Abs(across) / beam.HalfWidth, end = Math.Abs(along) / beam.HalfLength;
            if (side > 1.25 || end > 1.2) continue;

            // Blotches stretched along the beam, thinning out towards its edges.
            double blotch = Scenery.Smooth(across * 1.6, along / 2.2, beam.Salt) * 0.7 + Scenery.Smooth(across * 3.3, along / 1.1, beam.Salt + 5) * 0.3;
            if (side < 1 && end < 1 && blotch > 0.36 + 0.45 * side * side + 0.4 * end * end * end) return true;
            // A few hairline rays.
            for (int i = 0; i < 4; i++)
            {
                double offset = beam.HalfWidth * (Scenery.Hash(i, beam.Salt, 61) % 240 / 100.0 - 1.2), shift = beam.HalfLength * (Scenery.Hash(i, beam.Salt, 62) % 60 / 100.0 - 0.3);
                if (Math.Abs(across - offset) < 0.11 * (1 - Math.Abs(along - shift) / (beam.HalfLength * 0.8))) return true;
            }
        }
        return false;
    }

    /// <summary>For tiles with nothing but sky overhead, the row of the ground below them. Otherwise -1.</summary>
    private static int[,] Ground(Layout room)
    {
        var ground = new int[room.Width, room.Height];
        for (int x = 0; x < room.Width; x++)
        {
            int floor = room.Height;
            while (floor > 0 && !room.Solid[x, floor - 1]) floor--;
            for (int y = 0; y < room.Height; y++) ground[x, y] = floor < room.Height && y >= floor - 1 ? floor : -1;
        }
        return ground;
    }

    /// <summary>One or two beams to a screen, placed in the tallest open stretches so that they have something to fall through.</summary>
    private static Beam[] Beams(Layout room, int salt)
    {
        if (room.Shelter) return new[] { new Beam(23, 18, 0.5, 1.4, 4, salt) };
        return room.Cameras.SelectMany((camera, screen) => Enumerable.Range(0, 2).Select(half =>
        {
            int left = (camera.X + 20) / Tile + half * 34, top = room.Height - 1 - Math.Max(0, camera.Y) / Tile, bottom = Math.Max(0, top - 37);
            int best = -1, length = 0, middle = 0;
            for (int x = Math.Max(4, left + 4); x < Math.Min(room.Width - 4, left + 30); x++)
                for (int y = bottom, run = 0; y <= top; y++)
                {
                    run = room.Solid[x, y] ? 0 : run + 1;
                    // A little chance keeps the beams from lining up from room to room.
                    int score = run + Scenery.Hash(x, screen, salt) % 7;
                    if (run > 5 && score > length) (best, length, middle) = (x, score, y - run / 2);
                }
            int roll = Scenery.Hash(screen, half, salt);
            // About a third of the half screens stay dark.
            if (best < 0 || (half == 1 && roll % 3 == 0)) return default;
            return new Beam(best, middle, (roll % 2 == 0 ? 1 : -1) * (0.35 + roll % 30 / 100.0), 3 + roll % 5, 10 + length / 2.5, roll % 1000);
        })).Where(b => b.HalfWidth > 0).ToArray();
    }
}
