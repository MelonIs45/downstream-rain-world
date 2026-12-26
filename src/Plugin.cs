using System;
using System.Security.Permissions;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using Downstream.CampaignMenu;
using Downstream.Creatures;
using Downstream.Debugging;
using Downstream.Eras;
using Downstream.Forebear;
using Downstream.Futures;
using Downstream.Gate;
using Downstream.Gear;
using Downstream.Heir;
using Downstream.History;
using Downstream.Looks;
using Downstream.Screens;
using Downstream.Sluice;
using Downstream.Story;
using Downstream.Towers;

// Lets the mod use the game's private members, which the PUBLIC reference exposes at build time.
#pragma warning disable CS0618
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618

namespace Downstream;

[BepInPlugin(Id, "Downstream", Version)]
[BepInDependency("slime-cubed.slugbase")]
[BepInDependency(DevConsoleId, BepInDependency.DependencyFlags.SoftDependency)]
public sealed class Plugin : BaseUnityPlugin
{
    // Keep these in step with mod/modinfo.json.
    public const string Id = "melons.downstream";
    public const string Version = "0.12.0";

    private const string DevConsoleId = "slime-cubed.devconsole";

    internal static ManualLogSource Log { get; private set; } = null!;

    private bool initialized;

    private void OnEnable()
    {
        Log = Logger;
        On.RainWorld.OnModsInit += RainWorld_OnModsInit;
    }

    private void RainWorld_OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
    {
        orig(self);

        // The game calls this again whenever the mod list changes.
        if (initialized) return;
        initialized = true;

        try
        {
            Era.Apply();
            SpearRecorder.Apply();
            RustedPole.Apply();
            HeirUnlock.Apply();
            HeirSpeed.Apply();
            HeirFur.Apply();
            DarkTail.Apply();
            ForebearScarf.Apply();
            MenuMarks.Apply();
            AscendedHeir.Apply();
            GearHooks.Apply();
            StashKeeper.Apply();
            ScavengerStanding.Apply();
            Beacon.Apply();
            StoryScenes.Apply();
            GateTypes.Apply();
            HeirGates.Apply();
            SluiceWater.Apply();
            GreatSluice.Apply();
            WaterCreatures.Apply();
            ColdWeather.Apply();
            FailedGates.Apply();
            Settlement.Apply();
            Rimecoat.Apply();
            Linewalker.Apply();
            Sailback.Apply();
            MirosTunnels.Apply();
            Newcomers.Apply();
            // After Newcomers, so that it runs before them and never mistakes one for a lizard the Forebear killed.
            LizardDens.Apply();
            ScreenSwitch.Apply();
            HighTimer.Apply();
            StillWater.Apply();
            ArrivalSongs.Apply();
            CreditsTitle.Apply();
            TestWall.Apply();
            if (Chainloader.PluginInfos.ContainsKey(DevConsoleId)) DebugCommands.Register();
            Log.LogInfo($"Downstream {Version} ready");
        }
        catch (Exception e)
        {
            Log.LogError(e);
        }
    }
}
