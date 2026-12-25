"""The five pictures of the scene when the Forebear lights the lamp, each in layers from back to front.
python tools/story_art/lamp.py OUT [picture ...]"""
from paint import *
from concurrent.futures import ProcessPoolExecutor
import os
WARM=hexc("ffce6e"); PALE=hexc("fff0c4"); ROPE=hexc("e2dabd"); ROPE2=hexc("a9ad9c"); LX,GY=1085,876
SKY=[(130,2.4,80),(80,2,85),(42,1.4,75),(20,.35,70)]; BIG=[(46,2.2,110),(24,2.4,120),(12,1.2,110)]; STONE=[(30,2,130),(15,2.4,140),(8,1,130)]
def sky(stops,lights,j=4.5): return dabs(gradient([(a,hexc(c)) for a,c in stops],[(x,y,rx,ry,hexc(c),k) for x,y,rx,ry,c,k in lights]),SKY,j,1,.12)
def stars(n,seed=3,low=520):
    r=random.Random(seed); im=blank(); d=ImageDraw.Draw(im)
    for _ in range(n): x,y,s=r.uniform(0,W),low*r.random()**1.3,r.choice((2,2,3,4)); d.rectangle((x,y,x+s,y+s),fill=(200,218,232,r.randint(50,190)))
    return im
def far(cols):
    im=blank(); d=ImageDraw.Draw(im); r=random.Random(4)
    def tower(x,top,w,col):
        d.rectangle((x-w/2,top+60,x+w/2,H),fill=col)
        for i in range(9):
            y=top+60+i*r.uniform(34,60); e=r.uniform(.2,.9)*w; s=r.choice((-1,1)); d.rectangle((min(x,x+s*(w/2+e)),y,max(x,x+s*(w/2+e)),y+r.uniform(12,34)),fill=col)
        d.rectangle((x-w*.32,top+24,x+w*.32,top+70),fill=col); d.line((x,top-40,x,top+30),fill=col,width=5)
    for (x,t,w),c in zip(((1610,452,64),(1770,560,40),(420,520,48),(1180,585,26)),cols): tower(x,t,w,hexc(c)+(255,))
    return dabs(im,[(26,2,110),(13,2,120)],4,2)
def cloud(i,cols,light=None):
    top,amp,seed,sc,n=[(640,22,11,.55,200),(725,30,12,.8,190),(845,38,13,1.15,150)][i]; im=clouds(top,amp,*(hexc(c) for c in cols),seed,sc,n)
    if light: im=relight(im,*light)
    return dabs(im,BIG,5,20+i)
def ledge(top,low,lines,light=None,frost=False):
    m=Image.new("L",(W,H),0); d=ImageDraw.Draw(m); r=random.Random(9)
    d.polygon([(560,905),(700,880),(1240,872),(1400,890),(1455,930),(1455,985),(1360,1000),(1330,H),(640,H),(622,1010),(560,985)],fill=255)
    for _ in range(26): x=r.uniform(560,1440); w=r.uniform(24,90); d.rectangle((x,r.uniform(868,884),x+w,900),fill=255)
    for x,l in((590,60),(655,30),(1390,70),(1425,35)): d.line((x,980,x+3,980+l),fill=255,width=7)
    d.polygon([(1240,960),(1700,915),(1702,929),(1240,985)] if not frost else [(1240,960),(1560,1010),(1556,1026),(1240,985)],fill=255)
    if not frost: d.line((1640,922,1640,990),fill=255,width=6)
    d.polygon([(300,960),(640,925),(640,948),(300,974)] if not frost else [(430,946),(640,925),(640,948),(424,960)],fill=255); d.line((330,965,332,1040),fill=255 if not frost else 0,width=5)
    im=shade(m,lambda x,y: ramp((y-872)/70,hexc(top),hexc(low))); d=ImageDraw.Draw(im)
    for _ in range(60): x=r.uniform(640,1330); y=r.uniform(930,1070); d.rectangle((x,y,x+r.uniform(20,80),y+r.uniform(6,20)),fill=hexc(r.choice(lines))+(255,))
    if not frost: cable(d,(330,965),(640,985),70,6,hexc(low)+(255,),r,3); cable(d,(1450,975),(1690,925),60,6,hexc(low)+(255,),r,3)
    else: cable(d,(1450,975),(1470,1200),10,6,hexc(low)+(255,),r,2)
    if light: im=relight(im,*light)
    out=dabs(im,STONE,5,3)
    return Image.alpha_composite(out,snow(out,18,(430,1560),7)) if frost else out
def snow(im,depth,span,seed):
    """Frost along every upper edge of a layer."""
    a=np.asarray(im)[...,3]>128; s=np.zeros((H,W,4)); r=np.random.default_rng(seed); wob=np.interp(np.arange(W),np.arange(0,W+40,40),r.uniform(.35,1.2,len(np.arange(0,W+40,40))))
    for k in range(depth):
        shifted=np.zeros_like(a); shifted[k:]=a[:H-k] if k else a
        above=np.zeros_like(a); above[k+1:]=a[:H-k-1]; edge=a&shifted&~above; keep=(wob*depth>k)
        c=lerp(hexc("f3f6f4"),hexc("a9c0cd"),k/depth); s[edge&keep[None,:]]=(*c,255)
    s[:, :span[0]]=0; s[:,span[1]:]=0
    return dabs(Image.fromarray(s.astype("uint8"),"RGBA"),[(9,2,150),(5,1.5,150)],3,seed)
def lamp(lit,dark="0d1828",glass=("2c4457","4c6c7d"),scrap=False):
    im=blank(); d=ImageDraw.Draw(im); c=hexc(dark)+(255,); x,g=LX,GY
    d.line((x,g,x,g-250),fill=c,width=10); d.polygon([(x-34,g+4),(x+34,g+4),(x+16,g-20),(x-16,g-20)],fill=c); d.line((x-20,g-196,x+20,g-196),fill=c,width=7)
    k=46; y=g-292; d.polygon([(x,y-k),(x+k,y),(x,y+k),(x-k,y)],fill=c); k=30; d.polygon([(x,y-k),(x+k,y),(x,y+k),(x-k,y)],fill=hexc(glass[0])+(255,)); d.polygon([(x,y-k),(x+k,y),(x,y)],fill=hexc(glass[1])+(255,))
    if lit: im=relight(im,x,y,190,WARM,.7)
    im=dabs(im,[(10,2.5,140),(6,1,140)],4,5)
    if scrap:
        e=ribbon([(x-2,g-168),(x+26,g-160),(x+48,g-138),(x+80,g-142)],10,6,ROPE,ROPE2,12,3); s=blank(); q=ImageDraw.Draw(s)
        for i in range(3): q.line((x-10,g-176+i*8,x+10,g-172+i*8),fill=tuple(int(v) for v in lerp(ROPE,ROPE2,i/3))+(255,),width=7)
        im=Image.alpha_composite(im,dabs(Image.alpha_composite(e,s),[(7,2,140),(4,1.2,140)],4,7))
    return im
def front(col,light=None,frost=False):
    im=blank(); d=ImageDraw.Draw(im); r=random.Random(21); c=hexc(col)+(255,)
    for x,w,b in((-20,110,H),(80,44,820),(110,46,640),(146,26,540),(160,30,300),(1880,60,H),(1846,40,560),(1822,30,360),(1800,26,190)): d.rectangle((x,-10,x+w,b),fill=c)
    for x,y,w in((60,250,190),(40,470,250),(90,640,90),(1740,150,120),(1790,400,90)): d.rectangle((x,y,x+w,y+26),fill=c); d.line((x+w-14,y+20,x+w-14,y+r.uniform(60,130)),fill=c,width=6)
    cable(d,(120,-10),(760,-20),150,11,c,r,3); 
    if frost: cable(d,(170,120),(250,560),-30,8,c,r,2); cable(d,(1500,-20),(1560,330),20,8,c,r,2)
    else: cable(d,(170,120),(520,-20),120,8,c,r,2); cable(d,(1500,-20),(1810,220),130,8,c,r,2)
    cable(d,(1190,-20),(1830,90),190,11,c,r,4)
    out=dabs(im,[(28,2,140),(13,2.2,140),(7,1,130)],4,8)
    return Image.alpha_composite(out,snow(out,9,(100,1850),8)) if frost else out
def back(ground=GY+6,cx=880,scale=1.0,warm=0):
    """The Forebear sitting with his back to us, so there is no face."""
    m,d=big(); P=lambda pts:[((cx+a*scale)*2,(ground+b*scale)*2) for a,b in pts]
    tube(d,P(spline([(20,-22),(-60,-12),(-120,-10),(-172,-22),(-200,-58),(-196,-92)])),58*scale,14*scale)
    d.polygon(P(spline([(-66,0),(-76,-34),(-66,-88),(-44,-136),(-34,-160),(34,-160),(44,-136),(63,-88),(74,-34),(64,0)])),fill=255)
    d.polygon(P(spline([(-36,-150),(-49,-176),(-50,-206),(-38,-223),(0,-228),(38,-223),(50,-206),(49,-176),(36,-150)])),fill=255)
    for s in(-1,1): d.polygon(P(spline([(s*40,-206),(s*50,-244),(s*49,-268),(s*38,-272),(s*25,-250),(s*12,-222)])),fill=255)
    def col(x,y):
        t=(y-(ground-270*scale))/270/scale; c=ramp(t,hexc("86b0c9"),hexc("2f5678")); tail=np.clip((cx-60*scale-x)/125/scale,0,1)[...,None]; c=c*(1-tail)+np.array(hexc("0d1a2c"))*tail
        rim=np.clip((x-cx+8*scale)/46/scale,0,1)[...,None]*np.clip((ground+4-y)/120/scale,0,1)[...,None]*(.42+warm*.4); return c*(1-rim)+np.array(WARM if warm else hexc("dfe8dc"))*rim
    z=max(3,int(16*scale)); body=dabs(shade(small(m),col),[(z,2.4,120),(max(3,z//2),2.2,130),(max(2,z//3),1,120)],4,6)
    s=Image.new("RGBA",(W*2,H*2),(0,0,0,0)); d=ImageDraw.Draw(s); d.polygon(P([(-41,-160),(41,-164),(45,-140),(-44,-134)]),fill=hexc("d9d2b6")+(255,))
    for k in range(-40,42,11): d.line(P([(k,-138),(k+9,-160)]),fill=hexc("a49f88")+(255,),width=max(1,int(4*scale)))
    e=ribbon([(cx+a*scale,ground+b*scale) for a,b in((34,-150),(78,-166),(112,-150),(146,-163),(176,-150))],9*scale,12*scale,ROPE,ROPE2,14,3)
    return Image.alpha_composite(body,dabs(Image.alpha_composite(small(s),e),[(max(3,int(9*scale)),2,130),(max(2,int(5*scale)),1.2,130)],4,7))

def face():
    """Close up, looking up at the lamp on the right."""
    m,d=big(); A=-.16; ox,oy=740,560
    def P(pts,turn=True):
        out=[]
        for x,y in pts:
            if turn: x,y=x*math.cos(A)-y*math.sin(A),x*math.sin(A)+y*math.cos(A)
            out.append(((ox+x)*2,(oy+y)*2))
        return out
    d.polygon(P(spline([(-205,120),(-262,330),(-350,560),(-400,760),(430,760),(372,560),(258,330),(196,120)]),False),fill=255)
    d.polygon(P(spline([(-176,190),(-206,60),(-210,-80),(-190,-190),(-130,-236),(0,-250),(130,-238),(192,-190),(214,-80),(206,60),(176,190)])),fill=255)
    for s,h in((-1,1),(1,.94)): d.polygon(P(spline([(s*188,-150),(s*236,-290*h),(s*246,-392*h),(s*206,-428*h),(s*150,-372*h),(s*92,-222)])),fill=255)
    def col(x,y): return ramp((y-140)/900,hexc("5287ab"),hexc("132a44"))
    im=solid(small(m),col,[((1,-.55),WARM,.9,1.5),((-1,-.4),hexc("2a4d70"),.7,1)],46); im=relight(im,1150,330,330,WARM,.5)
    im=dabs(im,[(54,2,105),(28,2.2,120),(14,1.4,120)],5,6)
    f=Image.new("RGBA",(W*2,H*2),(0,0,0,0)); d=ImageDraw.Draw(f); ink=hexc("0b1322")+(255,)
    for x,w in((-6,92),(140,76)):
        d.line(P([(x-w/2+14,-46),(x+w/2-14,-54)]),fill=ink,width=62)
        for e in((x-w/2+14,-46),(x+w/2-14,-54)): (u,v),=P([e]); d.ellipse((u-31,v-31,u+31,v+31),fill=ink)
        (u,v),=P([(x+w/2-20,-62)]); d.ellipse((u-11,v-11,u+11,v+11),fill=PALE+(255,))
    d.polygon(P([(70,4),(94,2),(91,13),(75,14)]),fill=hexc("22405c")+(255,))
    return Image.alpha_composite(im,small(f))
def face_scarf():
    ox,oy=740,560; tail=ribbon([(ox-170,oy+215),(ox-330,oy+180),(ox-440,oy+235),(ox-560,oy+190),(ox-680,oy+228)],38,46,hexc("a3a698"),hexc("66757e"),20,4,2,True)
    s=blank(); d=ImageDraw.Draw(s); top=spline([(-222,150),(-110,205),(20,214),(140,180),(214,118)]); low=spline([(-250,262),(-120,318),(24,326),(156,290),(244,216)])
    d.polygon([(ox+x,oy+y) for x,y in top]+[(ox+x,oy+y) for x,y in reversed(low)],fill=hexc("b9b59f")+(255,))
    for i in range(4,len(top)-6,7): d.line((ox+top[i][0]+18,oy+top[i][1]+3,ox+low[i][0]-10,oy+low[i][1]-3),fill=hexc("99988a")+(255,),width=6)
    s=relight(s,1060,680,330,WARM,.62)
    return Image.alpha_composite(dabs(tail,[(26,2,120),(13,2,130)],4,4),dabs(s,[(26,1.2,95),(13,1.6,120),(8,1,120)],5,7))
def closelamp():
    im=blank(); d=ImageDraw.Draw(im); x,y=1405,330; c=hexc("0c1524")+(255,); d.line((x,y+120,x,H),fill=c,width=40); d.rectangle((x-70,y+330,x+70,y+352),fill=c)
    for k,q in((196,c),(150,hexc("e9a94a")+(255,)),(118,hexc("ffd985")+(255,)),(70,hexc("fff4cf")+(255,))): d.polygon([(x,y-k),(x+k,y),(x,y+k),(x-k,y)],fill=q)
    im=dabs(relight(im,x,y+40,330,WARM,.45),[(28,2,120),(14,2,130),(8,.8,130)],5,5)
    d=ImageDraw.Draw(im); d.line((x-150,y,x+150,y),fill=c,width=9); d.line((x,y-150,x,y+150),fill=c,width=9); return im

def tower(x,top,s,col,seed,light=None):
    """A whole tower rising out of the clouds, with a lamp post on it."""
    im=blank(); d=ImageDraw.Draw(im); r=random.Random(seed); c=hexc(col)+(255,); w=120*s
    d.rectangle((x-w/2,top,x+w/2,H),fill=c); d.rectangle((x-w*.95,top,x+w*.95,top+34*s),fill=c); d.polygon([(x-w*.95,top+30*s),(x+w*.95,top+30*s),(x+w*.5,top+90*s),(x-w*.5,top+90*s)],fill=c)
    for i in range(9):
        y=top+(120+i*62)*s; e=r.uniform(.15,.7)*w; q=r.choice((-1,1)); d.rectangle((min(x,x+q*(w/2+e)),y,max(x,x+q*(w/2+e)),y+r.uniform(16,40)*s),fill=c)
    for q in(-1,1): d.line((x+q*w*.9,top+20*s,x+q*w*.9,top+r.uniform(70,150)*s),fill=c,width=max(1,int(5*s)))
    lx=x+34*s; d.line((lx,top,lx,top-112*s),fill=c,width=max(2,int(6*s))); k=21*s; ly=top-128*s; d.polygon([(lx,ly-k),(lx+k,ly),(lx,ly+k),(lx-k,ly)],fill=c); k*=.68; 
    if light: im=relight(im,lx,ly+30*s,200*s,WARM,.8)
    z=max(5,int(20*s)); im=dabs(im,[(z,2,120),(max(3,z//2),2,130)],4,seed)
    d=ImageDraw.Draw(im); d.polygon([(lx,ly-k),(lx+k,ly),(lx,ly+k),(lx-k,ly)],fill=PALE+(255,)); return im

def curled():
    """Asleep under the lamp, with his tail round him."""
    cx,g=868,884; m,d=big(); P=lambda pts:[((cx+a)*2,(g+b)*2) for a,b in pts]
    d.polygon(P(spline([(-118,0),(-136,-34),(-118,-78),(-66,-106),(4,-108),(66,-86),(104,-48),(112,0)])),fill=255); body=small(m)
    m,d=big(); tube(d,P(spline([(-112,-24),(-80,-6),(-10,-2),(70,-6),(138,-10),(176,-28)])),44,13); tail=small(m)
    m,d=big(); d.polygon(P(spline([(26,-12),(20,-50),(34,-82),(74,-94),(116,-84),(134,-52),(128,-16),(84,-4)])),fill=255)
    for a in(((36,-72),(22,-112),(30,-136),(46,-134),(60,-108),(70,-86)),((96,-86),(108,-118),(124,-136),(138,-128),(136,-98),(124,-66))): d.polygon(P(spline(a)),fill=255)
    head=small(m); L=[((1,-.9),WARM,.85,1.1),((-1,-.2),hexc("21405f"),.6,1)]; D=[(15,2.2,120),(8,2.2,130),(5,1,120)]
    base=lambda a,b:(lambda x,y: ramp((y-(g-130))/135,hexc(a),hexc(b)))
    out=dabs(solid(body,base("4a7696","234766"),L,16),D,4,6)
    def tc(x,y): return ramp((x-(cx-110))/230,hexc("35597a"),hexc("0a1322"))
    out=Image.alpha_composite(out,dabs(solid(tail,tc,[((.5,-1),WARM,.45,1.1)],8),D,4,7)); s=ribbon([(cx+30,g-30),(cx-6,g-52),(cx-60,g-70),(cx-118,g-94),(cx-176,g-86),(cx-226,g-108)],9,12,ROPE,ROPE2,14,3)
    out=Image.alpha_composite(out,dabs(relight(s,cx+60,g-60,150,WARM,.3),[(8,2,130),(5,1.2,130)],4,8)); out=Image.alpha_composite(out,dabs(solid(head,base("638fac","2b4f70"),L,12),D,4,9))
    e=Image.new("RGBA",(W*2,H*2),(0,0,0,0)); d=ImageDraw.Draw(e)
    for x in(56,98): d.line(P(spline([(x-11,-46),(x,-40),(x+11,-46)])),fill=hexc("0b1322")+(255,),width=8)
    d.polygon(P([(74,-31),(82,-31),(79,-26)]),fill=hexc("22405c")+(255,)); return Image.alpha_composite(out,small(e))
def things():
    im=blank(); d=ImageDraw.Draw(im); g=886; x=1210
    ROPES=(hexc("6d705f"),hexc("8f8d76"))
    for i in range(4):
        y=g-6-i*8; w=62-(i%2)*7; d.ellipse((x-w,y-17,x+w,y+13),fill=hexc("151e2b")+(255,)); d.ellipse((x-w,y-17,x+w,y+13),outline=ROPES[i%2]+(255,),width=9)
    d.line(spline([(x+50,g-6),(x+84,g+4),(x+118,g-2),(x+138,g+6)]),fill=ROPES[1]+(255,),width=8)
    d.line((1368,g+4,1246,g-206),fill=hexc("33465a")+(255,),width=8); d.polygon([(1240,g-196),(1228,g-246),(1255,g-206)],fill=hexc("5b7387")+(255,)); d.line((1238,g-200,1262,g-212),fill=ROPES[1]+(255,),width=9)
    return dabs(relight(im,LX,g-60,230,WARM,.45),[(8,2.2,130),(5,1.2,130)],4,5)

def heir():
    """Sitting upright at the end of the ledge, leaning out a little to look down. The head is the one from the user's own picture."""
    cx,g=668,890; P=lambda pts:[((cx+a)*2,(g+b)*2) for a,b in pts]; r=random.Random(6)
    def tufts(d,line,l0,l1,way,every=1):
        for i in range(1,len(line)-1,every):
            (x,y),(u,v)=line[i-1],line[i+1]; dx,dy=u-x,v-y; L=math.hypot(dx,dy) or 1; dx/=L; dy/=L; nx,ny=-dy*way,dx*way; x,y=line[i]; l=l0+(l1-l0)*i/len(line); l*=r.uniform(.6,1.25)
            d.polygon(P([(x-dx*6-nx*4,y-dy*6-ny*4),(x+dx*6-nx*4,y+dy*6-ny*4),(x+dx*l*.9+nx*l*.45,y+dy*l*.9+ny*l*.45)]),fill=255)
    m,d=big(); line=spline([(34,-26),(82,-16),(138,-14),(192,-30),(232,-66),(250,-112)]); tube(d,P(line),96,46)
    upper=[(x+v[0],y+v[1]) for (x,y),v in((q,(0,0)) for q in line)]; n=len(line)
    def off(i,s):
        x,y=line[i]; a=line[max(0,i-1)]; b=line[min(n-1,i+1)]; dx,dy=b[0]-a[0],b[1]-a[1]; L=math.hypot(dx,dy) or 1; w=(24+(11-24)*i/n)*s; return x-dy/L*w,y+dx/L*w
    for s in(-1,1): tufts(d,[off(i,s) for i in range(22,n)],10,20,s,3)
    for k in(-6,0,6): d.polygon(P([(250+k-7,-108),(250+k+7,-108),(254+k*1.6,-142+abs(k))]),fill=255)
    tail=small(m)
    # His neck is nearly as wide as his head, and he only gets wider at the haunches
    m,d=big(); chest=spline([(-58,-184),(-56,-150),(-54,-118),(-56,-86),(-54,-56),(-46,-28),(-42,2)]); spine=spline([(6,-182),(22,-148),(32,-114),(46,-82),(68,-56),(82,-30),(76,-4),(58,3)])
    d.polygon(P(chest+spine[::-1]),fill=255); tufts(d,spine[20:-20],5,12,-1,6); body=small(m)
    # Short arms, held in front of him, as long as they are in the menu picture
    def arm(pts,w0,w1):
        m,d=big(); q=P(spline(pts)); tube(d,q,w0,w1); x,y=q[-1]; k=w1*.64; d.ellipse((x-k*1.15,y-k,x+k*.9,y+k),fill=255); return small(m)
    near=arm([(-10,-128),(-24,-110),(-40,-98),(-56,-92)],42,32); fararm=arm([(-44,-134),(-60,-122),(-72,-114),(-82,-110)],36,28)
    m,d=big(); d.polygon(P(spline([(10,-4),(12,-34),(30,-62),(58,-62),(80,-36),(82,-10),(66,3),(30,4)])),fill=255); d.ellipse([v for q in P([(-10,-12),(38,6)]) for v in q],fill=255); haunch=small(m)
    D=[(13,2.2,120),(7,2.2,130),(4,1,120)]; src=Image.open(os.path.join(os.path.dirname(os.path.abspath(__file__)),"../menu-art/heir.webp")).convert("RGB").crop((745,262,872,388)); a=np.asarray(src).astype(float)
    O=tuple(np.median(a[84:98,40:85].reshape(-1,3),axis=0)); low=hexc("9a4a1c"); paw=hexc("4a261c")
    bc=lambda x,y: ramp((y-(g-120))/130,O,low); tc=lambda x,y: ramp((x-(cx+44))/120,low,hexc("17131c")); lc=lambda k:(lambda x,y: ramp((cx-20-x)/60,lerp(O,low,k),lerp(O,low,min(1,k+.55))))
    soft=[((1,-.7),hexc("eda04a"),.28,1.3),((-1,.2),hexc("a8551f"),.35,1.2)]
    out=dabs(solid(tail,tc,[((1,-1),hexc("9a8f96"),.22,1.3)],8),D,4,6)
    for part,base,l,dp in((fararm,lc(.55),[],6),(body,bc,soft,13),(haunch,lambda x,y: ramp((y-(g-70))/75,lerp(O,low,.35),lerp(low,paw,.35)),[((.3,-1),hexc("e59a48"),.42,1.2),((-1,0),hexc("7a3c1e"),.5,1.1)],9),(near,lc(.12),[((-1,-.2),hexc("e59a48"),.25,1.3),((1,.1),hexc("7a3c1e"),.55,1)],6)):
        out=Image.alpha_composite(out,dabs(solid(part,base,l,dp),D,4,8))
    from scipy.ndimage import label,binary_fill_holes,gaussian_filter
    orange=(a[...,0]-a[...,2]>95)&(a[...,0]>120); lab,k=label(orange); mask=binary_fill_holes(lab==np.argmax(np.bincount(lab.ravel())[1:])+1).astype(float)
    # Only the head, fading into the neck. Below the chin on the left is the arm he holds the pole with.
    yy,xx=np.mgrid[0:a.shape[0],0:a.shape[1]]; mask*=np.clip((112-yy)/26,0,1); mask[(yy>58)&(xx<17)]=0; head=Image.fromarray(np.dstack([a,gaussian_filter(mask,.6)*255]).astype("uint8"),"RGBA")
    head=head.resize((int(head.width*1.12),int(head.height*1.12)),Image.LANCZOS).rotate(22,Image.BICUBIC,expand=True); im=blank(); im.paste(head,(cx-17-head.width//2,g-196-head.height//2)); return Image.alpha_composite(out,im)

NIGHT=[(0,"050a17"),(.3,"0b1930"),(.55,"1b3a57"),(.68,"2d5570"),(1,"0c1c30")]
def lit(x,y,s=1.0): return [(int(330*s),WARM,.26),(int(150*s),WARM,.34),(int(62*s),PALE,.75)]
PICTURES={
 "1 arrival":[("sky",sky,([(0,"0c1a30"),(.3,"1b3757"),(.52,"44708c"),(.62,"8fb0b5"),(.7,"5b8196"),(1,"20405c")],[(1330,640,620,200,"d9dfc4",.75),(1330,640,240,90,"f2ecd0",.6)])),
  ("far",far,(("6f939f","83a5ac","5f8799","a9bfb9"),)),("cloud0",cloud,(0,("e6e6cf","89a9b1","527a92"))),("cloud1",cloud,(1,("bdd0cb","5f8a9e","2f5876"))),("cloud2",cloud,(2,("86aab6","3a6582","183450"))),
  ("ledge",ledge,("2f4c62","0a1424",("0f1d30","14263b","081020"))),("lamp",lamp,(False,)),("forebear",back,()),("front",front,("060d1a",)),("motes",motes,(150,(225,235,232),5,50,170))],
 "2 light":[("sky",sky,(NIGHT,[(1405,330,700,520,"7d6a4c",.6)])),("far",far,(("173049","1a354f","152c45","1f3c56"),)),("cloud1",cloud,(1,("46708a","1f4560","0f2740"),(1405,700,620,WARM,.45))),("cloud2",cloud,(2,("2c5470","16324c","0a1a2e"),(1405,900,560,WARM,.35))),
  ("glowback",glow,(1405,330,[(620,hexc("d98f3c"),.3),(330,WARM,.4)])),("lamp",closelamp,()),("forebear",face,()),("scarf",face_scarf,()),("glow",glow,(1405,330,[(460,WARM,.16),(170,PALE,.6)])),("motes",motes,(120,(255,222,150),5,60,210,(3,4,5,7),(1180,480,380),(500,330,960,620)))],
 "3 answer":[("sky",sky,([(0,"040915"),(.35,"0a1a33"),(.58,"1a3d5c"),(.66,"33607a"),(1,"0c1c30")],[(1560,650,520,130,"5f8a96",.5)])),("stars",stars,(260,)),("glowfar",glow,(1566,574,[(150,WARM,.22),(48,WARM,.55),(14,PALE,1)])),
  ("tower far",tower,(1560,600,.42,"2c5169",6)),("spark",glow,(1574,546,[(70,WARM,.3),(24,WARM,.75),(9,PALE,1)])),("cloud0",cloud,(0,("6f98a8","34607a","1d4560"),(1574,660,170,WARM,.45))),("tower",tower,(430,560,1.15,"0c1828",8,True)),("forebear",back,(562,392,.36,1)),("cloud1",cloud,(1,("5b8aa1","2b5873","123049"),(470,790,430,WARM,.6))),("cloud2",cloud,(2,("3f6c87","1a3c57","09182a"),(470,900,420,WARM,.45))),("glow",glow,(469,413,lit(0,0))),("motes",motes,(110,(210,226,236),5,40,130))],
 "4 rest":[("sky",sky,(NIGHT,[(1330,650,620,150,"4d7788",.5)])),("stars",stars,(220,)),("far",far,(("234760","2a5069","1f4159","335a70"),)),("cloud0",cloud,(0,("5f8a9e","2f5b76","1b425e"))),("cloud1",cloud,(1,("426f89","1f4763","112d47"),(LX,760,420,WARM,.4))),("cloud2",cloud,(2,("315a75","15344e","09182a"),(LX,880,460,WARM,.4))),
  ("ledge",ledge,("2a4258","080f1c",("0c1728","101f33","060c18"),(LX,890,430,WARM,.95,.24))),("glowback",glow,(LX,GY-292,[(420,WARM,.18),(190,WARM,.25)])),("lamp",lamp,(True,"0d1626",("ffdf93","fff4cf"))),("things",things,()),("forebear",curled,()),("glow",glow,(LX,GY-292,[(230,WARM,.14),(66,PALE,.65)])),("front",front,("040914",)),("motes",motes,(130,(222,228,226),5,40,150))],
 "5 centuries later":[("sky",sky,([(0,"8296a4"),(.35,"a9b9c0"),(.56,"d5d9d4"),(.64,"e9e5d8"),(1,"b9c6cb")],[(1330,600,620,240,"fbf3df",.8)],3.5)),("far",far,(("aebcc1","c0cbcd","a5b5bc","d3d8d5"),)),("cloud0",cloud,(0,("fffaf0","d5dadb","b7c5cc"))),("cloud1",cloud,(1,("f4f4ef","bccad0","96abb8"))),("cloud2",cloud,(2,("dbe5e8","9fb4c0","6f8a9b"))),
  ("ledge",ledge,("7b8d99","2c3b49",("3a4a58","445664","263441"),None,True)),("lamp",lamp,(False,"2c3843",("4e5f6b","78909b"),True)),("heir",heir,()),("front",front,("222e3a",None,True)),("motes",motes,(260,(255,255,255),12,90,230,(3,4,5,6),None,(590,620,720,900)))]}
def go(j): n,f,a=j; return n,f(*a)
if __name__=="__main__":
    want=[p for p in PICTURES if len(sys.argv)<3 or p[0] in sys.argv[2:]]
    with ProcessPoolExecutor(12) as pool: jobs={p:[pool.submit(go,j) for j in PICTURES[p]] for p in want}
    for p in want:
        o=f"{sys.argv[1]}/{p}"; os.makedirs(o,exist_ok=True); out=blank()
        for i,q in enumerate(jobs[p]): n,l=q.result(); l.save(f"{o}/{i:02d} {n}.png"); out=Image.alpha_composite(out,l)
        out.convert("RGB").save(f"{sys.argv[1]}/{p}.png")
