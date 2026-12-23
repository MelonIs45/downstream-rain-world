using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Downstream.RoomBuilder;

/// <summary>Writes a room in the text format the game loads.</summary>
internal static class RoomFile
{
    public static void Write(Layout room, IEnumerable<(int X, int Y)> cameras, IEnumerable<(int X, int Y)> spears, string path)
    {
        string cameraLine = string.Join("|", cameras.Select(c => $"{c.X},{c.Y}"));
        // Items count from 1, down from the top left. Type 1 is a spear.
        string itemLine = string.Concat(spears.Select(s => $"1,{s.X + 1},{room.Height - s.Y}|"));

        File.WriteAllText(path, string.Join("\r\n", new[]
        {
            room.Name.ToUpperInvariant(),
            $"{room.Width}*{room.Height}|-1|0",
            "-4.0000*8.0000|0|0",
            cameraLine,
            "Border: Passable",
            itemLine,
            "", "", "",
            // The game fills in the next two the first time it loads the room.
            "0|",
            "",
            Tiles(room),
        }) + "\r\n");
    }

    public static void WriteSettings(int palette, string effects, IEnumerable<(string Type, int X, int Y)> gear,
        IEnumerable<(int Left, int Bottom, int Right, int Top)> updrafts, string path)
    {
        IEnumerable<string> items = gear.Select(g => $"{g.Type}><{g.X * 20 + 10}><{g.Y * 20 + 10}><");
        // Stops just inside the last tile, because the game includes whichever tile the corner is in.
        IEnumerable<string> drafts = updrafts.Select(u =>
            $"DownstreamUpdraft><{u.Left * 20 + 1}><{u.Bottom * 20 + 1}><{(u.Right - u.Left + 1) * 20 - 2}~{(u.Top - u.Bottom + 1) * 20 - 2}");

        File.WriteAllText(path, string.Join("\r\n", new[]
        {
            "Template: NONE",
            "DangerType: Rain",
            "RainIntensity: 0.5",
            "CeilingDrips: 0",
            "Clouds: 0.2",
            "Grime: 0.4",
            "RandomItemDensity: 0",
            $"Palette: {palette}",
            $"Effects: {effects}",
            $"PlacedObjects: {string.Join(", ", items.Concat(drafts))}, ",
            "AmbientSounds: OMNI><AM_ENV-NatWind.ogg><838><650><0.45><1, OMNI><AM_ENV-LightWind.ogg><660><650><0.42><0.9, ",
        }) + "\r\n");
    }

    private static string Tiles(Layout room)
    {
        var text = new StringBuilder();
        for (int x = 0; x < room.Width; x++)
        {
            for (int y = room.Height - 1; y >= 0; y--)
            {
                int pipe = room.Pipe.IndexOf((x, y));
                if (pipe == 0) text.Append("4,3");
                else if (pipe == room.Pipe.Count - 1 && pipe > 0) text.Append("1,4,3");
                else if (pipe > 0) text.Append("1,3");
                else
                {
                    text.Append(room.Solid[x, y] ? '1' : '0');
                    if (!room.Solid[x, y])
                    {
                        if (room.VerticalPole[x, y]) text.Append(",1");
                        if (room.HorizontalPole[x, y]) text.Append(",2");
                        if (room.Backing[x, y]) text.Append(",6");
                    }
                }
                text.Append('|');
            }
        }
        return text.ToString();
    }
}
