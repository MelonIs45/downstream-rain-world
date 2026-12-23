using Downstream.History;
using RWCustom;
using UnityEngine;

namespace Downstream.Gear;

/// <summary>
/// Resin on a wall. The Forebear's stays soft and only shows where he has been.
/// By the Heir's time it has set hard, and sticks out far enough to hang from and stand on.
/// </summary>
internal sealed class ResinMark : UpdatableAndDeletable, IDrawable
{
    private static readonly Color Old = new(0.42f, 0.24f, 0.1f);

    private readonly IntVector2 tile;
    private readonly int wall;
    private readonly bool hard;
    private bool climbable;
    private float pull;
    private float lastPull;

    private ResinMark(Room room, IntVector2 tile, int wall, bool hard)
    {
        this.room = room;
        this.tile = tile;
        this.wall = wall;
        this.hard = hard;
    }

    public static void Apply() => On.Room.Loaded += Room_Loaded;

    /// <summary>Leaves a fresh one, and records it if this is the Forebear.</summary>
    public static ResinMark Leave(Room room, IntVector2 tile, int wall)
    {
        if (room.game is { IsStorySession: true } game && game.StoryCharacter == Slugcats.Forebear)
            HistoryStore.Recording(game.GetStorySession.saveState).AddResin(room.abstractRoom.name, tile.x, tile.y, wall);

        foreach (UpdatableAndDeletable thing in room.updateList)
            if (thing is ResinMark { slatedForDeletetion: false } there && there.tile == tile && there.wall == wall) return there;
        var mark = new ResinMark(room, tile, wall, false);
        room.AddObject(mark);
        return mark;
    }

    private static void Room_Loaded(On.Room.orig_Loaded orig, Room self)
    {
        orig(self);
        if (self.game is not { IsStorySession: true } game) return;
        bool heir = game.StoryCharacter == Slugcats.Heir;
        SaveState save = game.GetStorySession.saveState;
        ForebearHistory? history = heir ? HistoryStore.Inherited(save) : game.StoryCharacter == Slugcats.Forebear ? HistoryStore.Recording(save) : null;
        if (history == null) return;

        foreach (WallResin resin in history.Resin)
        {
            var tile = new IntVector2(resin.X, resin.Y);
            if (!resin.IsAt(self.abstractRoom.name, tile.x, tile.y) || !self.IsPositionInsideBoundries(tile)) continue;
            // Skip it if the room has changed and the wall is gone.
            if (self.GetTile(tile).Solid || !self.GetTile(tile + new IntVector2(resin.Wall, 0)).Solid) continue;
            self.AddObject(new ResinMark(self, tile, resin.Wall, heir));
        }
    }

    /// <summary>How far whoever hangs from it is dragging it down.</summary>
    public void Pull(float by) => pull = by;

    public override void Update(bool eu)
    {
        base.Update(eu);
        lastPull = pull;
        if (!hard || climbable || !room.readyForAI) return;
        climbable = true;
        room.GetTile(tile).horizontalBeam = true;
    }

    // A flat patch on the wall, three lumps, and a run of drips. Once hard, a stub to hold replaces the drips.
    private const int Patch = 0, Lumps = 1, LumpCount = 3, Arm = Lumps + LumpCount;

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[Arm + 1];
        sLeaser.sprites[Patch] = new FSprite("Circle20") { scaleX = 0.3f, scaleY = hard ? 1f : 0.9f };
        for (int i = 0; i < LumpCount; i++)
            sLeaser.sprites[Lumps + i] = new FSprite("Circle20") { scale = (hard ? 0.62f : 0.42f) - i * 0.1f };
        sLeaser.sprites[Arm] = hard
            ? new FSprite("pixel") { scaleX = 17f, scaleY = 5f }
            : new FSprite("pixel") { scaleX = 2f, anchorY = 1f };
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        Vector2 middle = room.MiddleOfTile(tile) - camPos;
        var face = new Vector2(middle.x + wall * 10f, middle.y);
        float down = Mathf.Lerp(lastPull, pull, timeStacker);

        Set(sLeaser.sprites[Patch], face - new Vector2(wall * 1.5f, down * 0.3f));
        // Always the same lumps for the same spot.
        int shape = tile.x * 7 + tile.y * 13;
        for (int i = 0; i < LumpCount; i++)
        {
            float out_ = hard ? 3f + i * 5f : 1f + i * 1.5f;
            float up = hard ? (shape + i * 5) % 3 - 1 : (shape + i * 5) % 11 - 5 - down * (0.4f + i * 0.3f);
            Set(sLeaser.sprites[Lumps + i], face + new Vector2(-wall * out_, up));
        }

        FSprite arm = sLeaser.sprites[Arm];
        if (hard) Set(arm, new Vector2(face.x - wall * 8.5f, middle.y));
        else
        {
            Set(arm, face - new Vector2(wall * 2f, down * 0.3f));
            arm.scaleY = 10f + shape % 5 + down;
        }
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    private static void Set(FSprite sprite, Vector2 at)
    {
        sprite.x = at.x;
        sprite.y = at.y;
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        Color color = Color.Lerp(palette.blackColor, hard ? Old : ClingResin.Amber, Mathf.Lerp(hard ? 0.85f : 0.9f, 0.4f, palette.darkness));
        foreach (FSprite sprite in sLeaser.sprites) sprite.color = color;
        sLeaser.sprites[Lumps].color = Color.Lerp(color, ClingResin.Amber, hard ? 0.15f : 0.5f);
    }

    public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
    {
        newContatiner ??= rCam.ReturnFContainer("Items");
        foreach (FSprite sprite in sLeaser.sprites)
        {
            sprite.RemoveFromContainer();
            newContatiner.AddChild(sprite);
        }
    }
}
