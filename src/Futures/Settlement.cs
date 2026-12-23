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
    /// <summary>In room settings: where the survivors of a ruin painted what happened to them. Saved, so don't rename it.</summary>
    public static PlacedObject.Type Painting = null!;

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
        if (self.type == Hearth) self.data = new Need(self);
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
                if (settled == Settled.Ruin) room.AddObject(new ScavengerPainting(room, mark.pos));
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

/// <summary>A blue slugcat, painted by the ones who lived, and crossed out.</summary>
internal sealed class ScavengerPainting : UpdatableAndDeletable, IDrawable
{
    private static readonly Color Blue = new(0.25f, 0.45f, 0.75f), Red = new(0.65f, 0.16f, 0.12f);

    private readonly Vector2 middle;

    public ScavengerPainting(Room room, Vector2 middle)
    {
        this.room = room;
        this.middle = middle;
    }

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[]
        {
            new("Kill_Slugcat") { scale = 2.4f, rotation = -4f },
            // The spear he carried.
            new("pixel") { scaleX = 2.5f, scaleY = 58f, rotation = 24f },
            new("pixel") { scaleX = 4f, scaleY = 74f, rotation = 47f },
            new("pixel") { scaleX = 4f, scaleY = 70f, rotation = -43f },
        };
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        for (int i = 0; i < sLeaser.sprites.Length; i++) sLeaser.sprites[i].SetPosition(middle + new Vector2(i == 1 ? 24f : 0f, 0f) - camPos);
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        for (int i = 0; i < sLeaser.sprites.Length; i++)
        {
            sLeaser.sprites[i].color = Color.Lerp(i < 2 ? Blue : Red, palette.fogColor, 0.2f);
            sLeaser.sprites[i].alpha = i < 2 ? 0.8f : 0.7f;
        }
    }

    public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner) =>
        GateTypes.Add(sLeaser, newContatiner ?? rCam.ReturnFContainer("Midground"));
}
