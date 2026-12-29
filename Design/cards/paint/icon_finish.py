"""Last touches on the painted signs, without the graphics card -> out/sign-<name>.png (1024): Full Circle gets the finished standing figure; Celestia's hand its light skin, the scrap of cloth between the fingers goes; Sanctuary gets two people instead of pawns."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np, cv2, glob, shutil
from skill_tools import Sheet
g=lambda n:sorted(glob.glob(f'out/ic-{n}-s50*-draft.png'))[0]
for n,s in (('e_shadow','e_shadow'),('e_scale','e_scale'),('e_half','e_half'),('n_fist','n_fist2'),('n_dome','n_dome'),('n_step','n_step'),('n_dragon','n_dragon2'),('c_third','c_third'),('c_vow','c_vow'),('w_water','w_water2'),('w_current','w_current'),('w_trust','w_trust2'),('w_smile','w_smile')): shutil.copy(g(s),f'out/sign-{n}.png')
# Full Circle: ring as painted, the figure of the draft away, the finished one in
A=Image.open(g('e_circle')).convert('RGB'); a=np.asarray(A).copy(); y,x=np.mgrid[0:1024,0:1024]; r=np.hypot(x-512,y-520); b=np.zeros_like(a); rr=np.clip(r/366,0,1)[...,None]; c0,c1=np.array((196,202,228.)),np.array((142,144,176.)); b=(c0*(1-rr)+c1*rr); m=cv2.GaussianBlur((r<360).astype('float32'),(0,0),5)[...,None]
ref=np.median(a[(r>350)&(r<362)&(np.abs(x-512)>240)],0); b=b+(ref-c1)*rr; a=(a*(1-m)+b*m).clip(0,255).astype('uint8'); im=Image.fromarray(a); t=Image.new('L',(1024,1024)); ImageDraw.Draw(t).ellipse((560,835,650,895),fill=255); ImageDraw.Draw(t).ellipse((430,840,520,890),fill=255); im.paste(Image.fromarray(b.clip(0,255).astype('uint8')),(0,0),t.filter(ImageFilter.GaussianBlur(5))); f=Image.open('cuts/stand-evamor.png'); k=700/f.height; f=f.convert('RGBa').resize((round(f.width*k),700),1).convert('RGBA'); im.paste(f,(516-f.width//2,170),f); im.save('out/sign-e_circle.png')
# the hand
a=np.asarray(Image.open(g('c_return')).convert('RGB')).copy(); h=cv2.cvtColor(a,cv2.COLOR_RGB2HSV).astype(int); f=a.astype(float); P=Image.new('L',(1024,1024)); ImageDraw.Draw(P).polygon([(140,190),(330,330),(520,300),(740,480),(760,660),(700,880),(260,1020),(80,1000),(0,840),(0,780),(300,500),(120,260)],fill=255)
skin=(np.asarray(P)>0)&(h[...,2]>120)&(h[...,2]<235)&((h[...,0]<16)|(h[...,0]>170))&(h[...,1]>30)&(h[...,1]<120); w=cv2.GaussianBlur(cv2.morphologyEx(skin.astype('uint8'),cv2.MORPH_OPEN,np.ones((5,5),'uint8')).astype('float32'),(0,0),1.2)[...,None]; ref=np.median(f[skin],0); print('hand',ref); f=f*(1-w)+np.clip(f/ref*np.array((236,208,200)),0,255)*w
Image.fromarray(f.clip(0,255).astype('uint8')).save('out/sign-c_return.png')
q=np.asarray(Image.open('out/sign-c_return.png')).copy(); P=Image.new('L',(1024,1024)); ImageDraw.Draw(P).polygon([(20,836),(70,790),(180,712),(236,726),(236,752),(196,806),(140,900),(100,960),(20,930)],fill=255); ImageDraw.Draw(P).polygon([(92,1004),(130,966),(200,940),(236,930),(236,1023),(92,1023)],fill=255); w=(np.asarray(P)>0)&(q.min(2)>214); w=cv2.dilate(cv2.morphologyEx(w.astype('uint8'),cv2.MORPH_OPEN,np.ones((5,5),'uint8')),np.ones((5,5),'uint8')); yy=np.linspace(0,1,1024)[:,None,None]; bg=np.median(q[840:870,2:10].reshape(-1,3),0)*np.ones((1024,1,1)); w=cv2.GaussianBlur(w.astype('float32'),(0,0),1)[...,None]; q=(q*(1-w)+bg*w).astype('uint8'); Image.fromarray(q).save('out/sign-c_return.png')
# two people in the flower
s=Sheet(Image.open(g('c_sanct')).convert('RGB')); d=(104,92,132); s.glow(512,560,118,(255,248,216),1)
def person(x,y,k,skirt,hair):
    f=lambda p:[(x+u*k,y+v*k) for u,v in p]
    if hair: s.shape(f([(-20,-250),(0,-272),(20,-250),(30,-190),(34,-110),(18,-96),(-18,-96),(-34,-110),(-30,-190)]),d)
    s.shape(f([(-18,-246),(0,-268),(18,-246),(14,-222),(0,-210),(-14,-222)]),d); s.poly(f([(-7,-216),(7,-216),(9,-198),(30,-188),(38,-120),(30,-96),(22,-110),(20,-140),(skirt,30),(-skirt,30),(-20,-140),(-22,-110),(-30,-96),(-38,-120),(-30,-188),(-9,-198)]),d)
person(462,770,1.06,50,True); person(566,770,.98,26,False); im=s.b.resize((1024,1024),1); o=Image.open(g('c_sanct')).convert('RGB'); M=Image.new('L',(1024,1024)); ImageDraw.Draw(M).polygon([(512,150),(590,300),(625,480),(630,640),(600,740),(560,772),(512,690),(462,772),(424,740),(396,640),(400,480),(436,300)],fill=255); o.paste(im,(0,0),M.filter(ImageFilter.GaussianBlur(2))); o.save('out/sign-c_sanct.png')
N=['e_scale','e_circle','e_shadow','e_half','n_fist','n_dome','n_step','n_dragon','c_third','c_sanct','c_vow','c_return','w_water','w_current','w_trust','w_smile']; S=Image.new('RGB',(4*400,4*300),(20,22,32))
for i,n in enumerate(N): q=Image.open(f'out/sign-{n}.png').convert('RGB'); S.paste(q.resize((294,294),1),(i%4*400,i//4*300)); S.paste(q.resize((90,90),1),(i%4*400+300,i//4*300))
S.save('cuts/signs.jpg',quality=93)
