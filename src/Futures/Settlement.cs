using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Downstream.Gate;
using Downstream.History;
using UnityEngine;

namespace Downstream.Futures;

internal enum Settled { Ruin, Camp, Town }

/// <summary>What became of the scavengers in the Middens. It depends on how the Forebear last stood with them.</summary>
internal static class Settlement
{
    public const string Region = "DMID";

    /// <summary>In room settings: a lantern on a stick, with who lights it. 0 is always lit, 1 needs a camp and 2 needs a town. Saved, so don't rename it.</summary>
    public static PlacedObject.Type Hearth = null!;
    /// <summary>In room settings: where the survivors of a ruin painted what happened to them, as the middle of its foot, with which picture it is. Saved, so don't rename it.</summary>
    public static PlacedObject.Type Painting = null!;

    /// <summary>The sides of the pictures in mod/decals, which tools/make_graffiti.py makes. One pixel of them is one pixel of the game.</summary>
    private const float PaintingSize = 120f;

    // He starts at 0 with them. A few trades or one bad day gets past these.
    private const float Friends = 0.25f, Enemies = -0.25f;

    internal sealed class Need : PlacedObject.Data
    {
        public int Rank;

        public Need(PlacedObject owner) : base(owner) { }

        public override void FromString(string s) => int.TryParse(s.Split('~')[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out Rank);
        public override string ToString() => Rank.ToString(CultureInfo.InvariantCulture);
    }

    public static void Apply()
    {
        Hearth = new PlacedObject.Type("DownstreamHearth", true);
        Painting = new PlacedObject.Type("DownstreamScavengerPainting", true);
        On.PlacedObject.GenerateEmptyData += PlacedObject_GenerateEmptyData;
        On.Room.Loaded += Room_Loaded;
    }

    /// <summary>What they thought of him in the Middens decides it, or everywhere if they never met him there.</summary>
    public static Settled From(IEnumerable<Standing> standings)
    {
        List<Standing> all = standings.ToList();
        float like = (all.Find(s => string.Equals(s.Region, Region, StringComparison.OrdinalIgnoreCase)) ?? all.Find(s => s.Region == ""))?.Like ?? 0f;
        return like >= Friends ? Settled.Town : like <= Enemies ? Settled.Ruin : Settled.Camp;
    }

    public static Settled In(RainWorldGame game) =>
        HistoryStore.Inherited(game.GetStorySession.saveState) is ForebearHistory history ? From(history.Scavengers) : Settled.Camp;

    public static bool Lit(Settled settled, int rank) => (int)settled >= rank;

    /// <summary>How many scavengers live somewhere that would otherwise have this many.</summary>
    public static int Scavengers(Settled settled, int usual) => settled switch
    {
        Settled.Town => (int)Math.Ceiling(usual * 1.5),
        Settled.Ruin => Math.Max(1, (int)Math.Floor(usual * 0.6)),
        _ => usual,
    };

    private static void PlacedObject_GenerateEmptyData(On.PlacedObject.orig_GenerateEmptyData orig, PlacedObject self)
    {
        orig(self);
        if (self.type == Hearth || self.type == Painting) self.data = new Need(self);
    }

    private static void Room_Loaded(On.Room.orig_Loaded orig, Room self)
    {
        try
        {
            if (Future.Of(self.game) != null) Furnish(self);
        }
        catch (Exception e)
        {
            Plugin.Log.LogError(e);
        }
        orig(self);
    }

    /// <summary>A blue slugcat with a spear, crossed out in red. It is one of the game's own decals, so it lies on the back wall, behind the poles, in the light of the room.</summary>
    private static CustomDecal Graffiti(Vector2 foot, int picture)
    {
        // Whole numbers keep its pixels lined up with the wall's.
        var corner = new Vector2(Mathf.Round(foot.x - PaintingSize / 2f), Mathf.Round(foot.y));
        var placed = new PlacedObject(PlacedObject.Type.CustomDecal, null) { pos = corner, save = false };
        var data = new PlacedObject.CustomDecalData(placed) { imageName = "downstream_outcast" + picture, fromDepth = 0.3f, toDepth = 1f };
        data.handles[0] = new Vector2(0f, PaintingSize);
        data.handles[1] = new Vector2(PaintingSize, PaintingSize);
        data.handles[2] = new Vector2(PaintingSize, 0f);
        for (int i = 0; i < 4; i++)
        {
            // How strong it is, then how much has worn off.
            data.vertices[i, 0] = 0.85f;
            data.vertices[i, 1] = 0.15f;
        }
        placed.data = data;
        return new CustomDecal(placed);
    }

    private static void Furnish(Room room)
    {
        List<PlacedObject> placed = room.roomSettings.placedObjects;
        List<PlacedObject> marks = placed.Where(p => p.active && (p.type == Hearth || p.type == Painting)).ToList();
        if (marks.Count == 0) return;

        Settled settled = In(room.game);
        foreach (PlacedObject mark in marks)
        {
            if (mark.type == Painting)
            {
                if (settled == Settled.Ruin && mark.data is Need picture) room.AddObject(Graffiti(mark.pos, Mathf.Clamp(picture.Rank, 1, 4)));
            }
            else if (mark.data is Need need && Lit(settled, need.Rank))
            {
                // The game's own lantern on a stick, which also keeps him warm. It goes at the end, like the snow.
                var lantern = new PlacedObject(PlacedObject.Type.LanternOnStick, null) { pos = mark.pos, save = false };
                if (lantern.data is PlacedObject.ResizableObjectData stick) stick.handlePos = new Vector2(4f, -52f);
                placed.Add(lantern);
            }
        }
    }
}
