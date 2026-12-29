"""Evamor's four skills as square starts, from her own card (start/spirit-fine.png): 0 In Her Shadow, 1 Tipping Scale, 2 The Other Half, 3 Full Circle."""
import sys, numpy as np, cv2
from PIL import Image, ImageDraw, ImageFilter
from skill_tools import *
A=Image.open(sys.argv[1] if len(sys.argv)>1 else 'start/spirit-fine.png').convert('RGB'); INK=(58,60,92); WHITE=(238,243,250); SHADE=(190,202,226); DARK=(44,42,56)
def ground():
    y,x=np.mgrid[0:1024,0:1024]; f=np.clip(1.12-.34*np.hypot((x-512)/700,(y-430)/760),.72,1.1)[...,None]; return Image.fromarray(np.uint8(np.clip(np.array((140,142,172))*f,0,255)))
def flame_ring(s,c,r,w,a0,a1,col,ink=INK,seed=1,thin=True):
    """A band of flame on a circle from angle a0 to a1 (degrees), thick at the start, thin at the end, with tongues outside."""
    q=np.random.RandomState(seed); t=np.radians(np.linspace(a0,a1,90)); k=np.linspace(0,1,90); h=w*(np.sin(np.pi*np.clip(k*1.02,0,1))**.45 if not thin else (1-k)**.55*np.minimum(1,k*9)**.6)
    out=r+h*.55+h*.5*np.maximum(0,np.sin(k*np.pi*9+q.rand()*3))**2; inn=r-h*.5
    p=[(c[0]+o*np.cos(v),c[1]+o*np.sin(v)) for o,v in zip(out,t)]+[(c[0]+o*np.cos(v),c[1]+o*np.sin(v)) for o,v in zip(inn[::-1],t[::-1])]; s.poly(p,col,ink,4)
def figure(k=8):
    lab=cv2.cvtColor(np.asarray(A),cv2.COLOR_RGB2LAB).astype(np.int16); ref=np.median(lab[:30].reshape(-1,3),0); near=(np.abs(lab-ref)[...,1:].max(2)<k)&(np.abs(lab-ref)[...,0]<26); near=near.astype('uint8'); c,l,s,_=cv2.connectedComponentsWithStats(near,connectivity=4); g=np.isin(l,[i for i in range(1,c) if s[i,4]>3000]); return Image.fromarray(np.uint8(~g)*255).filter(ImageFilter.GaussianBlur(1))
def crop(x,y,w): return A.crop((x,y,x+w,y+w)).resize((1024,1024),1)
s=Sheet(crop(250,430,760)); s.done('sk-t0')
# 1: a balance, white flame in the one pan, a black flower in the other
s=Sheet(ground()); s.glow(300,500,250,(214,224,244),.55)
P=(512,300); th=np.radians(11); L=(P[0]-300*np.cos(th),P[1]+300*np.sin(th)); R=(P[0]+300*np.cos(th),P[1]-300*np.sin(th))
s.poly([(496,250),(528,250),(536,840),(488,840)],(176,182,206),INK); s.shape([(380,880),(420,846),(512,836),(604,846),(644,880),(512,900)],(176,182,206),INK)
s.poly([(L[0],L[1]-10),(P[0],P[1]-22),(R[0],R[1]-10),(R[0],R[1]+10),(P[0],P[1]+22),(L[0],L[1]+10)],(206,212,230),INK); s.star(P[0],P[1]-6,64,16,WHITE,INK)
for (x,y),col in ((L,WHITE),(R,DARK)):
    for v in (-104,104): s.d.line(s.z([(x,y),(x+v,y+250)]),fill=INK,width=7)
    s.shape([(x-128,y+248),(x,y+254),(x+128,y+248),(x+92,y+308),(x,y+330),(x-92,y+308)],(196,202,224),INK)
x,y=L[0],L[1]+248
s.shape([(x-74,y),(x-92,y-70),(x-52,y-120),(x-46,y-178),(x-4,y-236),(x+16,y-160),(x+58,y-130),(x+84,y-64),(x+66,y)],WHITE,INK); s.shape([(x-34,y),(x-42,y-50),(x-8,y-110),(x+12,y-66),(x+40,y-34),(x+30,y)],SHADE)
x,y=R[0],R[1]+232
for a,l in ((-78,120),(78,120),(-44,160),(44,160),(0,176),(-20,120),(24,116)): s.petal((x,y+10),a,l,40,(62,58,78),(36,34,48),(18,18,28))
for u,v,r in ((150,300,9),(420,640,7),(300,180,8),(640,560,7),(880,560,9)): s.shape([(u,v-r*2),(u+r,v),(u,v+r*1.4),(u-r,v)],WHITE)
s.done('sk-t1')
# 2: Eva alone; where her sister stood, white flame rises and closes round her
FIG=np.asarray(figure()).copy(); FIG[:332]=0; FIG[:425,:600]=0; FIG=Image.fromarray(FIG)
b=(430,330,740); box=(b[0],b[1],b[0]+b[2],b[1]+b[2]); s=Sheet(ground()); s.glow(200,560,330,(206,218,242),.6); flame_ring(s,(560,500),430,84,100,330,WHITE,seed=3); im=s.done('sk-t2')
m=np.asarray(FIG.crop(box).resize((1024,1024),1)).copy(); m[:430,:250]=0; im.paste(A.crop(box).resize((1024,1024),1),(0,0),Image.fromarray(m)); s=Sheet(im)
s.shape([(-60,1100),(-60,180),(40,60),(20,190),(120,110),(110,250),(236,230),(196,350),(286,420),(232,520),(250,640),(170,720),(240,830),(330,900),(300,1100)],WHITE,INK,5)
s.shape([(-60,1100),(-60,420),(30,300),(50,420),(120,470),(90,600),(130,720),(100,820),(190,930),(180,1100)],SHADE); s.shape([(-60,1100),(-60,640),(10,560),(40,700),(30,850),(90,960),(80,1100)],WHITE)
for u,v,r in ((330,300,11),(300,190,8),(380,130,9),(300,620,9),(880,250,8)): s.shape([(u,v-r*2),(u+r,v),(u,v+r*1.4),(u-r,v)],WHITE)
s.done('sk-t2')
# 3: both inside one full ring, half white, half black
s=Sheet(ground()); s.glow(530,420,330,(214,224,244),.5); flame_ring(s,(540,470),392,96,74,268,WHITE,seed=2); flame_ring(s,(540,470),392,96,254,448,DARK,(20,20,30),seed=5); im=s.done('sk-t3')
box=(60,330,1240,1510); im.paste(A.crop(box).resize((1024,1024),1),(0,190),FIG.crop(box).resize((1024,1024),1)); im.save('start/sk-t3.png')
o=Image.new('RGB',(1640,820)); [o.paste(Image.open(f'start/sk-t{i}.png').resize((816,816),1),((i-2)*820,0)) for i in (2,3)]; o.save('../cards-redraw-2026-12-29/two.png')
