"""Nashira with the pose of sketch B: one arm high to the dark star, the other holds the cloak wide, its night sky behind her. Built from the newest Nashira and the raised arm of the morning card. 832 x 1472."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
b=Image.open('out/nashira-fine-40-24.png').convert('RGB').resize((832,1472),1); G=tuple(int(v) for v in np.median(np.asarray(b)[20:60].reshape(-1,3),0)); old=b.copy()
SS=3; Z=lambda p:[(x*SS,y*SS) for x,y in p]
def draw(im,fn):
    B=im.resize((832*SS,1472*SS),1); fn(ImageDraw.Draw(B)); return B.resize((832,1472),1)
# the night sky of the cloak, wide behind her
sky=(47,43,98); edge=(196,198,214); ink=(38,30,58); rnd=np.random.default_rng(3)
wide=[(300,560),(200,600),(120,700),(66,860),(30,1060),(10,1240),(60,1330),(130,1290),(200,1360),(300,1310),(420,1370),(540,1310),(640,1365),(720,1290),(800,1330),(826,1200),(818,1000),(800,840),(782,760),(700,760),(560,600)]
def cloak(d):
    d.polygon(Z(wide),fill=sky); d.line(Z(wide),fill=edge,width=7*SS); d.line(Z(wide),fill=ink,width=2*SS)
    for x0,y0,x1,y1 in ((150,720,90,1290),(200,800,190,1340),(690,820,720,1290),(750,830,790,1310)): d.line(Z([(x0,y0),(x1,y1)]),fill=(30,26,68),width=6*SS)
    for _ in range(150):
        x,y=rnd.uniform(20,815),rnd.uniform(640,1330); r=rnd.choice([.8,1.2,2.2]); d.ellipse([(x-r)*SS,(y-r)*SS,(x+r)*SS,(y+r)*SS],fill=(214,214,246))
    for c in ([(80,1010),(130,960),(120,1080),(170,1130),(150,1220)],[(700,900),(760,960),(730,1040),(780,1110)]):
        d.line(Z(c),fill=(190,194,236),width=2*SS); [d.ellipse([(x-4)*SS,(y-4)*SS,(x+4)*SS,(y+4)*SS],fill=(246,246,255)) for x,y in c]
    d.ellipse([690*SS,1130*SS,762*SS,1202*SS],fill=(226,230,250)); d.ellipse([708*SS,1122*SS,778*SS,1192*SS],fill=sky)
m=Image.new('L',(832,1472)); ImageDraw.Draw(m).polygon(wide,fill=255); full=draw(b,cloak); base=Image.composite(full,b,m)
# her body and hair on top again
h=Image.new('L',(832,1472)); d=ImageDraw.Draw(h); d.polygon([(330,240),(440,225),(545,280),(600,420),(610,560),(560,620),(585,760),(640,745),(700,700),(780,690),(800,760),(740,800),(600,830),(640,980),(600,1090),(640,1472),(330,1472),(300,1250),(340,1100),(300,960),(350,850),(300,700),(220,640),(200,560),(280,480),(300,330)],fill=255)
a=np.asarray(old).astype(int); hair=(np.abs(a-np.array(G)).max(2)>26); hh=Image.new('L',(832,1472)); d=ImageDraw.Draw(hh); d.polygon([(40,420),(330,300),(330,560),(190,720),(160,900),(40,900)],fill=255); d.polygon([(560,420),(810,430),(810,740),(560,720)],fill=255)
keep=np.maximum(np.asarray(h),np.where(hair,np.asarray(hh),0)).astype('uint8'); base.paste(old,(0,0),Image.fromarray(keep).filter(ImageFilter.GaussianBlur(1)))
# the old forearm by her face goes: collar plate and coat over it
def cover(d):
    d.polygon(Z([(318,470),(352,470),(392,560),(392,650),(352,700),(330,840),(262,820),(272,700),(312,640)]),fill=(52,46,86)); d.polygon(Z([(322,520),(396,520),(396,612),(330,640),(290,560)]),fill=(168,168,184)); d.polygon(Z([(332,455),(384,470),(384,530),(332,520)]),fill=(44,40,70))
base=draw(base,cover)
# the raised arm of the morning card
c=Image.open('E:/Project/HeroGacha/.claude/worktrees/design-lead-4/Design/cards/waiting/card-nashira.png').convert('RGB'); am=Image.new('L',c.size); ImageDraw.Draw(am).polygon([(96,118),(108,118),(114,178),(140,176),(140,190),(118,250),(106,262),(100,384),(132,430),(190,452),(222,490),(214,560),(170,540),(60,466),(28,430),(22,400),(50,250),(58,192),(92,168)],fill=255)
arm=Image.merge('RGBA',(*c.split(),am.filter(ImageFilter.GaussianBlur(.8)))).crop((18,112,226,566)); arm=arm.resize((round(208*1.25),round(454*.86)),1); arm=arm.crop((0,0,172,arm.height)); base.paste(arm,(76,212),arm)
def star(d):
    x,y=182,160
    for r,s,f in ((70,17,(222,196,255)),(58,12,(28,18,44))):
        p=[]
        for i in range(16): t=np.pi*i/8; q=(r if i%4==0 else r*.55 if i%2==0 else s); p.append((x+q*np.sin(t),y-q*np.cos(t)))
        d.polygon(Z(p),fill=f)
base=draw(base,star)
# the betrayal (owner, 29 December 2026: she taught Lielle and betrayed her): Lielle's white lily with its blue ribbon hangs hidden in the dark lining of the cloak
q=Image.open('lielle.png').convert('RGB').crop((590,330,900,700)); m=Image.new('L',(620,740)); ImageDraw.Draw(m).polygon([(262,226),(306,284),(372,212),(378,278),(402,292),(384,336),(446,322),(444,380),(504,406),(440,440),(440,508),(376,498),(368,520),(322,510),(282,498),(240,488),(200,524),(166,488),(200,440),(228,428),(178,412),(158,334),(196,328),(240,352),(236,296)],fill=255)
m=m.resize((310,370),1); q=Image.fromarray((np.asarray(q)*np.array([.80,.74,.95])).astype('uint8')); q.putalpha(m); q=q.crop((76,102,256,266)).resize((150,137),1).rotate(-24,Image.BICUBIC,expand=True)
def ribbon(d): d.polygon(Z([(690,900),(668,960),(676,1035),(692,1020),(706,1040),(700,960),(712,905)]),fill=(44,74,150)); d.polygon(Z([(716,900),(742,960),(738,1020),(754,1004),(768,1016),(762,950),(738,896)]),fill=(56,92,176))
base=draw(base,ribbon); base.paste(q,(712-q.width//2,870-q.height//2),q); base.save('start/nashira-b.png'); base.save('../cards-redraw-2026-12-29/last.png')
