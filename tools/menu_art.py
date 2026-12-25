"""Cuts the campaign menu pictures in tools/menu-art into layers the menu can shift against each other, and writes the scene files.
Usage, from the project folder: python tools/menu_art.py
The game's own pictures have a circle about 435 pixels wide, higher than the middle of the screen, so these are shrunk and moved to match."""
import json,os
import numpy as np
from PIL import Image,ImageDraw,ImageFilter
from scipy import ndimage as nd
MID=(832,465); RADIUS=345            # the circle in the pictures
SCALE=0.644; AT=(683,455)            # its size and middle on the game's 1366 x 768 screen, measured from the bottom left
HERE="tools/menu-art"

def poly(points,shape):
    i=Image.new("L",shape[::-1]); ImageDraw.Draw(i).polygon(points,fill=255); return np.asarray(i)>0
def snap(points,a,slack=5):
    """An outline drawn by hand, moved to the nearest edge in the picture."""
    m=poly(points,a.shape[:2]); g=sum(nd.gaussian_gradient_magnitude(a[...,c],1.0) for c in range(3)); g=np.clip(g*4,0,255).astype(np.uint8)
    marks=np.zeros(m.shape,np.int16); marks[nd.binary_erosion(m,iterations=slack)]=1; marks[~nd.binary_dilation(m,iterations=slack)]=2
    return nd.watershed_ift(g,marks)==1
def tidy(m,least=60):
    n,k=nd.label(m); size=nd.sum(m,n,range(1,k+1)); return nd.binary_fill_holes(np.isin(n,1+np.where(size>=least)[0]))
def soft(m,r=0.8): return np.clip(nd.gaussian_filter(m.astype(float),r)*1.0,0,1)
def fill(a,hole):
    """Guesses what is behind something, from the closest colours round it."""
    out=a.copy(); todo=hole.copy(); known=(~hole).astype(float)
    for r in (2,4,8,16,32,64,128):
        w=nd.gaussian_filter(known,r); c=np.stack([nd.gaussian_filter(a[...,i]*known,r) for i in range(3)],-1)/np.maximum(w,1e-6)[...,None]
        ok=todo&(w>0.12); out[ok]=c[ok]; todo&=~ok
        if not todo.any(): break
    out[todo]=c[todo]; return out
def spread(a,m):
    """Carries a layer's own colours past its edge, so nothing of what was behind it shows there."""
    core=nd.binary_erosion(m,iterations=2)|(m&~nd.binary_dilation(nd.binary_erosion(m,iterations=2),iterations=4))
    i=nd.distance_transform_edt(~core,return_distances=False,return_indices=True); b=a.copy(); edge=nd.binary_dilation(m,iterations=4)&~core; b[edge]=a[i[0][edge],i[1][edge]]; return b

def heir(a):
    lum=a.mean(2); R,G,B=a[...,0],a[...,1],a[...,2]
    body=poly([(725,315),(775,262),(815,262),(870,295),(850,330),(838,400),(850,500),(905,560),(945,640),(925,700),(905,695),(880,650),(830,610),(775,510),(735,505),(725,400)],lum.shape)
    pole=poly([(722,120),(746,120),(766,694),(746,694)],lum.shape)
    y,x=np.mgrid[:lum.shape[0],:lum.shape[1]]
    cat=tidy((body&((G-B>28)|(lum<82)))|(pole&(lum<np.where(y>640,112,82))),2000)     # the pole fades into the clouds
    cat&=~nd.binary_opening((lum>140)&(G-B<28),iterations=1)     # the sky between him and the pole
    ruin=tidy(poly([(930,370),(1000,330),(1000,225),(1100,225),(1200,330),(1200,560),(1120,545),(1100,650),(1062,655),(1040,610),(1000,515),(930,440)],lum.shape)&(lum<78),40)
    front=poly([(480,830),(480,700),(560,742),(600,722),(622,706),(645,692),(668,683),(690,679),(712,681),(730,689),(750,695),(772,702),(790,711),(806,700),(830,697),(858,700),(880,705),(892,722),(908,740),(925,748),(945,738),(975,727),(1000,712),(1030,690),(1058,668),(1075,650),(1092,632),(1090,600),(1105,575),(1130,553),(1200,540),(1200,830)],lum.shape)
    return [("ruins",ruin,3.1,0.8),("heir",cat,2.7,0.8),("clouds",front,2.1,2.5)]
def forebear(a):
    lum=a.mean(2)
    cat=snap([(697,655),(706,560),(706,530),(706,503),(712,497),(711,450),(724,422),(729,395),(742,376),(752,380),(750,410),(770,411),(784,416),(806,396),(823,390),(822,404),(800,432),(798,478),(803,502),(804,512),(830,555),(870,597),(925,625),(965,634),(1020,628),(1055,608),(1070,585),(1069,555),(1081,570),(1084,595),(1070,630),(1045,665),(1010,690),(965,705),(700,720)],a)
    grass=snap([(490,830),(505,640),(530,540),(548,560),(562,592),(563,545),(585,489),(587,535),(595,540),(597,590),(622,521),(626,555),(630,575),(641,555),(642,572),(677,533),(670,575),(689,575),(682,600),(690,612),(690,625),(700,655),(716,650),(717,668),(763,616),(757,660),(773,652),(772,680),(795,657),(790,680),(812,655),(838,608),(834,670),(858,646),(850,690),(893,650),(884,690),(912,683),(925,668),(926,695),(950,682),(948,700),(993,668),(990,695),(1030,690),(1067,648),(1060,672),(1100,602),(1117,592),(1106,625),(1200,560),(1200,830)],a,4)
    dark=nd.grey_closing(lum,size=(1,27)); dark=np.maximum(dark,nd.grey_closing(lum,size=(27,1)))-lum
    y,x=np.mgrid[:lum.shape[0],:lum.shape[1]]; r=np.hypot(x-MID[0],y-MID[1])
    vines=tidy((dark>17)&(y<470)&(r<335)&~nd.binary_dilation(cat,iterations=8),120)
    return [("vines",vines,3.1,0.8),("forebear",cat&~grass,2.7,0.8),("grass",grass,2.1,0.8)]

def build(name,layers,mark,glow):
    a=np.asarray(Image.open(f"{HERE}/{name}.webp").convert("RGB")).astype(float); h,w=a.shape[:2]
    out=f"mod/scenes/slugcat - {name}"; os.makedirs(out,exist_ok=True); os.makedirs("mod/slugbase/scenes",exist_ok=True)
    y,x=np.mgrid[:h,:w]; r=np.hypot(x-MID[0],y-MID[1]); rim=np.clip((RADIUS+30-r)/25,0,1)
    cut=layers(a); hole=np.zeros((h,w),bool); done=[]
    for i,(n,m,d,s) in enumerate(cut):
        over=np.zeros((h,w),bool)
        for _,o,_,_ in cut[i+1:]: over|=o
        # What a nearer layer hides of this one is guessed too, a little way in.
        near=over&nd.binary_dilation(m,iterations=14); see=m&~over
        c=spread(a,see); part=see|(near&nd.binary_dilation(see,iterations=14)) if see.any() else m
        done.append((n,fill(c,over|~nd.binary_dilation(see,iterations=4)),soft(part,s),d)); hole|=m
    # The circle's own dark edge, for the parts of it that are guessed.
    gone=nd.binary_dilation(hole,iterations=6); shade=np.clip((RADIUS-3-r)/55,0,1)[...,None]
    back=np.where(gone[...,None],fill(a,gone|(r>300)&(a.mean(2)<60))*shade,a); done.insert(0,("background",back,np.ones((h,w)),3.6))
    size=(round(w*SCALE),round(h*SCALE)); left=AT[0]-MID[0]*SCALE; low=AT[1]-(h-MID[1])*SCALE; images=[]; flat=Image.new("RGB",(1366,768))
    ox,oy=round(left),round(low)
    whole=Image.fromarray(np.dstack([a,rim*255]).astype(np.uint8),"RGBA").resize(size,Image.LANCZOS); flat.paste(whole,(ox,768-oy-size[1]),whole); flat.save(f"{out}/flat.png",optimize=True)
    images.append({"name":"flat","pos":[0,0],"flatmode":True})
    for n,c,al,d in done:
        i=Image.fromarray(np.dstack([np.clip(c,0,255),np.clip(al*rim,0,1)*255]).round().astype(np.uint8),"RGBA")
        i=Image.merge("RGBA",[*i.convert("RGB").resize(size,Image.LANCZOS).split(),i.getchannel("A").resize(size,Image.LANCZOS)])
        b=i.getchannel("A").point(lambda v:255 if v>2 else 0).getbbox(); i.crop(b).save(f"{out}/{n}.png",optimize=True)
        images.append({"name":n,"pos":[ox+b[0],oy+size[1]-b[3]],"depth":d,"shader":"Basic"})
    json.dump({"id":f"Downstream_Slugcat_{name.title()}","scene_folder":f"scenes/slugcat - {name}","images":images,"idle_depths":[3.6,2.7,2.1],"mark_pos":mark,"glow_pos":glow,"select_menu_pos":[0,0],"slugcat_depth":2.7},open(f"mod/slugbase/scenes/slugcat_{name}.json","w",newline="\n"),indent="\t")
if __name__=="__main__":
    from multiprocessing import Process
    both=[Process(target=build,args=x) for x in (("heir",heir,[-19,-22],[-21,-6]),("forebear",forebear,[-50,-86],[-40,-71]))]
    for p in both: p.start()
    for p in both: p.join()
    assert not any(p.exitcode for p in both)
