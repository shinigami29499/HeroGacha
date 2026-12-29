"""Third Light (0) and Unbroken Vow (2) from their drafts: Celestia's own gold hair and rose, the sky of the first dawn, and the sign of the skill large and clear."""
from skill_tools import *
import cv2
def gold(im):
    a=np.asarray(im).astype(np.float32); h=cv2.cvtColor(a/255,cv2.COLOR_RGB2HSV); w=np.clip((h[...,1]-.10)/.08,0,1)*((h[...,0]>34)&(h[...,0]<66))*np.clip((h[...,2]-.45)/.2,0,1); w=cv2.GaussianBlur(w.astype(np.float32),(0,0),1.2)[...,None]; return Image.fromarray((a*(1-w)+a*np.array([1.0,.93,.70])*w).clip(0,255).astype('uint8'))
def bring(name,box):
    p=Image.open(f'out/{name}-draft.png').convert('RGB'); a=np.asarray(p); g=np.median(np.concatenate([a[:40].reshape(-1,3)]),0); m=cut(p,g,13); print(name,g); sky=dawn(); o=Image.composite(gold(p),sky,m); s=(box[2]-box[0]); return o.crop(box).resize((1024,1024),1)
rose=Image.open('celestia-final.png').convert('RGB').crop((440,520,540,630))
def put_rose(s,x,y,k):
    m=Image.new('L',(400,440)); ImageDraw.Draw(m).polygon([(v*4,w*4) for v,w in spline([(8,58),(14,26),(48,14),(78,26),(88,56),(76,90),(44,100),(18,88)],True)],fill=255); r=rose.resize((round(100*k*K),round(110*k*K)),1); m=m.resize(r.size,1); s.b.paste(r,(round((x-48*k)*K),round((y-57*k)*K)),m); s.d=ImageDraw.Draw(s.b)
# 0: a lily of light over her hand, the beam comes down through it
s=Sheet(bring('skc0-s50-24',(40,40,880,880))); X,Y=300,360
for w,c in ((150,(255,238,196)),(96,(255,248,224)),(44,(255,254,246))):
    m=Image.new('L',s.b.size); ImageDraw.Draw(m).rectangle(((X-w/2)*K,0,(X+w/2)*K,(Y+40)*K),fill=190); s.b=Image.composite(Image.new('RGB',s.b.size,c),s.b,m.filter(ImageFilter.GaussianBlur(10*K)).point(lambda v:v*3//4)); s.d=ImageDraw.Draw(s.b)
s.glow(X,Y,150,(255,250,226),.9)
for g,L,w in ((-78,165,34),(78,165,34),(-44,190,42),(44,190,42),(0,200,46)): s.petal((X,Y+90),g,L,w,(255,255,252),(250,236,204),(196,158,92))
s.done('sk-c0')
# 2: the blade stops at the star before her hands
s=Sheet(bring('skc2-s50-24',(190,20,830,660))); put_rose(s,315,165,1.15); X,Y=520,730
b=[(1100,40),(1100,250),(610,672),(560,694),(592,646)]; s.poly(b,(58,64,86),(24,26,40),5); s.poly([(1100,40),(592,646),(560,694),(1100,150)],(96,106,134)); s.d.line(s.z([(1100,150),(560,694)]),fill=(24,26,40),width=3*K)
s.glow(X,Y,170,(255,250,226),.95); s.star(X,Y,215,26,(255,240,190)); s.star(X,Y,170,20,(255,255,250),(214,170,90)); s.star(X,Y,90,20,(255,255,255),None,np.pi/4)
for q in range(9): t=q*2.1; s.star(X+240*np.cos(t)*(.7+.05*q),Y+200*np.sin(t)*(.7+.05*q),16,3,(255,250,226))
s.done('sk-c2')
