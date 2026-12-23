"""Simulates a hanging rope with a slugcat on it, to see that it settles instead of stretching or shaking."""
import math
# Same steps as HangingRope.Update + the game's ConnectChunkToVine, with a slugcat (mass .35 chunk, gravity .9) at link k
def rope(links,k,mass,drag,ticks=1200,passes=4,L=20.0,kick=0):
    n=links+1; p=[[0.0,-L*i] for i in range(n)]; v=[[0.0,0.0] for _ in range(n)]; c=[kick,-L*k]; cv=[kick/4,0.0]; cm=.35; mx=0; worst=0; late=0
    for t in range(ticks):
        last=[q[:] for q in p]
        for i in range(1,n): v[i][1]-=.9; p[i][0]+=v[i][0]; p[i][1]+=v[i][1]
        def tight(i):
            dx=p[i][0]-p[i-1][0]; dy=p[i][1]-p[i-1][1]; d=math.hypot(dx,dy)
            if d<=L: return
            f=(d-L)/d; 
            if i==1: p[i][0]-=dx*f; p[i][1]-=dy*f
            else:
                p[i][0]-=dx*f/2;p[i][1]-=dy*f/2;p[i-1][0]+=dx*f/2;p[i-1][1]+=dy*f/2
        for _ in range(passes):
            for i in range(1,n): tight(i)
            for i in range(n-1,0,-1): tight(i)
        for i in range(1,n):
            d=[p[i][0]-last[i][0],p[i][1]-last[i][1]]; m=math.hypot(*d); s=min(1,20/m) if m else 1; v[i]=[d[0]*s*drag,d[1]*s*drag]
        if k:
            cv[1]-=.9; c[0]+=cv[0]; c[1]+=cv[1]; cv=[cv[0]*.999,cv[1]*.999]
            dx=p[k][0]-c[0]; dy=p[k][1]-c[1]; d=math.hypot(dx,dy)
            if d>1:
                share=cm/(cm+mass); f=(d-1)/d
                c[0]+=dx*f*(1-share);c[1]+=dy*f*(1-share);cv[0]+=dx*f*(1-share);cv[1]+=dy*f*(1-share)
                for j in(k,min(k+1,n-1)):
                    for a,q in((0,dx),(1,dy)): p[j][a]-=q*f*share; v[j][a]-=q*f*share
        end=-p[-1][1] if not k else -p[k][1]
        if t>ticks-200: late=max(late,max(math.hypot(p[i][0]-last[i][0],p[i][1]-last[i][1]) for i in range(1,n))); worst=max(worst,abs(p[k or -1][0]))
    want=L*(k or links); return "stretch %+.0f%%  still moving %.2f px/tick  sideways %.0f px"%((end/want-1)*100,late,worst)
for name,m,d in(("fresh",.35,.97),("overgrown",.6,.93)):
    for links in(5,20,38):
        print(name,links,"empty:",rope(links,0,m,d)); 
        for k in(links//2,links-1): print(name,links,"slugcat at",k,":",rope(links,k,m,d,kick=20))
def vert(s,lift,dive,t=0):
    fall=2.5+.4*t; target=-9 if dive else -fall+(7.5+fall)*lift
    if s>target and not dive: return s
    return s+(target+.9-s)*.12+.9*.88
def run(s,lift,dive,n,t=0):
    y=0
    for _ in range(n): s=(vert(s,lift,dive,t)-.9)*.999; y+=s
    return s,y
print("glide settles at",[round(run(0,0,False,300,t)[0],2) for t in(0,1,2)],"dive",round(run(-2,0,True,300)[0],2),"rise",round(run(-3,1,False,300)[0],2))
for n in(5,10,20,30): s,y=run(-40,0,False,n); print("opened while falling at 40: after",n,"ticks speed",round(s,1),"dropped",round(-y),"px")
