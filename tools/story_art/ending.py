"""The five pictures of the Heir's ending, after the two have met at the bottom of the shaft.
python tools/story_art/ending.py OUT [picture ...]"""
from lamp import *
GOLD=c("ffd070")
# At the bottom, by the light of the five patches
PATCH=[(930,150,30),(1002,266,32),(944,384,34),(996,500,36),(940,612,38)]
FIRE=[((960,650,260),c("ffb458"),2.3,300),((960,250,240),c("e8904a"),1.0,260)]
def shaft_():
    m=np.ones((H,W),np.float32); l=paint(bricks(m,c("5a5668"),FIRE,c("0c1038"),(176,80),4,5,.4,.35),((15,70,2,.55),(7,34,1.7,.5)),1.4,.03,4); r=random.Random(5); it=[([(x,-30),(x,960)],w,w) for x,w in((566,28),(612,14),(1336,32),(1390,16),(722,10),(1212,11))]+[([(x-w*.7,y),(x+w*.7,y)],16,16) for x,w in((566,28),(612,18),(1336,32),(1390,20)) for y in range(r.randint(40,120),900,r.randint(150,210))]; return blur(over(l,tubes(it,c("4c4450"),FIRE,c("0a0c2c"),.35,5)),1.6)
def patches():
    out=blank()
    for i,(x,y,k) in enumerate(PATCH):
        d=np.hypot(XX-x,YY-y); a=np.arctan2(YY-y,XX-x); f=.55+.11*i; ring=np.exp(-((d-k*.62)/(k*.09))**2)+np.exp(-((d-k*.28)/(k*.1))**2)*(np.sin(a*3+i)>-.4); out=over(out,layer(np.clip((k+7-d),0,1),c("120c14")),layer(np.clip(k-d,0,1),tone((mix(c("fff0c0"),c("ff9a3c"),np.clip(d/k,0,1)**1.4)*(1-.45*np.clip(ring,0,1)[...,None]))*f*1.15)))
    return paint(out,((4,16,1.6,.4),),0,.03,3)
def patchglow():
    out=blank()
    for i,(x,y,k) in enumerate(PATCH): out=over(out,glow(x,y,[(k*4.6,c("ff8a2c"),.10+.05*i),(k*1.9,WARM,.13+.06*i)]))
    return out
def walls_(near):
    r=random.Random(3+near); ps=[]; e0=(420,190)[near]
    for s in(-1,1):
        p=[]; x=e0
        for y in range(-40,H+70,56): x=min(max(x+r.uniform(-40,40),e0-90),e0+80); p+=[(960+s*(960-x),y),(960+s*(960-x),y+54)]
        ps.append(p+[(960+s*1010,H+40),(960+s*1010,-40)])
    L=[((960,820,260),c("ffae58"),(1.9,.5)[near],420)]; l=paint(rock(poly(*ps),c(("3c3448","100c1a")[near]),L,c("080a24")*(1,.5)[near],70,6+near,.8,20,(1,1.6),.3),((13,60,2,.55),(6,30,1.6,.5)),1.5,.03,5,3); t=tubes([sag((360,-20),(1600,-60),170,10),([(380,260),(400,480),(490,700)],7,5),sag((1500,120),(1640,620),-60,8)],c("2a2234"),L,c("06081c"),.2,4); return blur(over(t,l),(0,11)[near])
def ground():
    m=poly([(-40,H+20),(-40,926)]+[(x,908+random.Random(x).uniform(-6,7)) for x in range(0,W+41,60)]+[(W+40,H+20)]); return paint(rock(m,c("6c5a58"),[((960,690,220),c("ffb458"),2.6,360)],c("0a0c28"),64,9,.6,18,(2.4,.55),.3),((13,80,2,.55),(6,36,1.6,.5)),0,.03,4,2)
AMB=c("1c2262")
def smallold():
    k=sitting("forebear",head=(.14,2.33),face=(50,2,4),eyes="open",mouth=.8,look=(.4,0),ears=((18,16,.92),(14,22,.92)),scarf=((.36,1.3,.62),(.42,1.0,.68),(.38,.7,.66))); return over(shadow([(770,914,150,13)],.7),k.render(790,918,108,[((.75,.62,.42),c("ffc276"),1.25),((-.8,.4,.4),c("3a56c8"),.32)],AMB*.75,[((.7,.8,0),c("fff0c4"),.85),((-1,.5,0),c("5a86f0"),.45)],seed=3))
def smallyoung():
    k=sitting("heir",head=(.12,2.4),face=(54,6,-6),eyes="wide",look=(.4,.1),mouth="o",ears=((22,-6,1.),(16,-4,1.))); return over(shadow([(1170,914,150,13)],.7),k.render(1136,918,104,[((-.75,.62,.42),c("ffc276"),1.2),((.8,.4,.4),c("3a56c8"),.32)],AMB*.75,[((-.7,.8,0),c("fff0c4"),.8),((1,.5,0),c("5a86f0"),.4)],flip=True,seed=4))
def foundglow(): return over(glow(960,700,[(460,c("ff8a2c"),.13),(180,WARM,.12)]))
def foundshade(): return vignette(.8,(.008,.006,.04),960,640,480,1120,1.1)
# Close, for the scarf
def warmdark(): return sky([(0,c("1c0a2c")),(.5,c("5a2430")),(1,c("14081e"))],[(930,380,560,420,c("ff9440"),.85),(930,330,260,230,c("ffe09a"),.75)],90,5,((70,260,2.4,.55),(32,150,1.8,.5)),.6)
def bigyoung():
    k=sitting("heir",head=(.10,2.32),face=(50,14,-9),eyes="wide",look=(.3,.7),mouth=.7,ears=((26,18,1.),(12,16,1.)),scarf=((.30,1.36,.62),(.36,1.05,.70),(.30,.76,.70)),arms=[[(.02,1.45,.48,.18),(.18,1.15,.66,.17),(.46,1.05,.68,.165),(.66,1.16,.6,.185)]]); return k.render(1196,1180,300,[((-.35,.85,.42),c("ffcf86"),1.1),((.8,.0,.5),c("7a3ab0"),.42)],c("4a2050")*.95,[((-.5,.9,0),c("fff2cc"),.9),((1,.4,0),c("c070ff"),.4)],flip=True,seed=5)
def bigold():
    k=sitting("forebear",head=(.10,2.40),face=(48,-8,6),eyes="calm",mouth=.9,ears=((16,12,1.),(20,18,1.)),scarf=((.35,1.68,.55),(.62,1.42,.72),(.95,1.42,.72),(1.22,1.66,.55)),arms=[[(.06,1.52,.52,.19),(.34,1.20,.80,.18),(.80,1.26,.82,.17),(1.12,1.52,.66,.195)],[(.3,1.55,-.2,.17),(.75,1.62,.0,.165),(1.14,1.84,.25,.185)]]); return k.render(664,1180,312,[((.4,.85,.42),c("ffcf86"),1.12),((-.8,.0,.5),c("3a50d8"),.45)],c("2c2468")*.95,[((.5,.9,0),c("fff2cc"),.9),((-1,.4,0),c("6a90ff"),.5)],seed=6,lift=.12)
def closeglow2(): return over(glow(930,300,[(560,c("ff8a3c"),.12),(240,PALE,.14)]))
def close2shade(): return vignette(.85,(.03,.008,.05),930,520,600,1200,1.15)
# The whole world from the side, and the way he came through it
WAY=[(352,166),(446,232),(382,322),(470,404),(410,486),(560,534),(712,566),(858,584),(980,640),(1120,688),(1060,752),(916,770),(968,838),(930,912),(966,990)]
HOLES=[(450,712,470,64),(1010,664,150,120),(1250,716,420,66),(120,742,250,50),(230,846,460,72),(1130,850,560,70),(876,740,120,290),(790,962,350,76),(560,956,190,40),(1330,960,300,40),(70,948,260,48)]
EVE=[((960,-60,200),c("ffb48c"),1.5,620),((0,-.8,.4),c("7a6ae0"),.35)]
def worldwalls(near):
    r=random.Random(12 if near else 5); ps=[]; tb=[]
    for s in(-1,1):
        X=(lambda x:x) if s<0 else (lambda x:W-x); bar=lambda x0,y0,x1,y1: ps.append([(X(x0),y0),(X(x1),y0),(X(x1),y1),(X(x0),y1)])
        if near:
            bar(-10,232,300,760); bar(150,176,330,240); bar(300,170,392,184); bar(196,140,280,180); bar(120,206,360,220); tb+=[([(X(236),142),(X(236),50)],8,4),([(X(264),142),(X(264),96)],6,4)]; y=240
            while y<730: h=r.uniform(26,70); e=r.uniform(0,70); bar(290,y,330+e,y+h); bar(320,y+h-10,350+e+r.uniform(10,50),y+h); y+=h
            for _ in range(9): q=r.uniform(330,390); tb.append(([(X(q),r.uniform(260,600)),(X(q),r.uniform(620,700))],4,3))
        else:
            for x,w,y in((40,90,120),(420,60,300),(520,44,420),(600,30,500)): bar(x,y,x+w,760); bar(x-16,y+30,x+w+20,y+44)
    if near: tb+=[sag((400,524),(W-400,524),66,8),sag((390,470),(W-390,478),120,6),sag((392,178),(W-392,178),190,4)]+[([(x-34,612),(x+34,612)],36,36) for x in(700,1180)]
    l=rock(poly(*ps),c(("6a5a9c","342c5c")[near]),EVE,c(("4a4488","161444")[near]),40,4+near,.7,10,(1,1.7),.3); l=paint(l,((9,40,2,.55),(4,20,1.6,.5)),1.5,.03,4,1.5); return blur(over(l,tubes(tb,c("2c2450"),EVE,c("161444"),.2,6)) if near else l,(2.4,0)[near])
def worldcloud(i):
    l=cumulus((262,322)[i],(20,24)[i],c(("f0b498","b888a8")[i]),[((0,-1,.35),c("ffdcb0"),.6),((-.8,.2,.4),c("d060a0"),.25)],c(("b08ac0","6a58a8")[i]),11+i,(.62,.75)[i],250,c(("9a78b8","4c3c88")[i])).copy(); l[...,3]*=np.clip(((262,322)[i]+230-YY)/170,0,1); return l
TOP=spline([(-20,664),(120,620),(290,668),(470,612),(620,672),(800,634),(930,690),(1100,694),(1240,628),(1420,672),(1600,606),(1780,662),(1940,624)])
def earth():
    """Everything under the canopy, cut open: the heaps, the water works, and the roots with one shaft down the middle."""
    r=random.Random(31); top=TOP; m=poly(top+[(W+20,H+9),(-20,H+9)]); wx,wy=noise(30,4,3)*7,noise(30,5,3)*6
    for x,y,a,b in HOLES: e=np.minimum(np.minimum(XX+wx-x,x+a-XX-wx),np.minimum(YY+wy-y,y+b-YY-wy)); m=m*(1-np.clip(e+1,0,1))
    l=rock(m,c("4c4468"),[((962,1010,150),c("ffb050"),2.6,190),((960,520,200),c("e89a9a"),1.1,340),((-.3,-.8,.4),c("5a6ad8"),.35)],c("0e1034"),36,6,.8,14,(1.5,.8),.32); l=paint(l,((9,40,2,.55),(4,20,1.7,.5)),0,.035,5,1.5); g=np.random.default_rng(4); t=np.array(top); n=500; i=g.integers(0,len(t),n); return hairs(l,t[i,0],t[i,1]+6,g.normal(0,.5,n),np.full(n,-1.),g.uniform(6,24,n),2,np.array([c("2c2850"),c("6a4a7a"),c("c08090")])[g.integers(0,3,n)],.85)
def caves():
    y=YY/H; rgb=np.dstack([np.interp(y,[0,.6,.70,.78,.86,.92,1],[c(q)[i] for q in("1a2050","3a6a8c","2f7a8c","1c5470","1a4668","3a2c3c","a8602c")]) for i in range(3)]).astype(np.float32)*(1+.25*noise(60,3,4,(2,1)))[...,None]; t=np.array(TOP); l=layer(smooth(4,9,YY-np.interp(XX[0],t[:,0],t[:,1])[None]),np.clip(rgb,0,1)); l=over(l,glow(960,1010,[(330,c("ff9a3c"),.75),(130,PALE,.6)]))
    for x,yy,w in((230,884,460),(1130,888,560),(1250,756,420)): l=over(l,layer(((XX>x)&(XX<x+w)&(YY>yy)&(YY<yy+60)).astype(np.float32),mix(c("5ff0e0"),c("145a78"),np.clip((YY-yy)/22,0,1)**.5)))
    r=random.Random(4); it=[]
    for x,yy,a,b in HOLES: it+=[([(q,yy-6),(q+r.uniform(-8,8),yy+b+6)],r.uniform(5,16),r.uniform(4,12)) for q in(x+r.uniform(0,a) for _ in range(a//52))]
    return over(paint(l,((9,60,1.8,.45),(4,28,1.5,.5)),0,.03,5),tubes(it,c("20244c"),[((960,1010,60),c("ffb050"),1.8,160),((0,-1,.3),c("5a90c0"),.3)],c("0c1030"),.3,6))
def way():
    """His ropes and spears, and a light wherever he slept."""
    out=layer(gaussian_filter(lines([(WAY,5,5)]),.8),c("fff0c8")); q=spline(WAY,14)
    for i,s in((20,1),(48,1),(120,-1),(134,1),(163,-1),(176,1)): x,y=q[i]; out=over(out,layer(lines([([(x-8*s,y+5),(x+54*s,y-26)],4,3)]),c("fff4dc")))
    return out
def wayglow():
    m=lines([(WAY,6,6)]); out=layer(np.clip(gaussian_filter(m,9)*1.1,0,.6),c("ff9a3c")); d=sum(np.exp(-((XX-x)**2+(YY-y)**2)/16**2) for x,y in WAY); e=sum(np.exp(-((XX-x)**2+(YY-y)**2)/6.5**2) for x,y in WAY); return over(out,layer(np.clip(d,0,1)*.6,WARM),layer(np.clip(e*1.4,0,1),c("fffbe8")),glow(962,1000,[(170,WARM,.3)]))
def wayshade(): return vignette(.6,(.02,.01,.08),960,560,720,1250,1.1)
# Letting go
def heaven(): return sky([(0,c("fff0c4")),(.2,c("ffb070")),(.42,c("e0508a")),(.68,c("4c1c70")),(1,c("0c0624"))],[(960,20,460,420,c("fffbe8"),.95),(960,520,240,560,c("ffb478"),.55)],80,5,((60,280,2.4,.55),(28,160,1.8,.5)),1.45)
def rays(): return over(*[blur(shaft(960,-160,960+s*900,1080,50,w,c(q),k,int(9+w)),7) for s,w,q,k in((-.75,150,"ffd0a0",.24),(-.3,120,"ffe8c0",.28),(.34,130,"ffe0b8",.28),(.8,160,"ffc0a0",.22),(0,190,"fff4d8",.26))])
def dissolve(which):
    """One of them, coming apart upwards. Near the ground he is still nearly whole."""
    old=which=="old"
    if old: k=sitting("forebear",head=(.12,2.33),face=(44,8,5),eyes="happy",mouth=.9,ears=((16,8,.95),(14,14,.95)),scarf=((.36,1.3,.62),(.42,1.0,.68),(.38,.7,.66)))
    else: k=sitting("heir",head=(.12,2.36),face=(44,8,-5),eyes="shut",mouth=.8,ears=((20,4,1.),(14,8,1.)))
    s=1 if old else -1; px=(196,190)[not old]; x=(704,1216)[not old]; l=k.render(x,1006,px,[((.55*s,.8,.3),c("ffdca4"),1.15),((-.8*s,.1,.5),c("5a40d0") if old else c("c03a7a"),.42)],c("3a2470")*.9,[((.6*s,.9,0),c("fffbe0"),1.),((-1*s,.6,0),c("ff8ac0"),.7)],flip=not old,seed=7,lift=.1)
    a=l[...,3].copy(); ys,xs=np.where(a>.5); lo,hi=ys.min(),ys.max(); up=np.clip(1-(YY-lo)/(hi-lo),0,1); side=np.clip(((x-XX)*s)/(px*2.2),0,1); face=np.exp(-(((XX-x-px*.12*s)/(px*.62))**2+((YY-1006+px*2.33)/(px*.55))**2)**2); f=up*.45+side*.95-face*.5; n=.5+.5*noise(26,5+old,4); gone=smooth(-.05,.05,f*1.02-.30-n*.62); out=l.copy(); out[...,3]=a*(1-gone); e=np.exp(-((f*1.02-.30-n*.62)/.05)**2)*a; out=over(out,layer(e*(1-gone)*.9,c("fff0b8")))
    g=np.random.default_rng(9+old); w=(gone*a+e*.8+a*.015); p=np.where(w.ravel()>.02)[0]; pw=w.ravel()[p]; m=15000; i=g.choice(p,m,p=pw/pw.sum()); py,px_=np.unravel_index(i,w.shape); lift=g.exponential(1,m)*(26+190*up[py,px_]**1.2)*g.random(m)**.6; t=np.clip(lift/480,0,1); X=px_+np.sin(lift/80+g.random(m)*2)*lift*.14+(960-px_)*t*.7+g.normal(0,2+lift*.05); Y=py-lift; col=mix(l[py,px_,:3]*1.15+.08,np.zeros((m,3))+c("ffe8a0"),np.clip(t*1.6+.25*g.random(m),0,1)); L=g.uniform(4,11,m)*(1-.4*t); o=np.argsort(-lift); vx=np.cos(lift/80)*.4+(960-px_)/1600; return hairs(out,X[o],Y[o],vx[o],np.full(m,-1.),L[o],(L*.2+.6)[o],tone(col)[o],.85)
def rising():
    g=np.random.default_rng(3); n=1500; y=g.uniform(-20,800,n); w=50+(800-y)*.30; x=960+np.sin(y/120)*30+g.normal(0,1,n)*w; L=g.uniform(5,20,n); t=np.clip((800-y)/560,0,1); col=mix(np.where(g.random((n,1))<.5,c("8fb4ff"),c("ff8a4a")),np.zeros((n,3))+c("fff0b8"),np.clip(t+g.normal(0,.2,n),0,1)); return hairs(blank(),x,y,g.normal(0,.35,n),np.full(n,-1.),L,L*.2+.7,col,.8)
def heavenfloor():
    m=smooth(996,1002,YY+3*noise(40,3,2,(3,1))); return paint(rock(m,c("5c3c70"),[((960,560,200),c("ffb070"),2.2,430)],c("120838"),60,9,.6,14,(2.6,.5),.3),((12,80,2,.55),(6,34,1.6,.5)),0,.03,4)
def heavenglow(): return over(glow(960,40,[(620,c("ffb868"),.24),(280,c("fffbe8"),.38)]))
def heavenshade(): return vignette(.7,(.04,.01,.12),960,420,720,1250,1.1)
# And the lamp, which is lit again
def morning(): return sky([(0,c("2c3a8c")),(.26,c("7a5cb0")),(.44,c("f0808c")),(.56,c("ffc27c")),(.64,c("ffeab4")),(1,c("7a5aa0"))],[(1330,630,620,230,c("fff8d8"),.9),(250,130,560,260,c("1c246c"),.5)],46,4)
MORN=[((.65,-.6,.35),c("ffd498"),1.1),((-.8,.0,.45),c("c04c98"),.32)]; MA=c("2c2468")
PICTURES={
 "1 found":[("sky",shaft_,()),("patches",patches,()),("patchglow",patchglow,()),("sides",walls_,(0,)),("floor",ground,()),("old",smallold,()),("young",smallyoung,()),("glow",foundglow,()),("shade",foundshade,()),("front",walls_,(1,)),("motes",dust,(190,c("ffdc9a"),5,(1.2,4),(.25,.9),(960,680,360)))],
 "2 scarf":[("sky",warmdark,()),("far",bokeh,()),("young",bigyoung,()),("old",bigold,()),("glow",closeglow2,()),("shade",close2shade,()),("motes",dust,(150,c("ffe0a0"),8,(1.6,6),(.3,.95),(960,420,460),(760,480,1120,820)))],
 "3 the way":[("sky",sky,([(0,c("2a2a7c")),(.12,c("8a5cb0")),(.22,c("ff9c8a")),(.32,c("ffd8a0")),(.45,c("b07ab0")),(.62,c("4a4490")),(1,c("16163c"))],[(960,270,760,120,c("fff0c8"),.7)],24,3)),("cloud0",worldcloud,(0,)),("walls far",worldwalls,(0,)),("walls",worldwalls,(1,)),("cloud1",worldcloud,(1,)),("caves",caves,()),("earth",earth,()),("way",way,()),("wayglow",wayglow,()),("shade",wayshade,()),("motes",dust,(130,c("ffecd0"),5,(1.1,3)))],
 "4 letting go":[("sky",heaven,()),("beams",rays,()),("floor",heavenfloor,()),("rising",rising,()),("old sparks",dissolve,("old",)),("young sparks",dissolve,("young",)),("glow",heavenglow,()),("shade",heavenshade,()),("motes",dust,(170,c("fff0c0"),11,(1.4,5)))],
 "5 the lamp":[("sky",morning,()),("stars",stars,(90,5)),("far",towers,([(1610,452,70),(1770,560,44),(420,520,54),(1180,585,30)],c("7a5a9c"),c("f4b098"),[((-.2,-.4,.4),c("ffd0a0"),.7)],4)),("cloud0",clouds,(0,("e8b0a0","a884c0","b884a8"),MORN)),("cloud1",clouds,(1,("b8849c","7a64b8","7a5698"),MORN)),("cloud2",clouds,(2,("7a5a98","4c4098","34286a"),MORN)),
  ("ledge",ledge,(c("6a5c84"),MORN+[((LX,LY,170),c("ffb050"),1.3,260)],MA,(24,7,(c("fff4ea"),c("a890e0")),(0,W)))),("glowback",glow,(LX,LY,[(300,c("ff7a2c"),.16),(120,WARM,.2)])),("lamp",lamp,(True,MORN+[((LX,LY,40),c("ffb050"),1.2,160)],MA,c("2c2440"),True,(8,4,(c("fff6ee"),c("b8a0e8"))))),("glow",halo,(LX,LY,.7,.6)),("front",frame,("100c30",(14,8,(c("ffe0dc"),c("7a5cb0"))),.5,(.04,.02,.14))),("motes",dust,(190,c("fff4dc"),12,(1.4,5.5)))]}
if __name__=="__main__": run(PICTURES)
