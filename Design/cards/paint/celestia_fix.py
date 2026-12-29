"""Repairs on Celestia before the fine pass: the rose in her hair, the closed ring of the staff, a clearer gold ground."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
im=Image.open('out/sty-cels-s50m65-24-draft.png').convert('RGB'); W,H=im.size; a=np.asarray(im).astype(float)
b=np.asarray(im.filter(ImageFilter.MedianFilter(5))).astype(float)
# the ground: what is like its neighbours at the rim and hangs together; no face, no cloth
import cv2
warm=b[...,0]-b[...,2]; Y=np.arange(H)[:,None]; like=(b.mean(2)>150)&(b.mean(2)<np.interp(Y,[0,H],[214,204]))&(warm>10)&(warm<62)&((b[...,0]-b[...,1])<26)
g=np.asarray(im.convert('L').filter(ImageFilter.FIND_EDGES)).astype(float); like&=np.asarray(Image.fromarray(g.clip(0,255).astype('uint8')).filter(ImageFilter.MaxFilter(3))).astype(int)<16
keep=Image.new('L',(W,H)); ImageDraw.Draw(keep).polygon([(330,250),(490,250),(520,380),(600,560),(800,1000),(832,1300),(700,1472),(0,1472),(0,1340),(200,820),(260,560),(320,480),(310,350)],fill=255); like&=np.asarray(keep)==0
c,n,st,_=cv2.connectedComponentsWithStats(like.astype(np.uint8),connectivity=4); bg=like&(st[n,4]>250); bg=np.asarray(Image.fromarray((bg*255).astype('uint8')).filter(ImageFilter.MaxFilter(5)))>0
k=np.asarray(Image.fromarray((bg*255).astype('uint8')).filter(ImageFilter.GaussianBlur(1)),float)[...,None]/255; a=a*(1-k)+a*np.array([1.06,1.05,.93])*k          # a shade clearer, its own soft course stays
B=Image.fromarray(a.clip(0,255).astype('uint8')).resize((W*3,H*3),1); d=ImageDraw.Draw(B)
d.arc([3*v for v in (696,146,806,250)],230,310,fill=(84,60,44),width=39); d.arc([3*v for v in (698,148,804,248)],228,312,fill=(212,180,120),width=27)
cx,cy=309,384
for r,c in ((27,(150,62,84)),(25,(240,160,176))): d.ellipse([3*(cx-r),3*(cy-r),3*(cx+r),3*(cy+r)],fill=c)
for r,s,e in ((21,200,380),(17,20,200),(12,240,420),(8,60,260),(4,0,360)): d.arc([3*(cx-r),3*(cy-r),3*(cx+r),3*(cy+r)],s,e,fill=(196,92,116),width=8)
B.resize((1248,2208),1).save('start/celestia-fine.png')
