using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace Downstream.RoomBuilder;

/// <summary>Writes the files that turn a set of rooms into a region: connections, creatures, names and the in-game map.</summary>
internal static class WorldFiles
{
    public static void Write(RegionPlan region, string mod)
    {
        string folder = Path.Combine(mod, "world", region.Code.ToLowerInvariant());
        Directory.CreateDirectory(folder);
        string code = region.Code.ToLowerInvariant();

        var lines = new List<string>();
        if (region.Changed.Count > 0)
        {
            lines.Add("CONDITIONAL LINKS");
            lines.AddRange(region.Changed.Select(c => $"{c.Timeline} : REPLACEROOM : {c.Room} : {c.Instead.Name.ToUpperInvariant()}"));
            lines.Add("END CONDITIONAL LINKS");
            lines.Add("");
        }
        lines.Add("ROOMS");
        foreach ((Layout room, _, _) in region.Rooms)
        {
            // Rooms on the far side of a gate belong to the other region.
            IEnumerable<string> exits = room.NumberedPipes().Where(p => p.Kind == PipeKind.Exit)
                .Select(p => IsHere(region, p.Target) ? p.Target : "DISCONNECTED");
            string tag = room.Shelter ? " : SHELTER" : room.Gate ? " : GATE" : room.Tag != "" ? " : " + room.Tag : "";
            lines.Add($"{room.Name.ToUpperInvariant()} : {string.Join(", ", exits)}{tag}");
        }
        lines.Add("END ROOMS");
        lines.Add("");
        lines.Add("CREATURES");
        foreach ((string timelines, string name, string spawns) in region.Creatures)
        {
            // {0} is the room's first den, counting from the top left, {1} the next, and so on.
            object[] dens = name == "OFFSCREEN" ? new object[] { 0 }
                : Find(region, name).NumberedPipes().Select((pipe, number) => (pipe, number)).Where(p => p.pipe.Kind == PipeKind.Den).Select(p => (object)p.number).ToArray();
            if (dens.Length == 0) throw new InvalidOperationException($"{name} has creatures but no den");
            lines.Add($"({timelines}){name} : {string.Format(spawns, dens)}");
        }
        lines.Add("END CREATURES");
        lines.Add("");
        lines.Add("BAT MIGRATION BLOCKAGES");
        lines.Add("END BAT MIGRATION BLOCKAGES");
        WriteLines(Path.Combine(folder, $"world_{code}.txt"), lines);

        WriteLines(Path.Combine(folder, "displayname.txt"), new[] { region.Title });
        WriteLines(Path.Combine(folder, "properties.txt"), new[]
        {
            $"Palette: {region.Looks[0].Palette}",
            "overseersSpawnChance: 0",
            "overseersMin: 0",
            "overseersMax: 0",
            "playerGuideOverseerSpawnChance: 0.0",
            $"proceduralMusicBank: {Sounds.DangerMusic[region.Code]}",
            $"Subregion: {region.Title}",
        }.Concat(region.Named.Select(n => $"Subregion: {n.Name}")).Concat(region.CloudsFrom is { } from && region.CloudsTo is { } to ? new[] { $"cloudsStart: {from}", $"cloudsEnd: {to}" } : new string[0])
            .Concat(region.Attractions.Select(a => $"Room_Attr: {a.Room}: {a.Opinions}")));
        foreach (string room in region.Quiet.Concat(region.Named.SelectMany(n => n.Rooms)))
            if (!IsHere(region, room)) throw new InvalidOperationException($"{room} is named in {region.Code} but isn't in it");
        WriteMap(region, folder, code);
    }

    private static bool IsHere(RegionPlan region, string name) =>
        region.Rooms.Any(r => string.Equals(r.Room.Name, name, StringComparison.OrdinalIgnoreCase));

    private static Layout Find(RegionPlan region, string name) =>
        region.Rooms.First(r => string.Equals(r.Room.Name, name, StringComparison.OrdinalIgnoreCase)).Room;

    /// <summary>
    /// One pixel per tile, three layers stacked, in the colours the game's own maps use. Green is off the map, black is solid and bright red is open.
    /// Dim red is for poles, slopes and thin floors, which the game draws as white lines, so open space must never be dim. Blue is added under water.
    /// </summary>
    private static void WriteMap(RegionPlan region, string folder, string code)
    {
        const int Margin = 10;
        // The game shifts everything so that the lowest and leftmost room is at the edge of the picture, and counts the den for things off screen, which is at 0,0.
        // Without room for that, a region that is all above it is looked up in the wrong place, and its map stays empty.
        int left = Math.Min(0, region.Rooms.Min(r => r.X - r.Room.Width / 2)), bottom = Math.Min(0, region.Rooms.Min(r => r.Y - r.Room.Height / 2));
        int width = region.Rooms.Max(r => r.X - r.Room.Width / 2 + r.Room.Width) - left + Margin * 2;
        int height = region.Rooms.Max(r => r.Y - r.Room.Height / 2 + r.Room.Height) - bottom + Margin * 2;

        using var map = new Bitmap(width, height * 3, PixelFormat.Format32bppArgb);
        using (var graphics = Graphics.FromImage(map)) graphics.Clear(Color.FromArgb(0, 255, 0));

        var text = new List<string>();
        // Each room is a full black box with its open space cut out. All the boxes go down first, so that one can't cover another room's space.
        foreach (bool solid in new[] { true, false })
        foreach ((Layout room, int x, int y) in region.Rooms)
        {
            // The game measures map positions in thirds of a tile. The first pair is the player's map, the second the developer one.
            if (solid) text.Add($"{room.Name.ToUpperInvariant()}: {x * 3}><{y * 3}><{x * 3}><{y * 3}><0><{region.NameOf(room)}");
            int fromX = x - room.Width / 2 - left + Margin, fromY = y - room.Height / 2 - bottom + Margin;
            for (int tx = 0; tx < room.Width; tx++)
                for (int ty = 0; ty < room.Height; ty++)
                {
                    if (room.Solid[tx, ty] != solid) continue;
                    Color colour = solid ? Color.Black : Color.FromArgb(room.VerticalPole[tx, ty] || room.HorizontalPole[tx, ty] || room.Slope[tx, ty] || room.Thin[tx, ty] ? 153 : 255, 0, ty <= room.WaterLevel ? 255 : 0);
                    // Images count down from the top. The game counts up, with the first layer at the bottom.
                    map.SetPixel(fromX + tx, height * 3 - 1 - (fromY + ty), colour);
                }
        }

        var done = new HashSet<string>();
        foreach ((Layout room, _, _) in region.Rooms)
            foreach (Pipe pipe in room.Pipes.Where(p => p.Kind == PipeKind.Exit && IsHere(region, p.Target)))
            {
                Layout other = Find(region, pipe.Target);
                Pipe back = other.Pipes.First(p => string.Equals(p.Target, room.Name, StringComparison.OrdinalIgnoreCase));
                string pair = string.Join("|", new[] { room.Name, other.Name }.OrderBy(n => n));
                if (!done.Add(pair)) continue;
                text.Add($"Connection: {room.Name.ToUpperInvariant()},{other.Name.ToUpperInvariant()},{pipe.Mouth.X},{pipe.Mouth.Y},{back.Mouth.X},{back.Mouth.Y},{Side(pipe)},{Side(back)}");
            }

        map.Save(Path.Combine(folder, $"map_{code}.png"), ImageFormat.Png);
        WriteLines(Path.Combine(folder, $"map_{code}.txt"), text);
    }

    /// <summary>Which way out of the wall the pipe opens: 0 left, 1 down, 2 right, 3 up.</summary>
    private static int Side(Pipe pipe)
    {
        int dx = pipe.Path[0].X - pipe.Path[1].X, dy = pipe.Path[0].Y - pipe.Path[1].Y;
        return dx < 0 ? 0 : dy < 0 ? 1 : dx > 0 ? 2 : 3;
    }

    public static void WriteLines(string path, IEnumerable<string> lines)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, string.Join("\r\n", lines) + "\r\n");
    }
}
