using System;
using System.Collections.Generic;
using UnityEngine;

namespace Downstream.Creatures;

/// <summary>
/// A broad, harmless glider. It circles up the updrafts, glides down past a ledge, and finds the next updraft. It will carry a slugcat, for a while.
/// This is the breed itself and how the game makes one. <see cref="Airways"/> knows the room, <see cref="SailbackBody"/> flies and <see cref="SailbackGraphics"/> is what is seen.
/// </summary>
internal static class Sailback
{
    /// <summary>The name is saved, so don't change it.</summary>
    public static CreatureTemplate.Type Type = null!;

    public static readonly Color Skin = new(0.93f, 0.84f, 0.64f);

    public static void Apply()
    {
        Type = new CreatureTemplate.Type("DownstreamSailback", true);
        On.StaticWorld.InitCustomTemplates += StaticWorld_InitCustomTemplates;
        On.StaticWorld.InitStaticWorld += StaticWorld_InitStaticWorld;
        On.AbstractCreature.Realize += AbstractCreature_Realize;
        On.CreatureSymbol.SpriteNameOfCreature += CreatureSymbol_SpriteNameOfCreature;
        On.CreatureSymbol.ColorOfCreature += CreatureSymbol_ColorOfCreature;
    }

    private static void StaticWorld_InitCustomTemplates(On.StaticWorld.orig_InitCustomTemplates orig)
    {
        orig();
        try
        {
            StaticWorld.creatureTemplates[Type.Index] = Breed();
        }
        catch (Exception e)
        {
            Plugin.Log.LogError(e);
        }
    }

    /// <summary>Like batflies, it has none of the game's own thinking or paths. It finds its own way, and never leaves its room.</summary>
    private static CreatureTemplate Breed() =>
        new(Type, null, new List<TileTypeResistance>(), new List<TileConnectionResistance>(), new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Ignores, 0f))
        {
            name = "Sailback",
            AI = false,
            requireAImap = false,
            canFly = true,
            grasps = 0,
            baseDamageResistance = 1.2f,
            baseStunResistance = 1f,
            instantDeathDamageLimit = 2f,
            visualRadius = 600f,
            bodySize = 1.4f,
            dangerousToPlayer = 0f,
            meatPoints = 3,
            BlizzardAdapted = true,
            shortcutSegments = 2,
            shortcutColor = Skin,
            waterRelationship = CreatureTemplate.WaterRelationship.AirOnly,
        };

    // Mostly skin, and rarely in reach. Nothing hunts it, and it hunts nothing.
    private static void StaticWorld_InitStaticWorld(On.StaticWorld.orig_InitStaticWorld orig)
    {
        orig();
        foreach (CreatureTemplate other in StaticWorld.creatureTemplates)
            if (other.relationships.Length > Type.Index) other.relationships[Type.Index] = new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Ignores, 0f);
    }

    // The game only makes the creatures it knows, so this one is made first. It then does the same with anything stuck to it.
    private static void AbstractCreature_Realize(On.AbstractCreature.orig_Realize orig, AbstractCreature self)
    {
        if (self.creatureTemplate.type != Type || self.realizedCreature != null || self.Room == null)
        {
            orig(self);
            return;
        }
        self.realizedCreature = new SailbackBody(self, self.world);
        foreach (AbstractPhysicalObject.AbstractObjectStick stick in self.stuckObjects)
        {
            if (stick.A.realizedObject == null) stick.A.Realize();
            if (stick.B.realizedObject == null) stick.B.Realize();
        }
    }

    private static string CreatureSymbol_SpriteNameOfCreature(On.CreatureSymbol.orig_SpriteNameOfCreature orig, IconSymbol.IconSymbolData iconData) =>
        iconData.critType == Type ? "Kill_Cicada" : orig(iconData);

    private static Color CreatureSymbol_ColorOfCreature(On.CreatureSymbol.orig_ColorOfCreature orig, IconSymbol.IconSymbolData iconData) =>
        iconData.critType == Type ? Skin : orig(iconData);
}

/// <summary>The numbers behind its flight. Kept apart from the game so they can be tested. Speeds are in pixels a step and times in steps, 40 to a second.</summary>
internal static class Soaring
{
    /// <summary>How fast it goes along, and past a ledge, where it can be jumped on.</summary>
    public const float Cruise = 4.4f, Skim = 2.8f, Scared = 7f;

    /// <summary>How fast an updraft lifts it, alone and with a slugcat on its back. A sail seed is quicker, so gear is still the better way up.</summary>
    public const float Rise = 4.4f, RiseLaden = 3f;

    /// <summary>How fast it can climb by flapping, away from any updraft. With someone on its back it can barely stay level.</summary>
    public const float Flap = 2f, FlapLaden = 0.3f;

    /// <summary>It goes this many tiles along for each one down.</summary>
    public const float Slope = 5f;

    /// <summary>How long it puts up with a rider, then how long it shudders, then how long it takes to roll over.</summary>
    public const int Patience = 340, Warning = 70, Roll = 36;

    /// <summary>How long until it lets anyone on again.</summary>
    public const int Grudge = 900;

    /// <summary>How long he has to lean one way before it turns.</summary>
    public const int Lean = 16;

    /// <summary>The furthest one ride can lift him, in tiles.</summary>
    public static float Furthest => (Patience + Warning) * RiseLaden / 20f;

    /// <summary>The height it has to reach to glide to a ledge, in tiles.</summary>
    public static float Needed(int across, int ledge) => ledge + Math.Abs(across) / Slope + 1f;
}
