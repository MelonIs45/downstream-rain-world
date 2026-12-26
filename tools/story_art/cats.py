"""The two slugcats as round bodies that light falls on, so every pose has the same proportions, measured on the user's menu art.
Lengths are in widths of their own heads, x to the right, y up from the ground and z towards us.
 The Forebear: 2.85 from the top of his skull to the ground, a neck as wide as his head, ears 0.42 wide, tail 0.55 thick, dark hands, and a tail that darkens to the tip.
 The Heir: 2.8, hips 1.3 wide, a tail 1 thick that thins to 0.6, and fur that fades to black along it.
Arms are 0.32 thick and reach about 0.4 in front of them: the user asked for thick, short arms and for shorter tails than in the menu art.
Every picture gives them a different face. EYES has the ones to choose from."""
from brush import *
from numba import prange
@njit(fastmath=True,cache=True,inline="always")
def _cone(px,py,pz,q):
    # q: ax ay az ra bx by bz rb
    bx,by,bz=q[4]-q[0],q[5]-q[1],q[6]-q[2]; x,y,z=px-q[0],py-q[1],pz-q[2]; l2=bx*bx+by*by+bz*bz+1e-9; t=min(1.,max(0.,(x*bx+y*by+z*bz)/l2)); dx,dy,dz=x-bx*t,y-by*t,z-bz*t; return math.sqrt(dx*dx+dy*dy+dz*dz)-(q[3]+(q[7]-q[3])*t),t
@njit(fastmath=True,cache=True)
def _sdf(x,y,z,Q,G,F,K,ng):
    """Distance to the body, with the nearest part and piece. Each part is blended within itself, then with the rest by its own amount."""
    D=1e9; best=0; piece=0; near=1e9; i=0; n=len(Q)
    for g in range(ng):
        f=F[g]; u,v,w=x-f[0],y-f[1],z-f[2]; a=f[3]*u+f[4]*v+f[5]*w; b=f[6]*u+f[7]*v+f[8]*w; c_=(f[9]*u+f[10]*v+f[11]*w)/f[12]; d=1e9; m=0
        while i<n and G[i]==g:
            e,t=_cone(a,b,c_,Q[i])
            if e<d: m=i
            h=max(.06-abs(d-e),0.)/.06; d=min(d,e)-h*h*.015; i+=1
        d*=f[12] if f[12]<1 else 1.
        if d<near: near=d; best=g; piece=m
        k=K[g]; h=max(k-abs(D-d),0.)/k; D=min(D,d)-h*h*k*.25
    return D,best,piece
@njit(parallel=True,fastmath=True,cache=True)
def _march(w,h,x0,y0,s,zt,Q,G,F,K,ng,lx,ly,lz):
    pos=np.zeros((h,w,3)); nor=np.zeros((h,w,3)); part=np.zeros((h,w),np.int32); pc=np.zeros((h,w),np.int32); cov=np.zeros((h,w)); sh=np.ones((h,w)); ao=np.ones((h,w))
    for j in prange(h):
        for i in range(w):
            x,y=x0+i*s,y0-j*s; z=zt; lo=1e9; zl=z
            for _ in range(110):
                d,g,p=_sdf(x,y,z,Q,G,F,K,ng)
                if d<lo: lo=d; zl=z
                if d<s*.25 or z<-zt: break
                z-=d*.8
            cov[j,i]=1. if lo<s*.3 else min(1.,max(0.,1.15-lo/s*.75))
            if cov[j,i]<=0: continue
            z=zl; d,g,p=_sdf(x,y,z,Q,G,F,K,ng)
            for _ in range(10): z-=d*.9; d,g,p=_sdf(x,y,z,Q,G,F,K,ng) if abs(d)<.03 else (0.,g,p)
            part[j,i]=g; pc[j,i]=p; pos[j,i,0]=x; pos[j,i,1]=y; pos[j,i,2]=z; e=.03
            a=_sdf(x+e,y,z,Q,G,F,K,ng)[0]-_sdf(x-e,y,z,Q,G,F,K,ng)[0]; b=_sdf(x,y+e,z,Q,G,F,K,ng)[0]-_sdf(x,y-e,z,Q,G,F,K,ng)[0]; c_=_sdf(x,y,z+e,Q,G,F,K,ng)[0]-_sdf(x,y,z-e,Q,G,F,K,ng)[0]; l=math.sqrt(a*a+b*b+c_*c_)+1e-9; a/=l; b/=l; c_/=l
            nor[j,i,0]=a; nor[j,i,1]=b; nor[j,i,2]=c_; o=0.
            for t in(.08,.18,.32): o+=max(0.,t-_sdf(x+a*t,y+b*t,z+c_*t,Q,G,F,K,ng)[0])/t
            ao[j,i]=max(0.,1-o*.36); t=.07; q=1.
            for _ in range(28):
                d=_sdf(x+a*.03+lx*t,y+b*.03+ly*t,z+c_*.03+lz*t,Q,G,F,K,ng)[0]; q=min(q,.5+d/t*3.2)
                if q<=0 or t>2.4: break
                t+=max(.03,d)
            sh[j,i]=max(0.,min(1.,q))
    return pos,nor,part,pc,cov,sh,ao
def turn(yaw=0,pitch=0,roll=0):
    """Right, up and forward of a head. yaw 0 faces us and 90 faces right, pitch is up, and roll leans his head to our right."""
    y,p,r=(math.radians(v) for v in(yaw,pitch,roll)); f=np.array([math.sin(y)*math.cos(p),math.sin(p),math.cos(y)*math.cos(p)]); right=np.array([math.cos(y),0,-math.sin(y)]); up=np.cross(f,right); return np.array([right*math.cos(r)-up*math.sin(r),right*math.sin(r)+up*math.cos(r),f])
# Eyes: how wide, how tall, how far the lid comes down (1 is not at all), the slant of the lid (down towards the outside is sad), and a curve for the ones that are shut
EYES={"open":(.098,.15,1,0),"wide":(.115,.185,1,0),"awe":(.125,.19,1,0),"soft":(.108,.14,.35,.10),"sleepy":(.11,.13,-.15,.12),"sad":(.108,.15,.45,.75),"set":(.115,.13,.25,-.28),"narrow":(.12,.055,1,-.12),"shut":-.5,"happy":.55,"calm":-.22,"tight":-.95}
class Cat:
    """Built from joints. body, tail, arms and legs are lists of (x, y, z, radius), from the head end outwards."""
    def __init__(s,who,body,tail,head,face=(0,0,0),ears=((16,8,.86),(16,8,.86)),arms=(),legs=(),eyes="open",look=(0,0),mouth=0,scarf=None,thirds=True):
        s.who=who; s.eyes=eyes if isinstance(eyes,tuple) and isinstance(eyes[0],str) else (eyes,eyes); s.look=look; s.flat=True; s.mouth=mouth; s.head=np.array(head,float); s.R=turn(*face); R=s.R; s.parts=[]; heir=who=="heir"; I=np.eye(3)
        neck=body[0]; hp=lambda a,b,c_:tuple(s.head+R[0]*a+R[1]*b+R[2]*c_)
        s.add("body",[(*hp(0,-.12,-.06),.44)]+[tuple(v) for v in body],k=.24); s.add("tail",tail,k=.34 if not heir else .28)
        q=[(0,.0,0,.0)]; s.add("head",[(*hp(-.07,.06,-.02),.43),(*hp(.07,.06,-.02),.43)],k=.2,steps=1); s.add("head",[(*hp(-.05,-.1,.1),.375),(*hp(.05,-.1,.1),.375)],k=.2,steps=1)
        for side,(out,back,L) in zip((-1,1),ears):
            o,b=math.radians(out)*side,math.radians(back); up=R[1]*math.cos(o)*math.cos(b)+R[0]*math.sin(o)-R[2]*math.sin(b)*math.cos(o); up/=np.linalg.norm(up); rt=R[0]-up*(R[0]@up); rt/=np.linalg.norm(rt); fw=np.cross(rt,up); w=.92 if not heir else .88
            s.add("ear",[(0,-.05,0,.19*w),(side*.01,.2*L,0,.215*w),(side*.02,.42*L,0,.2*w),(side*.035,.6*L,0,.125*w)],k=.07,frame=(hp(side*.27,.32,-.06),rt,up,fw),flat=.5)
        for l in legs: s.add("leg",l,k=.16)
        for a in arms: s.add("arm",a,k=.05)
        if scarf: s.wrap(scarf,body)
    def add(s,kind,pts,k=.1,frame=None,flat=1.,steps=6):
        q=spline(pts,steps) if steps>1 and len(pts)>1 else list(pts); s.parts.append((kind,q,k,frame,flat))
    def wrap(s,scarf,body):
        """Twice round the neck. scarf is where the loose end goes, or nothing."""
        n=np.array(body[0][:3],float); a=s.head-n; a/=np.linalg.norm(a); u=np.cross(a,[0,0,1.]); u=u/np.linalg.norm(u) if np.linalg.norm(u)>.1 else np.array([1.,0,0]); v=np.cross(a,u); mid=s.head*.3+n*.7
        for h,r in((-.2,.545),(-.03,.51)): s.add("scarf",[(*(mid+a*(h+.05*math.sin(t+h*9))+(u*math.cos(t)+v*math.sin(t))*r),.1) for t in np.linspace(0,2*math.pi,13)],k=.025,steps=2)
        
        if len(scarf)>1:
            q=np.array([p[:3] for p in scarf],float); d=np.gradient(q,axis=0); up=np.cross([0,0,1.],d); up/=np.linalg.norm(up,axis=1,keepdims=True)+1e-6
            for o in(-.075,0,.075): s.add("scarf",[(*(p+u*o*(1+.25*i/len(q))),.052) for i,(p,u) in enumerate(zip(q,up))],k=.03)
    def spin(s,deg,about=(0,0)):
        """Turns all of him in the picture, anticlockwise, once he isn't standing on anything."""
        a=math.radians(deg); M=np.array([[math.cos(a),-math.sin(a),0],[math.sin(a),math.cos(a),0],[0,0,1]]); o=np.array([*about,0.]); f=lambda v:M@(np.array(v,float)-o)+o; s.flat=False; s.head=f(s.head); s.R=s.R@M.T
        s.parts=[(k,q if fr else [(*f(p[:3]),p[3]) for p in q],b,(f(fr[0]),*(M@v for v in fr[1:])) if fr else None,l) for k,q,b,fr,l in s.parts]; return s
    def render(s,x,ground,px,lamps,amb,rim=(),flip=False,seed=1,tint=None,lift=.05,strokes=1.,fur=1.,sun=None,keep=1.,coat=None,dull=0):
        """Paints him with his feet at (x, ground) and px pixels to a head. lamps are (direction, colour, strength), y up. The first throws his own shadows. rim is the same, for light from behind."""
        Q=[];G=[];F=[];K=[];kinds=[];fr=[]
        for g,(kind,q,k,frame,fl) in enumerate(s.parts):
            o,rt,up,fw=frame if frame else ((0,0,0),*np.eye(3)); F.append([*o,*rt,*up,*fw,fl]); K.append(k); n=len(q)
            for i in range(max(1,n-1)): a,b=q[i],q[min(n-1,i+1)]; Q.append([*a,*b]); G.append(g); fr.append(i/max(1,n-1))
            kinds.append(kind)
        Q=np.array(Q,float); G=np.array(G,np.int32); F=np.array(F,float); K=np.array(K,float); fr=np.array(fr)
        P=np.concatenate([Q[:,:3],Q[:,4:7]]); W3=np.concatenate([G,G]); P=np.array([F[g][:3]+p[0]*F[g][3:6]+p[1]*F[g][6:9]+p[2]*F[g][9:12] for p,g in zip(P,W3)]); lo,hi=P.min(0)-1,P.max(0)+1
        sg=-1 if flip else 1; u0=max(0,int(x+min(sg*lo[0],sg*hi[0])*px)); u1=min(W,int(x+max(sg*lo[0],sg*hi[0])*px)); v0=max(0,int(ground-hi[1]*px)); v1=min(H,int(ground-lo[1]*px)); w,h=u1-u0,v1-v0
        if flip: x0=(x-u0)/px-w/px+0; x0=-( (u1-1-x)/px)*1.0
        else: x0=(u0-x)/px
        L=np.array(lamps[0][0],float); L/=np.linalg.norm(L); m=lambda d:np.array([d[0]*sg,d[1],d[2]],float); L=m(L)
        pos,nor,part,pc,cov,sh,ao=_march(w,h,x0,(ground-v0)/px,1/px,max(3.,hi[2]+.5),Q,G,F,K,len(kinds),*L)
        kd=np.array(kinds)[part]; t=fr[pc]; cov=cov*np.clip(pos[...,1]*px+.5,0,1) if s.flat else cov; col=s.coat(kd,t,pos,part,dull) if coat is None else coat(kd,t,pos); N=nor.astype(np.float32); out=col*amb*(.45+.55*ao[...,None])
        for i,(d,cl,k) in enumerate(lamps): d=m(d); d/=np.linalg.norm(d); f=smooth(-.08,.62,N@d.astype(np.float32)); f=f*(smooth(.15,.75,sh) if i==0 else ao); out=out+(col*(.97-lift)+lift)*cl*k*f[...,None]
        fres=1-np.clip(N[...,2],0,1)
        for d,cl,k in rim: d=m(d); d/=np.linalg.norm(d); f=smooth(.42,.86,fres)*smooth(.0,.55,N[...,:2]@(d[:2]/max(.3,np.linalg.norm(d[:2]))).astype(np.float32)); out=mix(out,np.asarray(cl)*1.,np.clip(f*k,0,1)*(.4+.6*ao))
        if tint: out=mix(out,tint[0],tint[1])
        out=tone(out); full=blank(); small=np.dstack([out,cov]).astype(np.float32); small=small[:,::-1] if flip else small; full[v0:v1,u0:u1]=small; full[...,3]=np.where(full[...,3]>.02,full[...,3],0)
        q=min(20,max(1.5,px*.1)); body=paint(full,((q,q*4.5,2.2,.62*strokes),(q*.5,q*3,2.2,.55*strokes),(max(1.2,q*.2),q*1.6,1.6,.5*strokes)),1.5,.03,seed,0,2.,.25,max(4,px*.09)); body[...,3]=full[...,3]
        if s.who=="heir" and fur: body=s.furry(body,pos,nor,kd,pc,Q,G,F,cov,u0,v0,px,flip,seed,fur)
        e=s.face(pos,nor,part,kinds,cov,px,lamps,sg,rim,amb); ff=blank(); ff[v0:v1,u0:u1]=(e[:,::-1] if flip else e); return over(body,ff)
    def coat(s,kd,t,pos,part,dull=0):
        z=np.zeros(kd.shape+(3,),np.float32)
        if s.who=="heir": a,b,d=c("e8792a"),c("a9481c"),c("140f18"); a,b=a*(1-dull)+c("8c4a30")*dull,b*(1-dull)+c("6a3426")*dull
        else: a,b,d=c("6fa6d2"),c("2f618f"),c("0a1528")
        hy=s.head[1]; low=np.clip((np.linalg.norm(pos-s.head,axis=-1)-.5)/2.3,0,1)
        z[:]=mix(a,b,low.astype(np.float32)); T=kd=="tail"; z[T]=mix(z[T],d,smooth(.05,.62 if s.who=="heir" else .85,t[T].astype(np.float32)))
        A=kd=="arm"; z[A]=mix(z[A],mix(b,d,np.float32(.72 if s.who!="heir" else .25)),smooth(.3,.95,t[A].astype(np.float32))); l=kd=="leg"; z[l]=mix(z[l],mix(b,d,np.float32(.7 if s.who!="heir" else .45)),smooth(.35,1,t[l].astype(np.float32)))
        C=kd=="scarf"; z[C]=c("efe6c8")*(.84+.16*np.sin(pos[...,0]*31+pos[...,1]*47)[C])[...,None]; return z
    def furry(s,l,pos,nor,kd,pc,Q,G,F,cov,u0,v0,px,flip,seed,k):
        g=np.random.default_rng(seed); ax=Q[:,4:7]-Q[:,:3]; ax=np.array([v[0]*F[i][3:6]+v[1]*F[i][6:9]+v[2]*F[i][9:12] for v,i in zip(ax,G)]); ax/=np.linalg.norm(ax,axis=1,keepdims=True)+1e-9; h,w=cov.shape
        for lo,amt in((0.,1.),(.55,2.2)):
            ys,xs=np.where((cov>.9)&(1-nor[...,2]>=lo)&(kd!="scarf")); n=int(len(ys)/(px*.05)**2*.3*amt*k)
            if not n: continue
            i=g.integers(0,len(ys),n); y,x_=ys[i],xs[i]; o=np.argsort(-pc[y,x_]); y,x_=y[o],x_[o]; K=kd[y,x_]; L=np.select([K=="tail",K=="head",K=="ear",K=="arm"],[.34,.10,.07,.08],.17)*px*g.uniform(.6,1.3,n)
            a=ax[pc[y,x_]]; N=nor[y,x_]; d=a[:,:2]*np.where(K=="head",0,1)[:,None]+N[:,:2]*np.where(K=="tail",.38,.42)[:,None]+g.normal(0,.10,(n,2)); d[:,1]-=np.where(K=="head",.35,.12); d/=np.linalg.norm(d,axis=1,keepdims=True)+1e-6
            X=(w-1-x_ if flip else x_)+u0; Y=y+v0; col=l[Y,X,:3]+g.normal(0,.035,(n,1)); l=hairs(l,X,Y,d[:,0]*(-1 if flip else 1),-d[:,1],L,np.maximum(1.,L*np.where(K=='tail',.10,.085)),col*g.uniform(.86,1.14,(n,1)),.62)
        return l
    def face(s,pos,nor,part,kinds,cov,px,lamps,sg,rim,amb):
        q=(pos-s.head)@s.R.T; r=np.linalg.norm(q,axis=-1)+1e-6; az=np.arctan2(q[...,0],q[...,2]); el=np.arcsin(np.clip(q[...,1]/r,-1,1)); hd=smooth(.1,.3,(nor*np.array([0,0,1.])).sum(-1))*(np.isin(np.array(kinds)[part],("head","body"))&(q[...,2]>-.25)); aa=.7/px; out=np.zeros(cov.shape+(4,),np.float32); ink=c("07060c")
        def put(m,col): m=np.clip(m,0,1)*hd*cov; a=out[...,3]; o=m+a*(1-m); out[...,:3]=(np.asarray(col)*m[...,None]+out[...,:3]*(a*(1-m))[...,None])/np.maximum(o,1e-5)[...,None]; out[...,3]=o
        cl=np.asarray(lamps[0][1]); Ld=np.array([lamps[0][0][0]*sg,lamps[0][0][1],lamps[0][0][2]],float); Ld/=np.linalg.norm(Ld); Lh=s.R@Ld
        for side,kind in zip((-1,1),s.eyes):
            u=(az-side*.56)*.47*side; v=(el-.06)*.5; E=EYES[kind]
            if not isinstance(E,tuple):
                f=np.abs(v-E*(.035-(u/.115)**2*.085)*1.6)-.024*np.clip(1.35-np.abs(u)/.115,0,1); put(-f/aa/1.2,ink); continue
            w,h,lid,sl=E; u2=u-s.look[0]*side*.02; v2=v-s.look[1]*.02; e=np.sqrt((u2/w)**2+(v2/h)**2)-1; line=v2-(lid*h-sl*u2) if lid<1 else np.full_like(u2,-1); f=np.maximum(e*min(w,h),line); m=np.clip(-f/aa/1.2+.5,0,1)
            low=np.clip(-v2/h*.75+.05,0,1)[...,None]; put(m,ink+(cl*.42*np.array([1,.6,.62])+np.asarray(amb)*.12)*low**1.6)
            if kind!="narrow":
                x,y=Lh[0]*side*w*.42,max(.15,Lh[1])*h*.5; y=min(y,lid*h*.45) if lid<1 else y; k=1.25 if kind in("awe","wide") else .95; put(np.clip((.24*w*k-np.hypot(u2-x,(v2-y)*.85))/aa/1.3+.5,0,1)*m,tone(cl*.75+.2)); put(np.clip((.10*w*k-np.hypot(u2+x*.9,v2+h*.45))/aa/1.3+.5,0,1)*m*.45,tone(cl*.7+.1))
                put(np.clip(1-np.abs(f+.004)/(.012),0,1)*m*.0,ink)
            if lid<1: put(np.clip((.017-np.abs(line))/aa/1.5,0,1)*(e<.12),ink)
        n=np.hypot(az*.47/.045,(el+.24)*.5/.026)-1; put(np.clip(-n*.026/aa+.5,0,1)*.9,ink)
        if s.mouth: 
            u,v=az*.47,(el+.40)*.5
            if s.mouth=="o": put(np.clip((1-np.hypot(u/.034,v/.045))*.03/aa+.5,0,1),ink)
            else: put(np.clip((.011-np.abs(v-s.mouth*(u*u*5.5-.022)))/aa+.3,0,1)*smooth(.10,.075,np.abs(u)),ink)
        return out
def curled(who,**kw):
    """Lying on his front with his tail brought round, and his head on it."""
    h=who=="heir"; r=1.1 if h else 1.
    tail=kw.pop('tail',None) or [(-1.05,.42,.35,.42*r),(-.95,.3,.95,.36*r),(-.4,.22,1.2,.29*r),(.15,.18,1.25,.22*r),(.55,.16,1.2,.15*r if not h else .2),(.85,.2,1.1,.07 if not h else .12)]
    k=Cat(who,[(.45,.62,.1,.46),(.05,.82,-.1,.56),(-.5,.82,-.15,.64),(-.95,.6,.0,.6)],tail,kw.pop("head",(.88,.55,.42)),kw.pop("face",(28,-14,-10)),arms=[[(.45,.45,.5,.18),(.75,.2,.85,.165),(1.15,.17,.95,.18)]],legs=[[(-.75,.45,.45,.3),(-.45,.2,.7,.2),(-.1,.16,.8,.16)]],**kw); k.flat=False; return k
def behind(who,head=(0,2.35),pitch=30,roll=0,lean=0,**kw):
    """Sitting with his back to us, looking up."""
    h=who=="heir"; r=1.15 if h else 1.; tail=kw.pop("tail",None) or [(-.35,.4,.35,.42*r),(-.95,.25,.6,.3*r),(-1.5,.22,.55,.24*r),(-1.95,.42,.4,.17*r),(-2.15,.85,.3,.08*r)]
    return Cat(who,[(head[0]*.8,1.85,0,.47),(head[0]*.5,1.35,.03,.54),(head[0]*.2,.85,.05,.66),(0,.5,.05,.7)],tail,(head[0],head[1],0),(180,pitch,roll),legs=[[(.4,.35,-.2,.3),(.62,.15,-.5,.18)],[(-.4,.35,-.2,.3),(-.62,.15,-.5,.18)]],arms=kw.pop("arms",[[(.4,1.45,-.2,.17),(.5,1.1,-.45,.16),(.42,.8,-.7,.16)],[(-.4,1.45,-.2,.17),(-.5,1.1,-.45,.16),(-.42,.8,-.7,.16)]]),**kw)
# Poses, seen from the side a little, looking right
def sitting(who,head=(.0,2.35),face=(52,0,0),lean=0.,arms=None,tail=None,**kw):
    x,y=head; heir=who=="heir"
    if heir: body=[(x*.7-.03,1.85,0,.455),(x*.35-.10,1.35,0,.52),(-.17,.85,0,.62),(-.2,.55,0,.64)]; tail=tail or [(-.45,.5,-.05,.48),(-1.0,.42,-.1,.47),(-1.5,.5,-.1,.42),(-1.95,.85,-.1,.34),(-2.1,1.35,-.1,.2)]; legs=[[(-.05,.45,.42,.3),(.22,.25,.5,.24),(.48,.15,.5,.16)],[(.05,.4,-.3,.28),(.35,.14,-.3,.16)]]
    else: body=[(x*.7-.03,1.85,0,.475),(x*.35-.11,1.35,0,.55),(-.2,.85,0,.64),(-.28,.55,0,.62)]; tail=tail or [(-.55,.45,-.05,.42),(-1.15,.27,-.1,.29),(-1.65,.27,-.1,.23),(-2.05,.5,-.1,.16),(-2.2,.9,-.1,.07)]; legs=[[(-.08,.42,.42,.28),(.2,.22,.5,.22),(.46,.14,.5,.15)],[(.05,.36,-.3,.26),(.32,.13,-.3,.15)]]
    arms=arms if arms is not None else [[(x*.5+.02,1.6,.46,.18),(x*.4+.16,1.32,.62,.17),(x*.4+.44,1.2,.62,.165),(x*.4+.66,1.27,.55,.185)],[(x*.5+.22,1.6,-.25,.16),(x*.4+.5,1.4,-.1,.15),(x*.4+.72,1.42,.08,.17)]]
    return Cat(who,body,tail,(x,y,0),face,arms=arms,legs=legs,**kw)
if __name__=="__main__":
    import sys; out=layer(np.ones((H,W),np.float32),mix(c("241a38"),c("0b0a14"),(np.hypot(XX-W/2,YY-H/2)/1100))); i=0; E=["open","wide","soft","sad","set","shut","happy","sleepy","calm","tight","awe","narrow"]
    for r in range(2):
        for q in range(6):
            who=("forebear","heir")[r]; k=sitting(who,eyes=E[r*6+q],face=((20,45,70,-30,0,90)[q],(0,15,-10,0,8,20)[q],(0,6,-8,4,0,0)[q]),scarf=((.3,1.3,.6),(.36,1.0,.66),(.34,.7,.64)) if r==0 else None,mouth=(0,"o",1,-1,0,1)[q])
            out=over(out,k.render(230+q*310,500+r*520,118,[((.8,.9,.5),c("ffe2b0"),1.35),((-1,.1,.4),c("3f5fd0"),.35)],c("4a4a9a")*.62,[((-1,.5,0),c("7fd8ff"),.8)],seed=i+1)); i+=1
    save(out,sys.argv[1])
