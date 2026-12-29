"""Lielle's four skills, starting pictures. 0 Like Water: a dark sword goes through her and meets only water. 1 Silent Current: the dash with the rapier. 2 Broken Trust: her point breaks through a shield, cold eyes above it. 3 Parting Smile: she leans over the shoulder of an enemy who does not see her."""
from skill_tools import *
import cv2
INK=(40,44,66); STEEL,STEEL2,STEEL3=(66,74,100),(98,110,140),(44,50,72)
def water(s,p,w,col=(246,251,255),ink=(74,118,170)):          # a tongue of water that ends in a point
    q=np.array(spline(p)); v=np.gradient(q,axis=0); m=np.stack([-v[:,1],v[:,0]],1)/(np.hypot(*v.T)[:,None]+1e-6); t=np.linspace(0,1,len(q)); h=(w*np.sin(np.pi*t**.7)**.8*(1+.25*np.sin(t*14)))[:,None]; s.poly(list(map(tuple,q+m*h))+list(map(tuple,(q-m*h)[::-1])),col,ink,3)
def drop(s,x,y,r): s.shape([(x,y-r*1.5),(x+r*.9,y+r*.2),(x,y+r),(x-r*.9,y+r*.2)],(210,232,248),(74,118,170),2.5); s.d.ellipse([(x-r*.4)*K,(y-r*.1)*K,(x)*K,(y+r*.4)*K],fill=(255,255,255))
D=lambda n,b:Image.open(f'out/{n}').convert('RGB').crop(b).resize((1024,1024),1)
# 0
s=Sheet(D('skl0-s50-24-draft.png',(130,40,970,880)))
b=[(-20,560),(-20,470),(690,560),(1050,640),(1050,712),(640,650)]
s.poly([(-20,452),(440,520),(470,560),(430,598),(-20,572)],STEEL,INK,5); s.poly([(-20,452),(440,520),(470,560),(-20,512)],STEEL2,INK,3); s.poly([(640,556),(1050,620),(1050,740),(650,634),(612,590)],STEEL,INK,5); s.poly([(640,556),(1050,620),(1050,680),(612,590)],STEEL2,INK,3)
for p,w in (([(400,600),(470,480),(560,470),(640,520),(720,440)],30),([(380,520),(450,640),(560,660),(660,620),(760,700)],32),([(430,560),(520,540),(600,580),(690,560)],34),([(420,470),(500,400),(580,410),(620,340)],18),([(440,650),(520,740),(640,730),(700,800)],20)): water(s,p,w)
water(s,[(250,500),(330,470),(420,520),(480,560)],16); water(s,[(640,600),(740,570),(820,640),(900,600)],16); water(s,[(420,590),(520,600),(620,610),(700,600)],14,(170,208,238)); water(s,[(450,530),(540,500),(640,540)],10,(170,208,238))
for x,y,r in ((350,400,20),(760,380,17),(800,500,13),(330,690,16),(720,820,18),(560,330,12)): drop(s,x,y,r)
s.done('sk-l0')
# 1: the cone of the hilt becomes a slim rapier with a lily guard
B=Image.open('out/skl1-s50-24-draft.png').convert('RGB'); a=np.asarray(B).copy(); m=np.zeros((1024,1024),'uint8'); cv2.fillPoly(m,[np.array([(330,610),(355,560),(372,520),(398,430),(448,372),(484,358),(506,376),(490,430),(462,500),(425,560),(385,600)])],255); a=cv2.inpaint(a,m,9,cv2.INPAINT_TELEA); s=Sheet(Image.fromarray(a))
s.poly([(300,340),(420,392),(520,470),(566,560),(600,680),(520,640),(430,560),(384,540),(400,470),(340,430)],(250,251,254)) if 0 else None
s.shape([(392,440),(470,400),(520,470),(505,560),(430,590),(392,540)],(46,84,150),None)
s.stroke([(396,470),(450,430),(500,470),(520,540)],4,INK); s.stroke([(420,560),(450,520),(500,520)],3,INK)
s.shape([(338,470),(372,458),(400,476),(408,520),(392,556),(352,560),(330,530),(326,494)],(243,226,220),INK,4); [s.stroke([(346+i*3,482+i*18),(372,480+i*18),(398,490+i*17)],3,INK) for i in range(1,4)]
s.poly([(398,452),(410,460),(440,404),(428,398)],(210,216,230),INK,3); s.shape([(434,384),(450,392),(442,408),(426,402)],(244,248,252),INK,3); s.shape([(452,376),(484,344),(520,340),(530,372),(506,396),(470,396)],(176,212,230),None)
X,Y=334,574
for g in (-150,-95,-30,30,95): s.petal((X,Y),g,66,20,(250,250,254),(206,216,234),INK)
s.poly([(326,574),(342,584),(60,1040),(44,1040)],(240,244,250),INK,4); s.poly([(334,579),(342,584),(60,1040),(52,1040)],(150,164,192)); s.stroke([(300,540),(280,600),(330,640),(372,600)],6,(120,132,162)); s.d.ellipse([(X-9)*K,(Y-9)*K,(X+9)*K,(Y+9)*K],fill=(222,186,96),outline=INK,width=4)
s.b=s.b.crop((0,60*K,900*K,960*K)).resize(s.b.size,1); s.d=ImageDraw.Draw(s.b); s.done('sk-l1')
# 2
A=Image.open('out/fl-cold-70-24.png').convert('RGB'); s=Sheet(A.crop((895-370,716-215,895+350,716+505)).resize((1024,1024),1)); X,Y,R=512,880,400
t=np.linspace(0,2*np.pi,9)+.25; mid=(X+10,Y-30); rng=np.random.default_rng(5)
for i in range(8):
    a0,a1=t[i],t[i+1]; am=(a0+a1)/2; off=26+14*(i%3); ox,oy=off*np.cos(am),off*np.sin(am); arc=[(X+R*np.cos(q)+ox,Y+R*np.sin(q)+oy) for q in np.linspace(a0,a1,14)]; jag=lambda q,f:(mid[0]+(X+R*np.cos(q)-mid[0])*f+ox+rng.uniform(-14,14),mid[1]+(Y+R*np.sin(q)-mid[1])*f+oy+rng.uniform(-14,14))
    p=[(mid[0]+ox*1.6,mid[1]+oy*1.6),jag(a0,.35),jag(a0,.68)]+arc+[jag(a1,.68),jag(a1,.35)]; s.poly(p,STEEL if i%2 else (58,66,92),INK,5)
    inner=[(X+(R-44)*np.cos(q)+ox,Y+(R-44)*np.sin(q)+oy) for q in np.linspace(a0+.03,a1-.03,14)]; s.poly(arc+inner[::-1],STEEL2,INK,3); s.stroke([jag(am,.3),jag(am,.55),jag(am+.12,.8)],4,STEEL3)
s.glow(*mid,120,(236,246,255),.9); s.star(*mid,190,16,(255,255,255),None,.4)
s.poly([(mid[0]-16,mid[1]-18),(mid[0]+18,mid[1]+6),(210,1040),(176,1040)] if 0 else [(mid[0]-20,mid[1]-6),(mid[0]+16,mid[1]+20),(150,1010)],(244,248,253),INK,4); s.poly([(mid[0]-2,mid[1]+8),(mid[0]+16,mid[1]+20),(150,1010)],(158,172,200))
for x,y,z in ((120,560,34),(900,540,38),(70,760,22),(960,720,24),(760,470,20),(250,470,18)): s.poly([(x-z,y-z*.3),(x+z*.2,y-z),(x+z,y+z*.4),(x-z*.2,y+z)],STEEL,INK,3)
s.done('sk-l2')
# 3
A=Image.open('lielle.png').convert('RGB'); s=Sheet(A.crop((895-440,716-330,895+300,716+410)).resize((1024,1024),1))
s.shape([(-60,1080),(-60,760),(40,700),(190,690),(330,720),(430,790),(470,900),(480,1080)],STEEL3,INK,6); s.shape([(-40,900),(20,770),(150,740),(300,770),(400,860),(420,960),(200,900)],STEEL,INK,4)          # shoulders
s.shape([(60,820),(40,640),(60,500),(140,420),(230,410),(310,470),(340,600),(325,760),(280,850),(190,890),(110,870)],STEEL,INK,6)          # helm
s.shape([(200,414),(240,414),(312,474),(338,600),(324,760),(282,848),(200,884),(226,700),(228,560)],STEEL2,INK,3); s.poly([(66,610),(212,634),(330,604),(330,632),(212,666),(66,640)],(16,18,30),INK,3); [s.poly([(130+i*0,712+i*34),(196,722+i*34),(196,732+i*34),(130,722+i*34)],(20,22,36)) for i in range(3)]; s.stroke([(214,414),(224,560),(212,760),(196,886)],5,INK)
s.done('sk-l3')
