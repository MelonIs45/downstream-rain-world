using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using RWCustom;
using UnityEngine;

namespace Downstream.Gate;

/// <summary>
/// The door at the bottom of the world. Stand still under a symbol to choose it. The right five in the right order open it for the Heir.
/// Three wrong tries flood the chamber until the next cycle.
/// </summary>
internal sealed class DeepGate : UpdatableAndDeletable, IDrawable
{
    private const int TicksToChoose = 50;
    private const float SymbolHeight = 58f;
    private const float FloodSpeed = 1.1f;

    /// <summary>Kept with the running game, so leaving the room changes nothing and a new cycle starts afresh.</summary>
    private static readonly ConditionalWeakTable<RainWorldGame, GateAttempts> ThisCycle = new();

    private readonly IntRect door;
    private readonly Vector2[] spots;
    private readonly float[] glow;
    private readonly float[] lastGlow;
    private readonly LightSource?[] lights;
    private readonly List<int> key;
    private readonly GateAttempts attempts;
    private int waited;
    private int under = -1;
    /// <summary>The symbol just chosen. He has to step away before choosing it again.</summary>
    private int spent = -1;
    private float opened;
    private float lastOpened;
    private float refusal;
    private bool clear;

    public DeepGate(Room room, IntRect door)
    {
        this.room = room;
        this.door = door;
        key = KeyPattern.For(room.game.GetStorySession.saveState);
        attempts = ThisCycle.GetOrCreateValue(room.game);
        spots = room.roomSettings.placedObjects.Where(p => p.active && p.type == GateTypes.Symbol).Select(p => p.pos).OrderBy(p => p.x).ToArray();
        if (spots.Length != KeyPattern.Symbols) Plugin.Log.LogError($"{room.abstractRoom.name} has {spots.Length} gate symbols, and needs {KeyPattern.Symbols}");
        glow = new float[spots.Length];
        lastGlow = new float[spots.Length];
        lights = new LightSource?[spots.Length];

        opened = lastOpened = attempts.Open ? 1f : 0f;
        // Shut while the room loads, even if it has been opened, because the creatures' routes were worked out with it shut.
        Fill(true);
    }

    private Vector2 DoorBottom => new((door.left + door.right + 1) * 10f, door.bottom * 20f);
    private float DoorHeight => (door.top - door.bottom + 1) * 20f;
    private float DoorWidth => (door.right - door.left + 1) * 20f;

    private void Fill(bool solid)
    {
        for (int x = door.left; x <= door.right; x++)
            for (int y = door.bottom; y <= door.top; y++)
                room.GetTile(x, y).Terrain = solid ? Room.Tile.TerrainType.Solid : Room.Tile.TerrainType.Air;
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        Choose();
        Open();
        if (attempts.Flooded) Flood();
        refusal = Mathf.Max(0f, refusal - 0.02f);

        for (int i = 0; i < spots.Length; i++)
        {
            lastGlow[i] = glow[i];
            float target = attempts.Open ? 1f : attempts.Flooded ? 0f : i == under && i != spent ? 0.25f + 0.75f * waited / TicksToChoose : 0.2f;
            glow[i] = Mathf.Lerp(glow[i], Mathf.Max(target, i == spent ? 0.8f : 0f), 0.1f);
            Shine(i);
        }
    }

    private void Choose()
    {
        bool still = false;
        int now = attempts.Open || attempts.Flooded ? -1 : SymbolOverPlayer(out still);
        if (now != spent) spent = -1;
        if (now != under || now == spent) waited = 0;
        under = now;
        if (now < 0 || now == spent) return;

        waited = still ? waited + 1 : Mathf.Max(0, waited - 2);
        if (waited < TicksToChoose) return;
        waited = 0;
        spent = now;

        GateAnswer answer = attempts.Enter(now, key, room.game.StoryCharacter == Slugcats.Heir);
        Vector2 at = DoorBottom + new Vector2(0f, DoorHeight / 2f);
        switch (answer)
        {
            case GateAnswer.Waiting:
                room.PlaySound(SoundID.Gate_Clamp_Lock, spots[now], 0.8f, 1.2f);
                break;
            case GateAnswer.Opened:
                room.PlaySound(SoundID.Gate_Clamp_Lock, at, 1f, 0.8f);
                room.PlaySound(SoundID.SS_AI_Give_The_Mark_Boom, at, 0.5f, 0.6f);
                Plugin.Log.LogInfo("The deep gate opens");
                break;
            default:
                refusal = 1f;
                room.PlaySound(SoundID.Gate_Clamp_Lock, at, 1f, 0.5f);
                room.ScreenMovement(at, new Vector2(0f, 0f), 0.6f);
                break;
        }
    }

    private int SymbolOverPlayer(out bool still)
    {
        still = false;
        foreach (AbstractCreature abstractPlayer in room.game.Players)
        {
            if (abstractPlayer.realizedCreature is not Player { dead: false } player || player.room != room) continue;
            Vector2 pos = player.mainBodyChunk.pos;
            for (int i = 0; i < spots.Length; i++)
            {
                if (Mathf.Abs(pos.x - spots[i].x) > 22f || pos.y < spots[i].y - 15f || pos.y > spots[i].y + 45f) continue;
                still = player.mainBodyChunk.vel.magnitude < 1.5f;
                return i;
            }
        }
        return -1;
    }

    private void Open()
    {
        lastOpened = opened;
        if (!attempts.Open || opened >= 1f)
        {
            if (attempts.Open && !clear && room.readyForAI) Clear();
            return;
        }
        opened = Mathf.Min(1f, opened + 1f / 200f);
        room.ScreenMovement(null, new Vector2(0f, 0f), 0.25f);
        // Only let him through once it is all the way up.
        if (opened >= 1f) Clear();
    }

    private void Clear()
    {
        clear = true;
        Fill(false);
    }

    private void Flood()
    {
        if (room.waterObject == null) room.AddWater();
        float full = (room.TileHeight - 1) * 20f;
        if (room.waterObject!.fWaterLevel < full)
            room.waterObject.fWaterLevel = Mathf.Min(full, Mathf.Max(0f, room.waterObject.fWaterLevel) + FloodSpeed);
    }

    private void Shine(int i)
    {
        if (lights[i] == null && glow[i] > 0.02f)
        {
            lights[i] = new LightSource(spots[i] + new Vector2(0f, SymbolHeight), false, GateTypes.Warm, this) { requireUpKeep = true };
            room.AddObject(lights[i]);
        }
        if (lights[i] is not { } light) return;
        light.stayAlive = true;
        light.setRad = 40f + 110f * glow[i];
        light.setAlpha = glow[i] * 0.8f;
        if (light.slatedForDeletetion || light.room != room) lights[i] = null;
    }

    // The door, its edge, the six symbols, then the five places over the door that fill as he chooses.
    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        var sprites = new List<FSprite>
        {
            new("pixel") { scaleX = DoorWidth, anchorY = 0f },
            new("pixel") { scaleX = 3f, anchorY = 0f },
        };
        for (int i = 0; i < spots.Length; i++) sprites.Add(new FSprite(KeyPattern.Sprite(i % KeyPattern.Symbols)) { scale = 0.8f });
        for (int i = 0; i < KeyPattern.Length; i++) sprites.Add(new FSprite("pixel") { scale = 5f });
        sLeaser.sprites = sprites.ToArray();
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        // It rises into the rock above, so it only has to get shorter from below.
        float height = DoorHeight * (1f - Mathf.SmoothStep(0f, 1f, Mathf.Lerp(lastOpened, opened, timeStacker)));
        Vector2 foot = DoorBottom + new Vector2(0f, DoorHeight - height) - camPos;
        sLeaser.sprites[0].SetPosition(foot);
        sLeaser.sprites[0].scaleY = height;
        sLeaser.sprites[1].SetPosition(foot);
        sLeaser.sprites[1].scaleY = height;

        Color dark = Color.Lerp(rCam.currentPalette.blackColor, rCam.currentPalette.fogColor, 0.3f);
        for (int i = 0; i < spots.Length; i++)
        {
            FSprite symbol = sLeaser.sprites[2 + i];
            symbol.SetPosition(spots[i] + new Vector2(0f, SymbolHeight) - camPos);
            symbol.color = Color.Lerp(dark, GateTypes.Warm, Mathf.Lerp(lastGlow[i], glow[i], timeStacker));
        }
        for (int i = 0; i < KeyPattern.Length; i++)
        {
            FSprite place = sLeaser.sprites[2 + spots.Length + i];
            place.SetPosition(new Vector2(DoorBottom.x - DoorWidth / 2f - 14f, DoorBottom.y + DoorHeight / 2f + (2 - i) * 16f) - camPos);
            bool filled = attempts.Open || i < attempts.Entered.Count;
            place.color = refusal > 0f ? Color.Lerp(dark, new Color(0.9f, 0.15f, 0.1f), refusal) : filled ? GateTypes.Warm : dark;
        }
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        sLeaser.sprites[0].color = palette.blackColor;
        sLeaser.sprites[1].color = Color.Lerp(palette.blackColor, palette.fogColor, 0.35f);
    }

    public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner) =>
        GateTypes.Add(sLeaser, newContatiner ?? rCam.ReturnFContainer("Midground"));
}
