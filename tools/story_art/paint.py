import math, random, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
W,H=1920,1080
def lerp(a,b,t): return tuple(a[i]+(b[i]-a[i])*t for i in range(len(a)))
def hexc(s): return tuple(int(s[i:i+2],16) for i in (0,2,4))
def blank(): return Image.new("RGBA",(W,H),(0,0,0,0))
def dabs(src,passes,jitter=7,seed=1,tilt=0.06,soft=True):
    """Repaints a layer with square brush marks, from big to small, so its edges and shading turn blocky."""
    r=random.Random(seed); a=np.asarray(src).astype(float); al=a[...,3]/255
    k=(al>.55).astype(float); acc=a[...,:3]*k[...,None]; wt=k.copy(); fill=acc.copy()
    from scipy.ndimage import distance_transform_edt
    ii=distance_transform_edt(k==0,return_distances=False,return_indices=True) if k.any() else None
    if ii is not None: fill=a[ii[0],ii[1],:3]
    out=Image.fromarray(fill.astype("uint8"),"RGB"); mask=Image.fromarray(((al>.55)*255).astype("uint8"),"L"); dm=ImageDraw.Draw(mask)
    d=ImageDraw.Draw(out,"RGBA")
    ys,xs=np.where(al>0.55)
    if len(ys)==0: return blank()
    for size,cover,alpha in passes:
        n=int(len(ys)*cover/(size*size*1.3))
        idx=np.random.default_rng(seed+size).integers(0,len(ys),n)
        # Big marks go down first in each pass and are only a little off in value, as if mixed from one palette
        for k in idx:
            x,y=int(xs[k]),int(ys[k]); c=a[y,x]
            w=size*r.uniform(.45,.9); h=size*r.uniform(.5,1.25); t=r.gauss(0,tilt); j=r.gauss(0,jitter)
            # Marks stay mostly inside the shape
            if al[min(H-1,int(y+h*.6)),x]<.5 or al[max(0,int(y-h*.6)),x]<.5 or al[y,min(W-1,int(x+w*.6))]<.5 or al[y,max(0,int(x-w*.6))]<.5:
                w*=.4; h*=.4
            cs,sn=math.cos(t),math.sin(t)
            pts=[(x+px*cs-py*sn,y+px*sn+py*cs) for px,py in((-w/2,-h/2),(w/2,-h/2),(w/2,h/2),(-w/2,h/2))]
            d.polygon(pts,fill=tuple(int(max(0,min(255,v+j))) for v in c[:3])+(alpha,)); dm.polygon(pts,fill=255)
    out.putalpha(mask.filter(ImageFilter.GaussianBlur(.7))); return out
def gradient(stops,glow=None):
    ys=np.linspace(0,1,H); arr=np.zeros((H,W,4)); arr[...,3]=255
    for i in range(3): arr[...,i]=np.interp(ys,[s[0] for s in stops],[s[1][i] for s in stops])[:,None]
    if glow:
        for gx,gy,rx,ry,col,k in glow:
            yy,xx=np.mgrid[0:H,0:W]; g=np.exp(-(((xx-gx)/rx)**2+((yy-gy)/ry)**2))[...,None]*k
            arr[...,:3]=arr[...,:3]*(1-g)+np.array(col)*g
    return Image.fromarray(arr.clip(0,255).astype("uint8"),"RGBA")
def clouds(top,amp,lit,mid,deep,seed,scale=1.0,n=170):
    """A bank of billows, each lit from above and behind, filling everything under its top edge."""
    r=random.Random(seed); im=np.zeros((H,W,4)); yy,xx=np.mgrid[0:H,0:W]
    ph=[r.uniform(0,6.28) for _ in range(4)]
    edge=lambda x: top+amp*(.55*math.sin(x/330/scale+ph[0])+.3*math.sin(x/140/scale+ph[1])+.15*math.sin(x/60/scale+ph[2]))
    items=[]
    for i in range(n):
        x=r.uniform(-80,W+80); dep=r.random()**1.5; y=edge(x)+dep*(H-top)*.9; items.append((y,x,dep,r.uniform(45,105)*scale*(1+dep*.8)))
        for _ in range(3): items.append((y-r.uniform(-10,48)*scale,x+r.uniform(-95,95)*scale,dep,r.uniform(12,42)*scale*(1+dep*.6)))
    items.sort()
    for x in range(W): 
        y0=int(edge(x)+18*scale); im[max(0,y0):,x,3]=255; t=np.clip((np.arange(max(0,y0),H)-top)/(H-top),0,1)[:,None]
        im[max(0,y0):,x,:3]=np.array(mid)*(1-t)+np.array(deep)*t
    for y,x,dep,rad in items:
        x0,x1,y0,y1=int(max(0,x-rad)),int(min(W,x+rad)),int(max(0,y-rad)),int(min(H,y+rad))
        if x1<=x0 or y1<=y0: continue
        sx,sy=(xx[y0:y1,x0:x1]-x)/rad,(yy[y0:y1,x0:x1]-y)/rad; dd=np.sqrt(sx*sx+sy*sy)
        m=np.clip((1-dd)*5,0,1)*np.clip((.75-sy)*1.2,0,1); m=np.where(im[y0:y1,x0:x1,3]<1,1.0,m)
        up=np.clip(-sy*.75-sx*.12+.28+dd*.12,0,1)**1.25*(1-dep*.85)
        base=np.array(lerp(mid,deep,min(1,dep*1.25))); col=base+(np.array(lit)-base)*up[...,None]
        part=im[y0:y1,x0:x1]; part[...,:3]=part[...,:3]*(1-m[...,None])+col*m[...,None]; part[...,3]=np.maximum(part[...,3],np.clip((1-dd)*8,0,1)*255*(sy<.4))
    # Puffs that came loose from the bank would hang in the air
    from scipy.ndimage import label,binary_erosion
    lab,_=label(binary_erosion(im[...,3]>140,iterations=7)); keep=lab==lab[H-20,W//2]
    from scipy.ndimage import binary_dilation
    im[...,3]*=binary_dilation(keep,iterations=9)
    return Image.fromarray(im.clip(0,255).astype("uint8"),"RGBA")
def shade(mask_im,fn):
    a=np.asarray(mask_im.convert("L")); yy,xx=np.mgrid[0:H,0:W]; rgb=fn(xx.astype(float),yy.astype(float)); out=np.zeros((H,W,4)); out[...,:3]=rgb; out[...,3]=a
    return Image.fromarray(out.clip(0,255).astype("uint8"),"RGBA")
def ramp(t,a,b): t=np.clip(t,0,1)[...,None]; return np.array(a)*(1-t)+np.array(b)*t
def spline(pts,steps=24):
    out=[]; p=[pts[0]]+list(pts)+[pts[-1]]
    for i in range(1,len(p)-2):
        for s in range(steps):
            t=s/steps; out.append(tuple(.5*((2*p[i][k])+(-p[i-1][k]+p[i+1][k])*t+(2*p[i-1][k]-5*p[i][k]+4*p[i+1][k]-p[i+2][k])*t*t+(-p[i-1][k]+3*p[i][k]-3*p[i+1][k]+p[i+2][k])*t**3) for k in range(2)))
    out.append(pts[-1]); return out
def tube(d,pts,w0,w1,fill=255):
    n=len(pts)
    for i,(x,y) in enumerate(pts):
        w=(w0+(w1-w0)*i/n)/2; d.ellipse((x-w,y-w,x+w,y+w),fill=fill)
def cable(d,a,b,sag,w,col,r=None,frays=0):
    pts=[(a[0]+(b[0]-a[0])*t,a[1]+(b[1]-a[1])*t+sag*4*t*(1-t)) for t in np.linspace(0,1,60)]
    d.line(pts,fill=col,width=w,joint="curve")
    for _ in range(frays):
        x,y=r.choice(pts[6:-6]); d.line((x,y,x+r.uniform(-3,3),y+r.uniform(14,60)),fill=col,width=max(2,w//2))
def relight(im,x,y,radius,col,k,flat=1.0,floor=.22):
    """Light from a lamp at a point, on whatever is already painted. flat squashes it, for ground seen from the side."""
    a=np.asarray(im).astype(float).copy(); yy,xx=np.mgrid[0:H,0:W]; f=np.exp(-(((xx-x)/radius)**2+((yy-y)/(radius*flat))**2))[...,None]*k
    a[...,:3]=a[...,:3]+np.array(col)*f*(a[...,:3]/255+floor); return Image.fromarray(a.clip(0,255).astype("uint8"),"RGBA")
def glow(x,y,rings):
    yy,xx=np.mgrid[0:H,0:W]; d=np.hypot(xx-x,yy-y); out=np.zeros((H,W,4)); left=np.ones((H,W))
    acc=np.zeros((H,W,3))
    for r,col,k in rings:
        f=np.exp(-(d/r)**2)*k; acc=acc*(1-f[...,None])+np.array(col)*f[...,None]; left*=1-f
    al=1-left; out[...,:3]=acc/np.maximum(al,1e-4)[...,None]; out[...,3]=al*255
    return Image.fromarray(out.clip(0,255).astype("uint8"),"RGBA")
def solid(mask,base,lights,depth=22):
    """A rounded body. base(x,y) gives its own colour; each light is (direction, colour, strength, tightness)."""
    from scipy.ndimage import gaussian_filter
    m=np.asarray(mask).astype(float)/255; hgt=gaussian_filter(m,depth); gy,gx=np.gradient(hgt); n=np.hypot(gx,gy)*depth*2.2+1e-6
    yy,xx=np.mgrid[0:H,0:W].astype(float); rgb=base(xx,yy)
    for (lx,ly),col,k,t in lights:
        ln=math.hypot(lx,ly); f=np.clip(-(gx*lx+gy*ly)/ln*depth*2.2,0,1)**t*k; f=f[...,None]; rgb=rgb*(1-f)+np.array(col)*f
    out=np.dstack([rgb,m*255]); return Image.fromarray(out.clip(0,255).astype("uint8"),"RGBA")
def big(): im=Image.new("L",(W*2,H*2),0); return im,ImageDraw.Draw(im)
def small(im): return im.resize((W,H),Image.LANCZOS)
def ribbon(pts,w0,w1,light,dark,wave=14,torn=3,seed=2,flat=False):
    """A strip of old rope cloth along a line, folding as it goes."""
    im=Image.new("RGBA",(W*2,H*2),(0,0,0,0)); d=ImageDraw.Draw(im); r=random.Random(seed); line=spline(pts); n=len(line)
    for i in range(n-1):
        (x,y),(u,v)=line[i],line[i+1]; w=w0+(w1-w0)*i/n; dx,dy=u-x,v-y; L=math.hypot(dx,dy) or 1; nx,ny=(0,w) if flat else (-dy/L*w,dx/L*w)
        c=tuple(int(q) for q in lerp(light,dark,abs(math.sin(i/wave))))+(255,)
        d.polygon([((x+nx)*2,(y+ny)*2),((u+nx)*2,(v+ny)*2),((u-nx)*2,(v-ny)*2),((x-nx)*2,(y-ny)*2)],fill=c,outline=c)
    (x,y),(u,v)=line[-3],line[-1]; dx,dy=u-x,v-y; L=math.hypot(dx,dy) or 1; dx/=L; dy/=L
    for k in np.linspace(-1,1,torn):
        l=w1*r.uniform(1.3,2.6); sx,sy=u-dy*k*w1*.8,v+dx*k*w1*.8; d.line((sx*2,sy*2,(sx+dx*l)*2,(sy+dy*l+k*4)*2),fill=tuple(int(q) for q in dark)+(255,),width=max(3,int(w1*.55)))
    return small(im)
def motes(n,col,seed,lo=40,hi=160,sizes=(2,3,3,5),within=None,clear=None):
    """Dust or snow in the air. clear is a box to keep it out of, such as a face."""
    r=random.Random(seed); im=blank(); d=ImageDraw.Draw(im)
    for _ in range(n):
        if within: x,y=r.gauss(within[0],within[2]),r.gauss(within[1],within[2]*.75)
        else: x,y=r.uniform(0,W),r.uniform(0,H)
        s=r.choice(sizes); a=r.randint(lo,hi)
        if clear and clear[0]<x<clear[2] and clear[1]<y<clear[3]: continue
        d.rectangle((x,y,x+s,y+s),fill=tuple(col)+(a,))
    return im
