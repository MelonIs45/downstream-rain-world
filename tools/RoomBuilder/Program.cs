using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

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
        if (args.Length is 5 or 6 or 7 && args[0] == "preview")
        {
            using var palette = new Bitmap(args[3]);
            if (args.Length == 7)
            {
                using var other = new Bitmap(args[5]);
                Fade(palette, other, float.Parse(args[6], System.Globalization.CultureInfo.InvariantCulture));
            }
            using Bitmap? end = args.Length == 6 ? new Bitmap(args[5]) : null;
            SavePreview(args[1], args[2], palette, end, args[4]);
            return 0;
        }
        if (args.Length != 2)
        {
            Console.Error.WriteLine("Usage: RoomBuilder <mod folder> <scenery folder>\n       RoomBuilder preview <room> <folder of screens> <palette image> <output image> [<palette to fade to> [<amount from 0 to 1>]]\nWithout an amount, each screen fades by how far along the way it is, as in the game.");
            return 1;
        }
        string mod = args[0];

        var rooms = new List<(Layout Room, Style Style, Look[] Looks)> { (WestWallTest.Build(), Scenery.WestWall, WallTestLooks) };
        List<RegionPlan> regions = Slice.Build();
        foreach (RegionPlan region in regions)
        {
            WorldFiles.Write(region, mod);
            // Two regions share each gate, so only write it once.
            rooms.AddRange(region.Rooms.Where(r => rooms.All(done => done.Room != r.Room)).Select(r => (r.Room, region.Dressing(r.Room).Style, region.Dressing(r.Room).Looks)));
            rooms.AddRange(region.Changed.Select(c => (c.Instead, region.Dressing(c.Instead).Style, region.Dressing(c.Instead).Looks)));
        }

        string modify = Path.Combine(mod, "modify", "world");
        WorldFiles.WriteLines(Path.Combine(modify, "regions.txt"), regions.Select(r => "[ADD]" + r.Code));
        WorldFiles.WriteLines(Path.Combine(modify, "gates", "egates.txt"), Slice.Gates.Select(g => "[ADD]" + g.Name.ToUpperInvariant()));
        // Karma to go up, then karma to come back.
        WorldFiles.WriteLines(Path.Combine(modify, "gates", "locks.txt"), Slice.Gates.Select(g => $"[ADD]{g.Name.ToUpperInvariant()} : {g.FromLeft} : {g.FromRight}{(g.Swapped ? " : SWAPMAPSYMBOL" : "")}"));

        // Each room has files of its own, so several can be written at once. The list keeps its order.
        Parallel.ForEach(rooms, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) }, dressed =>
        {
            (Layout room, Style style, Look[] looks) = dressed;
            string folder = Path.Combine(mod, "world", room.Gate ? "gates" : room.Name.Split('_')[0] + "-rooms");
            Directory.CreateDirectory(folder);
            RoomFile.Write(room, Path.Combine(folder, room.Name + ".txt"));
            foreach (Look look in looks) RoomFile.WriteSettings(room, style, look, Path.Combine(folder, $"{room.Name}_settings{look.Suffix}.txt"));

            Scenery.Write(room, style, Path.Combine(args[1], room.Name + ".lua"));
        });
        foreach ((Layout room, _, _) in rooms) Console.WriteLine($"{room.Name}: {room.Width} x {room.Height} tiles, {room.Cameras.Count} screens");
        return 0;
    }

    /// <summary>Mixes one palette into another, as the game's FadePalette setting does.</summary>
    private static void Fade(Bitmap palette, Bitmap other, float amount)
    {
        for (int x = 0; x < palette.Width; x++)
            for (int y = 0; y < palette.Height; y++)
            {
                Color a = palette.GetPixel(x, y), b = other.GetPixel(x, y);
                int Mix(int from, int to) => (int)(from + (to - from) * amount);
                palette.SetPixel(x, y, Color.FromArgb(Mix(a.R, b.R), Mix(a.G, b.G), Mix(a.B, b.B)));
            }
    }

    /// <summary>Joins a room's screens and colours them the way the game would.</summary>
    private static void SavePreview(string name, string folder, Bitmap palette, Bitmap? end, string outputPath)
    {
        const int Step = 2, ImageWidth = 1400, ImageHeight = 800;
        Layout? known = Slice.Build().SelectMany(r => r.Rooms.Select(p => p.Room).Concat(r.Changed.Select(c => c.Instead))).Append(WestWallTest.Build()).FirstOrDefault(r => r.Name == name);
        // For rooms from anywhere else, just show the first screen.
        var room = known ?? new Layout(name, 1, 1) { Cameras = { (0, 0) } };
        int left = room.Cameras.Min(c => c.X), top = room.Cameras.Min(c => c.Y);
        using var sheet = new Bitmap((room.Cameras.Max(c => c.X) - left + ImageWidth) / Step, (room.Cameras.Max(c => c.Y) - top + ImageHeight) / Step);
        using var graphics = Graphics.FromImage(sheet);
        for (int i = 0; i < room.Cameras.Count; i++)
        {
            using var screen = new Bitmap(Path.Combine(folder, $"{name}_{i + 1}.png"));
            using var colours = new Bitmap(palette);
            if (end != null) Fade(colours, end, (float)room.Progress[i]);
            using Bitmap coloured = Preview.Colour(screen, colours, Step);
            graphics.DrawImage(coloured, (room.Cameras[i].X - left) / Step, (room.Cameras[i].Y - top) / Step, coloured.Width, coloured.Height);
        }
        sheet.Save(outputPath, ImageFormat.Png);
    }
}
