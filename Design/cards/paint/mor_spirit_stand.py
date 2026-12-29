"""Mor as the spirit, whole figure (starting picture for her standing drawing and the front view of the body sheet): face, arms and dress as before; from the hem down white flame instead of legs, and flame at the ends of her hair. 832 x 1472 on quiet green."""
from skill_tools import spline
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
A=Image.open('start/stand-mor.png').convert('RGB'); G=(78,168,120); K=3; B=Image.new('RGB',(832*K,1472*K),G); d=ImageDraw.Draw(B); z=lambda p:[(x*K,y*K) for x,y in p]
wh,pale,deep,ink=(246,248,253),(218,224,241),(190,198,226),(112,118,152)
def flame(pts,w,col):
    q=np.array(spline(pts)); v=np.gradient(q,axis=0); m=np.stack([-v[:,1],v[:,0]],1)/(np.hypot(*v.T)[:,None]+1e-6); t=np.linspace(0,1,len(q)); h=np.interp(t,[0,.35,.75,1],[w,w*.85,w*.35,0])[:,None]; p=z(list(map(tuple,q+m*h))+list(map(tuple,(q-m*h)[::-1]))); d.polygon(p,fill=col); d.line(p+[p[0]],fill=ink,width=6,joint='curve')
def tail():
    flame([(416,800),(470,980),(400,1130),(300,1230),(330,1360),(470,1410)],120,deep); flame([(330,800),(330,960),(400,1090),(500,1170),(520,1290),(440,1380)],70,pale); flame([(500,800),(520,960),(440,1100),(350,1200),(350,1310),(430,1370)],74,pale)
    flame([(416,810),(400,960),(440,1090),(430,1210),(380,1290),(420,1350)],72,wh); flame([(290,850),(230,960),(260,1060),(210,1140)],34,wh); flame([(545,850),(600,960),(570,1070),(620,1160)],34,wh)
hair=[([(300,420),(220,560),(150,600),(90,720),(120,820)],34,pale),([(320,480),(250,640),(190,700),(190,830),(130,900)],30,wh),([(540,420),(620,560),(690,600),(750,720),(720,820)],34,pale),([(520,480),(590,640),(650,700),(650,830),(710,900)],30,wh)]
[flame(*h) for h in hair]; tail(); back=B.resize((832,1472),1)
a=np.asarray(A).astype(int); fg=np.abs(a-np.array(G)).max(2)>18; fg[872:]=False; k=Image.fromarray((fg*255).astype('uint8')).filter(ImageFilter.GaussianBlur(.8)); o=Image.composite(A,back,k)
B=o.resize(B.size,1); d=ImageDraw.Draw(B)          # flame licks up over the hem
for p,w in (([(250,905),(270,850),(250,800)],20),([(330,920),(350,860),(335,790)],24),([(420,925),(415,860),(430,780)],26),([(505,920),(490,860),(505,795)],24),([(585,905),(565,850),(585,805)],20)): flame(p,w,wh)
o=B.resize((832,1472),1); o.save('start/stand-mor-spirit.png'); o.resize((736,1302),1).save('../cards-redraw-2026-12-29/last.png')
