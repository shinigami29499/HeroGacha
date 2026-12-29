"""Celestia's starting picture from her style draft: golden hair and ground, long skirt, rose, staff. Same canvas as lin_start.py."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
from lin_start import place
src=Image.open('out/sty-celestia-s60-24-draft.png').convert('RGB'); a=np.asarray(src).astype(float); H,W=a.shape[:2]
g=np.median(a[420:700,:14].reshape(-1,3),0); g=np.median(a[:40,250:420].reshape(-1,3),0); bg=np.abs(np.asarray(src.filter(ImageFilter.MedianFilter(3))).astype(float)-g).max(2)<7
def area(*polys,soft=1.5):
    m=Image.new('L',(W,H)); d=ImageDraw.Draw(m); [d.polygon(p,fill=255) for p in polys]; return np.asarray(m.filter(ImageFilter.GaussianBlur(soft)),float)/255
ring=area([(190,0),(245,0),(130,110),(92,200),(100,262),(150,350),(130,372),(28,292),(28,230),(55,120),(120,30)],[(685,0),(760,0),(800,80),(795,160),(748,262),(706,268),(750,180),(758,110),(728,40)],soft=1)
a=a*(1-ring[...,None])+g*ring[...,None]; bg|=ring>.5
skin=area([(330,300),(420,270),(500,280),(495,340),(465,395),(400,400),(350,370)],[(245,820),(280,650),(345,630),(368,640),(300,760),(250,830)],[(680,830),(700,765),(790,725),(832,730),(832,800),(760,800)],[(120,640),(235,610),(200,725),(120,700)],[(490,980),(530,900),(600,900),(600,990),(500,1050)])
warm=np.clip((a[...,0]-a[...,2]-4)/10,0,1)*np.clip((a.mean(2)-90)/40,0,1)*(1-skin)*~bg; hair=warm[...,None]; a=a*(1-hair+hair*np.array([1.0,.91,.66]))
a=a*(1-bg[...,None])+a*bg[...,None]*np.array([.97,.89,.70])
im=Image.fromarray(a.clip(0,255).astype('uint8')); d=ImageDraw.Draw(im)
d.polygon([(446,1236),(478,1190),(612,1142),(628,1250),(660,1472),(340,1472),(345,1335),(440,1292)],fill=(170,181,201)); d.polygon([(560,1160),(612,1142),(628,1250),(660,1472),(590,1472)],fill=(128,146,176))
for p in ([(470,1200),(430,1340),(410,1472)],[(530,1172),(510,1330),(505,1472)],[(585,1150),(590,1330),(600,1472)],[(446,1240),(345,1340),(340,1472)]): d.line(p,fill=(70,66,82),width=3,joint='curve')
for r,c in ((25,(196,96,116)),(20,(236,150,166)),(13,(214,118,138)),(7,(244,176,188))): d.ellipse((303-r,283-r,303+r,283+r),fill=c)
im=place(np.asarray(im).astype(float),(413,305),265,np.median(np.asarray(im)[4:40,250:420].reshape(-1,3),0)); im.save('start/celestia-gold.png')
B=im.resize((832*3,1472*3),1); d=ImageDraw.Draw(B); q=lambda *p:[tuple(3*v for v in x) for x in p]
d.line(q((752,262),(806,1472)),fill=(52,42,52),width=48); d.line(q((752,262),(806,1472)),fill=(44,54,92),width=36); d.line(q((749,262),(803,1472)),fill=(82,96,142),width=9)
d.ellipse([3*v for v in (694,142,806,254)],outline=(84,58,40),width=39); d.ellipse([3*v for v in (696,144,804,252)],outline=(214,176,98),width=27); d.polygon(q((750,156),(766,198),(750,242),(734,198)),fill=(214,204,244),outline=(84,70,120)); d.polygon(q((750,156),(766,198),(750,198)),fill=(248,246,255)); d.polygon(q((738,252),(766,252),(762,300),(744,300)),fill=(204,164,88),outline=(84,58,40))
B.resize((832,1472),1).save('start/celestia-staff.png')
