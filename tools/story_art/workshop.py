"""The picture for the Workshop page and the game's mod list: the same lamp, centuries apart.
python tools/story_art/workshop.py OUT
The same name goes under the game's own title in the credits after the Heir's ending:
python tools/story_art/workshop.py credits
And on a dark plate at the top of the README:
python tools/story_art/workshop.py logo"""
import os, sys
from lamp import *
SX=lambda: smooth(-120,120,XX-960+30*noise(60,9,3)+(YY-540)*.12)[...,None]
def half(a,b): t=SX(); out=a.copy(); out[...,:3]=a[...,:3]*(1-t)+b[...,:3]*t; out[...,3]=a[...,3]*(1-t[...,0])+b[...,3]*t[...,0]; return out
def bothsky(): return half(sky([(0,c("040a1c")),(.4,c("0c3448")),(.66,c("2f7f88")),(1,c("06141e"))],[(520,470,420,260,c("8fd8cc"),.55)],50,4),sky([(0,c("33408e")),(.3,c("8060a8")),(.5,c("f08a92")),(.66,c("ffd09a")),(1,c("a86a9c"))],[(1360,560,520,240,c("fff6d4"),.85)],46,3))
def bothclouds(i): cl=lambda cols,L: blur(cumulus((640,760)[i],(26,34)[i],c(cols[0]),L,c(cols[1]),(11,12)[i],(.75,1.1)[i],(260,220)[i],c(cols[2])),(2,1)[i]); return half(cl((("2c6a74","1c4858","143444"),("1c4854","10303e","0a1c28"))[i],[((.5,-.7,.4),c("9fe0d4"),.7)]),cl((("e8a09a","a880c0","b078a4"),("b87a9c","7a64b8","4c4098"))[i],[((-.2,-.8,.35),c("ffd8a4"),1.0),((.8,.1,.4),c("f0708a"),.3)]))
def drops(): l=rain(420,c("bfeee4"),3,(40,170),.1,-.18,(1.2,3.4),False,0.) ; l=l.copy(); l[...,3]*=1-smooth(-160,10,XX-960); return l
def snowfall(): l=dust(240,c("ffffff"),12,(2.,7),(.4,.95)).copy(); l[...,3]*=smooth(20,160,XX-960); return l
X0,Y0,K=960,330,92
LL=[((X0,Y0,120),c("ffb050"),2.4,360)]
def biglamp():
    x,y,k=X0,Y0,K; am=c("1a1a40"); post=tubes([([(x,y+k),(x,H+60)],30,34),([(x-52,y+k+76),(x+52,y+k+76)],17,17)],c("4a4050"),LL,am,.2,3,None,.4); d=(np.abs(XX-x)+np.abs(YY-y))/k; gl=layer(np.clip((1-d)*k*.6,0,1),mix(c("fffbe4"),c("ff9a30"),np.clip(d,0,1)**1.4)); fr=tubes([([a,b],24,24) for a,b in(((x,y-k),(x+k,y)),((x+k,y),(x,y+k)),((x,y+k),(x-k,y)),((x-k,y),(x,y-k)))]+[([(x-k,y),(x+k,y)],6,6),([(x,y-k),(x,y+k)],6,6)],c("3a3040"),[((x,y,60),c("ffb050"),1.3,110)],am,.2,4,None,.4); return over(post,gl,fr,cloth([(x-4,y+k+104),(x+50,y+k+116),(x+92,y+k+150),(x+150,y+k+140),(x+196,y+k+164)],24,16,LL,c("5a4a80"),4),cloth([(x-26,y+k+94),(x,y+k+104),(x+26,y+k+95)],32,32,LL,c("4a4470"),5))
def old():
    k=sitting("forebear",head=(.12,2.36),face=(34,16,-6),eyes="open",look=(.4,.6),mouth=.5,ears=((22,14,1.),(12,16,1.)),scarf=((.36,1.36,.62),(.44,1.02,.7),(.42,.66,.7))); return k.render(470,1290,292,[((.8,.55,.36),c("ffd090"),1.12),((-.8,.4,.4),c("3aa0a8"),.45)],c("1c3464")*.95,[((1,.5,0),c("fff0c4"),.9),((-1,.5,0),c("7fe0e0"),.6)],seed=5,lift=.08)
def new():
    k=sitting("heir",head=(.10,2.34),face=(22,2,8),eyes="wide",look=(.1,.2),mouth=1.,ears=((26,8,1.),(18,2,1.))); return k.render(1452,1290,284,[((-.8,.55,.38),c("ffcf90"),1.1),((.8,.3,.4),c("d85a9a"),.42)],c("52307c")*.8,[((-1,.5,0),c("fff2cc"),.85),((1,.5,0),c("ffb0c0"),.65)],flip=True,seed=6)
# The name, in letters drawn for it: thin strokes with cut ends
GLY={"D":[[(0,0),(0,1)],[(0,0),(.42,.04),(.62,.5),(.42,.96),(0,1)]],"O":[[(.34,0),(.04,.22),(.04,.78),(.34,1),(.64,.78),(.64,.22),(.34,0)]],"W":[[(0,0),(.22,1)],[(.22,1),(.42,.3)],[(.42,.3),(.62,1)],[(.62,1),(.84,0)]],"N":[[(0,1),(0,0)],[(0,0),(.56,1)],[(.56,1),(.56,0)]],"S":[[(.52,.12),(.28,0),(.03,.2),(.14,.44),(.42,.58),(.52,.8),(.26,1),(0,.88)]],"T":[[(0,0),(.62,0)],[(.31,0),(.31,1.16)]],"R":[[(0,0),(0,1)],[(0,0),(.4,.03),(.5,.27),(.36,.5),(0,.53)],[(.2,.53),(.56,1.06)]],"E":[[(0,0),(0,1)],[(0,0),(.5,0)],[(0,.48),(.4,.48)],[(0,1),(.5,1)]],"A":[[(0,1),(.31,0)],[(.31,0),(.62,1)],[(.13,.64),(.49,.64)]],"M":[[(0,1),(.06,0)],[(.06,0),(.38,.7)],[(.38,.7),(.7,0)],[(.7,0),(.76,1)]]}
def name(bare=False):
    h=132; gap=48; wd=[max(p[0] for s in GLY[q] for p in s)*h for q in "DOWNSTREAM"]; x=960-(sum(wd)+gap*9)/2; y=896; it=[]
    for q,w in zip("DOWNSTREAM",wd):
        for s in GLY[q]: it.append(([(x+a*h,y+b*h) for a,b in s],17,15))
        x+=w+gap
    m=np.clip(gaussian_filter(lines(it),.7)*1.3-.15,0,1); dark=layer(np.clip(gaussian_filter(m,16)*2.4,0,.85),c("0a0820")); t=np.clip((YY-y)/h,0,1); col=mix(V(c("fffdf2")),V(c("ffd9a0")),t); word=rag(layer(m,col),.9,14,3); return word if bare else over(dark,word)
def dim(): v=blank(); return over(layer(.9*smooth(760,1080,YY)*np.ones((H,W)),c("0a0a28")),vignette(.6,(.01,.01,.05),960,470,800,1300,1.2))
PICTURES={"1 workshop":[("sky",bothsky,()),("far",towers,([(1700,400,80),(1580,560,40),(300,430,76),(150,540,50)],c("4c5a80"),c("a890a8"),[((0,-.6,.4),c("ffe0c0"),.5)],4)),("cloud0",bothclouds,(0,)),("cloud1",bothclouds,(1,)),("rain",drops,()),("glowback",glow,(X0,Y0,[(620,c("ff7a2c"),.3),(300,WARM,.36)])),("lamp",biglamp,()),("old",old,()),("new",new,()),("glow",halo,(X0,Y0,1.5,.8)),("snow",snowfall,()),("dim",dim,()),("name",name,())]}
def credits():
    """The name on its own, as wide as the word World in the game's title. src/Screens/CreditsTitle.cs shows it."""
    l=name(True); l[...,3]*=l[...,3]>.02; k=415/1280; im=Image.fromarray((np.clip(l,0,1)*255).round().astype("uint8"),"RGBA").crop((188,859,188+round(501/k),859+round(76/k))); a=np.asarray(im).astype(np.float32)/255; a[...,:3]*=a[...,3:]
    ch=[np.asarray(Image.fromarray(a[...,i]).resize((501,76),Image.LANCZOS)) for i in range(4)]; s=np.clip(np.dstack(ch),0,1); s[...,:3]=np.where(s[...,3:]>.004,s[...,:3]/np.maximum(s[...,3:],.004),c("ffeccb"))
    Image.fromarray((np.clip(s,0,1)*255).round().astype("uint8"),"RGBA").save(os.path.join(os.path.dirname(os.path.abspath(__file__)),"../../mod/illustrations/downstream_credits.png"),optimize=True)
def logo():
    """The name on a dark plate with round corners, so it can be read on a light page and a dark one."""
    x0,y0,w,h=230,846,1460,260; bg=V(c("0c0a24")); bg=mix(bg,V(c("3a2a5e")),np.clip(1-np.hypot((XX-960)/760,(YY-H//2)/190),0,1)**1.3); dy=np.zeros((H,W,4),np.float32); dy[...,:3]=bg; dy[...,3]=1
    l=over(dy,glow(960,H//2-10,[(420,c("ff8a2c"),.10)]),np.roll(name(True),-(960-H//2),0)); y0=H//2-h//2; q=np.maximum(np.abs(XX-960)-(w/2-40),0); r=np.maximum(np.abs(YY-H//2)-(h/2-40),0); l[...,3]=np.clip(40-np.hypot(q,r),0,1)
    Image.fromarray((np.clip(l,0,1)*255).round().astype("uint8"),"RGBA").crop((x0,y0,x0+w,y0+h)).save(os.path.join(os.path.dirname(os.path.abspath(__file__)),"../../docs/logo.png"),optimize=True)
if __name__=="__main__": logo() if sys.argv[1]=="logo" else credits() if sys.argv[1]=="credits" else run(PICTURES)
