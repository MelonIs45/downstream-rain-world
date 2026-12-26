using System;
using Downstream.Futures;
using UnityEngine;

namespace Downstream.Creatures;

/// <summary>
/// A lizard that lies under the snow with only its breath showing, and lunges at whatever walks close.
/// It keeps to the ground, and after one short chase it looks for somewhere new to lie. Only the Heir's cold rooms have it.
/// This is the breed itself. <see cref="RimecoatAmbush"/> is how it hunts.
/// </summary>
internal static class Rimecoat
{
    /// <summary>The name is saved, so don't change it.</summary>
    public static CreatureTemplate.Type Type = null!;

    private static readonly Color Eyes = new(0.66f, 0.79f, 0.9f);
    private static readonly Color Coat = new(0.8f, 0.84f, 0.88f);

    public static void Apply()
    {
        Type = new CreatureTemplate.Type("DownstreamRimecoat", true);
        On.StaticWorld.InitCustomTemplates += StaticWorld_InitCustomTemplates;
        On.StaticWorld.InitStaticWorld += StaticWorld_InitStaticWorld;
        On.AbstractCreature.setCustomFlags += AbstractCreature_setCustomFlags;
        On.LizardGraphics.ApplyPalette += LizardGraphics_ApplyPalette;
        On.LizardVoice.GetMyVoiceTrigger += LizardVoice_GetMyVoiceTrigger;
        On.CreatureSymbol.SpriteNameOfCreature += CreatureSymbol_SpriteNameOfCreature;
        On.CreatureSymbol.ColorOfCreature += CreatureSymbol_ColorOfCreature;
        RimecoatAmbush.Apply();
    }

    public static bool Is(Creature? creature) => creature is Lizard && creature.Template.type == Type;

    // The game lets its blizzard creatures stay out past the end of the cycle only in Saint's own world. This one lives where nothing but the cold comes then.
    private static void AbstractCreature_setCustomFlags(On.AbstractCreature.orig_setCustomFlags orig, AbstractCreature self)
    {
        orig(self);
        if (self.creatureTemplate.type == Type) self.ignoreCycle = true;
    }

    // The game leaves this empty for new creatures, after it has made its own.
    private static void StaticWorld_InitCustomTemplates(On.StaticWorld.orig_InitCustomTemplates orig)
    {
        orig();
        try
        {
            CreatureTemplate pink = StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.PinkLizard);
            StaticWorld.creatureTemplates[Type.Index] = Breed(pink);
        }
        catch (Exception e)
        {
            Plugin.Log.LogError(e);
        }
    }

    /// <summary>A pink lizard's build, because it stays on the ground, with a lunge that carries further.</summary>
    private static CreatureTemplate Breed(CreatureTemplate pink)
    {
        CreatureTemplate breed = LizardBreeds.BreedTemplate(CreatureTemplate.Type.PinkLizard, pink.ancestor, null, null, null);
        breed.type = Type;
        breed.name = "Rimecoat";
        // It walks where pink lizards walk, so it can use the paths already worked out for them.
        breed.doPreBakedPathing = false;
        breed.preBakedPathingAncestor = pink;
        breed.BlizzardAdapted = true;
        breed.BlizzardWanderer = true;
        breed.shortcutColor = Eyes;
        breed.visualRadius = 700f;

        var build = (LizardBreedParams)breed.breedParameters;
        build.template = Type;
        build.standardColor = Eyes;
        build.baseSpeed = 3.6f;
        build.toughness = 1.2f;
        build.danger = 0.5f;
        build.limbSize = 0.85f;
        build.walkBob = 2f;
        build.tailLengthFactor = 1f;
        build.headGraphics = new[] { 1, 1, 1, 1, 1 };
        build.loungeDistance = Ambush.Reach;
        build.loungeSpeed = 2.6f;
        build.preLoungeCrouch = Ambush.Warning;
        build.preLoungeCrouchMovement = -0.1f;
        build.postLoungeStun = 40;
        build.canExitLoungeWarmUp = false;
        build.tamingDifficulty = 3f;
        return breed;
    }

    // Everyone treats it as they would a pink lizard, and it treats them the same way.
    private static void StaticWorld_InitStaticWorld(On.StaticWorld.orig_InitStaticWorld orig)
    {
        orig();
        CreatureTemplate breed = StaticWorld.GetCreatureTemplate(Type);
        if (breed?.type != Type) return;
        int pink = CreatureTemplate.Type.PinkLizard.Index;
        breed.relationships = (CreatureTemplate.Relationship[])StaticWorld.creatureTemplates[pink].relationships.Clone();
        foreach (CreatureTemplate other in StaticWorld.creatureTemplates)
            if (other.relationships.Length > Math.Max(Type.Index, pink)) other.relationships[Type.Index] = other.relationships[pink];
    }

    // The game picks a voice by breed and leaves any it doesn't know silent, so this one passes for a pink lizard while it asks.
    private static SoundID LizardVoice_GetMyVoiceTrigger(On.LizardVoice.orig_GetMyVoiceTrigger orig, LizardVoice self)
    {
        if (!Is(self.lizard)) return orig(self);
        AbstractCreature lizard = self.lizard.abstractCreature;
        CreatureTemplate own = lizard.creatureTemplate;
        lizard.creatureTemplate = StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.PinkLizard);
        try
        {
            return orig(self);
        }
        finally
        {
            lizard.creatureTemplate = own;
        }
    }

    private static void LizardGraphics_ApplyPalette(On.LizardGraphics.orig_ApplyPalette orig, LizardGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        // Lizards are drawn in the room's black. This one is the colour of the snow, a little dimmer where the room is dark.
        if (Is(self.lizard)) palette.blackColor = Color.Lerp(Coat, palette.blackColor, palette.darkness * 0.5f);
        orig(self, sLeaser, rCam, palette);
    }

    private static string CreatureSymbol_SpriteNameOfCreature(On.CreatureSymbol.orig_SpriteNameOfCreature orig, IconSymbol.IconSymbolData iconData) =>
        iconData.critType == Type ? "Kill_White_Lizard" : orig(iconData);

    private static Color CreatureSymbol_ColorOfCreature(On.CreatureSymbol.orig_ColorOfCreature orig, IconSymbol.IconSymbolData iconData) =>
        iconData.critType == Type ? Eyes : orig(iconData);
}

/// <summary>The numbers behind the ambush. Kept apart from the game so they can be tested.</summary>
internal static class Ambush
{
    /// <summary>How close prey has to come, in pixels.</summary>
    public const float Reach = 110f;

    /// <summary>Creeping past, or standing still, it only notices what is nearly on top of it.</summary>
    public const float ReachWhenQuiet = 45f;

    /// <summary>How far above or below it prey can be. Jumping over it works.</summary>
    public const float Height = 55f;

    /// <summary>The snow shakes for this long before it lunges, in game steps.</summary>
    public const int Warning = 14;

    /// <summary>After a chase, how long until it will lie down again.</summary>
    public const int Rest = 400;

    /// <summary>How long it takes to dig itself in.</summary>
    public const int DigIn = 100;

    public static bool Strikes(float across, float up, float speed, bool sneaking) =>
        Math.Abs(up) < Height && Math.Abs(across) < (sneaking || speed < 0.6f ? ReachWhenQuiet : Reach);
}
