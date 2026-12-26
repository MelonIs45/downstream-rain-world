"""Draws Still Water as she is seen from the east, across the clouds: whole, leaning, and with her upper wall down.
python tools/still_water.py    writes mod/illustrations/downstream_stillwater_*.png"""
import math, os, random
from PIL import Image, ImageDraw
OUT=os.path.join(os.path.dirname(os.path.abspath(__file__)),"../mod/illustrations")
W,H,K=760,620,3; BX,BY,BW,BH=170,150,400,190   # the picture, how much bigger it is drawn, and her body in it
def g(v,cool=0): return (int(v),int(v*.97),int(v*1.05+cool),255)
def rect(d,x,y,w,h,c): x,y=round(x),round(y); d.rectangle((x*K,y*K,(x+max(1,round(w)))*K-1,(y+max(1,round(h)))*K-1),fill=c)
def body(d,r,x0,y0,w,h,lights):
    """A box covered in machinery. The light comes from the left, and the right end is in shade."""
    rect(d,x0,y0,w,h,g(74))
    for _ in range(int(w*h/38)):
        a,b=r.choice(((3,3),(5,4),(8,3),(12,5),(4,10),(18,4),(22,11),(6,18),(30,3),(3,22))); x=r.uniform(x0-3,x0+w-a+4); y=r.uniform(y0,y0+h-b); t=min(1,max(0,(x-x0)/w)); v=r.choice((60,66,72,80,88,96))*(1.08-.42*t**1.6)
        rect(d,x,y,a,b,g(v)); rect(d,x,y,a,1,g(v*1.22)); rect(d,x+a-1,y,1,b,g(v*.72))
    for i in range(1,9): rect(d,x0+i*w/9,y0,2,h,g(52)); rect(d,x0+i*w/9+2,y0,1,h,g(92-6*i))
    for y in(.0,.34,.69): rect(d,x0-4,y0+y*h,w+8,4,g(64)); rect(d,x0-4,y0+y*h,w+6,1,g(112))
    for _ in range(34):
        x=x0+r.uniform(6,w-24); y=y0+r.uniform(8,h-14); n=r.randint(3,7)
        for i in range(n): rect(d,x+i*4,y,2,2,g(150,12) if lights and r.random()<.75 else g(40))
def tops(d,r,x0,y0,w,tall=1.0):
    x=x0+6
    while x<x0+w-12:
        a=r.randint(4,17); b=(r.uniform(6,26)+(38 if r.random()<.16 else 0))*tall; v=70-24*(x-x0)/w; rect(d,x,y0-b,a,b+2,g(v)); rect(d,x,y0-b,a,1,g(v*1.35)); rect(d,x+a-1,y0-b,1,b,g(v*.75))
        if r.random()<.4: rect(d,x+a/2,y0-b-r.uniform(10,46)*tall,1,48*tall,g(v))
        x+=a+r.randint(1,9)
def hanging(d,r,x0,y1,w):
    for _ in range(26): x=x0+r.uniform(4,w-4); n=r.uniform(4,30); rect(d,x,y1,1+(r.random()<.3),n,g(48)); rect(d,x-2,y1+n,5,3,g(56))
def leg(d,r,x,y,w,n,bend=0):
    """One leg, down into the cloud. bend is how far it leans over by the bottom."""
    for i in range(int(n)):
        t=i/n; q=x+bend*t*t; v=78 if i%46>3 else 50
        rect(d,q,y+i,w,1,g(v*.72)); rect(d,q,y+i,w*.62,1,g(v)); rect(d,q+2,y+i,3,1,g(v*1.25))
    rect(d,x-7,y,w+14,9,g(58)); rect(d,x-7,y,w+14,1,g(96))
def torn(im,line,r):
    """Rubs out everything above a broken edge."""
    a=im.getchannel("A"); d=ImageDraw.Draw(a); p=[(line[0][0]*K,-9)]
    for (x,y),(u,v) in zip(line,line[1:]):
        for i in range(9): p.append(((x+(u-x)*i/9)*K,(y+(v-y)*i/9+r.uniform(-7,7))*K))
    p+=[(line[-1][0]*K,line[-1][1]*K),(line[-1][0]*K,-9)]; d.polygon(p,fill=0); im.putalpha(a)
def cable(d,a,b,sag):
    p=[((a[0]+(b[0]-a[0])*i/40)*K,(a[1]+(b[1]-a[1])*i/40+sag*4*(i/40)*(1-i/40))*K) for i in range(41)]; d.line(p,fill=g(50),width=int(1.6*K))
def finish(im,name):
    im=im.resize((W,H),Image.LANCZOS); a=im.getchannel("A").point(lambda v:255 if v>110 else 0); im.putalpha(a); im=im.crop((0,0,W,H)); im.save(f"{OUT}/downstream_stillwater_{name}.png",optimize=True); return im
def draw(kind):
    r=random.Random(41); im=Image.new("RGBA",(W*K,H*K),g(60)[:3]+(0,)); d=ImageDraw.Draw(im); legs=[BX+38,BX+140,BX+236,BX+336]
    top=Image.new("RGBA",im.size,g(60)[:3]+(0,)); t=ImageDraw.Draw(top); hanging(t,r,BX,BY+BH,BW); body(t,r,BX,BY,BW,BH,kind=="whole"); tops(t,r,BX,BY,BW)
    if kind=="leaning":
        # Her two legs on the east side gave way. The cable that pulled the gate open is still tight.
        for x,b,w in((legs[0],26,26),(legs[1],44,26)): leg(d,r,x,BY+BH-22,w,H-BY-BH+22,b)
        leg(d,r,legs[2]+22,BY+BH+22,24,74,60); leg(d,r,legs[3]+46,BY+BH+118,24,H-BY-BH-118,-10)
        top=top.rotate(-13,Image.BICUBIC,center=((BX+60)*K,(BY+BH)*K)); im.alpha_composite(top); d=ImageDraw.Draw(im); cable(d,(BX+BW+6,BY+190),(W-30,H+4),30); cable(d,(BX+BW-40,BY+92),(BX+BW+8,H+4),-14)
    else:
        for x in legs: leg(d,r,x,BY+BH-2,26,H-BY-BH+2)
        if kind=="fallen":
            torn(top,[(BX-30,BY-6),(BX+110,BY+8),(BX+175,BY+74),(BX+250,BY+62),(BX+300,BY+128),(BX+BW+40,BY+146)],r); t=ImageDraw.Draw(top)
            for i in range(9): x=BX+130+i*30; y=BY+(60 if i<4 else 118)+r.uniform(-10,30); rect(t,x,y-r.uniform(20,52),2,70,g(46))
        im.alpha_composite(top); d=ImageDraw.Draw(im)
        if kind=="whole": cable(d,(BX+BW,BY+150),(W-24,H+4),44)
    return finish(im,kind)
if __name__=="__main__":
    import sys; s=Image.new("RGB",(W*3,H),(96,116,136))
    for i,k in enumerate(("whole","leaning","fallen")): p=draw(k); s.paste(p,(i*W,0),p)
    if len(sys.argv)>1: s.save(sys.argv[1])
