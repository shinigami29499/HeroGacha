"""Lielle's big sheet, 1792 x 2400: the first picture (rapier2-hush-24) sharp in the middle, the rim that Flow painted on round it. Run from D:/AnimeArt/HeroGacha."""
from PIL import Image, ImageFilter
import numpy as np
rim=Image.open('flow-full/xl-lielle-4.png').convert('RGB'); h=Image.open('rapier/draft/rapier2-hush-24.png').convert('RGB')
def fit(k,S,X,Y,step):   # k: sheet made smaller by k; compares the figure, not the ground
    a=np.asarray(rim.convert('L').resize((896//k,1200//k),3),float); best=(1e9,)
    for s in S:
        b=np.asarray(h.convert('L').resize((round(1248*s/k),round(2208*s/k)),3),float)
        for x in X:
            for y in Y:
                c=a[y//k+200//k//1:y//k+800//k, x//k+60//k:x//k+480//k]; d=b[200//k:800//k,60//k:480//k]
                n=min(c.shape[0],d.shape[0]),min(c.shape[1],d.shape[1])
                if min(n)<20: continue
                e=np.abs(c[:n[0],:n[1]]-d[:n[0],:n[1]]).mean()
                if e<best[0]: best=(e,s,x,y)
    return best
b=fit(8,np.arange(.38,.50,.005),range(104,260,8),range(0,240,8),8); print(b)
b=fit(4,np.arange(b[1]-.006,b[1]+.007,.002),range(b[2]-12,b[2]+13,4),range(b[3]-12,b[3]+13,4),4); print(b)
b=fit(1,np.arange(b[1]-.002,b[1]+.0021,.0005),range(b[2]-4,b[2]+5),range(b[3]-4,b[3]+5),1); print(b)
_,s,x,y=b; big=rim.resize((1792,2400),3); q=h.resize((round(1248*2*s),round(2208*2*s)),3)
m=Image.new('L',q.size,0); m.paste(255,(40,40,q.width-40,q.height-(0 if 2*y+q.height>=2400 else 40))); m.paste(0,(900,1560,q.width,q.height)); m.paste(0,(800,1700,q.width,q.height)); m=m.filter(ImageFilter.GaussianBlur(14)); big.paste(q,(2*x,2*y),m); 
# the strand that the old card's edge cut at the left gets its curve back
from PIL import ImageDraw
k=4; bx=(190,860,330,1040); p=big.crop(bx).resize(((bx[2]-bx[0])*k,(bx[3]-bx[1])*k),3); d=ImageDraw.Draw(p)
P=lambda x,y:((x/1.6+190-bx[0])*k,(y/1.6+760-bx[1])*k)
def bow(a,b,c,e): return [tuple((1-t)**3*a[i]+3*(1-t)**2*t*b[i]+3*(1-t)*t*t*c[i]+t**3*e[i] for i in (0,1)) for t in (j/60 for j in range(61))]
edge=bow(P(84,222),P(38,262),P(44,352),P(112,390)); col=big.getpixel((236,950)); d.polygon(edge+[P(75,360),P(72,300),P(72,250)],fill=col); d.line(edge,fill=(120,140,165),width=5)
big.paste(p.resize((bx[2]-bx[0],bx[3]-bx[1]),3),bx[:2]); big.save('cards-xl/lielle-big.png'); print('placed',2*x,2*y,q.size)
