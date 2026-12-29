"""cut_figure.py <picture> <out> [least size of a gap]: a standing figure off its plain ground, whatever colours the hero wears. Only what has the colour of the ground there is ground; one row of pixels at its edge is mixed, and the share of the ground is taken out of it.
Beside it <out>-edge.png: on dark and on light, with four enlarged places of the edge."""
import sys, pathlib, cv2, numpy as np
from PIL import Image
src,out=sys.argv[1:3]; least=int(sys.argv[3]) if len(sys.argv)>3 else 14
p=np.asarray(Image.open(src).convert('RGB'),np.float32); H,W=p.shape[:2]
ref=np.median(np.concatenate([p[:40].reshape(-1,3),p[:,:12].reshape(-1,3)]),0)
def spread(m,s=40):          # the ground colour of the place, also under the figure
    z=4; w=cv2.resize(m.astype(np.float32),(W//z,H//z),interpolation=cv2.INTER_AREA); q=cv2.resize(p*m[...,None],(W//z,H//z),interpolation=cv2.INTER_AREA); f=lambda v:cv2.GaussianBlur(v,(0,0),s/z*2)+1e-4*cv2.blur(v,(161,161)); return cv2.resize(f(q)/np.maximum(f(w),1e-6)[...,None],(W,H))
m=np.abs(p-ref).max(2)<26; m&=(p[...,1]-p[...,0]>ref[1]-ref[0]-24)&(p[...,1]-p[...,2]>(ref[1]-ref[2])*.35); B=spread(cv2.erode(m.astype(np.uint8),np.ones((3,3)))>0)
d=np.linalg.norm(p-B,axis=2); g=(d<13)&(p[...,1]-p[...,2]>(B[...,1]-B[...,2])*.4); g|=(p[...,1]-np.maximum(p[...,0],p[...,2])>(ref[1]-max(ref[0],ref[2]))*.7)&(d<42);          # also ground in shade or glow, as between the legs
c,l,s,_=cv2.connectedComponentsWithStats(g.astype(np.uint8),connectivity=4); g=np.isin(l,[i for i in range(1,c) if s[i,4]>=least])
near=(cv2.dilate(g.astype(np.uint8),cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(5,5)))>0)&~g          # two rows round the ground
top=cv2.dilate(d,np.ones((5,5))); a=np.ones((H,W),np.float32); a[near]=np.clip((d[near]-5)/np.maximum(top[near]*.92-5,8),0,1); a[g]=0
c=(p-B*(1-a[...,None]))/np.maximum(a,.12)[...,None]; ink=near&(a>.05)
hue=np.maximum(0,c[...,1]-np.maximum(c[...,0],c[...,2])); c[...,1]=np.where(ink,c[...,1]-hue,c[...,1])          # no green in the edge
n,l,s,_=cv2.connectedComponentsWithStats((a>.15).astype(np.uint8),connectivity=8); big=1+int(np.argmax(s[1:,4])); keep=[i for i in range(1,n) if i==big or (s[i,4]>150 and s[i,0]>0 and s[i,1]>0 and s[i,0]+s[i,2]<W and s[i,1]+s[i,3]<H)]; a*=cv2.dilate(np.isin(l,keep).astype(np.uint8),np.ones((3,3)))          # specks and what hangs at the frame
r=np.dstack([c,a*255]).clip(0,255).astype(np.uint8); im=Image.fromarray(r,'RGBA'); box=im.getbbox(); pad=12; im=im.crop((max(0,box[0]-pad),max(0,box[1]-pad),min(W,box[2]+pad),min(H,box[3]+pad))); im.save(out,optimize=True)
A=np.asarray(im)[...,3]; n,l,s,_=cv2.connectedComponentsWithStats((A>40).astype(np.uint8)); print(out,im.size,'ground taken',round(float(g.mean()),3),'loose bits',n-2,'biggest loose',int(sorted(s[1:,4])[-2]) if n>2 else 0,'touches frame',bool((r[0,:,3]>40).any() or (r[:,0,3]>40).any() or (r[:,-1,3]>40).any()))
both=[]
for t in ((22,22,36),(238,236,230)): b=Image.new('RGBA',im.size,t+(255,)); b.alpha_composite(im); both.append(b.convert('RGB'))
h=1000; w=round(im.width*h/im.height); S=Image.new('RGB',(w*2+4+1000,h)); [S.paste(q.resize((w,h),1),((w+2)*i,0)) for i,q in enumerate(both)]
part=((A>25)&(A<230)).astype(np.float32); k=170; sc=cv2.resize(part,(max(1,im.width//k),max(1,im.height//k)),interpolation=cv2.INTER_AREA); best=np.argsort(sc.ravel())[::-1][:4]
for i,b in enumerate(best):
    y,x=divmod(int(b),sc.shape[1]); x=x*im.width//sc.shape[1]; y=y*im.height//sc.shape[0]; [S.paste(q.crop((x,y,x+k,y+k)).resize((248,248),0),(w*2+6+250*i,j*250)) for j,q in enumerate(both)]
f=(im.width//2-190,20,im.width//2+190,400); [S.paste(q.crop(f).resize((498,498),1),(w*2+6+500*j,502)) for j,q in enumerate(both)]
S.save(str(pathlib.Path(out).with_suffix(''))+'-edge.png')
