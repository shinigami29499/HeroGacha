"""Eva and Mor, starting pictures of their standing drawings: the owner's outfit from the front views, cut from the grey ground, with a smaller head and longer legs (grown women), on quiet green. 832 x 1472."""
from PIL import Image
import numpy as np, cv2
G=(78,168,120); V='../twins/sheet-older-2026-12-29/views/'
for n in ('eva','mor'):
    a=np.asarray(Image.open(V+n+'-front.png').convert('RGB')); H,W=a.shape[:2]
    side=np.median(a[:,60:110].reshape(H,-1,3),1)[:,None]; d=np.abs(a.astype(int)-side).max(2)
    e=(cv2.Canny(cv2.GaussianBlur(a,(3,3),0),30,70)>0)|(d>34); e[:,:120]=e[:,-120:]=0; e[:15]=e[-25:]=0
    k=cv2.morphologyEx(e.astype(np.uint8)*255,cv2.MORPH_CLOSE,np.ones((5,5),np.uint8)); f=k.copy(); cv2.floodFill(f,None,(0,0),128); k=np.where(f==128,0,255).astype(np.uint8)
    k=cv2.morphologyEx(k,cv2.MORPH_OPEN,np.ones((5,5),np.uint8)); c,l,s,_=cv2.connectedComponentsWithStats(k); k=(l==1+np.argmax(s[1:,4])).astype(np.uint8)*255; k=cv2.GaussianBlur(cv2.erode(k,np.ones((3,3),np.uint8)),(0,0),1)
    ys,_x=np.where(k>99); y0,y1=ys.min(),ys.max(); T=y1-y0; print(n,y0,y1)
    # how far down the drawing each row is, as a share, and how wide it is there: head .88, legs 1.14
    t=np.arange(T+1)/T; ky=np.interp(t,[0,.2,.26,.62,.7,1],[.86,.86,1,1,1.16,1.16]); kx=np.interp(t,[0,.2,.3,1],[.88,.88,1,1]); down=np.cumsum(ky); u=1385/down[-1]
    rows=np.interp(np.arange(1472)-45,down*u,np.arange(T+1),left=-60,right=T+60); wide=np.interp(rows,np.arange(T+1),kx)*u
    mx=((np.arange(832)-416)[None]/wide[:,None]+W/2).astype(np.float32); my=np.repeat((rows+y0)[:,None],832,1).astype(np.float32)
    b=cv2.remap(a,mx,my,cv2.INTER_CUBIC); q=cv2.remap(k,mx,my,cv2.INTER_LINEAR,borderValue=0)[...,None]/255.; q[(rows<0)|(rows>T)]=0
    Image.fromarray((b*q+np.array(G)*(1-q)).astype(np.uint8)).save(f'start/stand-{n}.png')
b=Image.new('RGB',(1248,1104)); [b.paste(Image.open(f'start/stand-{n}.png').resize((624,1104)),(i*624,0)) for i,n in enumerate(('eva','mor'))]; b.save('../cards-redraw-2026-12-29/last.png')
