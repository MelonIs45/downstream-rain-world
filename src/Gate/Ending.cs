using System.Collections.Generic;
using System.Linq;
using Downstream.Forebear;
using Downstream.Futures;
using Downstream.History;
using Downstream.Looks;
using Downstream.Story;
using RWCustom;
using UnityEngine;

namespace Downstream.Gate;

/// <summary>
/// The last room. Past the gate the world lets go of the Heir: he is drawn slowly down a shaft with the five symbols of his key on its wall, and each lights as he passes it.
/// It grows dark and the sound of the world dies away on the way. The one who painted the key is waiting in the light at the bottom, and gets up when he comes. Reaching him ends the story.
/// </summary>
internal sealed class Ending : UpdatableAndDeletable, IDrawable
{
    private const float FadeSeconds = 5f;
    /// <summary>How heavy things are at the bottom, against 1 everywhere else.</summary>
    private const float Weight = 0.22f;
    /// <summary>In pixels a tick, so a screen takes nearly three seconds.</summary>
    private const float Drift = 7f;
    private const int TicksTogether = 240;
    private const int TailPieces = 5;
    /// <summary>How near the Heir comes to him, in pixels.</summary>
    private const float Beside = 34f;
    // "color" in mod/slugbase/forebear.json.
    private static readonly Color Slate = new(0.478f, 0.573f, 0.639f);

    private readonly IntRect tiles;
    private readonly Vector2 middle;
    private readonly Vector2 waiting;
    private readonly Vector2[] symbols;
    private readonly List<int> key;
    private readonly float[] glow;
    private readonly float[] lastGlow;
    private readonly bool[] passed;
    private readonly LightSource?[] symbolLights;
    private readonly float[] volumes;
    private LightSource? light;
    private LightSource? halo;
    private float near;
    private float rise;
    private float lastRise;
    private float white;
    private float lastWhite;
    private float facing = -1f;
    /// <summary>Which side his scarf hangs on. It comes round when he turns.</summary>
    private float side = -1f;
    private float lastSide = -1f;
    private int together = -1;
    private int time;
    private bool over;

    public Ending(Room room, IntRect tiles)
    {
        this.room = room;
        this.tiles = tiles;
        middle = new Vector2((tiles.left + tiles.right + 1) * 10f, (tiles.bottom + tiles.top + 1) * 10f);
        waiting = new Vector2(middle.x, tiles.bottom * 20f);
        key = KeyPattern.For(room.game.GetStorySession.saveState);
        // From the top down, which is the order he passes them in.
        symbols = room.roomSettings.placedObjects.Where(p => p.active && p.type == GateTypes.LastSymbol).Select(p => p.pos).OrderByDescending(p => p.y).ToArray();
        if (symbols.Length != KeyPattern.Length) Plugin.Log.LogError($"{room.abstractRoom.name} has {symbols.Length} of the key's symbols, and needs {KeyPattern.Length}");
        glow = new float[symbols.Length];
        lastGlow = new float[symbols.Length];
        passed = new bool[symbols.Length];
        symbolLights = new LightSource?[symbols.Length];
        volumes = room.roomSettings.ambientSounds.Select(s => s.volume).ToArray();
    }

    /// <summary>Where the shaft opens. Above here he is as heavy as ever.</summary>
    private float Top => symbols.Length > 0 ? symbols[0].y + 300f : room.PixelHeight;

    /// <summary>The way down that touches nothing, which is through each symbol in turn.</summary>
    private float Line(float y)
    {
        if (symbols.Length == 0) return middle.x;
        for (int i = 1; i < symbols.Length; i++)
            if (y > symbols[i].y) return Mathf.Lerp(symbols[i].x, symbols[i - 1].x, Mathf.InverseLerp(symbols[i].y, symbols[i - 1].y, y));
        return symbols[symbols.Length - 1].x;
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        time++;
        lastRise = rise;
        lastWhite = white;
        lastSide = side;
        side = Mathf.MoveTowards(side, facing, 0.25f);

        float nearest = float.MaxValue, lowest = room.PixelHeight;
        foreach (AbstractCreature abstractPlayer in room.game.Players)
        {
            if (abstractPlayer.realizedCreature is not Player { dead: false } player || player.room != room) continue;
            Vector2 pos = player.mainBodyChunk.pos;
            lowest = Mathf.Min(lowest, pos.y);
            float distance = Vector2.Distance(pos, waiting);
            if (distance < nearest && !over) facing = pos.x < waiting.x ? -1f : 1f;
            nearest = Mathf.Min(nearest, distance);
            // Nothing down here can be fallen onto hard.
            if (pos.y < Top)
            {
                bool falling = player.input[0].x == 0 && player.bodyMode != Player.BodyModeIndex.ClimbingOnBeam && player.bodyChunks.All(c => c.ContactPoint is { x: 0, y: 0 } && c.submersion == 0f);
                foreach (BodyChunk chunk in player.bodyChunks)
                {
                    if (chunk.vel.y < -Drift) chunk.vel.y = Mathf.Lerp(chunk.vel.y, -Drift, 0.15f);
                    // The narrow parts of the shaft don't line up, so left to himself he would land on a ledge.
                    if (falling) chunk.vel.x = Mathf.Lerp(chunk.vel.x, Mathf.Clamp((Line(pos.y) - pos.x) * 0.05f, -4f, 4f), 0.1f);
                }
            }
            IntVector2 at = room.GetTilePosition(pos);
            if (together < 0 && at.x >= tiles.left && at.x <= tiles.right && at.y >= tiles.bottom && at.y <= tiles.top) Meet();
        }
        bool here = nearest < float.MaxValue;
        if (here) Quieten(Mathf.InverseLerp(Top, waiting.y + 500f, lowest));

        for (int i = 0; i < symbols.Length; i++)
        {
            lastGlow[i] = glow[i];
            if (here && !passed[i] && lowest < symbols[i].y + 60f)
            {
                passed[i] = true;
                // A step higher each time.
                room.PlaySound(SoundID.Moon_Wake_Up_Swarmer_Ping, symbols[i], 0.9f, 0.6f + 0.1f * i);
            }
            glow[i] = Mathf.Lerp(glow[i], passed[i] ? 1f : 0.12f, 0.05f);
            Shine(ref symbolLights[i], symbols[i], 60f + 260f * glow[i], glow[i] * 0.8f);
        }

        near = Mathf.Lerp(near, over ? 1f : Mathf.InverseLerp(900f, 80f, nearest), 0.05f);
        // The light can be seen from far up the shaft.
        Shine(ref light, middle + new Vector2(0f, 60f), 500f + 500f * near, 0.55f + 0.45f * near);
        Shine(ref halo, waiting + new Vector2(0f, 20f), 90f + 110f * near, 0.1f + 0.05f * near);
        // This one shows on anything, so he can be found by it.
        halo!.flat = true;

        // He gets up as soon as he sees who it is.
        rise = Mathf.MoveTowards(rise, nearest < 320f ? 1f : 0f, 1f / 50f);
        if (together < 0) return;
        // His weight comes back, or he would float off as he stood up.
        room.gravity = 1f;
        together++;
        white = Mathf.InverseLerp(110f, TicksTogether, together);
        if (together >= TicksTogether && !over) End();
    }

    /// <summary>The nearer the bottom, the less anything weighs and the less there is to hear.</summary>
    private void Quieten(float down)
    {
        room.gravity = Mathf.Lerp(1f, Weight, Mathf.InverseLerp(0f, 0.12f, down));
        for (int i = 0; i < volumes.Length && i < room.roomSettings.ambientSounds.Count; i++) room.roomSettings.ambientSounds[i].volume = volumes[i] * (1f - down);
    }

    private void Meet()
    {
        together = 0;
        // He has come all the way. He only has to take the last few steps, and stand there.
        foreach (AbstractCreature abstractPlayer in room.game.Players)
            if (abstractPlayer.realizedCreature is Player { dead: false } player && player.room == room) player.controller = new LastSteps(player, waiting.x);
        room.PlaySound(SoundID.SS_AI_Give_The_Mark_Boom, middle, 0.5f, 0.5f);
    }

    /// <summary>Walks a player up to someone, then has them stand still.</summary>
    private sealed class LastSteps : Player.PlayerController
    {
        private readonly Player player;
        private readonly float x;

        public LastSteps(Player player, float x)
        {
            this.player = player;
            this.x = x;
        }

        public override Player.InputPackage GetInput()
        {
            float away = x - player.mainBodyChunk.pos.x;
            int step = Mathf.Abs(away) > Beside ? (int)Mathf.Sign(away) : 0;
            // Up, now and then, gets him off his belly.
            int up = player.bodyMode == Player.BodyModeIndex.Crawl ? 1 : 0;
            return new Player.InputPackage(false, Options.ControlSetup.Preset.None, step, up, false, false, false, false, false);
        }
    }

    private void End()
    {
        over = true;
        RainWorldGame game = room.game;
        // Something else is already taking the player away.
        if (game.manager.upcomingProcess != null) return;
        Plugin.Log.LogInfo("The Heir ascends");

        // The same steps as the game's own ascension, with our pictures in place of its own.
        RainWorldGame.BeatGameMode(game, true);
        // Without Downpour the game passes no data on to the statistics, and they open as an empty screen with no way out.
        game.manager.statsAfterCredits = ModManager.MSC;
        game.manager.RequestMainProcessSwitch(StoryScenes.Next(game.manager, "Ending_" + (Future.Of(game) ?? Tower.West), ProcessManager.ProcessID.Credits), FadeSeconds);
    }

    private void Shine(ref LightSource? source, Vector2 at, float rad, float alpha)
    {
        if (source == null || source.slatedForDeletetion || source.room != room)
        {
            source = new LightSource(at, false, GateTypes.Warm, this) { requireUpKeep = true };
            room.AddObject(source);
        }
        source.stayAlive = true;
        source.setRad = rad;
        source.setAlpha = alpha;
    }

    // The five symbols, then the one who waits (tail, hips, body, legs, scarf, head, face), then the white.
    private const int Scarf = 4, Turns = 3, Strands = Turns + ForebearScarf.EndPoints + 1, Head = Scarf + Strands, Face = Head + 1;
    private int Figure => symbols.Length;
    private int Sheet => Figure + Face + 1;

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[Sheet + 1];
        for (int i = 0; i < symbols.Length; i++)
        {
            string small = KeyPattern.Sprite(key[i]), large = "k" + small.Substring("smallK".Length);
            sLeaser.sprites[i] = Futile.atlasManager.DoesContainElementWithName(large) ? new FSprite(large) : new FSprite(small) { scale = 2.5f };
        }
        var pieces = new TriangleMesh.Triangle[(TailPieces - 1) * 2];
        for (int i = 0; i < TailPieces - 1; i++)
        {
            pieces[i * 2] = new TriangleMesh.Triangle(i * 2, i * 2 + 1, i * 2 + 2);
            pieces[i * 2 + 1] = new TriangleMesh.Triangle(i * 2 + 1, i * 2 + 2, i * 2 + 3);
        }
        sLeaser.sprites[Figure] = new TriangleMesh("Futile_White", pieces, true);
        sLeaser.sprites[Figure + 1] = new FSprite("HipsA");
        sLeaser.sprites[Figure + 2] = new FSprite("BodyA") { anchorY = 0.7894737f };
        sLeaser.sprites[Figure + 3] = new FSprite("LegsA0") { anchorY = 0.25f };
        for (int i = 0; i < Strands; i++) sLeaser.sprites[Figure + Scarf + i] = new FSprite("pixel");
        sLeaser.sprites[Figure + Head] = new FSprite("HeadA0");
        sLeaser.sprites[Figure + Face] = new FSprite("FaceA0");
        sLeaser.sprites[Sheet] = new FSprite("pixel") { scaleX = 3000f, scaleY = 2000f, alpha = 0f };
        AddToContainer(sLeaser, rCam, null!);
    }

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        Color unlit = Color.Lerp(rCam.currentPalette.blackColor, rCam.currentPalette.fogColor, 0.3f);
        for (int i = 0; i < symbols.Length; i++)
        {
            sLeaser.sprites[i].SetPosition(symbols[i] - camPos);
            sLeaser.sprites[i].color = Color.Lerp(unlit, GateTypes.Warm, Mathf.Lerp(lastGlow[i], glow[i], timeStacker));
        }

        // Sitting with his tail round him, then up on his feet. He breathes, so it is clear he is alive.
        float up = Mathf.SmoothStep(0f, 1f, Mathf.Lerp(lastRise, rise, timeStacker));
        float breath = Mathf.Sin((time + timeStacker) * 0.06f) * 0.6f;
        Vector2 foot = waiting - camPos;
        Vector2 hips = foot + new Vector2(-2f * facing * (1f - up), Mathf.Lerp(5f, 10f, up));
        Vector2 chest = foot + new Vector2(1f * facing, Mathf.Lerp(14f, 25f, up) + breath);
        Vector2 head = chest + new Vector2(2f * facing, Mathf.Lerp(5f, 6f, up) + breath * 0.5f);
        float lean = Custom.AimFromOneVectorToAnother(hips, chest);
        Place(1, hips, lean);
        Place(2, chest, lean);
        Place(3, foot + new Vector2(0f, 4f), 0f);
        Place(Head, head, 6f * facing);
        Place(Face, head + new Vector2(2f * facing, -1f), 0f);
        sLeaser.sprites[Figure + 2].scaleY = Mathf.Lerp(0.85f, 1f, up);
        sLeaser.sprites[Figure + 3].isVisible = up > 0.4f;
        sLeaser.sprites[Figure + Head].scaleX = sLeaser.sprites[Figure + Face].scaleX = sLeaser.sprites[Figure + 3].scaleX = facing;
        DrawScarf(sLeaser, chest, (chest - hips).normalized, foot.y + 1.5f, timeStacker);

        var tail = (TriangleMesh)sLeaser.sprites[Figure];
        for (int i = 0; i < TailPieces; i++)
        {
            float along = i / (TailPieces - 1f), half = Mathf.Lerp(5f, 0.6f, along);
            // Along the ground behind him, with the tip lifting now and then.
            Vector2 at = new(hips.x - facing * 30f * along, Mathf.Lerp(hips.y, foot.y + 4f, Mathf.Sqrt(along)) + along * along * (3f + 4f * Mathf.Sin((time + timeStacker) * 0.025f)));
            tail.MoveVertice(i * 2, at + new Vector2(0f, half));
            tail.MoveVertice(i * 2 + 1, at - new Vector2(0f, half));
        }

        sLeaser.sprites[Sheet].SetPosition(rCam.sSize / 2f);
        sLeaser.sprites[Sheet].alpha = Mathf.SmoothStep(0f, 1f, Mathf.Lerp(lastWhite, white, timeStacker));
        if (slatedForDeletetion || room != rCam.room) sLeaser.CleanSpritesAndRemove();

        void Place(int part, Vector2 at, float turn)
        {
            sLeaser.sprites[Figure + part].SetPosition(at);
            sLeaser.sprites[Figure + part].rotation = turn;
        }
    }

    /// <summary>The same scarf as he wears when he is played, with the loose end lying on the ground while he sits.</summary>
    private void DrawScarf(RoomCamera.SpriteLeaser sLeaser, Vector2 chest, Vector2 up, float ground, float timeStacker)
    {
        int used = 0;
        float turned = Mathf.Lerp(lastSide, side, timeStacker);
        Vector2 across = ForebearScarf.Across(up), neck = chest - up * ForebearScarf.NeckDrop;
        for (int turn = 0; turn < Turns; turn++)
        {
            Vector2 at = neck + up * (turn * 1.8f - 2f), half = across * (6.6f - 0.2f * turn) * turned + up * 0.5f;
            Strand(at - half, at + half, 1.9f, turn == 1 ? ForebearScarf.Cord : ForebearScarf.CordShade);
        }

        Vector2 from = ForebearScarf.Knot(chest, up, turned), way = Vector2.down;
        float back = turned > 0f ? -1f : 1f;
        for (int i = 1; i < ForebearScarf.EndPoints; i++)
        {
            float swing = 0.05f * i * Mathf.Sin((time + timeStacker) * 0.03f - i * 0.4f);
            Vector2 to = from + new Vector2(back * 0.2f + swing, -1f).normalized * ForebearScarf.EndLink;
            if (to.y < ground)
            {
                float down = Mathf.Max(0f, from.y - ground);
                to = new Vector2(from.x + back * Mathf.Sqrt(Mathf.Max(0f, ForebearScarf.EndLink * ForebearScarf.EndLink - down * down)), Mathf.Min(from.y, ground));
            }
            Strand(from, to, 1.7f, ForebearScarf.Cord);
            way = (to - from).normalized;
            from = to;
        }
        Vector2 apart = Custom.PerpendicularVector(way) * 1.8f;
        Strand(from, from + way * 3f + apart, 1f, ForebearScarf.CordShade);
        Strand(from, from + way * 3f - apart, 1f, ForebearScarf.Cord);

        void Strand(Vector2 a, Vector2 b, float width, Color color) => ForebearScarf.Stretch(sLeaser.sprites[Figure + Scarf + used++], a, b, width, color);
    }

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        // The Forebear's own colour. The light on it comes from the lights.
        for (int i = Figure + 1; i < Figure + Scarf; i++) sLeaser.sprites[i].color = Slate;
        sLeaser.sprites[Figure + Head].color = Slate;
        // Darker towards the tip, as when he is played.
        var tail = (TriangleMesh)sLeaser.sprites[Figure];
        for (int i = 0; i < tail.verticeColors.Length; i++) tail.verticeColors[i] = Color.Lerp(Slate, DarkTail.Of(Slate), Mathf.InverseLerp(0.28f, 0.79f, i / (tail.verticeColors.Length - 1f)));
        sLeaser.sprites[Figure + Face].color = palette.blackColor;
        sLeaser.sprites[Sheet].color = new Color(1f, 0.98f, 0.92f);
    }

    public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
    {
        GateTypes.Add(sLeaser, newContatiner ?? rCam.ReturnFContainer("Midground"));
        // In front of everything in the room.
        sLeaser.sprites[Sheet].RemoveFromContainer();
        rCam.ReturnFContainer("Bloom").AddChild(sLeaser.sprites[Sheet]);
    }
}
