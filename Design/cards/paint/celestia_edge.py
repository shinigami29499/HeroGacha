"""The last clean edges of Celestia's card: right of the sleeve and robe, under the wrist and under the hand on the staff. celestia-final-before-edge.png -> celestia-final.png"""
import cv2, numpy as np
from PIL import Image, ImageDraw
from skill_tools import spline
A=Image.open('celestia-final-before-edge.png').convert('RGB'); W,H=A.size; K=4
t=np.arange(H)/H; stops=[0,.16,.36,.60,.80,1]; col=np.array([[176,186,216],[214,206,214],[247,226,178],[246,206,170],[236,180,172],[206,160,180]],float); sky=Image.fromarray(np.uint8(np.repeat(np.stack([np.interp(t,stops,col[:,i]) for i in range(3)],-1)[:,None],W,1)))
def area(p):
    m=Image.new('L',(W*K,H*K)); ImageDraw.Draw(m).polygon([(x*K,y*K) for x,y in p],fill=255); return m.resize((W,H),Image.BOX)
def fill(p,what): A.paste(what if isinstance(what,Image.Image) else Image.new('RGB',(W,H),what),(0,0),area(p))
def ink(p,w,c=(38,28,36)):
    m=Image.new('L',(W*K,H*K)); d=ImageDraw.Draw(m); q=spline(p,n=20); n=len(q)
    for i,(x,y) in enumerate(q): r=w*K/2*(.45+.55*np.sin(np.pi*i/(n-1))); d.ellipse((x*K-r,y*K-r,x*K+r,y*K+r),fill=255)
    A.paste(Image.new('RGB',(W,H),c),(0,0),m.resize((W,H),Image.BOX))
sleeve=[(1099.5,1312),(1110.5,1356),(1120,1413),(1128.5,1466),(1133.5,1523),(1134,1566),(1131,1596)]; robe=[(1133,1598),(1145,1620),(1158.6,1641),(1169.7,1673),(1175,1708),(1177.3,1747),(1189.4,1772),(1206.7,1802)]
under=[(1106,1301),(1135,1291),(1160,1280),(1183,1268)]
staff=lambda y:1182+(y-1262)*35/560
skin=A.getpixel((1100,1290)); print('skin',skin)
fill(spline(sleeve)+spline(robe)+[(staff(1800),1800),(staff(1268),1268)]+spline(under)[::-1],sky)
fill([(1106,1301),(1106,1289),(1183,1262)]+spline(under)[::-1],skin); ink(under,2.6)
fill([(1212,1263),(1219,1255),(1238.5,1246.5),(1256,1243.5),(1277,1235),(1277,1231),(1262,1229.5),(1255.5,1216),(1262,1208.5),(1296,1206.5),(1296,1300),(1214,1300)],sky); ink([(1212,1257),(1238.5,1246),(1256,1243),(1276,1234.5)],2)
right=lambda y:1208+(y-1262)*37/620
fill([(right(1264)+2.5,1264),(1222,1264),(1260,1885),(right(1885)+2.5,1885)],sky)
A.save('celestia-final.png'); o=Image.new('RGB',(1644,1500)); o.paste(A.crop((980,1130,1296,1530)).resize((820,1038),1),(0,0)); o.paste(A.crop((980,1500,1296,1900)).resize((820,1038),1),(824,0)); o.save('../cards-redraw-2026-12-29/last.png')
