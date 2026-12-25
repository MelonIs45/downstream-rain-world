using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Downstream.RoomBuilder;

/// <summary>
/// What each place sounds like, made of the game's own recordings. Volumes stay between 0.2 and 0.5, as in the game's own rooms.
/// The recordings differ a lot in loudness, so the loud ones (thunder, howling wind, caves) are turned down to leave each place's own voice audible.
/// Every place has a voice that is the same in both eras, so that the Heir can recognise it, and a second sound that shows how the world has changed.
/// </summary>
internal static class Sounds
{
    private const float ShelterVolume = 0.6f;

    private static readonly Dictionary<Style, ((string Name, float Volume) Voice, (string Name, float Volume) Before)> Places = new()
    {
        [Scenery.Dump] = (("AM_ENV-LightWind", 0.35f), ("SO_WAT-LilDrips", 0.24f)),
        [Scenery.Drains] = (("SO_WAT-OpenFlow", 0.33f), ("SO_WAT-LilDrips", 0.3f)),
        [Scenery.Terraces] = (("AM_ENV-WinterTrees", 0.36f), ("SO_WAT-RunningWater", 0.27f)),
        [Scenery.StormDrains] = (("SO_WAT-OpenFlow", 0.38f), ("AM_ENV-SubTerr", 0.27f)),
        [Scenery.Cisterns] = (("AM_ENV-LightWind", 0.4f), ("SO_WAT-DripTap", 0.27f)),
        [Scenery.Marsh] = (("AM_ENV-CricketsWnd", 0.4f), ("SO_WAT-LilDrips", 0.27f)),
        [Scenery.Rooftops] = (("AM_ENV-WinterTrees", 0.42f), ("AM_ENV-LightWind", 0.3f)),
        [Scenery.Works] = (("AM_IND-Utility02", 0.36f), ("SO_WAT-DripTap", 0.24f)),
        [Scenery.Midden] = (("AM_ENV-Outside", 0.5f), ("AM_ENV-CricketsWnd", 0.35f)),
        [Scenery.FallenWall] = (("AM_ENV-Outside", 0.5f), ("AM_ENV-CricketsWnd", 0.35f)),
        [Scenery.Diggings] = (("AM_ENV-Outside", 0.42f), ("AM_ENV-LightWind", 0.35f)),
        [Scenery.Yard] = (("AM_ENV-LightWind", 0.45f), ("AM_IND-Utility02", 0.24f)),
        [Scenery.Street] = (("AM_SUB-CaveTone", 0.4f), ("SO_WAT-LilDrips", 0.24f)),
        [Scenery.Halls] = (("AM_ENV-SubTerr", 0.5f), ("AM_SUB-BlankState", 0.3f)),
        [Scenery.OldLine] = (("AM_ENV-SubTerr", 0.46f), ("AM_SUB-CaveTone", 0.3f)),
        [Scenery.Locks] = (("AM_ENV-WallHum", 0.36f), ("SO_WAT-RunningWater", 0.3f)),
        [Scenery.Culverts] = (("SO_WAT-OpenFlow", 0.36f), ("SO_WAT-MoreDrips", 0.24f)),
        [Scenery.Flight] = (("AM_ENV-LightWind", 0.4f), ("SO_WAT-RunningWater", 0.3f)),
        [Scenery.PumpHalls] = (("AM_IND-Utility02", 0.4f), ("SO_WAT-DripTap", 0.27f)),
        [Scenery.Deeps] = (("AM_SUB-CaveTone", 0.4f), ("SO_WAT-MoreDrips", 0.27f)),
        [Scenery.Tailrace] = (("SO_WAT-RunningWater", 0.36f), ("AM_SUB-BlankState", 0.27f)),
        [Scenery.Roots] = (("AM_SUB-BlankState", 0.42f), ("AM_SUB-MysticCave2", 0.27f)),
        [Scenery.BuriedLine] = (("AM_SUB-MysticCave2", 0.35f), ("AM_SUB-BlankState", 0.27f)),
        [Scenery.Lakeside] = (("AM_SUB-CaveTone", 0.38f), ("SO_WAT-MoreDrips", 0.27f)),
        [Scenery.Temple] = (("AM_SUB-MysticCave1", 0.32f), ("AM_SUB-BlankState", 0.3f)),
        [Scenery.Beyond] = (("AM_SUB-MysticCave1", 0.32f), ("AM_ENV-LightWind", 0.3f)),
        [Scenery.WestWall] = (("AM_ENV-NatWind", 0.45f), ("AM_ENV-LightWind", 0.4f)),
        [Scenery.WestHeights] = (("AM_ENV-NatWind", 0.5f), ("AM_WIN-NiceWnd", 0.36f)),
        [Scenery.WestHalls] = (("AM_IND-Utility02", 0.3f), ("AM_ENV-WallHum", 0.3f)),
        [Scenery.EastWall] = (("AM_WIN-NiceWnd", 0.42f), ("AM_ENV-LightWind", 0.36f)),
        [Scenery.EastHeights] = (("AM_WIN-NiceWnd", 0.48f), ("AM_ENV-NatWind", 0.3f)),
        [Scenery.EastHalls] = (("AM_ENV-WallHum", 0.4f), ("AM_ENV-LightWind", 0.24f)),
        [Scenery.WestSpire] = (("AM_ENV-NatWind", 0.48f), ("AM_WIN-NiceWnd", 0.42f)),
        [Scenery.WestSpireHalls] = (("AM_ENV-LightWind", 0.36f), ("AM_ENV-WallHum", 0.24f)),
        [Scenery.EastSpire] = (("AM_WIN-NiceWnd", 0.45f), ("AM_ENV-WallHum", 0.24f)),
        [Scenery.Canopy] = (("AM_ENV-WinterTrees", 0.42f), ("AM_ENV-NatWind", 0.3f)),
        [Scenery.Moorings] = (("AM_ENV-WinterTrees", 0.42f), ("AM_ENV-LightWind", 0.3f)),
        [Scenery.CanopyWest] = (("AM_ENV-WinterTrees", 0.42f), ("AM_ENV-NatWind", 0.36f)),
        [Scenery.CanopyEast] = (("AM_ENV-WinterTrees", 0.42f), ("AM_WIN-NiceWnd", 0.36f)),
        [Scenery.CanopyHalls] = (("AM_ENV-WallHum", 0.36f), ("AM_ENV-WinterTrees", 0.3f)),
        [Scenery.EastSpireHalls] = (("AM_ENV-WallHum", 0.45f), ("AM_IND-Utility02", 0.24f)),
    };

    /// <summary>The danger music each region borrows. The game looks for some named after the region, and is silent if there is none.</summary>
    public static readonly Dictionary<string, string> DangerMusic = new()
    {
        ["DGUT"] = "gw", ["DMID"] = "lf", ["DSLU"] = "hi", ["DROT"] = "ss", ["DWWL"] = "si", ["DEWL"] = "cc", ["DSPR"] = "sl", ["DCAN"] = "su",
    };

    /// <summary>The room's line for its settings file.</summary>
    public static string Line(Layout room, Style style, Look look) => "AmbientSounds: " + string.Concat(In(room, style, look).Select((sound, i) =>
        $"OMNI><{sound.Name}.ogg><830><{650 - i * 60}><{sound.Volume.ToString("0.##", CultureInfo.InvariantCulture)}><1, "));

    private static IEnumerable<(string Name, float Volume)> In(Layout room, Style style, Look look)
    {
        (var voice, var before) = Places[style];
        if (room.Shelter)
        {
            yield return (voice.Name, voice.Volume * ShelterVolume);
            yield break;
        }
        yield return voice;
        yield return After(room, style, look) ?? before;
    }

    /// <summary>What the Heir hears over a place's own voice. Deep underground, nothing has changed.</summary>
    private static (string Name, float Volume)? After(Layout room, Style style, Look look)
    {
        bool deep = room.Underground || style == Scenery.OldLine || style == Scenery.StormDrains || style == Scenery.Street || style == Scenery.Halls || style == Scenery.Roots || style == Scenery.BuriedLine || style == Scenery.Lakeside || style == Scenery.Temple || style == Scenery.Beyond;
        if (look.Suffix == "" || deep) return null;
        bool west = look.Suffix.EndsWith("west");
        if (look.Cold > 0) return west ? ("AM_ENV-WinterHum", 0.36f) : ("AM_WIN-HowlingWnd", 0.3f);
        // The west future is quiet. In the east there is always a storm somewhere.
        return west ? ("SO_NAT-LilDrips", 0.24f) : ("AM_RAIN-QuietThunder", 0.26f);
    }
}
