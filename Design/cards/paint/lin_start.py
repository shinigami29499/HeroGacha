"""Lin's starting picture from her style draft: white cloth to red, ground to pale red, head to the size the card needs. 832 x 1472; the card is 832 wide, eyes at (416,405), head 247."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
W,H,EX,EY,HEAD=832,1472,416,405,247
def place(a,eye,head,ground):
    s=HEAD/head; q=Image.fromarray(a.clip(0,255).astype('uint8')).resize((round(a.shape[1]*s),round(a.shape[0]*s)),1); x,y=round(EX-eye[0]*s),round(EY-eye[1]*s)
    b=np.asarray(q); l,t,r,d=max(0,x),max(0,y),max(0,W-x-q.width),max(0,H-y-q.height); b=b[max(0,-y):max(0,-y)+H-t-d,max(0,-x):max(0,-x)+W-l-r]
    big=np.pad(b,((t,d),(l,r),(0,0)),'reflect'); big[:t]=ground; big[:H-d,:l]=ground; big[:H-d,W-r:]=ground; print('scale',round(s,3),'sides',l,r,'top',t,'bottom',d); return carry(Image.fromarray(big),l,W-r,t,H-d,np.array(ground,float))
def carry(im,l,r,t,b,ground):
    """Hair and cloth that end at the old edge run on to a point outside it; the painter makes strands of them."""
    a=np.asarray(im).astype(float); d=ImageDraw.Draw(im)
    for x,way,room in ((l+2,-1,l),(r-3,1,im.width-r)):
        off=np.abs(a[t:b,x]-ground).max(1)>22; y=0
        while y<len(off):
            if not off[y]: y+=1; continue
            e=y
            while e<len(off) and off[e:e+3].any(): e+=1
            n=e-y
            if n>3:
                far=min(room+(30 if n>120 else 0),14+n*1.1); drop=n*.35 if n<120 else n*.1; k=np.linspace(0,1,24); top=[(x+way*far*v,t+y+(drop+n*.5)*v**1.6) for v in k]; bot=[(x+way*far*v,t+e+(drop*1.0-n*.5+n*.5)*v**1.6*.6+0) for v in k[::-1]]
                col=tuple(int(v) for v in np.median(a[t+y:t+e,x],0)); d.polygon(top+bot,fill=col); d.line(top,fill=tuple(int(v*.45) for v in col),width=2); d.line(bot,fill=tuple(int(v*.45) for v in col),width=2)
            y=e
    return im
if __name__=='__main__':
    a=np.asarray(Image.open('out/sty-lin-s60-24-draft.png').convert('RGB')).astype(float)
    sat=(a.max(2)-a.min(2)); grey=np.clip((26-sat)/14,0,1)*np.clip((a.mean(2)-70)/50,0,1)          # white and grey places
    m=Image.new('L',(W,H)); d=ImageDraw.Draw(m); d.polygon([(330,955),(470,1060),(600,1010),(720,1290),(800,1472),(120,1472),(230,1290),(160,1220),(200,1050)],fill=255); m=np.asarray(m.filter(ImageFilter.GaussianBlur(1)),float)/255
    ground=np.array([.93,.80,.775]); cloth=np.array([.80,.20,.18])
    bg=np.abs(a-np.median(a[:60].reshape(-1,3),0)).max(2)<7                                         # the ground itself stays pale, also between the folds
    k=(grey*m*~bg)[...,None]; a=a*(1-k+k*cloth); k=(grey*(1-m*~bg))[...,None]; a=a*(1-k+k*ground)
    im=place(a,(411,393),302,np.median(a[4:40].reshape(-1,3),0)); d=ImageDraw.Draw(im)
    def strand(pts,wide,col,line=(70,28,28)):          # carries a strand on past the old edge
        t=np.linspace(0,1,80); k=np.linspace(0,1,len(pts)); f=np.polyfit(k,np.array(pts,float),len(pts)-1); q=np.stack([np.polyval(f[:,i],t) for i in (0,1)],1); g=np.gradient(q,axis=0); n=np.stack([-g[:,1],g[:,0]],1)/np.hypot(*g.T)[:,None]; w=wide*(1-t[:,None])**.6
        p=[tuple(v) for v in np.concatenate([q+n*w,(q-n*w)[::-1]])]; d.polygon(p,fill=col); d.line(p,fill=line,width=2)
    strand([(758,470),(800,455),(832,470)],8,(150,50,48)); strand([(82,860),(40,815),(8,740)],7,(150,50,48)); strand([(82,1130),(30,1100),(0,1040)],16,(178,40,38)); strand([(80,480),(40,500),(4,560)],5,(165,120,118))
    im.save('start/lin-red.png')
