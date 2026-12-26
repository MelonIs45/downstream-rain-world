"""The five pictures of the scene when the Forebear lights the lamp.
python tools/story_art/lamp.py OUT [picture ...]"""
from places import *
from cats import *
V=lambda x: np.zeros((H,W,3),np.float32)+np.asarray(x,np.float32)
WARM=c("ffb650"); PALE=c("fff2cc"); LX,GY=1085,876; LY=GY-292
def halo(x,y,s=1.,k=1.): return glow(x,y,[(330*s,c("ff8a2c"),.17*k),(150*s,WARM,.26*k),(52*s,PALE,.55*k)])
def ledge(base,lamps,amb,snow=None):
    """The top of a tower, broken off on both sides, with a floor to stand on."""
    r=random.Random(9); m=poly([(566,1000),(548,948),(618,930),(640,898),(700,886)]+[(700+i*62,884+r.uniform(-5,4)) for i in range(1,11)]+[(1400,888),(1446,904),(1474,958),(1428,1004),(1400,H+20),(640,H+20),(626,1016)]); l=paint(bricks(m,base,lamps,amb,(128,52),8,5,.45,.3),((12,60,2,.55),(5,28,1.7,.5)),0,.03,4,3); t=tubes([([(300,966),(650,936)],24,24),([(1420,966),(1705,918)],22,18),([(334,968),(330,1046)],9,6),([(1640,932),(1642,1000)],9,6),([(596,985),(600,1046)],10,5),([(662,990),(664,1024)],10,5),([(1392,985),(1398,1052)],10,5)],base*.8,lamps,amb,.3,5); q=tubes([sag((334,970),(640,990),60,7),sag((1450,980),(1690,926),56,7)],base*.6,lamps,amb,.2,6); out=over(q,t,l); return frost(out,*snow) if snow else out
def lamp(lit=False,lamps=(),amb=c("101838"),base=c("4a5068"),scrap=False,snow=None):
    x,g=LX,GY; k=46; y=LY; out=tubes([([(x,g+2),(x,g-250)],13,11),([(x-22,g-196),(x+22,g-196)],8,8),([(x-30,g+2),(x,g-16),(x+30,g+2)],13,13)],base,list(lamps),amb,.25,3)
    fr=tubes([([a,b],14,14) for a,b in(((x,y-k),(x+k,y)),((x+k,y),(x,y+k)),((x,y+k),(x-k,y)),((x-k,y),(x,y-k)))],base,list(lamps),amb,.2,4); d=(np.abs(XX-x)+np.abs(YY-y))/k; gl=layer(np.clip((1-d)*k,0,1),mix(PALE,c("ffa83c"),np.clip(d,0,1)**1.6) if lit else mix(c("8fb8d0"),c("1c2c4c"),smooth(-.7,.6,(XX-x+YY-y)/k+.25*noise(14,3,2)))); out=over(out,gl,fr)
    if snow: out=frost(out,*snow)
    if scrap: out=over(out,cloth([(x-2,g-172),(x+26,g-164),(x+48,g-140),(x+82,g-146),(x+104,g-134)],13,9,lamps,amb,4),cloth([(x-13,g-178),(x,g-172),(x+13,g-177)],17,17,lamps,amb,5))
    return out
def cloth(pts,w0,w1,lamps,amb,seed=3,base=c("efe6c8")):
    """A strip of the old rope scarf."""
    l=tubes([(pts,w0,w1)],base,list(lamps),amb,.25,seed); q=spline(pts); g=np.random.default_rng(seed); (a,b),(u,v)=q[-4],q[-1]; L=math.hypot(u-a,v-b)+1e-3; n=7; return hairs(l,np.full(n,u*1.),np.linspace(v-w1*.4,v+w1*.4,n),np.full(n,(u-a)/L),np.full(n,(v-b)/L)+g.normal(0,.2,n),g.uniform(8,24,n),2.4,np.zeros((n,3))+l[int(min(H-1,v)),int(min(W-1,u)),:3],.9)
def clouds(i,cols,lamps,key=.55): b,a,deep=cols; return blur(cumulus((646,732,858)[i],(22,30,38)[i],c(b),lamps,c(a),(11,12,13)[i],(.6,.85,1.25)[i],(260,220,170)[i],c(deep)),(1.6,.8,0)[i])
def frame(col,snow=None,k=.55,vc=(.01,.012,.04)):
    """Dark beams and cables close to us, out of focus, and the corners darkened."""
    C=c(col); L=[((0,-1,.2),C*2.2,.4)]; b=tubes([([(30,-40),(26,H+40)],120,110),([(120,-40),(116,820)],44,40),([(172,-40),(170,430)],32,24),([(1900,-40),(1904,H+40)],86,80),([(1850,-40),(1846,540)],40,30),([(-20,262),(250,262)],30,30),([(-20,484),(290,482)],30,30),([(1740,164),(1950,164)],28,28),([(1780,414),(1950,414)],28,28),sag((110,-20),(760,-40),150,13),sag((180,120),(520,-40),90,9),sag((1190,-40),(1850,90),190,13),sag((1500,-40),(1830,220),110,9)],C,L,C*.7,.2,7); b=frost(b,*snow) if snow else b; return over(blur(b,7),vignette(k,vc,960,600,700,1300,1.2))
def stars(n,seed): return over(dust(n,c("cfe0ff"),seed,(1.,2.6),(.2,.9)))*np.where(YY<560,1,0)[...,None].astype(np.float32)
# He comes up onto the roof, and finds it
DUSK=[((.75,-.45,.35),c("ffd49a"),1.05),((-.8,-.2,.4),c("3c6ad0"),.4)]
def duskfront(): return frame("0a1026")
def arrived(): 
    k=behind("forebear",(.10,2.33),6,4,ears=((16,-4,.95),(26,14,.95)),arms=[],scarf=((-.4,1.45,-.3),(-.85,1.4,-.2),(-1.3,1.58,-.1),(-1.75,1.48,0),(-2.1,1.6,.1))); k.R=turn(122,10,-4); k.eyes=("soft","soft"); k.look=(.5,.6)
    return over(shadow([(850,888,170,13)],.6),k.render(842,892,100,[((.85,.5,.05),c("ffd9a4"),1.05),((-.7,.4,.6),c("3f66c8"),.35)],c("24387c")*.75,[((1,.5,0),c("fff0cc"),.9),((-1,.4,0),c("6ab0ff"),.45)],seed=3))
# Close up, with the light on his face
def nightsky(gold=True): return sky([(0,c("04061c")),(.35,c("0c1440")),(.62,c("26306e")),(.72,c("4c4a8c")),(1,c("0c0e34"))],[(1405,330,720,560,c("8a4430"),.75)] if gold else [(1330,650,640,140,c("5a78b8"),.6)],50,4)
def bokeh():
    g=np.random.default_rng(3); l=blank()
    for _ in range(26): x,y,r=g.uniform(0,W),g.uniform(60,H),g.uniform(14,60); d=np.hypot(XX-x,YY-y); l=over(l,layer(np.clip((r-d)/5,0,1)*(.10+.12*smooth(r*.75,r,d))*g.uniform(.4,1),c(("ffb870","ff8a70","7f8aff")[g.integers(0,3)])))
    return blur(l,2)
def closelamp():
    x,y=1440,330; L=[((-.3,-.3,.8),c("5a68c0"),.5)]; am=c("1a1230"); k=200; post=tubes([([(x,y+150),(x,H+60)],54,60),([(x-86,y+350),(x+86,y+350)],30,30)],c("5c4a50"),[((x,y,120),c("ffb050"),2.,260)]+L,am,.3,3); d=(np.abs(XX-x)+np.abs(YY-y))/k; gl=layer(np.clip((1-d)*k*.5,0,1),mix(c("fffbe4"),c("ff9a30"),np.clip(d,0,1)**1.3)); fr=tubes([([a,b],44,44) for a,b in(((x,y-k),(x+k,y)),((x+k,y),(x,y+k)),((x,y+k),(x-k,y)),((x-k,y),(x,y-k)))]+[([(x-k,y),(x+k,y)],11,11),([(x,y-k),(x,y+k)],11,11)],c("4a3c44"),[((x,y,100),c("ffb050"),1.6,170)]+L,am,.3,4); return blur(paint(over(post,gl,fr),((14,60,2,.5),(6,30,1.7,.45)),.8,.02,4),2.5)
def face():
    k=sitting("forebear",head=(.12,2.36),face=(30,20,-5),eyes="awe",look=(.35,.6),mouth=.6,ears=((20,10,1.),(12,16,1.)),scarf=((.4,1.35,.6),(.5,1.0,.7),(.46,.6,.7))); return k.render(690,1560,430,[((.86,.42,.30),c("ffd8a0"),1.0),((-.8,.3,.4),c("3a50d0"),.42)],c("2a2468")*.8,[((1,.35,0),c("fff0c4"),.9),((-1,.5,0),c("5f8cff"),.65)],seed=5,lift=.08)
def closeglow(): return over(glow(1440,330,[(620,c("ff7a2c"),.20),(330,WARM,.22),(150,PALE,.5)]))
def closeshade(): return vignette(.8,(.012,.006,.05),1080,460,620,1250,1.15)
# Far away, the other one answers
def flame(x,y,s): return glow(x,y,[(150*s,c("ff8a2c"),.32),(60*s,WARM,.6),(18*s,PALE,1.)])
def farspire(x,top,s,col,seed,lamps,amb,lit=True):
    """A whole tower rising out of the clouds, with a lamp post on it."""
    r=random.Random(seed); w=120*s; ps=[[(x-w/2,H+9),(x-w/2,top+58*s),(x-w*.95,top+30*s),(x-w*.95,top),(x+w*.95,top),(x+w*.95,top+30*s),(x+w/2,top+58*s),(x+w/2,H+9)]]; tb=[([(x+34*s,top),(x+34*s,top-110*s)],8*s,7*s)]
    for i in range(9): y=top+(120+i*62)*s; e=r.uniform(.15,.7)*w; q=r.choice((-1,1)); h=r.uniform(16,40)*s; ps.append([(x,y),(x+q*(w/2+e),y),(x+q*(w/2+e),y+h),(x,y+h)])
    for q in(-1,1): tb.append(([(x+q*w*.9,top+20*s),(x+q*w*.9,top+r.uniform(70,150)*s)],6*s,4*s))
    l=over(rock(poly(*ps),c(col),lamps,amb,50*s+12,seed,.7,10*s,(1,1.6),.3),tubes(tb,c(col),lamps,amb,.2,seed)); z=max(3,12*s); l=paint(l,((z,z*4,2,.5),(z*.45,z*2,1.5,.5)),1.5,.03,seed,1.5); lx,ly=x+34*s,top-128*s; d=(np.abs(XX-lx)+np.abs(YY-ly))/(21*s); return over(l,layer(np.clip((1.45-d)*21*s,0,1),c(col)*.5),layer(np.clip((1-d)*21*s,0,1),PALE))
def onspire(): k=behind("forebear",(.05,2.33),8,5,ears=((16,-8,.95),(18,-8,.95)),scarf=((-.4,1.45,-.3),(-.85,1.4,-.2),(-1.3,1.58,-.1),(-1.75,1.48,0))); return k.render(382,482,36,[((.7,.6,-.05),c("ffc070"),1.35),((-.7,.4,.6),c("3f66c8"),.4)],c("24307c")*.8,[((1,.6,0),c("ffe6a8"),1.)],seed=4)
# He sleeps where the light falls
def resting(): k=curled("forebear",eyes="calm",mouth=.8,ears=((36,4,.92),(36,16,.92)),face=(10,0,-16),head=(.98,.7,.72),scarf=((.66,.78,.8),(.45,.55,1.15),(.34,.28,1.42),(.12,.1,1.6),(-.2,.08,1.66))); return over(shadow([(862,888,220,18)],.6),k.render(850,892,96,[((.72,.66,.40),c("ffc276"),1.15),((-.8,.4,.4),c("3f5fd0"),.42)],c("222a70")*.8,[((.8,.8,0),c("fff0c4"),.75),((-1,.6,0),c("6a9cff"),.5)],seed=5))
def things():
    L=[((LX,LY,120),c("ffb458"),2.,330)]; am=c("141a44"); x,g=1216,884; coil=blank()
    for i in range(4): y=g-7-i*10; w=62-(i%2)*8; coil=over(coil,tubes([([(x+math.cos(a)*w,y+math.sin(a)*15) for a in np.linspace(0,2*math.pi,17)],13,13)],c("c8b080"),L,am,.3,i))
    coil=over(coil,tubes([([(x+50,g-6),(x+84,g+4),(x+118,g-2),(x+138,g+6)],11,8)],c("c8b080"),L,am,.3,7)); sp=tubes([([(1372,g+4),(1246,g-206)],9,8)],c("7c8498"),L,am,.2,8); tip=layer(poly([(1240,g-194),(1224,g-252),(1257,g-206)]),c("d8c8a8")); return over(shadow([(x,g+4,90,9)],.5),paint(over(sp,tip,coil),((4,16,2,.5),),0,.03,3))
# Centuries later, in the snow
def palesky(): return sky([(0,c("4f6cb0")),(.3,c("8fb0d8")),(.52,c("e0d8dc")),(.62,c("ffe8d2")),(1,c("8aa4cc"))],[(1340,600,640,260,c("fff6e0"),.85),(200,160,560,260,c("4a5ca8"),.45)],40,4)
SNOW=[((.6,-.75,.3),c("fff0dc"),1.05),((-.7,.0,.5),c("6a88e0"),.3)]
def found():
    k=sitting("heir",head=(.16,2.38),face=(50,24,-6),eyes="sad",look=(.5,.8),ears=((26,26,.95),(4,34,.95)),mouth=0); return over(shadow([(770,892,170,12)],.4,(.12,.16,.35)),k.render(752,894,98,[((.62,.72,.35),c("fff0d8"),1.05),((-.7,.1,.5),c("5a78d8"),.35)],c("3c4a94")*.85,[((1,.5,0),c("ffffff"),.75),((-1,.5,0),c("a8c8ff"),.5)],seed=6))
NIGHTAMB=c("121848")
PICTURES={
 "1 arrival":[("sky",sky,([(0,c("141c54")),(.28,c("2a4a8c")),(.48,c("6a7cae")),(.6,c("f0b48c")),(.68,c("ffd89c")),(1,c("28407c"))],[(1330,640,640,200,c("fff0c0"),.85),(200,100,600,300,c("0c1038"),.55)],44,3)),("far",towers,([(1610,452,70),(1770,560,44),(420,520,54),(1180,585,30)],c("56689c"),c("d8a89c"),[((-.2,-.4,.4),c("ffd0a0"),.6)],4)),("cloud0",clouds,(0,("d8a89c","7c88c0","8888b4"),DUSK)),("cloud1",clouds,(1,("8c90b8","4c60a8","44589a"),DUSK)),("cloud2",clouds,(2,("4c5c94","2c3c88","18245c"),DUSK)),
  ("ledge",ledge,(c("5c6484"),DUSK,c("1a2460"))),("lamp",lamp,(False,DUSK,c("1a2460"))),("forebear",arrived,()),("front",duskfront,()),("motes",dust,(150,c("ffecd0"),5,(1.2,4)))],
 "2 light":[("sky",nightsky,()),("far",bokeh,()),("glowback",glow,(1440,330,[(700,c("d85a28"),.34),(380,WARM,.4)])),("lamp",closelamp,()),("forebear",face,()),("glow",closeglow,()),("shade",closeshade,()),("motes",dust,(150,c("ffd48a"),5,(1.6,6),(.3,.95),(1180,480,420),(420,260,960,760)))],
 "3 answer":[("sky",nightsky,(False,)),("stars",stars,(420,3)),("glowfar",flame,(1566,574,1.)),("tower far",farspire,(1560,600,.42,"3c4c84",6,[((1580,520,60),c("ffb458"),1.6,110)],c("2a3a78"))),("spark",flame,(1574,546,.55)),("cloud0",clouds,(0,("5068a4","2c3c84","24347c"),[((1574,560,160),WARM,1.6,170),((-.4,-.7,.4),c("6a90e0"),.45)])),("tower",farspire,(430,480,1.15,"4a4c70",8,[((469,333,120),c("ffb458"),1.9,230)],c("141a50"))),("forebear",onspire,()),("cloud1",clouds,(1,("4660a0","24307c","1a2768"),[((470,500,200),WARM,1.7,300),((-.4,-.7,.4),c("5a80d8"),.4)])),("cloud2",clouds,(2,("30488c","161e60","0a103c"),[((470,600,240),WARM,1.2,330),((-.4,-.7,.4),c("4a6cc8"),.32)])),("glow",flame,(469,333,1.9)),("front",frame,("060a20",None,.5)),("motes",dust,(120,c("cfe0ff"),5,(1.2,4)))],
 "4 rest":[("sky",nightsky,(False,)),("stars",stars,(380,5)),("far",towers,([(1610,452,70),(1770,560,44),(420,520,54),(1180,585,30)],c("344480"),c("3c4c88"),[((0,-1,.4),c("6a90e0"),.3)],4)),("cloud0",clouds,(0,("5068a4","2c3c84","24347c"),[((-.4,-.7,.4),c("6a90e0"),.5)])),("cloud1",clouds,(1,("4660a0","24307c","1a2768"),[((LX,620,200),WARM,1.5,330),((-.4,-.7,.4),c("5a80d8"),.42)])),("cloud2",clouds,(2,("30488c","161e60","0a103c"),[((LX,700,240),WARM,1.2,340),((-.4,-.7,.4),c("4a6cc8"),.34)])),
  ("ledge",ledge,(c("6a6074"),[((LX,LY,170),c("ffb050"),2.6,330),((-.6,-.6,.4),c("3a5ad0"),.35)],NIGHTAMB)),("glowback",glow,(LX,LY,[(460,c("ff8a2c"),.20),(210,WARM,.25)])),("lamp",lamp,(True,[((LX,LY,40),c("ffb050"),1.5,160)],NIGHTAMB)),("things",things,()),("forebear",resting,()),("glow",halo,(LX,LY,1.,.9)),("front",frame,("050820",None,.62)),("motes",dust,(150,c("ffe4b0"),5,(1.2,4)))],
 "5 centuries later":[("sky",palesky,()),("far",towers,([(1610,452,70),(1770,560,44),(420,520,54),(1180,585,30)],c("8c9cc4"),c("e8dcdc"),[((-.2,-.4,.4),c("fff0dc"),.6)],4)),("cloud0",clouds,(0,("f0dcd4","a8b4dc","b8bcd8"),SNOW)),("cloud1",clouds,(1,("c4cce0","8094cc","8c9cc8"),SNOW)),("cloud2",clouds,(2,("94a8d0","5c74bc","4c64a4"),SNOW)),
  ("ledge",ledge,(c("66709a"),SNOW,c("303c84"),(26,7,(c("ffffff"),c("8aa8e0")),(0,W)))),("lamp",lamp,(False,SNOW,c("303c84"),c("5c6484"),True,(9,4,(c("ffffff"),c("9ab4e8"))))),("heir",found,()),("front",frame,("141c44",(14,8,(c("dce8ff"),c("5c74b8"))),.4,(.05,.08,.2))),("motes",dust,(300,c("ffffff"),12,(1.4,6),(.35,.95),None,(590,620,800,880)))]}
if __name__=="__main__": run(PICTURES)
