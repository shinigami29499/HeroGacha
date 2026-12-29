"""Small repairs on Lin before the fine pass: closed top, red strands, even ground, a little more light."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
src=Image.open('out/sty-lins-s60m50-24-draft.png').convert('RGB'); W,H=src.size
d=ImageDraw.Draw(src); d.polygon([(345,545),(362,535),(400,535),(440,560),(480,585),(508,608),(500,614),(440,618),(390,606),(350,628),(338,628)],fill=(46,38,40)); d.line([(400,500),(432,560),(470,600),(494,680)],fill=(150,96,58),width=3); d.line([(338,628),(350,560),(345,530)],fill=(150,96,58),width=4)
a=np.asarray(src).astype(float); g=np.array([214,190,184.])
y,x=np.mgrid[:H,:W]; blur=np.asarray(src.filter(ImageFilter.MedianFilter(5))).astype(float); bg=(np.abs(blur-np.array([211,190,185])).max(2)<13)&((blur.max(2)-blur.min(2))<40)
m=Image.new('L',(W,H)); ImageDraw.Draw(m).polygon([(355,240),(440,225),(520,270),(560,470),(680,600),(790,850),(760,1040),(700,1040),(760,1472),(140,1472),(230,1150),(180,1135),(132,1112),(132,1050),(178,1020),(196,880),(212,760),(222,560),(238,505),(300,480),(300,400)],fill=255); inside=np.asarray(m.filter(ImageFilter.GaussianBlur(2)),float)/255
strand=(1-inside)*~bg*np.clip((a.max(2)-a.min(2)<60)*1.0,0,1); L=a.mean(2,keepdims=True)/200; red=np.concatenate([205*L**.75,78*L**1.2,66*L**1.2],2); k=(strand*(y<1130))[...,None]*.8; a=a*(1-k)+red*k
k=np.asarray(Image.fromarray(((bg&(inside<.5))*255).astype('uint8')).filter(ImageFilter.GaussianBlur(1.2)),float)[...,None]/255; a=a*(1-k)+g*k
q=Image.new('L',(W,H)); ImageDraw.Draw(q).polygon([(232,1125),(300,1150),(215,1215),(165,1290),(190,1330),(260,1472),(0,1472),(0,1270),(110,1300)],fill=255); ImageDraw.Draw(q).polygon([(832,1360),(720,1370),(640,1440),(640,1472),(832,1472)],fill=255)
k=(np.asarray(q.filter(ImageFilter.GaussianBlur(1.5)),float)/255*(a[...,1]>a[...,0]*.62)*~bg)[...,None]; a=a*(1-k)+a*k*np.array([.74,.24,.21])
l=a.mean(2,keepdims=True)/255; a=a*(1+.13*np.clip((l-.35)/.4,0,1)); Image.fromarray(a.clip(0,255).astype('uint8')).resize((1248,2208),1).save('start/lin-fine.png')
