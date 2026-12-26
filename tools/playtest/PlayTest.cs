// Plays short scripted scenes in the real game and writes down what happens. Never saves anything.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using BepInEx;
using BepInEx.Bootstrap;
using RWCustom;
using UnityEngine;
#pragma warning disable CS0618
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618

[BepInPlugin("downstream.playtest", "Downstream Playtest", "1.0.0")]
sealed class PlayTest : BaseUnityPlugin
{
    const BindingFlags All = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static string scene, output, startRoom;
    static string[] rooms;
    static SlugcatStats.Name who;
    static Player.InputPackage keys;
    static IEnumerator script;
    static int shots;
    Assembly mod;

    void OnEnable()
    {
        scene = Environment.GetEnvironmentVariable("PLAYTEST");
        output = Environment.GetEnvironmentVariable("PLAYTEST_OUT");
        if (string.IsNullOrEmpty(scene)) return;
        rooms = (Environment.GetEnvironmentVariable("PLAYTEST_ROOM") ?? (scene == "forebear" ? "DWWL_D01" : "DMID_B01")).Split('+');
        startRoom = rooms[0];
        Application.runInBackground = true;
        On.RainWorld.Start += RainWorld_Start;
    }

    void Say(string s) { Logger.LogInfo(s); File.AppendAllText(Path.Combine(output, scene + ".txt"), s + "\n"); }

    void RainWorld_Start(On.RainWorld.orig_Start orig, RainWorld self)
    {
        On.PlayerProgression.SaveToDisk += (_, _, _, _, _) => true;
        // The one way of saving that goes round SaveToDisk: a death or a quit.
        On.PlayerProgression.SaveDeathPersistentDataOfCurrentState += (_, _, _, _) => { };
        On.PlayerProgression.CreateCopyOfSaves += (_, _) => { };
        On.PlayerProgression.CreateCopyOfSaves_bool += (_, _, _) => { };
        On.PlayerProgression.BackUpSave += (_, _, _) => { };
        On.PlayerProgression.DeleteSaveFile += (_, _) => { };
        On.PlayerProgression.RecreateSaveFile += (_, _) => { };
        On.Options.Save += (_, _) => { };
        // The game turns the mod off when its id changes. It counts as on here, whatever the player has chosen, and nothing of that is saved.
        On.ModManager.RefreshModsLists += (o, r) => { r.options.enabledMods.Remove("ryan.downstream"); if (!r.options.enabledMods.Contains("melons.downstream")) r.options.enabledMods.Add("melons.downstream"); o(r); };
        // After an install the game stops at a box that asks to reapply the mods, and nobody is here to press it.
        On.Menu.InitializationScreen.Update += (o, s) => { foreach (ModManager.Mod m in ModManager.InstalledMods) m.checksumChanged = false; o(s); };
        On.RainWorld.LoadSetupValues += (o, d) =>
        {
            var setup = o(false);
            setup.playMusic = scene.EndsWith("hear"); setup.startScreen = false; setup.cycleStartUp = false;
            setup.cycleTimeMax = setup.cycleTimeMin = 1000;
            return setup;
        };
        On.PlayerProgression.GetOrInitiateSaveState += (o, p, name, game, setup, asQuit) =>
        {
            // Always a new campaign, never the player's own.
            if (p.currentSaveState != null && p.currentSaveState.saveStateNumber == who) return p.currentSaveState;
            p.currentSaveState = new SaveState(who, p);
            p.currentSaveState.LoadGame("", game);
            if (scene == "swim") { object h = T("History.HistoryStore").GetMethod("Recording", All).Invoke(null, new object[] { p.currentSaveState }); h.GetType().GetField("SluiceOpen", All).SetValue(h, true); }
            return p.currentSaveState;
        };
        // Rooms and their settings come from the project, not from the installed copy.
        string project = Environment.GetEnvironmentVariable("PLAYTEST_MOD");
        On.AssetManager.ResolveFilePath_string_bool_bool += (o, path, merged, console) =>
        {
            string mine = Path.Combine(project, path.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar));
            return new[] { "world", "decals", "palettes", "scenes", "illustrations" }.Any(f => path.StartsWith(f, StringComparison.OrdinalIgnoreCase)) && File.Exists(mine) ? mine : o(path, merged, console);
        };
        // The slugcats too. SlugBase reads every file in these folders.
        On.AssetManager.ListDirectory_string_bool_bool_bool += (o, path, directories, all, modded) => o(path, directories, all, modded).Select(found =>
        {
            found = found.Replace('/', '\\'); int at = found.IndexOf(@"\mods\downstream\slugbase\", StringComparison.OrdinalIgnoreCase);
            string mine = at < 0 ? "" : Path.Combine(project, found.Substring(at + @"\mods\downstream\".Length));
            return File.Exists(mine) ? mine : found;
        }).Concat(New(path)).ToArray();
        // And the ones that have never been installed.
        IEnumerable<string> New(string path)
        {
            string mine = Path.Combine(project, path), installed = Path.Combine(Application.streamingAssetsPath, "mods", "downstream", path);
            if (!path.StartsWith("slugbase", StringComparison.OrdinalIgnoreCase) || !Directory.Exists(mine)) return new string[0];
            return Directory.GetFiles(mine).Where(f => !File.Exists(Path.Combine(installed, Path.GetFileName(f))));
        }
        // Without this, the rooms of a region that has never been installed load one at a time, with no map or clouds.
        On.AssetManager.ResolveDirectory += (o, path) =>
        {
            string mine = Path.Combine(project, path.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar));
            return path.StartsWith("world", StringComparison.OrdinalIgnoreCase) && Directory.Exists(mine) ? mine : o(path);
        };
        On.SaveState.GetSaveStateDenToUse += (o, s) => startRoom;
        if (scene == "bake") On.Room.LoadFromDataString += Bake_LoadFromDataString;
        if (scene.EndsWith("paths") || scene.EndsWith("swim")) WatchRoutes();
        On.RainWorldGame.ctor += Game_ctor;
        On.RainWorldGame.Update += Game_Update;
        On.RainWorldGame.RawUpdate += (o, s, dt) => { s.myTimeStacker += 2f; o(s, dt); };
        if (scene.EndsWith("hear")) On.RainWorld.Update += (o, s) => { AudioListener.volume = 0f; o(s); };
        On.RWInput.PlayerInput_int += (o, n) => keys;
        if (scene.EndsWith("menu")) WatchMenu();
        if (scene.StartsWith("lamp")) WatchAfterLamp();
        if (scene.Contains("ending")) WatchCredits();
        if (scene.Contains("opening")) StartWithOpening();
        orig(self);
    }

    void Game_ctor(On.RainWorldGame.orig_ctor orig, RainWorldGame self, ProcessManager manager)
    {
        mod = Chainloader.PluginInfos["melons.downstream"].Instance.GetType().Assembly;
        who = new SlugcatStats.Name(scene.StartsWith("heir") ? "DownstreamHeir" : "DownstreamForebear");
        manager.rainWorld.progression.miscProgressionData.currentlySelectedSinglePlayerSlugcat = who;
        if (scene.StartsWith("heir")) Plant(manager.rainWorld);
        orig(self, manager);
        Say($"hypothermia {ModManager.HypothermiaModule}, msc {ModManager.MSC}, watcher {ModManager.Watcher}, mmf {ModManager.MMF}, version {Chainloader.PluginInfos["melons.downstream"].Metadata.Version}, playing {self.StoryCharacter}, timeline {self.TimelinePoint}");
        script = scene == "bake" ? Bake(self) : scene.Contains("ending") ? LastRoom(self) : scene.Contains("opening") ? AfterOpening(self) : scene.EndsWith("paths") ? Paths(self) : scene.EndsWith("swim") ? Swim(self) : scene == "forebear" ? Forebear(self) : scene == "drift" ? DriftOff(self) : scene.StartsWith("lamp") ? LightLamp(self) : scene.EndsWith("portrait") ? Pose(self) : scene.EndsWith("arrivehear") ? Arrive(self) : scene.EndsWith("hear") ? Hear(self) : scene.EndsWith("view") ? View(self) : scene.EndsWith("eel") ? Eel(self) : scene.EndsWith("timer") ? Timer(self) : scene.EndsWith("sailhit") ? SailHit(self) : scene.EndsWith("sail") ? Sail(self) : scene.EndsWith("walkerhit") ? WalkerHit(self) : scene.EndsWith("walker") ? Walker(self) : scene.EndsWith("screens") ? Screens(self) : scene.EndsWith("leap") ? Leap(self) : scene.EndsWith("gaps") ? Gaps(self) : scene.StartsWith("heir") ? Heir(self) : Look(self);
    }

    // The campaign menu, with each of our slugcats in front for a while.
    void WatchMenu()
    {
        On.ProcessManager.RequestMainProcessSwitch_ProcessID += (o, s, id) => o(s, id == ProcessManager.ProcessID.Game ? ProcessManager.ProcessID.SlugcatSelect : id);
        if (scene.StartsWith("flat")) On.Menu.SlugcatSelectMenu.ctor += (o, s, manager) => { manager.rainWorld.flatIllustrations = true; o(s, manager); };
        // Never the player's own saves.
        On.Menu.SlugcatSelectMenu.MineForSaveData += (o, manager, name) => !scene.Contains("heirmenu") ? null : new Menu.SlugcatSelectMenu.SaveGameData { karmaCap = 4, karma = 2, food = 3, cycle = 12, hasGlow = true, hasMark = true, ascended = scene.Contains("ascended"), shelterName = name.value == "DownstreamHeir" ? "DSPR_S01" : "DGUT_S01" };
        On.Menu.SlugcatSelectMenu.Update += (o, s) => { o(s); script ??= Browse(s); try { if (!script.MoveNext()) { Say("DONE"); Application.Quit(); script = Enumerable.Repeat<object>(null, 100000).GetEnumerator(); } } catch (Exception e) { Say("TEST ERROR " + e); Application.Quit(); } };
    }

    IEnumerator Browse(Menu.SlugcatSelectMenu menu)
    {
        foreach (string name in scene.Contains("ascended") ? new[] { "DownstreamHeir", "Yellow" } : new[] { "DownstreamForebear", "DownstreamHeir" })
        {
            menu.slugcatPageIndex = menu.slugcatPages.FindIndex(p => p.slugcatNumber.value == name);
            var page = menu.slugcatPages[menu.slugcatPageIndex];
            Say($"{name}: page {menu.slugcatPageIndex}, {page.GetType().Name}, scene {page.slugcatImage.sceneID}, {page.slugcatImage.depthIllustrations.Count} layers, {page.slugcatImage.flatIllustrations.Count} flat, glow {page.glowSpriteA != null}, mark {page.markSquare != null}");
            for (int shot = 0; shot < 3; shot++) { for (int i = 0; i < 100; i++) yield return null; Say($"SHOT {shots + 1} {name} camera {page.slugcatImage.CamPos(1f)}"); Shot(name); }
        }
    }

    Type T(string name) => mod.GetType("Downstream." + name, true);

    // A finished Forebear who went west or east and used resin in two places.
    void Plant(RainWorld rainWorld)
    {
        object history = Activator.CreateInstance(T("History.ForebearHistory"), true);
        T("History.ForebearHistory").GetField("Tower", All).SetValue(history, Enum.ToObject(T("History.Tower"), scene.StartsWith("heireast") ? 1 : 0));
        T("History.ForebearHistory").GetField("SluiceOpen", All).SetValue(history, scene.EndsWith("swim"));
        T("History.ForebearHistory").GetMethod("AddResin", All).Invoke(history, new object[] { "DMID_B01", 4, 19, -1 });
        if (scene.Contains("ruin"))
        {
            // Someone the scavengers hated, so the Middens are empty and painted.
            object standing = Activator.CreateInstance(T("History.Standing"), true);
            T("History.Standing").GetField("Region", All).SetValue(standing, "DMID"); T("History.Standing").GetField("Like", All).SetValue(standing, -1f);
            ((System.Collections.IList)T("History.ForebearHistory").GetField("Scavengers", All).GetValue(history)).Add(standing);
        }
        var data = SlugBase.SaveData.SaveDataExtension.GetSlugBaseData(rainWorld.progression.miscProgressionData);
        typeof(SlugBase.SaveData.SlugBaseSaveData).GetMethod("Set").MakeGenericMethod(history.GetType()).Invoke(data, new[] { (string)T("History.HistoryStore").GetField("LockedKey", All).GetRawConstantValue(), history });
    }

    // One room at one water level. tools/bake_rooms.py lists them.
    sealed class Job { public string Room, Out; public int Level; public bool Shelter, Gate, Open; public RoomPreparer Preparer; }
    static Job baking;

    // Works out the routes through each room the way the game does, but all the way: without its "bake" setting it only does the ends of the pipes.
    IEnumerator Bake(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        World world = game.world;
        var waiting = new Queue<Job>(File.ReadAllLines(Path.Combine(output, "jobs.txt")).Select(l => l.Split('|')).Select(p => new Job { Room = p[0], Level = int.Parse(p[1]), Shelter = p[2] == "1", Gate = p[3] == "1", Open = p[4] == "1", Out = p[5] }));
        var running = new List<Job>();
        Say($"{waiting.Count} to do, {StaticWorld.preBakedPathingCreatures.Length} kinds of creature: {string.Join(", ", StaticWorld.preBakedPathingCreatures.Select(c => c.type.value).ToArray())}");
        while (waiting.Count + running.Count > 0)
        {
            while (running.Count < 8 && waiting.Count > 0)
            {
                Job job = baking = waiting.Dequeue();
                var room = new Room(null, world, new AbstractRoom(job.Room.ToUpperInvariant(), new int[0], 0, -1, job.Shelter ? 0 : -1, job.Gate ? 0 : -1));
                job.Preparer = new RoomPreparer(room, false, false, false);
                if (job.Preparer.failed) throw new Exception("can't find " + job.Room);
                running.Add(job);
            }
            foreach (Job job in running.ToArray())
            {
                job.Preparer.Update();
                if (!job.Preparer.done) continue;
                string[] lines = File.ReadAllLines(WorldLoader.FindRoomFile(job.Room, false, ".txt"));
                lines[1] = AtLevel(lines[1], job.Level);
                lines[9] = RoomPreprocessor.ConnMapToString(world.preProcessingGeneration, job.Preparer.ReturnRoomConnectivity());
                lines[10] = RoomPreprocessor.CompressAIMapsToString(job.Preparer.room.aimap);
                Directory.CreateDirectory(Path.GetDirectoryName(job.Out));
                File.WriteAllText(job.Out, string.Join("\r\n", lines) + "\r\n");
                running.Remove(job);
                Say($"baked {job.Room} at {job.Level}");
            }
            yield return null;
        }
    }

    string AtLevel(string line, int level) => (string)T("Sluice.WaterLevels").GetMethod("Rewrite", All).Invoke(null, new object[] { line, level });

    void Bake_LoadFromDataString(On.Room.orig_LoadFromDataString orig, Room self, string[] lines)
    {
        if (self.game == null && baking != null) lines[1] = AtLevel(lines[1], baking.Level);
        orig(self, lines);
        if (self.game != null || baking == null) return;
        // The mod shuts these two gates while a room loads, so their tiles have to be shut here too.
        foreach (PlacedObject placed in self.roomSettings.placedObjects)
        {
            if (placed.type.value != "DownstreamDeepGate" && (placed.type.value != "DownstreamSluiceGate" || baking.Open)) continue;
            IntRect gate = ((PlacedObject.GridRectObjectData)placed.data).Rect;
            for (int x = gate.left; x <= gate.right; x++) for (int y = gate.bottom; y <= gate.top; y++) self.GetTile(x, y).Terrain = Room.Tile.TerrainType.Solid;
        }
    }

    static readonly Dictionary<Room, string[]> loadedLines = new();
    static readonly Dictionary<Room, string> misfits = new();

    // Compares what each room's file holds with what the loaded room has space for. The game doesn't notice when they differ, unless it runs out of numbers.
    void WatchRoutes()
    {
        On.Room.LoadFromDataString += (o, room, lines) => { o(room, lines); lock (loadedLines) loadedLines[room] = lines; };
        On.RoomPreprocessor.DecompressStringToAImaps += (o, text, map) =>
        {
            string wrong = "";
            CreatureSpecificAImap[] made;
            try { made = o(text, map); }
            catch (Exception e) { made = o(null, map); wrong = "FAILED " + e.GetType().Name; }
            if (text == null) wrong = "NO ROUTES";
            else if (wrong == "")
            {
                string[] parts = System.Text.RegularExpressions.Regex.Split(text, "<<DIV - A>>");
                int open = 0;
                for (int x = 0; x < map.width; x++) for (int y = 0; y < map.height; y++) if (!map.room.GetTile(x, y).Solid) open++;
                if (RoomPreprocessor.StringToIntArray(parts[0]).Length != open) wrong += $" sight {RoomPreprocessor.StringToIntArray(parts[0]).Length}/{open}";
                for (int i = 0; i < made.Length; i++)
                {
                    string[] pair = System.Text.RegularExpressions.Regex.Split(parts[i + 1], "<<DIV - B>>");
                    int steps = RoomPreprocessor.StringToIntArray(pair[0]).Length, tiles = RoomPreprocessor.StringToFloatArray(pair[1]).Length;
                    if (steps != made[i].ReturnCompressedIntGrid().Length || tiles != made[i].ReturnCompressedFloatGrid().Length) wrong += $" {StaticWorld.preBakedPathingCreatures[i].type.value} {steps}/{made[i].ReturnCompressedIntGrid().Length}";
                }
            }
            lock (misfits) misfits[map.room] = wrong;
            return made;
        };
    }

    object History(RainWorldGame game) => T("History.HistoryStore").GetMethod(scene.StartsWith("heir") ? "Inherited" : "Recording", All).Invoke(null, new object[] { game.GetStorySession.saveState });
    void SetSluice(RainWorldGame game, bool open) { object h = History(game); h.GetType().GetField("SluiceOpen", All).SetValue(h, open); if ((bool)T("Sluice.SluiceWater").GetMethod("IsOpen", All).Invoke(null, new object[] { game }) != open) throw new Exception("the sluice didn't change"); }

    static int Links(AbstractRoomNode[] nodes)
    {
        int n = 0;
        for (int i = 0; i < nodes.Length; i++) for (int c = 0; c < nodes[i].connectivity.GetLength(0); c++) for (int k = 0; k < nodes.Length; k++) if (k != i && nodes[i].connectivity[c, k, 1] > 0) n++;
        return n;
    }

    // Loads every room in every region, in each era this slugcat can see, with the sluice shut and then open.
    IEnumerator Paths(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        int loaded = 0, bad = 0; long links = 0;
        foreach (string timeline in scene.StartsWith("heir") ? new[] { "DownstreamHeirWest", "DownstreamHeirEast" } : new[] { "DownstreamForebear" })
            foreach (bool open in new[] { false, true })
                foreach (string name in new[] { "DGUT", "DMID", "DROT", "DSLU", "DWWL", "DEWL", "DSPR", "DCAN" })
                {
                    SetSluice(game, open);
                    Region region = game.overWorld.regions.FirstOrDefault(r => r.name == name) ?? throw new Exception($"no {name}, only {string.Join(" ", game.overWorld.regions.Select(r => r.name).ToArray())}");
                    var loader = new WorldLoader(game, game.StoryCharacter, new SlugcatStats.Timeline(timeline), false, name, region, game.setupValues);
                    loader.NextActivity();
                    while (!loader.Finished) { loader.Update(); yield return null; }
                    World world = loader.ReturnWorld();
                    foreach (AbstractRoom room in world.abstractRooms.Where(r => !r.offScreenDen).ToArray())
                    {
                        // Only the rooms are being tested here.
                        room.creatures.Clear(); room.entitiesInDens.Clear();
                        string wrong = "", level = "";
                        RoomPreparer preparer = null;
                        try { room.RealizeRoom(world, game); preparer = world.loadingRooms.Last(); } catch (Exception e) { wrong = "ERROR " + e; }
                        for (float end = Time.realtimeSinceStartup + 20f; preparer != null && !preparer.done;)
                        {
                            try { preparer.Update(); } catch (Exception e) { wrong = "ERROR " + e; break; }
                            if (Time.realtimeSinceStartup > end) { wrong = "NEVER FINISHED LOADING"; break; }
                            yield return null;
                        }
                        if (preparer != null)
                        {
                            world.loadingRooms.Clear();
                            string misfit; lock (misfits) misfits.TryGetValue(preparer.room, out misfit);
                            wrong += misfit ?? " never read";
                            string[] lines; lock (loadedLines) lines = loadedLines[preparer.room];
                            level = lines[1].Split('|')[1];
                            if (RoomPreprocessor.ConnMapToString(20, room.nodes) != lines[9]) wrong += " links between exits are for another level";
                        }
                        int usable = Links(room.nodes); loaded++; links += usable;
                        // The sky and the sides of an open room count as ways in too, but nothing that uses a pipe goes on through them.
                        if (usable == 0 && room.nodes.Count(n => n.type == AbstractRoomNode.Type.Exit || n.type == AbstractRoomNode.Type.Den) > 1) wrong += " NO LINKS";
                        if (wrong != "") { bad++; Say($"{timeline} {(open ? "open" : "shut")} {room.name} at {level}: {wrong}"); }
                        else if (preparer.room.roomSettings.placedObjects.Any(o => o.type.value == "DownstreamSluiceWater")) Say($"{timeline} {(open ? "open" : "shut")} {room.name} at {level}: fits, {usable} links");
                        room.realizedRoom = null;
                    }
                    lock (misfits) { misfits.Clear(); loadedLines.Clear(); }
                }
        Say($"{loaded} rooms loaded, {bad} wrong, {links / Math.Max(1, loaded)} links each on average");
    }

    // Starts in a room with the sluice open and lets a leech and a lizard loose there.
    IEnumerator Swim(RainWorldGame game)
    {
        for (int i = 0; i < 1200 && !(game.Players.Count > 0 && game.Players[0].realizedCreature is Player q && q.room != null && q.room.ReadyForPlayer); i++) yield return null;
        if (!(game.Players[0].realizedCreature is Player { room: { } } p)) { Say($"{startRoom} NEVER LOADED"); yield break; }
        Room room = p.room; string[] lines;
        // The player can come in before the creatures' routes are read.
        for (int i = 0; i < 1200 && !room.readyForAI; i++) yield return null;
        if (!room.readyForAI) { Say($"{startRoom} was NEVER READY FOR CREATURES"); yield break; }
        lock (loadedLines) lines = loadedLines[room];
        Say($"{room.abstractRoom.name} at {lines[1]}, water {room.water}, misfit '{misfits[room]}', links {Links(room.abstractRoom.nodes)}");
        foreach (string kind in new[] { "Leech", "GreenLizard" })
        {
            CreatureTemplate breed = StaticWorld.GetCreatureTemplate(new CreatureTemplate.Type(kind));
            var tiles = new List<IntVector2>();
            for (int x = 1; x < room.TileWidth - 1; x++) for (int y = 1; y < room.TileHeight - 1; y++)
                if (room.aimap.TileAccessibleToCreature(x, y, breed) && room.aimap.AnyExitReachableFromTile(new IntVector2(x, y), breed)) tiles.Add(new IntVector2(x, y));
            if (tiles.Count == 0) { Say($"{kind}: nowhere it can leave from"); continue; }
            IntVector2 at = tiles[tiles.Count / 2];
            var made = new AbstractCreature(room.world, breed, null, new WorldCoordinate(room.abstractRoom.index, at.x, at.y, -1), game.GetNewID());
            room.abstractRoom.AddEntity(made); made.RealizeInRoom();
            var seen = new HashSet<IntVector2>();
            for (int i = 0; i < 800 && made.realizedCreature?.room == room; i++) { seen.Add(made.pos.Tile); if (i == 200) Shot(kind); yield return null; }
            Say($"{kind}: {tiles.Count} tiles it can leave from, started at {at}, was in {seen.Count} tiles, now {made.pos}, in the room {made.realizedCreature?.room == room}");
        }
    }

    void Game_Update(On.RainWorldGame.orig_Update orig, RainWorldGame self)
    {
        try { orig(self); } catch (Exception e) { Say("GAME ERROR " + e); }
        if (script == null) return;
        // Someone pressed something, or clicked away. Nothing moves while it is paused, so the scene waits too.
        if (self.pauseMenu != null) { self.ContinuePaused(); return; }
        try { if (script.MoveNext()) return; Say("DONE"); }
        catch (Exception e) { Say("TEST ERROR " + e); }
        script = null;
        Application.Quit();
    }

    void Shot(string name)
    {
        RenderTexture screen = Futile.screen.renderTexture, before = RenderTexture.active;
        var picture = new Texture2D(screen.width, screen.height, TextureFormat.RGB24, false);
        RenderTexture.active = screen;
        picture.ReadPixels(new Rect(0, 0, screen.width, screen.height), 0, 0);
        RenderTexture.active = before;
        File.WriteAllBytes(Path.Combine(output, $"{scene}_{startRoom.ToLower()}_{++shots:00}_{name}.png"), picture.EncodeToPNG());
        // The game's own window, with the effects that only go on at the very end.
        if (scene.EndsWith("ending")) Type.GetType("UnityEngine.ScreenCapture, UnityEngine.ScreenCaptureModule").GetMethod("CaptureScreenshot", new[] { typeof(string) }).Invoke(null, new object[] { Path.Combine(output, $"window_{shots:00}_{name}.png") });
    }

    static void Put(Player p, int x, int y)
    {
        Vector2 at = p.room.MiddleOfTile(x, y);
        p.bodyChunks[0].HardSetPosition(at + new Vector2(0f, 8f)); p.bodyChunks[1].HardSetPosition(at + new Vector2(0f, -8f));
        foreach (var c in p.bodyChunks) c.vel = Vector2.zero;
        p.graphicsModule?.Reset();
    }

    static Player.InputPackage Keys(int x = 0, int y = 0, bool jmp = false, bool thrw = false, bool pckp = false) =>
        new Player.InputPackage(false, Options.ControlSetup.Preset.KeyboardSinglePlayer, x, y, jmp, thrw, pckp, false, false);

    int Left(Player p) => (int)T("Gear.ResinGrip").GetMethod("Left", All).Invoke(null, new object[] { p });

    PhysicalObject Give(Player p, string type)
    {
        var made = new AbstractPhysicalObject(p.room.world, new AbstractPhysicalObject.AbstractObjectType(type), null, p.abstractCreature.pos, p.room.game.GetNewID());
        p.room.abstractRoom.AddEntity(made);
        made.RealizeInRoom();
        made.realizedObject.firstChunk.HardSetPosition(p.mainBodyChunk.pos);
        p.SlugcatGrab(made.realizedObject, 0);
        return made.realizedObject;
    }

    IEnumerable<int> Ready(RainWorldGame game)
    {
        keys = Keys();
        while (game.Players.Count == 0 || !(game.Players[0].realizedCreature is Player p && p.room != null && p.room.ReadyForPlayer) || game.cameras[0].room != game.Players[0].realizedCreature.room) yield return 0;
        // Players start at 15, 25, which is open sky in some rooms. Pictures don't need them to land.
        var first = (Player)game.Players[0].realizedCreature; Vector2 start = first.mainBodyChunk.pos;
        for (int i = 0; i < 60; i++)
        {
            if (scene.EndsWith("view") || scene.EndsWith("screens") || scene.EndsWith("gaps") || scene.Contains("walker") || scene.Contains("sail") || scene.EndsWith("timer") || scene == "drift") foreach (BodyChunk chunk in first.bodyChunks) { chunk.pos = chunk.lastPos = start; chunk.vel = default; }
            yield return 0;
        }
    }

    // A bare wall on the right of a flat, open floor, as near to 6 tiles high as there is. Looked for each time, because rooms change shape.
    static IntVector2 Wall(Room room, out int tall)
    {
        IntVector2 best = default; tall = 0;
        bool Clear(int x, int y) { Room.Tile t = room.GetTile(x, y); return t.Terrain == Room.Tile.TerrainType.Air && !t.AnyBeam; }
        for (int x = 8; x < room.TileWidth - 4; x++) for (int y = 3; y < room.TileHeight - 14; y++)
        {
            bool open = true;
            // There can be a small slope at the foot of it.
            for (int i = 0; i < 5 && open; i++) { open = room.GetTile(x - i, y - 1).Solid; for (int j = 0; j < 9 && open; j++) open = Clear(x - i, y + j) || (i < 2 && j < 2 && room.GetTile(x - i, y + j).Terrain == Room.Tile.TerrainType.Slope); }
            if (!open) continue;
            int high = 0; while (high < 40 && room.GetTile(x + 1, y + high).Solid) high++;
            if (high >= 6 && (tall == 0 || high < tall)) { tall = high; best = new IntVector2(x, y); }
        }
        return best;
    }

    IEnumerator Forebear(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature;
        Say($"in {p.room.abstractRoom.name}, gravity {p.gravity}");
        IntVector2 spot = Wall(p.room, out int tall); if (tall == 0) { Say("NO WALL to try it on here"); yield break; }
        Say($"at a wall {tall} tiles high, from {spot.x}, {spot.y}");
        Put(p, spot.x, spot.y);
        for (int i = 0; i < 40; i++) yield return null;
        PhysicalObject resin = Give(p, "DownstreamClingResin");
        Say($"holding {p.grasps[0]?.grabbed}, feet at {p.bodyChunks[1].pos}, mode {p.bodyMode}");

        // On the ground against the wall: it must only be tossed.
        keys = Keys(1, 0, false, true); yield return null; keys = Keys(1); for (int i = 0; i < 10; i++) yield return null;
        Say($"thrown on the ground: gripping {Left(p)}, still holding it {p.grasps[0]?.grabbed == resin}");
        keys = Keys(); for (int i = 0; i < 20; i++) yield return null;
        resin.firstChunk.HardSetPosition(p.mainBodyChunk.pos); p.SlugcatGrab(resin, 0);

        string[] plans = { "wait", "leap", "kick" };
        foreach (string plan in plans)
        {
            Put(p, spot.x, spot.y); keys = Keys();
            for (int i = 0; i < 30; i++) yield return null;
            float floor = p.mainBodyChunk.pos.y, top = floor;
            keys = Keys(1, 0, true);
            for (int i = 0; i < 60; i++) { yield return null; top = Mathf.Max(top, p.mainBodyChunk.pos.y); if (i > 8 && p.mainBodyChunk.vel.y <= 1f) break; }
            Say($"[{plan}] jumped {(top - floor) / 20f:0.0} tiles, mode {p.bodyMode}, contact {p.bodyChunks[0].ContactPoint}, anim {p.animation}");
            keys = Keys(1, 0, false, true); yield return null; keys = Keys();
            float at = p.mainBodyChunk.pos.y; yield return null; yield return null;
            Say($"[{plan}] gripping {Left(p)}, at {p.mainBodyChunk.pos}, uses left {(resin.slatedForDeletetion ? "none, it is gone" : resin.GetType().GetProperty("Used", All).GetValue(resin))}");
            if (plan == "wait")
            {
                int held = 0; float low = p.mainBodyChunk.pos.y, high = low;
                for (int i = 0; i < 260; i++)
                {
                    if (i == 100) Shot("grip");
                    if (Left(p) > 0) { held++; low = Mathf.Min(low, p.mainBodyChunk.pos.y); high = Mathf.Max(high, p.mainBodyChunk.pos.y); if (i == 185) { Shot("slipping"); Say($"near the end at {p.mainBodyChunk.pos.y}"); } }
                    yield return null;
                }
                Say($"[wait] held {held / 40f:0.0} s, height moved {high - low:0.0} px, now on the floor {p.mainBodyChunk.pos.y - floor:0.0}");
            }
            else if (plan == "leap")
            {
                for (int i = 0; i < 40; i++) yield return null;
                float from = p.mainBodyChunk.pos.y, best = from, side = 0f;
                keys = Keys(0, 0, true); yield return null; Say($"[leap] grip after jump {Left(p)}, speed {p.mainBodyChunk.vel}");
                for (int i = 0; i < 40; i++) { yield return null; best = Mathf.Max(best, p.mainBodyChunk.pos.y); if (i == 8) Shot("leap"); }
                Say($"[leap] rose {(best - from) / 20f:0.0} tiles without steering");
            }
            else
            {
                for (int i = 0; i < 20; i++) yield return null;
                float x = p.mainBodyChunk.pos.x, y = p.mainBodyChunk.pos.y, best = y;
                keys = Keys(-1, 0, true); for (int i = 0; i < 25; i++) { yield return null; best = Mathf.Max(best, p.mainBodyChunk.pos.y); }
                Say($"[kick] went {(x - p.mainBodyChunk.pos.x) / 20f:0.0} tiles away and {(best - y) / 20f:0.0} up, grip {Left(p)}");
            }
        }

        // Climbing: grip, then leap while pushing at the wall, to get over the wall.
        Put(p, spot.x, spot.y); keys = Keys(); PhysicalObject second = Give(p, "DownstreamClingResin");
        for (int i = 0; i < 30; i++) yield return null;
        keys = Keys(1, 0, true);
        for (int i = 0; i < 60; i++) { yield return null; if (i > 8 && p.mainBodyChunk.vel.y <= 1f) break; }
        keys = Keys(1, 0, false, true); yield return null; keys = Keys(1); for (int i = 0; i < 10; i++) yield return null;
        Say($"[climb] gripping {Left(p)} at tile {p.abstractCreature.pos.Tile}");
        keys = Keys(1, 0, true); for (int i = 0; i < 90; i++) yield return null;
        Say($"[climb] ended at tile {p.abstractCreature.pos.Tile}, mode {p.bodyMode}");

        object recording = T("History.HistoryStore").GetMethod("Recording", All).Invoke(null, new object[] { game.GetStorySession.saveState });
        var list = (IEnumerable)recording.GetType().GetField("Resin", All).GetValue(recording);
        foreach (object r in list) Say("recorded " + string.Join(" ", r.GetType().GetFields().Select(f => f.Name + "=" + f.GetValue(r)).ToArray()));
        Say("saved text: " + p.room.game.GetStorySession.saveState.miscWorldSaveData.ToString().Length);
        Shot("end");
    }

    // Lights the lamp and waits for the campaign menu. With "lampleave" he walks off instead of watching the key, and with "lampdie" he dies beside it.
    IEnumerator LightLamp(RainWorldGame game)
    {
        Vector2 foot = default;
        while (game.Players.Count == 0 || !(game.Players[0].realizedCreature is Player { room: { ReadyForPlayer: true } }) || game.cameras[0].room != game.Players[0].realizedCreature.room) yield return null;
        var p = (Player)game.Players[0].realizedCreature; Room room = p.room; SaveState save = game.GetStorySession.saveState;
        foot = room.roomSettings.placedObjects.First(o => o.type.value == "DownstreamBeacon").pos; Put(p, (int)(foot.x / 20f), (int)(foot.y / 20f)); keys = Keys();
        object lamp = room.updateList.First(u => u.GetType().Name == "Beacon"); int ticks = 0, lit = -1; string shown = ""; int last = -1;
        for (; ticks < 1400 && game.manager.upcomingProcess == null; ticks++)
        {
            yield return null;
            if (lit < 0 && (bool)lamp.GetType().GetField("lit", All).GetValue(lamp)) { lit = ticks; Shot("lit"); if (scene == "lampdie") p.Die(); }
            int symbol = (int)lamp.GetType().GetMethod("Showing", All).Invoke(lamp, null); if (symbol != last && symbol >= 0) { shown += symbol + " "; if (shown.Length == 2) Shot("key"); } last = symbol;
            // Out by the way he came, or as good as.
            if ((scene is "lampleave" or "lamphear" or "lampskip") && lit >= 0 && ticks == lit + 40) { p.RemoveFromRoom(); p.room = null; }
        }
        Say($"{room.abstractRoom.name}: lit after {lit / 40f:0.0} s, key {shown}, left for {game.manager.upcomingProcess?.value ?? "nowhere"} {(ticks - lit) / 40f:0.0} s later, finished {save.deathPersistentSaveData.ascended}, dead {p.dead}, Heir unlocked {SlugcatStats.SlugcatUnlocked(new SlugcatStats.Name("DownstreamHeir"), game.rainWorld)}");
        if (game.manager.upcomingProcess == null || scene == "lampdie") yield break;
        for (int i = 0; i < 9000; i++) yield return null;
        Say("THE MENU NEVER CAME");
    }

    int shown = -1, faults = 0;
    // Each picture of any of our slideshows: its layers, whether its edges stay out of sight, and how it looks partway through and near its end.
    void WatchPictures()
    {
        shown = -1; float heard = 0f; bool half = false;
        On.Menu.SlideShow.RawUpdate += (o, s, dt) =>
        {
            bool was = s.exitedSlideshow; o(s, dt); if (s.exitedSlideshow && !was) Say($"left picture {s.current + 1} at {s.inSceneTime:0.00} of it, pause pressed {RWInput.CheckPauseButton(0, inMenu: false)}, focused {Application.isFocused}"); if (s.exitedSlideshow) return;
            var page = s.preloadedScenes[s.current];
            if (s.current != shown)
            {
                shown = s.current; half = false; var missing = page.depthIllustrations.Where(d => d.texture == null || d.texture.width < 8).Select(d => d.fileName).ToArray(); faults += missing.Length;
                Say($"{s.slideShowID} picture {shown + 1} of {s.playList.Count}: {page.depthIllustrations.Count} layers, {page.flatIllustrations.Count} flat, missing [{string.Join(", ", missing)}], camera {string.Join(" to ", page.cameraMovementPoints)}, song {s.manager.musicPlayer?.song?.name ?? "none"}");
            }
            // Edges show first at the ends of the camera's path, and on the nearest layers.
            foreach (var d in page.depthIllustrations.Where(d => d.fileName.EndsWith("- sky") || (d.fileName.Contains("- cloud") && page.sceneID.value.EndsWith("4"))))
            {
                float x = d.pos.x - page.camPos.x * 80f / d.depth, y = d.pos.y - page.camPos.y * 80f / d.depth;
                if (x > 0f || x + d.texture.width < 1366f || y > 0f || (d.fileName.EndsWith("- sky") && y + d.texture.height < 768f)) if (faults++ < 5) Say($"EDGE SHOWING on {d.fileName} at {x:0},{y:0}");
            }
            if (!scene.EndsWith("hear")) { if (!half && s.inSceneTime > 0.55f) { half = true; Shot($"scene {shown + 1}"); } }
            else if (Time.time - heard > 5f) { heard = Time.time; var song = s.manager.musicPlayer?.song; Say($"song {song?.name ?? "none"}, playing {song?.subTracks[0].source?.isPlaying}, volume {song?.volume:0.00}"); }
            if (scene == "lampskip" && shown == 1 && s.inSceneTime > 0.3f) Menu.SlideShow.AutobotSkipSlideShow = true;
        };
    }

    // The Heir's ending has its own pictures, and then the credits.
    void WatchCredits()
    {
        WatchPictures(); int ticks = 0;
        On.Menu.EndCredits.Update += (o, s) =>
        {
            o(s); ticks++; if (ticks == 1) Say($"credits after {shown + 1} pictures, faults {faults}, song {s.manager.musicPlayer?.song?.name ?? "none"}");
            if (ticks == 78) Shot("title");
            if (ticks == 200) { Shot("credits"); Say("DONE"); script = null; Application.Quit(); }
        };
    }

    // The menu can't be used, because it would clear the player's own campaign. So this asks SlugBase what the menu asks it.
    void StartWithOpening()
    {
        WatchPictures(); bool begun = false;
        // Any earlier and no mods are loaded yet.
        On.ProcessManager.PostSwitchMainProcess += (o, s, id) =>
        {
            if (id != ProcessManager.ProcessID.Game || begun) { o(s, id); return; }
            begun = true; string name = scene.StartsWith("heir") ? "DownstreamHeir" : "DownstreamForebear";
            Assembly slugbase = AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == "SlugBase"); Type character = slugbase.GetType("SlugBase.SlugBaseCharacter", true);
            object him = character.GetMethod("Get", new[] { typeof(SlugcatStats.Name) }).Invoke(null, new object[] { new SlugcatStats.Name(name) }); object feature = slugbase.GetType("SlugBase.Features.GameFeatures", true).GetField("IntroScene").GetValue(null);
            object[] args = { him, null }; bool found = (bool)feature.GetType().GetMethods().First(m => m.Name == "TryGet" && m.GetParameters().Length == 2 && m.GetParameters()[0].ParameterType == character).Invoke(feature, args);
            Say($"{name}: opening found {found}, {args[1]}, registered {(args[1] as Menu.SlideShow.SlideShowID)?.Index}"); s.nextSlideshow = (Menu.SlideShow.SlideShowID)args[1]; o(s, ProcessManager.ProcessID.SlideShow);
        };
    }
    IEnumerator AfterOpening(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        Say($"after {shown + 1} pictures, faults {faults}: in {game.Players[0].realizedCreature.room.abstractRoom.name}, song {game.manager.musicPlayer?.song?.name ?? "none"}"); for (int i = 0; i < 40; i++) yield return null; Shot("awake");
    }

    void WatchAfterLamp()
    {
        On.Menu.SlugcatSelectMenu.MineForSaveData += (o, manager, name) => name.value != "DownstreamForebear" ? null : new Menu.SlugcatSelectMenu.SaveGameData { karmaCap = 4, karma = 2, food = 3, cycle = 12, hasGlow = true, hasMark = true, ascended = true, shelterName = "DSPR_S01" };
        WatchPictures(); int ticks = 0;
        On.Menu.SlugcatSelectMenu.Update += (o, s) =>
        {
            o(s); ticks++; if (ticks == 1) Say($"pictures shown {shown + 1}, faults {faults}, song on arrival {s.manager.musicPlayer?.song?.name ?? "none"}");
            if (ticks == 80) { Say($"menu open on {s.slugcatPages[s.slugcatPageIndex].slugcatNumber}, unlocked {s.SlugcatUnlocked(new SlugcatStats.Name("DownstreamHeir"))}, button '{s.startButton.menuLabel.text}'"); Shot("menu"); s.slugcatPageIndex = s.slugcatPages.FindIndex(p => p.slugcatNumber.value == "DownstreamForebear"); }
            if (ticks == 90) { var page = s.slugcatPages[s.slugcatPageIndex]; Say($"his own page: scene {page.slugcatImage.sceneID}, {page.slugcatImage.depthIllustrations.Count} layers"); }
            if (ticks == 160) { Shot("his page"); Say("DONE"); script = null; Application.Quit(); }
        };
    }

    // The drift cell: the one lying in the room if there is one, then what it does lit, spent, in the sun and in the shade.
    IEnumerator DriftOff(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature; Room room = p.room; SaveState save = game.GetStorySession.saveState;
        Type kind = T("Gear.DriftCell");
        float Charge(PhysicalObject o) => (float)kind.GetField("charge", All).GetValue(o);
        bool Lit(PhysicalObject o) => (bool)kind.GetField("lit", All).GetValue(o);
        bool Sunny(int x, int y) => (bool)kind.GetMethod("InSun", All).Invoke(null, new object[] { room, new IntVector2(x, y) });
        int placed = room.roomSettings.placedObjects.FindIndex(o => o.type.value == "DownstreamDriftCell");
        PhysicalObject cell = room.physicalObjects.SelectMany(o => o).FirstOrDefault(o => o.GetType() == kind);
        Say($"{room.abstractRoom.name}: placed as {placed}, found {cell != null}");
        if (cell != null)
        {
            Vector2 at = room.roomSettings.placedObjects[placed].pos; Put(p, (int)(at.x / 20f) + 1, (int)(at.y / 20f) + 1);
            for (int i = 0; i < 60; i++) yield return null;
            Say($"placed at {at}, resting at {cell.firstChunk.pos}, still {cell.firstChunk.vel.magnitude < 0.5f}, saved as '{string.Join(" ", cell.abstractPhysicalObject.unrecognizedAttributes)}', taken {save.ItemConsumed(room.world, false, room.abstractRoom.index, placed)}");
            Put(p, (int)(cell.firstChunk.pos.x / 20f) + 1, (int)(cell.firstChunk.pos.y / 20f) + 1);
            foreach (object _ in Hold(20, Keys())) yield return null; Shot("lying");
            for (int i = 0; i < 40 && p.grasps[0]?.grabbed != cell; i++) { keys = Keys(0, 0, false, false, i % 10 < 4); yield return null; }
            keys = Keys(); Say($"picked up {p.grasps[0]?.grabbed == cell}, holding {p.grasps[0]?.grabbed} and {p.grasps[1]?.grabbed}, cell {Vector2.Distance(p.mainBodyChunk.pos, cell.firstChunk.pos):0} px away at {cell.firstChunk.pos}, saved as '{string.Join(" ", cell.abstractPhysicalObject.unrecognizedAttributes)}', taken {save.ItemConsumed(room.world, false, room.abstractRoom.index, placed)}");
        }
        // Flat ground with nothing over it for a long way, in the sun if there is any.
        IntVector2 spot = default, shade = default; int best = 0;
        for (int x = 5; x < room.TileWidth - 5; x++) for (int y = 2; y < room.TileHeight - 5; y++)
        {
            if (room.GetTile(x, y).Terrain != Room.Tile.TerrainType.Air || !Enumerable.Range(-1, 3).All(i => room.GetTile(x + i, y - 1).Solid)) continue;
            int high = 0; while (high < 30 && y + high < room.TileHeight && Enumerable.Range(-1, 3).All(i => room.GetTile(x + i, y + high).Terrain == Room.Tile.TerrainType.Air && !room.GetTile(x + i, y + high).AnyBeam)) high++;
            if (Sunny(x, y) && high >= 12) high += 100; else if (high >= 4) shade = new IntVector2(x, y);
            if (high > best) { best = high; spot = new IntVector2(x, y); }
        }
        Say($"standing at {spot}, {best % 100} tiles clear above, in the sun {Sunny(spot.x, spot.y)}, shade at {shade}");
        if (cell == null) cell = Give(p, "DownstreamDriftCell"); else if (p.grasps[0]?.grabbed != cell) p.SlugcatGrab(cell, 0);

        float[] tops = new float[2];
        for (int go = 0; go < 2; go++)
        {
            Put(p, spot.x, spot.y); foreach (object _ in Hold(30, Keys(0, 1))) yield return null; foreach (object _ in Hold(5, Keys())) yield return null;
            float floor = p.mainBodyChunk.pos.y; int air = 0;
            if (go == 1) { keys = Keys(0, 0, false, true); yield return null; keys = Keys(); yield return null; Say($"thrown: lit {Lit(cell)}, still held {p.grasps[0]?.grabbed == cell}, weight {p.gravity:0.00}"); }
            for (int i = 0; i < 320; i++)
            {
                keys = Keys(0, 0, i < 30); yield return null; tops[go] = Mathf.Max(tops[go], (p.mainBodyChunk.pos.y - floor) / 20f);
                if (go == 1 && (i == 5 || i == 50)) Shot("drifting");
                if (p.bodyChunks[1].ContactPoint.y >= 0) air = i; else if (i > 10) break;
            }
            Say($"jumped {tops[go]:0.0} tiles, {air / 40f:0.0} s in the air, weight {p.gravity:0.00}, charge {Charge(cell):0}");
        }
        int left = 0; while (Lit(cell) && left < 400) { left++; yield return null; }
        foreach (object _ in Hold(60, Keys())) yield return null;
        Say($"burned on for {left / 40f:0.0} s more, lit {Lit(cell)}, charge {Charge(cell):0}, weight back to {p.gravity:0.00}"); Shot("spent");
        AbstractPhysicalObject copy = SaveState.AbstractPhysicalObjectFromString(room.world, cell.abstractPhysicalObject.ToString());
        Say($"saved and loaded: {copy.type}, '{string.Join(" ", copy.unrecognizedAttributes)}'");

        // Filling up: in the shade, then where he stood.
        foreach (IntVector2 where in new[] { shade, spot })
        {
            Put(p, where.x, where.y); foreach (object _ in Hold(40, Keys())) yield return null;
            float from = Charge(cell); foreach (object _ in Hold(200, Keys())) yield return null;
            Say($"in the sun {Sunny(where.x, where.y)}: {(Charge(cell) - from) / 5f:0.00} a second, held {cell.grabbedBy.Count > 0} at {cell.abstractPhysicalObject.pos.Tile}, so {(Charge(cell) > from ? $"full in {320f / ((Charge(cell) - from) / 5f):0} s" : "never full")}");
        }
        // Not full yet: it is only tossed.
        keys = Keys(0, 0, false, true); yield return null; foreach (object _ in Hold(20, Keys())) yield return null;
        Say($"thrown while empty: lit {Lit(cell)}, still held {p.grasps[0]?.grabbed == cell}");
        // Full again, lit, then dropped. It should burn on, and he should weigh what he did.
        kind.GetField("charge", All).SetValue(cell, 320f); cell.AllGraspsLetGoOfThisObject(true); cell.firstChunk.HardSetPosition(p.mainBodyChunk.pos); p.SlugcatGrab(cell, 0);
        PhysicalObject rope = Give2(p, "DownstreamSailSeed");
        foreach (object _ in Hold(20, Keys())) yield return null; keys = Keys(0, 0, false, true); yield return null; foreach (object _ in Hold(10, Keys())) yield return null;
        Say($"lit again {Lit(cell)}, weight {p.gravity:0.00}");
        // A sail opened while he drifts must not shake or carry him off.
        Put(p, spot.x, spot.y + Math.Min(best % 100, 24) - 3); float fastest = 0f, slowest = 0f; keys = Keys(0, 0, true);
        for (int i = 0; i < 90; i++) { yield return null; if (i > 40) { slowest = Mathf.Min(slowest, p.mainBodyChunk.vel.y); fastest = Mathf.Max(fastest, p.mainBodyChunk.vel.y); } }
        Shot("sailing"); Say($"with a sail open: speeds {slowest:0.0} to {fastest:0.0}");
        keys = Keys(); p.ReleaseGrasp(0); for (int i = 0; i < 20; i++) yield return null;
        Say($"let go: lit {Lit(cell)}, charge {Charge(cell):0}, weight {p.gravity:0.00}");
        for (int i = 0; i < 300 && Lit(cell); i++) yield return null;
        Say($"left lying: lit {Lit(cell)}, charge {Charge(cell):0}"); Shot("end");

        // The game only looks after his weight itself when Downpour or The Watcher is on, so try it without.
        bool downpour = ModManager.MSC, watcher = ModManager.Watcher; ModManager.MSC = ModManager.Watcher = false;
        kind.GetField("charge", All).SetValue(cell, 30f); kind.GetField("lit", All).SetValue(cell, true); cell.firstChunk.HardSetPosition(p.mainBodyChunk.pos); p.SlugcatGrab(cell, 0);
        yield return null; yield return null; float light = p.gravity; foreach (object _ in Hold(40, Keys())) yield return null;
        Say($"without the expansions: weight {light:0.00}, then {p.gravity:0.00}"); ModManager.MSC = downpour; ModManager.Watcher = watcher;
    }

    IEnumerable Hold(int ticks, Player.InputPackage pressed) { keys = pressed; for (int i = 0; i < ticks; i++) yield return null; }

    PhysicalObject Give2(Player p, string type)
    {
        PhysicalObject first = p.grasps[0]?.grabbed; PhysicalObject made = Give(p, type);
        p.ReleaseGrasp(0); p.SlugcatGrab(first, 0); p.SlugcatGrab(made, 1); return made;
    }

    // Whether the room's sounds load, and whether danger brings the region's music up.
    IEnumerator Hear(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature;
        for (int i = 0; i < 200; i++) yield return null;
        foreach (AmbientSoundPlayer s in game.cameras[0].virtualMicrophone.ambientSoundPlayers)
            Say($"{p.room.abstractRoom.name} sound {s.aSound.sample}: loaded {s.clip != null}, playing {s.audioSource != null && s.audioSource.isPlaying}, volume {s.audioSource?.volume:0.000}");
        Music.MusicPlayer music = game.manager.musicPlayer;
        for (int i = 0; i < 400 && music?.proceduralMusic == null; i++) yield return null;
        Say($"music bank {music?.proceduralMusic?.name}: tracks {music?.proceduralMusic?.instruction.tracks.Count}, layers {music?.proceduralMusic?.instruction.layers.Count}, calm volume {music?.proceduralMusic?.volume:0.00}");
        if (music?.proceduralMusic == null) yield break;
        // A lizard close by.
        var made = new AbstractCreature(p.room.world, StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.GreenLizard), null, p.room.GetWorldCoordinate(p.mainBodyChunk.pos + new Vector2(120f, 20f)), game.GetNewID());
        p.room.abstractRoom.AddEntity(made); made.RealizeInRoom();
        float loudest = 0f, threat = 0f; int most = 0;
        for (int i = 0; i < 600 && !p.dead; i++)
        {
            yield return null;
            threat = Mathf.Max(threat, music.threatTracker?.currentThreat ?? 0f); loudest = Mathf.Max(loudest, music.proceduralMusic?.volume ?? 0f);
            most = Math.Max(most, music.proceduralMusic?.subTracks.Count(t => t.volume > 0.05f) ?? 0);
        }
        Say($"with a lizard near: threat {threat:0.00}, music volume {loudest:0.00}, {most} tracks at once");
    }

    // The song as a region's name first appears: none on waking up, one after a gate, and none for the same name again.
    IEnumerator Arrive(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var names = game.cameras[0].hud.textPrompt.subregionTracker; Music.MusicPlayer music = game.manager.musicPlayer; var setup = game.manager.menuSetup;
        foreach (string when in new[] { "waking up", "through a gate", "the same place again" })
        {
            for (int i = 0; i < 1200 && names.textPrompt.show > 0f; i++) yield return null;
            setup.startGameCondition = when == "waking up" ? ProcessManager.MenuSetup.StoryGameInitCondition.Load : ProcessManager.MenuSetup.StoryGameInitCondition.New;
            names.showCycleNumber = when == "waking up"; if (when != "the same place again") names.lastShownRegion = 0; names.counter = 0;
            float loudest = 0f; string song = "none", text = "";
            for (int i = 0; i < 500; i++) { yield return null; if (music.song != null) { song = music.song.name; loudest = Mathf.Max(loudest, music.song.volume); } if (names.textPrompt.label?.text is { Length: > 0 } s) text = s; }
            Say($"{when}: shown '{text}', song {song}, playing {music.song?.subTracks[0].source?.isPlaying}, volume {loudest:0.00}, waiting {music.nextSong?.name ?? "none"}");
            if (when == "waking up") Shot("name");
        }
    }

    // Steps off the balcony of the last room, falls all the way down, and walks to the one who waits there.
    IEnumerator LastRoom(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature; Room room = p.room;
        PlacedObject end = room.roomSettings.placedObjects.First(o => o.type.value == "DownstreamEnding");
        Say($"{room.abstractRoom.name}: {room.updateList.Count(u => u.GetType().Name == "Ending")} ending, gravity {room.gravity:0.00}, sounds {string.Join(" ", room.roomSettings.ambientSounds.Select(s => $"{s.volume:0.00}").ToArray())}");
        Put(p, 24, 169); keys = Keys(1);
        // He was at the bottom until now, which lit everything.
        object last = room.updateList.First(u => u.GetType().Name == "Ending"); foreach (string field in new[] { "passed", "glow", "lastGlow" }) Array.Clear((Array)T("Gate.Ending").GetField(field, All).GetValue(last), 0, 5);
        int screen = -1, still = 0; bool met = false; float fastest = 0f;
        for (int i = 0; i < 3000; i++)
        {
            if (game.manager.upcomingProcess != null) { Say($"tick {i}: going to {game.manager.upcomingProcess}, dead {p.dead}, fastest fall {fastest:0.0}"); Shot("over"); foreach (int _ in Enumerable.Range(0, 9000)) yield return null; Say("THE CREDITS NEVER CAME"); }
            Vector2 at = p.mainBodyChunk.pos; bool bottom = at.y < 400f;
            fastest = Mathf.Min(fastest, p.mainBodyChunk.vel.y);
            // Over the edge, then let go of everything until the bottom, then across to him, hopping up the step.
            still = Mathf.Abs(p.mainBodyChunk.vel.x) < 0.5f && Mathf.Abs(p.mainBodyChunk.vel.y) < 0.5f ? still + 1 : 0;
            int way = bottom ? Math.Sign(end.pos.x + 60f - at.x) : at.y > 3330f ? 1 : 0;
            keys = Keys(way, 0, still > 20 && still % 30 < 12);
            if (i % 40 == 0 && i < 2000) Say($"tick {i}: tile {(int)(at.x / 20f)}, {(int)(at.y / 20f)}, falling {-p.mainBodyChunk.vel.y:0.0}, gravity {room.gravity:0.00}, first sound {room.roomSettings.ambientSounds.FirstOrDefault()?.volume ?? -1f:0.00}, {p.bodyMode}, dark {game.cameras[0].effect_darkness:0.00} of {string.Join(" ", room.roomSettings.effects.Select(e => e.type.value + " " + e.amount.ToString("0.00")).ToArray())}");
            if (game.cameras[0].currentCameraPosition != screen) { screen = game.cameras[0].currentCameraPosition; for (int w = 0; w < 25; w++) yield return null; Shot("screen" + (screen + 1)); }
            if (!met && p.controller != null) { met = true; Say($"tick {i}: they met at tile {(int)(at.x / 20f)}, {(int)(at.y / 20f)}"); for (int w = 0; w < 35; w++) yield return null; Shot("met"); for (int w = 0; w < 45; w++) yield return null; Shot("white"); }
            yield return null;
        }
        Say($"IT NEVER ENDED. At {p.mainBodyChunk.pos / 20f}, dead {p.dead}"); Shot("stuck");
    }

    // Where the room's own resin ends up, and what it looks like there.
    // Takes a picture of every screen of a room, holding the player in the middle of each.
    // Crosses every line between two screens, stops just past it while pushing back the other way, and times how long the picture takes to follow.
    IEnumerator Screens(RainWorldGame game)
    {
        if (scene.StartsWith("old")) { var regions = (string[])T("Screens.ScreenSwitch").GetField("Regions", All).GetValue(null); for (int i = 0; i < regions.Length; i++) regions[i] = "-"; }
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature; RoomCamera camera = game.cameras[0];
        // Held still under water he would drown, and creatures would eat him.
        void Hold(Vector2 at) { p.airInLungs = 1f; foreach (AbstractCreature other in p.room?.abstractRoom.creatures.ToArray() ?? new AbstractCreature[0]) if (other != p.abstractCreature) { other.realizedCreature?.Destroy(); other.Destroy(); } foreach (BodyChunk chunk in p.bodyChunks) { chunk.pos = chunk.lastPos = at; chunk.vel = default; } }
        foreach (string name in rooms)
        {
            // The first is where the game starts. The rest have to be loaded, and he is moved there by hand.
            AbstractRoom next = game.world.GetAbstractRoom(name);
            if (next == null) { Say($"LATE  {name} is not in {game.world.name}"); continue; }
            game.world.ActivateRoom(next);
            for (int i = 0; i < 4000 && !next.realizedRoom.ReadyForPlayer; i++) yield return null;
            Room room = next.realizedRoom;
            if (!room.ReadyForPlayer) { Say($"LATE  {name} never loaded"); continue; }
            if (p.room != room)
            {
                p.room?.RemoveObject(p);
                p.abstractCreature.Move(new WorldCoordinate(next.index, 15, 25, -1));
                p.PlaceInRoom(room);
                camera.MoveCamera(room, 0);
                for (int i = 0; i < 2000 && camera.room != room; i++) { Hold(room.cameraPositions[0] + new Vector2(700f, 402f)); yield return null; }
                if (camera.room != room) { Say($"LATE  the picture never reached {name}"); continue; }
            }
            Say($"{room.abstractRoom.name}: {room.cameraPositions.Length} screens, picture {camera.sSize.x} wide"); for (int i = 0; i < 60; i++) { Hold(room.cameraPositions[0] + new Vector2(700f, 402f)); yield return null; }
            for (int a = 0; a < room.cameraPositions.Length; a++)
                for (int b = 0; b < room.cameraPositions.Length; b++)
                {
                    // The next screen each way, and whichever one of the next row is over or under the middle of this one.
                    Vector2 step = room.cameraPositions[b] - room.cameraPositions[a];
                    bool row = Mathf.Abs(step.y) < 100f, floor = Mathf.Abs(step.y) is > 500f and < 1000f;
                    bool across = row && step.x != 0f && !room.cameraPositions.Any(c => Mathf.Abs(c.y - room.cameraPositions[a].y) < 100f && (c.x - room.cameraPositions[a].x) * step.x > 0f && Mathf.Abs(c.x - room.cameraPositions[a].x) < Mathf.Abs(step.x));
                    bool up = floor && Mathf.Abs(step.x) < 512f && !room.cameraPositions.Any(c => Mathf.Abs(c.y - room.cameraPositions[b].y) < 100f && Mathf.Abs(c.x - room.cameraPositions[a].x) < Mathf.Abs(step.x));
                    if (!across && !up) continue;
                    Vector2 middle = room.cameraPositions[a] + new Vector2(700f, 402f), way = across ? new Vector2(Mathf.Sign(step.x), 0f) : new Vector2(0f, Mathf.Sign(step.y));
                    // Sideways the game counts only the middle 1024 pixels as on screen.
                    float edge = across ? (Mathf.Abs(step.x) > 1024f ? camera.sSize.x / 2f : 512f) : 384f;
                    foreach (float past in new[] { -30f, 12f })
                    {
                        keys = Keys();
                        // Not the exact middle: the game passes over a screen that is no distance away. And it stays on an overlapping one for as long as it shows him, so start on the right one.
                        if (camera.currentCameraPosition != a) camera.MoveCamera(a);
                        int settle = 0; for (; settle < 900 && (settle < 20 || camera.currentCameraPosition != a); settle++) { Hold(middle + new Vector2(3f, 3f)); camera.followCreatureInputForward = default; yield return null; }
                        if (camera.currentCameraPosition != a) Say($"LOST  never settled on screen {a + 1}");
                        int push = across ? 1 : -1; camera.followCreatureInputForward = way * 20f * push; keys = Keys((int)way.x * push, (int)way.y * push);
                        int followed = -1, changes = 0, last = a;
                        for (int i = 0; i < 60; i++)
                        {
                            Hold(middle + way * (edge + past)); yield return null;
                            if (camera.currentCameraPosition != last) { changes++; last = camera.currentCameraPosition; if (last == b && followed < 0) followed = i; }
                        }
                        Say($"{(past < 0 ? "ok " : followed >= 0 && followed < 20 && changes == 1 ? "ok " : "LATE")} screen {a + 1} to {b + 1}, {Mathf.Abs(past)} px {(past < 0 ? "before" : "past")} the {(across ? "place, " + (camera.sSize.x / 2f - edge) + " px from the edge" : "edge")}: {(followed < 0 ? "never followed" : $"followed after {followed} ticks")}, {changes} changes");
                        if (p.dead || p.room != room) { Say("LOST  he died or left the room, so nothing here counts"); yield break; }
                        if (past < 0 && changes > 0) Say("EARLY  it changed too soon");
                        if (past > 0 && Mathf.Abs((middle + way * (edge + past)).x - room.cameraPositions[b].x - 700f) > camera.sSize.x / 2f - 100f) Say("HIDDEN  he is off the new screen, or nearly");
                    }
                }
        }
    }

    // How far he gets with a running jump, hungry and full. The room is cleared for it: a flat run-up, then a drop.
    IEnumerator Leap(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature; Room room = p.room; const int Edge = 40, Floor = 18;
        for (int x = 0; x < Math.Min(room.TileWidth, 110); x++)
            for (int y = 0; y < room.TileHeight; y++) { Room.Tile t = room.GetTile(x, y); t.Terrain = y <= Floor && x <= Edge ? Room.Tile.TerrainType.Solid : Room.Tile.TerrainType.Air; t.verticalBeam = t.horizontalBeam = false; }
        foreach (int food in new[] { 0, p.MaxFoodInStomach / 2, p.MaxFoodInStomach })
        {
            float best = 0f, least = 999f, high = 0f; string why = "", mode = "";
            foreach (int late in new[] { 0, 2, 4, 6, 8 })
            {
                p.playerState.foodInStomach = food; p.playerState.quarterFoodPoints = 0;
                keys = Keys();
                for (int i = 0; i < 40; i++) { if (i < 5) foreach (BodyChunk c in p.bodyChunks) { c.pos = c.lastPos = room.MiddleOfTile(12, Floor + 2); c.vel = default; } yield return null; }
                keys = Keys(0, 1); for (int i = 0; i < 40; i++) yield return null; keys = Keys(); for (int i = 0; i < 5; i++) yield return null; keys = Keys(1); bool jumped = false; float from = 0f, top = 0f;
                for (int i = 0; i < 500; i++)
                {
                    float x = p.bodyChunks[1].pos.x, ground = (Floor + 1) * 20f;
                    if (!jumped && x > Edge * 20f + 12f - late * 4f) { jumped = true; from = (Edge + 1) * 20f; mode = $"{p.bodyMode} {p.standing} {p.bodyChunks[1].vel.x:0.0}"; }
                    keys = Keys(1); keys.jmp = jumped;
                    yield return null;
                    top = Mathf.Max(top, p.bodyChunks[1].pos.y - ground);
                    if (jumped && p.bodyChunks[1].pos.y < ground) { float far = (p.bodyChunks[1].pos.x - from) / 20f; if (far > best) best = far; if (far > 1f && far < least) least = far; if (far > 1f) high = Mathf.Max(high, top / 20f); break; }
                }
            }
            Say($"food {food} of {p.MaxFoodInStomach}: speed {p.slugcatStats.runspeedFac:0.00}, clears a gap of {least:0.0} to {best:0.0} tiles, {high:0.0} up; {mode} at the edge{why}");
        }
    }

    // The long jumps meant for a well-fed Heir: where he starts, the last tile before the gap, and the first one past it.
    static readonly (string Room, int X, int Y, int Edge, int Land, int Top)[] LongJumps =
    {
        ("DCAN_B01", 84, 16, 92, 101, 12), ("DCAN_B02", 19, 53, 36, 45, 48), ("DCAN_B02", 52, 49, 68, 78, 38), ("DCAN_C02", 67, 19, 75, 85, 10),
    };

    IEnumerator Gaps(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature; RoomCamera camera = game.cameras[0];
        foreach (var jump in LongJumps.Where(j => !scene.Contains("why") || j.Room == rooms[0]))
        {
            AbstractRoom next = game.world.GetAbstractRoom(jump.Room); game.world.ActivateRoom(next);
            for (int i = 0; i < 4000 && !next.realizedRoom.ReadyForPlayer; i++) yield return null;
            Room room = next.realizedRoom; Vector2 start = room.MiddleOfTile(jump.X, jump.Y);
            void Hold() { foreach (BodyChunk c in p.bodyChunks) { c.pos = c.lastPos = start; c.vel = default; } }
            // Nobody else gets to interfere, and neither does the cold.
            void Well() { p.Hypothermia = 0f; p.stun = 0; p.exhausted = false; p.aerobicLevel = 0f; p.playerState.permanentDamageTracking = 0; }
            void Alone() { Well(); foreach (AbstractCreature other in room.abstractRoom.creatures.ToArray()) if (other != p.abstractCreature) { other.realizedCreature?.Destroy(); other.Destroy(); } }
            if (p.room != room)
            {
                p.room?.RemoveObject(p); p.abstractCreature.Move(new WorldCoordinate(next.index, 15, 25, -1)); p.PlaceInRoom(room); camera.MoveCamera(room, 0);
                for (int i = 0; i < 2000 && camera.room != room; i++) { Hold(); yield return null; }
            }
            foreach (int food in new[] { 0, p.MaxFoodInStomach / 2, p.MaxFoodInStomach })
            {
                int made = 0, tries = 0; float far = 0f;
                foreach (int early in new[] { 0, 6, 12, 18, 24 })
                {
                    tries++; p.playerState.foodInStomach = food; p.playerState.quarterFoodPoints = 0; p.dead = false;
                    keys = Keys(); for (int i = 0; i < 10; i++) { Alone(); Hold(); yield return null; }
                    if (p.dead || p.slatedForDeletetion) { Say($"LOST  he is dead {p.dead} or gone {p.slatedForDeletetion}"); yield break; }
                    keys = Keys(0, 1); for (int i = 0; i < 40; i++) { Well(); yield return null; }
                    bool jumped = false; string way = "";
                    for (int i = 0; i < 400; i++)
                    {
                        Vector2 at = p.bodyChunks[1].pos; if (at.x > jump.Edge * 20f + 18f - early) jumped = true; if (i % 5 == 0) way += $" {at.x / 20f:0.0},{at.y / 20f:0.0}";
                        keys = Keys(1); keys.jmp = jumped; Well(); yield return null;
                        far = Mathf.Max(far, at.x);
                        bool over = at.x > jump.Land * 20f, up = at.y > jump.Top * 20f + 20f;
                        if (over && up && (p.bodyChunks[1].ContactPoint.y < 0 || p.bodyMode == Player.BodyModeIndex.ClimbingOnBeam)) { made++; way += " MADE"; break; }
                        if (at.y < jump.Top * 20f - 40f) break;
                    }
                    if (scene.Contains("why")) Say($"food {food}, jump {early} early:{way}");
                }
                Say($"{jump.Room} from {jump.Edge} to {jump.Land}, food {food}: made {made} of {tries}, got as far as {far / 20f:0.0}, now {p.bodyMode}, conscious {p.Consious}, at {p.bodyChunks[1].pos.x / 20f:0.0},{p.bodyChunks[1].pos.y / 20f:0.0}");
            }
        }
    }

    // How the cycle timer is drawn in this room.
    IEnumerator Timer(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature; HUD.RainMeter meter = game.cameras[0].hud.rainMeter;
        // Half way through, so that some of the ordinary ones would be gone.
        game.world.rainCycle.timer = game.world.rainCycle.cycleLength * 2 / 5; Vector2 at = p.mainBodyChunk.pos;
        // The caption at the start of a day hides everything else.
        for (int i = 0, seen = 0; i < 1500 && seen < 100; i++) { seen = meter.fade >= 1f ? seen + 1 : 0; p.showKarmaFoodRainTime = 80; meter.remainVisibleCounter = 60; game.cameras[0].hud.karmaMeter.forceVisibleCounter = 60; foreach (BodyChunk c in p.bodyChunks) { c.pos = c.lastPos = at; c.vel = default; } yield return null; }
        Say($"{p.room.abstractRoom.name}: danger {p.room.roomSettings.DangerType}, hidden {game.world.rainCycle.RegionHidesTimer}, {meter.circles.Length} circles, {meter.circles.Count(c => c.rad > 0.5f && c.snapGraphic == HUD.HUDCircle.SnapToGraphic.smallEmptyCircle)} empty, {meter.circles.Count(c => c.rad > 0.5f && c.snapGraphic == HUD.HUDCircle.SnapToGraphic.Circle4)} full, {game.world.rainCycle.AmountLeft:0.00} of the day left"); Shot("timer");
    }

    IEnumerator View(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature; Room room = p.room;
        Say($"{room.abstractRoom.name}: danger {room.roomSettings.DangerType}, background {room.updateList.OfType<BackgroundScene>().FirstOrDefault()?.GetType().Name ?? "none"}, {room.cameraPositions.Length} screens, {room.abstractRoom.entities.Count(e => e is AbstractPhysicalObject o && o.type == AbstractPhysicalObject.AbstractObjectType.Rock)} rocks, {room.abstractRoom.entities.Count(e => e is AbstractSpear)} spears, {room.updateList.OfType<CustomDecal>().Count()} decals");
        for (int screen = 0; screen < room.cameraPositions.Length; screen++)
        {
            Vector2 middle = room.cameraPositions[screen] + new Vector2(700f, 400f), best = middle; float nearest = float.MaxValue;
            for (int x = 1; x < room.TileWidth - 1; x++) for (int y = 1; y < room.TileHeight - 1; y++)
                if (!room.GetTile(x, y).Solid && Vector2.Distance(room.MiddleOfTile(x, y), middle) is var far && far < nearest) { nearest = far; best = room.MiddleOfTile(x, y); }
            for (int i = 0; i < 80; i++)
            {
                foreach (BodyChunk chunk in p.bodyChunks) { chunk.pos = chunk.lastPos = best; chunk.vel = default; }
                yield return null;
            }
            Say($"screen {screen + 1}: showing {game.cameras[0].currentCameraPosition + 1}, scene height {room.updateList.OfType<BackgroundScene>().FirstOrDefault()?.RoomToWorldPos(room.cameraPositions[screen]).y ?? 0f:0}"); Shot("screen" + (screen + 1));
        }
        // Where Miros birds may go, and whether one comes to a room that is meant to have them.
        AbstractCreature[] birds = game.world.abstractRooms.SelectMany(r => r.creatures.Concat(r.entitiesInDens.OfType<AbstractCreature>())).Where(c => c.creatureTemplate.type == CreatureTemplate.Type.MirosBird).ToArray();
        if (birds.Length == 0) { Say("no Miros birds in this region"); yield break; }
        List<WorldCoordinate> nodes = ((MirosBirdAbstractAI)birds[0].abstractAI).allowedNodes;
        Say($"{birds.Length} Miros birds, allowed at {string.Join(", ", nodes.Select(n => game.world.GetAbstractRoom(n.room).name + " opening " + n.abstractNode).ToArray())}, without Remix {string.Join(", ", MirosBirdAbstractAI.UGLYHARDCODEDALLOWEDROOMS.Where(r => game.world.GetAbstractRoom(r) != null).ToArray())}");
        if (!nodes.Any(n => n.room == room.abstractRoom.index)) yield break;
        for (int i = 0; i < 9600; i++)
        {
            foreach (BodyChunk chunk in p.bodyChunks) chunk.vel = default;
            if (birds.FirstOrDefault(b => b.realizedCreature?.room == room && b.pos.TileDefined && b.pos.x > 5 && b.pos.x < room.TileWidth - 5) is AbstractCreature here)
            {
                Say($"one came in after {i} ticks, at {here.pos}");
                for (int wait = 0; wait < 30; wait++) { p.firstChunk.pos = here.realizedCreature.mainBodyChunk.pos + new Vector2(0f, 60f); yield return null; }
                Shot("bird");
                yield break;
            }
            yield return null;
        }
        Say($"NO BIRD CAME. They are in {string.Join(", ", birds.Select(b => b.Room.name).ToArray())}");
    }

    // Whether the Leviathan comes into its pool, how high it gets while he hangs on the rail over it, and what happens when he swims.
    IEnumerator Eel(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature; Room room = p.room;
        for (int i = 0; i < room.abstractRoom.nodes.Length; i++) if (room.abstractRoom.nodes[i].type == AbstractRoomNode.Type.SeaExit) Say($"sea opening {i}, {room.abstractRoom.nodes[i].entranceWidth} wide");
        AbstractCreature[] eels = game.world.abstractRooms.SelectMany(r => r.creatures.Concat(r.entitiesInDens.OfType<AbstractCreature>())).Where(c => c.creatureTemplate.type == CreatureTemplate.Type.BigEel).ToArray();
        Say($"{eels.Length} Leviathans, in {string.Join(", ", eels.Select(e => e.Room.name).ToArray())}; sea openings in the region {game.world.seaAccessNodes.Length}; water at {room.defaultWaterLevel}");
        if (eels.Length == 0) yield break;
        // The rail, wherever the room's framing put it: the longest run of horizontal pole above the water.
        int row = 0, left = 0, right = 0;
        for (int y = room.defaultWaterLevel + 1; y < room.TileHeight; y++) for (int x = 0, run = 0; x < room.TileWidth; x++) { run = room.GetTile(x, y).horizontalBeam ? run + 1 : 0; if (run > right - left + 1) { row = y; right = x; left = x - run + 1; } }
        Vector2 over = room.MiddleOfTile((left + right) / 2, row); Say($"rail from {left} to {right} at {row}");
        BigEel eel = null; float top = float.MinValue; int came = -1;
        for (int i = 0; i < 9600 && (came < 0 || i < came + 1600); i++)
        {
            foreach (BodyChunk chunk in p.bodyChunks) { chunk.pos = chunk.lastPos = over; chunk.vel = default; }
            eel = eels.Select(e => e.realizedCreature as BigEel).FirstOrDefault(e => e?.room == room);
            if (eel != null && came < 0 && eel.mainBodyChunk.pos.y > 100f) { came = i; Say($"it came in after {i} ticks"); }
            if (eel != null) top = Mathf.Max(top, eel.bodyChunks.Max(c => c.pos.y));
            // Only the Leviathan: anything else that lives here is a different question, so it is only listed.
            foreach (Creature other in room.physicalObjects.SelectMany(l => l).OfType<Creature>().Where(c => c is not Player && c is not BigEel).ToArray()) { Say($"put away a {other.Template.type}"); other.RemoveFromRoom(); other.abstractCreature.Destroy(); room.abstractRoom.RemoveEntity(other.abstractCreature); }
            if (came >= 0 && i == came + 200) Shot("eel");
            if (p.dead || p.room == null) { Say($"TAKEN OFF THE RAIL after {i}, by {string.Join(", ", p.grabbedBy.Select(g => g.grabber.Template.type.ToString()).DefaultIfEmpty(eel != null && eel.clampedObjects.Any() ? "the Leviathan" : p.killTag?.creatureTemplate.type.ToString() ?? "nobody").ToArray())}"); Shot("taken"); yield break; }
            yield return null;
        }
        if (came < 0) { Say($"IT NEVER CAME. It is in {eels[0].Room.name}"); yield break; }
        Say($"while he hung there it got to row {top / 20f:0.0}, and the rail is at {row}");
        foreach (BodyChunk chunk in p.bodyChunks) { chunk.pos = chunk.lastPos = room.MiddleOfTile((left + right) / 2, room.defaultWaterLevel - 6); chunk.vel = default; }
        for (int i = 0; i < 2400; i++)
        {
            if (i == 60) Shot("swimming");
            if (p.dead || p.room == null || p.slatedForDeletetion) { Say($"swimming, he lasted {i} ticks"); Shot("eaten"); yield break; }
            yield return null;
        }
        Say("swimming, nothing happened to him in a minute");
    }

    // The Forebear in a few poses, for judging how the scarf looks, or with heirportrait the Heir at three amounts of food. Meant for DWWL_A01, and then DEWL_D04 for the water.
    IEnumerator Pose(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature;
        void Snap(string pose) { Vector2 at = p.mainBodyChunk.pos - game.cameras[0].pos; Say($"SHOT {shots + 1} look 0 {pose} at {at.x:0} {at.y:0}, {p.bodyMode}, {p.animation}, curled {p.sleepCurlUp:0.0}"); Shot(pose); }
        foreach (AbstractCreature other in p.room.abstractRoom.creatures.ToArray()) if (other != p.abstractCreature) { other.realizedCreature?.Destroy(); other.Destroy(); }
        if (scene.StartsWith("heir"))
        {
            // His colour follows his food, and takes 2 seconds to change.
            foreach (int food in new[] { 0, p.MaxFoodInStomach / 2, p.MaxFoodInStomach })
            {
                p.playerState.foodInStomach = food; Put(p, 46, 7); foreach (object _ in Hold(100, Keys())) yield return null; foreach (object _ in Hold(30, Keys(0, 1))) yield return null; Snap($"food{food}standing");
                foreach (object _ in Hold(26, Keys(1))) yield return null; Snap($"food{food}running");
            }
            yield break;
        }
        if (p.room.waterObject != null)
        {
            Put(p, 30, 14); foreach (object _ in Hold(50, Keys())) yield return null; Snap("floating");
            foreach (object _ in Hold(40, Keys(1, -1))) yield return null; Snap("diving");
            yield break;
        }
        Put(p, 46, 7); foreach (object _ in Hold(20, Keys())) yield return null; foreach (object _ in Hold(20, Keys(0, 1))) yield return null; foreach (object _ in Hold(4, Keys(1))) yield return null; foreach (object _ in Hold(40, Keys())) yield return null; Snap("standing");
        foreach (object _ in Hold(26, Keys(1))) yield return null; Snap("running");
        foreach (object _ in Hold(9, Keys(1, 0, true))) yield return null; Snap("jumping");
        foreach (object _ in Hold(40, Keys())) yield return null;
        foreach (object _ in Hold(3, Keys(-1))) yield return null; Snap("turning");
        foreach (object _ in Hold(20, Keys(-1))) yield return null; Snap("left");
        Put(p, 33, 9); foreach (object _ in Hold(24, Keys(0, 1))) yield return null; Snap("climbing");
        Put(p, 50, 7); foreach (object _ in Hold(30, Keys())) yield return null; foreach (object _ in Hold(10, Keys(0, -1))) yield return null; foreach (object _ in Hold(18, Keys(1))) yield return null; Snap("crawling");
        foreach (object _ in Hold(20, Keys())) yield return null;
        for (int i = 0; i < 60; i++) { p.sleepCurlUp = 1f; yield return null; } Snap("asleep");
        for (int i = 0; i < 20; i++) yield return null; p.Die(); for (int i = 0; i < 60; i++) yield return null; Snap("dead");
    }

    IEnumerator Look(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature;
        PhysicalObject resin = p.room.physicalObjects.SelectMany(o => o).FirstOrDefault(o => o.GetType().Name == "ClingResin");
        if (resin == null) { Say($"NO RESIN in {p.room.abstractRoom.name}"); yield break; }
        Vector2 placed = p.room.roomSettings.placedObjects.First(o => o.type.value == "DownstreamClingResin").pos;
        Say($"{p.room.abstractRoom.name}: placed at {placed}, resting at {resin.firstChunk.pos}, still {resin.firstChunk.vel.magnitude < 0.5f}");
        Put(p, (int)(placed.x / 20f) - 3, (int)(placed.y / 20f) + 1);
        for (int i = 0; i < 40; i++) yield return null;
        Shot("lying");
        for (int i = 0; i < 30 && p.mainBodyChunk.pos.x < resin.firstChunk.pos.x; i++) { keys = Keys(1); yield return null; }
        keys = Keys();
        for (int i = 0; i < 60; i++) yield return null;
        Say($"beside it at {p.mainBodyChunk.pos}"); Shot(p.room.abstractRoom.name);
        for (int side = 0; side < 2; side++)
        {
            // From on top of it, then from beside it, as someone walking up to it would.
            if (side == 1) { Put(p, (int)(placed.x / 20f) - 1, (int)(placed.y / 20f) + 1); for (int i = 0; i < 40; i++) yield return null; Shot("beside"); }
            for (int i = 0; i < 12 && !p.grasps.Any(g => g?.grabbed == resin); i++)
            {
                keys = Keys(0, 0, false, false, i < 4); yield return null;
                if (i < 3) Say($"  tick {i}: candidate {p.pickUpCandidate}, wants {p.wantToPickUp}, blocked {p.dontGrabStuff}, forbidden {((PlayerCarryableItem)resin).forbiddenToPlayer}, can {p.CanIPickThisUp(resin)}, hands {p.grasps[0]?.grabbed} {p.grasps[1]?.grabbed}, gap {Vector2.Distance(p.mainBodyChunk.pos, resin.firstChunk.pos):0}, pressed {p.input[0].pckp} {p.input[1].pckp}, awake {p.Consious} {p.sleepCounter}, in room {resin.room == p.room}");
            }
            keys = Keys();
            Say($"picked up: {p.grasps.Any(g => g?.grabbed == resin)}");
            if (p.grasps.Any(g => g?.grabbed == resin)) break;
        }
        for (int i = 0; i < 20; i++) yield return null;
        Shot("held");
    }

    Lizard Make(Room room, int x, int y)
    {
        var type = new CreatureTemplate.Type("DownstreamRimecoat");
        var made = new AbstractCreature(room.world, StaticWorld.GetCreatureTemplate(type), null, new WorldCoordinate(room.abstractRoom.index, x, y, 2), room.game.GetNewID());
        room.abstractRoom.AddEntity(made);
        made.RealizeInRoom();
        return (Lizard)made.realizedCreature;
    }

    float Depth(Lizard l) { object a = T("Creatures.RimecoatAmbush").GetMethod("Of", All).Invoke(null, new object[] { l }); return (float)a.GetType().GetProperty("Depth", All).GetValue(a); }
    string State(Lizard l) => $"y {string.Join("/", l.bodyChunks.Select(c => $"{c.pos.x:0},{c.pos.y:0}").ToArray())}, near {Near(l)}, tile {l.abstractCreature.pos.Tile}, depth {Depth(l):0.00}, {l.AI?.behavior}, anim {l.animation}, legs {l.LegsGripping}, lurk at {l.AI?.lurkTracker?.lurkPosition.Tile}, utility {l.AI?.currentUtility:0.00}, chunk {l.mainBodyChunk.pos}, vel {l.mainBodyChunk.vel}";

    string Near(Lizard l) { object a = T("Creatures.RimecoatAmbush").GetMethod("Of", All).Invoke(null, new object[] { l }); return $"{((Creature)a.GetType().GetMethod("Prey", All).Invoke(a, new object[] { 220f }))?.Template.name}, wants {a.GetType().GetMethod("WantsToDigIn", All).Invoke(a, new object[0])}"; }

    IEnumerator Heir(RainWorldGame game)
    {
        var type = new CreatureTemplate.Type("DownstreamRimecoat");
        CreatureTemplate breed = StaticWorld.GetCreatureTemplate(type);
        Say($"breed: {breed?.name}, type {breed?.type}, lizard {breed?.IsLizard}, eats slugcats {breed?.CreatureRelationship(StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.Slugcat))}, slugcat to it {StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.Slugcat).CreatureRelationship(breed)}, paths {breed?.PreBakedPathingIndex}");
        foreach (var den in game.world.spawners.OfType<World.SimpleSpawner>()) Say($"den {game.world.GetAbstractRoom(den.den)?.name}:{den.den.abstractNode} {den.creatureType} x{den.amount}");
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature;
        Room room = p.room;
        foreach (AbstractCreature c in game.world.abstractRooms.SelectMany(r => r.creatures.Concat(r.entitiesInDens.OfType<AbstractCreature>()))) if (c.creatureTemplate.type == type) Say($"living at {c.Room.name}, in den {c.InDen}, state {c.state?.GetType().Name}");
        // The room's own creatures stay out of the way.
        Say($"in {room.abstractRoom.name}, cold {T("Futures.ColdWeather").GetMethod("In", All).Invoke(null, new object[] { room })}, danger {room.roomSettings.DangerType}, blizzard {room.blizzard}");

        // The hardened handhold.
        Put(p, 6, 18); for (int i = 0; i < 30; i++) yield return null;
        Say($"handhold: beam {room.GetTile(4, 19).horizontalBeam}, marks {room.updateList.Count(u => u.GetType().Name == "ResinMark")}, player tile {p.abstractCreature.pos.Tile}");
        Shot("handhold");
        Put(p, 4, 19); keys = Keys(0, 0); yield return null; keys = Keys(0, 1); for (int i = 0; i < 12; i++) yield return null;
        Say($"grabbing up: mode {p.bodyMode}, anim {p.animation}, pos {p.mainBodyChunk.pos}");
        for (int i = 0; i < 40; i++) { keys = Keys(0, 0); yield return null; }
        Say($"hanging: mode {p.bodyMode}, anim {p.animation}, pos {p.mainBodyChunk.pos}"); Shot("hanging");

        AbstractCreature real = game.world.abstractRooms.SelectMany(r => r.creatures.Concat(r.entitiesInDens.OfType<AbstractCreature>())).First(c => c.creatureTemplate.type == type);
        string Real() => $"the real one: {real.Room.name} {real.pos}, in den {real.InDen}, realized {real.realizedCreature != null}, remaining {real.remainInDenCounter}";
        Say(Real());

        // The ambush. He waits out of sight at first.
        Put(p, 87, 29); keys = Keys(); yield return null;
        Lizard l = Make(room, 102, 8);
        for (int i = 0; i < 40; i++) yield return null;
        Say("placed: " + State(l)); Put(p, 197, 13);
        game.cameras[0].MoveCamera(room, 1);
        for (int i = 0; i < 2400 && Depth(l) < 1f; i++) { if (i % 200 == 0) Say($"{i / 40} s: {State(l)}"); if (Depth(l) > 0.4f && Depth(l) < 0.42f) Shot("digging"); yield return null; }
        Say("buried: " + State(l));
        for (int n = 0; n < room.abstractRoom.nodes.Length; n++) { var w = new WorldCoordinate(room.abstractRoom.index, -1, -1, n); Say($"  node {n} {room.abstractRoom.nodes[n].type}: reachable {l.AI.pathFinder.CoordinateReachable(w)}, and back {l.AI.pathFinder.CoordinatePossibleToGetBackFrom(w)}, at {room.LocalCoordinateOfNode(n).Tile}"); }
        Say($"  spawn den {l.abstractCreature.spawnDen}, den found {l.AI.denFinder.GetDenPosition()}"); Say(Real());
        for (int i = 0; i < 160; i++) { yield return null; if (i % 20 == 10) game.cameras[0].followAbstractCreature = l.abstractCreature; }
        for (int i = 0; i < 6; i++) { Shot("buried" + i); for (int j = 0; j < 20; j++) yield return null; }
        if (Depth(l) < 1f) { Say("never dug in: " + State(l)); yield break; }
        for (int i = 0; i < 200; i++) yield return null;
        Say("ten seconds later: " + State(l));
        if (Depth(l) < 1f) yield break;

        // First creep to just outside its quiet reach, then walk.
        IntVector2 t = l.abstractCreature.pos.Tile; int side = 0;
        foreach (int s in new[] { 1, -1 }) if (Enumerable.Range(1, 8).All(d => !room.GetTile(t.x + s * d, t.y).Solid)) { side = s; break; }
        Say($"approaching from side {side}"); if (side == 0) side = 1;
        Put(p, t.x + side * 9, t.y); keys = Keys(); for (int i = 0; i < 40; i++) yield return null;
        game.cameras[0].followAbstractCreature = p.abstractCreature;
        keys = Keys(-side, -1); for (int i = 0; i < 6; i++) yield return null;
        float closest = 999f; int crept = 0;
        for (int i = 0; i < 400 && Depth(l) >= 1f; i++)
        {
            keys = Keys(-side, i < 5 ? -1 : 0); yield return null; crept++;
            float d = Mathf.Abs(p.mainBodyChunk.pos.x - l.bodyChunks[1].pos.x);
            if (d < 60f && closest > 60f) Shot("creeping");
            closest = Mathf.Min(closest, d);
            if (closest < 52f) break;
        }
        Say($"crept to {closest:0} px ({p.bodyMode}): depth {Depth(l):0.00}, {l.animation}");
        if (Depth(l) >= 1f && l.animation != Lizard.Animation.PrepareToLounge)
        {
            Put(p, t.x + side * 8, t.y); keys = Keys(); for (int i = 0; i < 20; i++) yield return null;
            keys = Keys(0, 1); for (int i = 0; i < 10; i++) yield return null;
            Say($"standing: {p.bodyMode}, still under {Depth(l):0.00}");
            for (int i = 0; i < 200 && l.animation != Lizard.Animation.PrepareToLounge; i++) { keys = Keys(-side); yield return null; if (i % 4 == 0) Say($"  walking: gap {p.mainBodyChunk.pos.x - l.bodyChunks[1].pos.x:0},{p.mainBodyChunk.pos.y - l.bodyChunks[1].pos.y:0}, speed {p.mainBodyChunk.vel.magnitude:0.0}, {p.bodyMode}, seen {room.VisualContact(l.bodyChunks[1].pos, p.mainBodyChunk.pos)}"); }
        }
        Say($"noticed at {Mathf.Abs(p.mainBodyChunk.pos.x - l.bodyChunks[1].pos.x):0} px: {State(l)}");
        Vector2 began = l.mainBodyChunk.pos; float far = 0f, fast = 0f; bool bit = false; Shot("shaking");
        for (int i = 0; i < 80; i++)
        {
            keys = Keys(side); yield return null;
            far = Mathf.Max(far, Mathf.Abs(l.mainBodyChunk.pos.x - began.x)); fast = Mathf.Max(fast, l.mainBodyChunk.vel.magnitude);
            if (i % 5 == 0 && i < 50) Say($"  tick {i}: {l.animation}, depth {Depth(l):0.00}, legs {l.LegsGripping}, vel {l.mainBodyChunk.vel}, gap {Vector2.Distance(p.mainBodyChunk.pos, l.mainBodyChunk.pos):0}");
            if (i == 14 || i == 18 || i == 24 || i == 34) Shot("burst" + i);
            if (l.grasps[0]?.grabbed == p) bit = true;
        }
        Say($"lunge: went {far:0} px, top speed {fast:0.0}, bit him {bit}, he is {(p.dead ? "dead" : "alive")}");
        Say("after: " + State(l));
        for (int i = 0; i < 160 && !p.dead; i++) { keys = Keys(side); yield return null; if (i % 40 == 0) Say($"  chase {i}: {l.AI.behavior}, run {l.AI.runSpeed:0.0}, stun {l.postLoungeStun}, gap {Vector2.Distance(p.mainBodyChunk.pos, l.mainBodyChunk.pos):0}, sees him {l.AI.tracker.RepresentationForCreature(p.abstractCreature, false)?.VisualContact}, prey {l.AI.preyTracker.Utility():0.00}, feels {l.AI.DynamicRelationship(p.abstractCreature)}"); }

        // Leave, and see whether it lies down again.
        if (!p.dead) { l.LoseAllGrasps(); Put(p, 197, 13); keys = Keys(); }
        int waited = 0; while (waited++ < 3000 && Depth(l) < 1f && l.room == room) { if (waited % 400 == 0) Say($"  {waited / 40} s: {State(l)}"); if (!p.dead && waited % 100 == 0) Put(p, 197, 13); yield return null; }
        Say(Real()); if (l.room != room) { Say($"went home after {waited / 40} s, holding {l.grasps[0]?.grabbed}"); yield break; }
        Say($"lay down again after {waited / 40} s: " + State(l));
        // A rock on the head brings it straight out.
        l.Violence(null, null, l.bodyChunks[1], null, Creature.DamageType.Blunt, 0.01f, 45f);
        yield return null;
        Say("hit: " + State(l)); Shot("hit");
    }

    object Get(object o, string name) => o.GetType().GetProperty(name, All).GetValue(o);
    string State(Creature w) { object ai = Get2(w, "AI"), meal = Get(ai, "Meal"); return $"at {w.mainBodyChunk.pos} tile {w.abstractCreature.pos.Tile}, grip {Get(w, "Gripping")}, anger {Get(w, "Anger"):0.00}, stiff {Get(ai, "Stiff")}, at meal {Get(ai, "AtMeal")}, meal {(meal == null ? "none" : (Get2(meal, "Rope") != null ? "rope " : "pole ") + Get2(meal, "Seat"))}, goal {((ArtificialIntelligence)ai).pathFinder.GetDestination.Tile}, health {((HealthState)w.abstractCreature.state).health:0.00}, stun {w.stun}, holds {w.grasps[0]?.grabbed}"; }
    static object Get2(object o, string name) => o.GetType().GetField(name, All).GetValue(o);

    // A linewalker: it wanders and eats, leaves him alone until he is on its line, hauls in ropes, and can be hit and killed.
    IEnumerator Walker(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature; Room room = p.room;
        var type = new CreatureTemplate.Type("DownstreamLinewalker"); CreatureTemplate breed = StaticWorld.GetCreatureTemplate(type);
        Say($"breed {breed.name} {breed.type}, paths {breed.PreBakedPathingIndex}, dens {string.Join(", ", game.world.spawners.OfType<World.SimpleSpawner>().Where(d => d.creatureType == type).Select(d => game.world.GetAbstractRoom(d.den).name).ToArray())}");
        foreach (AbstractCreature c in game.world.abstractRooms.SelectMany(r => r.creatures.Concat(r.entitiesInDens.OfType<AbstractCreature>()))) if (c.creatureTemplate.type == type) Say($"living at {c.Room.name}, in den {c.InDen}, state {c.state?.GetType().Name}");
        AbstractCreature real = room.abstractRoom.creatures.Concat(room.abstractRoom.entitiesInDens.OfType<AbstractCreature>()).First(c => c.creatureTemplate.type == type);
        // Everything else stays home. This one comes out now.
        real.remainInDenCounter = 5;
        IntVector2 safe = default;
        for (int x = 5; x < room.TileWidth - 5 && safe.x == 0; x++) for (int y = 2; y < room.TileHeight - 8; y++) if (room.GetTile(x, y - 1).Solid && Enumerable.Range(0, 4).All(i => !room.GetTile(x, y + i).Solid) && room.GetTile(x + 1, y - 1).Solid && room.GetTile(x - 1, y - 1).Solid) { safe = new IntVector2(x, y); break; }
        void Others() { foreach (AbstractCreature c in room.abstractRoom.creatures.Concat(room.abstractRoom.entitiesInDens.OfType<AbstractCreature>()).ToArray()) if (c != real && c != p.abstractCreature) { c.remainInDenCounter = 100000; if (c.realizedCreature != null && !c.realizedCreature.dead) c.realizedCreature.Die(); } }
        Put(p, safe.x, safe.y); Say($"he waits at {safe}");
        for (int i = 0; i < 400 && real.realizedCreature?.room == null; i++) { Others(); yield return null; }
        Creature w = real.realizedCreature; if (w?.room == null) { Say("NEVER CAME OUT"); yield break; }
        game.cameras[0].followAbstractCreature = real; object ai = Get2(w, "AI");
        Say("out: " + State(w));
        void Heal() { p.stun = 0; p.airInLungs = 1f; }

        // Its day.
        string last = ""; int meals = 0, off = 0; bool was = false; float went = 0f; Vector2 before = w.mainBodyChunk.pos;
        for (int i = 0; i < 3600; i++)
        {
            Others(); if (i % 40 == 0) { went += Vector2.Distance(before, w.mainBodyChunk.pos); before = w.mainBodyChunk.pos; }
            bool now = (bool)Get(ai, "AtMeal"); if (now && !was) { meals++; Say($"meal {meals} after {i / 40} s: {State(w)}"); } was = now;
            if (!(bool)Get(w, "Gripping")) off++;
            if (i % 400 == 0) Say($"  {i / 40} s: {State(w)}");
            if (i % 260 == 130) Shot("day" + i);
            if (w.room != room) { Say($"LEFT THE ROOM after {i}: {w.abstractCreature.pos}, in den {real.InDen}, room {w.room?.abstractRoom.name ?? "none"}, at {w.mainBodyChunk.pos}, dead {w.dead}, goal {((ArtificialIntelligence)ai).pathFinder.GetDestination}, {last}"); yield break; } else last = $"{w.mainBodyChunk.pos} {Get2(w, "standing")} {w.enteringShortCut} {Get(w, "Gripping")}";
            yield return null;
        }
        Say($"a minute and a half: {meals} meals, walked {went:0} px, falling for {off} steps");

        IntVector2 Seat() => (IntVector2)Get2(Get(ai, "Meal"), "Seat");
        for (int i = 0; i < 4000 && !(Get(ai, "Meal") != null && (bool)Get(ai, "AtMeal") && room.GetTile(Seat()).verticalBeam); i++) yield return null;
        Say("ready: " + State(w)); if (Get(ai, "Meal") == null || !(bool)Get(ai, "AtMeal")) { Say("STUCK ON ITS WAY"); yield break; }
        // Beside it, but not on its line.
        IntVector2 seat = Seat(); float most = 0f;
        for (int i = 0; i < 80; i++) { Heal(); Put(p, seat.x + (room.GetTile(seat.x + 2, seat.y).Solid ? -2 : 2), seat.y); yield return null; most = Mathf.Max(most, (float)Get(w, "Anger")); }
        Say($"next to it for two seconds: most anger {most:0.00}");

        // On its pole, a little way down.
        int down = 8; while (!room.GetTile(seat.x, seat.y - down).verticalBeam || room.GetTile(seat.x, seat.y - down).Solid) down--;
        Heal(); Put(p, seat.x, seat.y - down); for (int i = 0; i < 6; i++) { keys = Keys(0, i % 2 == 0 ? 1 : 0); yield return null; } keys = Keys();
        Say($"on its line {down} tiles down: {p.bodyMode} {p.animation}, {State(w)}");
        int caught = -1, thrown = -1; float speed = 0f; Vector2 from = default; game.cameras[0].followAbstractCreature = p.abstractCreature;
        for (int i = 0; i < 300; i++)
        {
            yield return null; bool held = w.grasps[0]?.grabbed == p;
            if (i == 14) Shot("stiff");
            if (i % 10 == 0 && i < 120) Say($"  {i}: gap {Vector2.Distance(p.mainBodyChunk.pos, w.mainBodyChunk.pos):0}, he is {p.bodyMode} {p.animation}, {State(w)}");
            if (held && caught < 0) { caught = i; Shot("caught"); }
            if (caught >= 0 && !held && thrown < 0) { thrown = i; from = p.mainBodyChunk.pos; speed = p.mainBodyChunk.vel.magnitude; }
            if (thrown >= 0 && i == thrown + 5) Shot("thrown");
            if (thrown >= 0 && i > thrown + 60) break;
        }
        Say($"caught after {caught} steps, thrown after {thrown} at {speed:0.0}, went {(p.mainBodyChunk.pos - from)}, he is {(p.dead ? "dead" : "alive")}, {State(w)}");
        if (p.dead) yield break;

        // Letting go as soon as it stiffens is safe.
        Put(p, safe.x, safe.y); Heal(); game.cameras[0].followAbstractCreature = real;
        for (int i = 0; i < 4000 && !(Get(ai, "Meal") != null && (bool)Get(ai, "AtMeal") && room.GetTile(Seat()).verticalBeam); i++) { Others(); yield return null; }
        seat = Seat(); down = 8; while (!room.GetTile(seat.x, seat.y - down).verticalBeam || room.GetTile(seat.x, seat.y - down).Solid) down--;
        Heal(); Put(p, seat.x, seat.y - down); for (int i = 0; i < 6; i++) { keys = Keys(0, i % 2 == 0 ? 1 : 0); yield return null; } keys = Keys(); for (int i = 0; i < 15; i++) yield return null;
        Say($"stiff {Get(ai, "Stiff")}, letting go"); Put(p, safe.x, safe.y); bool hurt = false;
        for (int i = 0; i < 200; i++) { yield return null; hurt |= w.grasps[0] != null; } Say($"let go in time: caught {hurt}, {State(w)}");

        // A rope of his, from a ceiling it can get to, with nobody on it.
        MethodInfo hang = T("Gear.RopeStore").GetMethod("Hang", All); PathFinder paths = ((ArtificialIntelligence)ai).pathFinder;
        IntVector2 hook = default; int best = 0;
        for (int x = 3; x < room.TileWidth - 3; x++) for (int y = 12; y < room.TileHeight - 2; y++)
        {
            if (!room.GetTile(x, y + 1).Solid || room.GetTile(x, y).Solid || Enumerable.Range(-1, 3).Any(d => room.GetTile(x + d, y).verticalBeam) || !paths.CoordinateReachableAndGetbackable(room.GetWorldCoordinate(new IntVector2(x, y)))) continue;
            int open = 0; while (open < 20 && !room.GetTile(x, y - open - 1).Solid) open++;
            if (open > best) { best = open; hook = new IntVector2(x, y); }
        }
        object Store() => T("History.PlacedRopes").GetMethod("In", All).Invoke(null, new object[] { game.GetStorySession.saveState });
        int Saved() => ((ICollection)Get2(Store(), "Ropes")).Count;
        for (int turn = 0; turn < 2; turn++)
        {
            Say($"rope {turn + 1} at {hook}, {best} tiles free, hung {hang.Invoke(null, new object[] { room, hook, new IntVector2(0, 1) })}, {Saved()} remembered");
            UpdatableAndDeletable rope = room.updateList.Last(u => u.GetType().Name == "HangingRope"); var vine = (IClimbableVine)rope; int links = vine.TotalPositions();
            int i = 0; for (; i < 3000 && !(Get(ai, "Meal") != null && (bool)Get(ai, "AtMeal") && Get2(Get(ai, "Meal"), "Rope") == rope); i++) { if (i % 400 == 0) Say($"  {i / 40} s: {State(w)}"); yield return null; }
            Say($"  reached it after {i / 40f:0.0} s with {vine.TotalPositions()} of {links} links left");
            if (turn == 0)
            {
                for (i = 0; i < 3000 && !rope.slatedForDeletetion; i++) { if (i == 200) Shot("eating"); yield return null; }
                Say($"  eaten in {i / 40f:0.0} s, {Saved()} remembered, {State(w)}");
                continue;
            }
            // With him on it, near the end.
            int link = Mathf.Min(vine.TotalPositions() - 2, 10); Vector2 at = vine.Pos(link); Heal();
            foreach (BodyChunk c in p.bodyChunks) { c.HardSetPosition(at); c.vel = Vector2.zero; } p.graphicsModule?.Reset();
            for (i = 0; i < 30 && p.animation != Player.AnimationIndex.VineGrab; i++) { keys = Keys(0, 1); yield return null; }
            Say($"  he is on it: {p.animation}, {vine.TotalPositions()} links, {p.mainBodyChunk.pos.y - w.mainBodyChunk.pos.y:0} px from it"); game.cameras[0].followAbstractCreature = p.abstractCreature;
            bool gotHim = false;
            for (i = 0; i < 400 && !gotHim; i++)
            {
                // Climbing down as fast as he can doesn't help.
                keys = Keys(0, p.animation == Player.AnimationIndex.VineGrab ? -1 : 0); yield return null; gotHim = w.grasps[0]?.grabbed == p;
                if (i == 60) Shot("hauling"); if (i % 20 == 0) Say($"    {i}: {p.animation}, gap {Vector2.Distance(p.mainBodyChunk.pos, w.mainBodyChunk.pos):0}, links {vine.TotalPositions()}, {State(w)}");
            }
            Say($"  hauled in: {gotHim} after {i} steps"); keys = Keys();
            for (i = 0; i < 80; i++) { yield return null; if (i == 34) Shot("off"); }
            Say($"  he is {(p.dead ? "dead" : "alive")}");
        }
        if (p.dead) yield break;

        // A rock, then spears.
        Put(p, safe.x, safe.y); Heal(); game.cameras[0].followAbstractCreature = real; for (int i = 0; i < 100; i++) yield return null;
        w.Violence(null, new Vector2(4f, 0f), w.mainBodyChunk, null, Creature.DamageType.Blunt, 0.01f, 45f); yield return null; Say("rock: " + State(w)); for (int i = 0; i < 50; i++) yield return null; Say("then: " + State(w));
        for (int hit = 1; hit < 5 && !w.dead; hit++) { w.Violence(null, new Vector2(4f, 0f), w.mainBodyChunk, null, Creature.DamageType.Stab, 1f, 20f); yield return null; Say($"spear {hit}: dead {w.dead}, {State(w)}"); for (int i = 0; i < 40; i++) yield return null; }
        for (int i = 0; i < 60; i++) yield return null; Shot("dead"); Say($"at rest at {w.mainBodyChunk.pos}, room {w.room?.abstractRoom.name ?? "none"}");
    }

    // What the other scene leaves out: stabbing free, hitting it from afar, a rope too old to eat, and the rain.
    IEnumerator WalkerHit(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature; Room room = p.room; var type = new CreatureTemplate.Type("DownstreamLinewalker");
        AbstractCreature real = room.abstractRoom.creatures.Concat(room.abstractRoom.entitiesInDens.OfType<AbstractCreature>()).First(c => c.creatureTemplate.type == type); real.remainInDenCounter = 5;
        void Others() { foreach (AbstractCreature c in room.abstractRoom.creatures.Concat(room.abstractRoom.entitiesInDens.OfType<AbstractCreature>()).ToArray()) if (c != real && c != p.abstractCreature) { c.remainInDenCounter = 100000; if (c.realizedCreature != null && !c.realizedCreature.dead) c.realizedCreature.Die(); } }
        IntVector2 safe = p.abstractCreature.pos.Tile;
        for (int i = 0; i < 400 && real.realizedCreature?.room == null; i++) { Others(); yield return null; }
        Creature w = real.realizedCreature; object ai = Get2(w, "AI"); PathFinder paths = ((ArtificialIntelligence)ai).pathFinder; game.cameras[0].followAbstractCreature = real;
        IntVector2 Seat() => (IntVector2)Get2(Get(ai, "Meal"), "Seat"); bool Ready2() => Get(ai, "Meal") != null && (bool)Get(ai, "AtMeal") && room.GetTile(Seat()).verticalBeam;

        // The Forebear's old rope, over somewhere it can reach.
        for (int i = 0; i < 400; i++) { Others(); yield return null; }
        IntVector2 hook = default; for (int x = 3; x < room.TileWidth - 3 && hook.x == 0; x++) for (int y = 12; y < room.TileHeight - 2; y++) if (room.GetTile(x, y + 1).Solid && Enumerable.Range(0, 8).All(d => !room.GetTile(x, y - d).Solid) && paths.CoordinateReachableAndGetbackable(room.GetWorldCoordinate(new IntVector2(x, y)))) { hook = new IntVector2(x, y); break; }
        if (hook.x == 0) { Say("NOWHERE TO HANG IT"); yield break; }
        var old = (UpdatableAndDeletable)Activator.CreateInstance(T("Gear.HangingRope"), All, null, new object[] { room, hook, room.MiddleOfTile(hook) + new Vector2(0f, 10f), 8, true }, null); room.AddObject(old);
        bool went = false; for (int i = 0; i < 1500; i++) { Others(); yield return null; went |= Get(ai, "Meal") is object m && Get2(m, "Rope") != null; } Say($"old rope at {hook}: went for it {went}, gone {old.slatedForDeletetion}");

        for (int i = 0; i < 4000 && !Ready2(); i++) { Others(); yield return null; }
        IntVector2 seat = Seat(); int down = 8; while (!room.GetTile(seat.x, seat.y - down).verticalBeam || room.GetTile(seat.x, seat.y - down).Solid) down--;
        Put(p, seat.x, seat.y - down); PhysicalObject spear = Arm(p); for (int i = 0; i < 6; i++) { keys = Keys(0, i % 2 == 0 ? 1 : 0); yield return null; } keys = Keys();
        Say($"on the line with {p.grasps[0]?.grabbed}, {State(w)}"); int held = 0; float health = ((HealthState)real.state).health;
        for (int i = 0; i < 200; i++)
        {
            bool caught = w.grasps[0]?.grabbed == p; if (caught) held++;
            keys = Keys(thrw: held > 5 && held % 4 < 2); yield return null;
            if (held > 0 && w.grasps[0] == null) { Say($"free after {held} steps, danger {p.dangerGrasp != null}, stun {p.stun}, health {health:0.00} to {((HealthState)real.state).health:0.00}, {State(w)}"); break; }
        }
        keys = Keys(); if (held == 0) Say("NEVER CAUGHT HIM"); if (w.dead) { Say("DEAD ALREADY"); yield break; }

        // From five tiles off, and then he waits somewhere it can get to.
        Put(p, safe.x, safe.y); ((HealthState)real.state).health = 1f; for (int i = 0; i < 4000 && !(Ready2() && !(bool)Get(ai, "Angry") && w.Consious); i++) { p.stun = 0; Others(); yield return null; }
        seat = Seat(); int side = Enumerable.Range(1, 5).All(d => !room.GetTile(seat.x + d, seat.y).Solid) ? 1 : -1; int off = 5; while (off > 1 && Enumerable.Range(1, off).Any(d => room.GetTile(seat.x + d * side, seat.y).Solid)) off--;
        if (p.grasps[0] == null) Arm(p); Say($"throwing {p.grasps[0]?.grabbed} from {off} tiles, side {side}: {State(w)}");
        for (int i = 0; i < 12; i++) { p.bodyChunks[0].HardSetPosition(w.mainBodyChunk.pos + new Vector2(side * off * 20f, 0f)); p.bodyChunks[1].HardSetPosition(p.bodyChunks[0].pos - new Vector2(0f, 16f)); foreach (var c in p.bodyChunks) c.vel = default; keys = Keys(-side, 0, thrw: i > 7); yield return null; }
        keys = Keys(); Put(p, safe.x, safe.y); bool angry = false; float near = 9999f, far = Vector2.Distance(p.mainBodyChunk.pos, w.mainBodyChunk.pos);
        for (int i = 0; i < 400; i++) { yield return null; angry |= (bool)Get(ai, "Angry"); near = Mathf.Min(near, Vector2.Distance(p.mainBodyChunk.pos, w.mainBodyChunk.pos)); if (i == 5) Say("hit: " + State(w)); }
        Say($"came for him {angry}, from {far:0} to {near:0} px, {State(w)}"); if (w.dead) yield break;

        // Home for the rain.
        for (int i = 0; i < 200; i++) { p.stun = 0; yield return null; }
        game.world.rainCycle.timer = game.world.rainCycle.cycleLength - 900; Put(p, safe.x, safe.y); int took = 0;
        for (; took < 2400 && !real.InDen; took++) { yield return null; if (took % 400 == 0 && w.room != null) Say($"  {took / 40} s: {State(w)}"); }
        Say($"rain: in den {real.InDen} at {real.Room.name} after {took / 40} s");
    }

    string Flight(Creature s) => $"at {s.mainBodyChunk.pos} tile {s.abstractCreature.pos.Tile}, {Get2(s, "leg")} to {Get2(s, "goal")}, speed {s.mainBodyChunk.vel.magnitude:0.0}, heading {(float)Get(s, "Heading") * Mathf.Rad2Deg:0}, tired {Get(s, "Tired")}, rolling {Get(s, "Rolling")}, grudge {Get2(s, "grudge")}, scared {Get2(s, "scared")}, flying {Get(s, "Flying")}, health {((HealthState)s.State).health:0.00}, stun {s.stun}";
    static readonly CreatureTemplate.Type SailbackType = new CreatureTemplate.Type("DownstreamSailback");
    AbstractCreature[] Sailbacks(Room room) => room.abstractRoom.creatures.Concat(room.abstractRoom.entitiesInDens.OfType<AbstractCreature>()).Where(c => c.creatureTemplate.type == SailbackType).ToArray();
    // Everything else stays home.
    void Alone(Room room, params AbstractCreature[] keep) { foreach (AbstractCreature c in room.abstractRoom.creatures.Concat(room.abstractRoom.entitiesInDens.OfType<AbstractCreature>()).ToArray()) if (!keep.Contains(c)) { c.remainInDenCounter = 100000; if (c.realizedCreature != null && !c.realizedCreature.dead) c.realizedCreature.Die(); } }

    // A sailback: it makes its rounds, he gets on it by himself from a ledge, it tires of him, it turns when he leans, and he can jump off.
    IEnumerator Sail(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature; Room room = p.room; IntVector2 safe = default;
        for (int x = 5; x < room.TileWidth - 5 && safe.x == 0; x++) for (int y = 2; y < room.TileHeight - 8; y++) if (room.GetTile(x, y - 1).Solid && Enumerable.Range(0, 4).All(i => !room.GetTile(x, y + i).Solid) && room.GetTile(x + 1, y - 1).Solid && room.GetTile(x - 1, y - 1).Solid) { safe = new IntVector2(x, y); break; }
        AbstractCreature[] all = Sailbacks(room); Say($"{all.Length} here, homes {string.Join(", ", game.world.spawners.OfType<World.SimpleSpawner>().Where(d => d.creatureType == SailbackType).Select(d => game.world.GetAbstractRoom(d.den).name + " x" + d.amount).ToArray())}");
        AbstractCreature real = all[0]; real.remainInDenCounter = 5; Put(p, safe.x, safe.y);
        for (int i = 0; i < 400 && real.realizedCreature?.room == null; i++) { Alone(room, real, p.abstractCreature); yield return null; }
        Creature s = real.realizedCreature; if (s?.room == null) { Say("NEVER CAME OUT"); yield break; }
        game.cameras[0].followAbstractCreature = real; Say("out: " + Flight(s));

        // Its rounds.
        string leg = ""; int passes = 0, rises = 0, slow = 0, hit = 0; float low = 9999f, high = 0f, fast = 0f;
        for (int i = 0; i < 4800; i++)
        {
            Alone(room, real, p.abstractCreature); p.stun = 0; yield return null;
            if (s.room != room) { Say($"LEFT THE ROOM after {i}"); yield break; }
            string now = Get2(s, "leg") + " " + Get2(s, "goal"); if (now != leg) { if (now.StartsWith("Pass")) passes++; if (now.StartsWith("Rise")) rises++; Say($"  {i / 40f:0.0} s: {Flight(s)}"); leg = now; }
            if (s.mainBodyChunk.vel.magnitude < 0.5f) slow++; if (s.mainBodyChunk.ContactPoint != default(IntVector2)) hit++;
            low = Mathf.Min(low, s.mainBodyChunk.pos.y); high = Mathf.Max(high, s.mainBodyChunk.pos.y); fast = Mathf.Max(fast, s.mainBodyChunk.vel.magnitude);
            if (i % 330 == 200) Shot("round" + i);
        }
        Say($"two minutes: {passes} passes, {rises} rises, still for {slow} steps, touching a wall for {hit}, between {low:0} and {high:0}, fastest {fast:0.0}");

        // He waits on the ledge it is coming to, and jumps when it is close. Real buttons only.
        bool On() => p.animation == Player.AnimationIndex.VineGrab && p.vinePos?.vine == s;
        int tries = 0; bool got = false; game.cameras[0].followAbstractCreature = p.abstractCreature;
        for (; tries < 8 && !got; tries++)
        {
            for (int i = 0; i < 4000 && Get2(s, "leg").ToString() != "Pass"; i++) yield return null;
            var goal = (IntVector2)Get2(s, "goal"); Put(p, goal.x, goal.y - 1); int waited = 0; keys = Keys();
            for (; waited < 1500 && Get2(s, "leg").ToString() == "Pass" && Mathf.Abs(s.mainBodyChunk.pos.x - p.mainBodyChunk.pos.x) > 45f; waited++) yield return null;
            Vector2 gap = s.mainBodyChunk.pos - p.mainBodyChunk.pos;
            for (int i = 0; i < 40 && !got; i++) { keys = Keys(0, i > 5 ? 1 : 0, jmp: i < 12); yield return null; got = On(); }
            Say($"try {tries + 1} at {goal}: waited {waited}, gap {gap}, on it {got}, he is {p.mainBodyChunk.pos} {p.bodyMode} {p.animation}, {Flight(s)}");
        }
        keys = Keys(); if (!got) { Say("NEVER GOT ON"); yield break; }
        float start = p.mainBodyChunk.pos.y, top = start; int rode = 0; bool shaken = false;
        for (; rode < 900 && On(); rode++)
        {
            yield return null; top = Mathf.Max(top, p.mainBodyChunk.pos.y); if (rode == 60 || rode == 200) Shot("ride" + rode);
            if (rode % 60 == 0) Say($"  {rode}: he is {p.mainBodyChunk.pos - s.mainBodyChunk.pos} and {p.bodyChunks[1].pos - s.mainBodyChunk.pos} from it, {Flight(s)}");
            if ((bool)Get(s, "Shuddering") && !shaken) { shaken = true; Shot("shudder"); Say($"  shudders after {rode}"); }
        }
        Shot("rolled"); Say($"off after {rode} steps, {(top - start) / 20f:0.0} tiles up at most, {Flight(s)}");
        for (int i = 0; i < 12; i++) yield return null; Shot("rolling");
        // Not again for a while.
        for (int i = 0; i < 40; i++) { foreach (BodyChunk c in p.bodyChunks) { c.HardSetPosition(s.mainBodyChunk.pos + new Vector2(0f, 14f)); c.vel = default; } keys = Keys(0, 1); yield return null; } Say($"straight back on: {On()}"); keys = Keys();

        void Mount() { foreach (BodyChunk c in p.bodyChunks) { c.HardSetPosition(s.mainBodyChunk.pos + new Vector2(0f, 12f)); c.vel = s.mainBodyChunk.vel; } }
        void Calm() { s.GetType().GetField("grudge", All).SetValue(s, 0); s.GetType().GetProperty("Tired", All).SetValue(s, 0, null); p.stun = 0; p.vineGrabDelay = 0; }
        foreach (int side in new[] { -1, 1 })
        {
            for (int i = 0; i < 6000 && !(Get2(s, "leg").ToString() == "Rise" && s.mainBodyChunk.pos.y > 700f); i++) { Alone(room, real, p.abstractCreature); if (i % 100 == 0) Put(p, safe.x, safe.y); yield return null; }
            Calm(); for (int i = 0; i < 30 && !On(); i++) { Mount(); keys = Keys(0, 1); yield return null; } keys = Keys();
            for (int i = 0; i < 25; i++) yield return null;
            string before = Flight(s); int took = 0; for (; took < 60 && On() && Get2(s, "leg").ToString() == "Rise"; took++) { keys = Keys(side); yield return null; } keys = Keys();
            float x0 = s.mainBodyChunk.pos.x; for (int i = 0; i < 50 && On(); i++) yield return null;
            Say($"leant {side} for {took}: on {On()}, went {s.mainBodyChunk.pos.x - x0:0} px\n    from {before}\n    to   {Flight(s)}");
            // And off, the ordinary way.
            keys = Keys(side, 0, jmp: true); yield return null; yield return null; Vector2 v = p.mainBodyChunk.vel; float y0 = p.mainBodyChunk.pos.y, up = y0; if (side == 1) Shot("jump"); for (int i = 0; i < 25; i++) { keys = Keys(side, 0, jmp: true); yield return null; up = Mathf.Max(up, p.mainBodyChunk.pos.y); } keys = Keys();
            Say($"jumped off: on {On()}, speed {v}, {(up - y0) / 20f:0.0} tiles up"); Put(p, safe.x, safe.y);
        }

        // From the ground, where it has to carry him to the bottom of the updraft first.
        if (startRoom.ToUpper() != "DEWL_A02") yield break;
        for (int turn = 0; turn < 2; turn++)
        {
            for (int i = 0; i < 9000 && !(Get2(s, "leg").ToString() == "Pass" && ((IntVector2)Get2(s, "goal")).y < 10 && s.mainBodyChunk.pos.y < 230f); i++) { Alone(room, real, p.abstractCreature); if (i % 100 == 0) Put(p, safe.x, safe.y); yield return null; }
            Calm(); for (int i = 0; i < 30 && !On(); i++) { Mount(); keys = Keys(0, 1); yield return null; } keys = Keys(); string from = Flight(s); float y1 = p.mainBodyChunk.pos.y, best = y1; int ticks = 0;
            for (; ticks < 500 && On(); ticks++) { yield return null; best = Mathf.Max(best, p.mainBodyChunk.pos.y); } Say($"from the ground: {ticks} steps, {(best - y1) / 20f:0.0} tiles up, he is {(p.dead ? "dead" : "alive")} {p.animation} {p.bodyMode} at {p.mainBodyChunk.pos}, stun {p.stun}, delay {p.vineGrabDelay}\n    from {from}\n    to   {Flight(s)}");
        }
    }

    // What the other scene leaves out: rocks, spears, the rain, and two of them at once.
    IEnumerator SailHit(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature; Room room = p.room; AbstractCreature[] all = Sailbacks(room); foreach (AbstractCreature a in all) a.remainInDenCounter = 5;
        void Hush() { p.stun = 0; Alone(room, all.Concat(new[] { p.abstractCreature }).ToArray()); }
        for (int i = 0; i < 800 && all.Any(a => a.realizedCreature?.room == null); i++) { Hush(); yield return null; }
        AbstractCreature real = all[0]; Creature s = real.realizedCreature; game.cameras[0].followAbstractCreature = real; Say($"{all.Count(a => a.realizedCreature?.room != null)} out of {all.Length}");
        for (int i = 0; i < 500; i++) { Hush(); yield return null; }

        // A thrown spear, from the side.
        PhysicalObject spear = Arm(p); int side = room.GetTile(s.mainBodyChunk.pos + new Vector2(90f, 0f)).Solid ? -1 : 1;
        for (int i = 0; i < 14; i++) { p.bodyChunks[0].HardSetPosition(s.mainBodyChunk.pos + new Vector2(side * 90f, 0f)); p.bodyChunks[1].HardSetPosition(p.bodyChunks[0].pos - new Vector2(0f, 16f)); foreach (var c in p.bodyChunks) c.vel = default; keys = Keys(-side, 0, thrw: i > 8); yield return null; }
        keys = Keys(); for (int i = 0; i < 8; i++) yield return null; Say($"spear {((Weapon)spear).mode}: {Flight(s)}"); Shot("hit");
        for (int i = 0; i < 160; i++) { Hush(); yield return null; if (i % 40 == 0) Say($"  {i}: {Flight(s)}"); }
        // Badly hurt ones go home by themselves, as the game's own do.
        ((HealthState)real.state).health = 1f; s.stun = 0; s.Violence(null, new Vector2(3f, 0f), s.mainBodyChunk, null, Creature.DamageType.Blunt, 0.01f, 45f); yield return null; Say("rock: " + Flight(s)); for (int i = 0; i < 120; i++) { Hush(); yield return null; } Say("then: " + Flight(s));

        if (all.Length > 1) { Creature other = all[1].realizedCreature; game.cameras[0].followAbstractCreature = all[1]; int hits = 0; while (!other.dead && hits < 6) { hits++; other.Violence(null, new Vector2(4f, 0f), other.mainBodyChunk, null, Creature.DamageType.Stab, 1f, 20f); yield return null; } Say($"the other died after {hits} stabs"); for (int i = 0; i < 25; i++) yield return null; Shot("falling"); for (int i = 0; i < 260; i++) { Hush(); yield return null; } Shot("dead"); Say($"it lies at {other.mainBodyChunk.pos}, room {other.room?.abstractRoom.name ?? "none"}, {Flight(other)}"); }

        game.cameras[0].followAbstractCreature = real; game.world.rainCycle.timer = game.world.rainCycle.cycleLength - 2300; int took = 0;
        for (; took < 2400 && !real.InDen; took++) { p.stun = 0; yield return null; if (took % 200 == 0 && s.room != null) Say($"  {took / 40} s: {Flight(s)}"); }
        Say($"rain: in den {real.InDen} at {real.Room.name} after {took / 40} s");
    }

    PhysicalObject Arm(Player p)
    {
        var made = new AbstractSpear(p.room.world, null, p.abstractCreature.pos, p.room.game.GetNewID(), false);
        p.room.abstractRoom.AddEntity(made); made.RealizeInRoom(); made.realizedObject.firstChunk.HardSetPosition(p.mainBodyChunk.pos); p.SlugcatGrab(made.realizedObject, 0);
        return made.realizedObject;
    }
}
