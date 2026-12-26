"""Turns painted pictures into the slideshows that SlugBase plays.
python tools/story_art/scene.py PAINTED_FOLDER lamp|ending|forebear|heir"""
import json, os, sys
import numpy as np
from PIL import Image
from concurrent.futures import ProcessPoolExecutor
from scipy.ndimage import distance_transform_edt
MOD=os.path.join(os.path.dirname(os.path.abspath(__file__)),"../../mod")
# The game's screen is 1366 x 768. The pictures are made a little bigger, so the camera can move without showing an edge.
SW,SH=1366,768; PW,PH=1494,840; OX,OY=(SW-PW)//2,(SH-PH)//2
# How far away each layer is. The camera moves a layer by 80/300 of a point's distance, divided by this.
DEPTH={"sky":9,"stars":8.6,"glowfar":8,"far":7,"tower far":6.6,"spark":6.6,"cloud0":5.6,"glowback":4.2,"tower":4.4,"cloud1":3.8,"cloud2":2.9,"front":1.25,"shade":4,"motes":1.6,"rain":1.5,"wind":1.6,"rushing":1.6}
NEAR=2.2
SPECIAL={"3 answer":{"forebear":4.4,"glow":4.4},"2 light":{"lamp":2.4,"glowback":2.5,"glow":2.4,"forebear":1.9,},
 "1 found":{"sky":6,"patches":5.9,"patchglow":5.9,"sides":3.4},"2 scarf":{"sky":5,"halo":4.6},
 "3 the way":{"cloud0":6.4,"walls far":5.6,**{n:4.6 for n in("walls","caves","earth","way","wayglow")},"cloud1":4.2},"4 letting go":{"rising":3},
 "1 home":{"mist far":6,"bowls":4.6,"falls":4.6,"mist":3.6},"2 the flood":{"far":6,"water far":4.5,"rain far":4,"rope":2.6,"forebear":2.6,"water":2.4,"banks":2,"water near":1.6},
 "3 under":{"beams":6,"far":5,"forebear":2.6,"front":1.4},"4 the heaps":{"far":6,"wall":3.6,"mist":3.2},"5 up":{"cloud0":6.4,"walls far":5,"cloud1":4.2,"walls":3,"mist":2.6},
 "1 the quarters":{"window":5,"bunks":4.2,**{n:3.6 for n in("hooks","lanterns","glowback","glow")},"floor":3},"2 the painting":{"sky":5,"painting":4.98,"heir":2.4,"lantern":2.4,"glow":2.4},"4 down":{"sides":2.6,"swallow":1.7}}
# These never stop moving, so each is made of tiles, and StoryScenes puts it back by one tile whenever it has moved that far. Rain leans, so its upper tile is further right.
LEAN=140
# For each show: its song, its folder, what comes after it, which pictures are mirrored for the east, and each picture's seconds on screen and camera path,
# in the units of the game's own camera editor.
SHOWS={
 "lamp":dict(id="Lamp",song="NA_19 - Halcyon Memories",after="SlugcatSelect",mirrored=("3 answer",),shots={"1 arrival":(7.5,[(-160,-90),(140,45)]),"2 light":(6.5,[(-160,-35),(130,45)]),"3 answer":(8,[(-300,15),(300,45)]),"4 rest":(7.5,[(120,70),(-90,-70)]),"5 centuries later":(9.5,[(140,-80),(-160,85)])}),
 "ending":dict(id="Ending",song="RW_Outro_Theme",after="Credits",mirrored=("3 the way",),shots={"1 found":(8,[(0,100),(0,-90)]),"2 scarf":(8,[(-110,-20),(110,30)]),"3 the way":(9,[(-60,110),(60,-110)]),"4 letting go":(8,[(0,-90),(0,100)]),"5 the lamp":(10,[(150,-70),(-150,80)])}),
 "forebear":dict(id="Opening_Forebear",song="RW_Intro_Theme",after="Game",mirrored=(),shots={"1 home":(8,[(-140,30),(130,-20)]),"2 the flood":(6.5,[(150,40),(-140,-40)]),"3 under":(7.5,[(0,150),(0,-150)]),"4 the heaps":(7.5,[(140,50),(-130,-30)]),"5 up":(9,[(0,-150),(0,160)])}),
 "heir":dict(id="Opening_Heir",song="NA_30 - Distance",after="Game",mirrored=(),shots={"1 the quarters":(8,[(-150,60),(100,-60)]),"2 the painting":(8,[(-150,-40),(140,50)]),"3 the edge":(7.5,[(-160,0),(150,0)]),"4 down":(7,[(0,150),(0,-150)])}),
}
FADE=1.2; GAP=.5
def save(a):
    src,dst,flip=a; im=Image.open(src).convert("RGBA").resize((PW,PH),Image.LANCZOS)
    if flip: im=im.transpose(Image.FLIP_LEFT_RIGHT)
    b=np.asarray(im).copy(); solid=b[...,3]>40
    # A layer's colour has to go on a little past its edge, or the game blends it with black
    d,ii=distance_transform_edt(~solid,return_indices=True); near=(d>0)&(d<4); b[near,:3]=b[ii[0][near],ii[1][near],:3]; b[d>=4]=np.where(b[d>=4][:,3:]>2,b[d>=4],0)
    layer=os.path.basename(src)[3:-4]
    if layer in("rain","rain far"): wide=np.hstack([b,b[:,:LEAN]]); Image.fromarray(np.vstack([np.roll(b,LEAN,1)[:,np.arange(PW+LEAN)%PW],wide]),"RGBA").save(dst,optimize=True); return OX,OY
    if layer=="rushing": Image.fromarray(np.vstack([b,b]),"RGBA").save(dst,optimize=True); return OX,OY-PH
    if layer=="wind": Image.fromarray(np.hstack([b,b]),"RGBA").save(dst,optimize=True); return OX-PW,OY
    im=Image.fromarray(b,"RGBA"); box=im.getchannel("A").point(lambda v:255 if v>2 else 0).getbbox(); im=im.crop(box)
    if box==(0,0,PW,PH) and b[...,3].min()==255: im=im.convert("RGB")
    im.save(dst,optimize=True); return OX+box[0],OY+PH-box[3]
def build(src,s,show,folder,mirrored,pool):
    out=f"{MOD}/scenes/{folder}"; os.makedirs(out,exist_ok=True); t=.4; scenes=[]; files=set()
    for p,(secs,path) in s["shots"].items():
        flip=p in mirrored; key=p.split(" ",1)[1]+(" east" if flip else ""); names=[f[:-4] for f in sorted(os.listdir(f"{src}/{p}")) if f.endswith(".png")]
        spots=list(pool.map(save,[(f"{src}/{p}/{n}.png",f"{out}/{key} - {n[3:]}.png",flip) for n in names])); files|={f"{key} - {n[3:]}.png" for n in names}|{f"{key} - flat.png"}
        flat=Image.open(f"{src}/{p}.png").convert("RGB").resize((SW,SH),Image.LANCZOS); (flat.transpose(Image.FLIP_LEFT_RIGHT) if flip else flat).save(f"{out}/{key} - flat.png",optimize=True)
        images=[{"name":f"{key} - flat","pos":[0,0],"flatmode":True}]+[{"name":f"{key} - {n[3:]}","pos":list(q),"depth":SPECIAL.get(p,{}).get(n[3:],DEPTH.get(n[3:],NEAR)),"shader":"Basic"} for n,q in zip(names,spots)]
        scenes.append({"name":f"{show}_{len(scenes)+1}","fade_in_start":round(t,2),"fade_in_end":round(t+FADE,2),"fade_out_start":round(t+secs,2),"camera_path":[[-x if flip else x,y] for x,y in path],"images":images}); t+=secs+FADE+GAP
    return {"id":show,"slideshow_folder":f"scenes/{folder}","next_process":s["after"],"scenes":scenes,"music":{"name":s["song"],"fadein":2}},files
if __name__=="__main__":
    name=sys.argv[2]; s=SHOWS[name]; folder=f"story - {name}"; os.makedirs(f"{MOD}/slugbase/slideshows",exist_ok=True); used=set()
    with ProcessPoolExecutor(10) as pool:
        for side,mirrored in((("West",()),("East",s["mirrored"])) if s["mirrored"] else (("",()),)):
            show,files=build(sys.argv[1],s,f"Downstream_{s['id']}"+(f"_{side}" if side else ""),folder,mirrored,pool); used|=files
            json.dump(show,open(f"{MOD}/slugbase/slideshows/{name}{'_' if side else ''}{side.lower()}.json","w"),indent="\t"); print(name,side,show["scenes"][-1]["fade_out_start"],"s",len(files),"files")
    # Pictures from an older version of this scene
    for f in set(os.listdir(f"{MOD}/scenes/{folder}"))-used: os.remove(f"{MOD}/scenes/{folder}/{f}"); print("removed",f)
