"""Evamor with Mor as the white spirit: draft spirit-a 70 -> start/spirit-fine.png. Eva's eyes resolute again, a faint smile for Mor, her hand on Eva's arm drawn clearly, the blade grows straight out of the fist (no guard)."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
K=5; A=Image.open('out/sty-spa-s50m70-24-draft.png').convert('RGB'); B=A.resize((A.width*K,A.height*K),1); d=ImageDraw.Draw(B); z=lambda *v:[(x*K,y*K) for x,y in v]
px=lambda x,y:tuple(int(v) for v in np.median(np.asarray(A)[y-1:y+2,x-1:x+2].reshape(-1,3),0))
def spline(p,n=24):
    p=np.array(p,float); q=np.vstack([2*p[0]-p[1],p,2*p[-1]-p[-2]]); o=[]
    for i in range(1,len(q)-2):
        for t in np.linspace(0,1,n,endpoint=False): a,b,c,e=q[i-1:i+3]; o.append(.5*(2*b+(c-a)*t+(2*a-5*b+4*c-e)*t*t+(3*b-a-3*c+e)*t**3))
    return o+[p[-1]]
def stroke(p,w,col=(34,28,36),taper=True):
    q=spline(p); n=len(q)
    for i,(x,y) in enumerate(q): r=w*K/2*((.3+.7*np.sin(np.pi*i/(n-1))) if taper else 1); d.ellipse((x*K-r,y*K-r,x*K+r,y*K+r),fill=col)
def fill(p,col,ink=None,w=1.6): o=z(*spline(list(p)+[p[0]])); d.polygon(o,fill=col); ink and d.line(o,fill=ink,width=round(w*K),joint='curve')
E=lambda x,y,a,b,col:d.ellipse(((x-a)*K,(y-b)*K,(x+a)*K,(y+b)*K),fill=col)
# Mor: nose, faint smile
E(281,465,7,8,px(300,470)); stroke([(281,463),(283,467)],1.1,(150,120,140)); E(298,487,6,4,px(290,480)); stroke([(286,484),(297,491),(312,484)],1.7,(96,62,84)); stroke([(311,482),(314,485)],1.2,(96,62,84))
# Eva: eyes, brows, nose, mouth
s=px(520,410)
for x,y,m in ((478,371,1),(554,386,-1)):
    fill([(x-17,y-3),(x-4,y-9),(x+16,y-2),(x+12,y+9),(x-6,y+13),(x-15,y+7)] if m>0 else [(x-15,y-6),(x+2,y-10),(x+18,y+1),(x+13,y+9),(x-4,y+13),(x-13,y+6)],(250,246,246)); E(x,y+1,8.5,11.5,(70,44,38)); E(x,y+4,6.8,7.5,(150,96,70)); E(x,y,3.4,5,(34,22,24)); E(x-3,y-5,2.6,3,(255,255,255))
fill([(462,362),(480,361),(498,371),(496,360),(478,353),(462,355)],s); fill([(536,378),(554,376),(574,386),(574,374),(554,367),(538,370)],s); stroke([(458,366),(467,363),(483,366),(499,376)],4.4); stroke([(457,365),(454,361)],2.2); stroke([(533,382),(546,377),(562,380),(576,389)],4.4); stroke([(574,387),(579,386)],2.2); stroke([(470,386),(480,386)],1.1,(120,84,80)); stroke([(548,400),(558,400)],1.1,(120,84,80))
stroke([(467,341),(484,348),(501,360)],3); stroke([(541,368),(556,364),(573,362)],3)
E(531,405,5,8,s); stroke([(531,402),(529,407),(532,408)],1.2,(140,92,84)); E(510,429,6,3,s); stroke([(502,428),(511,428),(521,431)],1.9,(110,62,62))
# Mor's hand round Eva's arm: four slender fingers of the pale spirit skin
arm=px(372,622); fill([(357,616),(375,618),(382,640),(374,664),(350,668),(344,656),(344,622)],(243,221,211)); d.rectangle((*z((343,616))[0],*z((352,632))[0]),fill=px(338,636))
for i,(x,y) in enumerate(((377,630),(381,640),(379,650),(373,659))):
    a,b=(343,624+i*9.5),(x,y+i*.4); fill([(a[0],a[1]-5),((a[0]+b[0])/2,(a[1]+b[1])/2-5),(b[0],b[1]-4),(b[0]+4,b[1]),(b[0],b[1]+4),((a[0]+b[0])/2,(a[1]+b[1])/2+3.8),(a[0],a[1]+5)],(250,238,246),(58,46,72),1.5)
# the blade out of the fist
C=B.copy(); M=Image.new('L',B.size)
g=px(772,900); dark=px(676,1010); q=ImageDraw.Draw(M); d=ImageDraw.Draw(C); d.rectangle((*z((655,935))[0],*z((700,1012))[0]),fill=(74,76,92)); d.rectangle((*z((700,925))[0],*z((760,985))[0]),fill=(150,164,200)); q.polygon(z((664,958),(688,950),(700,950),(704,1002),(684,994),(664,986)),fill=255); q.polygon(z((722,934),(746,934),(750,960),(740,972),(728,972)),fill=255); B=Image.composite(C,B,M.filter(ImageFilter.GaussianBlur(9))); d=ImageDraw.Draw(B)
bl=[(692,936),(722,930),(744,1012),(708,1020)]; d.polygon(z(*bl),fill=(214,240,254)); d.polygon(z((703,934),(713,932),(733,1014),(718,1018)),fill=(250,254,255)); d.line(z((692,936),(708,1020)),fill=(96,150,196),width=8); d.line(z((722,930),(744,1012)),fill=(96,150,196),width=8)
sk=px(705,905); fill([(686,922),(702,914),(726,916),(731,928),(724,942),(706,948),(690,942)],sk,(52,40,46),1.6); [stroke([(694+i*9,928-i),(697+i*9,945-i*1.5)],1.4,(90,62,62)) for i in range(4)]
o=B.resize(A.size,1); B.resize((1248,2208),1).save('start/spirit-fine.png')
c=Image.new('RGB',(1500,1500)); c.paste(o.crop((190,300,640,750)).resize((1500,1500),1)); c.save('../cards-redraw-2026-12-29/last.png'); o.crop((620,860,800,1100)).resize((720,960),1).save('../cards-redraw-2026-12-29/two.png')
