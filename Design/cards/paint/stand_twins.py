"""Evamor standing, starting picture: both sisters cut out of their card (evamor-new.png, cut/evamor-mask.png) without the flames that run out of the picture; Eva's calves and shoes, the ends of Mor's hair and of her flame drawn on. 832 x 1472 on quiet green. Points are those of the card at 850 wide."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
from skill_tools import spline
A=Image.open('evamor-new.png').convert('RGB').resize((850,1448),1); M=Image.open('cut/evamor-mask.png').resize((850,1448),1); G=(78,168,120); d=ImageDraw.Draw(M)
gone=[[(0,0),(850,0),(850,210),(640,330),(610,230),(560,205),(470,215),(418,290),(372,292),(330,276),(290,272),(258,284),(226,322),(205,300),(150,240),(0,340)],[(0,250),(110,250),(110,365),(60,352),(0,345)],[(0,450),(34,462),(46,520),(0,560)],[(0,0),(14,0),(14,1448),(0,1448)],
 [(0,1292),(850,1292),(850,1448),(0,1448)],[(748,905),(850,880),(850,1300),(790,1290),(786,1262)],[(604,1200),(700,1206),(752,1186),(780,1268),(850,1330),(600,1330)],[(700,1010),(732,1140),(690,1146),(676,1090)],[(0,840),(110,850),(140,905),(110,1000),(60,1010),(0,960)],[(200,1262),(330,1290),(330,1330),(180,1330)],[(340,1289),(400,1282),(455,1264),(522,1238),(594,1203),(610,1330),(340,1330)]]
for p in gone: d.polygon(p,fill=0)
import cv2
m=np.asarray(M).copy(); lab=cv2.cvtColor(np.asarray(A),cv2.COLOR_RGB2LAB).astype(int); r=np.median(lab[:20].reshape(-1,3),0); b=np.abs(lab-r); n=(b[...,1:].max(2)<7)&(b[...,0]<30); n[600:]=False; n[:,:560]=False; m[n]=0; c,l,s,_=cv2.connectedComponentsWithStats((m>100).astype('uint8')); big=1+np.argmax(s[1:,4]); m[l!=big]=0; M=Image.fromarray(m)
S=.90; ox,oy=52,-152; K=3; B=Image.new('RGB',(832*K,1472*K),G); D=ImageDraw.Draw(B); z=lambda p:[((x*S+ox)*K,(y*S+oy)*K) for x,y in p]
def shape(p,col,ink=(52,40,46),w=6,smooth=True): o=z(spline(p,True) if smooth else p); D.polygon(o,fill=col); ink and D.line(o+[o[0]],fill=ink,width=w,joint='curve')
SK,SH,BL,BD=(240,221,208),(198,172,168),(50,47,58),(28,26,36)
for leg,sh,shoe in (([(336,1180),(440,1170),(412,1330),(398,1420),(380,1510),(344,1600),(326,1664),(292,1664),(294,1600),(296,1510),(300,1420),(312,1330)],[(404,1330),(392,1420),(374,1510),(338,1600),(322,1664),(312,1664),(326,1590),(352,1500),(372,1400),(384,1330)],[(288,1646),(330,1646),(334,1690),(322,1730),(286,1752),(236,1756),(234,1738),(266,1704)]),
                 ([(534,1140),(622,1140),(612,1330),(622,1420),(616,1510),(604,1600),(600,1664),(566,1664),(562,1600),(548,1510),(538,1420),(536,1330)],[(604,1330),(614,1420),(608,1510),(598,1600),(596,1664),(586,1664),(588,1590),(590,1500),(588,1410),(586,1330)],[(560,1646),(604,1646),(610,1690),(632,1728),(630,1754),(586,1758),(562,1736),(556,1694)])):
    shape(leg,SK); shape(sh,SH,None); shape(shoe,BL,BD); 
W,WS,INK=(240,245,252),(190,204,230),(74,82,124)
shape([(60,350),(30,346),(-10,372),(-44,420),(-30,424),(6,420),(40,470)],(232,234,240),INK); shape([(60,552),(20,566),(-20,556),(-50,528),(-36,572),(10,616),(70,640)],(232,234,240),INK)          # ends of the hair
shape([(700,1150),(752,1168),(800,1160),(836,1128),(812,1186),(760,1204),(700,1200)],W,INK)          # end of the flame
B=B.resize((832,1472),1); q=A.convert('RGBA'); q.putalpha(M.filter(ImageFilter.GaussianBlur(.6))); q=q.resize((round(850*S),round(1448*S)),1); B.paste(q,(ox,oy),q); B.save('start/stand-evamor.png'); B.save('../cards-redraw-2026-12-29/last.png')
