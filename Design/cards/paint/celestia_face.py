"""Celestia's face before it is painted again: light on the skin, no spot on the nose, open round eyes, a soft smile. Works on start/celestia-fine.png, writes start/celestia-face.png."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
whole=Image.open('start/celestia-fine.png').convert('RGB'); X,Y,S=405,345,435; N=1300; p=whole.crop((X,Y,X+S,Y+S)).resize((N,N),1); a=np.asarray(p).astype(float)
m=Image.new('L',(N,N)); d=ImageDraw.Draw(m); d.polygon([(362,860),(600,800),(690,775),(735,740),(730,640),(900,620),(960,700),(960,900),(860,1100),(750,1178),(600,1130),(480,1060),(375,915)],fill=255); d.polygon([(600,1140),(745,1190),(850,1110),(840,1200),(750,1290),(660,1230)],fill=255); m=np.asarray(m.filter(ImageFilter.GaussianBlur(3)),float)/255
L=a.mean(2); skin=m*(((a[...,0]-a[...,2])>-8)&(L>120)); skin=np.asarray(Image.fromarray((skin*255).astype('uint8')).filter(ImageFilter.MaxFilter(5)),float)[...,None]/255*(L>95)[...,None]
a=a*(1-skin)+np.array([252,234,222.])*skin; a[1150:1290][m[1150:1290]>.5]*=.93
g=Image.new('L',(N,N)); ImageDraw.Draw(g).polygon([(255,185),(285,95),(985,95),(1010,200),(940,170),(860,100),(700,40),(560,45),(440,85),(330,150)],fill=255); g=(np.asarray(g)>0)&(np.abs(a-np.array([205,200,192])).max(2)<26); a[g]=[233,218,174]
p=Image.fromarray(a.clip(0,255).astype('uint8')); d=ImageDraw.Draw(p)
def eye(cx,cy,tilt,left):
    global p
    k=Image.new('RGBA',(260,240),(0,0,0,0)); e=ImageDraw.Draw(k); o=lambda x,y,w,h,f:e.ellipse((x-w/2,y-h/2,x+w/2,y+h/2),fill=f)
    o(130,120,176,150,(252,234,222,255)); o(130,126,140,112,(255,252,252,255)); o(130,122,92,112,(92,58,140,255)); o(130,126,82,98,(150,98,206,255)); o(130,150,62,50,(206,160,240,255)); o(130,116,34,50,(66,38,110,255)); o(112,96,28,32,(255,255,255,255)); o(152,146,14,14,(255,246,255,255))
    e.arc((56,58,204,210),192,348,fill=(74,46,52,255),width=13); e.line([(60,108),(38,96)] if left else [(200,108),(222,96)],fill=(74,46,52,255),width=9); e.arc((66,34,194,190),215,325,fill=(170,120,112,255),width=4); e.arc((80,90,180,190),50,130,fill=(150,100,100,255),width=4)
    k=k.rotate(tilt,resample=3); p.paste(k,(round(cx-130),round(cy-120)),k)
eye(492,868,13,True); eye(846,786,13,False)
d=ImageDraw.Draw(p); d.arc((655,975,790,1062),28,128,fill=(150,72,72),width=7); d.line([(684,945),(694,952)],fill=(196,140,128),width=5)
for x,y in ((455,965),(880,868)): 
    b=Image.new('L',(N,N)); ImageDraw.Draw(b).ellipse((x-50,y-22,x+50,y+22),fill=110); p.paste((248,190,184),(0,0),b.filter(ImageFilter.GaussianBlur(12)))
# the fringe over the eyes again
q=whole.crop((X,Y,X+S,Y+S)).resize((N,N),1); f=Image.new('L',(N,N)); ImageDraw.Draw(f).polygon([(380,500),(750,480),(755,650),(740,740),(700,780),(600,800),(560,800),(420,800),(350,840),(350,560)],fill=255); p.paste(q,(0,0),f.filter(ImageFilter.GaussianBlur(2)))
whole.paste(p.resize((S,S),1),(X,Y)); whole.save('start/celestia-face.png'); p.save('../cards-redraw-2026-12-29/last.png')
