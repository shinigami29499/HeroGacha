"""Lin's dragon skill as a square start: her new bust low at the left, the dragon of her new card large above and behind her. All from her own card."""
import sys; import numpy as np, cv2
from PIL import Image, ImageFilter
from skill_tools import *
A=Image.open('start/lin-fire-fine.png').convert('RGB'); L=Image.open('start/stand-lin.png').convert('RGB'); print(L.size, L.getpixel((5,5)))
G=(176,84,70); y,x=np.mgrid[0:1024,0:1024]; f=np.clip(1.12-.42*np.hypot((x-600)/800,(y-420)/800),.6,1.1)[...,None]; B=Image.fromarray(np.uint8(np.clip(np.array(G)*f,0,255)))
def ground_mask(p,k):
    a=np.asarray(p).astype(np.int16); lab=cv2.cvtColor(np.asarray(p),cv2.COLOR_RGB2LAB).astype(np.int16); ref=np.median(lab[:24].reshape(-1,3),0)
    near=(np.abs(lab-ref).max(2)<k).astype('uint8'); c,l,s,_=cv2.connectedComponentsWithStats(near,connectivity=4); g=np.isin(l,[i for i in range(1,c) if s[i,4]>900]); m=cv2.morphologyEx((~g).astype('uint8')*255,cv2.MORPH_OPEN,np.ones((3,3),'uint8'))
    c,l,s,_=cv2.connectedComponentsWithStats(m,connectivity=8); m=np.where(np.isin(l,[i for i in range(1,c) if s[i,4]>400]),255,0).astype('uint8'); return Image.fromarray(m).filter(ImageFilter.GaussianBlur(1))
def put(p,m,at,z,turn=0):
    p=p.resize((round(p.width*z),round(p.height*z)),1); m=m.resize(p.size,1)
    if turn: p=p.rotate(turn,3,True,fillcolor=G); m=m.rotate(turn,3,True)
    B.paste(p,at,m)
if __name__=='__main__':
    D=A.crop((430,40,1248,620)); W=A.crop((0,40,1248,620)); M=ground_mask(W,11).crop((430,0,1248,580)); a=np.asarray(M).copy(); a[285:, :430]=0; M=Image.fromarray(a)
    put(D,M,(-215,-60),1.5,0)
    m=ground_mask(L,9); box=(190,30,830,480); z=1.62                      # her bust: eyes near (416,205) of the standing figure
    c=np.asarray(L.crop(box)).astype(int); g=(c[...,1]>c[...,0]+12)&(c[...,1]>c[...,2]); mm=np.asarray(m.crop(box)).copy(); mm[cv2.dilate(g.astype('uint8'),np.ones((3,3)))>0]=0
    put(L.crop(box),Image.fromarray(mm).filter(ImageFilter.GaussianBlur(.8)),(0,1024-round(450*z)),z)
    B.save('start/sk-n3.png'); B.save('../cards-redraw-2026-12-29/two.png')
