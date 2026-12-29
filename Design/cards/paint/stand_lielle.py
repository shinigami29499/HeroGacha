"""Lielle's standing drawing, starting picture: the upper body of lielle-stand-b (right dress and rapier), legs, boots and the rest of the blade put in roughly, on a quiet green ground. 832 x 1472."""
from PIL import Image, ImageDraw
import numpy as np
K=928/806*1.0; F=.9; G=(78,168,120)          # S: pixels of the drawing at 1000 high
p=Image.open('cut/lielle-b.png'); p=p.resize((806,1000),1)
S=Image.new('RGBA',(1000,1640),G+(255,)); X,Y=60,10          # S starts at X, Y in here
q=lambda *v:[(x+X,y+Y) for x,y in v]
B=S.resize((3000,4920)); d=ImageDraw.Draw(B); z=lambda *v:[(3*(x+X),3*(y+Y)) for x,y in v]; ink=(58,66,92)
def shape(pts,col,w=2):
    # smooth outline through the points
    n=len(pts); a=np.array(pts,float); o=[]
    for i in range(n):
        p0,p1,p2,p3=a[(i-1)%n],a[i],a[(i+1)%n],a[(i+2)%n]
        for t in np.linspace(0,1,10,endpoint=False): o.append(tuple(.5*((2*p1)+(-p0+p2)*t+(2*p0-5*p1+4*p2-p3)*t*t+(-p0+3*p1-3*p2+p3)*t**3)))
    o=z(*o); d.polygon(o,fill=col); d.line(o+[o[0]],fill=ink,width=w*3,joint='curve')
light,shade,blue=(236,243,251),(158,178,208),(52,92,160)
shape([(352,960),(438,960),(430,1080),(418,1160),(420,1250),(404,1370),(400,1440),(360,1440),(356,1370),(346,1260),(356,1160),(354,1080)],shade)
shape([(436,960),(516,960),(500,1080),(490,1160),(498,1250),(484,1370),(480,1440),(442,1440),(438,1370),(430,1250),(438,1160),(438,1080)],light)
d.polygon(z((484,970),(514,970),(499,1080),(488,1160),(496,1250),(482,1430),(470,1430),(476,1250),(470,1160),(478,1080)),fill=(196,209,229))
shape([(354,1408),(404,1408),(402,1470),(404,1520),(394,1556),(374,1572),(358,1556),(352,1520),(358,1470)],(176,194,220)); shape([(436,1408),(486,1408),(484,1470),(494,1520),(494,1552),(476,1574),(458,1562),(446,1524),(440,1470)],light)
for x in (380,464): d.polygon(z((x-7,1486),(x,1472),(x+7,1486),(x,1500)),fill=blue)
d.polygon(z((398,1545),(406,1522),(406,1560),(396,1562)),fill=blue); d.polygon(z((442,1530),(450,1540),(452,1564),(442,1560)),fill=blue)
u=np.array([230,140.])/np.hypot(230,140); n=np.array([-u[1],u[0]]); a=np.array([385,972.]); e=np.array([800,1225.]); w=6
S=B.resize((1000,1640),1); S.alpha_composite(p,(X,Y)); B=S.resize((3000,4920),1); d=ImageDraw.Draw(B)
d.polygon(z(*(a+n*w,a-n*w,e)),fill=(206,214,228)); d.polygon(z(*(a+n*w,a,e)),fill=(140,152,180)); d.line(z(*(a+n*w,e,a-n*w)),fill=ink,width=5)
d.ellipse([3*(672-30+X),3*(866-30+Y),3*(672+30+X),3*(866+30+Y)],fill=G+(255,))
S=B.resize((1000,1640),1).convert('RGB'); r=S.resize((900,1476),1); c=Image.new('RGB',(832,1472),G); x=round(416-(410+X)*F); c.paste(r,(x,-20)); c.paste(G,(0,1440,832,1472)); c.save('start/stand-lielle.png'); c.save('../cards-redraw-2026-12-29/last.png'); print(x)
