namespace Downstream.Sluice;

/// <summary>Works out how high water stands in the low regions. Kept apart from the game so it can be tested.</summary>
internal static class WaterLevels
{
    /// <summary>
    /// The room's own level is what the Forebear finds. Opening the sluice floods the lowlands in both eras.
    /// If it stayed shut, centuries later they have dried out.
    /// </summary>
    public static int Choose(bool heir, bool open, int normal, int drained, int flooded) => open ? flooded : heir ? drained : normal;

    /// <summary>A room file's second line is its size, the row its water reaches and whether the water is in front. This swaps the middle one.</summary>
    public static string Rewrite(string line, int level)
    {
        string[] parts = line.Split('|');
        if (parts.Length < 2) return level < 0 ? line : $"{line}|{level}|0";
        parts[1] = level < 0 ? "-1" : level.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return string.Join("|", parts);
    }

    public static int Read(string line)
    {
        string[] parts = line.Split('|');
        return parts.Length > 1 && int.TryParse(parts[1], out int level) ? level : -1;
    }

    /// <summary>Finds the levels in the text of a room's settings file.</summary>
    public static bool TryFind(string settings, out int drained, out int flooded)
    {
        const string start = "DownstreamSluiceWater><0><0><";
        drained = flooded = -1;
        int at = settings.IndexOf(start, System.StringComparison.Ordinal);
        if (at < 0) return false;
        at += start.Length;
        int end = settings.IndexOfAny(new[] { ',', '<', '\r', '\n' }, at);
        return TryParse(settings.Substring(at, (end < 0 ? settings.Length : end) - at).Trim(), out drained, out flooded);
    }

    /// <summary>Reads "drained~flooded".</summary>
    public static bool TryParse(string text, out int drained, out int flooded)
    {
        drained = flooded = -1;
        string[] parts = text.Split('~');
        return parts.Length >= 2 && int.TryParse(parts[0], out drained) && int.TryParse(parts[1], out flooded);
    }
}
