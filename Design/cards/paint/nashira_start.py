"""Nashira's starting picture from her style draft: rose in front, dark violet behind, black coat, slim silver horns. Same canvas as lin_start.py."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
from lin_start import place
src=Image.open('out/sty-nashira-s60-24-draft.png').convert('RGB'); a=np.asarray(src).astype(float); H,W=a.shape[:2]
g=np.median(a[:60,:380].reshape(-1,3),0); bg=np.abs(np.asarray(src.filter(ImageFilter.MedianFilter(3))).astype(float)-g).max(2)<9
def area(*polys,soft=1.5):
    m=Image.new('L',(W,H)); d=ImageDraw.Draw(m); [d.polygon(p,fill=255) for p in polys]; return np.asarray(m.filter(ImageFilter.GaussianBlur(soft)),float)/255
def tint(m,by,ground=False):
    global a
    k=(m*(1 if ground else ~bg))[...,None]; a=a*(1-k+k*np.array(by))
horns=area([(385,0),(560,0),(560,20),(440,205),(425,212),(396,196),(385,90)],[(540,290),(570,180),(690,75),(740,75),(700,200),(585,275),(560,292)],soft=1)
fringe=area([(330,285),(342,235),(385,185),(470,150),(515,168),(556,232),(572,300),(566,405),(528,445),(500,420),(490,392),(462,362),(415,345),(396,305),(350,300)],[(268,440),(300,400),(322,300),(338,300),(330,420),(330,520),(362,600),(362,670),(300,690),(300,560),(262,520)])
hair=area([(300,170),(470,140),(600,240),(800,320),(832,330),(832,800),(780,715),(690,770),(640,720),(560,640),(520,520),(470,470),(395,470),(372,440),(460,430),(520,300),(400,170),(330,270),(300,300),(330,440),(275,500),(215,500),(160,540),(150,700),(110,960),(60,1010),(0,1000),(0,420),(60,240),(210,330)],[(690,1100),(832,1080),(832,1400),(700,1380)])*(1-fringe)
face=area([(322,295),(345,300),(400,305),(450,340),(484,370),(480,400),(440,425),(372,452),(318,400),(300,330),(305,280)]); hair=hair*(1-face)
coat=area([(272,580),(330,560),(500,560),(550,600),(552,820),(500,790),(330,870),(335,800),(280,740)],[(330,885),(430,830),(560,850),(655,950),(740,900),(700,1080),(560,1165),(620,1030),(560,960),(500,930),(520,1040),(460,1115),(330,1190),(420,1210),(300,1310),(300,1472),(60,1472),(200,1130)],[(310,405),(365,450),(360,560),(300,520)])*(1-fringe)
tint(fringe,(1.0,.64,.76)); tint(hair*(1-horns)*np.clip((a.mean(2)-95)/40,0,1),(.46,.36,.60)); tint(coat,(.36,.31,.42))
k=horns[...,None]*(1-0); k=np.where((np.arange(H)[:,None]<175)[...,None]|(np.arange(W)[None,:]>560)[...,None],k,0); a=a*(1-k)+g*k; bg=bg|(k[...,0]>.4)                              # the old horns
a=a*(1-bg[...,None])+a*bg[...,None]*np.array([.80,.76,.86]); im=Image.fromarray(a.clip(0,255).astype('uint8'))
B=im.resize((W*3,H*3),1); d=ImageDraw.Draw(B)
def horn(base,tip,bulge,wide):
    b,t=np.array(base,float),np.array(tip,float); k=np.linspace(0,1,60)[:,None]; mid=(b+t)/2+np.array(bulge); q=(1-k)**2*b+2*k*(1-k)*mid+k*k*t; v=np.gradient(q,axis=0); n=np.stack([-v[:,1],v[:,0]],1)/np.hypot(*v.T)[:,None]; w=wide*(1-k)**.75
    p=[tuple(v*3) for v in np.concatenate([q+n*w,(q-n*w)[::-1]])]; d.polygon(p,fill=(214,216,228)); s=[tuple(v*3) for v in np.concatenate([q+n*w,(q+n*w*.1)[::-1]])]; d.polygon(s,fill=(150,150,178)); d.line(p+[p[0]],fill=(52,40,66),width=6)
horn((398,190),(442,42),(-62,-18),15); horn((556,262),(648,140),(38,48),15)
im=B.resize((W,H),1); a=np.asarray(im).astype(float)
im=place(a,(413,350),299,np.median(a[4:40,:300].reshape(-1,3),0)); im.save('start/nashira-dark.png')
