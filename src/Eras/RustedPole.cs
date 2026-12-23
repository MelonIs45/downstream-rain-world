using Downstream.History;
using RWCustom;
using UnityEngine;

namespace Downstream.Eras;

/// <summary>A spear the Forebear left, rusted into the wall. It can be climbed but never pulled out.</summary>
internal sealed class RustedPole : UpdatableAndDeletable, IDrawable
{
    private static readonly Color Rust = new(0.33f, 0.18f, 0.1f);

    private readonly IntVector2 tile;
    private readonly IntVector2 alongPole;
    private readonly Vector2 pos;
    private readonly float angle;
    private bool climbable;

    private RustedPole(Room room, IntVector2 tile, IntVector2 towardWall)
    {
        this.room = room;
        this.tile = tile;
        alongPole = towardWall;

        // Where the game rests a spear: 5 pixels back from the middle of its tile.
        pos = room.MiddleOfTile(tile) - towardWall.ToVector2() * 5f;

        // A slight sag, always the same for the same pole.
        float sag = (tile.x * 7 + tile.y * 13) % 9 - 4;
        angle = Custom.VecToDeg(towardWall.ToVector2()) + sag;
    }

    public static void Apply()
    {
        On.Room.Loaded += Room_Loaded;
    }

    private static void Room_Loaded(On.Room.orig_Loaded orig, Room self)
    {
        orig(self);
        if (self.game is not { IsStorySession: true } game || game.StoryCharacter != Slugcats.Heir) return;

        ForebearHistory? history = HistoryStore.Inherited(game.GetStorySession.saveState);
        if (history == null) return;

        foreach (WallSpear spear in history.Spears)
        {
            var tile = new IntVector2(spear.X, spear.Y);
            if (spear.IsAt(self.abstractRoom.name, tile.x, tile.y) && FindWall(self, tile, spear.Horizontal) is IntVector2 wall)
                self.AddObject(new RustedPole(self, tile, wall));
        }
    }

    /// <summary>Which way the wall is, or nothing if the room has changed and there is no longer one there.</summary>
    private static IntVector2? FindWall(Room room, IntVector2 tile, bool horizontal)
    {
        if (!room.IsPositionInsideBoundries(tile) || room.GetTile(tile).Solid) return null;

        IntVector2 axis = horizontal ? new IntVector2(1, 0) : new IntVector2(0, 1);
        foreach (int side in new[] { 1, -1 })
        {
            if (room.GetTile(tile + axis * side).Solid && !room.GetTile(tile - axis * side).Solid) return axis * side;
        }
        return null;
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        if (climbable || !room.readyForAI) return;
        climbable = true;

        // The same tiles a fresh spear makes climbable: its own, and the open one behind it.
        MakeClimbable(tile);
        MakeClimbable(tile - alongPole);
    }

    private void MakeClimbable(IntVector2 at)
    {
        Room.Tile target = room.GetTile(at);
        if (target.Solid) return;
        if (alongPole.x != 0) target.horizontalBeam = true;
        else target.verticalBeam = true;
    }

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[]
        {
            // A little thicker than a fresh spear, from the rust.
            new FSprite("SmallSpear") { scaleX = 1.5f, rotation = angle },
        };
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        sLeaser.sprites[0].x = pos.x - camPos.x;
        sLeaser.sprites[0].y = pos.y - camPos.y;
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        // Fresh spears are drawn in the room's black, so the rust is what sets this one apart.
        sLeaser.sprites[0].color = Color.Lerp(palette.blackColor, Rust, Mathf.Lerp(0.8f, 0.3f, palette.darkness));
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
