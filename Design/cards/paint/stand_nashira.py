"""Nashira standing, starting picture: her figure from the new card (start/nashira-c.png) on quiet green, smaller, with the end of her skirt and silver boots drawn on. 832 x 1472."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
from skill_tools import spline, cut
A=Image.open('start/nashira-c.png').convert('RGB').resize((832,1472),1); G=(78,168,120); a=np.asarray(A); g=np.median(a[20:80].reshape(-1,3),0); print(g)
m=np.asarray(cut(A,g,24)).copy(); m[1330:,:150]=0; m[1330:,610:]=0; m[:200,:90]=0; m[60:190,100:270]=0          # splashes and the star stay with the card
S=.80; q=A.convert('RGBA'); q.putalpha(Image.fromarray(m)); q=q.resize((round(832*S),round(1472*S)),1); ox,oy=84,-40; K=3
B=Image.new('RGB',(832*K,1472*K),G); d=ImageDraw.Draw(B); z=lambda p:[((x*S+ox)*K,(y*S+oy)*K) for x,y in p]
def shape(p,col,ink=(20,20,34),w=7): o=z(spline(p,True)); d.polygon(o,fill=col); d.line(o+[o[0]],fill=ink,width=w,joint='curve')
silver,silver2=(176,180,198),(136,140,164)
shape([(300,1560),(372,1560),(374,1680),(360,1770),(330,1800),(296,1780),(300,1680)],silver); shape([(330,1570),(372,1570),(374,1680),(358,1770),(338,1780)],silver2,w=3); shape([(500,1560),(574,1560),(580,1680),(590,1760),(566,1796),(520,1784),(506,1680)],silver); shape([(540,1570),(574,1570),(580,1680),(588,1760),(562,1770)],silver2,w=3)
shape([(180,1440),(420,1430),(640,1440),(668,1540),(640,1620),(560,1600),(480,1640),(400,1604),(310,1640),(230,1600),(150,1610),(150,1530)],(34,36,62)); [d.line(z(spline(p)),fill=(18,18,32),width=6) for p in (((300,1450),(290,1530),(312,1630)),((420,1450),(410,1520),(402,1600)),((540,1450),(560,1520),(558,1596)))]
B=B.resize((832,1472),1); B.paste(q,(ox,oy),q); B.save('start/stand-nashira.png'); B.resize((736,1302),1).save('../cards-redraw-2026-12-29/last.png')
