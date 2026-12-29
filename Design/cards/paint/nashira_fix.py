"""Repairs on Nashira before the fine pass: rose fringe and front strands, crescent horns with the rose moth, star lines in the cloak, even ground."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
im=Image.open('out/sty-nash-s50m65-24-draft.png').convert('RGB'); W,H=im.size; a=np.asarray(im).astype(float); g=np.array([161,152,203.])
def area(*p,soft=1.3):
    m=Image.new('L',(W,H)); d=ImageDraw.Draw(m); [d.polygon(q,fill=255) for q in p]; return np.asarray(m.filter(ImageFilter.GaussianBlur(soft)),float)/255
horn=area([(376,296),(380,200),(412,92),(430,92),(440,160),(412,205),(416,290)],[(520,358),(536,260),(560,222),(600,170),(616,172),(612,225),(572,262),(582,312),(545,345)],soft=1)
hairline=area([(380,300),(384,262),(420,246),(420,300)],[(518,362),(518,282),(545,318),(556,350)],soft=1); k=horn[...,None]; a=a*(1-k)+k*(g*(1-hairline[...,None])+np.array([104,58,118.])*hairline[...,None])
f=area([(410,286),(438,258),(470,262),(506,290),(530,330),(545,400),(536,470),(505,492),(492,440),(486,418),(452,408),(414,392),(409,330)],[(398,276),(376,300),(352,338),(330,350),(312,420),(290,520),(262,560),(300,520),(332,470),(340,420),(326,372),(340,345),(372,335),(408,318),(410,290)])
skin=np.clip((a[...,0]-a[...,2]-8)/14,0,1); L=a.mean(2); r=np.stack([np.interp(L,[0,35,70,110,170,255],c) for c in ([20,60,176,232,250,255],[16,30,88,146,196,240],[28,44,118,170,208,244])],2); k=(f*(1-skin))[...,None]; a=a*(1-k)+r*k
B=Image.fromarray(a.clip(0,255).astype('uint8')).resize((W*3,H*3),1); d=ImageDraw.Draw(B); S=lambda p:[(x*3,y*3) for x,y in p]
def crescent(b,t,bulge,wide):
    b,t=np.array(b,float),np.array(t,float); k=np.linspace(0,1,60)[:,None]; m=(b+t)/2+np.array(bulge); q=(1-k)**2*b+2*k*(1-k)*m+k*k*t; v=np.gradient(q,axis=0); n=np.stack([-v[:,1],v[:,0]],1)/np.hypot(*v.T)[:,None]; w=wide*(1-k)**.75
    p=S(np.concatenate([q+n*w,(q-n*w)[::-1]])); d.polygon(p,fill=(216,218,230)); d.polygon(S(np.concatenate([q+n*w,(q+n*w*.1)[::-1]])),fill=(150,150,178)); d.line(p+[p[0]],fill=(48,36,62),width=6)
crescent((397,292),(438,132),(-58,-14),13); crescent((536,352),(628,226),(40,46),13)
for w in ([(612,300),(640,262),(656,272),(646,300)],[(612,300),(596,262),(580,270),(588,296)],[(612,300),(640,304),(636,326),(620,322)],[(612,300),(586,300),(586,320),(602,322)]): d.polygon(S(w),fill=(238,150,178)); d.line(S(w+[w[0]]),fill=(110,46,80),width=5)
d.line(S([(612,292),(612,318)]),fill=(70,34,60),width=9)
for c in ([(262,890),(300,930),(286,985),(232,1010),(206,1062)],[(700,1095),(668,1130),(690,1170),(650,1205)],[(286,1290),(262,1330),(290,1372)]):
    d.line(S(c),fill=(196,200,236),width=4)
    for x,y in c: d.ellipse([3*x-9,3*y-9,3*x+9,3*y+9],fill=(244,244,255))
im=B.resize((W,H),1); a=np.asarray(im).astype(float); b=np.asarray(im.filter(ImageFilter.MedianFilter(5))).astype(float); bg=np.abs(b-np.array([160,152,200])).max(2)<13; bg[1300:]=np.abs(b[1300:]-g).max(2)<16
k=np.asarray(Image.fromarray((bg*255).astype('uint8')).filter(ImageFilter.GaussianBlur(1)),float)[...,None]/255; a=a*(1-k)+(g*np.array([1.06,1.05,1.05]))*k
l=a.mean(2,keepdims=True)/255; a=a*(1+.08*np.clip((l-.35)/.4,0,1)*(1-k)); Image.fromarray(a.clip(0,255).astype('uint8')).resize((1248,2208),1).save('start/nashira-fine.png')
