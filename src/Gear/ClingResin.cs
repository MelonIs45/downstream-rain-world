using System.Globalization;
using RWCustom;
using UnityEngine;

namespace Downstream.Gear;

/// <summary>
/// A lump of sticky resin with three uses. Throw it while touching a wall in the air and it holds him there for about five seconds.
/// Anywhere else, throwing it just tosses it.
/// </summary>
internal sealed class ClingResin : PlayerCarryableItem, IDrawable
{
    public static readonly Color Amber = new(0.9f, 0.56f, 0.14f);

    // One bead for each use left. They sit in a small triangle.
    private static readonly Vector2[] Beads = { new(-3.5f, -2f), new(3.5f, -2f), new(0f, 3.5f) };

    private float rotation;
    private float lastRotation;

    public ClingResin(AbstractPhysicalObject abstractPhysicalObject) : base(abstractPhysicalObject)
    {
        bodyChunks = new[] { new BodyChunk(this, 0, default, 5f, 0.08f) };
        bodyChunkConnections = new BodyChunkConnection[0];
        airFriction = 0.999f;
        gravity = 0.9f;
        bounce = 0f;
        surfaceFriction = 0.2f;
        collisionLayer = 1;
        waterFriction = 0.92f;
        buoyancy = 0.8f;
    }

    /// <summary>Kept in the extra text the game already saves with every item, so it lasts through hibernation.</summary>
    public int Used
    {
        get
        {
            string[]? saved = abstractPhysicalObject.unrecognizedAttributes;
            return saved is { Length: > 0 } && int.TryParse(saved[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int used) ? used : 0;
        }
        private set => abstractPhysicalObject.unrecognizedAttributes = new[] { value.ToString(CultureInfo.InvariantCulture) };
    }

    /// <summary>Takes one use, and the lump with it if that was the last.</summary>
    public void Spend(Player carrier)
    {
        Used++;
        if (Used < Resin.Uses) return;
        for (int i = 0; i < carrier.grasps.Length; i++)
            if (carrier.grasps[i]?.grabbed == this) carrier.ReleaseGrasp(i);
        abstractPhysicalObject.Destroy();
        Destroy();
    }

    public override void PlaceInRoom(Room placeRoom)
    {
        base.PlaceInRoom(placeRoom);
        firstChunk.HardSetPosition(placeRoom.MiddleOfTile(abstractPhysicalObject.pos));
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        lastRotation = rotation;
        if (grabbedBy.Count == 0 && firstChunk.ContactPoint.y >= 0) rotation += firstChunk.vel.x * 4f;
    }

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[Beads.Length * 2];
        for (int i = 0; i < Beads.Length; i++)
        {
            float size = i == 2 ? 0.42f : 0.5f;
            sLeaser.sprites[i] = new FSprite("Circle20") { scale = size };
            sLeaser.sprites[Beads.Length + i] = new FSprite("Circle20") { scale = size * 0.35f };
        }
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        Vector2 middle = Vector2.Lerp(firstChunk.lastPos, firstChunk.pos, timeStacker) - camPos;
        float turn = Mathf.Lerp(lastRotation, rotation, timeStacker);
        bool flash = blink > 1 && Random.value < 0.5f;
        for (int i = 0; i < Beads.Length; i++)
        {
            FSprite bead = sLeaser.sprites[i], shine = sLeaser.sprites[Beads.Length + i];
            Vector2 at = middle + Custom.RotateAroundOrigo(Beads[i], turn);
            bead.x = at.x;
            bead.y = at.y;
            // The light stays above it, however it rolls.
            shine.x = at.x - 1.2f;
            shine.y = at.y + 1.6f;
            bead.isVisible = shine.isVisible = i < Resin.Uses - Used;
            bead.color = flash ? blinkColor : color;
        }
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        color = Color.Lerp(palette.blackColor, Amber, Mathf.Lerp(0.95f, 0.5f, palette.darkness));
        for (int i = 0; i < Beads.Length; i++)
        {
            sLeaser.sprites[i].color = color;
            sLeaser.sprites[Beads.Length + i].color = Color.Lerp(color, Color.white, 0.6f);
        }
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
