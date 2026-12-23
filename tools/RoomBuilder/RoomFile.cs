using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Downstream.RoomBuilder;

/// <summary>The colours and weather of one era in one region.</summary>
/// <param name="Along">The palette at the far end of the journey. How much of it is mixed in depends on how far along the room is.</param>
/// <param name="PlantColours">The game's numbers for the two colours plants and signs are drawn in.</param>
internal sealed record Look(string Suffix, int Palette, string Effects, int? Along = null, (int A, int B)? PlantColours = null, bool Floods = false);

/// <summary>Writes a room in the text format the game loads.</summary>
internal static class RoomFile
{
    public static void Write(Layout room, string path)
    {
        // Items count from 1, down from the top left. Type 1 is a spear.
        string items = string.Concat(room.Spears.Select(s => $"1,{s.X + 1},{room.Height - s.Y}|"));

        File.WriteAllText(path, string.Join("\r\n", new[]
        {
            room.Name.ToUpperInvariant(),
            $"{room.Width}*{room.Height}|{room.WaterLevel}|0",
            "-4.0000*8.0000|0|0",
            string.Join("|", room.Cameras.Select(c => $"{c.X},{c.Y}")),
            room.OpenBorder ? "Border: Passable" : "Border: Solid",
            items,
            "", "", "",
            // The game fills in the next two the first time it loads the room.
            "0|",
            "",
            Tiles(room),
        }) + "\r\n");
    }

    public static void WriteSettings(Layout room, Look look, string path)
    {
        File.WriteAllText(path, string.Join("\r\n", new[]
        {
            "Template: NONE",
            room.Shelter || room.Gate || room.Dry ? "DangerType: None" : look.Floods ? "DangerType: FloodAndRain" : "DangerType: Rain",
            "RainIntensity: 0.5",
            "CeilingDrips: 0",
            "Clouds: 0.2",
            "Grime: 0.4",
            "RandomItemDensity: 0",
            $"Palette: {look.Palette}",
            // One amount for each screen.
            look.Along is { } end ? $"FadePalette: {end}{string.Concat(room.Progress.Select(amount => ", " + amount.ToString("0.###", CultureInfo.InvariantCulture)))}" : "",
            look.PlantColours is { } colours ? $"EffectColorA: {colours.A}\r\nEffectColorB: {colours.B}" : "",
            $"Effects: {look.Effects}",
            $"PlacedObjects: {string.Concat(room.Placed.Select(p => p + ", "))}",
            room.OpenBorder
                ? "AmbientSounds: OMNI><AM_ENV-NatWind.ogg><838><650><0.45><1, OMNI><AM_ENV-LightWind.ogg><660><650><0.42><0.9, "
                : "AmbientSounds: OMNI><AM_ENV-Outside.ogg><830><650><0.3><0.8, OMNI><SO_WAT-ProperDrips.ogg><490><650><0.26><1, ",
        }.Where(line => line != "")) + "\r\n");
    }

    private static string Tiles(Layout room)
    {
        var text = new StringBuilder();
        for (int x = 0; x < room.Width; x++)
            for (int y = room.Height - 1; y >= 0; y--)
                text.Append(Tile(room, x, y)).Append('|');
        return text.ToString();
    }

    private static string Tile(Layout room, int x, int y)
    {
        foreach (Pipe pipe in room.Pipes)
        {
            int step = pipe.Path.IndexOf((x, y));
            if (step == 0) return "4,3";
            if (step == pipe.Path.Count - 1) return pipe.Kind switch { PipeKind.Exit => "1,4,3", PipeKind.Den => "1,5,3", _ => "1,12,3" };
            if (step > 0) return "1,3";
        }
        if (room.Solid[x, y]) return "1";
        // Rained keeps a pole that crosses a slope, so the walls have to as well.
        if (room.Slope[x, y] && !room.VerticalPole[x, y] && !room.HorizontalPole[x, y]) return "2";
        return (room.Slope[x, y] ? "2" : room.Thin[x, y] ? "3" : "0") + (room.VerticalPole[x, y] ? ",1" : "") + (room.HorizontalPole[x, y] ? ",2" : "") + (room.Backing[x, y] ? ",6" : "");
    }
}
