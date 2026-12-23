using RWCustom;
using UnityEngine;

namespace Downstream.Gear;

/// <summary>
/// A coil of rope with a hook, good for one use. Hold up to throw it at whatever is overhead, hold down near a ledge
/// to hang it over the edge, or throw it sideways at a wall. It drops back to the ground if it catches on nothing.
/// </summary>
internal sealed class TetherSpool : PlayerCarryableItem, IDrawable
{
    private const float ThrowSpeed = 26f;

    private static readonly Color RopeColor = new(0.78f, 0.66f, 0.42f);

    private IntVector2? flying;
    private float travelled;
    private float rotation;
    private float lastRotation;

    public TetherSpool(AbstractPhysicalObject abstractPhysicalObject) : base(abstractPhysicalObject)
    {
        bodyChunks = new[] { new BodyChunk(this, 0, default, 6f, 0.12f) };
        bodyChunkConnections = new BodyChunkConnection[0];
        airFriction = 0.999f;
        gravity = 0.9f;
        bounce = 0.3f;
        surfaceFriction = 0.6f;
        collisionLayer = 1;
        waterFriction = 0.95f;
        buoyancy = 0.9f;
    }

    public override void PlaceInRoom(Room placeRoom)
    {
        base.PlaceInRoom(placeRoom);
        firstChunk.HardSetPosition(placeRoom.MiddleOfTile(abstractPhysicalObject.pos));
    }

    public void Throw(Player thrower)
    {
        Player.InputPackage input = thrower.input[0];
        if (input.y < 0 && FindEdge(thrower) is (IntVector2 tile, IntVector2 wall) && RopeStore.Hang(room, tile, wall))
        {
            UseUp();
            return;
        }

        var direction = input.y > 0 ? new IntVector2(0, 1) : new IntVector2(thrower.ThrowDirection, 0);
        flying = direction;
        travelled = 0f;
        gravity = 0f;
        firstChunk.goThroughFloors = true;
        firstChunk.collideWithTerrain = true;
        firstChunk.HardSetPosition(thrower.mainBodyChunk.pos);
        firstChunk.vel = direction.ToVector2() * ThrowSpeed;
        Forbid();
        room.PlaySound(SoundID.Slugcat_Throw_Rock, firstChunk);
    }

    /// <summary>The open tile just past the end of the ledge he is standing on, within reach.</summary>
    private (IntVector2 Tile, IntVector2 Wall)? FindEdge(Player thrower)
    {
        IntVector2 feet = room.GetTilePosition(thrower.bodyChunks[1].pos);
        while (!room.GetTile(feet.x, feet.y - 1).Solid)
        {
            // Standing puts the ground one tile down. Any more and he isn't on a ledge.
            feet.y--;
            if (room.GetTilePosition(thrower.bodyChunks[1].pos).y - feet.y > 1) return null;
        }

        int side = thrower.ThrowDirection;
        for (int step = 1; step <= 3; step++)
        {
            var beside = new IntVector2(feet.x + side * step, feet.y);
            if (room.GetTile(beside).Solid) return null;
            if (!room.GetTile(beside.x, beside.y - 1).Solid) return (new IntVector2(beside.x, beside.y - 1), new IntVector2(-side, 0));
        }
        return null;
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        lastRotation = rotation;
        firstChunk.collideWithObjects = flying == null && grabbedBy.Count == 0;
        if (flying == null)
        {
            firstChunk.collideWithTerrain = grabbedBy.Count == 0;
            rotation += firstChunk.vel.x * 3f;
            if (firstChunk.ContactPoint.y < 0) firstChunk.vel.x *= 0.8f;
            return;
        }

        rotation += 25f;
        travelled += ThrowSpeed;
        if (grabbedBy.Count > 0 || travelled > RopeStore.MaxLength * 20f) StopFlying();
        else firstChunk.vel = flying.Value.ToVector2() * ThrowSpeed;
    }

    public override void TerrainImpact(int chunk, IntVector2 direction, float speed, bool firstContact)
    {
        base.TerrainImpact(chunk, direction, speed, firstContact);
        if (flying is not IntVector2 flight || direction != flight) return;

        StopFlying();
        IntVector2 tile = room.GetTilePosition(firstChunk.pos);
        if (room.GetTile(tile).Solid) tile -= flight;
        if (RopeStore.Hang(room, tile, flight)) UseUp();
    }

    private void StopFlying()
    {
        flying = null;
        gravity = 0.9f;
        firstChunk.goThroughFloors = false;
        firstChunk.vel *= 0.2f;
    }

    private void UseUp()
    {
        room.PlaySound(SoundID.Spear_Stick_In_Wall, firstChunk.pos);
        abstractPhysicalObject.Destroy();
        Destroy();
    }

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        // The coil, its hollow middle, two wraps of rope and the hook.
        sLeaser.sprites = new[]
        {
            new FSprite("Circle20") { scale = 0.72f },
            new FSprite("Circle20") { scale = 0.28f },
            new FSprite("pixel") { scaleX = 12f, scaleY = 1.5f },
            new FSprite("pixel") { scaleX = 12f, scaleY = 1.5f },
            new FSprite("pixel") { scaleX = 2f, scaleY = 8f, anchorY = -0.7f },
        };
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        Vector2 pos = Vector2.Lerp(firstChunk.lastPos, firstChunk.pos, timeStacker) - camPos;
        float angle = Mathf.Lerp(lastRotation, rotation, timeStacker);
        for (int i = 0; i < sLeaser.sprites.Length; i++)
        {
            FSprite sprite = sLeaser.sprites[i];
            sprite.x = pos.x;
            sprite.y = pos.y;
            sprite.rotation = angle + (i == 2 ? 35f : i == 3 ? -55f : 0f);
        }
        if (blink > 0) UpdateColors(sLeaser, rCam, rCam.currentPalette, blink > 1 && Random.value < 0.5f);
        else if (sLeaser.sprites[0].color == blinkColor) UpdateColors(sLeaser, rCam, rCam.currentPalette, false);
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette) =>
        UpdateColors(sLeaser, rCam, palette, false);

    private void UpdateColors(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette, bool flash)
    {
        color = Color.Lerp(palette.blackColor, RopeColor, Mathf.Lerp(0.9f, 0.4f, palette.darkness));
        sLeaser.sprites[0].color = flash ? blinkColor : color;
        sLeaser.sprites[1].color = palette.blackColor;
        sLeaser.sprites[2].color = sLeaser.sprites[3].color = Color.Lerp(color, palette.blackColor, 0.5f);
        sLeaser.sprites[4].color = palette.blackColor;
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
