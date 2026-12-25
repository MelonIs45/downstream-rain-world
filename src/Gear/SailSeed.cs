using System.Globalization;
using RWCustom;
using UnityEngine;

namespace Downstream.Gear;

/// <summary>
/// A seed with a wide papery sail. Hold jump in the air to glide, hold down to dive, and open it in an updraft to rise.
/// Three hard landings while carrying it tear it apart.
/// </summary>
internal sealed class SailSeed : PlayerCarryableItem, IDrawable
{
    private static readonly Color SeedColor = new(0.55f, 0.33f, 0.16f);
    private static readonly Color SailColor = new(0.93f, 0.86f, 0.66f);

    private float open;
    private float lastOpen;
    private float tilt;
    private float lastTilt;
    private float fallingSpeed;
    private Vector2 carrierPos;
    private Vector2 lastCarrierPos;

    public SailSeed(AbstractPhysicalObject abstractPhysicalObject) : base(abstractPhysicalObject)
    {
        bodyChunks = new[] { new BodyChunk(this, 0, default, 5f, 0.07f) };
        bodyChunkConnections = new BodyChunkConnection[0];
        airFriction = 0.97f;
        gravity = 0.4f;
        bounce = 0.2f;
        surfaceFriction = 0.6f;
        collisionLayer = 1;
        waterFriction = 0.92f;
        buoyancy = 1.2f;
    }

    /// <summary>Kept in the extra text the game already saves with every item, so tears last through hibernation.</summary>
    private int Tears
    {
        get
        {
            string[]? saved = abstractPhysicalObject.unrecognizedAttributes;
            return saved is { Length: > 0 } && int.TryParse(saved[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int tears) ? tears : 0;
        }
        set => abstractPhysicalObject.unrecognizedAttributes = new[] { value.ToString(CultureInfo.InvariantCulture) };
    }

    public override void PlaceInRoom(Room placeRoom)
    {
        base.PlaceInRoom(placeRoom);
        firstChunk.HardSetPosition(placeRoom.MiddleOfTile(abstractPhysicalObject.pos));
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        lastOpen = open;
        lastTilt = tilt;
        firstChunk.collideWithTerrain = grabbedBy.Count == 0;

        Player? carrier = grabbedBy.Count > 0 ? grabbedBy[0].grabber as Player : null;
        bool opening = carrier != null && IsFirstSeedOf(carrier) && WantsToGlide(carrier);
        open = Custom.LerpAndTick(open, opening ? 1f : 0f, 0.15f, 0.05f);

        if (carrier == null)
        {
            fallingSpeed = 0f;
            if (firstChunk.ContactPoint.y < 0) firstChunk.vel.x *= 0.8f;
            return;
        }

        lastCarrierPos = carrier.mainBodyChunk.lastPos;
        carrierPos = carrier.mainBodyChunk.pos;
        if (opening) Carry(carrier);
        tilt = Mathf.Lerp(tilt, Mathf.Clamp(carrier.mainBodyChunk.vel.x * 3f, -25f, 25f), 0.15f);
        CheckLanding(carrier);
    }

    /// <summary>Two sails don't lift twice as much. Only the first one opens.</summary>
    private bool IsFirstSeedOf(Player carrier)
    {
        foreach (Creature.Grasp grasp in carrier.grasps)
            if (grasp?.grabbed is SailSeed seed) return seed == this;
        return false;
    }

    private bool WantsToGlide(Player carrier)
    {
        if (!carrier.Consious || carrier.room != room || !carrier.input[0].jmp) return false;
        if (carrier.bodyMode != Player.BodyModeIndex.Default || carrier.enteringShortCut.HasValue || carrier.Submersion > 0.2f) return false;
        if (carrier.animation == Player.AnimationIndex.VineGrab || carrier.animation == Player.AnimationIndex.AntlerClimb) return false;
        if (carrier.bodyChunks[0].ContactPoint.y < 0 || carrier.bodyChunks[1].ContactPoint.y < 0) return false;

        // Jumps feel normal: the sail opens as he starts to fall, or as soon as there is air to ride.
        return open > 0.1f || carrier.mainBodyChunk.vel.y < 0f || Updraft.LiftAt(room, carrier.mainBodyChunk.pos) > 0f;
    }

    private void Carry(Player carrier)
    {
        Player.InputPackage input = carrier.input[0];
        float lift = Updraft.LiftAt(room, carrier.mainBodyChunk.pos);
        foreach (BodyChunk chunk in carrier.bodyChunks)
        {
            chunk.vel.y = Glide.Vertical(chunk.vel.y, carrier.gravity, lift, input.y < 0, Tears);
            chunk.vel.x = Glide.Sideways(chunk.vel.x, input.x);
            KeepInRoom(room, chunk);
        }

        // Hang below the sail, not sideways.
        carrier.bodyChunks[0].vel.y += 0.4f;
        carrier.bodyChunks[1].vel.y -= 0.4f;
    }

    internal static void KeepInRoom(Room room, BodyChunk chunk)
    {
        if (chunk.pos.x < 30f) chunk.vel.x = Mathf.Max(chunk.vel.x, 1f);
        else if (chunk.pos.x > room.PixelWidth - 30f) chunk.vel.x = Mathf.Min(chunk.vel.x, -1f);
    }

    private void CheckLanding(Player carrier)
    {
        bool landed = carrier.bodyChunks[0].ContactPoint.y < 0 || carrier.bodyChunks[1].ContactPoint.y < 0;
        if (landed && fallingSpeed > Glide.HardLanding) Tear(carrier);
        fallingSpeed = landed ? 0f : Mathf.Max(0f, -carrier.mainBodyChunk.vel.y);
    }

    private void Tear(Player carrier)
    {
        Tears++;
        room.PlaySound(SoundID.Leaves, firstChunk);
        for (int i = 0; i < 6; i++)
            room.AddObject(new Spark(carrierPos + Custom.RNV() * 12f, Custom.RNV() * Random.Range(2f, 6f), SailColor, null, 15, 35));
        if (Tears < Glide.MaxTears) return;

        for (int i = 0; i < carrier.grasps.Length; i++)
            if (carrier.grasps[i]?.grabbed == this) carrier.ReleaseGrasp(i);
        abstractPhysicalObject.Destroy();
        Destroy();
    }

    // The seed, then four ribs of sail.
    private const int Ribs = 4;

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[2 + Ribs];
        sLeaser.sprites[0] = new FSprite("DangleFruit0A") { scaleX = 0.6f, scaleY = 0.7f };
        sLeaser.sprites[1] = new FSprite("pixel") { scaleX = 1f, anchorY = 0f };
        for (int i = 0; i < Ribs; i++)
        {
            sLeaser.sprites[2 + i] = new TriangleMesh("Futile_White", new[] { new TriangleMesh.Triangle(0, 1, 2), new TriangleMesh.Triangle(1, 2, 3) }, false);
        }
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        Vector2 seed = Vector2.Lerp(firstChunk.lastPos, firstChunk.pos, timeStacker) - camPos;
        float spread = Mathf.Lerp(lastOpen, open, timeStacker);
        float lean = Mathf.Lerp(lastTilt, tilt, timeStacker) * spread;

        // Closed, the sail is a small tuft on the seed. Open, it is a canopy above whoever holds it.
        Vector2 canopy = Vector2.Lerp(lastCarrierPos, carrierPos, timeStacker) - camPos + Custom.DegToVec(lean) * 34f;
        Vector2 top = Vector2.Lerp(seed + new Vector2(0f, 9f), canopy, spread);
        float halfWidth = Mathf.Lerp(5f, 30f, spread);

        sLeaser.sprites[0].x = seed.x;
        sLeaser.sprites[0].y = seed.y;

        FSprite stem = sLeaser.sprites[1];
        stem.x = seed.x;
        stem.y = seed.y;
        stem.scaleY = Mathf.Max(1f, Vector2.Distance(seed, top));
        stem.rotation = Custom.AimFromOneVectorToAnother(seed, top);

        Vector2 along = Custom.PerpendicularVector(Custom.DegToVec(lean)) * -1f;
        Vector2 up = Custom.DegToVec(lean);
        for (int i = 0; i < Ribs; i++)
        {
            float from = i / (float)Ribs * 2f - 1f, to = (i + 1) / (float)Ribs * 2f - 1f;
            // Leave a gap in the sail for each tear.
            if (Tears > 0 && i == 1) to -= 0.22f;
            if (Tears > 1 && i == 2) to -= 0.22f;
            var rib = (TriangleMesh)sLeaser.sprites[2 + i];
            rib.MoveVertice(0, top + along * from * halfWidth + up * Arch(from, halfWidth));
            rib.MoveVertice(1, top + along * to * halfWidth + up * Arch(to, halfWidth));
            rib.MoveVertice(2, top + along * from * halfWidth + up * (Arch(from, halfWidth) - halfWidth * 0.22f));
            rib.MoveVertice(3, top + along * to * halfWidth + up * (Arch(to, halfWidth) - halfWidth * 0.22f));
        }

        if (blink > 0) SetSeedColor(sLeaser, rCam.currentPalette, blink > 1 && Random.value < 0.5f);
        else if (sLeaser.sprites[0].color == blinkColor) SetSeedColor(sLeaser, rCam.currentPalette, false);
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    private static float Arch(float across, float halfWidth) => (1f - across * across) * halfWidth * 0.45f;

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        SetSeedColor(sLeaser, palette, false);
        sLeaser.sprites[1].color = palette.blackColor;
        for (int i = 0; i < Ribs; i++)
        {
            Color shade = Color.Lerp(SailColor, SeedColor, i % 2 == 0 ? 0.12f : 0.3f);
            sLeaser.sprites[2 + i].color = Color.Lerp(palette.blackColor, shade, Mathf.Lerp(0.95f, 0.45f, palette.darkness));
        }
    }

    private void SetSeedColor(RoomCamera.SpriteLeaser sLeaser, RoomPalette palette, bool flash)
    {
        color = Color.Lerp(palette.blackColor, SeedColor, Mathf.Lerp(0.9f, 0.4f, palette.darkness));
        sLeaser.sprites[0].color = flash ? blinkColor : color;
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
