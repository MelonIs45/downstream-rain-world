"""Plays short scripted scenes in the real game, with all saving blocked, and writes down what happens.
Usage, from the project folder with the game closed: python tools/playtest/run.py <steamapps folder> <output folder> <scene> ...
Scenes: forebear (cling resin), lamp@DSPR_T01, lampleave@DSPR_T01 and lampdie@DSPR_T01 (light the lamp, then watch, walk off or die), lamphear@DSPR_T01 (its scene with music) and lampskip@DSPR_T01 (its scene skipped), drift@ROOM (the drift cell lying in that room, or a new one), heir and heireast (rimecoat), look@ROOM (resin lying in that room), view@ROOM, heirview@ROOM, heireastview@ROOM or heirruinview@ROOM (after a Forebear the scavengers hated) (a picture of each screen of that room, and of a Miros bird if it is meant to have them), hear@ROOM or heirhear@ROOM (background sounds and danger music, muted), arrivehear@ROOM (the song as that region's name appears, muted), paths and heirpaths (loads every room at every water level and checks the creatures' routes fit), screens@ROOM (how soon the picture follows the player from screen to screen, or oldscreens@ROOM without our fix for that; screens@ROOM+ROOM+ROOM does several rooms of one region in one go), and swim@ROOM or heirswim@ROOM (a leech and a lizard in that room with the sluice open). Each takes about a minute.
walker@ROOM or heirwalker@ROOM watches the linewalker that lives in that room, and gets on its line and its rope.
sail@ROOM or heirsail@ROOM watches the sailback that lives in that room, and rides it. sailhit@ROOM hits it, and sends it home for the rain.
eel@DSLU_G04 waits for the Leviathan, over its pool and then in it.
timer@ROOM or heirtimer@ROOM shows how the cycle timer is drawn there.
heirleap@DCAN_C01 measures his running jump, hungry and full. heirgaps@DCAN_B01 tries the long jumps in the Canopy the same way.
heirending@DROT_E01 or heireastending@DROT_E01 falls down the last room, meets the Forebear, and watches the ending as far as the credits.
forebearopening and heiropening watch that slugcat's opening, up to waking in a room. Add hear to any of these four to check the music instead, muted.
menu is the campaign menu with both slugcats as new campaigns, and heirmenu the same with saves that have the mark and the glow. flatmenu is the same as menu, with the game set to flat pictures. ascendedheirmenu and flatascendedheirmenu show the Heir and the Monk after their endings.
bake is for tools/bake_rooms.py.
Build first: dotnet build tools/playtest -p:SteamApps=<steamapps folder>
"""
import hashlib,os,re,shutil,subprocess,sys,tempfile,time
S=os.path.dirname(os.path.abspath(__file__)); game=os.path.join(sys.argv[1],r"common\Rain World")
mod=os.path.abspath("mod"); saves=os.path.join(os.environ["USERPROFILE"],r"AppData\LocalLow\Videocult\Rain World")
def running(name="RainWorld.exe"): return name.lower() in subprocess.run(["tasklist","/FI","IMAGENAME eq "+name],capture_output=True,text=True).stdout.lower()
def prints():
    r={}
    for d,_,fs in os.walk(saves):
        for f in fs:
            p=os.path.join(d,f)
            try: r[p]=hashlib.sha1(open(p,"rb").read()).hexdigest()
            except OSError as e: r[p]=str(e)
    return r
def play(scene,out,limit=300):
    if running(): sys.exit("Rain World is open. Nothing was started.")
    if not running("steam.exe"): sys.exit("Steam is closed, so the game would not see SlugBase or the other Workshop mods. Nothing was started.")
    listed=os.path.join(game,r"RainWorld_Data\StreamingAssets\enabledMods.txt"); before=open(listed,"rb").read(); process=None
    with tempfile.TemporaryDirectory(prefix="downstream-playtest-") as t:
        for n,dll in (("test",os.path.join(S,r"bin\Debug\PlayTest.dll")),("dev",os.path.join(mod,r"plugins\Downstream.dll"))):
            os.makedirs(os.path.join(t,n,"plugins")); shutil.copy(dll,os.path.join(t,n,"plugins"))
        # The game writes what it works out about each room back into the room's file, so give it a copy.
        for folder in ("world","decals","palettes","slugbase","scenes","illustrations"): shutil.copytree(os.path.join(mod,folder),os.path.join(t,"rooms",folder))
        # Without Steam running, the game can't see Workshop mods. It then rebuilds its merged files without them, and without our regions. So those are put back afterwards, and the regions are listed here.
        merged=os.path.join(game,r"RainWorld_Data\StreamingAssets\mergedmods"); kept=os.path.join(t,"merged")
        if os.path.isdir(merged): shutil.copytree(merged,kept)
        base=next(f for f in (os.path.join(merged,r"world\regions.txt"),os.path.join(game,r"RainWorld_Data\StreamingAssets\world\regions.txt")) if os.path.exists(f))
        listing=open(base).read().split(); listing+=[l[5:] for l in open(os.path.join(mod,r"modify\world\regions.txt")).read().split() if l[5:] not in listing]
        open(os.path.join(t,r"rooms\world\regions.txt"),"w").write("\n".join(listing))
        lines=before.decode().splitlines(); assert "downstream" in lines
        lines=[("[WORKSHOP]"+os.path.join(t,"dev")) if l=="downstream" else l for l in lines]+["[WORKSHOP]"+os.path.join(t,"test")]
        try:
            open(listed,"wb").write("\r\n".join(lines).encode())
            process=subprocess.Popen([os.path.join(game,"RainWorld.exe"),"-screen-fullscreen","0"],cwd=game,env={**os.environ,"PLAYTEST_MOD":os.path.join(t,"rooms"),"PLAYTEST":scene.split("@")[0],**({"PLAYTEST_ROOM":scene.split("@")[1]} if "@" in scene else {}),"PLAYTEST_OUT":out})
            end=time.time()+limit
            while process.poll() is None and time.time()<end: time.sleep(0.5)
            if process.poll() is None: print("took too long, so it was closed")
        finally:
            if process and process.poll() is None: process.kill(); process.wait()
            open(listed,"wb").write(before)
            if os.path.isdir(kept): shutil.rmtree(merged,ignore_errors=True); shutil.copytree(kept,merged,dirs_exist_ok=True)
    assert open(listed,"rb").read()==before
    scene=scene.split("@")[0]
    log=os.path.join(game,r"BepInEx\LogOutput.log"); shutil.copy(log,os.path.join(out,scene+".log"))
    f=os.path.join(out,scene+".txt"); print(open(f).read() if os.path.exists(f) else "nothing was written; see the log")
if __name__=="__main__":
    out=os.path.abspath(sys.argv[2]); os.makedirs(out,exist_ok=True); a=prints()
    for scene in sys.argv[3:]:
        f=os.path.join(out,scene.split("@")[0]+".txt")
        if os.path.exists(f): os.remove(f)
        t=time.time(); play(scene,out,300*(1+scene.count("+"))); print(f"-- {scene}: {time.time()-t:.0f} s")
    b=prints(); print("save files changed:",[os.path.relpath(p,saves) for p in set(a)|set(b) if a.get(p)!=b.get(p)] or "none")
