// Visits every Downstream room in the running game, and saves a picture of each screen and what is in it.
// Adapted from MapExporter by Henpemaz and Dual (github.com/rain-world-map/generation, CC0) for game version 1.11.8.
// What differs: it only looks at Downstream's regions, once per timeline; it waits for room pictures the way 1.11 loads them;
// it reads the game's own 1366x768 picture instead of the window; and it never saves anything to the player's files.
// It does nothing unless DOWNSTREAM_MAP says where to put the results and DOWNSTREAM_REGIONS which regions to visit. tools/map/build_map.py sets both.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using BepInEx;
using BepInEx.Logging;
using MonoMod.RuntimeDetour;
using UnityEngine;
using Random = UnityEngine.Random;

#pragma warning disable CS0618
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618

namespace MapExporter;

[BepInPlugin("downstream.map-exporter", "Downstream Map Exporter", "1.0.0")]
sealed class MapExporter : BaseUnityPlugin
{
    static string[] Regions;

    // Timeline, slugcat, starting room. The timeline is the folder name, because creatures and room settings go by it.
    static readonly (string timeline, string slugcat, string start)[] Eras =
    {
        ("DownstreamForebear", "DownstreamForebear", "DGUT_A01"),
        ("DownstreamHeirWest", "DownstreamHeir", "DWWL_T01"),
        ("DownstreamHeirEast", "DownstreamHeir", "DWWL_T01"),
    };

    static readonly HashSet<string> Insects = new() { "Flies", "FireFlies", "TinyDragonFly", "RockFlea", "RedSwarmer", "Ant", "Beetle", "WaterGlowworm", "Wasp", "Moth" };

    const int Width = 1366, Height = 768;

    public static new ManualLogSource Logger;
    static string output;

    public void OnEnable()
    {
        Logger = base.Logger;
        output = Environment.GetEnvironmentVariable("DOWNSTREAM_MAP");
        Regions = Environment.GetEnvironmentVariable("DOWNSTREAM_REGIONS")?.Split(',');
        if (string.IsNullOrEmpty(output) || Regions == null) return;

        Logger.LogInfo($"Exporting the map to {output}");
        Application.runInBackground = true;
        for (int i = 0; i < Options.screenResolutions.Length; i++) Options.screenResolutions[i] = new Vector2(Width, Height);
        On.RainWorld.Start += RainWorld_Start;
    }

    private void RainWorld_Start(On.RainWorld.orig_Start orig, RainWorld self)
    {
        // Nothing here may touch the player's saves or settings.
        On.PlayerProgression.SaveToDisk += (_, _, _, _, _) => true;
        On.PlayerProgression.CreateCopyOfSaves += (_, _) => { };
        On.PlayerProgression.CreateCopyOfSaves_bool += (_, _, _) => { };
        On.PlayerProgression.BackUpSave += (_, _, _) => { };
        On.PlayerProgression.DeleteSaveFile += (_, _) => { };
        On.PlayerProgression.RecreateSaveFile += (_, _) => { };
        On.Options.Save += (_, _) => { };

        On.Json.Serializer.SerializeValue += (o, s, value) => o(s, value is IJsonObject obj ? obj.ToJson() : value);
        On.RainWorld.LoadSetupValues += RainWorld_LoadSetupValues;
        On.RainWorld.Update += (o, s) => { Random.InitState(0); o(s); };
        On.RainWorldGame.ctor += RainWorldGame_ctor;
        On.RainWorldGame.Update += RainWorldGame_Update;
        On.RainWorldGame.RawUpdate += (o, s, dt) => { s.myTimeStacker += 2f; o(s, dt); };
        foreach (string zero in new[] { "TimeSpeedFac", "InitialBlackSeconds", "FadeInTime" })
            new Hook(typeof(RainWorldGame).GetProperty(zero).GetGetMethod(), new Func<Func<RainWorldGame, float>, RainWorldGame, float>((_, _) => 0f));
        On.OverWorld.WorldLoaded += (_, _, _) => { }; // the original assumes a gate
        On.Room.Loaded += Room_Loaded;
        On.Room.ScreenMovement += (_, _, _, _, _) => { };
        On.RoomCamera.DrawUpdate += RoomCamera_DrawUpdate;
        On.GateKarmaGlyph.DrawSprites += GateKarmaGlyph_DrawSprites;

        orig(self);
    }

    private RainWorldGame.SetupValues RainWorld_LoadSetupValues(On.RainWorld.orig_LoadSetupValues orig, bool distributionBuild)
    {
        var setup = orig(false);
        setup.loadAllAmbientSounds = false;
        setup.playMusic = false;
        setup.cycleTimeMax = setup.cycleTimeMin = 10000;
        setup.gravityFlickerCycleMin = setup.gravityFlickerCycleMax = 10000;
        setup.startScreen = false;
        setup.cycleStartUp = false;
        setup.player1 = false;
        setup.worldCreaturesSpawn = false;
        setup.singlePlayerChar = 0;
        return setup;
    }

    // Keeps the shortcut lights steady.
    private void RoomCamera_DrawUpdate(On.RoomCamera.orig_DrawUpdate orig, RoomCamera self, float timeStacker, float timeSpeed)
    {
        if (self.room?.shortcutsBlinking != null)
        {
            self.room.shortcutsBlinking = new float[self.room.shortcuts.Length, 4];
            for (int i = 0; i < self.room.shortcutsBlinking.GetLength(0); i++) self.room.shortcutsBlinking[i, 3] = -1;
        }
        orig(self, timeStacker, timeSpeed);
    }

    // Makes gate symbols easier to see.
    private void GateKarmaGlyph_DrawSprites(On.GateKarmaGlyph.orig_DrawSprites orig, GateKarmaGlyph self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        orig(self, sLeaser, rCam, timeStacker, camPos);
        sLeaser.sprites[1].shader = FShader.defaultShader;
        sLeaser.sprites[1].color = Color.white;
    }

    private void Room_Loaded(On.Room.orig_Loaded orig, Room self)
    {
        self.roomSettings.effects.RemoveAll(e => Insects.Contains(e.type.ToString()));
        foreach (var item in self.roomSettings.placedObjects)
            if (item.type == PlacedObject.Type.InsectGroup) item.active = false;
        orig(self);
    }

    private void RainWorldGame_ctor(On.RainWorldGame.orig_ctor orig, RainWorldGame self, ProcessManager manager)
    {
        // Safari mode starts a world without a player.
        manager.rainWorld.safariMode = true;
        manager.rainWorld.safariRainDisable = true;
        manager.rainWorld.safariSlugcat = SlugcatStats.Name.White;
        manager.rainWorld.safariRegion = "SU";

        orig(self, manager);

        if (self.cameras[0].followAbstractCreature is AbstractCreature overseer)
        {
            overseer.Room.RemoveEntity(overseer);
            overseer.realizedObject?.Destroy();
            self.cameras[0].followAbstractCreature = null;
        }
        if (self.roomRealizer != null) self.roomRealizer.followCreature = null;
        self.roomRealizer = null;
        self.GetStorySession.saveState.theGlow = false;
        self.rainWorld.setup.playerGlowing = false;

        captureTask = CaptureTask(self);
    }

    System.Collections.IEnumerator captureTask;

    private void RainWorldGame_Update(On.RainWorldGame.orig_Update orig, RainWorldGame self)
    {
        try { orig(self); }
        catch (Exception e) { Logger.LogError(e); }

        if (captureTask == null) return;
        try { if (captureTask.MoveNext()) return; }
        catch (Exception e)
        {
            Logger.LogError(e);
            File.WriteAllText(Path.Combine(output, "error.txt"), e.ToString());
        }
        captureTask = null;
        Application.Quit();
    }

    public static bool HiddenRoom(AbstractRoom room)
    {
        if (room == null) return true;
        if (room.offScreenDen) return false;
        return room.connections.All(r => r < 0 || room.world.GetAbstractRoom(r) is not AbstractRoom other || !other.connections.Contains(room.index));
    }

    private System.Collections.IEnumerator CaptureTask(RainWorldGame game)
    {
        while (game.cameras[0].room == null || !game.cameras[0].room.ReadyForPlayer) yield return null;
        for (int i = 0; i < 40; i++) yield return null;
        game.cameras[0].room.abstractRoom.Abstractize();

        var slugcats = new Dictionary<string, object>();
        foreach (var (timeline, slugcat, start) in Eras)
        {
            var name = new SlugcatStats.Name(slugcat);
            game.GetStorySession.saveStateNumber = name;
            game.GetStorySession.saveState.saveStateNumber = name;
            game.GetStorySession.saveState.currentTimelinePosition = new SlugcatStats.Timeline(timeline);

            slugcats[timeline.ToLower()] = new Dictionary<string, object>
            {
                ["startingRegion"] = start.Split('_')[0],
                ["startingRoom"] = start,
                ["regions"] = Regions.ToDictionary(r => r, r => (object)Region.GetRegionFullName(r, name)),
            };
            foreach (string region in Regions)
                foreach (var step in CaptureRegion(game, region)) yield return step;
        }
        // Written last, so it also says that everything finished.
        File.WriteAllText(Path.Combine(output, "slugcats.json"), Json.Serialize(slugcats));
        Logger.LogInfo("Map export done");
    }

    private System.Collections.IEnumerable CaptureRegion(RainWorldGame game, string region)
    {
        Random.InitState(0);
        SlugcatStats.Timeline timeline = game.TimelinePoint;
        game.overWorld.LoadWorld(region, game.StoryCharacter, timeline, false);
        string folder = Directory.CreateDirectory(Path.Combine(output, timeline.value.ToLower(), region.ToLower())).FullName;

        var info = new RegionInfo(game.world);
        List<AbstractRoom> rooms = game.world.abstractRooms.Where(r => !r.offScreenDen && !HiddenRoom(r)).ToList();
        Logger.LogInfo($"{timeline}/{region}: {rooms.Count} rooms");
        foreach (AbstractRoom room in rooms)
            foreach (var step in CaptureRoom(room, info, folder)) yield return step;
        File.WriteAllText(Path.Combine(folder, "metadata.json"), Json.Serialize(info));
    }

    private System.Collections.IEnumerable CaptureRoom(AbstractRoom room, RegionInfo info, string folder)
    {
        World world = room.world;
        RoomCamera camera = world.game.cameras[0];
        world.loadingRooms.Clear();
        Random.InitState(0);
        world.ActivateRoom(room);
        if (world.loadingRooms.Count > 0 && world.loadingRooms[0].room == room.realizedRoom)
        {
            RoomPreparer loading = world.loadingRooms[0];
            while (!loading.done) loading.Update();
        }
        while (!(room.realizedRoom.loadingProgress >= 3 && room.realizedRoom.waitToEnterAfterFullyLoaded < 1)) room.realizedRoom.Update();

        yield return null;
        Random.InitState(0);
        camera.MoveCamera(room.realizedRoom, 0);
        camera.virtualMicrophone.AllQuiet();
        while (camera.loadingRoom != null || camera.applyPosChangeWhenTextureIsLoaded) yield return null;

        info.UpdateRoom(room.realizedRoom);
        for (int i = 0; i < room.realizedRoom.cameraPositions.Length; i++)
        {
            Random.InitState(room.name.GetHashCode());
            camera.MoveCamera(i);
            camera.virtualMicrophone.AllQuiet();
            while (camera.applyPosChangeWhenTextureIsLoaded) yield return null;
            // The picture is read a few frames later, once it has been drawn.
            for (int wait = 0; wait < 4; wait++) yield return null;
            if (camera.room != room.realizedRoom || camera.currentCameraPosition != i) throw new Exception($"The camera is not at {room.name} screen {i}");
            SaveScreen(Path.Combine(folder, $"{room.name.ToLower()}_{i}.png"));
            info.LogPalette(camera.currentPalette);
        }
        Random.InitState(0);
        room.Abstractize();
        yield return null;
    }

    private static Texture2D picture;

    private static void SaveScreen(string path)
    {
        RenderTexture screen = Futile.screen.renderTexture;
        if (screen.width != Width || screen.height != Height) throw new Exception($"The game draws at {screen.width}x{screen.height}, not {Width}x{Height}");
        if (picture == null) picture = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        RenderTexture before = RenderTexture.active;
        RenderTexture.active = screen;
        picture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
        RenderTexture.active = before;
        File.WriteAllBytes(path, picture.EncodeToPNG());
    }
}
