using Downstream.History;
using RWCustom;
using UnityEngine;

namespace Downstream.Towers;

/// <summary>
/// The signal lamp in the stand-in tower. When the Forebear stands by it for a moment it lights up,
/// locks his history and unlocks the Heir. By the Heir's time it has gone out.
/// The real tower replaces this in milestone 6.
/// </summary>
internal sealed class Beacon : UpdatableAndDeletable, IDrawable
{
    private const float Reach = 45f;
    private const int TicksToLight = 80;
    private const float Height = 46f;

    private static PlacedObject.Type placedType = null!;

    private readonly Vector2 foot;
    private int waited;
    private bool lit;
    private float glow;
    private float lastGlow;
    private LightSource? light;

    private Beacon(Vector2 foot) => this.foot = foot;

    private Vector2 Lamp => foot + new Vector2(0f, Height);

    public static void Apply()
    {
        // The name is saved in room settings, so don't change it.
        placedType = new PlacedObject.Type("DownstreamBeacon", true);
        On.Room.Loaded += Room_Loaded;
    }

    private static void Room_Loaded(On.Room.orig_Loaded orig, Room self)
    {
        orig(self);
        if (self.game == null) return;
        foreach (PlacedObject placed in self.roomSettings.placedObjects)
            if (placed.active && placed.type == placedType) self.AddObject(new Beacon(placed.pos - new Vector2(0f, 10f)));
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        lastGlow = glow;

        bool forebear = room.game.IsStorySession && room.game.StoryCharacter == Slugcats.Forebear;
        if (!lit && forebear)
        {
            waited = IsAnyoneBeside() ? waited + 1 : Mathf.Max(0, waited - 2);
            if (waited >= TicksToLight) Light();
        }

        // It flickers up while he waits, then stays on.
        float target = lit ? Random.Range(0.92f, 1f) : 0.6f * waited / TicksToLight * Random.value;
        glow = Mathf.Lerp(glow, target, 0.12f);

        if (light == null && glow > 0.02f)
        {
            light = new LightSource(Lamp, false, new Color(1f, 0.85f, 0.55f), this) { requireUpKeep = true };
            room.AddObject(light);
        }
        if (light != null)
        {
            light.stayAlive = true;
            light.setRad = 60f + 340f * glow;
            light.setAlpha = glow;
            if (light.slatedForDeletetion || light.room != room) light = null;
        }
    }

    private bool IsAnyoneBeside()
    {
        foreach (AbstractCreature player in room.game.Players)
            if (player.realizedCreature is Player { dead: false } slugcat && slugcat.room == room && Custom.DistLess(slugcat.mainBodyChunk.pos, foot + new Vector2(0f, 15f), Reach)) return true;
        return false;
    }

    private void Light()
    {
        lit = true;
        room.PlaySound(SoundID.SS_AI_Give_The_Mark_Boom, Lamp, 0.5f, 1.4f);
        bool saved = HistoryStore.Lock(room.game, Tower.West);
        Plugin.Log.LogInfo($"The beacon is lit. History saved: {saved}");

        HUD.TextPrompt? prompt = room.game.cameras[0].hud?.textPrompt;
        if (prompt == null) return;
        InGameTranslator translator = room.game.rainWorld.inGameTranslator;
        if (saved)
        {
            prompt.AddMessage(translator.Translate("Far to the east, another light answers."), 20, 200, false, true);
            prompt.AddMessage(translator.Translate("What you left behind will last. The Heir can begin his descent."), 0, 280, false, true);
        }
        else prompt.AddMessage("Downstream could not save this. Restart the game and light the lamp again.", 20, 300, false, true);
    }

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new[]
        {
            new FSprite("pixel") { scaleX = 5f, scaleY = Height, anchorY = 0f },
            new FSprite("pixel") { scaleX = 16f, scaleY = 4f, anchorY = 0f },
            new FSprite("pixel") { scaleX = 18f, scaleY = 18f, rotation = 45f },
            new FSprite("pixel") { scaleX = 11f, scaleY = 11f, rotation = 45f },
        };
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        for (int i = 0; i < sLeaser.sprites.Length; i++)
            sLeaser.sprites[i].SetPosition((i < 2 ? foot : Lamp) - camPos);
        Color dark = rCam.currentPalette.blackColor;
        sLeaser.sprites[3].color = Color.Lerp(Color.Lerp(dark, rCam.currentPalette.fogColor, 0.35f), new Color(1f, 0.93f, 0.75f), Mathf.Lerp(lastGlow, glow, timeStacker));
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        foreach (FSprite sprite in sLeaser.sprites) sprite.color = palette.blackColor;
    }

    public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
    {
        newContatiner ??= rCam.ReturnFContainer("Midground");
        foreach (FSprite sprite in sLeaser.sprites)
        {
            sprite.RemoveFromContainer();
            newContatiner.AddChild(sprite);
        }
    }
}
