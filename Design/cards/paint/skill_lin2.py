"""Lin's three smaller skills as square starts: 0 Rising Flame (her fist from her own card), 1 Fire Dome (she stands inside, an arrow breaks on it), 2 Ember Step (boot and a sweep of fire)."""
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFilter
from skill_tools import *
A=Image.open('lin-new.png').convert('RGB'); RED,OR,YE,PALE=(206,92,56),(240,146,70),(252,204,112),(255,238,184); INK=(112,44,30); r=np.random.RandomState(5)
def ground():
    y,x=np.mgrid[0:1024,0:1024]; f=np.clip(1.1-.4*np.hypot((x-512)/760,(y-470)/760),.62,1.08)[...,None]; return Image.fromarray(np.uint8(np.clip(np.array((190,96,80))*f,0,255)))
def band(s,pts,w,col,tongues=0,ink=None):
    """A streak of flame along a line: thick in the middle, pointed at both ends, tongues on its outer side."""
    q=np.array(spline(pts)); d=np.gradient(q,axis=0); n=np.stack([d[:,1],-d[:,0]],1)/np.maximum(np.linalg.norm(d,axis=1),1e-6)[:,None]; k=np.linspace(0,1,len(q)); h=w*np.sin(np.pi*k)**.6
    o=h*.5+tongues*w*np.sin(np.pi*k)*np.maximum(0,np.sin(k*np.pi*11+r.rand()*4))**3; s.poly([tuple(v) for v in q+n*o[:,None]]+[tuple(v) for v in (q-n*(h*.5)[:,None])[::-1]],col,ink,3)
# 0
s=Sheet(A.crop((66,1010,486,1430)).resize((1024,1024),1)); s.done('sk-n0')
# 1
s=Sheet(ground()); s.glow(512,560,330,(238,150,96),.5); im=s.done('sk-n1')
from skill_lin import ground_mask
L=Image.open('start/stand-lin.png').convert('RGB'); box=(150,40,700,860); c=np.asarray(L.crop(box)).astype(int); m=np.asarray(ground_mask(L,9).crop(box)).copy(); g=(c[...,1]>c[...,0]+12)&(c[...,1]>c[...,2]); m[cv2.dilate(g.astype('uint8'),np.ones((3,3)))>0]=0; z=.86; size=(round(550*z),round(820*z)); im.paste(L.crop(box).resize(size,1),(268,300),Image.fromarray(m).resize(size,1)); s=Sheet(im)
dome=[(110,900),(120,640),(230,370),(420,232),(600,226),(800,350),(908,620),(916,900)]
band(s,dome,120,RED,1.0); band(s,dome,84,OR,.6); band(s,dome,46,YE,.3); band(s,dome,18,PALE)
base=[(90,890),(300,960),(512,975),(730,960),(936,890)]; band(s,base[::-1],80,OR,.7); band(s,base[::-1],40,YE,.2)
s.poly([(20,70),(36,52),(252,268),(236,284)],(86,62,56),(40,28,30),3); [s.poly([(k+26,k+46),(k+46,k+30),(k+58,k-14),(k+30,k-30)],(214,206,206),(40,28,30),3) or s.poly([(k+26,k+46),(k+44,k+62),(k-2,k+76),(k-26,k+50)],(190,180,184),(40,28,30),3) for k in (0,34)]; s.star(262,296,120,24,PALE,None,.4); s.glow(262,296,70,(255,246,214),.9)
s.done('sk-n1')
# 2
s=Sheet(ground()); s.glow(640,640,300,(240,150,90),.5)
arc=[(180,930),(470,950),(760,850),(900,600),(850,320),(700,130)]; band(s,arc,190,RED,.8); band(s,arc,130,OR,.5); band(s,arc,72,YE,.3); band(s,arc,26,PALE)
B1,B2,EDGE=(74,46,38),(106,68,48),(34,22,24)
s.shape([(120,-60),(420,-60),(470,200),(520,440),(560,600),(700,690),(790,760),(770,840),(640,850),(480,800),(330,800),(270,700),(250,480),(180,220)],B2,EDGE,6)
s.shape([(120,-60),(420,-60),(456,150),(210,230)],B1,EDGE,5)
s.shape([(330,800),(480,800),(640,850),(770,840),(790,812),(806,850),(760,892),(620,900),(470,856),(330,862)],(48,32,32),EDGE,4)
for a,b in (((214,300),(480,250)),((246,450),(520,400)),((262,610),(566,560))): s.poly([(a[0]-8,a[1]-26),(b[0]+8,b[1]-26),(b[0]+12,b[1]+26),(a[0]-4,a[1]+26)],B1,EDGE,4); mx,my=(a[0]*.35+b[0]*.65,a[1]*.35+b[1]*.65); s.poly([(mx-26,my-30),(mx+26,my-36),(mx+30,my+26),(mx-22,my+32)],(196,160,96),EDGE,4)
for x,y,k in ((900,900,12),(130,800,10),(760,560,10),(940,420,9),(560,960,9)): s.shape([(x,y-k*2),(x+k,y),(x,y+k*1.4),(x-k,y)],YE)
s.done('sk-n2')
o=Image.new('RGB',(1640,548)); [o.paste(Image.open(f'start/sk-n{i}.png').resize((544,544),1),(i*548,0)) for i in range(3)]; o.save('../cards-redraw-2026-12-29/last.png')
