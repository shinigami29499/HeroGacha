"""Celestia standing, starting picture: her figure with halo and lilies from the new card on quiet green, smaller, with the ends of sleeves, hair, skirt and staff drawn on. 832 x 1472."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np, cv2
from skill_tools import spline
F=Image.open('celestia-final.png').convert('RGB').crop((24,0,1272,2208)).resize((832,1472),1); O=Image.open('celestia.png').convert('RGB').crop((24,0,1272,2208)).resize((832,1472),1); G=(78,168,120)
a=np.asarray(O).astype(np.float32); L=cv2.cvtColor(a/255,cv2.COLOR_RGB2LAB); g=cv2.cvtColor((np.median(a[4:40].reshape(-1,3),0)/255).astype(np.float32)[None,None],cv2.COLOR_RGB2LAB)[0,0]
d0=np.hypot(L[...,1]-g[1],(L[...,2]-g[2])*.8)+.55*np.abs(L[...,0]-g[0]); near=(d0<7).astype('uint8'); near=cv2.morphologyEx(near,cv2.MORPH_OPEN,np.ones((3,3),'uint8')); c,l,s,_=cv2.connectedComponentsWithStats(near,connectivity=4); m=np.where(np.isin(l,[i for i in range(1,c) if s[i,4]>160]),0,255).astype('uint8')
# the loose shapes beside sleeve and robe that the finished card no longer has
f=np.asarray(F).astype(int); warm=(f[...,0]-f[...,2]>22)&(f[...,0]>205)&(f[...,1]>140); y,x=np.mgrid[0:1472,0:832]; m[(warm)&(y>860)&((x>690)|(x<250))]=0; m[(y>1290)]=np.where((x[y>1290]>90)&(x[y>1290]<780),m[y>1290],0)
m=cv2.morphologyEx(m,cv2.MORPH_OPEN,np.ones((3,3),'uint8')); c,l,s,_=cv2.connectedComponentsWithStats(m); m=np.where(np.isin(l,[i for i in range(1,c) if s[i,4]>120]),255,0).astype('uint8')
u=lambda p:[((x/.8846-116)/.72,(y/.8846+20)/.72) for x,y in p]; P=Image.fromarray(m); e=ImageDraw.Draw(P); e.polygon(u([(300,240),(312,180),(335,150),(375,140),(420,165),(434,240),(478,345),(500,440),(545,520),(560,640),(565,760),(520,900),(300,900),(170,900),(240,790),(180,770),(240,560),(290,450),(262,420),(280,340),(304,330)]),fill=255)
(rx,ry),=u([(585,107)]); e.ellipse((rx-52,ry-58,rx+52,ry+58),fill=255); e.ellipse((rx-38,ry-43,rx+38,ry+43),fill=0); e.polygon([(rx-15,ry),(rx-2,ry-38),(rx+14,ry),(rx,ry+38)],fill=255); m=np.asarray(P).copy()
S=.72; q=F.convert('RGBA'); q.putalpha(Image.fromarray(m).filter(ImageFilter.GaussianBlur(.7))); q=q.resize((round(832*S),round(1472*S)),1); ox,oy=116,-20; K=3
B=Image.new('RGB',(832*K,1472*K),G); d=ImageDraw.Draw(B); z=lambda p:[((x*S+ox)*K,(y*S+oy)*K) for x,y in p]; INK=(44,48,72)
def shape(p,col,ink=INK,w=6): o=z(spline(p,True)); d.polygon(o,fill=col); ink and d.line(o+[o[0]],fill=ink,width=w,joint='curve')
light,shade,deep=(228,234,246),(164,176,204),(116,134,166)
shape([(330,1850),(400,1850),(404,1930),(380,1985),(330,1985),(322,1930)],(240,242,248)); shape([(480,1850),(552,1850),(566,1930),(556,1985),(500,1985),(478,1930)],(240,242,248))          # shoes
shape([(170,1440),(420,1420),(700,1440),(740,1640),(764,1830),(690,1880),(600,1850),(520,1896),(420,1862),(330,1900),(240,1862),(140,1880),(80,1840),(120,1640)],shade)
shape([(330,1440),(470,1440),(520,1650),(540,1880),(440,1864),(350,1890),(330,1660)],light); shape([(600,1440),(690,1440),(730,1640),(752,1826),(690,1872),(640,1650)],deep,None); [d.line(z(spline(p)),fill=INK,width=5) for p in (((250,1440),(200,1660),(160,1870)),((420,1440),(430,1660),(424,1860)),((560,1440),(590,1650),(600,1848)))]
d.line(z(spline([(80,1840),(140,1880),(240,1862),(330,1900),(420,1862),(520,1896),(600,1850),(690,1880),(764,1830)])),fill=(206,172,100),width=16)
shape([(20,960),(-70,1040),(-120,1160),(-90,1230),(20,1240)],light); shape([(782,1100),(806,1100),(866,1900),(846,1905)],(36,62,110))          # sleeve end, staff end
for p,c0 in (([(110,500),(0,505),(-90,470),(-130,430),(-90,520),(0,560),(110,560)],(238,214,130)),([(130,600),(10,640),(-80,700),(-140,690),(-70,740),(20,720),(130,660)],(232,204,116)),([(700,530),(826,520),(900,520),(960,470),(910,560),(826,580),(700,590)],(238,214,130)),([(690,620),(826,650),(890,690),(960,690),(890,740),(810,720),(690,680)],(232,204,116))): shape(p,c0,(96,74,40),5)
B=B.resize((832,1472),1); B.paste(q,(ox,oy),q); B.save('start/stand-celestia.png'); B.resize((736,1302),1).save('../cards-redraw-2026-12-29/last.png')
