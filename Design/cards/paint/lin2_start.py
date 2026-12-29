"""Lin's starting picture from the card the owner chose (pose, burning fists, dragon ring): head on the mark, quiet brick-red ground instead of the dark glow. 832 x 1472."""
import sys, cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
im=Image.open('../flow-full/xl-lin-2.png').convert('RGB'); W,H=im.size
if len(sys.argv)>1:
    c=im.crop((330,190,630,490)).resize((900,900),1); d=ImageDraw.Draw(c)
    for k in range(0,300,50): d.line([(k*3,0),(k*3,900)],fill=(0,255,0)); d.line([(0,k*3),(900,k*3)],fill=(0,255,0)); d.text((k*3+2,2),str(330+k),fill=(255,255,0)); d.text((2,k*3+2),str(190+k),fill=(255,255,0))
    c.save('../cards-redraw-2026-12-29/head0.png')
a=np.asarray(im).astype(float); b=cv2.bilateralFilter(np.asarray(im),7,30,7).astype(float); r,g,l=b[...,0],b[...,1],b[...,2]
e=cv2.dilate(cv2.Canny(cv2.cvtColor(np.asarray(im),cv2.COLOR_RGB2GRAY),30,70),np.ones((3,3)))
like=(r-l>22)&(g<78)&(r<178)&(l<58)&(r>44)&(e==0)
c,n,s,_=cv2.connectedComponentsWithStats(like.astype(np.uint8),connectivity=4)
hero=Image.new('L',(W,H)); ImageDraw.Draw(hero).polygon([(370,330),(395,240),(450,210),(530,240),(560,330),(640,440),(700,700),(720,820),(880,1010),(896,1200),(160,1200),(150,1080),(330,840),(290,690),(300,640),(360,500)],fill=255); hero=np.asarray(hero)>0
big=np.zeros(n.shape,bool)
for i in range(1,c):
    if s[i,4]>60 and hero[n==i].mean()<.5: big|=n==i
m=cv2.dilate(big.astype(np.uint8)*255,np.ones((5,5))); m=np.asarray(Image.fromarray(m).filter(ImageFilter.GaussianBlur(1.2)),float)[...,None]/255
G=np.array([196,112,96.]); a=a*(1-m)+G*m; a[1030:1090,725:790]=np.where(np.abs(a[1030:1090,725:790]-a[1030:1090,725:790].mean((0,1))).max(2,keepdims=True)<90,a[1030:1090,725:790],a[1030:1090,725:790])
from lin_start import place
EY=(449.5,357.5); o=place(a,EY,212,G); o.save('start/lin-fire.png'); o.save('../cards-redraw-2026-12-29/last.png')
