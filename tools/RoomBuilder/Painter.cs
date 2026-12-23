using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Downstream.RoomBuilder;

/// <summary>
/// Draws a room in the game's own format: each pixel stores how deep it is, which way it faces and whether it is lit,
/// and the game adds colour from the room's palette. Rough art, to be replaced by hand-made rooms later.
/// </summary>
internal sealed class Painter
{
    public const int ImageWidth = 1400;
    public const int ImageHeight = 800;
    private const int Depths = 30;
    private const int Tile = 20;

    private readonly Layout room;

    public Painter(Layout room) => this.room = room;

    /// <param name="left">The image's left edge, in pixels from the left of the room.</param>
    /// <param name="top">The image's top edge, in pixels down from the top of the room.</param>
    public Bitmap Paint(int left, int top)
    {
        var depth = new int[ImageWidth, ImageHeight];
        var lit = new bool[ImageWidth, ImageHeight];

        Parallel.For(0, ImageHeight, py =>
        {
            for (int px = 0; px < ImageWidth; px++)
            {
                depth[px, py] = Depths;
                for (int d = 0; d < Depths; d++)
                {
                    // Deeper layers shrink towards the middle, which is what gives rooms their perspective.
                    float spread = 1f + 0.0025f * (d - 5);
                    float x = left + 700 + (px - 700) * spread;
                    float y = room.Height * Tile - (top + 267 + (py - 267) * spread);
                    if (!Filled(x, y, d)) continue;
                    depth[px, py] = d;
                    lit[px, py] = IsLit(x, y, d);
                    break;
                }
            }
        });

        var pixels = new byte[ImageWidth * ImageHeight * 4];
        Parallel.For(0, ImageHeight, py =>
        {
            for (int px = 0; px < ImageWidth; px++)
            {
                int d = depth[px, py];
                int red = 255, other = 255;
                if (d < Depths)
                {
                    red = 1 + d + 30 * Facing(depth, px, py) + (lit[px, py] ? 90 : 0);
                    other = 0;
                }
                int i = (py * ImageWidth + px) * 4;
                pixels[i] = (byte)other;
                pixels[i + 1] = (byte)other;
                pixels[i + 2] = (byte)red;
                pixels[i + 3] = 255;
            }
        });

        var image = new Bitmap(ImageWidth, ImageHeight, PixelFormat.Format32bppArgb);
        var data = image.LockBits(new Rectangle(0, 0, ImageWidth, ImageHeight), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
        image.UnlockBits(data);
        return image;
    }

    /// <summary>2 faces the light, 0 faces away, 1 is flat.</summary>
    private static int Facing(int[,] depth, int px, int py)
    {
        int At(int x, int y) => depth[Math.Max(0, Math.Min(ImageWidth - 1, x)), Math.Max(0, Math.Min(ImageHeight - 1, y))];
        int here = At(px, py);
        int towardsLight = Math.Max(At(px, py - 2), At(px - 2, py)) - here;
        int awayFromLight = Math.Max(At(px, py + 2), At(px + 2, py)) - here;
        if (towardsLight > 1) return 2;
        if (awayFromLight > 1) return 0;

        // Stains and wear, stretched downwards as if by rain.
        float wear = Noise(px * 0.05f, py * 0.012f, 7) + (Hash(px / 2, py / 2, 3) - 0.5f) * 0.35f;
        return wear > 0.78f ? 2 : wear < 0.24f ? 0 : 1;
    }

    private bool Filled(float x, float y, int d)
    {
        int tx = Floor(x / Tile), ty = Floor(y / Tile);
        if (d < 10)
        {
            if (Layout.At(room.Solid, tx, ty) && !IsPipeMouth(tx, ty)) return d >= PanelDepth(x, y, tx, ty);
            return d is >= 4 and <= 6 && IsPole(x, y, tx, ty);
        }
        bool backing = Layout.At(room.Backing, tx, ty) || Layout.At(room.Solid, tx, ty);
        if (d < 20) return backing && d >= 10 && IsFrame(x, y, d);
        if (d >= 26 && IsSkyline(x, y, d)) return true;
        return backing && d >= 20 + (int)(Noise(x * 0.02f, y * 0.02f, 21) * 6) && !IsWindow(x, y);
    }

    private bool IsPipeMouth(int tx, int ty) => room.Pipe.Count > 0 && room.Pipe[0] == (tx, ty);

    private bool IsPole(float x, float y, int tx, int ty)
    {
        if (Layout.At(room.VerticalPole, tx, ty) && Math.Abs(x - (tx + 0.5f) * Tile) < 2.5f) return true;
        return Layout.At(room.HorizontalPole, tx, ty) && Math.Abs(y - (ty + 0.5f) * Tile) < 2.5f;
    }

    /// <summary>How far back the front of the wall is here: big plates at slightly different depths, with seams between.</summary>
    private int PanelDepth(float x, float y, int tx, int ty)
    {
        int row = Floor(ty / 4f);
        int shift = (int)(Hash(row, 0, 11) * 6);
        int column = Floor((tx + shift) / 6f);
        float inX = x - (column * 6 - shift) * Tile, inY = y - row * 4 * Tile;

        // The edges of ledges stay sharp, so you can see exactly where it is safe to stand.
        bool edge = !Layout.At(room.Solid, tx - 1, ty) || !Layout.At(room.Solid, tx + 1, ty)
            || !Layout.At(room.Solid, tx, ty + 1) || !Layout.At(room.Solid, tx, ty - 1);
        if (edge) return Hash((int)x / 3, (int)y / 3, 5) > 0.93f ? 1 : 0;

        if (inX < 3 || inY < 3) return 5;
        int plate = 1 + (int)(Hash(column, row, 13) * 3);
        // Bolts in the corners.
        float boltX = Math.Min(inX, 6 * Tile - inX) - 12, boltY = Math.Min(inY, 4 * Tile - inY) - 12;
        if (boltX * boltX + boltY * boltY < 10) return plate - 1;
        // Some plates have vents, and some have broken away.
        float kind = Hash(column, row, 17);
        bool inside = inX > 24 && inX < 96 && inY > 18 && inY < 62;
        if (kind > 0.8f && inside) return (int)inY % 10 < 5 ? plate + 4 : plate;
        if (kind < 0.16f && inside && Noise(x * 0.06f, y * 0.06f, 19) > 0.42f) return 9;
        return plate + (Noise(x * 0.09f, y * 0.09f, 23) > 0.74f ? 1 : 0);
    }

    /// <summary>Girders in the middle distance.</summary>
    private static bool IsFrame(float x, float y, int d)
    {
        float gx = Mod(x, 80), gy = Mod(y, 120);
        if (d >= 13 && (gx < 12 || gy < 12)) return true;
        float slant = Math.Abs(Mod(x + y * (80f / 120f), 80) - 40);
        return d >= 15 && slant < 4;
    }

    /// <summary>Broken towers far off in the haze, so the sky isn't empty.</summary>
    private static bool IsSkyline(float x, float y, int d)
    {
        int slot = Floor(x / 90f);
        float inSlot = Mod(x, 90) - 45;
        float height = 250 + Hash(slot, d / 2, 41) * 1000 * Hash(slot, 7, 43);
        float width = 14 + Hash(slot, 3, 47) * 26 - Math.Max(0, y - height * 0.7f) * 0.03f;
        float ragged = Noise(x * 0.15f, 0, 53) * 60;
        // The haze swallows anything further than this, and leaves the nearer sky open.
        return d >= 26 + (int)(Hash(slot, 1, 59) * 4) && Math.Abs(inSlot) < width && y < height - ragged;
    }

    private static bool IsWindow(float x, float y) => Hash(Floor(x / 80), Floor(y / 120), 29) > 0.7f;

    private bool IsLit(float x, float y, int d)
    {
        // The far towers stay flat and dim, so they sit behind the haze.
        if (d >= 26 && IsSkyline(x, y, d)) return false;

        // Things nearer the viewer cast shadows on what is behind them.
        for (int near = d - 1; near >= 0; near--)
            if (Filled(x - (d - near) * 1.6f, y + (d - near) * 2.4f, near)) return false;

        // Shelves overhead cast longer shadows down the wall.
        if (d < 4) return true;
        for (int step = 1; step <= 14; step++)
        {
            float distance = step * 14 + Noise(x * 0.03f, y * 0.03f, 31) * 30;
            if (Layout.At(room.Solid, Floor((x - distance * 0.55f) / Tile), Floor((y + distance) / Tile))) return false;
        }
        return true;
    }

    private static int Floor(float value) => (int)Math.Floor(value);

    private static float Mod(float value, float size) => value - size * (float)Math.Floor(value / size);

    private static float Hash(int x, int y, int seed)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 2147483647);
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) & 0xFFFFFF) / 16777216f;
        }
    }

    private static float Noise(float x, float y, int seed)
    {
        int ix = Floor(x), iy = Floor(y);
        float fx = x - ix, fy = y - iy;
        fx = fx * fx * (3 - 2 * fx);
        fy = fy * fy * (3 - 2 * fy);
        float bottom = Hash(ix, iy, seed) * (1 - fx) + Hash(ix + 1, iy, seed) * fx;
        float top = Hash(ix, iy + 1, seed) * (1 - fx) + Hash(ix + 1, iy + 1, seed) * fx;
        return bottom * (1 - fy) + top * fy;
    }
}
