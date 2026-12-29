"""Celestia's small faces: laughing with closed eyes, and worried. The new eyes, brows and mouth are drawn roughly on her own face (celestia-final.png); a light repaint (jobs/faces2.json) joins them."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
A=Image.open('celestia-final.png').convert('RGB'); K=4; SKIN=tuple(int(v) for v in np.median(np.asarray(A)[655:675,650:668].reshape(-1,3),0)); INK=(74,48,62); print(SKIN)
c,s=np.cos(np.radians(-11.3)),np.sin(np.radians(-11.3)); at=lambda x,y,q=(652.7,619):((q[0]+x*c-y*s)*K,(q[1]+x*s+y*c)*K)          # face axes: x along the eyes, y down the face
def curve(d,pts,w,col=INK):
    p=np.array([at(*v) for v in pts]); t=np.linspace(0,1,40)[:,None]; q=(1-t)**2*p[0]+2*t*(1-t)*p[1]+t*t*p[2]; z=w*K*(.35+.65*np.sin(np.pi*t[:,0]))/2
    for (x,y),r in zip(q,z): d.ellipse((x-r,y-r,x+r,y+r),fill=col)
def mood(name,f):
    B=A.resize((A.width*K,A.height*K),1); d=ImageDraw.Draw(B); f(d); B.resize(A.size,1).save(f'start/{name}.png')
def blot(d,x,y,a,b): d.polygon([at(x+a*np.cos(t),y+b*np.sin(t)) for t in np.linspace(0,6.283,50)],fill=SKIN)
def glad(d):
    for x in (-61,61): blot(d,x,4,40,29); curve(d,((x-33,12),(x,-26),(x+33,12)),7)
    for x in (-88,88): curve(d,((x-6,14),(x,12),(x+4,20)),3)
    blot(d,0,75,34,13); m=[at(-20,68),at(0,73),at(21,68),at(15,86),at(0,93),at(-14,86)]; d.polygon(m,fill=(178,84,92)); d.polygon([at(-17,69),at(0,74),at(18,69),at(15,75),at(-14,75)],fill=(252,246,244)); d.line(m+[m[0]],fill=INK,width=8,joint='curve')
def worry(d):
    blot(d,0,75,30,11); curve(d,((-13,80),(0,70),(13,80)),4)
    curve(d,((-92,-34),(-62,-48),(-34,-58)),6,(120,84,40)); curve(d,((34,-58),(62,-48),(92,-34)),6,(120,84,40))
mood('mood-glad',glad); mood('mood-worry',worry)
