using System.Collections.Generic;

namespace Downstream.RoomBuilder;

/// <summary>A room on a grid of 20-pixel tiles. (0, 0) is the bottom left, as in the game.</summary>
internal sealed class Layout
{
    public readonly string Name;
    public readonly int Width;
    public readonly int Height;
    public readonly bool[,] Solid;
    public readonly bool[,] VerticalPole;
    public readonly bool[,] HorizontalPole;
    /// <summary>A back wall behind open tiles, which slugcats can't use but which shows in the art.</summary>
    public readonly bool[,] Backing;
    public readonly List<(int X, int Y)> Pipe = new();

    public Layout(string name, int width, int height)
    {
        Name = name;
        Width = width;
        Height = height;
        Solid = new bool[width, height];
        VerticalPole = new bool[width, height];
        HorizontalPole = new bool[width, height];
        Backing = new bool[width, height];
    }

    /// <summary>Fills a rectangle. All four edges are included.</summary>
    public void Fill(bool[,] layer, int left, int bottom, int right, int top, bool value = true)
    {
        for (int x = left; x <= right; x++)
            for (int y = bottom; y <= top; y++)
                layer[x, y] = value;
    }

    /// <summary>Outside the room counts as the nearest tile inside it, which is also how the game treats it.</summary>
    public static bool At(bool[,] layer, int x, int y)
    {
        int width = layer.GetLength(0), height = layer.GetLength(1);
        return layer[x < 0 ? 0 : x >= width ? width - 1 : x, y < 0 ? 0 : y >= height ? height - 1 : y];
    }
}
