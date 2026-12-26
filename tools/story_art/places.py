"""What the slugcats stand in: clouds, water, rope, grass, rubble and walls, all lit the same way."""
from brush import *
from brush import _hairs
import os, sys
from concurrent.futures import ProcessPoolExecutor
def cumulus(top,amp,base,lamps,amb,seed=1,scale=1.,n=230,body=None,soft=2.,strokes=True):
    """A bank of cloud built from round puffs, filling everything under its top edge."""
    r=random.Random(seed); hgt=np.full((H,W),-1e3,np.float32); ph=[r.uniform(0,6.3) for _ in range(4)]; edge=lambda x: top+amp*(.55*math.sin(x/330/scale+ph[0])+.3*math.sin(x/140/scale+ph[1])+.15*math.sin(x/60/scale+ph[2]))
    for i in range(int(n*2.2)):
        d=r.random()**1.7 if i%2 else 1.2*r.random(); x=r.uniform(-100,W+100); y=edge(x)+d*(H-top)*.85+20*scale; R=r.uniform(40,120)*scale*(1+d*.7); puffs=[(x,y,R)]+[(x+r.uniform(-1,1)*R,y-r.uniform(-.1,.75)*R,R*r.uniform(.2,.5)) for _ in range(6)]
        for u,v,q in puffs:
            x0,x1,y0,y1=max(0,int(u-q)),min(W,int(u+q)+1),max(0,int(v-q)),min(H,int(v+q)+1)
            if x1<=x0 or y1<=y0: continue
            t=q*q-(XX[y0:y1,x0:x1]-u)**2-(YY[y0:y1,x0:x1]-v)**2; z=np.where(t>0,np.sqrt(np.maximum(t,0))*.8+d*260*scale,-1e3); hgt[y0:y1,x0:x1]=np.maximum(hgt[y0:y1,x0:x1],z)
    hgt=np.where(hgt>-500,np.maximum(hgt,np.clip((YY-top)/(H-top),0,1)*300*scale-90*scale),-1e3); m=(hgt>-500).astype(np.float32); e=np.array([edge(x)+60*scale for x in range(W)]); m=np.maximum(m,YY>e[None,:]).astype(np.float32); tl=np.clip((YY-top)/(H-top),0,1)*300*scale; g=np.where(hgt>-500,hgt,tl-90*scale)-tl*min(1,.65*(H-top)/(300*scale)); nn=normals(gaussian_filter(g,3*scale+1.5),1.5); f=np.clip((YY-top)/(H-top),0,1); b=mix(np.zeros((H,W,3),np.float32)+base,np.zeros((H,W,3),np.float32)+(body if body is not None else base*.6),f**.7)
    out=layer(gaussian_filter(m,soft),tone(light(b,nn,lamps,amb,wrap=.35))); return paint(out,((26,120,2.2,.5),(12,60,1.6,.5)),0,.018,seed,3,1.5) if strokes else out
def tubes(items,base,lamps,amb,rough=.12,seed=1,frost=None,edge=.8):
    """Poles, cables, branches and pipes: lines with round sides."""
    m=lines(items); d=distance_transform_edt(m>.5); R=max(max(a,b) for _,a,b in items)/2+1; n=normals(gaussian_filter(np.sqrt(np.clip(d,0,R)*R*2-np.minimum(d,R)**2+1e-3),1.2),1.1); b=np.zeros((H,W,3),np.float32)+base; b=b*(1+rough*noise(20,seed,3))[...,None]; out=light(b,n,lamps,amb)
    if frost is not None: out=mix(out,np.asarray(frost)*1.,smooth(.2,.55,-n[...,1])*(.75+.25*noise(18,seed+4,2)))
    return rag(layer(m,tone(out)),edge,16,seed)
def sag(a,b,drop,w,w1=None): return ([(a[0]+(b[0]-a[0])*t,a[1]+(b[1]-a[1])*t+drop*4*t*(1-t)) for t in np.linspace(0,1,9)],w,w1 or w)
def fray(l,pts,n,L,cols,seed=1,w=2.2,down=1.):
    """Loose threads hanging from a rope."""
    g=np.random.default_rng(seed); q=np.array(spline(pts)); i=g.integers(0,len(q),n); return hairs(l,q[i,0],q[i,1],g.normal(.1,.6,n),np.full(n,down),L*g.random(n)**1.6*1.6+5,w*.75,np.array(cols)[g.integers(0,len(cols),n)],.8,4.)
def twist(l,pts,w,dark,light_,step=9):
    """The turns of a rope, painted along it."""
    q=np.array(spline(pts,40)); d=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))]; s=np.arange(0,d[-1],step); x,y=np.interp(s,d,q[:,0]),np.interp(s,d,q[:,1]); a=np.arctan2(np.interp(s+4,d,q[:,1])-np.interp(s-4,d,q[:,1]),np.interp(s+4,d,q[:,0])-np.interp(s-4,d,q[:,0]))+.95
    for col,o in((dark,0),(light_,step*.45)): l=hairs(l,x-np.cos(a)*w*.55+o,y-np.sin(a)*w*.55,np.cos(a),np.sin(a),w*1.15,step*.24,np.zeros((len(x),3))+col,.75)
    return l
def grass(l,line,n,L,cols,seed=1,w=.11,lean=0.,down=0,spread=.3,k=.9,bend=None):
    """Blades along a line, darkest first. cols go from the back ones to the front ones."""
    g=np.random.default_rng(seed); q=np.array(spline(line)); i=g.uniform(0,len(q)-1,n); x=np.interp(i,np.arange(len(q)),q[:,0]); y=np.interp(i,np.arange(len(q)),q[:,1])+g.uniform(0,1,n)*down; f=(y-y.min())/(np.ptp(y)+1e-3) if down else g.random(n); o=np.argsort(y); x,y,f=x[o],y[o],f[o]
    C=np.array(cols); t=np.clip(f*.8+g.uniform(-.25,.45,n),0,.999)*(len(C)-1); j=t.astype(int); col=C[j]*(1-(t-j))[:,None]+C[np.minimum(j+1,len(C)-1)]*(t-j)[:,None]; LL=L*g.uniform(.4,1.3,n); return hairs(l,x,y,lean+g.normal(0,spread,n),np.full(n,-1.),LL,LL*w,col*g.uniform(.88,1.12,(n,1)),k)
def leaves(clumps,cols,seed=1,soft=0,size=(150,300),w=.09,n=16):
    """Big blades in front of everything. Clumps are (x, y, direction in degrees, size)."""
    g=np.random.default_rng(seed); l=blank()
    for x,y,a,s in clumps: b=np.radians(a+g.normal(0,24,n)); L=g.uniform(*size,n)*s; l=hairs(l,x+g.normal(0,38*s,n),y+g.normal(0,12,n),np.cos(b),-np.sin(b),L,L*w,np.array(cols)[g.integers(0,len(cols),n)],.97)
    return blur(l,soft)
def falling(items,bright,deep,seed=1,k=.9,fade=.35):
    """Sheets of water. Items are (x0, x1, top, bottom)."""
    out=blank(); n=noise(9,seed,3,(1,16)); n2=noise(34,seed+2,2,(1,7))
    for x0,x1,y0,y1 in items:
        t=np.clip((YY-y0)/(y1-y0),0,1); s=(XX-(x0+x1)/2)/((x1-x0)/2)/(1+.12*t); a=smooth(-14,10,YY-y0-9*n2)*np.clip((1-t)/fade,0,1)*np.clip((1-np.abs(s))*4+n*.9,0,1)*np.clip(.62+.42*n,.08,1)*k; col=mix(np.zeros((H,W,3),np.float32)+bright,np.zeros((H,W,3),np.float32)+deep,np.clip(t*.9-.25*n,0,1)); out=over(out,layer(a,np.clip(col,0,1)))
    return paint(out,((7,150,1.6,.45),(3.5,90,1.3,.5)),math.pi/2,.02,seed,0,0)
def rain(n,col,seed,L=(40,150),k=.5,lean=140/840,w=(1.,2.6),across=False,curl=0.):
    """Streaks that all go the same way. What leaves one side comes back in on the other, so the picture can follow itself for ever."""
    g=np.random.default_rng(seed); p=460; al=np.zeros((H+p,W+2*p),np.float64); rgb=np.zeros((H+p,W+2*p,3)); y=g.uniform(0,H-(70 if across else 0),n)+(30 if across else 0); x=g.uniform(0,W,n)+p; l=np.minimum(g.uniform(*L,n),p-20); wd=g.uniform(*w,n)*.6; d=math.hypot(lean,1); dx,dy=(1.,-.02) if across else (-lean/d,1/d)
    for q in range(4): i=np.arange(q,n,4); m=len(i); _hairs(rgb,al,x[i],y[i],np.full(m,dx),np.full(m,dy),l[i],wd[i],np.zeros((m,3)),k*(.45+.25*q),curl)
    b=al[:,p:p+W].copy(); b[:,:p]=np.maximum(b[:,:p],al[:,p+W:]); b[:,W-p:]=np.maximum(b[:,W-p:],al[:,:p]); b[:p]=np.maximum(b[:p],np.roll(b[H:],round(lean*H),1)) if not across else b[:p]; return layer(b[:H].astype(np.float32),col)
def sea(y,amp,base,deep,crest,lamps,amb,seed=1,scale=1.,foam=.9):
    """Fast water going by, with broken crests."""
    a=noise(120*scale,seed,4,(2.6,.55)); t=np.clip((YY-y)/(H-y),0,1); top=y+amp*(np.sin(XX/210/scale+seed)*.6+np.sin(XX/83/scale+seed*2.1)*.35)+8*a; m=smooth(-2,2,YY-top); h=gaussian_filter(a,3)*46*scale; b=mix(np.zeros((H,W,3),np.float32)+base,np.zeros((H,W,3),np.float32)+deep,np.clip(t*1.5+.22*a,0,1)); l=paint(layer(m,tone(light(b,normals(h,1.),lamps,amb))),((18,170,2.4,.62),(8,90,2.2,.6),(3.5,46,1.3,.6)),.04,.03,seed,3,.6)
    f=np.exp(-((YY-top-9*scale)/(13*scale))**2)*1.1+noise(70*scale,seed+3,4,(3,.45))*.62-.45*t; f=smooth(.42,1.15,f)*(1-.55*t)*m*foam; return over(l,paint(rag(layer(f,mix(np.zeros((H,W,3),np.float32)+base,np.zeros((H,W,3),np.float32)+crest,np.clip(1-t*1.3+.2*a,0,1))),3,12,seed),((9,70,2.2,.55),(4,34,2,.55),(2,16,1.4,.5)),.04,.04,seed+4,0,.8,.5))
def heap(line,base,lamps,amb,seed=1,size=54,stuff=260,cols=None,under=.0,tilt=.95):
    """A hill of thrown-away things."""
    q=spline(line); m=poly(q+[(W+60,H+20),(-60,H+20)]); ys=np.interp(np.arange(W),[p[0] for p in q],[p[1] for p in q]); d=YY-ys[None,:]; m=np.clip(m+0*(d),0,1); shade_=np.clip(1-under*np.clip(d/260,0,1),0,1); l=rock(rag(layer(m,base),9,30,seed)[...,3],base,lamps,amb,size,seed,tilt,20,(1.5,.8),.3,shade_); l=paint(l,((14,60,2,.55),(6,30,1.8,.55)),0,.04,seed,2,1.5)
    # Bits that stick out along the top, each a plank, rod or ring
    g=np.random.default_rng(seed+3); cols=cols if cols is not None else [base*.5,base*.8,base*1.3]
    for _ in range(stuff):
        x=g.uniform(0,W); t=g.random()**2.2; y=float(np.interp(x,[p[0] for p in q],[p[1] for p in q]))+6+t*(H-600)*.55; a=g.normal(-1.57,.75) if g.random()<.35 else g.normal(0,.5); L=min(150,g.lognormal(3.1,.6))*(1+t)*(1.5 if abs(a)>1 else 1); w=min(20,g.lognormal(1.05,.6))*(1+t); cl=np.asarray(cols[g.integers(0,len(cols))])*(1-under*t)
        l=_plank(l,x,y,a,L,w,cl*g.uniform(.6,1.15)*.75+base*.25,lamps)
    return paint(l,((7,26,2.2,.55),(3.5,14,2,.5)),0,.03,seed+9,1.5,2.5,.7,6)
def _plank(l,x,y,a,L,w,cl,lamps):
    cs,sn=math.cos(a),math.sin(a); R=int(L+w+3); x0,x1,y0,y1=max(0,int(x)-R),min(W,int(x)+R),max(0,int(y)-R),min(H,int(y)+R)
    if x1<=x0 or y1<=y0: return l
    X,Y=XX[y0:y1,x0:x1]-x,YY[y0:y1,x0:x1]-y; u,v=X*cs+Y*sn,-X*sn+Y*cs; m=np.clip(L/2-np.abs(u)+.5,0,1)*np.clip(w-np.abs(v)+.5,0,1); n=np.array([sn*.7,-cs*.7 if cs>0 else cs*.7,.7]); d=np.array(lamps[0][0][:3],float); q=lamps[0]; far=1/(1+(math.dist((x,y),q[0][:2])/q[3])**2.4)*1.5 if len(q)>3 else 1.; d=d/np.linalg.norm(d) if len(q)==3 else np.array([(q[0][0]-x)/900,-.8,.6]); d/=np.linalg.norm(d); lit=np.clip(n@d,0,1)*far; top=smooth(-w,-w*.35,v*(1 if cs>=0 else -1)); col=cl[None,None,:]*(.30+.95*lit)+np.asarray(lamps[0][1])*.30*lamps[0][2]*(1-top)[...,None]*lit
    p=l[y0:y1,x0:x1]; b=p[...,3]; o=m+b*(1-m); p[...,:3]=(np.clip(col,0,1)*m[...,None]+p[...,:3]*(b*(1-m))[...,None])/np.maximum(o,1e-5)[...,None]; p[...,3]=o; return l
def bricks(m,base,lamps,amb,size=(150,64),seed=1,gap=4,bump=.35,vary=.2):
    """Courses of big worn blocks."""
    g=np.random.default_rng(seed); a,b=size; wy=YY+noise(90,seed,2)*3; row=np.floor(wy/b).astype(int); off=g.random(400)[row%400]*a; wx=XX+off+noise(90,seed+5,2)*3; colm=np.floor(wx/a).astype(int); idx=(row*7919+colm*104729)%9973; v=g.random(9973)[idx]; tx,ty=g.normal(0,bump*.5,9973)[idx],g.normal(0,bump*.5,9973)[idx]; fx,fy=wx-colm*a,wy-row*b; e=np.minimum(np.minimum(fx,a-fx),np.minimum(fy,b-fy)); s=smooth(0,gap*2.2,e); h=gaussian_filter(np.minimum(e,gap*3)*1.,1.5); n=normals(h,.55)+np.dstack([tx,ty,np.zeros((H,W))])+.13*np.dstack([noise(34,seed+7,3),noise(34,seed+8,3),np.zeros((H,W))]); n/=np.linalg.norm(n,axis=-1,keepdims=True)
    return layer(m,tone(light((np.zeros((H,W,3),np.float32)+base)*(1-vary+2*vary*v)[...,None]*(.35+.65*s)[...,None],n,lamps,amb)))
def frost(l,depth,seed=1,cols=(c("ffffff"),c("8fb0d8")),span=(0,W)):
    """Snow along every upper edge of a layer."""
    a=l[...,3]>.5; run_=np.zeros(W); d=np.zeros((H,W),np.float32)
    for y in range(H): run_=(run_+1)*a[y]; d[y]=run_
    D=depth*np.clip(1+.55*noise(60,seed,3,(1,3)),.15,2); m=((d>0)&(d<D))*np.clip((D-d)/2,0,1)*(XX>=span[0])*(XX<=span[1]); s=layer(gaussian_filter(m.astype(np.float32),.8),mix(np.asarray(cols[0]),np.asarray(cols[1]),np.clip(d/np.maximum(D,1),0,1)**1.4)); g=np.random.default_rng(seed); return over(l,s)
def towers(items,col,air,lamps,seed=4,soft=2.5):
    """Far towers standing out of the cloud. Items are (x, top, width)."""
    r=random.Random(seed); ps=[]; tb=[]
    for x,top,w in items:
        ps.append([(x-w/2,H),(x-w/2,top+70),(x-w*.34,top+66),(x-w*.34,top+22),(x+w*.34,top+22),(x+w*.34,top+66),(x+w/2,top+70),(x+w/2,H)]); tb.append(([(x,top+30),(x,top-50)],6,3))
        for i in range(8): y=top+70+i*r.uniform(34,60); e=r.uniform(.2,.9)*w; s=r.choice((-1,1)); h=r.uniform(12,34); ps.append([(x,y),(x+s*(w/2+e),y),(x+s*(w/2+e),y+h),(x,y+h)])
    l=rock(np.maximum(poly(*ps),lines(tb)),col,lamps,np.asarray(air)*.75,34,seed,.6,9,(1,1.8),.25); l=paint(l,((9,36,2,.5),(4,18,1.5,.5)),1.5,.02,seed,1); l[...,:3]=mix(l[...,:3],np.asarray(air),smooth(400,760,YY)*.7); return blur(l,soft)
def vignette(k=.75,col=(0,0,0),cx=W/2,cy=H/2,r0=560,r1=1180,fy=1.25): return layer(smooth(r0,r1,np.hypot(XX-cx,(YY-cy)*fy))*k,np.asarray(col,np.float32))
def mist(y,h,col,k,seed=1): return layer(np.clip(np.exp(-((YY-y)/h)**2)*k*(1+.45*noise(230,seed,3,(2.4,.8))),0,1),col)
def shadow(items,k=.6,col=(.01,.01,.03),soft=9): return layer(gaussian_filter(np.clip(sum(np.exp(-(((XX-x)/w)**2+((YY-y)/h)**2)**1.5) for x,y,w,h in items),0,1),soft)*k,np.asarray(col,np.float32))
def go(j):
    n,f,a=j
    try: return n,f(*a)
    except Exception as e: import traceback; print(n,traceback.format_exc()[-700:],flush=True); return n,blank()
def run(pictures):
    """Paints the pictures named on the command line, or all of them, one layer to a file and one file with everything."""
    want=[p for p in pictures if len(sys.argv)<3 or p[0] in sys.argv[2:]]
    with ProcessPoolExecutor(8) as pool:
        jobs={p:[pool.submit(go,j) for j in pictures[p]] for p in want}
        for p in want:
            o=f"{sys.argv[1]}/{p}"; os.makedirs(o,exist_ok=True); [os.remove(f"{o}/{f}") for f in os.listdir(o)]; ls=[]
            for i,q in enumerate(jobs[p]): n,l=q.result(); save(l,f"{o}/{i:02d} {n}.png"); ls.append(l)
            out=over(*ls); Image.fromarray((np.clip(out[...,:3],0,1)*255).astype(np.uint8)).save(f"{sys.argv[1]}/{p}.png")
