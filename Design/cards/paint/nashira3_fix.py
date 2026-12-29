"""Nashira, betrayal and lies: the two drafts put together (draft 55 with the clear face and the softer cloak of draft 65), Lielle's lily hidden in the lining, pinker fringe -> start/nashira-c.png for the fine pass. Coordinates are those of the 832 x 1472 canvas."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np, sys
A=Image.open('out/sty-nasb-s50m55-24-draft.png').convert('RGB'); B=Image.open('out/sty-nasb-s50m65-24-draft.png').convert('RGB'); W,H=A.size; k=H/1300
def mask(polys,soft):
    m=Image.new('L',(W,H)); d=ImageDraw.Draw(m); [d.polygon([(x*k,y*k) for x,y in p],fill=255) for p in polys]; return m.filter(ImageFilter.GaussianBlur(soft))
o=A.copy()
o.paste(B,(0,0),mask([[(0,790),(110,790),(235,800),(262,930),(262,1060),(240,1175),(0,1190)],[(575,700),(700,640),(735,640),(735,1200),(560,1200),(548,1010),(560,880),(590,800)]],7))
o.paste(B,(0,0),mask([[(306,312),(330,300),(352,322),(372,345),(395,368),(420,384),(414,402),(380,420),(352,426),(326,408),(312,380)]],3))
s=Image.open('start/nashira-b.png').convert('RGB'); f=np.asarray(o).astype(float); z=np.asarray(mask([[(296,330),(300,270),(345,225),(410,225),(462,280),(478,350),(462,425),(425,395),(420,345),(385,345),(355,300),(320,300)]],8),float)[...,None]/255
r=f; hair=((r[...,0]>r[...,1]+38)&(r[...,2]>r[...,1]+14)); hair=np.asarray(Image.fromarray((hair*255).astype('uint8')).filter(ImageFilter.GaussianBlur(1.2)),float)[...,None]/255; f=f*(1-z*hair*.75)+(f*np.array([1.17,.94,1.0]))*z*hair*.75
o=Image.fromarray(f.clip(0,255).astype('uint8'))
# the lily
q=Image.open('lielle.png').convert('RGB').crop((590,330,900,700)); m=Image.new('L',(620,740)); ImageDraw.Draw(m).polygon([(262,226),(306,284),(372,212),(378,278),(402,292),(384,336),(446,322),(444,380),(504,406),(440,440),(440,508),(376,498),(368,520),(322,510),(282,498),(240,488),(200,524),(166,488),(200,440),(228,428),(178,412),(158,334),(196,328),(240,352),(236,296)],fill=255)
m=m.resize((310,370),1); q=Image.fromarray((np.asarray(q)*np.array([.78,.76,.93])).astype('uint8')); q.putalpha(m); q=q.crop((76,102,256,266)).resize((128,117),1).rotate(-24,Image.BICUBIC,expand=True)
X,Y=738,1005; big=o.resize((W*3,H*3),1); d=ImageDraw.Draw(big); t=lambda *v:[(3*(X+x),3*(Y+y)) for x,y in v]
for p,c in (([(-14,20),(-30,62),(-26,112),(-12,100),(0,116),(0,62),(4,22)],(44,74,150)),([(4,20),(24,60),(22,104),(36,92),(48,100),(42,50),(22,14)],(56,92,176))): d.polygon(t(*p),fill=c); d.line(t(*p,p[0]),fill=(22,24,56),width=5)
o=big.resize((W,H),1); o.paste(q,(X-q.width//2,Y-q.height//2),q)
o.resize((1248,2208),1).save('start/nashira-c.png'); o.resize((736,1300),1).save('../cards-redraw-2026-12-29/last.png')
