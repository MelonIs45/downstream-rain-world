"""Paints the way the game's own intro and ending scenes look: smooth strokes that follow the shapes, two strong coloured lights, and things out of focus near and far.
A layer is an array of H x W x 4 numbers from 0 to 1, with colours not multiplied by alpha."""
import math, random
import numpy as np
from numba import njit
from PIL import Image, ImageDraw
from scipy.ndimage import gaussian_filter, distance_transform_edt, map_coordinates
from scipy.spatial import cKDTree
W,H=1920,1080
YY,XX=np.mgrid[0:H,0:W].astype(np.float32)
def c(s): return np.array([int(s[i:i+2],16)/255 for i in(0,2,4)],np.float32)
def mix(a,b,t): t=np.clip(t,0,1); return a*(1-t[...,None])+b*t[...,None] if isinstance(t,np.ndarray) and t.ndim else a*(1-t)+b*t
def blank(): return np.zeros((H,W,4),np.float32)
def flat(col): a=np.ones((H,W,4),np.float32); a[...,:3]=col; return a
def over(*ls):
    out=ls[0].copy()
    for l in ls[1:]:
        a=l[...,3:]; b=out[...,3:]; o=a+b*(1-a); out[...,:3]=(l[...,:3]*a+out[...,:3]*b*(1-a))/np.maximum(o,1e-5); out[...,3:]=o
    return out
def blur(l,s):
    if s<=0: return l
    a=gaussian_filter(l[...,3],s,mode="nearest"); return np.dstack([gaussian_filter(l[...,i]*l[...,3],s,mode="nearest")/np.maximum(a,1e-5) for i in range(3)]+[a]).astype(np.float32)
def noise(size,seed,octaves=3,stretch=(1,1)):
    """Smooth random numbers around 0, mostly within 1 either way. stretch pulls it out sideways or downwards."""
    g=np.random.default_rng(seed); out=np.zeros((H,W),np.float32); k=1.0; t=0
    for _ in range(octaves):
        w,h=int(W/size/stretch[0])+4,int(H/size/stretch[1])+4; n=Image.fromarray(g.standard_normal((h,w)).astype(np.float32),"F").resize((W+int(3*size*stretch[0]),H+int(3*size*stretch[1])),Image.BICUBIC); out+=np.asarray(n)[:H,:W]*k; t+=k*k; k*=.5; size=max(2,size/2)
    return out/math.sqrt(t)
def smooth(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def tone(x):
    """Light too strong for the screen turns towards white, as in the game's art."""
    m=x.max(-1,keepdims=True); o=np.clip(m-1,0,None); return np.clip(x/np.maximum(m,1)+(1-x/np.maximum(m,1))*np.clip(o*.55,0,1),0,1)
# Shapes
def mask(draw,ss=2):
    im=Image.new("L",(W*ss,H*ss),0); draw(ImageDraw.Draw(im),ss); return np.asarray(im.resize((W,H),Image.LANCZOS)).astype(np.float32)/255
def poly(*shapes):
    def f(d,s):
        for p in shapes: d.polygon([(x*s,y*s) for x,y in p],fill=255)
    return mask(f)
def spline(pts,steps=16):
    p=[pts[0]]+list(pts)+[pts[-1]]; out=[]
    for i in range(1,len(p)-2):
        for s in range(steps):
            t=s/steps; out.append(tuple(.5*(2*p[i][k]+(p[i+1][k]-p[i-1][k])*t+(2*p[i-1][k]-5*p[i][k]+4*p[i+1][k]-p[i+2][k])*t*t+(3*p[i][k]-p[i-1][k]-3*p[i+1][k]+p[i+2][k])*t**3) for k in range(len(p[0]))))
    return out+[tuple(pts[-1])]
def lines(items):
    """Items are (points, width at the start, width at the end)."""
    def f(d,s):
        for pts,w0,w1 in items:
            q=spline(pts); n=len(q)
            for i,(x,y) in enumerate(q):
                w=(w0+(w1-w0)*i/n)/2; d.ellipse(((x-w)*s,(y-w)*s,(x+w)*s,(y+w)*s),fill=255)
                if i: u,v=q[i-1]; d.line((u*s,v*s,x*s,y*s),fill=255,width=max(1,int(w*2*s)))
    return mask(f)
def layer(m,rgb): a=np.empty((H,W,4),np.float32); a[...,:3]=rgb; a[...,3]=m; return a
def rag(l,px,size=14,seed=1):
    """Roughens a layer's edges, as a dry brush does."""
    dy,dx=noise(size,seed,3)*px,noise(size,seed+50,3)*px; out=l.copy(); out[...,3]=map_coordinates(l[...,3],(YY+dy,XX+dx),order=1,mode="nearest"); return fill(out)
def fill(l):
    """Carries the colour on past the edge."""
    m=l[...,3]>.5
    if m.all() or not m.any(): return l
    i=distance_transform_edt(~m,return_distances=False,return_indices=True); out=l.copy(); out[...,:3]=l[...,:3][i[0],i[1]]; return out
# Strokes
def flow(lum,base=0.,sigma=3,spread=14,pull=1.):
    """Which way to pull the brush: along the edges in the picture, and at the base angle where there are none."""
    gx,gy=gaussian_filter(lum,sigma,order=(0,1)),gaussian_filter(lum,sigma,order=(1,0)); a,b,d=(gaussian_filter(v,spread) for v in(gx*gx,gx*gy,gy*gy))
    e=np.sqrt((a-d)**2+4*b*b); k=np.clip(e*pull*2500,0,1); th=.5*np.arctan2(2*b,a-d)+math.pi/2; bx,by=np.cos(2*base),np.sin(2*base); return .5*np.arctan2(np.sin(2*th)*k+by*(1-k),np.cos(2*th)*k+bx*(1-k)).astype(np.float32)
@njit(fastmath=True,cache=True)
def _lay(rgb,ang,xs,ys,Ls,Ws,cols,al,sd):
    h,w=ang.shape; last=np.full((h,w),-1,np.int32); br=np.zeros(64)
    for i in range(len(xs)):
        np.random.seed(sd+i); v=0.
        for k in range(64): v=v*.45+np.random.random()*.55; br[k]=v
        a0=ang[int(ys[i]),int(xs[i])]
        for way in(-1.,1.):
            x,y=xs[i],ys[i]; a=a0; n=int(Ls[i]/2)
            for t in range(n):
                b=ang[min(h-1,max(0,int(y))),min(w-1,max(0,int(x)))]; d=b-a
                while d>1.5708: d-=3.14159265
                while d<-1.5708: d+=3.14159265
                a+=d*.12; cs,sn=math.cos(a),math.sin(a); x+=cs*way; y+=sn*way; f=t/n; wd=Ws[i]*(1-.35*f*f) ; s=-wd
                if x<-wd or y<-wd or x>w+wd or y>h+wd: break
                while s<=wd:
                    px,py=int(x-sn*s),int(y+cs*s); s+=.7
                    if px<0 or py<0 or px>=w or py>=h or last[py,px]==i: continue
                    last[py,px]=i; q=abs(s/wd); g=br[int((s/wd+1)*31.5)&63]; dry=(g-(f if way>0 else f*.5)*.62+.12)*5
                    k=al[i]*min(1.,(1-q)*4+.05)*min(1.,max(0.,dry))*min(1.,(1-f)*5)
                    if k>0:
                        g=(g-.5)*.07
                        for z in range(3): rgb[py,px,z]+=(cols[i,z]+g-rgb[py,px,z])*k
def paint(l,sizes=((34,150,2.2,.6),(16,80,2.2,.6),(7,38,1.6,.6)),base=0.,jit=.028,seed=1,edge=0,pull=1.,fine=.0,spread=14):
    """Goes over a layer with the brush. Sizes are (half width, length, how many times over, how solid). The smaller ones keep to where there is something to draw, unless fine is 1."""
    g=np.random.default_rng(seed); src=fill(l); rgb=src[...,:3].astype(np.float32).copy(); lum=rgb@np.array([.3,.59,.11],np.float32); ang=flow(lum,base,3,spread,pull); m=l[...,3]>.02
    ed=np.hypot(gaussian_filter(lum,2,order=(0,1)),gaussian_filter(lum,2,order=(1,0))); ed=np.clip(gaussian_filter(ed,5)*70,0,1)
    ys,xs=np.where(gaussian_filter(l[...,3],4)>.05)
    if len(ys)==0: return l
    for j,(w,L,cover,al) in enumerate(sizes):
        n=int(len(ys)*cover/(w*L*1.1))+1; i=g.integers(0,len(ys),n); x,y=xs[i],ys[i]
        if j: keep=g.random(n)<np.maximum(ed[y,x],fine+.12); x,y=x[keep],y[keep]
        n=len(x); s=gaussian_filter(src[...,:3],(max(1,w*.3),max(1,w*.3),0)); col=s[y,x]+g.normal(0,jit,(n,1))+g.normal(0,jit*.45,(n,3))
        _lay(rgb,ang,x.astype(np.float64),y.astype(np.float64),L*g.uniform(.5,1.3,n),w*g.uniform(.5,1.15,n),col.astype(np.float64),al*g.uniform(.6,1.2,n),seed*7919+j*104729)
    out=src.copy(); out[...,:3]=np.clip(rgb,0,1); return rag(out,edge,18,seed) if edge else out
@njit(fastmath=True,cache=True)
def _hairs(rgb,al,xs,ys,dx,dy,Ls,Ws,cols,k,curl=1.):
    h,w=al.shape
    for i in range(len(xs)):
        n=max(2,int(Ls[i]*1.4)); bend=(i%7-3)*.05*curl
        for t in range(n):
            f=t/n; x=xs[i]+(dx[i]-dy[i]*bend*f)*Ls[i]*f; y=ys[i]+(dy[i]+dx[i]*bend*f)*Ls[i]*f; r=Ws[i]*(1-f)**.8*min(1.,.45+f*4); R=int(r+1.5)
            for py in range(max(0,int(y)-R),min(h,int(y)+R+1)):
                for px in range(max(0,int(x)-R),min(w,int(x)+R+1)):
                    d=math.sqrt((px-x)**2+(py-y)**2); q=min(1.,max(0.,r+.5-d))*k
                    if q>0:
                        o=q+al[py,px]*(1-q)
                        for z in range(3): rgb[py,px,z]=(cols[i,z]*q+rgb[py,px,z]*al[py,px]*(1-q))/o
                        al[py,px]=o
def hairs(l,xs,ys,dx,dy,L,Wd,cols,k=.75,curl=1.):
    """Tapered strokes, each from its root outwards: fur, grass, leaves and feathers. Later ones lie on top."""
    rgb=l[...,:3].astype(np.float64).copy(); al=l[...,3].astype(np.float64).copy(); f=lambda v: np.broadcast_to(np.asarray(v,np.float64),(len(xs),)).copy()
    _hairs(rgb,al,f(xs),f(ys),f(dx),f(dy),f(L),f(Wd),np.clip(np.asarray(cols,np.float64),0,1),k,curl); return np.dstack([rgb,al]).astype(np.float32)
# Light
def light(base,n,lamps,amb,pos=None,wrap=.12):
    """Each lamp is (direction or place, colour, strength[, reach]). With a reach it stands somewhere in the picture, in pixels, and fades."""
    out=base*amb
    for q in lamps:
        d,col,k=q[:3]
        if len(q)>3:
            p=pos if pos is not None else np.dstack([XX,YY,np.zeros_like(XX)]); v=np.array(d,np.float32)-p; r=np.sqrt((v*v).sum(-1))+1e-3; v=v/r[...,None]; k=k/(1+(r/q[3])**2.4)[...,None]
        else: v=np.array(d,np.float32); v=v/np.linalg.norm(v)
        f=smooth(-wrap,.75,(n*v).sum(-1))[...,None]; out=out+(base*.88+.12)*col*k*f
    return out
def normals(height,k=1.): gx,gy=np.gradient(height,axis=1),np.gradient(height,axis=0); n=np.dstack([-gx*k,-gy*k,np.ones_like(gx)]); return n/np.linalg.norm(n,axis=-1,keepdims=True)
def facets(size,seed,tilt=.8,stretch=(1,1)):
    """A normal for every flat face of broken rock."""
    g=np.random.default_rng(seed); n=int(W*H/size/size/stretch[0]/stretch[1])+20; p=np.c_[g.uniform(-40,W+40,n)/stretch[0],g.uniform(-40,H+40,n)/stretch[1]]
    wx,wy=noise(size*.5,seed+1,2)*size*.16,noise(size*.5,seed+2,2)*size*.16; q=np.c_[((XX+wx)[::2,::2]/stretch[0]).ravel(),((YY+wy)[::2,::2]/stretch[1]).ravel()]; i=cKDTree(p).query(q)[1].reshape(H//2,W//2)
    i=np.repeat(np.repeat(i,2,0),2,1); v=np.dstack([g.normal(0,tilt,n)[i],g.normal(0,tilt,n)[i],np.ones((H,W))]); return v/np.linalg.norm(v,axis=-1,keepdims=True),g.random(n)[i].astype(np.float32)
def rock(m,base,lamps,amb,size=60,seed=1,tilt=.8,depth=26,stretch=(1,1),vary=.16,under=None):
    """Broken stone or scrap filling a shape, rounded off at its edges."""
    n1,v=facets(size,seed,tilt,stretch); n2,v2=facets(size*.42,seed+9,tilt*.7,stretch); d=np.minimum(distance_transform_edt(m>.5),depth*2.2); n3=normals(gaussian_filter(depth*np.sqrt(np.clip(d/depth/2.2,0,1)),3),1.6)
    n=n1*.55+n2*.3+n3*.9; n/=np.linalg.norm(n,axis=-1,keepdims=True); b=np.zeros((H,W,3),np.float32)+base; b=b*(1-vary+vary*2*(v*.65+v2*.35))[...,None]; out=light(b,n,lamps,amb)
    if under is not None: out=out*under[...,None]
    return layer(m,tone(out))
def glow(x,y,rings,flat_=1.):
    """Light in the air. Rings are (radius, colour, strength)."""
    out=blank()
    for r,col,k in rings: l=layer(np.exp(-(((XX-x)/r)**2+((YY-y)/r/flat_)**2))*k,col); out=over(out,l) if out.any() else l
    return out
def shaft(x0,y0,x1,y1,w0,w1,col,k,seed=3,streaks=.5):
    """A beam of light from one place towards another."""
    L=math.hypot(x1-x0,y1-y0); dx,dy=(x1-x0)/L,(y1-y0)/L; t=((XX-x0)*dx+(YY-y0)*dy)/L; s=-(XX-x0)*dy+(YY-y0)*dx; w=w0+(w1-w0)*np.clip(t,0,1.2); g=np.random.default_rng(seed); r=np.interp(np.clip(s/w,-1.5,1.5),np.linspace(-1.5,1.5,60),gaussian_filter(g.random(60),1.4)*streaks*2+1-streaks)
    return layer(np.clip(np.exp(-(s/w)**2*1.6)*np.clip(1-t,0,1)**.8*smooth(-.05,.03,t)*k*r,0,1),col)
def sky(stops,lamps=(),swirl=26,seed=1,sizes=((60,300,2.4,.5),(28,170,1.6,.45)),base=.05,jit=.022):
    """Stops are (height from 0 to 1, colour), and lamps (x, y, width, height, colour, strength)."""
    y=(YY+noise(260,seed,3,(1.8,1))*swirl)/H; rgb=np.dstack([np.interp(y,[s[0] for s in stops],[s[1][i] for s in stops]) for i in range(3)]).astype(np.float32); n=noise(150,seed+3,3,(2,1))*.13
    for x,yy,rx,ry,col,k in lamps: rgb=mix(rgb,col,np.exp(-(((XX-x)/rx)**2+((YY-yy)/ry)**2))*k*(1+n))
    return paint(layer(np.ones((H,W),np.float32),np.clip(rgb,0,1)),sizes,base,jit,seed)
def dust(n,col,seed,sizes=(1.5,4),k=(.25,.9),within=None,clear=None,soft=.6):
    """Specks in the air, a few of them large and out of focus."""
    g=np.random.default_rng(seed); al=np.zeros((H,W),np.float32); x=g.uniform(0,W,n) if not within else g.normal(within[0],within[2],n); y=g.uniform(0,H,n) if not within else g.normal(within[1],within[2]*.7,n); s=sizes[0]+(sizes[1]-sizes[0])*g.random(n)**3
    for i in range(n):
        r=s[i]*(1+(g.random()<.06)*2.6); a=g.uniform(*k)*(.45 if r>s[i] else 1); R=int(r*2+3); x0,x1,y0,y1=max(0,int(x[i])-R),min(W,int(x[i])+R),max(0,int(y[i])-R),min(H,int(y[i])+R)
        if x1<=x0 or y1<=y0 or clear and clear[0]<x[i]<clear[2] and clear[1]<y[i]<clear[3]: continue
        d=np.hypot(XX[y0:y1,x0:x1]-x[i],YY[y0:y1,x0:x1]-y[i]); al[y0:y1,x0:x1]=np.maximum(al[y0:y1,x0:x1],np.clip((r-d)/soft/max(1,r*.4)+.5,0,1)*a)
    return layer(al,col)
def save(l,path): Image.fromarray((np.clip(l,0,1)*255+.5).astype(np.uint8),"RGBA").save(path,compress_level=2)
