"""Evamor's starting picture in the owner's outfit: from the silver grey card, Mor moved closer behind Eva, the middle between both faces on the mark, long flowing hair, ribbons, water and smoke round them (owner: "mid view can see both char")."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
from lin_start import place
im=Image.open('E:/Project/HeroGacha/.claude/worktrees/design-lead-4/Design/cards/waiting/card-evamor.png').convert('RGB'); a=np.asarray(im).astype(float).copy(); g=np.median(a[4:40].reshape(-1,3),0); a[855:915,580:640]=g; im=Image.fromarray(a.astype('uint8'))
m=Image.new('L',im.size); d=ImageDraw.Draw(m)
d.polygon([(418,142),(428,95),(470,58),(520,52),(562,78),(580,135),(612,170),(616,210),(645,240),(698,285),(698,345),(664,408),(612,405),(645,520),(676,622),(695,645),(720,940),(690,905),(655,720),(672,785),(600,820),(574,822),(582,1008),(505,1008),(508,832),(447,805),(432,900),(396,1008),(320,1008),(348,880),(370,796),(280,750),(238,692),(300,628),(345,560),(425,450),(415,405),(385,408),(362,412),(335,460),(284,514),(250,522),(192,556),(152,548),(188,520),(155,492),(198,450),(238,486),(300,436),(338,388),(320,350),(340,318),(382,298),(396,262),(366,205),(392,170),(390,138)],fill=255)
d.ellipse((104,402,332,612),outline=255,width=36)
far=Image.new('RGB',im.size,tuple(int(v) for v in g)); D=72; far.paste(im.crop((0,0,560,1008)),(D,0))
hole=Image.new('L',im.size); ImageDraw.Draw(hole).rectangle((430,0,720,1008),fill=255); far.paste(Image.new('RGB',im.size,tuple(int(v) for v in g)),(0,0),hole)
c=lambda *p:[(x/1.235+171,(y-175)/1.235) for x,y in p]; e=ImageDraw.Draw(far); G=tuple(int(v) for v in g)
e.polygon(c((95,668),(140,640),(215,655),(330,650),(340,800),(250,930),(120,960),(-10,935),(-10,800),(40,700)),fill=(236,237,243)); [e.line(c(*p),fill=(176,180,200),width=3) for p in (((120,720),(90,940)),((180,720),(170,930)),((230,700),(235,900)))]
e.polygon(c((100,668),(320,650),(320,672),(105,690)),fill=(206,208,222)); e.polygon(c((258,1240),(330,1240),(330,1480),(258,1480)),fill=G)
far.paste(im,(0,0),m.filter(ImageFilter.GaussianBlur(1)))
fig=place(np.asarray(far).astype(float),(417,206),200,g)
a=np.asarray(fig).astype(int); ground=(np.abs(a-g).max(2)<14); ground=np.asarray(Image.fromarray((ground*255).astype('uint8')).filter(ImageFilter.MedianFilter(5)))>0; fig=np.asarray(fig).copy(); ground[1270:,782:]=True
m=Image.new('L',(832,1472)); ImageDraw.Draw(m).polygon([(235,622),(330,640),(428,655),(410,760),(300,930),(215,985),(110,905),(95,760),(150,680)],fill=255); m=(np.asarray(m)>0)&ground; fig[m]=(236,236,244); ground=ground&~m
H,W=1472,832; back=Image.new('RGB',(W*2,H*2),(203,205,220)); d=ImageDraw.Draw(back)
def ribbon(pts,wide,col,ink=(46,44,58),tip=.0,turn=0):
    t=np.linspace(0,1,160); p=np.array(pts,float); n=len(p); k=np.linspace(0,n-1,160); i=np.clip(k.astype(int),0,n-2); f=(k-i)[:,None]; q0,q1,q2,q3=p[np.clip(i-1,0,n-1)],p[i],p[i+1],p[np.clip(i+2,0,n-1)]
    q=.5*(2*q1+(q2-q0)*f+(2*q0-5*q1+4*q2-q3)*f*f+(3*q1-q0-3*q2+q3)*f**3); v=np.gradient(q,axis=0); m=np.stack([-v[:,1],v[:,0]],1)/(np.hypot(*v.T)[:,None]+1e-6); w=(wide*(tip+(1-tip)*(1-t)**.7)*(1+.35*np.sin(t*9+turn)))[:,None]
    o=[tuple(x*2) for x in np.concatenate([q+m*w,(q-m*w)[::-1]])]; d.polygon(o,fill=col); d.line(o+[o[0]],fill=ink,width=4,joint='curve')
silver,silver2,black,black2=(226,226,236),(186,188,208),(56,54,68),(36,34,46)
# water behind Eva, smoke behind Mor
for p,w in (([(832,1330),(640,1290),(560,1080),(760,900),(815,640),(700,300)],30),([(500,1472),(700,1380),(826,1200),(800,1000)],22)): ribbon(p,w,(206,228,246),(120,160,200),.15)
for p,w in (([(0,1240),(120,1180),(60,980),(20,760),(90,520),(30,260),(140,150)],30),([(180,1472),(60,1390),(10,1270)],22)): ribbon(p,w,(74,70,88),(40,36,50),.05,2)
# Eva's hair streams to the right, Mor's to the left
for j,(p,w) in enumerate((([(560,470),(680,520),(770,470),(826,380)],26),([(570,540),(700,620),(800,600),(828,520)],30),([(560,600),(660,740),(790,760),(826,860),(760,930)],34),([(545,640),(640,840),(760,930),(740,1050)],24))): ribbon(p,w,black if j%2 else black2,(20,18,28),turn=j)
for j,(p,w) in enumerate((([(210,480),(110,520),(40,460),(8,370)],26),([(200,560),(90,640),(20,610),(4,520)],30),([(190,640),(90,780),(16,800),(8,920),(70,980)],32),([(210,760),(120,920),(60,1080),(120,1160)],24))): ribbon(p,w,silver if j%2 else silver2,(110,110,134),turn=j)
# ribbons of both headbands
ribbon([(590,360),(690,330),(740,250),(810,240)],9,black2,(20,18,28),turn=1); ribbon([(590,372),(680,400),(760,350),(828,300)],8,black,(20,18,28)); ribbon([(180,420),(100,380),(60,290),(10,280)],8,black2,(20,18,28))
back=back.resize((W,H),1).filter(ImageFilter.GaussianBlur(5)); back=Image.blend(Image.new('RGB',(W,H),(203,205,220)),back,.6); k=Image.fromarray(((~ground)*255).astype('uint8')).filter(ImageFilter.GaussianBlur(.8)); o=Image.composite(Image.fromarray(fig),back,k)
o.save('start/evamor-pair.png'); o.save('../cards-redraw-2026-12-29/last.png')
