"""Sets the middle house of the chosen village on fire. out/pl-village-76-24.png -> start/village-fire.png (2056 x 952), then jobs/village2.json."""
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from skill_tools import spline
A=Image.open('out/pl-village-76-24.png').convert('RGB'); W,H=A.size; K=2; r=np.random.RandomState(7)
def light(im,x,y,rx,ry,c,k):
    yy,xx=np.mgrid[0:H,0:W]; f=(np.clip(1-np.hypot((xx-x)/rx,(yy-y)/ry),0,1)**1.7*k)[...,None]; n=np.asarray(im,np.float32); return Image.fromarray(np.uint8(np.clip(n*(1-f)+np.array(c,np.float32)*f,0,255)))
A=light(A,1180,330,620,400,(214,104,60),.55); B=A.resize((W*K,H*K),1); d=ImageDraw.Draw(B); z=lambda p:[(x*K,y*K) for x,y in p]
RED,OR,YE,PALE,COAL=(196,78,46),(238,138,62),(252,196,104),(255,232,170),(44,26,30)
def tongue(x,y,w,h,c,lean=0):
    k=r.uniform(-.12,.12,6); p=[(x-w*.5,y),(x-w*(.46+k[0]),y-h*.22),(x-w*(.2+k[1]),y-h*.46),(x-w*(.16+k[2])+lean*.6,y-h*.7),(x+lean,y-h),(x+w*(.1+k[3])+lean*.7,y-h*.66),(x+w*(.3+k[4]),y-h*.44),(x+w*(.48+k[5]),y-h*.2),(x+w*.5,y)]; d.polygon(z(spline(p)),fill=c)
# flames behind and above the roof
for x,y,w,h,l in ((1090,440,76,200,-14),(1105,400,110,260,-10),(1165,350,130,300,8),(1225,380,120,270,22),(1262,430,76,205,18)): tongue(x,y,w,h,RED,l)
for x,y,w,h,l in ((1096,430,56,140,-8),(1120,390,86,205,-6),(1175,350,96,232,8),(1232,385,86,200,16),(1258,420,50,140,12)): tongue(x,y,w,h,OR,l)
# the house: fire inside, charred frame
d.polygon(z([(1078,612),(1078,420),(1178,290),(1288,418),(1288,612)]),fill=OR)
for x,y,w,h in ((1110,612,70,230),(1160,600,80,290),(1215,612,86,300),(1262,612,60,220)): tongue(x,y,w,h,YE)
for x,y,w,h in ((1130,612,44,130),(1186,612,56,190),(1240,612,44,140)): tongue(x,y,w,h,PALE)
def beam(a,b,w): d.line(z([a,b]),fill=COAL,width=round(w*K))
for a,b,w in (((1036,428),(1178,262),17),((1178,262),(1310,420),17),((1078,612),(1078,392),13),((1288,612),(1288,398),13),((1072,500),(1294,498),12),((1100,392),(1262,390),9),((1146,612),(1146,322),9),((1214,612),(1214,316),9),((1178,300),(1178,392),8),((1078,556),(1146,500),7),((1288,556),(1214,500),7)): beam(a,b,w)
d.ellipse((1178*K-9*K,262*K-9*K,1178*K+9*K,262*K+9*K),fill=COAL)
# tongues in front of the roof beams and out of the wall
for x,y,w,h,c,l in ((1080,622,40,70,OR,-6),(1286,622,42,76,OR,6)): tongue(x,y,w,h,c,l)
B=B.resize((W,H),1); B=light(B,1180,470,330,260,(255,170,90),.2); B=light(B,1130,650,420,70,(230,130,70),.35)
B=B.crop((0,0,W,944)).resize((2056,952),1); B.save('start/village-fire.png'); B.save('../cards-redraw-2026-12-29/last.png')
import json
j=json.load(open('jobs/village.json'))[0]; j.update(name='pl-village2',start='village-fire',much=[.36,.45],seeds=[24]); j.pop('fine'); j['prompt']=j['prompt'].replace('one burning house at end of street, house on fire, fire through roof, flames','one burning house in the middle, house on fire, wooden house engulfed in flames, charred timber frame, tall flames through roof, fire in windows'); json.dump([j],open('jobs/village2.json','w'),indent=1)
