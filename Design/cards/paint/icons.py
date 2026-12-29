"""icons.py [names]: the skill squares since the owner's word of 29 December 2026 ("a whole face is actually bad ... full body but in far view is okay"): each is one bold sign of what the skill does, no portrait. Draws the starts start/ic-<name>.png (1024) for paint_style.py; sheet last.png shows them large and at 90 points."""
import sys, numpy as np, cv2
from PIL import Image, ImageDraw, ImageFilter
from skill_tools import *
R=np.random.RandomState
def ground(c,mid=(512,480),lo=.70,hi=1.16):
    y,x=np.mgrid[0:1024,0:1024]; f=np.clip(hi-.40*np.hypot((x-mid[0])/700,(y-mid[1])/700),lo,hi)[...,None]; return Image.fromarray(np.uint8(np.clip(np.array(c)*f,0,255)))
def dusk():
    t=np.linspace(0,1,1024); c=np.array([[132,142,190],[186,176,204],[240,196,160],[232,170,140]],float); return Image.fromarray(np.stack([np.interp(t,[0,.42,.78,1],c[:,i]) for i in range(3)],-1)[:,None].repeat(1024,1).astype('uint8'))
def band(s,c,r,w,a0,a1,col,ink,seed=1,tongues=9,taper='end',squash=1.):
    """Flame on a circle from a0 to a1 (degrees)."""
    q=R(seed); n=140; t=np.radians(np.linspace(a0,a1,n)); k=np.linspace(0,1,n); h=w*((1-k)**.5*np.minimum(1,k*8)**.6 if taper=='end' else np.sin(np.pi*k)**.5 if taper=='both' else np.ones(n))
    out=r+h*.5+h*.45*np.maximum(0,np.sin(k*np.pi*tongues+q.rand()*3))**2; inn=r-h*.5; f=lambda o:[(c[0]+a*np.cos(v),c[1]+a*np.sin(v)*squash) for a,v in zip(o,t)]; s.poly(f(out)+f(inn)[::-1],col,ink,5)
def lens(s,a,b,w,col,ink=None,bend=0,iw=4):
    """A cut: pointed at both ends, bent sideways by bend."""
    a,b=np.array(a,float),np.array(b,float); d=b-a; L=np.hypot(*d); u=d/L; n=np.array([-u[1],u[0]]); t=np.linspace(0,1,60); mid=[a+d*k+n*bend*4*k*(1-k) for k in t]; h=w/2*np.sin(np.pi*t)**.8
    s.poly([tuple(m+n*v) for m,v in zip(mid,h)]+[tuple(m-n*v) for m,v in zip(mid[::-1],h[::-1])],col,ink,iw)
def bits(s,pts,col,ink=None):
    for x,y,r,a in pts: c,q=np.cos(np.radians(a)),np.sin(np.radians(a)); s.shape([(x+c*u-q*v,y+q*u+c*v) for u,v in ((0,-r*2),(r*.7,0),(0,r*1.5),(-r*.7,0))],col,ink,2)
def arrow(s,tip,back,w,wood,iron,feather,ink,head=True):
    tip,back=np.array(tip,float),np.array(back,float); u=(tip-back)/np.hypot(*(tip-back)); n=np.array([-u[1],u[0]]); p=lambda a,b:tuple(tip-u*a+n*b); L=np.hypot(*(tip-back))
    s.poly([p(60 if head else 0,w/2),p(L,w/2),p(L,-w/2),p(60 if head else 0,-w/2)],wood,ink,5)
    if head: s.poly([p(0,0),p(96,46),p(72,0),p(96,-46)],iron,ink,5)
    for v in (1,-1): s.poly([p(L-150,v*w/2),p(L-110,v*62),p(L+16,v*62),p(L-20,v*w/2)],feather,ink,5)
def paste(im,src,mask,k,at,turn=0,flip=False):
    q=src.convert('RGBA'); q.putalpha(mask); q=q.transpose(0) if flip else q; q=q.resize((round(q.width*k),round(q.height*k)),1)
    if turn: q=q.rotate(turn,Image.BICUBIC,expand=True)
    im=im.convert('RGBA'); o=Image.new('RGBA',im.size); o.paste(q,at); return Image.alpha_composite(im,o).convert('RGB')
def grab(im,poly,sure=31):
    a=np.asarray(im.convert('RGB')); m=Image.new('L',im.size); ImageDraw.Draw(m).polygon(poly,fill=255); P=np.asarray(m)>0; g=np.where(P,cv2.GC_PR_FGD,cv2.GC_BGD).astype('uint8'); g[cv2.erode(P.astype('uint8'),np.ones((sure,sure),'uint8'))>0]=cv2.GC_FGD
    cv2.grabCut(a[...,::-1].copy(),g,None,np.zeros((1,65)),np.zeros((1,65)),4,cv2.GC_INIT_WITH_MASK); k=((g==1)|(g==3)).astype('uint8'); k=cv2.morphologyEx(k,cv2.MORPH_OPEN,np.ones((5,5),'uint8')); return Image.fromarray(k*255).filter(ImageFilter.GaussianBlur(1))
VIO,WHITE,SHADE,DARK,DEEP,INK=(134,136,170),(240,245,252),(188,200,226),(50,47,64),(28,26,38),(52,52,80)
def flame(s,x,y,k,col=WHITE,shade=SHADE,ink=INK):
    f=lambda p:[(x+u*k,y+v*k) for u,v in p]; s.shape(f([(-150,120),(-172,0),(-104,-96),(-96,-206),(-14,-330),(26,-196),(104,-140),(168,-20),(140,120),(0,186)]),col,ink,6); s.shape(f([(-72,120),(-84,24),(-20,-90),(26,-10),(84,40),(64,124),(0,150)]),shade)
def e_shadow():
    s=Sheet(ground(VIO,(420,560))); s.glow(400,560,300,(214,222,246),.6); flame(s,400,610,1.15)
    s.poly([(560+470*np.cos(t)-230,560+470*np.sin(t)) for t in np.radians(np.linspace(-66,66,60))]+[(500+350*np.cos(t)-230,560+410*np.sin(t)) for t in np.radians(np.linspace(66,-66,60))],DARK,DEEP,7)          # her sister's half circle stands before the flame
    lens(s,(530,190),(560,930),30,(98,94,122),None,-245)
    arrow(s,(790,470),(1010,240),26,(120,96,92),(200,206,224),(220,60,70),DEEP); s.star(782,478,120,22,(255,250,240),(120,110,150),.35); bits(s,[(700,250,16,30),(860,640,18,-30),(900,560,12,20),(650,160,10,0)],WHITE,INK); return s
def e_scale():
    s=Sheet(ground(VIO)); s.glow(280,560,270,(214,224,246),.6); P=(512,250); th=np.radians(13); L=(P[0]-330*np.cos(th),P[1]+330*np.sin(th)); Q=(P[0]+330*np.cos(th),P[1]-330*np.sin(th)); M,N=(188,194,216),(222,228,244)
    s.poly([(486,200),(538,200),(550,850),(474,850)],M,INK,6); s.shape([(330,930),(390,870),(512,850),(634,870),(694,930),(512,956)],M,INK,6); s.poly([(L[0]-10,L[1]-18),(P[0],P[1]-40),(Q[0]+10,Q[1]-18),(Q[0]+10,Q[1]+18),(P[0],P[1]+40),(L[0]-10,L[1]+18)],N,INK,6); s.star(P[0],P[1]-6,104,26,WHITE,INK)
    for (x,y) in (L,Q):
        for v in (-140,140): s.d.line(s.z([(x,y),(x+v,y+300)]),fill=INK,width=12)
        s.shape([(x-172,y+292),(x,y+302),(x+172,y+292),(x+124,y+376),(x,y+406),(x-124,y+376)],N,INK,6)
    flame(s,L[0],L[1]+218,.86); x,y=Q[0],Q[1]+290
    for a,l in ((-82,150),(82,150),(-48,205),(48,205),(0,230),(-22,150),(26,146)): s.petal((x,y),a,l,56,(66,62,84),(38,36,52),DEEP)
    return s
def half_disc(s,c,r,side,col,ink,edge,jag):
    a=np.radians(np.linspace(90,270,60) if side<0 else np.linspace(-90,90,60)); s.poly([(c[0]+r*np.cos(t),c[1]+r*np.sin(t)) for t in a]+[(c[0]+x,c[1]+y) for x,y in (jag if side>0 else jag[::-1])][::1 if side<0 else 1],col,ink,7)
def e_half():
    s=Sheet(ground(VIO,(600,500))); s.glow(640,500,400,(212,220,246),.45); c=(560,512); r=350
    band(s,c,446,54,-84,84,WHITE,INK,2,7,'both')
    jag=[(0,r),(-40,250),(30,160),(-44,60),(26,-50),(-38,-150),(34,-250),(0,-r)]; a=np.radians(np.linspace(-90,90,70)); s.poly([(c[0]+r*np.cos(t),c[1]+r*np.sin(t)) for t in a]+[(c[0]+x,c[1]+y) for x,y in jag],DARK,DEEP,8)
    a=np.radians(np.linspace(-72,72,50)); s.poly([(c[0]+(r-34)*np.cos(t),c[1]+(r-34)*np.sin(t)) for t in a]+[(c[0]+(r-66)*np.cos(t),c[1]+(r-66)*np.sin(t)) for t in a[::-1]],(108,104,136))
    for a,l in ((-82,120),(82,120),(-48,165),(48,165),(0,186),(-22,120),(24,118)): s.petal((c[0]+158,c[1]+96),a,l,46,(214,220,240),(168,176,208),DEEP)          # the black one keeps her flower, now in light
    e=c[0]-74          # the white half blows away as flame
    s.shape([(e,860),(e-44,760),(e+22,672),(e-50,572),(e+18,462),(e-46,362),(e+26,262),(e-10,166),(e-92,150),(e-200,196),(e-300,170),(e-236,262),(e-330,330),(e-430,330),(e-330,420),(e-296,500),(e-420,560),(e-450,640),(e-330,620),(e-270,660),(e-330,760),(e-220,744),(e-150,790),(e-150,880),(e-70,850)],WHITE,INK,7)
    s.shape([(e-60,770),(e-30,672),(e-104,572),(e-40,462),(e-104,362),(e-50,262),(e-130,232),(e-190,330),(e-170,440),(e-230,540),(e-160,640),(e-170,730)],SHADE)
    bits(s,[(110,190,34,-60),(70,440,20,-80),(60,780,26,-110),(200,900,30,-140),(250,80,22,-30)],WHITE,INK); return s
def twins():
    a=Image.open('evamor-new.png').convert('RGB'); return a,Image.open('cut/evamor-mask.png')
def e_circle():
    s=Sheet(ground(VIO,(512,520))); s.glow(512,520,330,(220,228,248),.7); band(s,(512,520),420,92,88,274,WHITE,INK,2,13); band(s,(512,520),420,92,268,454,DARK,DEEP,5,13); im=s.done('ic-e_circle')
    import glob; f=sorted(glob.glob('cuts/stand-evamor.png')); a=Image.open(f[0]) if f else None          # the finished standing figure once it is there
    if a is None:
        a=Image.open('start/stand-evamor.png').convert('RGB'); n=np.asarray(a).astype(int); a=a.convert('RGBA'); a.putalpha(Image.fromarray(np.uint8(np.abs(n-np.array((78,168,120))).max(2)>24)*255))
    a=a.crop(a.getchannel('A').getbbox()); k=700/a.height; a=a.resize((round(a.width*k),700),1); im.paste(a,(520-a.width//2,172),a); return Sheet(im)
RED=(178,74,60)
def n_dome():
    s=Sheet(ground(RED,(512,560))); s.glow(512,640,380,(255,186,96),.55)
    for w,col,q in ((128,(214,84,42),4),(84,(246,150,52),7),(40,(255,226,140),9)): band(s,(512,820),440,w,180,360,col,None,q,15,'none',1.45); band(s,(512,830),440,w*.8,0,180,col,None,q,11,'none',.22)
    im=s.done('ic-n_dome'); a=Image.open('start/stand-lin.png').convert('RGB'); n=np.asarray(a).astype(int); a=a.convert('RGBA'); a.putalpha(Image.fromarray(np.uint8(np.abs(n-np.array((78,168,120))).max(2)>24)*255)); a=a.crop(a.getchannel('A').getbbox()); k=560/a.height; a=a.resize((round(a.width*k),560),1); im.paste(a,(500-a.width//2,318),a)
    s=Sheet(im); arrow(s,(842,330),(1010,60),22,(110,76,56),(214,216,226),(236,232,226),(60,26,24)); s.star(836,342,140,26,(255,248,216),(190,90,40),.4); return s
def l_dragon():
    A=Image.open('out/fskn3-ok.png').convert('RGB'); P=Image.new('L',A.size); ImageDraw.Draw(P).polygon([(0,70),(180,20),(330,30),(480,90),(560,150),(540,0),(700,0),(880,40),(880,200),(990,560),(1010,640),(960,700),(860,750),(790,620),(660,650),(600,500),(480,450),(300,300),(120,290),(0,370)],fill=255)
    a=np.asarray(A).astype(int); g=(np.abs(a-np.array((146,64,50))).max(2)<34)|((a[...,0]-a[...,1]>66)&(a[...,1]<96)&(a[...,2]<84)); m=np.uint8((np.asarray(P)>0)&~g)*255; m=cv2.morphologyEx(cv2.medianBlur(m,5),cv2.MORPH_CLOSE,np.ones((9,9),'uint8')); c,l,q,_=cv2.connectedComponentsWithStats(m); m=np.uint8(l==1+np.argmax(q[1:,4]))*255; m=Image.fromarray(m).filter(ImageFilter.GaussianBlur(1))
    s=Sheet(ground(RED,(560,700))); s.glow(600,850,360,(255,190,90),.8)
    for w,col in ((170,(214,84,42)),(120,(246,150,52)),(60,(255,226,140))): band(s,(590,890),400,w,0,360,col,None,4,17,'none',.32)
    q=R(3)
    for i in range(15):
        t=np.radians(-172+i*24.5); x,y=590+400*np.cos(t),890+128*np.sin(t); L=q.randint(110,230); d=np.array([np.cos(t)*.8,-.75]); d/=np.hypot(*d); lens(s,(x,y+10),(x+d[0]*L,y+d[1]*L),54,(236,118,44),(150,50,30),10,4); lens(s,(x,y+10),(x+d[0]*L*.7,y+d[1]*L*.7),26,(255,218,130),None,8)
    im=paste(s.done('ic-n_dragon'),A,m,.93,(-250,-190),-36); s=Sheet(im); bits(s,[(180,560,16,20),(300,660,18,-20),(900,520,18,30),(940,330,14,0),(110,380,14,10)],(255,206,110)); return s
GOLD,CREAM,LILY=(222,170,84),(255,240,196),(250,250,252)
def lily(s,x,y,k,wide=86,petals=((-74,300),(74,300),(-40,380),(40,380),(0,420),(-22,290),(22,290)),col=LILY,shade=(206,212,234),ink=(96,92,130)):
    for a,l in petals: s.petal((x,y),a,l*k,wide*k,col,shade,ink)
def c_third():
    im=np.asarray(dusk()).astype(float); y,x=np.mgrid[0:1024,0:1024]; w=230+y*.12; k=np.clip((w-np.abs(x-512))/60,0,1)*np.clip((1000-y)/420,0,1); k2=np.clip((w*.5-np.abs(x-512))/50,0,1)*np.clip((1000-y)/420,0,1); im=im*(1-.6*k[...,None])+np.array((255,240,204))*.6*k[...,None]; im=im*(1-.6*k2[...,None])+np.array((255,250,232))*.6*k2[...,None]
    s=Sheet(Image.fromarray(im.astype('uint8'))); s.glow(512,560,330,(255,246,212),.8); lily(s,512,810,1.42,108)
    for x,y in ((150,330),(874,330)): s.glow(x,y,90,(255,246,214),.7); s.star(x,y,112,24,(255,250,226),(190,150,110))
    return s
def c_sanct():
    s=Sheet(dusk()); s.glow(512,560,470,(255,236,190),.85); I=(92,92,134)
    f=lambda p,x=1:[(512+x*(u-512),v) for u,v in p]
    for x in (1,-1): s.shape(f([(512,60),(420,170),(250,330),(130,540),(150,740),(270,900),(430,960)],x),(196,204,230),I,6)          # back petals, closing above
    s.shape([(512,130),(610,300),(650,520),(620,740),(512,860),(404,740),(374,520),(414,300)],(255,234,160),(200,150,80),5); s.glow(512,560,170,(255,253,238),.95)
    for u,h in ((452,250),(566,215)):          # two small people in the light
        s.shape([(u-30,790),(u-24,790-h*.62),(u,790-h*.74),(u+24,790-h*.62),(u+30,790)],(118,104,140)); s.shape([(u,790-h),(u+22,790-h*.88),(u,790-h*.74),(u-22,790-h*.88)],(118,104,140))
    for x in (1,-1):
        s.shape(f([(500,84),(436,250),(400,460),(410,660),(480,860),(380,930),(220,850),(140,660),(200,440),(340,250)],x),LILY,I,6); s.shape(f([(480,140),(410,300),(376,470),(388,660),(440,830),(350,800),(290,640),(320,450),(400,270)],x),(212,218,238))
        s.shape(f([(560,960),(420,960),(230,900),(70,740),(40,620),(190,690),(350,780),(480,880)],x),LILY,I,6)
    s.petal((512,985),0,300,110,LILY,(214,220,240),I); s.star(512,96,120,22,(255,251,228),(200,160,90)); return s
def c_vow():
    s=Sheet(dusk()); c=(430,590); s.glow(*c,400,(255,236,186),.8)
    for i in range(16): t=np.radians(i*22.5+8); r=430 if i%2 else 380; s.poly([(c[0]+318*np.cos(t-.05),c[1]+318*np.sin(t-.05)),(c[0]+r*np.cos(t),c[1]+r*np.sin(t)),(c[0]+318*np.cos(t+.05),c[1]+318*np.sin(t+.05))],(246,206,116),(140,96,50),5)
    f=lambda r:[(c[0]+r*np.cos(t),c[1]+r*np.sin(t)) for t in np.linspace(0,2*np.pi,120)]; s.poly(f(312),(250,216,132),(140,96,50),7); s.poly(f(262),(252,232,196),(140,96,50),6); s.glow(*c,170,(255,252,236),.9)
    lily(s,c[0],c[1]+130,.62)
    T=np.array((640,380.)); B=np.array((1090,-70.)); u=(T-B)/np.hypot(*(T-B)); n=np.array([-u[1],u[0]]); p=lambda a,b:tuple(T-u*a+n*b); s.poly([p(0,0),p(130,74),p(700,74),p(700,-74),p(130,-74)],(74,78,108),(30,32,54),7); s.poly([p(0,0),p(130,0),p(700,0),p(700,-74),p(130,-74)],(46,48,74)); s.star(*T,230,34,(255,253,240),(190,150,96),.39)
    bits(s,[(770,560,22,60),(850,470,16,20),(520,200,20,-20),(620,150,14,0),(800,680,14,40)],(255,246,214),(160,120,80)); return s
def c_return():
    A=Image.open('out/fskc3-ok.png').convert('RGB'); u=lambda p:[(x/1.5,400+y/1.5) for x,y in p]; H=Image.new('L',A.size); V=Image.new('L',A.size)
    ImageDraw.Draw(H).polygon(u([(134,232),(150,214),(172,222),(215,268),(290,306),(340,310),(412,330),(470,330),(560,380),(604,430),(604,500),(560,600),(562,690),(530,724),(505,700),(470,600),(440,690),(368,794),(345,770),(330,660),(236,846),(210,810),(120,832),(92,800),(60,700),(30,694),(44,650),(130,540),(265,420),(270,380),(180,330),(140,280)]),fill=255)
    ImageDraw.Draw(V).polygon(u([(410,330),(466,250),(492,140),(545,20),(600,0),(700,40),(735,150),(745,260),(690,370),(662,470),(640,560),(606,560),(606,430),(560,395),(500,372),(440,350)]),fill=255)
    a=np.asarray(A).astype(int); warm=(a[...,0]-a[...,2]>26)|(a.min(2)>232); m=np.uint8((np.asarray(H)>0)&warm)*255; m=cv2.medianBlur(m,5); m=cv2.morphologyEx(m,cv2.MORPH_CLOSE,np.ones((7,7),'uint8')); m=np.maximum(m,np.asarray(V)); m=Image.fromarray(m).filter(ImageFilter.GaussianBlur(1))
    s=Sheet(dusk()); c=(470,560); s.glow(*c,440,(255,242,200),.95)
    for i in range(12): t=np.radians(i*30+15); s.poly([(c[0]+430*np.cos(t-.07),c[1]+430*np.sin(t-.07)),(c[0]+1100*np.cos(t-.12),c[1]+1100*np.sin(t-.12)),(c[0]+1100*np.cos(t+.12),c[1]+1100*np.sin(t+.12)),(c[0]+430*np.cos(t+.07),c[1]+430*np.sin(t+.07))],(255,236,192))
    k=1.95; im=paste(s.done('ic-c_return'),A,m,k,(round(430-240*k),round(590-740*k))); s=Sheet(im); bits(s,[(130,250,28,40),(250,120,20,-10),(860,800,28,60),(800,940,22,20),(110,900,24,80)],LILY,(130,120,150)); return s
BLUE,WAT,WATD,FOAM,LINK=(112,146,194),(150,196,232),(84,136,196),(240,248,254),(46,70,120)
def l_water():
    s=Sheet(ground(BLUE,(512,540))); s.glow(512,540,360,(196,222,244),.6)
    T,B=np.array((60,900.)),np.array((980,170.)); u=(T-B)/np.hypot(*(T-B)); n=np.array([-u[1],u[0]]); p=lambda a,b:tuple(B+u*a+n*b); L=np.hypot(*(T-B))
    s.poly([p(-120,30),p(520,30),p(520,-30),p(-120,-30)],(62,66,96),(28,32,56),7)
    for i,(r,col) in enumerate(((390,FOAM),(340,WATD),(272,FOAM),(232,WAT),(160,FOAM),(124,WATD),(60,FOAM))):
        t=np.linspace(0,2*np.pi,140); wob=1+.018*np.sin(t*7+i); q=[(r*a*np.cos(v)*.62,r*a*np.sin(v)*1.0) for v,a in zip(t,wob)]; k=np.radians(-38); s.poly([(512+x*np.cos(k)-y*np.sin(k),536+x*np.sin(k)+y*np.cos(k)) for x,y in q],col,LINK if i==0 else None,7)
    s.poly([p(590,34),p(L-150,34),p(L-150,90),p(L,0),p(L-150,-90),p(L-150,-34),p(590,-34)],(74,78,110),(28,32,56),7); s.poly([p(590,0),p(L-150,0),p(L,0),p(L-150,-90),p(L-150,-34),p(590,-34)],(50,54,82))
    bits(s,[(210,240,30,-30),(290,130,22,-10),(130,380,20,-50),(830,760,32,140),(900,640,22,120),(740,880,24,160),(400,70,16,0)],FOAM,LINK); return s
def rapier(s,hilt,tip,k=1.):
    H,T=np.array(hilt,float),np.array(tip,float); u=(T-H)/np.hypot(*(T-H)); n=np.array([-u[1],u[0]]); L=np.hypot(*(T-H)); p=lambda a,b:tuple(H+u*a*k+n*b*k); e=L/k
    s.poly([p(20,20),p(e-120,13),p(e,0),p(e-120,-13),p(20,-20)],(236,242,250),(40,52,88),6); s.poly([p(20,0),p(e,0),p(e-120,-13),p(20,-20)],(168,184,214)); s.poly([p(-190,15),p(0,18),p(0,-18),p(-190,-15)],(44,74,140),(24,34,70),6); s.shape([p(-232,0),p(-208,28),p(-180,0),p(-208,-28)],(226,232,244),(40,52,88),5)
    for a in (-2,-1,0,1,2): v=a*46; b=(p(0,0)[0],p(0,0)[1]); ang=np.degrees(np.arctan2(u[1],u[0]))+90+v; s.petal(b,ang,118*k,30*k,LILY,(196,210,236),(56,72,120))
def l_current():
    s=Sheet(ground(BLUE,(560,500))); s.glow(660,400,340,(200,226,246),.6)
    def swirl(ph,w,col,ink,lo=0.,hi=1.):
        t=np.linspace(lo,hi,160); a=np.array((60,960.))+(np.array((930,110.))-np.array((60,960.)))*t[:,None]; u=np.array((870,-850.))/np.hypot(870,850); n=np.array([-u[1],u[0]]); amp=(190*(1-t)**.7+16)*np.minimum(1,t*6+.3); m=a+n*(amp*np.sin(t*np.pi*3.4+ph))[:,None]; h=w*(np.sin(np.pi*np.clip((t-lo)/(hi-lo),0,1))**.6)*(1.1-t*.6); d=np.gradient(m,axis=0); d/=np.hypot(*d.T)[:,None]; q=np.stack([-d[:,1],d[:,0]],-1); s.poly([tuple(v) for v in m+q*h[:,None]]+[tuple(v) for v in (m-q*h[:,None])[::-1]],col,ink,6)
    swirl(np.pi,64,WATD,LINK); rapier(s,(330,690),(960,76),1.25); swirl(0,70,WAT,LINK); swirl(0,34,FOAM,None)
    bits(s,[(180,560,28,-40),(120,700,20,-60),(460,900,28,130),(600,820,22,120),(760,560,20,40),(420,300,20,-30),(560,180,16,-10)],FOAM,LINK); return s
def l_trust():
    A=Image.open('out/fskl2-ok.png').convert('RGB'); s=Sheet(ground(BLUE,(512,560))); s.glow(512,600,430,(196,220,244),.7); im=s.done('ic-w-trust'); C=(512,860); m=Image.new('L',A.size); d=ImageDraw.Draw(m); d.ellipse((90,432,950,1290),fill=255)
    a=np.asarray(A).astype(int); lum=a.mean(2); big=Image.new('RGB',(1024,1024)); big.paste(A,(0,-400)); M=Image.new('L',(1024,1024)); M.paste(m,(0,-400)); half=np.asarray(M).copy(); half[620:]=0
    s=Sheet(im); c=(512,540); r=400; q=R(5); cuts=np.sort(np.radians(np.array([10,62,104,150,196,244,292,330])+q.randint(-6,6,8)))
    for i in range(8):
        a0,a1=cuts[i]+.045,(cuts[(i+1)%8]+(2*np.pi if i==7 else 0))-.045; mid=(a0+a1)/2; off=q.randint(14,58); o=(c[0]+off*np.cos(mid),c[1]+off*np.sin(mid)); f=lambda rr,k=0.:[(o[0]+rr*np.cos(t),o[1]+rr*np.sin(t)) for t in np.linspace(a0+k,a1-k,24)]
        s.poly([o]+f(r),(92,112,152),(26,32,58),7); s.poly([(o[0]+46*np.cos(mid),o[1]+46*np.sin(mid))]+f(r-46,.03),(56,66,98),(26,32,58),5)
    s.star(c[0],c[1],300,40,(246,251,255),(120,150,200),.2); rapier(s,(150,150),(610,640),1.0)
    bits(s,[(900,170,30,30),(960,330,22,60),(830,80,20,10),(80,760,28,-60),(140,900,22,-30),(930,880,26,120)],(76,90,128),(26,32,58)); return s
def l_smile():
    A=Image.open('out/fskl3-ok.png').convert('RGB'); m=grab(A,[(60,480),(110,410),(200,392),(290,420),(340,500),(344,760),(300,870),(200,905),(100,860),(50,800),(66,640)],41); s=Sheet(ground(BLUE,(512,520))); s.glow(520,480,380,(200,224,246),.7); s.shape([(120,1060),(150,860),(320,770),(512,800),(704,770),(874,860),(904,1060)],(58,70,104),(26,32,58),7); im=paste(s.done('ic-w-smile'),A,m,1.72,(170,-520)); s=Sheet(im)
    lens(s,(70,520),(960,420),104,FOAM,LINK,300,7); lens(s,(130,560),(900,470),40,WAT,None,296)          # the smile: one curved cut
    x,y=742,300
    for a in range(0,360,60): s.petal((x,y),a+12,170,46,LILY,(204,214,238),(70,84,130))
    for a in (40,130,220,310): v=np.radians(a); s.d.line(s.z([(x,y),(x+58*np.cos(v),y+58*np.sin(v))]),fill=(206,170,80),width=9)
    bits(s,[(120,330,28,-30),(200,200,20,-10),(900,640,28,120),(860,780,20,150),(90,700,18,-70)],FOAM,LINK); return s
ALL=dict(n_dome=n_dome,e_shadow=e_shadow,e_scale=e_scale,e_half=e_half,e_circle=e_circle,n_dragon=l_dragon,c_third=c_third,c_sanct=c_sanct,c_vow=c_vow,c_return=c_return,w_water=l_water,w_current=l_current,w_trust=l_trust,w_smile=l_smile)
if __name__=='__main__':
    names=sys.argv[1:] or list(ALL); o=Image.new('RGB',(5*404,-(-len(names)//5)*304),(20,22,32))
    for i,n in enumerate(names):
        p=ALL[n]().done('ic-'+n); o.paste(p.resize((300,300),1),(i%5*404,i//5*304)); o.paste(p.resize((90,90),1),(i%5*404+304,i//5*304))
    o.save('../cards-redraw-2026-12-29/last.png')
