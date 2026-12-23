using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace Downstream.RoomBuilder;

internal static class Program
{
    private static readonly Look[] WallTestLooks =
    {
        new("", 29, "Fog-0.3-20-20, Flies-0.1-20-20, "),
        new("-downstreamheirwest", 13, "Fog-0.4-20-20, Desaturation-0.2-20-20, "),
        new("-downstreamheireast", 14, "Fog-0.35-20-20, "),
    };

    /// <summary>
    /// Writes everything about the rooms except their pictures, plus the data Rained needs to draw those.
    /// build_rooms.sh runs this and then Rained.
    /// </summary>
    private static int Main(string[] args)
    {
        if (args.Length == 5 && args[0] == "preview")
        {
            SavePreview(args[1], args[2], args[3], args[4]);
            return 0;
        }
        if (args.Length != 2)
        {
            Console.Error.WriteLine("Usage: RoomBuilder <mod folder> <scenery folder>\n       RoomBuilder preview <room> <folder of screens> <palette image> <output image>");
            return 1;
        }
        string mod = args[0];

        var rooms = new List<(Layout Room, Look[] Looks)> { (WestWallTest.Build(), WallTestLooks) };
        List<RegionPlan> regions = Slice.Build();
        foreach (RegionPlan region in regions)
        {
            WorldFiles.Write(region, mod);
            // Both regions share the gate, so only write it once.
            rooms.AddRange(region.Rooms.Where(r => rooms.All(done => done.Room != r.Room)).Select(r => (r.Room, region.Looks)));
        }

        string modify = Path.Combine(mod, "modify", "world");
        WorldFiles.WriteLines(Path.Combine(modify, "regions.txt"), regions.Select(r => "[ADD]" + r.Code));
        WorldFiles.WriteLines(Path.Combine(modify, "gates", "egates.txt"), new[] { "[ADD]" + Slice.GateName.ToUpperInvariant() });
        // Karma to go up, then karma to come back.
        WorldFiles.WriteLines(Path.Combine(modify, "gates", "locks.txt"), new[] { $"[ADD]{Slice.GateName.ToUpperInvariant()} : 2 : 1" });

        foreach ((Layout room, Look[] looks) in rooms)
        {
            string folder = Path.Combine(mod, "world", room.Gate ? "gates" : room.Name.Split('_')[0] + "-rooms");
            Directory.CreateDirectory(folder);
            RoomFile.Write(room, Path.Combine(folder, room.Name + ".txt"));
            foreach (Look look in looks) RoomFile.WriteSettings(room, look, Path.Combine(folder, $"{room.Name}_settings{look.Suffix}.txt"));

            bool gutter = room.Name.StartsWith("dgut") || room.Gate;
            Scenery.Write(room, gutter ? Scenery.Gutterlands : Scenery.WestWall, Path.Combine(args[1], room.Name + ".lua"));
            Console.WriteLine($"{room.Name}: {room.Width} x {room.Height} tiles, {room.Cameras.Count} screens");
        }
        return 0;
    }

    /// <summary>Joins a room's screens and colours them the way the game would.</summary>
    private static void SavePreview(string name, string folder, string palettePath, string outputPath)
    {
        const int Step = 2, ImageWidth = 1400, ImageHeight = 800;
        Layout room = Slice.Build().SelectMany(r => r.Rooms).Select(r => r.Room).Append(WestWallTest.Build()).First(r => r.Name == name);
        using var palette = new Bitmap(palettePath);
        int left = room.Cameras.Min(c => c.X), top = room.Cameras.Min(c => c.Y);
        using var sheet = new Bitmap((room.Cameras.Max(c => c.X) - left + ImageWidth) / Step, (room.Cameras.Max(c => c.Y) - top + ImageHeight) / Step);
        using var graphics = Graphics.FromImage(sheet);
        for (int i = 0; i < room.Cameras.Count; i++)
        {
            using var screen = new Bitmap(Path.Combine(folder, $"{name}_{i + 1}.png"));
            using Bitmap coloured = Preview.Colour(screen, palette, Step);
            graphics.DrawImage(coloured, (room.Cameras[i].X - left) / Step, (room.Cameras[i].Y - top) / Step, coloured.Width, coloured.Height);
        }
        sheet.Save(outputPath, ImageFormat.Png);
    }
}
