"""Works out the routes creatures can take through each room, with the game itself, and writes them into the rooms.
Usage, from the project folder with the game closed: python tools/bake_rooms.py <steamapps folder> <work folder> [all | room ...]
With no rooms it does the ones that need it, which is any whose walls or water changed since last time. Use "all" after moving the great sluice's gate or the deep gate, which it can't notice.
Build first: dotnet build src/Downstream.csproj -p:SteamApps=<steamapps folder>, then the same for tools/playtest
"""
import glob,os,re,shutil,sys
root=os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","mod","world"); waters=os.path.join(root,"downstream-water")
def lines(path): return open(path,encoding="utf-8",newline="").read().replace("\r\n","\n").split("\n")
def finished(l): return len(l)>11 and l[9].split("|")[0]=="20" and l[10]!=""
def rooms():
    """Every room file, with its own water level and the others the sluice can give it. The flooded one comes last."""
    found={}
    for path in sorted(glob.glob(root+"/*-rooms/*.txt")+glob.glob(root+"/gates/*.txt")):
        if "_settings" in path: continue
        name=os.path.basename(path)[:-4]; own=int(lines(path)[1].split("|")[1]); settings=path[:-4]+"_settings.txt"
        m=re.search(r"DownstreamSluiceWater><0><0><(-?\d+)~(-?\d+)",open(settings).read()) if os.path.exists(settings) else None
        levels=[max(-1,int(v)) for v in m.groups()] if m else []
        found[name]=(path,own,sorted(set(levels)-{own}),levels[1] if m else None)
    return found
def water(name,level): return os.path.join(waters,f"{name}_{'dry' if level<0 else level}.txt")
def missing(name,path,own,others):
    """The levels this room has no routes for, or only ones from before it was changed."""
    room=lines(path); need=[] if finished(room) else [own]
    for level in others:
        l=lines(water(name,level)) if os.path.exists(water(name,level)) else []
        if not finished(l) or l[11]!=room[11] or l[1].split("|")[0]!=room[1].split("|")[0] or int(l[1].split("|")[1])!=level: need.append(level)
    return need
if __name__=="__main__":
    sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),"playtest")); import run
    out=os.path.abspath(sys.argv[2]); os.makedirs(out,exist_ok=True); asked=[r.lower() for r in sys.argv[3:]]; every=rooms(); jobs=[]
    if unknown:=set(asked)-{"all"}-set(every): sys.exit(f"No such room: {', '.join(unknown)}")
    for name,(path,own,others,flooded) in every.items():
        if asked and "all" not in asked and name not in asked: continue
        for level in [own,*others] if asked else missing(name,path,own,others):
            target=path if level==own else water(name,level)
            jobs.append((name,level,bool(re.search(r"_s\d",name)),name.startswith("gate_"),level==flooded,target,os.path.join(out,"baked",os.path.basename(target))))
    if not jobs: sys.exit("Every room has its routes already.")
    shutil.rmtree(os.path.join(out,"baked"),ignore_errors=True)
    open(os.path.join(out,"jobs.txt"),"w").write("\n".join("|".join([n,str(v),str(int(s)),str(int(g)),str(int(o)),b]) for n,v,s,g,o,_,b in jobs))
    if os.path.exists(os.path.join(out,"bake.txt")): os.remove(os.path.join(out,"bake.txt"))
    before=run.prints(); run.play("bake",out,limit=1800)
    after=run.prints(); changed=[p for p in set(before)|set(after) if before.get(p)!=after.get(p)]
    # Nothing goes into the project unless all of it worked.
    for name,level,*_,target,baked in jobs:
        l=lines(baked) if os.path.exists(baked) else []; room=lines(every[name][0])
        if not finished(l) or l[11]!=room[11] or int(l[1].split("|")[1])!=level: sys.exit(f"{name} at {level} failed. Nothing was changed. See {out}")
    os.makedirs(waters,exist_ok=True)
    for *_,target,baked in jobs: shutil.copyfile(baked,target)
    print(f"{len(jobs)} written. Save files changed: {changed or 'none'}")
