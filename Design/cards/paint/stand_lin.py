"""Lin standing, starting picture: her figure cut out of the new card (start/lin-fire-fine.png), smaller, with calves and boots drawn on, on quiet green. The fire stays with the card."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np, cv2
from skill_tools import spline
A=Image.open('start/lin-fire-fine.png').convert('RGB').resize((736,1300),1); a=np.asarray(A); G=(78,168,120)
poly=[(300,205),(400,205),(465,250),(480,330),(530,385),(600,425),(736,480),(736,540),(690,515),(600,515),(545,470),(580,560),(640,640),(700,730),(730,790),(700,825),(640,815),(590,715),(520,600),(505,680),(530,770),(640,880),(736,925),(736,1090),(650,1040),(610,1030),(640,1120),(695,1200),(690,1240),(620,1300),(545,1300),(570,1180),(500,1060),(440,960),(415,930),(400,1000),(425,1090),(420,1170),(330,1150),(250,1110),(200,1150),(130,1150),(150,1080),(60,1110),(50,1060),(120,960),(95,960),(150,900),(230,800),(320,720),(320,680),(290,640),(190,735),(150,760),(105,740),(100,690),(180,670),(290,620),(280,560),(285,480),(250,480),(270,380),(235,310)]
P=Image.new('L',A.size); ImageDraw.Draw(P).polygon(poly,fill=255); P=np.asarray(P)>0
f=a.astype(int); ground=np.abs(f-np.array([190,102,88])).max(2)<26; fire=(f[...,0]>225)&(f[...,1]>130)&(f[...,2]<150)
m=np.where(P,cv2.GC_PR_FGD,cv2.GC_BGD).astype('uint8'); m[P&ground]=cv2.GC_PR_BGD; m[P&fire]=cv2.GC_PR_BGD
core=cv2.erode(P.astype('uint8'),np.ones((41,41),'uint8'))>0; m[core&~ground&~fire]=cv2.GC_FGD
cv2.grabCut(a[...,::-1].copy(),m,None,np.zeros((1,65)),np.zeros((1,65)),4,cv2.GC_INIT_WITH_MASK); k=((m==1)|(m==3)).astype('uint8'); k=cv2.morphologyEx(k,cv2.MORPH_CLOSE,np.ones((5,5),'uint8')); c,l,s,_=cv2.connectedComponentsWithStats(k); k=(l==1+np.argmax(s[1:,4])).astype('uint8')*255
hand=[[(107,692),(125,680),(160,676),(184,682),(230,652),(268,640),(296,655),(298,695),(240,722),(200,738),(168,757),(130,752),(108,738)],[(582,672),(645,654),(676,705),(692,745),(722,782),(718,812),(682,826),(652,816),(640,780),(640,762),(600,715)]]
D=Image.open('out/sty-linf-s50m45-24-draft.png').convert('RGB').resize((736,1300),1); H=Image.new('L',A.size); [ImageDraw.Draw(H).polygon(p,fill=255) for p in hand]; A.paste(D,(0,0),H); k=np.maximum(k,np.asarray(H))
q=A.convert('RGBA'); q.putalpha(Image.fromarray(k).filter(ImageFilter.GaussianBlur(.7)))
S=.9; B=Image.new('RGB',(832*3,1472*3),G); d=ImageDraw.Draw(B); ox,oy=48,-125; z=lambda p:[((x*S+ox)*3,(y*S+oy)*3) for x,y in p]
def shape(p,col): o=z(spline(p,True)); d.polygon(o,fill=col); d.line(o+[o[0]],fill=(36,22,20),width=7,joint='curve')
B=B.resize((832,1472),1); q=q.resize((round(736*S),round(1300*S)),1); B.paste(q,(ox,oy),q); B=B.resize((2496,4416),1); d=ImageDraw.Draw(B)
shape([(144,1120),(236,1120),(232,1200),(214,1300),(206,1390),(130,1390),(128,1290),(126,1200)],(62,42,34)); shape([(130,1370),(208,1370),(212,1450),(206,1500),(120,1540),(66,1536),(76,1500),(122,1460)],(84,54,38))
shape([(570,1190),(692,1190),(700,1260),(684,1360),(676,1440),(596,1440),(584,1340),(566,1260)],(62,42,34)); shape([(598,1420),(678,1420),(684,1490),(736,1540),(728,1572),(640,1572),(600,1550),(592,1480)],(84,54,38))
shape([(726,490),(770,520),(800,560),(815,620),(790,600),(796,650),(768,610),(740,560),(722,530)],(178,38,34)); shape([(716,482),(742,480),(750,530),(724,536)],(96,60,40))          # the end of the braid
shape([(728,925),(770,950),(800,985),(780,1010),(776,1075),(728,1090)],(128,52,40)); d.line(z([(728,1090),(776,1075),(780,1010),(800,985)]),fill=(214,160,90),width=14)
o=B.resize((832,1472),1); o.save('start/stand-lin.png'); o.resize((736,1302),1).save('../cards-redraw-2026-12-29/last.png')
