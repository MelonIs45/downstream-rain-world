using System.Collections.Generic;
using Downstream.Gate;
using Downstream.History;
using RWCustom;
using UnityEngine;

namespace Downstream.Towers;

/// <summary>
/// The signal lamp in either stand-in tower. When the Forebear stands by it for a moment it lights up,
/// locks his history, unlocks the Heir and flashes the key until he leaves. By the Heir's time it has gone out.
/// The real towers replace this in milestones 6 and 9.
/// </summary>
internal sealed class Beacon : UpdatableAndDeletable, IDrawable
{
    private const float Reach = 45f;
    private const int TicksToLight = 80;
    private const float Height = 46f;
    private const int FlashTicks = 44;
    private const int GapTicks = 14;
    private const int PauseTicks = 100;

    private static PlacedObject.Type placedType = null!;

    private readonly Vector2 foot;
    private int waited;
    private bool lit;
    private float glow;
    private float lastGlow;
    private LightSource? light;
    private List<int>? key;
    private int flashing;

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

        if (lit) flashing++;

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

    /// <summary>The symbol showing now, or -1 between flashes. It goes round for as long as he stays.</summary>
    private int Showing()
    {
        if (key == null || flashing < 0) return -1;
        int at = flashing % (key.Count * (FlashTicks + GapTicks) + PauseTicks);
        int place = at / (FlashTicks + GapTicks);
        return place < key.Count && at % (FlashTicks + GapTicks) < FlashTicks ? key[place] : -1;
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
        flashing = -PauseTicks;
        key = KeyPattern.For(room.game.GetStorySession.saveState);
        room.PlaySound(SoundID.SS_AI_Give_The_Mark_Boom, Lamp, 0.5f, 1.4f);
        // Whichever he lit last is the one that counts.
        Tower tower = TowerRooms.At(room.abstractRoom.name);
        bool saved = HistoryStore.Lock(room.game, tower);
        Plugin.Log.LogInfo($"The {tower} beacon is lit. History saved: {saved}");

        HUD.TextPrompt? prompt = room.game.cameras[0].hud?.textPrompt;
        if (prompt == null) return;
        InGameTranslator translator = room.game.rainWorld.inGameTranslator;
        if (saved)
        {
            prompt.AddMessage(translator.Translate(tower == Tower.East ? "Far to the west, a light answers that all is well." : "Far to the east, another light answers."), 20, 200, false, true);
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
            new FSprite(KeyPattern.Sprite(0)) { isVisible = false },
        };
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        for (int i = 0; i < sLeaser.sprites.Length; i++)
            sLeaser.sprites[i].SetPosition((i < 2 ? foot : i < 4 ? Lamp : Lamp + new Vector2(0f, 62f)) - camPos);
        int symbol = Showing();
        sLeaser.sprites[4].isVisible = symbol >= 0;
        if (symbol >= 0) sLeaser.sprites[4].element = Futile.atlasManager.GetElementWithName(KeyPattern.Sprite(symbol));
        sLeaser.sprites[4].color = GateTypes.Warm;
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
