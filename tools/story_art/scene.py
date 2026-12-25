"""Turns painted pictures into the slideshows that SlugBase plays.
python tools/story_art/scene.py PAINTED_FOLDER"""
SONG="NA_19 - Halcyon Memories"
import json, os, sys
import numpy as np
from PIL import Image
from concurrent.futures import ProcessPoolExecutor
from scipy.ndimage import distance_transform_edt
MOD=os.path.join(os.path.dirname(os.path.abspath(__file__)),"../../mod")
# The game's screen is 1366 x 768. The pictures are made a little bigger, so the camera can move without showing an edge.
SW,SH=1366,768; PW,PH=1494,840; OX,OY=(SW-PW)//2,(SH-PH)//2
# How far away each layer is. The camera moves a layer by 80/300 of a point's distance, divided by this.
DEPTH={"sky":9,"stars":8.6,"glowfar":8,"far":7,"tower far":6.6,"spark":6.6,"cloud0":5.6,"glowback":4.2,"tower":4.4,"cloud1":3.8,"cloud2":2.9,"ledge":2.2,"lamp":2.2,"things":2.2,"forebear":2.2,"heir":2.2,"scarf":2.1,"glow":2.2,"front":1.25,"motes":1.6}
SPECIAL={"3 answer":{"forebear":4.4,"glow":4.4},"2 light":{"lamp":2.4,"glowback":2.5,"glow":2.4,"forebear":1.9,"scarf":1.9}}
# Seconds on screen, and where the camera goes, in the units of the game's own camera editor.
SHOTS={"1 arrival":(7.5,[(-160,-90),(140,45)]),"2 light":(6.5,[(-160,-35),(130,45)]),"3 answer":(8,[(-300,15),(300,45)]),"4 rest":(7.5,[(120,70),(-90,-70)]),"5 centuries later":(9.5,[(140,-80),(-160,85)])}
FADE=1.2; GAP=.5
def save(a):
    src,dst,flip=a; im=Image.open(src).convert("RGBA").resize((PW,PH),Image.LANCZOS)
    if flip: im=im.transpose(Image.FLIP_LEFT_RIGHT)
    b=np.asarray(im).copy(); solid=b[...,3]>40
    # A layer's colour has to go on a little past its edge, or the game blends it with black
    d,ii=distance_transform_edt(~solid,return_indices=True); near=(d>0)&(d<4); b[near,:3]=b[ii[0][near],ii[1][near],:3]; b[d>=4]=np.where(b[d>=4][:,3:]>2,b[d>=4],0)
    im=Image.fromarray(b,"RGBA"); box=im.getchannel("A").point(lambda v:255 if v>2 else 0).getbbox(); im=im.crop(box)
    if box==(0,0,PW,PH) and b[...,3].min()==255: im=im.convert("RGB")
    im.save(dst,optimize=True); return OX+box[0],OY+PH-box[3]
def build(src,show,folder,mirrored,pool):
    out=f"{MOD}/scenes/{folder}"; os.makedirs(out,exist_ok=True); t=.4; scenes=[]
    for p,(secs,path) in SHOTS.items():
        flip=p in mirrored; key=p.split(" ",1)[1]+(" east" if flip else ""); names=[f[:-4] for f in sorted(os.listdir(f"{src}/{p}")) if f.endswith(".png")]
        spots=list(pool.map(save,[(f"{src}/{p}/{n}.png",f"{out}/{key} - {n[3:]}.png",flip) for n in names]))
        flat=Image.open(f"{src}/{p}.png").convert("RGB").resize((SW,SH),Image.LANCZOS); (flat.transpose(Image.FLIP_LEFT_RIGHT) if flip else flat).save(f"{out}/{key} - flat.png",optimize=True)
        images=[{"name":f"{key} - flat","pos":[0,0],"flatmode":True}]+[{"name":f"{key} - {n[3:]}","pos":list(s),"depth":SPECIAL.get(p,{}).get(n[3:],DEPTH[n[3:]]),"shader":"Basic"} for n,s in zip(names,spots)]
        scenes.append({"name":f"{show}_{len(scenes)+1}","fade_in_start":round(t,2),"fade_in_end":round(t+FADE,2),"fade_out_start":round(t+secs,2),"camera_path":[[-x if flip else x,y] for x,y in path],"images":images}); t+=secs+FADE+GAP
    return {"id":show,"slideshow_folder":f"scenes/{folder}","next_process":"SlugcatSelect","scenes":scenes}
if __name__=="__main__":
    os.makedirs(f"{MOD}/slugbase/slideshows",exist_ok=True)
    with ProcessPoolExecutor(10) as pool:
        for side,mirrored in(("West",()),("East",("3 answer",))):
            show=build(sys.argv[1],f"Downstream_Lamp_{side}","story - lamp",mirrored,pool)
            show["music"]={"name":SONG,"fadein":2}
            json.dump(show,open(f"{MOD}/slugbase/slideshows/lamp_{side.lower()}.json","w"),indent="\t"); print(side,show["scenes"][-1]["fade_out_start"],"s")
