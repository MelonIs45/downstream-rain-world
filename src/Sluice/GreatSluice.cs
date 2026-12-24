using Downstream.Gate;
using Downstream.History;
using RWCustom;
using UnityEngine;

namespace Downstream.Sluice;

/// <summary>
/// The great sluice: a gate at the foot of a dam, and the wheel that works it. The Forebear turns it by standing at the wheel for a moment, either way, as often as he likes.
/// By the Heir's time it has rusted however it was left.
/// </summary>
internal sealed class GreatSluice : UpdatableAndDeletable, IDrawable
{
    private const float Reach = 40f;
    private const int TicksToTurn = 90;
    private const float WaterSpeed = 1.2f;
    private const int Spokes = 4;

    private static PlacedObject.Type gateType = null!;
    private static PlacedObject.Type wheelType = null!;

    private readonly IntRect gate;
    private readonly Vector2 wheel;
    private readonly bool works;
    private readonly int shutLevel;
    private readonly int openLevel;
    private bool open;
    private bool mustStepAway;
    private int waited;
    private float raised;
    private float lastRaised;
    private float turn;
    private float lastTurn;
    private bool moving;

    private GreatSluice(Room room, IntRect gate, Vector2 wheel)
    {
        this.room = room;
        this.gate = gate;
        this.wheel = wheel;
        works = room.game.StoryCharacter == Slugcats.Forebear;
        open = SluiceWater.IsOpen(room.game);
        raised = lastRaised = open ? 1f : 0f;

        // The dam holds its basin full for as long as it is shut, so in this room the "drained" level is the usual one.
        SluiceWater.Levels? levels = SluiceWater.In(room);
        openLevel = levels?.Flooded ?? room.defaultWaterLevel;
        shutLevel = levels?.Drained ?? room.defaultWaterLevel;
        Fill(!open);
    }

    public static void Apply()
    {
        // The names are saved in room settings, so don't change them.
        gateType = new PlacedObject.Type("DownstreamSluiceGate", true);
        wheelType = new PlacedObject.Type("DownstreamSluiceWheel", true);
        On.PlacedObject.GenerateEmptyData += PlacedObject_GenerateEmptyData;
        On.Room.Loaded += Room_Loaded;
    }

    private static void PlacedObject_GenerateEmptyData(On.PlacedObject.orig_GenerateEmptyData orig, PlacedObject self)
    {
        orig(self);
        if (self.type == gateType) self.data = new PlacedObject.GridRectObjectData(self);
    }

    private static void Room_Loaded(On.Room.orig_Loaded orig, Room self)
    {
        orig(self);
        if (self.game is not { IsStorySession: true } game || (game.StoryCharacter != Slugcats.Forebear && game.StoryCharacter != Slugcats.Heir)) return;

        PlacedObject? gate = self.roomSettings.placedObjects.Find(p => p.active && p.type == gateType);
        PlacedObject? wheel = self.roomSettings.placedObjects.Find(p => p.active && p.type == wheelType);
        if (gate != null && wheel != null) self.AddObject(new GreatSluice(self, ((PlacedObject.GridRectObjectData)gate.data).Rect, wheel.pos - new Vector2(0f, 10f)));
    }

    private Vector2 Hub => wheel + new Vector2(0f, 34f);
    private Vector2 GateTop => new((gate.left + gate.right + 1) * 10f, (gate.top + 1) * 20f);
    private float GateHeight => (gate.top - gate.bottom + 1) * 20f;

    private void Fill(bool solid)
    {
        for (int x = gate.left; x <= gate.right; x++)
            for (int y = gate.bottom; y <= gate.top; y++)
                room.GetTile(x, y).Terrain = solid ? Room.Tile.TerrainType.Solid : Room.Tile.TerrainType.Air;
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        lastRaised = raised;
        lastTurn = turn;

        if (works && !moving)
        {
            bool beside = IsAnyoneBeside();
            if (!beside) mustStepAway = false;
            waited = beside && !mustStepAway ? waited + 1 : Mathf.Max(0, waited - 3);
            // It creaks round a little first, so he can tell something is about to happen and step away.
            turn += waited > 0 && beside ? 0.4f : 0f;
            if (waited >= TicksToTurn) Turn();
        }
        if (moving) Move();
    }

    private bool IsAnyoneBeside()
    {
        foreach (AbstractCreature player in room.game.Players)
            if (player.realizedCreature is Player { dead: false } slugcat && slugcat.room == room
                && slugcat.mainBodyChunk.vel.magnitude < 1.5f && Custom.DistLess(slugcat.mainBodyChunk.pos, wheel + new Vector2(0f, 15f), Reach)) return true;
        return false;
    }

    private void Turn()
    {
        waited = 0;
        mustStepAway = true;
        moving = true;
        open = !open;
        // Part of his recording, so dying before he next sleeps undoes it.
        HistoryStore.Recording(room.game.GetStorySession.saveState).SluiceOpen = open;
        WaterPaths.Refresh(room.game, room.world.abstractRooms);
        Plugin.Log.LogInfo($"The great sluice is {(open ? "open" : "shut")}");
        room.PlaySound(SoundID.Gate_Clamp_Lock, Hub, 1f, 0.6f);
        // Nobody can be left inside it, because it only comes down on open water.
        if (open) Fill(false);

        HUD.TextPrompt? prompt = room.game.cameras[0].hud?.textPrompt;
        prompt?.AddMessage(room.game.rainWorld.inGameTranslator.Translate(open ? "Far below, water pours into the lowlands." : "Far below, the water begins to settle."), 20, 220, false, true);
    }

    private void Move()
    {
        raised = Mathf.MoveTowards(raised, open ? 1f : 0f, 1f / 160f);
        turn += open ? 3f : -3f;
        room.ScreenMovement(null, Vector2.zero, 0.2f);

        float target = (open ? openLevel : shutLevel) * 20f + 10f;
        bool settled = true;
        if (room.waterObject != null)
        {
            room.waterObject.fWaterLevel = Mathf.MoveTowards(room.waterObject.fWaterLevel, target, WaterSpeed);
            settled = Mathf.Abs(room.waterObject.fWaterLevel - target) < 0.5f;
        }
        if (raised != (open ? 1f : 0f) || !settled) return;
        if (!open)
        {
            // Wait for anyone still in the way.
            if (IsBlocked()) return;
            Fill(true);
        }
        moving = false;
        room.PlaySound(SoundID.Gate_Clamp_Lock, GateTop, 1f, 0.8f);
    }

    private bool IsBlocked()
    {
        foreach (AbstractCreature creature in room.abstractRoom.creatures)
        {
            if (creature.realizedCreature is not { } real || real.room != room) continue;
            foreach (BodyChunk chunk in real.bodyChunks)
            {
                IntVector2 at = room.GetTilePosition(chunk.pos);
                if (at.x >= gate.left - 1 && at.x <= gate.right + 1 && at.y >= gate.bottom - 1 && at.y <= gate.top + 1) return true;
            }
        }
        return false;
    }

    // The gate, its lit edge, a post, then the wheel's rim as short pieces and its spokes.
    private const int RimPieces = 12;
    private const float RimRadius = 21f;

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[3 + RimPieces + Spokes];
        float width = (gate.right - gate.left + 1) * 20f;
        sLeaser.sprites[0] = new FSprite("pixel") { scaleX = width, anchorY = 1f };
        sLeaser.sprites[1] = new FSprite("pixel") { scaleX = width, scaleY = 3f, anchorY = 0f };
        sLeaser.sprites[2] = new FSprite("pixel") { scaleX = 6f, scaleY = 34f, anchorY = 0f };
        float piece = 2f * RimRadius * Mathf.Tan(Mathf.PI / RimPieces) + 1f;
        for (int i = 0; i < RimPieces; i++) sLeaser.sprites[3 + i] = new FSprite("pixel") { scaleX = piece, scaleY = 4f };
        for (int i = 0; i < Spokes; i++) sLeaser.sprites[3 + RimPieces + i] = new FSprite("pixel") { scaleX = 3f, scaleY = RimRadius * 2f + 8f };
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        float height = GateHeight * (1f - Mathf.SmoothStep(0f, 1f, Mathf.Lerp(lastRaised, raised, timeStacker)));
        sLeaser.sprites[0].SetPosition(GateTop - camPos);
        sLeaser.sprites[0].scaleY = height;
        sLeaser.sprites[1].SetPosition(GateTop - new Vector2(0f, height) - camPos);
        sLeaser.sprites[2].SetPosition(wheel - camPos);

        float angle = Mathf.Lerp(lastTurn, turn, timeStacker);
        for (int i = 0; i < RimPieces; i++)
        {
            float at = angle + i * 360f / RimPieces;
            FSprite rim = sLeaser.sprites[3 + i];
            rim.SetPosition(Hub + Custom.DegToVec(at) * RimRadius - camPos);
            rim.rotation = at;
        }
        for (int i = 0; i < Spokes; i++)
        {
            FSprite spoke = sLeaser.sprites[3 + RimPieces + i];
            spoke.SetPosition(Hub - camPos);
            spoke.rotation = angle + i * 180f / Spokes;
        }
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        // Rust shows it no longer turns. The Forebear's is worn shiny.
        Color metal = works ? Color.Lerp(palette.blackColor, palette.fogColor, 0.5f) : Color.Lerp(palette.blackColor, new Color(0.42f, 0.2f, 0.1f), 0.75f);
        for (int i = 0; i < sLeaser.sprites.Length; i++)
            sLeaser.sprites[i].color = i == 0 || i == 2 ? palette.blackColor : i == 1 ? Color.Lerp(palette.blackColor, palette.fogColor, 0.35f) : metal;
    }

    public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner) =>
        GateTypes.Add(sLeaser, newContatiner ?? rCam.ReturnFContainer("Midground"));
}
