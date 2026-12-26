"""The four pictures of the Heir's opening: waking at the top of the world, and starting down.
python tools/story_art/heir.py OUT [picture ...]"""
from places import *
from cats import *
V=lambda x: np.zeros((H,W,3),np.float32)+np.asarray(x,np.float32)
WARM=c("ffb650"); PALE=c("fff2cc")
def lantern(x,y,s=1.,glass=c("ffd070")):
    """A small lantern, burning."""
    dk=c("171019"); fr=tubes([([(x-24*s,y+34*s),(x+24*s,y+34*s)],12*s,12*s),([(x-24*s,y-34*s),(x+24*s,y-34*s)],12*s,12*s),([(x-22*s,y-34*s),(x-22*s,y+34*s)],5*s,5*s),([(x+22*s,y-34*s),(x+22*s,y+34*s)],5*s,5*s),([(x-15*s,y-44*s),(x,y-54*s),(x+15*s,y-44*s)],9*s,9*s),([(x-13*s,y-56*s),(x-10*s,y-74*s),(x,y-80*s),(x+10*s,y-74*s),(x+13*s,y-56*s)],4*s,4*s)],c("4a3428"),[((0,0,1),WARM,.5)],dk,.2,3,None,.2)
    d=np.hypot((XX-x)/(22*s),(YY-y-4*s)/(34*s)); g=layer(poly([(x-21*s,y-32*s),(x+21*s,y-32*s),(x+21*s,y+32*s),(x-21*s,y+32*s)]),mix(PALE,glass*c("ffb060"),np.clip(d*1.05,0,1)**1.3)); fl=layer(np.exp(-(((XX-x)/(7*s))**2+((YY-y-4*s-(XX-x)*.2)/(17*s))**2)**1.4),c("fffef0")); return over(g,fl,fr)
def halo(x,y,s=1.,k=1.): return glow(x,y,[(330*s,c("ff8a2c"),.16*k),(150*s,WARM,.26*k),(56*s,PALE,.42*k)])
# The quarters
L1,L2=(560,470),(1430,390)
def lit(k1=1.6,k2=1.4,z=150,r=330): return [((*L1,z),c("ffa848"),k1,r),((*L2,z),c("ffa848"),k2,r)]
def room():
    m=np.ones((H,W),np.float32); n=normals(gaussian_filter(np.minimum((XX+6*noise(200,3,2,(.2,3)))%118,14)*1.,1.6)*.9)+.22*np.dstack([noise(30,1,3,(.5,5)),noise(30,2,3,(.5,5)),np.zeros((H,W))]); n/=np.linalg.norm(n,axis=-1,keepdims=True); b=V(c("5c4040"))*(1+.25*noise(60,4,4,(.35,5)))[...,None]*(.4+.6*smooth(0,9,(XX+6*noise(200,3,2,(.2,3)))%118))[...,None]; l=layer(m,tone(light(b,n,lit(1.5,1.3,170,360)+[((1005,300,160),c("7fb8ff"),.55,260)],c("1c1a48")*.9))); l=paint(l,((20,150,2,.55),(9,70,1.6,.5)),1.57,.025,5); return blur(over(l,layer(poly([(0,196),(W,190),(W,216),(0,222)]),c("0e0c24")*.9),layer(poly([(0,598),(W,600),(W,620),(0,622)]),c("0e0c24")*.9)),2.2)
def window():
    """High up, with ice grown in from its corners."""
    x0,y0,x1,y1=850,150,1160,430; t=np.clip((YY-y0)/(y1-y0),0,1); view=mix(V(c("1d3f8a")),V(c("f2a6b0")),t**1.6); cl=smooth(.1,.7,noise(46,3,4,(2.4,1))+t*1.5-1.05); view=mix(view,V(c("ffe2d2")),cl*.85); w=layer(poly([(x0,y0),(x1,y0),(x1,y1),(x0,y1)]),view); g=np.random.default_rng(3); e=np.minimum.reduce([np.hypot((XX-a)/1.25,YY-b) for a,b in((x0,y0),(x1,y0),(x0,y1),(x1,y1))]); ice=smooth(-.1,.4,(104-e)/104+.12*noise(26,5,3)); w=over(w,layer(ice*w[...,3]*.93,mix(c("f4fbff"),c("7fb6ee"),np.clip(.35+.3*noise(18,6,3)+(e-40)/160,0,1))))
    for a,b,sx,sy in((x0,y0,1,1),(x1,y0,-1,1),(x0,y1,1,-1),(x1,y1,-1,-1)): n=34; w=hairs(w,a+sx*g.uniform(0,70,n),b+sy*g.uniform(0,60,n),sx*g.random(n),sy*g.random(n),g.uniform(12,38,n),2.6,V(c("ffffff"))[0,:n]*g.uniform(.8,1,(n,1)),.7)
    fr=tubes([([(x0-8,y0-20),(x0-8,y1+20)],34,34),([(x1+8,y0-20),(x1+8,y1+20)],34,34),([(x0-20,y0-8),(x1+20,y0-8)],34,34),([(x0-24,y1+10),(x1+24,y1+10)],44,44),([(1005,y0),(1005,y1)],13,13),([(x0,290),(x1,290)],12,12)],c("4a3440"),[((*L1,200),c("ffa848"),1.8,420),((*L2,200),c("ffa848"),1.8,420),((1005,290,40),c("8fc4ff"),.8,130)],c("16142e"),.2,4,None,.3)
    return over(glow(1005,300,[(300,c("6ea8ff"),.20)]),w,frost(fr,9,5,(c("f4fbff"),c("88aee0"))))
def bunks(near):
    """Rows of them. Someone folded every blanket."""
    out=blank(); g=np.random.default_rng(8+near); r=random.Random(8+near); amb=c("17163e")*(.9,.5)[near]; L=lit(1.9,1.8,(230,420)[near],(290,330)[near])
    for x0,x1,ys in (((-60,330,(330,560,790)),(385,745,(330,560,790)),(1220,1580,(330,560,790)),(1635,2000,(330,560,790))),((-60,290,(690,940)),(1670,1990,(690,940))))[near]:
        for y in ys:
            y+=r.uniform(-4,4); bl=poly(spline([(x0+16,y+2),(x0+20,y-26),(x0+80,y-33),((x0+x1)/2,y-29),(x1-120,y-31),(x1-24,y-28),(x1-16,y+2)])+[(x1-16,y+6),(x0+16,y+6)]); pil=lines([([(x1-108,y-40),(x1-76,y-46),(x1-42,y-40)],40,38)]); fold=poly([(x0+36,y-52),(x0+132,y-55),(x0+136,y-28),(x0+34,y-26)])
            for m,col,s in((bl,c("7a5a68"),1),(pil,c("b09a90"),2),(fold,c(r.choice(("8a4a4a","56608a","7a6a4a"))),3)): h=np.minimum(distance_transform_edt(m>.5),20); n=normals(gaussian_filter(np.sqrt(h*40),2)*1.1)+.25*np.dstack([noise(22,s+int(y),3,(2,.7)),noise(22,s+9+int(y),3,(2,.7)),np.zeros((H,W))]); n/=np.linalg.norm(n,axis=-1,keepdims=True); out=over(out,layer(m,tone(light(V(col),n,L,amb))))
            out=over(out,tubes([([(x0,y+14),(x1,y+14)],25,25)],c("6a4634"),L,amb,.2,int(x0)+int(y)&255,None,.25))
        out=over(out,tubes([([(x+9,min(ys)-150),(x+9,H+30)],22,22) for x in(x0,x1-18)],c("6a4634"),L,amb,.2,int(x0)&255,None,.25))
    return blur(paint(out,((9,46,2,.55),(4,22,1.6,.5)),.0,.03,4+near,1.5),(1.4,8)[near])
def hooks(): return tubes([([(560,-20),(560,398)],5,5),([(1430,-20),(1430,322)],5,5)],c("3a2a30"),[((0,.9,.3),WARM,.7)],c("100c1c"),.1,3)
def lamps(): return over(lantern(*L1,1.25),lantern(*L2,1.15))
def bed():
    """His own, in the middle, with the blanket thrown about."""
    L=[((*L1,280),c("ffb050"),2.1,470),((1005,260,300),c("7fb0ff"),.55,520)]; amb=c("1c1a48"); wood=tubes([([(600,914),(1340,914)],38,38),([(636,914),(636,H+30)],32,32),([(1304,914),(1304,H+30)],32,32)],c("6e4630"),L,amb,.4,5); mt=poly(spline([(622,904),(626,866),(690,852),(960,850),(1240,852),(1310,866),(1318,904)])); mat=layer(mt,tone(light(V(c("a08a80")),normals(gaussian_filter(np.sqrt(np.minimum(distance_transform_edt(mt>.5),26)*52),2)),L,amb)))
    pil=lines([([(1150,836),(1210,824),(1282,838)],66,60)]); pl=layer(pil,tone(light(V(c("cbb8a4")),normals(gaussian_filter(np.sqrt(np.minimum(distance_transform_edt(pil>.5),32)*64),2)),L,amb)))
    cl=poly(spline([(628,858),(760,846),(960,848),(1110,852),(1128,884),(1118,960),(1106,1012),(1060,990),(1010,1018),(950,1000),(890,1026),(820,1000),(760,1022),(690,998),(640,1012),(618,950)])); f=np.sin(XX/21+noise(90,3,2)*2.2)*smooth(870,1000,YY)*7+noise(50,4,3)*5+np.minimum(distance_transform_edt(cl>.5),16); n=normals(gaussian_filter(f,3),1.1); st=np.maximum(smooth(.80,.95,np.sin(YY/15.5+noise(200,5,2)*.5)),smooth(.84,.96,np.sin(XX/27+.6+noise(200,8,2)*.4)))*.8; b=mix(V(c("b8404a")),V(c("f0a860")),st); cloth=paint(layer(cl,tone(light(b,n,L,amb))),((9,44,2,.5),(4,22,1.7,.5)),1.4,.03,6,1.5); return over(paint(over(wood,mat,pl),((9,44,2,.5),(4,20,1.6,.5)),0,.025,5,1),cloth)
def floor():
    m=smooth(1000,1006,YY); b=V(c("5a3c34"))*(1+.3*noise(50,3,3,(5,.4)))[...,None]*(.45+.55*smooth(0,7,(XX+(XX-960)*(YY-1010)*.002)%96))[...,None]; return paint(layer(m,tone(light(b,V((.0,-.75,.65)),[((700,820,200),c("ffa848"),1.5,480)],c("16143a")))),((9,90,2,.5),),0,.03,4)
def asleep():
    k=curled("heir",eyes="calm",mouth=.7,ears=((34,6,.9),(40,16,.9)),face=(12,2,-20),head=(.98,.72,.74)); return over(shadow([(880,858,230,16)],.55),k.render(872,864,98,[((-.75,.6,.5),c("ffc070"),1.2),((.6,.7,.2),c("6aa0ff"),.42)],c("33296a")*.75,[((.5,.9,0),c("9fc8ff"),.7)],seed=4,dull=.9))
def quartersglow(): return over(halo(*L1,1.25),halo(*L2,1.15))
def quartersshade(): return vignette(.72,(.012,.01,.045),900,620,560,1220,1.2)
# The painting: the user wants the one on the wall left as it was, flakes and all
LIT=(818,790)
def wall():
    L=[((*LIT,210),c("ffae50"),2.5,430),((1950,-100,500),c("5a6ad8"),.35,700)]; l=bricks(np.ones((H,W),np.float32),c("8a6a58"),L,c("16143c"),(210,96),4,5,.42,.26); l=paint(l,((22,100,2,.5),(10,46,1.8,.5),(4,20,1.2,.45)),.1,.028,3); r=random.Random(4); cr=[]
    for _ in range(9):
        p=[(r.uniform(0,W),r.uniform(0,H))]; [p.append((p[-1][0]+r.uniform(-30,40),p[-1][1]+r.uniform(14,60))) for _ in range(6)]; cr.append((p,5,1.5))
    return over(l,layer(lines(cr)*.75,c("0b0818")))
def painting():
    """The one who climbed, in flat old paint, and five round patches gone too dark to make out."""
    sl=c("5e8099"); part=lambda pts,w0,w1,col: layer(lines([(pts,w0,w1)]),col); dk=mix(sl,np.array([20,30,44])/255,.55); sc=c("cfc4a0"); ink=c("1b2632")
    im=over(part([(1250,80),(1236,1000)],15,15,c("77654a")),part([(1130,690),(1072,770),(1080,860),(1160,908),(1236,880)],70,9,dk),part([(1188,450),(1166,540),(1156,620),(1162,690)],120,146,sl),part([(1196,480),(1228,430),(1246,372)],33,27,sl),part([(1160,520),(1204,540),(1246,520)],33,27,sl),part([(1160,716),(1206,742),(1244,712)],38,28,sl),part([(1150,720),(1186,800),(1240,800)],38,28,sl))
    im=over(im,layer(poly(spline([(1140,440),(1132,392),(1150,350),(1200,338),(1250,352),(1264,396),(1254,440),(1200,458),(1140,440)]),spline([(1146,366),(1128,310),(1136,276),(1152,278),(1168,314),(1180,350)]),spline([(1220,346),(1240,300),(1262,276),(1276,288),(1270,326),(1256,372)])),sl),part([(1172,398),(1196,400)],11,11,ink),part([(1222,402),(1244,404)],11,11,ink),part([(1140,462),(1200,474),(1250,460)],30,30,sc),part([(1146,470),(1096,500),(1050,488),(1006,520)],24,16,sc)); r=random.Random(12)
    for x,y in((1452,250),(1500,390),(1440,530),(1496,670),(1446,810)):
        im=over(im,layer(np.clip((1-np.hypot((XX-x)/50,(YY-y)/48))*48,0,1),c("3a3229")))
        for _ in range(7): a,b=r.uniform(-24,24),r.uniform(-24,24); im=over(im,layer(np.clip((1-np.hypot((XX-x-a)/13,(YY-y-b)/11))*11,0,1),c(r.choice(("463c30","2f2922","4d4234")))))
    g=np.random.default_rng(3); n=np.asarray(Image.fromarray((g.random((90,160))*255).astype("uint8")).resize((W,H),Image.BICUBIC)).astype(np.float32)/255+.35*np.asarray(Image.fromarray((g.random((270,480))*255).astype("uint8")).resize((W,H),Image.BICUBIC)).astype(np.float32)/255
    d=np.hypot(XX-LIT[0],YY-LIT[1]); im=im.copy(); im[...,:3]=tone(im[...,:3]*(c("5a5a90")+c("ffc07a")*(1.35/(1+(d/560)**2.4))[...,None])); im[...,3]*=smooth(1.05,.99,n)*.9; return paint(im,((7,30,1.6,.4),(3,14,1.2,.4)),1.4,.03,5)
def looker():
    """The Heir from the side, with the lantern held up as high as he can."""
    x,g,s=500,1190,228; k=sitting("heir",head=(.1,2.4),face=(38,26,-7),eyes="awe",look=(.4,.8),mouth="o",ears=((14,20,.9),(20,2,.9)),arms=[[(.12,1.66,.5,.19),(.5,1.4,.78,.18),(.92,1.62,.74,.17),(1.18,2.0,.62,.19)],[(.3,1.6,-.25,.17),(.62,1.4,-.1,.16),(.86,1.5,.1,.17)]])
    f=k.render(x,g,s,[((.95,.25,.42),c("ffc070"),1.25),((-.5,.7,.4),c("5a68d8"),.32)],c("2e2458")*.72,[((1,.2,0),c("fff0c0"),.8),((-1,.3,0),c("6a7cf0"),.55)],seed=5); return f
def paintglow(): return over(halo(*LIT,1.5,.62))
def paintshade(): return vignette(.75,(.012,.008,.04),930,600,600,1250,1.2)
# The edge
def dawn(): return sky([(0,c("33408e")),(.24,c("8060a8")),(.42,c("f08a92")),(.56,c("ffc890")),(.66,c("ffe6b8")),(1,c("a86a9c"))],[(1420,610,600,230,c("fff6d4"),.9),(300,120,600,260,c("2c2f7c"),.5)],46,3)
def edgetowers(): return towers([(1610,452,70),(1770,560,44),(420,520,54),(1180,585,30)],c("7a5a9c"),c("f0a4a0"),[((-.2,-.4,.4),c("ffd0a0"),.7)],4)
SUNSET=[((.55,-.75,.35),c("ffd8a4"),1.0),((-.8,.1,.4),c("f0708a"),.35)]
def bank(i,pal="dawn"):
    b,a,deep=[(c("e09a90"),c("a080c0"),c("b078a4")),(c("b87a9c"),c("7a64b8"),c("7a5698")),(c("7c5498"),c("4c4098"),c("34286a"))][i]; return blur(cumulus((650,735,860)[i],(22,30,38)[i],b,SUNSET,a*.9,(11,12,13)[i],(.6,.85,1.25)[i],(260,220,170)[i],deep),(1.6,.8,0)[i])
def girder():
    L=[((.6,-.75,.3),c("ffd0a8"),1.25),((-.6,.3,.5),c("a050a0"),.3)]; am=c("2c2466")*.9; m=poly([(-40,722),(500,732),(980,744),(1010,752),(1064,748),(1082,764),(1120,760),(1100,776),(1050,784),(1030,804),(-40,806)]); l=paint(bricks(m,c("5c4a70"),L,am,(130,44),6,4,.5,.3),((9,50,2,.5),(4,24,1.6,.5)),0,.03,5,2); t=tubes([([(160,800),(160,960)],24,20),([(480,800),(484,940)],22,18),([(770,800),(766,900)],20,14),([(150,930),(420,850),(640,806)],15,15),([(-40,H),(60,930),(190,810)],90,70)],c("4a3c64"),L,am,.3,7); cb=tubes([([(1064,762),(1048,822),(1020,868),(975,905)],8,5),([(1010,800),(996,840),(966,866),(920,890)],7,4),([(700,804),(684,860),(656,900),(612,934)],7,4),([(330,804),(320,840),(300,860)],7,4)],c("3a2c50"),L,am,.2,8); return frost(over(t,cb,l),17,6,(c("fff6ee"),c("b48ad0")),(0,1112))
def blown():
    """On his feet at the end of it, leaning on the wind, with his tail streaming out behind."""
    k=Cat("heir",[(.42,1.72,0,.45),(.25,1.3,0,.52),(.05,.92,0,.6),(-.05,.72,0,.58)],[(-.45,.86,-.05,.44),(-1.05,1.02,-.1,.45),(-1.6,.92,-.1,.42),(-2.15,1.12,-.1,.36),(-2.6,1.0,-.1,.22)],(.62,2.18,0),(44,8,8),ears=((52,14,1.05),(-26,14,1.05)),arms=[[(.42,1.5,.42,.18),(.7,1.2,.62,.17),(1.02,1.18,.5,.18)],[(.55,1.5,-.25,.17),(.95,1.42,-.1,.16),(1.2,1.5,.1,.17)]],legs=[[(-.12,.6,.28,.3),(-.2,.32,.34,.21),(-.02,.13,.42,.16)],[(.12,.6,-.25,.29),(.3,.34,-.25,.2),(.5,.13,-.2,.16)]],eyes="set",look=(.8,.1),mouth=-.5)
    return k.render(916,748,92,[((.6,.72,.4),c("ffe0b4"),1.15),((-.7,-.2,.5),c("c0487a"),.35)],c("4a2f7a")*.75,[((.8,.6,0),c("fff4d8"),.95),((-.9,.4,0),c("ff9aa8"),.5)],seed=6)
def wind(): return rain(60,c("fff2ea"),8,(140,460),.34,0,(1.,2.8),True,.9)
def edgefront(): return over(vignette(.5,(.07,.03,.16),1000,520,640,1250,1.1),leaves([(-40,1130,60,1.2),(180,1160,80,.9)],[c("1c1440"),c("281a4c")],5,13,(180,380),.06,10))
# Down
def down(): return sky([(0,c("4a4aa0")),(.25,c("a870b4")),(.5,c("ff9f92")),(.72,c("ffd2a8")),(1,c("e87f98"))],[(960,430,560,330,c("fff4d6"),.8)],40,5)
def shaftwalls():
    r=random.Random(14); ps=[]; tb=[]; L=[((960,430,240),c("ffb8a0"),2.1,560),((0,.8,.5),c("c04a80"),.25)]; am=c("251c58")
    for s in(-1,1):
        p=[(960+s*(960-250*r.uniform(.5,1)),y+(k*68)) for y in range(-40,H+60,70) for k in(0,1) if not r.seed(y*2+s) ]; ps.append(p+[(960+s*1000,H+40),(960+s*1000,-40)])
        for y in(130,420,760,980): e=r.uniform(120,250); tb.append(([(960+s*860,y),(960+s*(960-250-e),y+r.uniform(-5,5))],24,18)); tb.append(([(960+s*(960-230-e),y),(960+s*(960-226-e),y+r.uniform(50,140))],7,4))
    l=paint(rock(poly(*ps),c("54407a"),L,am,80,15,.8,20,(1,1.7),.3),((14,70,2,.55),(6,32,1.6,.5)),1.5,.03,5,3); return frost(over(l,tubes(tb,c("4a3868"),L,am,.3,6),tubes([sag((250,120),(1720,40),120,10)],c("3a2c58"),L,am,.2,7)),13,8,(c("fff2ec"),c("c08ac8")))
def pole(): return paint(tubes([([(953,-40),(953,H+40)],27,27)]+[([(935,y),(971,y)],22,22) for y in(150,480,810)],c("6a5078"),[((-.85,-.3,.35),c("ffd0b0"),1.5),((.9,.2,.3),c("f0608a"),.6)],c("2c1f5c"),.2,4),((5,50,2,.5),),1.57,.03,4)
HUG=[(.44,.95,.45,.19),(.2,.66,.72,.18),(-.1,.60,.74,.165),(-.25,.70,.5,.175)]
def sliding(arms):
    k=Cat("heir",[(.62,1.12,0,.46),(.70,.62,0,.54),(.66,.05,0,.62),(.56,-.28,0,.6)],[(1.0,-.36,-.1,.46),(1.62,-.12,-.15,.47),(1.98,.5,-.15,.43),(2.05,1.15,-.15,.36),(1.88,1.75,-.15,.2)],(.58,1.6,.05),(-14,12,10),ears=((10,-6,1.08),(6,-6,1.08)),arms=arms,legs=[[(.42,-.45,.4,.3),(.12,-.72,.5,.2),(-.02,-1.05,.3,.17)],[(.75,-.62,.3,.28),(.62,-1.0,.4,.19),(.42,-1.25,.35,.16)]],eyes="happy",mouth=1.); k.flat=False
    return k.render(953,800,142,[((-.75,.5,.45),c("ffdcb4"),1.15),((.8,-.2,.4),c("e0487c"),.42)],c("52307c")*.75,[((-1,.4,0),c("fff4dc"),.8),((.9,.5,0),c("ffa0a0"),.7)],seed=7)
def slider():
    """Going down it fast, hugging the pole, with his fur and tail blown up over him, and enjoying it."""
    return sliding([HUG,[(.44,1.0,-.3,.18),(.2,1.12,-.42,.17),(-.1,1.2,-.3,.165),(-.24,1.22,-.02,.175)]])
def polefront():
    """The pole again, over the arm that goes behind it, but not over the one that comes round the front."""
    l=pole().copy(); near=sliding([HUG])[...,3]*(YY>800-142*1.02); l[...,3]*=(1-gaussian_filter(near,.8))*smooth(800-142*2.3,800-142*2.2,YY)*(YY<985); return l
def rushing(): return rain(90,c("fff0e6"),2,(120,430),.36,0,(1.6,4.6))
def swallow(): return blur(cumulus(985,24,c("e4a0a0"),[((0,-1,.3),c("fff0dc"),.7),((-.8,.2,.4),c("f0708a"),.3)],c("a86ab0")*.9,17,.95,150,c("b0609c")),7)
PICTURES={
 "1 the quarters":[("sky",room,()),("window",window,()),("bunks",bunks,(0,)),("hooks",hooks,()),("lanterns",lamps,()),("floor",floor,()),("bed",bed,()),("heir",asleep,()),("front",bunks,(1,)),("glow",quartersglow,()),("shade",quartersshade,()),("motes",dust,(130,c("ffe0a4"),5,(1.2,3.6)))],
 "2 the painting":[("sky",wall,()),("painting",painting,()),("heir",looker,()),("lantern",lantern,(818,790,1.35)),("glow",paintglow,()),("shade",paintshade,()),("motes",dust,(140,c("ffd690"),8,(1.4,5)))],
 "3 the edge":[("sky",dawn,()),("far",edgetowers,()),("cloud0",bank,(0,)),("cloud1",bank,(1,)),("cloud2",bank,(2,)),("beam",girder,()),("heir",blown,()),("wind",wind,()),("front",edgefront,()),("motes",dust,(200,c("ffffff"),12,(1.4,5)))],
 "4 down":[("sky",down,()),("cloud0",bank,(0,)),("cloud1",bank,(1,)),("sides",shaftwalls,()),("pole",pole,()),("heir",slider,()),("pole front",polefront,()),("rushing",rushing,()),("swallow",swallow,()),("motes",dust,(150,c("fff6ee"),9,(1.4,5)))]}
if __name__=="__main__": run(PICTURES)
