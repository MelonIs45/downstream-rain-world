using System;
using System.Collections.Generic;
using UnityEngine;

namespace Downstream.Creatures;

/// <summary>
/// A small body on six very long legs, which lives on the cables and eats them. It takes no notice of slugcats, until one hangs from its dinner.
/// This is the breed itself and how the game makes one. <see cref="LinewalkerBody"/> moves, <see cref="LinewalkerAI"/> decides and <see cref="LinewalkerGraphics"/> is what is seen.
/// </summary>
internal static class Linewalker
{
    /// <summary>The name is saved, so don't change it.</summary>
    public static CreatureTemplate.Type Type = null!;

    public static readonly Color Eyes = new(0.95f, 0.72f, 0.32f);

    public static void Apply()
    {
        Type = new CreatureTemplate.Type("DownstreamLinewalker", true);
        On.StaticWorld.InitCustomTemplates += StaticWorld_InitCustomTemplates;
        On.StaticWorld.InitStaticWorld += StaticWorld_InitStaticWorld;
        On.AbstractCreature.Realize += AbstractCreature_Realize;
        On.AbstractCreature.InitiateAI += AbstractCreature_InitiateAI;
        On.CreatureSymbol.SpriteNameOfCreature += CreatureSymbol_SpriteNameOfCreature;
        On.CreatureSymbol.ColorOfCreature += CreatureSymbol_ColorOfCreature;
    }

    private static void StaticWorld_InitCustomTemplates(On.StaticWorld.orig_InitCustomTemplates orig)
    {
        orig();
        try
        {
            StaticWorld.creatureTemplates[Type.Index] = Breed(StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.BlueLizard));
        }
        catch (Exception e)
        {
            Plugin.Log.LogError(e);
        }
    }

    /// <summary>It gets about as blue lizards do, on floors, poles, walls and ceilings, so it can use the paths already worked out for them.</summary>
    private static CreatureTemplate Breed(CreatureTemplate blue)
    {
        var breed = new CreatureTemplate(Type, null, new List<TileTypeResistance>(), new List<TileConnectionResistance>(), new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Ignores, 0f))
        {
            name = "Linewalker",
            pathingPreferencesTiles = (PathCost[])blue.pathingPreferencesTiles.Clone(),
            pathingPreferencesConnections = (PathCost[])blue.pathingPreferencesConnections.Clone(),
            maxAccessibleTerrain = blue.maxAccessibleTerrain,
            mappedNodeTypes = (bool[])blue.mappedNodeTypes.Clone(),
            doubleReachUpConnectionParams = (int[])blue.doubleReachUpConnectionParams.Clone(),
            shortcutAversion = blue.shortcutAversion,
            NPCTravelAversion = blue.NPCTravelAversion,
            waterPathingResistance = blue.waterPathingResistance,
            doPreBakedPathing = false,
            preBakedPathingAncestor = blue,
            AI = true,
            requireAImap = true,
            grasps = 1,
            baseDamageResistance = 1.7f,
            baseStunResistance = 2f,
            instantDeathDamageLimit = 3f,
            offScreenSpeed = 0.3f,
            abstractedLaziness = 50,
            // It stays in the room it lives in. The high mast can only be climbed on ropes, so nothing that eats them may wander in.
            roamBetweenRoomsChance = 0f,
            roamInRoomChance = 0.1f,
            visualRadius = 800f,
            bodySize = 1f,
            dangerousToPlayer = 0.4f,
            meatPoints = 4,
            BlizzardAdapted = true,
            shortcutSegments = 3,
            shortcutColor = Eyes,
            waterRelationship = CreatureTemplate.WaterRelationship.AirOnly,
        };
        return breed;
    }

    // All legs and no meat. Nothing hunts it, and it hunts nothing.
    private static void StaticWorld_InitStaticWorld(On.StaticWorld.orig_InitStaticWorld orig)
    {
        orig();
        foreach (CreatureTemplate other in StaticWorld.creatureTemplates)
            if (other.relationships.Length > Type.Index) other.relationships[Type.Index] = new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Ignores, 0f);
    }

    // The game only makes the creatures it knows, so this one is made first. It then does the same with anything the creature is holding.
    private static void AbstractCreature_Realize(On.AbstractCreature.orig_Realize orig, AbstractCreature self)
    {
        if (self.creatureTemplate.type != Type || self.realizedCreature != null || self.Room == null)
        {
            orig(self);
            return;
        }
        self.realizedCreature = new LinewalkerBody(self, self.world);
        self.InitiateAI();
        foreach (AbstractPhysicalObject.AbstractObjectStick stick in self.stuckObjects)
        {
            if (stick.A.realizedObject == null) stick.A.Realize();
            if (stick.B.realizedObject == null) stick.B.Realize();
        }
    }

    private static void AbstractCreature_InitiateAI(On.AbstractCreature.orig_InitiateAI orig, AbstractCreature self)
    {
        if (self.creatureTemplate.type == Type) self.abstractAI.RealAI = new LinewalkerAI(self, self.world);
        else orig(self);
    }

    private static string CreatureSymbol_SpriteNameOfCreature(On.CreatureSymbol.orig_SpriteNameOfCreature orig, IconSymbol.IconSymbolData iconData) =>
        iconData.critType == Type ? "Kill_BigSpider" : orig(iconData);

    private static Color CreatureSymbol_ColorOfCreature(On.CreatureSymbol.orig_ColorOfCreature orig, IconSymbol.IconSymbolData iconData) =>
        iconData.critType == Type ? Eyes : orig(iconData);
}

/// <summary>The numbers behind its dinner. Kept apart from the game so they can be tested. Times are in game steps, 40 to a second.</summary>
internal static class Dinner
{
    /// <summary>The shortest pole worth eating, in tiles.</summary>
    public const int Shortest = 6;

    /// <summary>How long it chews one pole before it moves on.</summary>
    public const int Meal = 1000;

    /// <summary>How long after a meal until the next one.</summary>
    public const int Rest = 240;

    /// <summary>How fast a rope goes, in pixels a step, when nobody is on it.</summary>
    public const float Reeling = 0.6f;

    /// <summary>How fast it hauls in a rope with a slugcat on the end. Faster than he can climb down, so he has to let go.</summary>
    public const float Hauling = 3.4f;

    /// <summary>It stiffens for this long before it comes for him.</summary>
    public const int Warning = 28;

    /// <summary>How long it stays angry once he has let go, and after he has hit it.</summary>
    public const int Patience = 50, Grudge = 280;

    /// <summary>How long it holds him before it throws him off.</summary>
    public const int Hold = 26;

    /// <summary>How fast he is thrown, and for how long he can't do anything about it.</summary>
    public const float Throw = 19f;
    public const int Dazed = 55;

    /// <summary>How close it has to be to catch him, in pixels.</summary>
    public const float Reach = 38f;

    /// <summary>Where on a rope he is, from 0 at the top to 1 at the end, once some of it has gone in at the top. He is pulled up with it.</summary>
    public static float After(float along, float length, float eaten) =>
        length - eaten < 1f ? 0f : Mathf.Clamp01((along * length - eaten) / (length - eaten));
}
