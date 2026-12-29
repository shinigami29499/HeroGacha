"""Evamor's starting pictures since the owner's word of 29 December 2026: "Make the white lil sis more spirit. Like a spirit trying to form into human". Mor is the white spirit of death taking the shape of the sister Eva dreamed of: face, hand and chest are formed, hair and lower body are still white flame that curls round Eva.
The middle between both faces is on the mark. Writes start/spirit-a.png (behind the shoulder) and start/spirit-b.png (floating higher, leaning over her)."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np, cv2
G=(142,146,172); K=1.235; W,H=832,1472
im=Image.open('E:/Project/HeroGacha/.claude/worktrees/design-lead-4/Design/cards/waiting/card-evamor.png').convert('RGB'); a=np.asarray(im).copy(); g=np.median(a[4:40].reshape(-1,3),0); a[855:915,580:640]=g; im=Image.fromarray(a)
def layer(polys,ring=None):
    m=Image.new('L',im.size); d=ImageDraw.Draw(m); [d.polygon(p,fill=255) for p in polys]
    if ring: d.ellipse(ring,outline=255,width=36)
    m=np.asarray(m); near=(np.abs(a.astype(int)-g).max(2)<16).astype(np.uint8); near[m==0]=1
    c,l,s,_=cv2.connectedComponentsWithStats(near,connectivity=4); big=np.isin(l,[i for i in range(1,c) if s[i,4]>60])          # ground that shows through, not the small lights in the cloth
    m=np.where(big,0,m).astype(np.uint8); o=im.convert('RGBA'); o.putalpha(Image.fromarray(m).filter(ImageFilter.GaussianBlur(.8))); return o
eva=layer([[(418,142),(428,95),(470,58),(520,52),(562,78),(580,135),(612,170),(616,210),(645,240),(698,285),(698,345),(664,408),(612,405),(645,520),(676,622),(695,645),(720,940),(690,905),(655,720),(672,785),(600,820),(574,822),(582,1008),(505,1008),(508,832),(447,805),(432,900),(396,1008),(320,1008),(348,880),(370,796),(280,750),(238,692),(300,628),(345,560),(425,450),(415,405),(385,408),(362,412),(335,460),(284,514),(250,522),(192,556),(152,548),(188,520),(155,492),(198,450),(238,486),(300,436),(338,388),(320,350),(340,318),(382,298),(396,262),(366,205),(392,170),(390,138)]])
mor=layer([[(160,268),(172,180),(182,135),(210,108),(250,102),(292,112),(330,150),(352,170),(378,212),(352,252),(338,262),(330,300),(352,320),(326,350),(308,390),(270,412),(190,398),(180,425),(152,428),(152,400),(166,326),(182,306),(178,280)]])
def place(o,dx,dy,k=1,turn=0):
    o=o.resize((round(o.width*K*k),round(o.height*K*k)),1)
    c=Image.new('RGBA',(W,H)); c.paste(o,(round(dx),round(dy)))
    return c.rotate(turn,Image.BICUBIC,center=(300,460)) if turn else c
def flame(c,strands):
    d=ImageDraw.Draw(c)
    for pts,w0,w1,col,ink in strands:          # a tongue of white flame: from w0 wide at the root over w1 in the middle to a point
        p=np.array(pts,float); n=len(p); k=np.linspace(0,n-1,220); i=np.clip(k.astype(int),0,n-2); f=(k-i)[:,None]; q0,q1,q2,q3=p[np.clip(i-1,0,n-1)],p[i],p[i+1],p[np.clip(i+2,0,n-1)]
        q=.5*(2*q1+(q2-q0)*f+(2*q0-5*q1+4*q2-q3)*f*f+(3*q1-q0-3*q2+q3)*f**3); v=np.gradient(q,axis=0); m=np.stack([-v[:,1],v[:,0]],1)/(np.hypot(*v.T)[:,None]+1e-6); t=np.linspace(0,1,220); w=np.interp(t,[0,.45,.8,1],[w0,w1,w1*.45,0])[:,None]
        o=[tuple(x*2) for x in np.concatenate([q+m*w,(q-m*w)[::-1]])]; d.polygon(o,fill=col); d.line(o+[o[0]],fill=ink,width=4,joint='curve')
wh,pale,deep,ink=(244,246,252),(212,217,236),(182,189,218),(120,124,156)
def build(name,behind,front,mp,ep):
    big=Image.new('RGB',(W*2,H*2),G); flame(big,behind); c=big.resize((W,H),1).convert('RGBA')
    c.alpha_composite(place(mor,*mp)); c.alpha_composite(place(eva,*ep))
    r=Image.new('RGBA',(W*2,H*2),(255,255,255,0)); d=ImageDraw.Draw(r); x,y=170+ep[0]+99,777+ep[1]-151          # the ring of water before Eva's hand, drawn anew
    for q,(col,w) in enumerate((((96,130,176,255),30),((214,232,248,255),24),((246,251,255,255),8),((150,186,222,255),5))): e=(0,0,-14,12)[q]; d.ellipse([2*(x-132-e),2*(y-128-e),2*(x+132+e),2*(y+128+e)],outline=col,width=w)
    for q in range(16): t=q*2.4; z=132+18*np.cos(q*5); d.ellipse([2*(x+z*np.cos(t))-7,2*(y+z*np.sin(t))-9,2*(x+z*np.cos(t))+7,2*(y+z*np.sin(t))+9],fill=(236,246,255,255),outline=(110,146,190,255),width=2)
    ring=r.resize((W,H),1); hand=place(eva,*ep); c.alpha_composite(ring); cut=Image.new('L',(W,H)); ImageDraw.Draw(cut).ellipse((x-112,y-108,x+112,y+108),fill=255); c.paste(hand,(0,0),Image.fromarray(np.minimum(np.asarray(cut),np.asarray(hand.getchannel('A')))))
    f=Image.new('RGBA',(W*2,H*2),(255,255,255,0)); flame(f,front); c.alpha_composite(f.resize((W,H),1)); c.convert('RGB').save(f'start/{name}.png')
body=lambda x,y:[([(x,y),(x-60,y+160),(x-150,y+330),(x-90,y+560),(x+120,y+690),(x+420,y+660),(x+560,y+470),(x+500,y+300)],85,70,deep,ink),([(x+10,y),(x-20,y+180),(x-90,y+360),(x-20,y+560),(x+190,y+650),(x+420,y+560),(x+500,y+380)],78,52,pale,ink),([(x-10,y-10),(x-50,y+150),(x-110,y+300),(x-80,y+470),(x+40,y+600),(x+200,y+640)],62,40,wh,ink),([(x-60,y+260),(x-190,y+400),(x-210,y+560),(x-250,y+640)],4,30,wh,ink)]
hair=lambda x,y:[([(x,y),(x-90,y+90),(x-150,y+30),(x-190,y-120),(x-150,y-250)],8,40,pale,ink),([(x,y+20),(x-110,y+160),(x-190,y+120),(x-240,y-40)],8,34,wh,ink),([(x+10,y+80),(x-100,y+260),(x-190,y+280),(x-230,y+180)],8,32,pale,ink),([(x+30,y-120),(x-40,y-250),(x+60,y-370),(x+230,y-400),(x+380,y-340)],10,34,wh,ink),([(x+60,y-150),(x+30,y-250),(x+150,y-310),(x+280,y-290)],8,26,pale,ink)]
build('spirit-a',hair(215,480)+body(300,640),[([(60,1180),(230,1290),(430,1270),(600,1180),(720,1210),(800,1130)],0,26,wh,ink),([(120,1330),(330,1400),(560,1370),(760,1400)],0,30,pale,ink)],(72*K-99,151),(-99,151))
build('spirit-b',hair(230,420)+body(280,580),[([(150,700),(260,900),(450,960),(640,880),(740,960),(820,900)],0,22,wh,ink),([(40,1200),(240,1320),(470,1290),(690,1180),(800,1230)],0,32,wh,ink)],(72*K-95,96,1,-9),(-79,176))
b=Image.new('RGB',(1248,1104)); [b.paste(Image.open(f'start/{n}.png').resize((624,1104)),(i*624,0)) for i,n in enumerate(('spirit-a','spirit-b'))]; b.save('../cards-redraw-2026-12-29/last.png')
