"""Celestia after her dawn: the mirrored strips at both edges become stretched ones, and the loose shapes in the ground beside her sleeves and under her robe go, so that the ground is quiet sky. out/celestia-rim-45-24.png -> celestia-final.png"""
from PIL import Image, ImageDraw
import numpy as np, cv2
a=np.asarray(Image.open('out/celestia-rim-45-24.png').convert('RGB')).copy(); H,W=a.shape[:2]
E,S=24,110; a[:,:S]=cv2.resize(a[:,E:S],(S,H),interpolation=cv2.INTER_CUBIC); a[:,W-S:]=cv2.resize(a[:,W-S:W-E],(S,H),interpolation=cv2.INTER_CUBIC)
t=np.arange(H)/H; stops=[0,.16,.36,.60,.80,1]; col=np.array([[176,186,216],[214,206,214],[247,226,178],[246,206,170],[236,180,172],[206,160,180]],float); sky=np.repeat(np.stack([np.interp(t,stops,col[:,i]) for i in range(3)],-1)[:,None],W,1)
z=Image.new('L',(W,H)); d=ImageDraw.Draw(z)
d.polygon([(1105,1290),(1296,1230),(1296,2208),(1150,2208),(1085,2120),(1080,1880),(1060,1850),(1180,1700),(1130,1560),(1140,1400)],fill=255); d.polygon([(0,1980),(150,1870),(345,1880),(330,1990),(215,2140),(0,2150)],fill=255); zone=np.asarray(z)>0
f=a.astype(int); r,g,b=f[...,0],f[...,1],f[...,2]
cloth=(b>r-4)&~((g>b+2)&(g>r+4)); dark=f.max(2)<120; keep=(cloth|dark|(f.min(2)>214)).astype(np.uint8)          # robe, staff and their lines
keep=cv2.morphologyEx(keep,cv2.MORPH_OPEN,cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(11,11))); c,l,s,_=cv2.connectedComponentsWithStats(keep); keep=np.isin(l,[i for i in range(1,c) if s[i,4]>9000]).astype(np.uint8); keep=cv2.dilate(keep,np.ones((7,7),np.uint8))
y=Image.new('L',(W,H)); d=ImageDraw.Draw(y); d.polygon([(1137,1572),(1160,1628),(1176,1700),(1179,1750),(1215,1812),(1206,1700),(1197,1560)],fill=255); d.polygon([(1230,1730),(1296,1730),(1296,1960),(1279,1960),(1246,1878)],fill=255); d.polygon([(1130,1590),(1142,1590),(1166,1640),(1172,1690),(1160,1630)],fill=255); d.polygon([(1108,1306),(1140,1290),(1172,1290),(1192,1560),(1140,1560),(1134,1430)],fill=255); y=np.asarray(y)>0
k=cv2.GaussianBlur(((zone&(keep==0))|y).astype(np.float32),(0,0),1.3)[...,None]; o=a*(1-k)+sky*k
w_=np.zeros((H,W),np.uint8); cv2.fillPoly(w_,[np.array([(1168,1300),(1190,1300),(1213,1760),(1194,1745)])],1); kk=cv2.GaussianBlur(w_.astype(np.float32),(0,0),1)[...,None]; o=o*(1-kk)+sky*kk
# the lower part of the staff, drawn anew with one clean edge; it ends behind the sleeve
z=Image.fromarray(o.clip(0,255).astype('uint8')); B=z.resize((W*3,H*3),1); d=ImageDraw.Draw(B); q=lambda *v:[(3*x,3*y) for x,y in v]
d.polygon(q((1182,1262),(1208,1262),(1245,1885),(1217,1822)),fill=(32,58,104)); d.polygon(q((1189,1262),(1196,1262),(1231,1860),(1223,1838)),fill=(52,86,140)); d.line(q((1182,1262),(1217,1822)),fill=(16,20,38),width=11); d.line(q((1208,1262),(1245,1882)),fill=(16,20,38),width=11)
z=B.resize((W,H),1); z.save('celestia-final.png'); z.crop((796,1150,1296,1950)).save('../cards-redraw-2026-12-29/last.png')
