using System.Globalization;
using Downstream.Screens;
using RWCustom;
using UnityEngine;

namespace Downstream.Gear;

/// <summary>
/// A cell out of the towers' own machinery. Throw it when it is full to light it, and whoever holds it weighs next to nothing until it burns out, about eight seconds later.
/// Nothing puts it out early, not even dropping it. It only fills up again above the clouds, with nothing but sky over it.
/// </summary>
internal sealed class DriftCell : PlayerCarryableItem, IDrawable
{
    private static readonly Color Glow = new(0.66f, 0.94f, 1f);
    private static readonly Color Case = new(0.27f, 0.29f, 0.33f);

    private float charge = Drift.Full;
    private int savedCharge = Drift.Full;
    /// <summary>Which of its room's placed objects this was, until somebody takes it.</summary>
    private int placedAs = -1;
    private bool lit;
    private bool inSun;
    private int sunCheck;
    private float shine;
    private float lastShine;
    private float rotation;
    private float lastRotation;
    private LightSource? light;

    public DriftCell(AbstractPhysicalObject abstractPhysicalObject) : base(abstractPhysicalObject)
    {
        bodyChunks = new[] { new BodyChunk(this, 0, default, 5f, 0.07f) };
        bodyChunkConnections = new BodyChunkConnection[0];
        airFriction = 0.999f;
        gravity = 0.9f;
        bounce = 0.3f;
        surfaceFriction = 0.4f;
        collisionLayer = 1;
        waterFriction = 0.95f;
        buoyancy = 0.7f;

        // Kept in the extra text the game already saves with every item, so an empty one is still empty after hibernation.
        string[]? saved = abstractPhysicalObject.unrecognizedAttributes;
        if (saved is { Length: > 0 } && Read(saved[0]) is int left) charge = savedCharge = Mathf.Clamp(left, 0, Drift.Full);
        if (saved is { Length: > 1 } && Read(saved[1]) is int index) placedAs = index;
        shine = lastShine = Shine;
    }

    /// <summary>The extra text of a full cell that nobody has touched yet.</summary>
    public static string[] AsPlaced(int index) => Text(Drift.Full, index);

    private static string[] Text(int charge, int index) => new[] { charge.ToString(CultureInfo.InvariantCulture), index.ToString(CultureInfo.InvariantCulture) };

    private static int? Read(string text) => int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) ? number : null;

    private void Save() => abstractPhysicalObject.unrecognizedAttributes = Text(savedCharge = (int)charge, placedAs);

    /// <summary>How bright it is, from 0 to 1. A full one is brighter than one that is only nearly full, so he can tell.</summary>
    private float Shine
    {
        get
        {
            float full = charge / Drift.Full;
            if (!lit) return Drift.CanLight(charge) ? 0.75f : full * 0.4f;
            return charge < Drift.Failing && Random.value < 0.45f ? 0.25f : 1f;
        }
    }

    /// <summary>What throwing it does.</summary>
    /// <returns>False if it can't be lit, so it should be tossed instead.</returns>
    public bool Use(Player player, int grasp, bool eu)
    {
        if (HeldLit(player) != null)
        {
            // Already drifting. The throw is meant for whatever is in the other hand.
            int other = 1 - grasp;
            if (other < player.grasps.Length && player.grasps[other]?.grabbed is PhysicalObject thing and not DriftCell && player.IsObjectThrowable(thing))
                player.ThrowObject(other, eu);
            return true;
        }
        if (!Drift.CanLight(charge)) return false;

        lit = true;
        room.PlaySound(SoundID.Broken_Anti_Gravity_Switch_On, firstChunk, false, 0.6f, 1.5f);
        Scatter(8);
        return true;
    }

    /// <summary>The burning cell he is holding, if there is one. Water puts a stop to it for as long as he is under.</summary>
    public static DriftCell? HeldLit(Player player)
    {
        if (player.grasps == null || player.room == null) return null;
        foreach (Creature.Grasp grasp in player.grasps)
            if (grasp?.grabbed is DriftCell { lit: true } cell && player.Submersion < 0.5f) return cell;
        return null;
    }

    public override void Grabbed(Creature.Grasp grasp)
    {
        base.Grabbed(grasp);
        if (placedAs < 0) return;

        // There are only a few of these, so its place stays empty from now on.
        if (room?.game.session is StoryGameSession story) story.saveState.ReportConsumedItem(room.world, false, room.abstractRoom.index, placedAs, -1);
        placedAs = -1;
        Save();
    }

    public override void PlaceInRoom(Room placeRoom)
    {
        base.PlaceInRoom(placeRoom);
        firstChunk.HardSetPosition(placeRoom.MiddleOfTile(abstractPhysicalObject.pos));
    }

    public override void NewRoom(Room newRoom)
    {
        base.NewRoom(newRoom);
        light = null;
        sunCheck = 0;
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        lastRotation = rotation;
        if (grabbedBy.Count > 0) rotation = Mathf.LerpAngle(rotation, 0f, 0.3f);
        else rotation += firstChunk.vel.x * 3f;
        if (firstChunk.ContactPoint.y < 0) firstChunk.vel.x *= 0.85f;

        if (lit) Burn();
        else if (charge < Drift.Full) Charge();
        if ((int)charge != savedCharge) Save();

        lastShine = shine;
        shine = Mathf.Lerp(shine, Shine, lit ? 0.5f : 0.1f);
        ShowLight();
    }

    private void Burn()
    {
        charge = Mathf.Max(0f, charge - 1f);
        if (charge > 0f) return;
        lit = false;
        room.PlaySound(SoundID.Broken_Anti_Gravity_Switch_Off, firstChunk, false, 0.6f, 1.5f);
    }

    private void Charge()
    {
        if (sunCheck-- <= 0)
        {
            sunCheck = 20;
            inSun = InSun(room, room.GetTilePosition(firstChunk.pos));
        }
        if (!inSun) return;
        charge = Drift.Charged(charge);
        if (!Drift.CanLight(charge)) return;
        room.PlaySound(SoundID.Broken_Anti_Gravity_Switch_On, firstChunk, false, 0.25f, 2.2f);
        Scatter(4);
    }

    /// <summary>Only the sky above the clouds will do, straight up, with no roof in the way.</summary>
    private static bool InSun(Room room, IntVector2 tile)
    {
        if (!HighTimer.AboveTheClouds(room.abstractRoom.name)) return false;
        for (int y = tile.y + 1; y < room.TileHeight; y++)
            if (room.GetTile(tile.x, y).Solid) return false;
        return true;
    }

    private void Scatter(int sparks)
    {
        for (int i = 0; i < sparks; i++)
            room.AddObject(new Spark(firstChunk.pos + Custom.RNV() * 4f, Custom.RNV() * Random.Range(1f, 4f), Glow, null, 10, 25));
    }

    private void ShowLight()
    {
        if (light == null || light.slatedForDeletetion)
            room.AddObject(light = new LightSource(firstChunk.pos, false, Glow, this));
        light.setPos = firstChunk.pos;
        light.setRad = Mathf.Lerp(20f, lit ? 130f : 60f, shine);
        light.setAlpha = shine * (lit ? 0.8f : 0.45f);
    }

    // The case, the glow in its window, and a cap at each end.
    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new[]
        {
            new FSprite("Circle20") { scaleX = 0.5f, scaleY = 0.65f },
            new FSprite("Circle20") { scaleX = 0.3f, scaleY = 0.42f },
            new FSprite("pixel") { scaleX = 9f, scaleY = 3f },
            new FSprite("pixel") { scaleX = 9f, scaleY = 3f },
        };
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        Vector2 at = Vector2.Lerp(firstChunk.lastPos, firstChunk.pos, timeStacker) - camPos;
        float turn = Mathf.LerpAngle(lastRotation, rotation, timeStacker);
        Vector2 up = Custom.DegToVec(turn);
        for (int i = 0; i < sLeaser.sprites.Length; i++)
        {
            Vector2 place = at + up * (i < 2 ? 0f : i == 2 ? 6.5f : -6.5f);
            sLeaser.sprites[i].x = place.x;
            sLeaser.sprites[i].y = place.y;
            sLeaser.sprites[i].rotation = turn;
        }

        bool flash = blink > 1 && Random.value < 0.5f;
        sLeaser.sprites[0].color = sLeaser.sprites[2].color = sLeaser.sprites[3].color = flash ? blinkColor : color;
        // Its own light, so the dark of the room doesn't touch it.
        sLeaser.sprites[1].color = Color.Lerp(rCam.currentPalette.blackColor, Glow, Mathf.Lerp(0.12f, 1f, Mathf.Lerp(lastShine, shine, timeStacker)));
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette) =>
        color = Color.Lerp(palette.blackColor, Case, Mathf.Lerp(0.95f, 0.4f, palette.darkness));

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
