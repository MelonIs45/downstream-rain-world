using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Downstream.Futures;
using MonoMod.RuntimeDetour;
using RWCustom;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Downstream.Creatures;

/// <summary>One rimecoat's hunting: find a flat bit of snow, dig in, wait, then burst out at whatever comes near.</summary>
internal sealed class RimecoatAmbush
{
    private static readonly ConditionalWeakTable<Lizard, RimecoatAmbush> All = new();

    private readonly Lizard lizard;
    private readonly List<FSprite> hidden = new();
    private SnowMound? mound;
    private AbstractCreature? target;
    private int settling;
    private int uncomfortable;
    private int rest;
    private int warning;
    private int breath;

    /// <summary>0 when it is out in the open, 1 when it is right under the snow.</summary>
    public float Depth { get; private set; }

    /// <summary>The snow is shaking, because it is about to lunge.</summary>
    public bool AboutToStrike => warning > 0;

    public Lizard Lizard => lizard;
    private bool Lying => Depth > 0f && target == null;
    private bool Covered => Depth > 0.9f;

    private RimecoatAmbush(Lizard lizard) => this.lizard = lizard;

    public static RimecoatAmbush? Of(Lizard? lizard) => Rimecoat.Is(lizard) ? All.GetValue(lizard!, l => new RimecoatAmbush(l)) : null;

    public static void Apply()
    {
        On.LizardAI.ctor += LizardAI_ctor;
        On.LizardAI.Update += LizardAI_Update;
        On.LizardAI.LurkTracker.Utility += LurkTracker_Utility;
        On.LizardAI.LurkTracker.LurkPosScore += LurkTracker_LurkPosScore;
        On.LizardAI.LurkTracker.Update += LurkTracker_Update;
        On.Lizard.Update += Lizard_Update;
        On.Lizard.FollowConnection += Lizard_FollowConnection;
        On.Lizard.EnterAnimation += Lizard_EnterAnimation;
        On.Lizard.Violence += Lizard_Violence;
        On.LizardVoice.MakeSound_Emotion_float += LizardVoice_MakeSound;
        On.LizardGraphics.DrawSprites += LizardGraphics_DrawSprites;
        _ = new Hook(typeof(Lizard).GetProperty(nameof(Lizard.VisibilityBonus))!.GetGetMethod(), new Func<Func<Lizard, float>, Lizard, float>(Lizard_VisibilityBonus));
    }

    // Choosing where to lie. The game has this for white lizards and salamanders, but only for them.

    private static void LizardAI_ctor(On.LizardAI.orig_ctor orig, LizardAI self, AbstractCreature creature, World world)
    {
        orig(self, creature, world);
        if (creature.creatureTemplate.type != Rimecoat.Type || self.lurkTracker != null) return;
        self.lurkTracker = new LizardAI.LurkTracker(self, self.lizard);
        self.AddModule(self.lurkTracker);
        self.utilityComparer.AddComparedModule(self.lurkTracker, null, Mathf.Lerp(0.4f, 0.3f, creature.personality.energy), 1f);
    }

    // The game lets a lurking lizard stop a few tiles short, which is no good if only one patch is flat.
    private static void LizardAI_Update(On.LizardAI.orig_Update orig, LizardAI self)
    {
        orig(self);
        if (self.behavior != LizardAI.Behavior.Lurk || Of(self.lizard) is not { Depth: 0f }) return;
        WorldCoordinate spot = self.lurkTracker.lurkPosition;
        self.creature.abstractAI.SetDestination(spot);
        self.runSpeed = Custom.ManhattanDistance(self.creature.pos, spot) > 1 ? Mathf.Max(self.runSpeed, 0.6f) : 0f;
    }

    private static float LurkTracker_Utility(On.LizardAI.LurkTracker.orig_Utility orig, LizardAI.LurkTracker self) =>
        Of(self.lizard) is RimecoatAmbush ambush ? (ambush.rest == 0 && ColdWeather.In(self.lizard.room) > 0f ? 0.5f : 0f) : orig(self);

    private static void LurkTracker_Update(On.LizardAI.LurkTracker.orig_Update orig, LizardAI.LurkTracker self)
    {
        // Once it is lying down, it stays.
        if (Of(self.lizard) is not RimecoatAmbush ambush)
        {
            orig(self);
            return;
        }
        if (ambush.Lying)
        {
            self.lurkPosition = self.lizard.abstractCreature.pos;
            return;
        }
        orig(self);
        ambush.FindSpot(self);
    }

    // The game now and then moves the spot to anywhere at all, and doesn't look for a better one if that happens to be close by.
    private void FindSpot(LizardAI.LurkTracker tracker)
    {
        Room room = lizard.room;
        bool good = tracker.lurkPosition.room == room.abstractRoom.index && CanLieAt(room, tracker.lurkPosition.Tile);
        if (good && uncomfortable < 200) return;

        IntVector2 here = lizard.abstractCreature.pos.Tile;
        for (int i = 0; i < 10; i++)
        {
            IntVector2 there = new(here.x + Random.Range(-20, 21), here.y + Random.Range(-15, 16));
            if (good && there.FloatDist(tracker.lurkPosition.Tile) < 4f) continue;
            if (!CanLieAt(room, there) || tracker.LurkPosScore(room.GetWorldCoordinate(there)) < -500f) continue;
            tracker.lurkPosition = room.GetWorldCoordinate(there);
            tracker.lookPosition = there;
            tracker.bestVisLook = 0;
            uncomfortable = 0;
            return;
        }
    }

    private static float LurkTracker_LurkPosScore(On.LizardAI.LurkTracker.orig_LurkPosScore orig, LizardAI.LurkTracker self, WorldCoordinate testLurkPos)
    {
        float score = orig(self, testLurkPos);
        if (!Rimecoat.Is(self.lizard) || score < -5000f) return score;
        return CanLieAt(self.lizard.room, testLurkPos.Tile) ? score + 10f : -1000f;
    }

    /// <summary>Three tiles of level ground with nothing just above, and not beside a pipe, where nobody could see it coming.</summary>
    private static bool CanLieAt(Room room, IntVector2 tile)
    {
        for (int x = -1; x <= 1; x++)
        {
            if (!room.GetTile(tile.x + x, tile.y - 1).Solid) return false;
            for (int y = 0; y < 3; y++)
                if (room.GetTile(tile.x + x, tile.y + y).Terrain != Room.Tile.TerrainType.Air) return false;
        }
        foreach (ShortcutData shortcut in room.shortcuts)
            if (shortcut.shortCutType == ShortcutData.Type.RoomExit && shortcut.StartTile.FloatDist(tile) < 9f) return false;
        return true;
    }

    // Lying in wait.

    private static void Lizard_Update(On.Lizard.orig_Update orig, Lizard self, bool eu)
    {
        orig(self, eu);
        if (Of(self) is RimecoatAmbush ambush && self.room != null) ambush.Update();
    }

    private void Update()
    {
        if (rest > 0) rest--;
        Room room = lizard.room;
        if (!lizard.Consious || lizard.Stunned || lizard.enteringShortCut.HasValue || lizard.Submersion > 0.3f || lizard.grabbedBy.Exists(g => g.pacifying))
        {
            if (Depth > 0f) Surface();
            return;
        }

        if (target != null) Strike();
        else if (Depth > 0f) Lie(room);
        else
        {
            settling = WantsToDigIn() ? settling + 1 : 0;
            if (settling > 20) Lie(room);
            // It got there, and for some reason can't lie down. After a while it tries somewhere else.
            else if (rest == 0 && settling == 0 && lizard.AI?.behavior == LizardAI.Behavior.Lurk && Custom.ManhattanDistance(lizard.abstractCreature.pos, lizard.AI.lurkTracker.lurkPosition) <= 1) uncomfortable++;
        }
    }

    private bool WantsToDigIn()
    {
        if (rest > 0 || lizard.AI?.behavior != LizardAI.Behavior.Lurk || lizard.grasps[0] != null || ColdWeather.In(lizard.room) <= 0f) return false;
        // Its back can arch into the tile above, so what counts is being on the spot with its head and tail level.
        WorldCoordinate spot = lizard.AI.lurkTracker.lurkPosition;
        if (spot.room != lizard.room.abstractRoom.index || !CanLieAt(lizard.room, spot.Tile)) return false;
        IntVector2 middle = lizard.room.GetTilePosition(lizard.bodyChunks[1].pos);
        if (Math.Abs(middle.x - spot.x) > 2 || middle.y < spot.y || middle.y > spot.y + 1) return false;
        if (Math.Abs(lizard.bodyChunks[0].pos.y - lizard.bodyChunks[2].pos.y) > 14f) return false;
        // Not while anything it could eat is watching.
        return Prey(Ambush.Reach * 2f) == null;
    }

    private void Lie(Room room)
    {
        LizardAI.Behavior behavior = lizard.AI.behavior;
        if (behavior == LizardAI.Behavior.EscapeRain || behavior == LizardAI.Behavior.Injured || behavior == LizardAI.Behavior.FollowFriend || ColdWeather.In(room) <= 0f)
        {
            Surface();
            return;
        }

        uncomfortable = 0;
        Depth = Math.Min(1f, Depth + 1f / Ambush.DigIn);
        KeepStill();
        if (mound == null || mound.slatedForDeletetion || mound.room != room) room.AddObject(mound = new SnowMound(this));
        if (!Covered)
        {
            // Snow thrown up as it digs.
            if (Random.value < 0.35f) room.AddObject(new Powder(lizard.bodyChunks[Random.Range(0, 3)].pos + new Vector2(0f, -6f), new Vector2(Random.Range(-2f, 2f), Random.Range(1f, 4f))));
            return;
        }

        Breathe(room);
        if (Prey(Ambush.Reach) is not Creature prey) return;
        // Coming out for good, whether or not it catches anything.
        target = prey.abstractCreature;
        warning = Ambush.Warning;
        lizard.AI.tracker.SeeCreature(target);
        FaceTarget();
        lizard.EnterAnimation(Lizard.Animation.PrepareToLounge, true);
    }

    private void KeepStill()
    {
        foreach (BodyChunk chunk in lizard.bodyChunks) chunk.vel.x *= 0.4f;
        // Staying put isn't being stuck.
        lizard.desperationSmoother = 0f;
        lizard.timeSpentTryingThisMove = 0;
        lizard.bodyWiggleCounter = 0;
        lizard.bubble = 0;
        lizard.JawOpen = 0f;
    }

    private void Breathe(Room room)
    {
        // Out for a second, then in for two. The plume hangs for a while, so there is nearly always something to see.
        if (++breath > 120) breath = 0;
        if (breath < 40 && breath % 5 == 0) room.AddObject(new BreathPuff(mound?.Nose ?? lizard.mainBodyChunk.pos));
    }

    /// <summary>The closest thing it could reach, or nothing.</summary>
    private Creature? Prey(float reach)
    {
        Creature? closest = null;
        float nearest = float.MaxValue;
        foreach (AbstractCreature there in lizard.room.abstractRoom.creatures)
        {
            if (there.realizedCreature is not Creature creature || creature == lizard || creature.room != lizard.room || creature.dead || creature.inShortcut || creature.Template.smallCreature) continue;
            Vector2 away = creature.mainBodyChunk.pos - lizard.bodyChunks[1].pos;
            float distance = away.magnitude;
            if (distance > nearest || distance > reach * 1.5f) continue;
            bool close = reach > Ambush.Reach || Ambush.Strikes(away.x, away.y, creature.mainBodyChunk.vel.magnitude, Creeping(creature));
            if (!close || !lizard.room.VisualContact(lizard.bodyChunks[1].pos, creature.mainBodyChunk.pos)) continue;
            // Lizards only make up their minds about slugcats they have noticed, so notice it first.
            if (lizard.AI.tracker.RepresentationForCreature(there, true) is not Tracker.CreatureRepresentation seen) continue;
            if (lizard.AI.DynamicRelationship(seen).type != CreatureTemplate.Relationship.Type.Eats) continue;
            closest = creature;
            nearest = distance;
        }
        return closest;
    }

    // Crawling over bumps, the game keeps switching a slugcat out of its crawl for a moment, so being low and slow counts as well.
    private static bool Creeping(Creature creature)
    {
        if (creature is not Player player) return false;
        if (player.bodyMode == Player.BodyModeIndex.Crawl || player.bodyMode == Player.BodyModeIndex.CorridorClimb) return true;
        return player.bodyMode == Player.BodyModeIndex.Default && player.mainBodyChunk.vel.magnitude < 3.5f && Math.Abs(player.bodyChunks[0].pos.y - player.bodyChunks[1].pos.y) < 10f;
    }

    private void Strike()
    {
        FaceTarget();
        if (warning > 0)
        {
            KeepStill();
            if (--warning > 0) return;
            Burst();
            return;
        }
        if (lizard.animation == Lizard.Animation.Lounge || lizard.animation == Lizard.Animation.PrepareToLounge) return;
        // The lunge is over. From here it hunts like any other lizard.
        target = null;
    }

    private void FaceTarget()
    {
        if (target != null && lizard.AI.tracker.RepresentationForCreature(target, true) is Tracker.CreatureRepresentation seen) lizard.AI.focusCreature = seen;
    }

    private void Burst()
    {
        for (int i = 0; i < 26; i++)
            lizard.room.AddObject(new Powder(lizard.bodyChunks[i % 3].pos + new Vector2(Random.Range(-14f, 14f), -4f), new Vector2(Random.Range(-6f, 6f), Random.Range(2f, 11f))));
        lizard.room.PlaySound(SoundID.Snail_Pop, lizard.mainBodyChunk, false, 0.35f, 0.6f);
        Surface(false);
    }

    /// <summary>Comes out, and rests before it lies down again.</summary>
    private void Surface(bool quietly = true)
    {
        if (quietly)
        {
            target = null;
            warning = 0;
            for (int i = 0; i < 8; i++)
                lizard.room.AddObject(new Powder(lizard.bodyChunks[i % 3].pos, new Vector2(Random.Range(-3f, 3f), Random.Range(1f, 5f))));
        }
        Depth = 0f;
        settling = 0;
        rest = Ambush.Rest;
        mound?.Destroy();
        mound = null;
    }

    private static void Lizard_FollowConnection(On.Lizard.orig_FollowConnection orig, Lizard self, float runSpeed)
    {
        if (Of(self) is not { Depth: > 0f }) orig(self, runSpeed);
    }

    private static void Lizard_EnterAnimation(On.Lizard.orig_EnterAnimation orig, Lizard self, Lizard.Animation anim, bool forceAnimationChange)
    {
        RimecoatAmbush? ambush = Of(self);
        // Under the snow it doesn't rear up at what it hears or sees.
        if (ambush is { Lying: true } && anim != Lizard.Animation.PrepareToLounge && anim != Lizard.Animation.Standard) return;
        // It has made its mind up. Nothing it sees while the snow shakes changes that.
        if (ambush is { AboutToStrike: true } && self.animation == Lizard.Animation.PrepareToLounge && anim != Lizard.Animation.Lounge) return;
        orig(self, anim, forceAnimationChange);

        // The game lunges the way the lizard is facing if its prey is behind it. This one comes out whichever way the prey is.
        if (ambush?.target?.realizedCreature is not Creature prey || anim != Lizard.Animation.Lounge || prey.room != self.room) return;
        Vector2 way = Custom.DirVec(self.mainBodyChunk.pos, prey.mainBodyChunk.pos);
        self.loungeDir = new Vector2(way.x, (way.y > 0f ? way.y + self.lizardParams.loungeJumpyness : way.y) * 0.5f);
    }

    private static void Lizard_Violence(On.Lizard.orig_Violence orig, Lizard self, BodyChunk source, Vector2? directionAndMomentum, BodyChunk hitChunk, PhysicalObject.Appendage.Pos onAppendagePos, Creature.DamageType type, float damage, float stunBonus)
    {
        if (Of(self) is { Depth: > 0f } ambush && self.room != null) ambush.Surface();
        orig(self, source, directionAndMomentum, hitChunk, onAppendagePos, type, damage, stunBonus);
    }

    private static void LizardVoice_MakeSound(On.LizardVoice.orig_MakeSound_Emotion_float orig, LizardVoice self, LizardVoice.Emotion emotion, float intensity)
    {
        if (Of(self.lizard) is not { Depth: > 0f }) orig(self, emotion, intensity);
    }

    // -1 is as hard to see as the game allows.
    private static float Lizard_VisibilityBonus(Func<Lizard, float> orig, Lizard self) =>
        Of(self) is { Depth: > 0f and float depth } ? Mathf.Lerp(orig(self), -1f, depth) : orig(self);

    // The lizard fades as the snow closes over it, then isn't drawn at all.
    private static void LizardGraphics_DrawSprites(On.LizardGraphics.orig_DrawSprites orig, LizardGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        if (Of(self.lizard) is not RimecoatAmbush ambush)
        {
            orig(self, sLeaser, rCam, timeStacker, camPos);
            return;
        }

        // The game only sets some of these when they change, so put them back the way it left them.
        foreach (FSprite sprite in ambush.hidden) sprite.isVisible = true;
        ambush.hidden.Clear();
        orig(self, sLeaser, rCam, timeStacker, camPos);
        if (!ambush.Covered) return;
        foreach (FSprite sprite in sLeaser.sprites)
        {
            if (!sprite.isVisible) continue;
            sprite.isVisible = false;
            ambush.hidden.Add(sprite);
        }
    }
}
