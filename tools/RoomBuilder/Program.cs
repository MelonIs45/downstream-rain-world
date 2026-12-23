using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Downstream.RoomBuilder;

internal static class Program
{
    // Three screens, stacked, with a little overlap.
    private static readonly (int X, int Y)[] Cameras = { (-20, -20), (-20, 740), (-20, 1500) };

    /// <summary>Usage: RoomBuilder (mod folder) [palette.png preview.png]...</summary>
    private static int Main(string[] args)
    {
        if (args.Length < 1 || args.Length % 2 == 0)
        {
            Console.Error.WriteLine("Usage: RoomBuilder <mod folder> [<palette.png> <preview.png>]...");
            return 1;
        }

        Layout room = WestWallTest.Build();
        string folder = Path.Combine(args[0], "world", "su-rooms");
        Directory.CreateDirectory(folder);
        RoomFile.Write(room, Cameras, new[] { (20, 6), (24, 6), (50, 63) }, Path.Combine(folder, room.Name + ".txt"));

        foreach (var era in WestWallTest.Eras)
            RoomFile.WriteSettings(era.Palette, era.Effects, WestWallTest.Gear, WestWallTest.Updrafts, Path.Combine(folder, $"{room.Name}_settings{era.Suffix}.txt"));

        var painter = new Painter(room);
        var screens = new Bitmap[Cameras.Length];
        for (int i = 0; i < Cameras.Length; i++)
        {
            screens[i] = painter.Paint(Cameras[i].X, Cameras[i].Y);
            screens[i].Save(Path.Combine(folder, $"{room.Name}_{i + 1}.png"), ImageFormat.Png);
        }

        for (int i = 1; i < args.Length; i += 2) SavePreview(screens, args[i], args[i + 1]);
        Console.WriteLine($"Built {room.Name}: {room.Width} x {room.Height} tiles, {Cameras.Length} screens");
        return 0;
    }

    private static void SavePreview(Bitmap[] screens, string palettePath, string outputPath)
    {
        const int Step = 2;
        using var palette = new Bitmap(palettePath);
        using var sheet = new Bitmap(Painter.ImageWidth / Step, (Cameras[Cameras.Length - 1].Y - Cameras[0].Y + Painter.ImageHeight) / Step);
        using var graphics = Graphics.FromImage(sheet);
        for (int i = 0; i < screens.Length; i++)
        {
            using Bitmap coloured = Preview.Colour(screens[i], palette, Step);
            graphics.DrawImage(coloured, 0, (Cameras[i].Y - Cameras[0].Y) / Step, coloured.Width, coloured.Height);
        }
        sheet.Save(outputPath, ImageFormat.Png);
    }
}
