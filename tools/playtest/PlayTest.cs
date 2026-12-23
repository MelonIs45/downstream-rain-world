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
        startRoom = Environment.GetEnvironmentVariable("PLAYTEST_ROOM") ?? (scene == "forebear" ? "DGUT_A09" : "DMID_B01");
        Application.runInBackground = true;
        On.RainWorld.Start += RainWorld_Start;
    }

    void Say(string s) { Logger.LogInfo(s); File.AppendAllText(Path.Combine(output, scene + ".txt"), s + "\n"); }

    void RainWorld_Start(On.RainWorld.orig_Start orig, RainWorld self)
    {
        On.PlayerProgression.SaveToDisk += (_, _, _, _, _) => true;
        On.PlayerProgression.CreateCopyOfSaves += (_, _) => { };
        On.PlayerProgression.CreateCopyOfSaves_bool += (_, _, _) => { };
        On.PlayerProgression.BackUpSave += (_, _, _) => { };
        On.PlayerProgression.DeleteSaveFile += (_, _) => { };
        On.PlayerProgression.RecreateSaveFile += (_, _) => { };
        On.Options.Save += (_, _) => { };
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
            return p.currentSaveState;
        };
        // Rooms and their settings come from the project, not from the installed copy.
        string project = Environment.GetEnvironmentVariable("PLAYTEST_MOD");
        On.AssetManager.ResolveFilePath_string_bool_bool += (o, path, merged, console) =>
        {
            string mine = Path.Combine(project, path.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar));
            return path.StartsWith("world", StringComparison.OrdinalIgnoreCase) && File.Exists(mine) ? mine : o(path, merged, console);
        };
        On.SaveState.GetSaveStateDenToUse += (o, s) => startRoom;
        On.RainWorldGame.ctor += Game_ctor;
        On.RainWorldGame.Update += Game_Update;
        On.RainWorldGame.RawUpdate += (o, s, dt) => { s.myTimeStacker += 2f; o(s, dt); };
        if (scene.EndsWith("hear")) On.RainWorld.Update += (o, s) => { AudioListener.volume = 0f; o(s); };
        On.RWInput.PlayerInput_int += (o, n) => keys;
        orig(self);
    }

    void Game_ctor(On.RainWorldGame.orig_ctor orig, RainWorldGame self, ProcessManager manager)
    {
        mod = Chainloader.PluginInfos["ryan.downstream"].Instance.GetType().Assembly;
        who = new SlugcatStats.Name(scene.StartsWith("heir") ? "DownstreamHeir" : "DownstreamForebear");
        manager.rainWorld.progression.miscProgressionData.currentlySelectedSinglePlayerSlugcat = who;
        if (scene.StartsWith("heir")) Plant(manager.rainWorld);
        orig(self, manager);
        Say($"hypothermia {ModManager.HypothermiaModule}, msc {ModManager.MSC}, watcher {ModManager.Watcher}, mmf {ModManager.MMF}, version {Chainloader.PluginInfos["ryan.downstream"].Metadata.Version}, playing {self.StoryCharacter}, timeline {self.TimelinePoint}");
        script = scene == "forebear" ? Forebear(self) : scene.EndsWith("hear") ? Hear(self) : scene.StartsWith("heir") ? Heir(self) : Look(self);
    }

    Type T(string name) => mod.GetType("Downstream." + name, true);

    // A finished Forebear who went west or east and used resin in two places.
    void Plant(RainWorld rainWorld)
    {
        object history = Activator.CreateInstance(T("History.ForebearHistory"), true);
        T("History.ForebearHistory").GetField("Tower", All).SetValue(history, Enum.ToObject(T("History.Tower"), scene == "heireast" ? 1 : 0));
        T("History.ForebearHistory").GetMethod("AddResin", All).Invoke(history, new object[] { "DMID_B01", 4, 19, -1 });
        var data = SlugBase.SaveData.SaveDataExtension.GetSlugBaseData(rainWorld.progression.miscProgressionData);
        typeof(SlugBase.SaveData.SlugBaseSaveData).GetMethod("Set").MakeGenericMethod(history.GetType()).Invoke(data, new[] { (string)T("History.HistoryStore").GetField("LockedKey", All).GetRawConstantValue(), history });
    }

    void Game_Update(On.RainWorldGame.orig_Update orig, RainWorldGame self)
    {
        try { orig(self); } catch (Exception e) { Say("GAME ERROR " + e); }
        if (script == null) return;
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
        for (int i = 0; i < 60; i++) yield return 0;
    }

    IEnumerator Forebear(RainWorldGame game)
    {
        foreach (int _ in Ready(game)) yield return null;
        var p = (Player)game.Players[0].realizedCreature;
        Say($"in {p.room.abstractRoom.name}, gravity {p.gravity}");
        Put(p, 57, 40);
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
            Put(p, 57, 40); keys = Keys();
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

        // Climbing: grip, then leap while pushing at the wall, to get over the 6 tile wall into the opening at 45.
        Put(p, 57, 40); keys = Keys(); PhysicalObject second = Give(p, "DownstreamClingResin");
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

    // Where the room's own resin ends up, and what it looks like there.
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
}
