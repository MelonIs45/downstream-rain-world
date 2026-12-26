"""The five pictures of the Forebear's opening: his home, the flood, and how he came to be at the bottom of the world.
python tools/story_art/forebear.py OUT [picture ...]"""
from places import *
from cats import *
V=lambda x: np.zeros((H,W,3),np.float32)+np.asarray(x,np.float32)
# Home: late sun through a garden of stone bowls
SUN=(860,250)
def homesky(): return sky([(0,c("e58a62")),(.22,c("f8b878")),(.45,c("fbe0a0")),(.7,c("8fc4a4")),(1,c("2c6e76"))],[(*SUN,520,330,c("fff6cc"),.95),(1700,120,500,260,c("c2607a"),.6),(120,160,480,300,c("cf6a70"),.55)],40,2)
def bowl(l,x,y,w,fog,air,seed,lamps):
    """A stone bowl of water on its stem, seen a little from above, with a garden growing over its rim."""
    h=w*.40; u=(XX-x)/w; v=(YY-y)/h; m=np.clip((1-np.hypot(u,v))*w*.5,0,1)*(YY>y); nz=np.sqrt(np.clip(1-u*u-v*v,0,1)); st=w*(.13+.06*np.clip((YY-y-h)/600,0,1)+.10*np.exp(-np.clip(YY-y-h*.75,0,None)/(w*.16))); su=(XX-x)/st; ms=np.clip((1-np.abs(su))*st*.6,0,1)*(YY>y+h*.6); tx=noise(w*.12,seed,4)*.22; ty=noise(w*.12,seed+1,4)*.22
    n=np.where((m>.5)[...,None],np.dstack([u+tx,v*.85+ty,nz+.15]),np.dstack([su*.95+tx,ty,np.sqrt(np.clip(1-su*su,0,1))+.1])); n/=np.linalg.norm(n,axis=-1,keepdims=True); base=V(c("6e7f86"))*(1+.22*noise(w*.2,seed+3,3))[...,None]; base=mix(base,V(c("3f7a4c")),smooth(.0,.9,noise(w*.16,seed+4,3)+(1-np.clip(v,0,1))*1.1-.5)); s=layer(np.maximum(m,ms),tone(light(base,n,lamps,c("35406e")*.75)))
    s=paint(s,((w*.05,w*.3,2,.55),(w*.022,w*.13,1.8,.55)),0,.03,seed,1.5,1.5); e=np.hypot(u,(YY-y)/(w*.07)); rim=layer(np.clip((1-e)*w*.07,0,1),mix(c("ffe9ae"),c("7d8c7e"),smooth(-.4,.9,u))); wat=layer(np.clip((.93-e)*w*.07,0,1),mix(c("fff3c4"),c("4fb0a4"),smooth(-.5,.8,u+.2*noise(30,seed+6,2,(4,.4))))); s=over(s,rim,wat); g=np.random.default_rng(seed); k=int(w*1.5)
    a=g.uniform(0,2*math.pi,k); a=a[np.argsort(np.sin(a))]; gx,gy=x+np.cos(a)*w*.97,y+np.sin(a)*w*.07; lit=np.clip(.55-np.cos(a)*.35+g.normal(0,.2,k),0,1)[:,None]; col=c("1f5a4c")*(1-lit)+c("e6d877")*lit; dn=(np.sin(a)>.1)&(g.random(k)<.6); s=hairs(s,gx,gy,g.normal(0,.35,k),np.where(dn,1.,-1.),g.uniform(.03,.13,k)*w*np.where(dn,1.5,1),w*.008+1,col,.9)
    s[...,:3]=mix(s[...,:3],V(air),np.full((H,W),fog,np.float32)); return over(l,s)
def farbowls():
    l=blank(); L=[((-.35,-.6,.45),c("ffd898"),.8)]
    for x,y,w,s in((250,430,150,1),(1180,420,130,2),(1560,450,170,3),(690,400,190,4)): l=bowl(l,x,y,w,.62,mix(c("fbd79a"),c("9cc8a6"),.45),s,L)
    return blur(l,2.5)
def bowls():
    l=blank(); L=[((-.2,-.75,.35),c("ffcf86"),1.35),((.9,.2,.3),c("5a6cd8"),.35)]
    for x,y,w,s in((95,610,235,7),(800,600,250,9)): l=bowl(l,x,y,w,.12,c("f4cf96"),s,L)
    return l
def homefalls(): return falling([(330,352,640,1000),(208,226,650,990),(556,572,620,990),(1012,1040,628,1010),(978,990,638,960)],c("fffbe0"),c("8fd6c4"),3,.95)
DX,DY,DR=1590,800,142
def bank():
    """The hill on the right: a step in the sun, and his round front door behind it."""
    top=[(800,1120),(880,1010),(970,952),(1080,930),(1240,926),(1370,918),(1412,850),(1450,720),(1520,610),(1640,540),(1800,492),(1960,470)]; m=poly(spline(top)+[(W+40,H+20),(790,H+20)]); L=[((-.75,-.6,.4),c("ffcf80"),1.1),((.5,.3,.5),c("3c4ad0"),.25)]; n=normals(noise(120,4,4)*22+np.minimum(distance_transform_edt(m>.5),80)*.6,.9); l=layer(m,tone(light(mix(V(c("5c9448")),V(c("123a4a")),np.clip((YY-640)/480+(XX-1500)/1300,0,1)),n,L,c("2f4a78")*.65))); l=paint(l,((22,90,2.2,.6),(10,44,2,.6)),-.5,.035,4,3); C=[c("143f48"),c("2f6e48"),c("8fae4e"),c("ffe48a")]
    l=grass(l,[(1420,900),(1500,650),(1640,585),(1960,510)],1700,46,C[:3],7,.11,-.15,420); l=grass(l,[(a,b+6) for a,b in top],1000,34,C[1:],5,.12,-.12)
    # The tunnel, round and going back into the hill, with a light on somewhere inside
    d=np.hypot(XX-DX,YY-DY); a=np.arctan2(YY-DY,XX-DX); q=np.clip(d/DR,0,1); back=np.hypot(XX-DX-26,YY-DY-14)/64; r=np.where(back<1,0,1); ang=np.arctan2(YY-DY-10,XX-DX-18); depth=np.clip((d-52)/(DR-52),0,1); w=V(c("7a4a34"))*(.75+.35*noise(26,3,4,(1,1)))[...,None]*(.45+.75*smooth(-.9,.9,np.sin(ang)*.7-np.cos(ang)*.2))[...,None]; w=w*(c("ff9a4a")*1.5*(1-depth[...,None])**1.5+c("3a3a78")*.75*depth[...,None]+c("ffcf90")*.55*(smooth(.5,1,depth)*smooth(.1,.9,np.cos(ang)))[...,None]); far=mix(V(c("ffd890")),V(c("d8702e")),np.clip(np.hypot(XX-DX-30,YY-DY-26)/60,0,1)); tun=mix(w,far,smooth(1.12,.8,back)); l=over(l,paint(layer(np.clip((DR+4-d)*.8,0,1),tone(tun)),((9,46,2.2,.55),(4,22,1.8,.5)),0,.03,8,0,2.5))
    # Its frame: one ring of big stones
    k=15; t=(a/(2*math.pi)*k)%1; idx=np.floor(a/(2*math.pi)*k).astype(int)%k; g=np.random.default_rng(5); R0,R1=DR-4+g.uniform(-4,5,k)[idx],DR+44+g.uniform(-9,12,k)[idx]; e=np.minimum(np.minimum(t,1-t)*2*math.pi*DR/k,np.minimum(d-R0,R1-d)); ms=np.clip(e-2,0,1); h=np.sqrt(np.clip(np.minimum(e,17),0,None)*17); n=normals(gaussian_filter(h,1.6),1.1)+.22*np.dstack([noise(20,5,3),noise(20,6,3),np.zeros((H,W))]); n/=np.linalg.norm(n,axis=-1,keepdims=True); st=layer(ms,tone(light(V(c("9c9688"))*g.uniform(.75,1.1,k)[idx][...,None],n,L,c("40528c")*.7))); l=over(l,layer(np.clip(np.minimum(d-DR+6,DR+40-d)*.5,0,1),c("1c2436")),paint(st,((8,30,2,.5),(4,16,1.6,.5)),.3,.03,6,1))
    sx=[(1452,948),(1500,934),(1600,930),(1700,936),(1744,950),(1720,972),(1600,980),(1480,974)]; sm=poly(spline(sx+[sx[0]])); l=over(l,paint(layer(sm,tone(light(V(c("a09a88")),normals(gaussian_filter(np.minimum(distance_transform_edt(sm>.5),12)*1.4,2)),L,c("40528c")*.7))),((8,40,2,.5),(4,18,1.6,.5)),0,.03,7,1.5))
    gg=np.random.default_rng(3); vx=gg.uniform(-1,1,80); keep=np.abs(vx)>.35; vx=vx[keep]; m2=len(vx); l=hairs(l,DX+vx*DR*1.15,DY-np.sqrt(np.clip(1.6-vx**2,0,2))*DR*1.02,gg.normal(0,.12,m2),np.ones(m2),gg.uniform(30,110,m2),3.,np.array([c("2c6b48"),c("7fa84e"),c("dfd070")])[gg.integers(0,3,m2)],.9)
    l=grass(l,[(960,960),(1100,936),(1380,930),(1460,960)],620,26,C[1:3],8,.11,-.1,40); return grass(l,[(840,1070),(1000,985),(1240,972),(1500,1000),(1960,985)],2600,44,C[:3],6,.11,-.1,130)
def athome():
    k=sitting("forebear",head=(.12,2.32),face=(44,20,8),eyes="happy",mouth=.9,ears=((22,4,.92),(12,16,.92)))
    f=k.render(1262,938,104,[((-.8,.6,.45),c("ffe0a4"),.95),((.6,-.1,.6),c("d0602e"),.42)],c("3a4c9c")*.7,[((-1,.6,0),c("fff2c0"),.8)],flip=True,seed=3); g=np.random.default_rng(6); n=150; x=g.uniform(1130,1500,n)
    return hairs(over(shadow([(1310,936,160,11)],.6),f),x,g.uniform(938,950,n),g.normal(-.1,.3,n),np.full(n,-1.),g.uniform(12,34,n),2.6,np.array([c("2f6e48"),c("8fae4e"),c("d8cc6c")])[g.integers(0,3,n)],.9)
def homefront(): return over(leaves([(40,1130,78,1.6),(230,1150,95,1.15),(-20,820,30,1.1)],[c("0a2a3a"),c("0d3a42"),c("092030")],3,9),leaves([(1900,1150,100,1.2),(1990,1000,150,.8)],[c("0a2436"),c("12303e")],4,9),leaves([(300,-60,-80,1.1),(120,-40,-65,1.4),(1840,-50,-110,1.4)],[c("33203e"),c("4a2744")],5,11,(120,300),.12),leaves([(620,1140,92,.7),(760,1150,85,.55)],[c("124650"),c("0c3240")],6,5))


# The flood: the only light is a hole torn in the storm
TEAL=c("4fe0d8"); RUST=c("c4702e")
def storm(): return over(sky([(0,c("03090f")),(.3,c("06262e")),(.6,c("0c3c42")),(1,c("04141a"))],[(1240,210,430,230,c("7ff0e2"),.95),(1240,210,190,90,c("eafff6"),.8),(560,120,420,180,c("0a2a48"),.7)],70,5),blur(shaft(1240,120,900,1000,160,620,c("8ff4e6"),.38,4),6))
def terrace(near):
    """Stone steps with brown water coming over all of them."""
    steps=[[(-40,452,560),(560,528,1110),(1110,418,W+40)],[(-40,742,300),(1590,690,W+40)]][near]; out=blank(); L=[((1240,200,260),TEAL,(1.5,1.1)[near],900),((-.3,-.5,.6),RUST,(.22,.4)[near])]
    for q,(x0,y,x1) in enumerate(sorted(steps,key=lambda s:s[1])):
        r=random.Random(q+near*5); m=poly([(x0,y)]+[(x0+(x1-x0)*i/12,y+r.uniform(-9,9)) for i in range(1,12)]+[(x1,y),(x1+14,H+9),(x0-14,H+9)]); l=paint(rock(m,c(("31474c","1c2a2e")[near]),L,c("0a1e2a")*.9,70,3+q+near*7,.7,24,(1,1.6),.3),((14,60,2,.55),(6,30,1.6,.5)),1.4,.03,q+2,3)
        g=random.Random(q+20+near); xs=[]; x=x0
        while x<x1-20: w=g.uniform(24,130)*(1,1.5)[near]; xs.append((x,min(x1,x+w),y-6+g.uniform(-3,5),y+g.uniform(330,620)*(1,1.1)[near])); x+=w+g.uniform(-6,44)
        l=over(l,falling(xs,c(("8fd0c6","86b8a4")[near]),c(("6a4a2e","3a2416")[near]),q+8+near,.72,.55)); gg=np.random.default_rng(q); foam=np.clip(np.exp(-((YY-y-6-9*noise(40,q+3,2,(2,1)))/(11+7*noise(60,q+4,2)).clip(4))**2)*(.75+.5*noise(24,q+5,3,(1.6,1))),0,1)*m; n=int((x1-x0)*.07); fx=gg.uniform(x0,x1,n); l=over(l,paint(layer(foam,mix(c("d9fff2"),c("4d9a94"),np.clip(.5+.5*noise(50,q+6,3),0,1)*.6)),((6,30,2,.5),(3,16,1.6,.5)),0,.04,q+3,2)); l=hairs(l,fx,y+gg.normal(6,5,n),gg.normal(0,.12,n),np.ones(n),gg.uniform(20,130,n)*(1,.3)[near],1.8,mix(np.zeros((n,3))+c("e8fff4"),np.zeros((n,3))+c("7ab8ae"),gg.random(n)),.5,.4); out=over(out,l)
    return blur(out,(1.6,0)[near])
def water(i):
    y,amp,b,d,cr,s,sc=[(700,18,"4a4636","0c1c20","9ad8c8",3,.7),(806,26,"5c3f26","0c1114","bdf0de",5,1.),(975,30,"2c1c14","040608","7fb0a4",9,1.4)][i]
    return blur(sea(y,amp,c(b),c(d),c(cr),[((1240,150,300),TEAL,(1.5,1.35,.7)[i],850),((-.6,-.5,.5),RUST,.42)],c("142c38"),s,sc,(.8,1.,.7)[i]),(1.5,0,5)[i])
GRIP=(812,436)
def floodrope():
    """What he holds on to. It is coming apart where it goes round the post."""
    pts=[(452,250),(600,330),(720,398),(828,460),(876,560),(850,640),(890,720)]; L=[((.6,-.7,.4),TEAL,1.2),((-.7,.1,.5),RUST,.45)]; post=paint(tubes([([(436,170),(434,500),(440,830)],74,86)],c("2a3436"),L,c("0a1c26"),.35,3),((9,60,2,.55),(4,30,1.6,.5)),1.5,.03,3,3); arm=tubes([([(372,250),(436,246),(506,252)],34,34)],c("8a7850"),L,c("142830"),.3,5)
    l=over(post,tubes([(pts,17,14)],c("a08c5e"),L,c("1a2c34"),.2,4),arm); l=twist(l,pts,16,c("4a3e28"),c("dccb98"),9); return fray(l,pts,60,26,[c("d8caa0"),c("8a7a56")],5,2.4)
def clinging():
    """Pulled out flat by the water, with both hands on the rope."""
    k=Cat("forebear",[(.40,-.05,0,.47),(.95,-.36,0,.55),(1.55,-.62,0,.63),(1.95,-.74,0,.6)],[(2.3,-.82,-.05,.42),(2.85,-.72,-.1,.29),(3.3,-.45,-.1,.19),(3.6,-.08,-.1,.07)],(-.02,.32,.0),(-22,16,14),ears=((-34,22,.95),(46,26,.95)),arms=[[(.62,-.42,.52,.19),(.12,-.66,.66,.17),(-.48,-.52,.55,.165),(-.92,-.20,.35,.19)],[(.1,.0,-.45,.17),(-.6,-.05,-.35,.16),(-1.18,.10,-.1,.18)]],legs=[[(1.8,-.95,.4,.29),(2.25,-1.22,.45,.2),(2.62,-1.05,.4,.165)],[(2.0,-.5,-.3,.28),(2.5,-.42,-.35,.19),(2.85,-.22,-.3,.16)]],eyes="wide",look=(-.6,.5),mouth="o"); k.flat=False
    return k.render(938,436,118,[((.45,.75,.55),c("9ffcf0"),1.0),((-.7,-.35,.5),c("ff8a3c"),.42)],c("163a5e")*.8,[((.6,.8,0),c("d8fff6"),.9)],seed=4)
def lightning():
    l=blank(); r=random.Random(12)
    for x,y,n in((1130,-20,9),(1330,60,6)):
        p=[(x,y)]; [p.append((p[-1][0]+r.uniform(-46,52),p[-1][1]+r.uniform(18,46))) for _ in range(n)]; m=np.zeros((H,W),np.float32)
        def f(d,s): d.line([(a*s,b*s) for a,b in p],fill=255,width=5*s)
        m=mask(f); l=over(l,layer(np.clip(gaussian_filter(m,12)*2.2,0,.7),c("6ff0ea")),layer(m,c("f2fffb")))
    return l
# Under: one beam from the hole he fell through
def deepwater(): return sky([(0,c("0a5a5c")),(.4,c("043038")),(.75,c("031420")),(1,c("02060e"))],[(1500,-40,620,420,c("7df5d0"),.95),(1500,-60,300,190,c("f0fff0"),.8),(260,900,600,320,c("2a1236"),.7)],90,6,((50,260,2.4,.5),(24,140,1.8,.5)),.75)
def beams(): return over(blur(shaft(1560,-120,560,1080,150,420,c("7ff0c8"),.62,5,.7),5),blur(shaft(1500,-120,900,1120,40,120,c("dcffe8"),.40,8,.6),4),blur(shaft(1700,-120,1100,1100,70,240,c("5fd8c0"),.28,9,.6),8))
def wreck(near):
    g=np.random.default_rng(11+near); items=[]; r=random.Random(3+near); l=blank(); L=[((.6,-.75,.35),c("8ff4d0"),(.7,.35)[near]),((-.6,.5,.5),c("7a3060"),.3)]
    for _ in range((15,9)[near]):
        while True:
            x,y=g.uniform(-20,W+20),g.uniform(120,H)
            if abs(x-930)>(430,620)[near] or abs(y-560)>(330,460)[near]: break
        a=g.uniform(0,3.1); q=g.uniform(60,190)*(1,2.1)[near]; w=g.uniform(10,34)*(1,2)[near]; cs,sn=math.cos(a),math.sin(a); b=r.uniform(-.4,.4)*q; items.append(([(x-cs*q,y-sn*q),(x-sn*b,y+cs*b),(x+cs*q,y+sn*q)],w,w*r.uniform(.3,1)))
        if r.random()<.5: items.append(([(x+cs*q,y+sn*q),(x+cs*q+30,y+sn*q+50),(x+cs*q-20,y+sn*q+110),(x+cs*q+24,y+sn*q+170)],7*(1+near),2))
    return blur(paint(tubes(items,c(("2c5a5c","101a28")[near]),L,c(("0a3038","040812")[near]),.5,6+near),((8,40,2,.5),(4,20,1.5,.5)),0,.03,4),(3,13)[near])
def tumbling():
    """On his back and sinking, with the end of the rope still in his hand."""
    k=Cat("forebear",[(-.74,-.22,.05,.46),(-.28,.10,0,.54),(.3,.22,0,.62),(.82,.02,0,.6)],[(1.2,-.02,-.05,.42),(1.65,.28,-.1,.29),(1.92,.75,-.1,.19),(1.98,1.25,-.1,.07)],(-1.12,-.52,.16),(-4,6,-104),ears=((-8,8,.95),(40,8,.95)),arms=[[(-.42,.12,.5,.18),(-.5,.6,.6,.165),(-.24,1.0,.5,.18)],[(-.75,.2,-.3,.17),(-1.02,.62,-.2,.16),(-1.0,1.05,0,.18)]],legs=[[(.7,.4,.35,.28),(.62,.88,.45,.2),(.82,1.25,.4,.165)],[(.95,.3,-.3,.27),(1.1,.78,-.3,.19),(1.32,1.08,-.25,.16)]],eyes="tight",mouth="o"); k.flat=False; k.spin(-8)
    L=[((.62,.78,.12),c("9dffdc"),1.15),((-.5,.1,.8),c("4f9ab8"),.42)]; fig=k.render(930,600,112,L,c("0c3450")*.62,[((.6,.8,0),c("d2ffe8"),1.)],seed=5); pts=[(910,494),(850,400),(906,320),(860,236),(930,160),(900,90)]; rp=twist(tubes([(pts,13,9)],c("9a8a60"),[((.6,-.75,.3),c("b0ffdc"),1.2)],c("1a4048"),.2,3),pts,12,c("2c3a34"),c("f2f0cc"),10); return over(fray(rp,pts[-3:],40,46,[c("d8e8c0")],3,2,-1),glow(930,560,[(330,c("3fd8b0"),.16)]),fig)
def bubbles():
    g=np.random.default_rng(9); l=blank(); al=np.zeros((H,W),np.float32); hi=np.zeros((H,W),np.float32)
    for i in range(120):
        t=g.random(); x=800+t*620+g.normal(0,60+90*t); y=700-t*640+g.normal(0,60); r=g.choice([3,4,5,7,11,17,24],p=[.25,.22,.2,.14,.1,.06,.03]); R=r+3; x0,x1,y0,y1=int(x-R),int(x+R),int(y-R),int(y+R)
        if x0<0 or y0<0 or x1>=W or y1>=H: continue
        X,Y=XX[y0:y1,x0:x1]-x,YY[y0:y1,x0:x1]-y; d=np.hypot(X,Y); al[y0:y1,x0:x1]=np.maximum(al[y0:y1,x0:x1],np.clip(r-d+.5,0,1)*(.12+.75*smooth(r*.55,r,d)*smooth(-r,r*.8,X*.6-Y*.8))); hi[y0:y1,x0:x1]=np.maximum(hi[y0:y1,x0:x1],np.clip(r*.24+.6-np.hypot(X-r*.4,Y+r*.45),0,1))
    return over(layer(al,c("a8ffd8")),layer(hi,c("f6fff4")))
# The heaps: dark, but for the hole in the clouds above him
SPOT=(900,860)
def heapsky(): return sky([(0,c("07060f")),(.35,c("141228")),(.62,c("2c2748")),(.8,c("1a1830")),(1,c("06060c"))],[(900,560,430,330,c("7c78a8"),.75),(900,480,170,480,c("d2c8d6"),.38)],60,7)
def farheap(): return blur(heap([(-40,650),(240,590),(520,690),(900,740),(1200,680),(1500,600),(1960,660)],c("2a2846"),[((900,300,200),c("b8b0d0"),.9,520)],c("121226"),2,44,180,None,.6),3)
def wall():
    """The bottom of a wall, with the pipe that threw him out."""
    r=random.Random(3); m=poly([(1340,-10)]+[(1340+r.uniform(-60,40)*(1 if i%2 else .2),i*62) for i in range(1,18)]+[(W+20,H+9),(W+20,-10)]); L=[((840,560,260),c("cfc6e6"),1.9,760),((.2,.9,.4),c("2f6a70"),.18)]; l=paint(bricks(m,c("454664"),L,c("101022"),(170,74),3,5,.5,.3),((13,60,2,.55),(6,30,1.7,.5)),1.5,.03,4,3)
    v=(YY-328)/107; pm=np.clip((1-np.abs(v))*107,0,1)*(XX>1176)*(XX<1480); fl=0*pm; vv=np.where(fl>.5,(YY-328)/124,v).clip(-.99,.99); n=np.dstack([-.25+.12*noise(40,5,3),vv,np.sqrt(1-vv*vv)]); b=V(c("5e6276"))*(1+.3*noise(46,6,4,(.5,1.6)))[...,None]; b=mix(b,V(c("6e4a3a")),smooth(.3,1.4,noise(60,7,3,(.4,2))+.2)*.4); t=paint(rag(layer(np.maximum(pm,fl),tone(light(b,n,L,c("16162e")))),2.5,18,4),((11,60,2,.55),(5,28,1.7,.5)),1.5,.03,5); e=np.hypot((XX-1176)/44,(YY-328)/107); ring=layer(np.clip((1.12-e)*44,0,1),mix(c("a8a4c0"),c("2c2c48"),smooth(-90,90,YY-318))); hole=layer(np.clip((1-e)*44,0,1),mix(c("05050c"),c("2a2a46"),smooth(330,450,YY)))
    drip=falling([(1150,1172,420,760),(1186,1196,424,640),(1130,1137,410,700)],c("b8b4c8"),c("4c4c68"),4,.8,.6); g=np.random.default_rng(2); n=26; out=over(t,ring,hole,drip,l); return hairs(out,g.uniform(1138,1214,n),g.uniform(408,430,n),g.normal(0,.12,n),np.ones(n),g.uniform(16,120,n),2.6,np.array([c("3a3040"),c("6a5a50"),c("8a8078")])[g.integers(0,3,n)],.9)
def nearheap(): return heap([(-40,980),(230,925),(520,872),(760,850),(1040,852),(1290,905),(1600,950),(1960,960)],c("6c6078"),[((890,430,420),c("f2e6da"),3.2,400),((-.8,-.3,.4),c("3a5a9a"),.2)],c("0f0e20"),5,50,420,[c("5a4a4a"),c("6c6478"),c("3c4a60"),c("7a6450"),c("2c2838")],.75)
def lying():
    """Out cold, with the rope wound round his neck."""
    k=curled("forebear",eyes="tight",ears=((44,-6,.9),(50,20,.9)),face=(14,6,-30),head=(1.0,.68,.72),scarf=((.55,.5,.9),(.2,.45,1.45),(-.3,.3,1.75),(-.8,.12,1.8),(-1.35,.1,1.75)))
    return over(shadow([(890,866,220,20)],.7),k.render(890,874,98,[((-.15,.95,.42),c("fff0de"),.98),((.8,.1,.5),c("5a70c0"),.25)],c("232a58")*.8,[((-.4,1,0),c("fff6ec"),.8)],seed=6))
def heapfront(): return blur(heap([(-40,1010),(220,1000),(460,1066),(900,1100),(1400,1080),(1700,1000),(1960,960)],c("0c0a16"),[((900,500,300),c("6a6090"),.35,500)],c("05050c"),9,80,160,[c("08070f"),c("12101e")],.5),9)
def spot(): return over(blur(shaft(900,-60,890,960,110,300,c("e8dcea"),.34,4,.5),7))
def spotshade(): return vignette(.86,(.01,.01,.03),900,720,430,1150,1.15)
# Up: the first thing he sees
def cleft(): return sky([(0,c("fff0d2")),(.2,c("f6bfa4")),(.42,c("b57aa8")),(.7,c("4b4690")),(1,c("16163c"))],[(960,60,260,300,c("fffbe6"),.95)],30,8)
def cliff(near):
    """Two walls, one on each side, running up and away."""
    foot,peak=((350,105),(660,250))[near]; r=random.Random(6+near); ps=[]; tb=[]
    for s in(-1,1):
        e=[peak+(foot-peak)*(y/H)**1.25+r.uniform(-1,1)*(9,20)[near] for y in range(0,H+61,30)]; p=[(960+s*x,i*30-15) for i,x in enumerate(e)]; ps.append(p+[(960+s*1100,H+30),(960+s*1100,-30)])
        for i in range((9,11)[near]): y=(i/11)**.85*H+20; q=.35+.8*y/H; x=peak+(foot-peak)*(y/H)**1.25; a=r.uniform(24,90)*q*(.7,1.1)[near]; tb.append(([(960+s*(x+60),y+r.uniform(-4,4)),(960+s*(x-a),y)],22*q,15*q)); tb.append(([(960+s*(x-a*.7),y),(960+s*(x-a*.7),y+r.uniform(30,120)*q)],6*q,3*q)) if r.random()<.7 else None
        for o in(130,330): tb.append(([(960+s*(peak*1.2+o*.35),-20),(960+s*(foot+o),H+20)],(12,22)[near],(26,54)[near])) if near else None
    m=poly(*ps); L=[((960,-40,120),c("ffd9b4"),(1.5,1.55)[near],(620,430)[near]),((-.2,.8,.5),c("3a5cd0"),(.35,.16)[near])]; per=np.clip((np.abs(XX-960)-0)/700,0,1); l=rock(m,c(("6a5c9c","37325e")[near]),L,c(("4a3f86","12123a")[near]),(46,84)[near],5+near,.8,18,(.9,2.3),.32); l=paint(l,((15,90,2.2,.6),(7,44,1.8,.55)),1.5,.035,7,4); return blur(over(l,tubes(tb,c(("5a4a88","2a2650")[near]),L,c(("40387a","0e0e30")[near]),.3,8)),(2.2,0)[near])
def cleftcloud(near):
    l=cumulus((60,150)[near],30,c("fff0e0"),[((0,-1,.3),c("fff4dc"),.55),((-.8,.3,.4),c("f09aa8"),.35)],c("b48ac0")*.85,14+near,.62,170,c("8a70b8")); l=l.copy(); l[...,3]*=np.clip(((330,470)[near]-YY)/(200,280)[near],0,1); return blur(l,2)
def upheap(): return heap([(-40,960),(400,975),(780,958),(1130,956),(1420,985),(1960,945)],c("3c3666"),[((960,330,300),c("ffc8c0"),2.4,560)],c("0a0a24"),5,52,330,[c("3a3460"),c("544468"),c("20204a")],.7)
def looking():
    k=behind("forebear",(.04,2.32),40,-7,ears=((18,-24,.95),(22,-24,.95)),scarf=((.35,1.45,-.35),(.8,1.35,-.3),(1.2,1.5,-.2),(1.6,1.38,-.1),(1.95,1.5,0)))
    return over(shadow([(955,958,170,16)],.6),k.render(960,962,92,[((.05,1,-.12),c("ffe2c4"),1.5),((-.5,.2,.8),c("4a5cc8"),.30)],c("2a3078")*.85,[((.3,1,0),c("fff0dc"),1.),((-.6,.8,0),c("ffd8d0"),.8)],seed=7))
def upfront(): return over(vignette(.7,(.02,.02,.09),960,420,620,1250,1.),leaves([(90,1110,80,1.1),(1840,1110,100,1.1)],[c("06061a"),c("0b0b26")],8,12,(140,320),.05,12))
PICTURES={
 "1 home":[("sky",homesky,()),("far",farbowls,()),("mist far",mist,(690,120,c("ffe3a6"),.6)),("bowls",bowls,()),("falls",homefalls,()),("mist",mist,(1010,130,c("a8d8b4"),.62,4)),("bank",bank,()),("forebear",athome,()),("front",homefront,()),("motes",dust,(150,c("fff2b8"),5,(1.4,4.5)))],
 "2 the flood":[("sky",storm,()),("far",terrace,(0,)),("water far",water,(0,)),("rain far",rain,(900,c("9fe8de"),2,(20,90),.34)),("rope",floodrope,()),("forebear",clinging,()),("water",water,(1,)),("banks",terrace,(1,)),("water near",water,(2,)),("rain",rain,(230,c("dcfff6"),4,(60,220),.55,140/840,(1.6,4)))],
 "3 under":[("sky",deepwater,()),("beams",beams,()),("far",wreck,(0,)),("forebear",tumbling,()),("bubbles",bubbles,()),("front",wreck,(1,)),("motes",dust,(170,c("b8ffd8"),6,(1.2,4)))],
 "4 the heaps":[("sky",heapsky,()),("far",farheap,()),("wall",wall,()),("mist",mist,(760,110,c("6c6690"),.5,3)),("heap",nearheap,()),("forebear",lying,()),("front",heapfront,()),("glow",spot,()),("shade",spotshade,()),("rain",rain,(130,c("d8d4ea"),6,(30,130),.4))],
 "5 up":[("sky",cleft,()),("cloud0",cleftcloud,(0,)),("walls far",cliff,(0,)),("cloud1",cleftcloud,(1,)),("walls",cliff,(1,)),("mist",mist,(880,130,c("6a58a8"),.55,5)),("heap",upheap,()),("forebear",looking,()),("front",upfront,()),("motes",dust,(130,c("ffe6d8"),7,(1.2,4)))],
}
if __name__=="__main__": run(PICTURES)
