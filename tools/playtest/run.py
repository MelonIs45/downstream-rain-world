"""Plays short scripted scenes in the real game, with all saving blocked, and writes down what happens.
Usage, from the project folder with the game closed: python tools/playtest/run.py <steamapps folder> <output folder> <scene> ...
Scenes: forebear (cling resin), heir and heireast (rimecoat), look@ROOM (resin lying in that room), and hear@ROOM or heirhear@ROOM (background sounds and danger music, muted). Each takes about a minute.
Build first: dotnet build tools/playtest -p:SteamApps=<steamapps folder>
"""
import hashlib,os,re,shutil,subprocess,sys,tempfile,time
S=os.path.dirname(os.path.abspath(__file__)); game=os.path.join(sys.argv[1],r"common\Rain World")
mod=os.path.abspath("mod"); saves=os.path.join(os.environ["USERPROFILE"],r"AppData\LocalLow\Videocult\Rain World")
def running(): return "RainWorld.exe" in subprocess.run(["tasklist","/FI","IMAGENAME eq RainWorld.exe"],capture_output=True,text=True).stdout
def prints():
    r={}
    for d,_,fs in os.walk(saves):
        for f in fs:
            p=os.path.join(d,f)
            try: r[p]=hashlib.sha1(open(p,"rb").read()).hexdigest()
            except OSError as e: r[p]=str(e)
    return r
def play(scene,out,limit=150):
    if running(): sys.exit("Rain World is open. Nothing was started.")
    listed=os.path.join(game,r"RainWorld_Data\StreamingAssets\enabledMods.txt"); before=open(listed,"rb").read(); process=None
    with tempfile.TemporaryDirectory(prefix="downstream-playtest-") as t:
        for n,dll in (("test",os.path.join(S,r"bin\Debug\PlayTest.dll")),("dev",os.path.join(mod,r"plugins\Downstream.dll"))):
            os.makedirs(os.path.join(t,n,"plugins")); shutil.copy(dll,os.path.join(t,n,"plugins"))
        # The game writes what it works out about each room back into the room's file, so give it a copy.
        shutil.copytree(os.path.join(mod,"world"),os.path.join(t,"rooms","world"))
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
    assert open(listed,"rb").read()==before
    scene=scene.split("@")[0]
    log=os.path.join(game,r"BepInEx\LogOutput.log"); shutil.copy(log,os.path.join(out,scene+".log"))
    f=os.path.join(out,scene+".txt"); print(open(f).read() if os.path.exists(f) else "nothing was written; see the log")
if __name__=="__main__":
    out=os.path.abspath(sys.argv[2]); os.makedirs(out,exist_ok=True); a=prints()
    for scene in sys.argv[3:]:
        for f in []:
            if f.startswith(scene.split("@")[0]) : os.remove(os.path.join(out,f))
        t=time.time(); play(scene,out); print(f"-- {scene}: {time.time()-t:.0f} s")
    b=prints(); print("save files changed:",[os.path.relpath(p,saves) for p in set(a)|set(b) if a.get(p)!=b.get(p)] or "none")
