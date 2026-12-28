# still.py <out.jpg> <px per m> <frames.bin:frame:x:z:w:h> ... : single pictures of the live fire on one core, without a browser (np1.py holds the same formulas as Blaze.shader)
import struct,sys,math,json,os; import numpy as np; from PIL import Image
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); import still_paint as np1
from still_paint import *
LOOK=2
def Fume(x,y,seed,t,power):
    qx=x;qy=y*2-1;thin=np.clip(1-power,0,1);sw=N(qx*1.6+seed,qy*1.6+seed*1.7-t*.5)-.5;qx=qx+sw*.22;qy=qy-sw*.16;d=-np.ones_like(x);lit=0*x;a=seed*2.4+t*.25
    for i in range(5):
        own=H(np.float64(i+1.7),np.floor(seed*7)+3);far=0 if i==0 else .26+.12*own;r=.58 if i==0 else .36+.14*own;cx=qx-np.cos(a+i*1.57)*far;cy=qy-np.sin(a+i*1.57)*far
        e=r-np.hypot(cx,cy);h=np.clip(.5+.5*(e-d)/.2,0,1);lit=le(lit,(cx*-.22+cy*.86)/r,h);d=le(d,e,h)+.2*h*(1-h)
    c=ss(0,.50+.24*thin,d)*ss(-1.0+.7*thin,-.1+.5*thin,qy)*min(1,power*1.25)*.78; k=ss(-.6,.95,lit*.75+qy*.35)[...,None]; return le(np.array([.03,.024,.026]),np.array([.15,.126,.122]),k)*c[...,None],c
BG=np.asarray(Image.open('Logs/look/floor-full.png').convert('RGB'))/255.; BG=BG**2.2
S,C=math.sin(math.radians(44)),math.cos(math.radians(44))
def frames(p):
    d=open(p,'rb').read(); n,fps=struct.unpack_from('<ii',d); q=8; out=[]
    for f in range(n):
        s=[]
        for k in range(2):
            a,b=struct.unpack_from('<ii',d,q); q+=8; v=np.frombuffer(d,'<f4',a*13,q).reshape(-1,13).astype(float); q+=a*52; t=np.frombuffer(d,'<u2',b,q).reshape(-1,3); q+=b*2; s.append((v,t))
        out.append(s)
    return out,json.load(open(p+'.json')) if os.path.exists(p+'.json') else None
def one(path,f,cx,cz,W,Hh,px,cache={},bright=1.):
    if path not in cache: cache[path]=frames(path)
    fr_,limbs=cache[path]; old='F0' in path; np1.LOOK=1 if 'F1' in path else 3 if 'F3' in path else 2; ball,tail=(np1.Ball0,np1.Tail0) if old else (np1.Ball,np1.Tail); (v0,t0),(v,t)=fr_[f]; T=20+f/30.
    w,h=int(W*px),int(Hh*px); img=np.array(Image.fromarray((BG**(1/2.2)*255).astype('uint8')).crop((760,420,760+int(w*.75),420+int(h*.75))).resize((w,h)))/255.; img=img**2.2*bright; dep=np.full((h,w),1e9)
    sx=lambda p:(p[...,0]-cx+W/2)*px; sy=lambda p:h-((p[...,1]*C+p[...,2]*S)-cz)*px; sd=lambda p:-p[...,1]*S+p[...,2]*C
    yy,xx=np.mgrid[0:h,0:w]+.5
    for l in (limbs[f] if limbs else []):
        a,b,r,m=np.array(l[:3]),np.array(l[3:6]),l[6],l[7]; col=np.array([(.75,.42,.30),(.95,.10,.75),(.22,.24,.36)][m])
        for u in np.linspace(0,1,14 if np.abs(b-a).max()>.01 else 1):
            p=a+(b-a)*u; X,Y,D=sx(p),sy(p),sd(p); R=r*px; x0,x1,y0,y1=[int(max(0,min(q,z))) for q,z in ((X-R,w),(X+R+1,w),(Y-R,h),(Y+R+1,h))]
            if x1<=x0 or y1<=y0: continue
            dx,dy=(xx[y0:y1,x0:x1]-X)/R,(yy[y0:y1,x0:x1]-Y)/R; z=1-dx*dx-dy*dy; in_=z>0; z=np.sqrt(np.maximum(z,0)); dd=D-z*r; ok=in_&(dd<dep[y0:y1,x0:x1]); sh=(.45+.55*(np.clip(.3*dx-.7*dy+.6*z,0,1)>.45))[...,None]
            img[y0:y1,x0:x1][ok]=(col*sh)[ok]; dep[y0:y1,x0:x1][ok]=dd[ok]
    P=v[:,:3]; X,Y,D=sx(P),sy(P),sd(P); # triangles in their order, neighbours of the same square or band share a kind
    for tri in t:
        q=v[tri]; x,y=X[tri],Y[tri]; kind=int(round(q[0,6])); ar=(x[1]-x[0])*(y[2]-y[0])-(x[2]-x[0])*(y[1]-y[0])
        if abs(ar)<1e-6: continue
        x0,x1,y0,y1=int(max(0,x.min())),int(min(w,x.max()+1)),int(max(0,y.min())),int(min(h,y.max()+1))
        if x1<=x0 or y1<=y0: continue
        gx,gy=xx[y0:y1,x0:x1],yy[y0:y1,x0:x1]; b1=((gx-x[0])*(y[2]-y[0])-(x[2]-x[0])*(gy-y[0]))/ar; b2=((x[1]-x[0])*(gy-y[0])-(gx-x[0])*(y[1]-y[0]))/ar; b0=1-b1-b2; m=(b0>=0)&(b1>=0)&(b2>=0)
        if not m.any(): continue
        I=lambda c:(b0*q[0,c]+b1*q[1,c]+b2*q[2,c])[m]; ux,uy=I(3),I(4); push=q[0,5]; seed=q[0,7]; rate=q[0,8]; power=q[0,9]; hol=q[0,10]; z=(b0*D[tri[0]]+b1*D[tri[1]]+b2*D[tri[2]])[m]+push
        if kind==5:
            far=np.floor(hol)/64; a=(hol%1-.01)/.98*6.28318; c,al=ball(ux,uy,seed,T,rate,far,(math.cos(a),math.sin(a))); c=c*al[...,None]
        elif kind==6: c,al=tail(ux,uy,seed,T,hol)
        elif kind==3: c,al=Fume(ux,uy,seed,T,power); power=1
        elif kind==2: k=np.clip(1-np.hypot(ux,(uy-.5)*2),0,1)**2; c=np.array([1,.34,.035])*k[...,None]; al=k*.1
        elif kind==7: r=np.hypot(ux,uy*2-1); al=ss(1,.4,r)*.6; c=np.array([.016,.012,.013])*al[...,None]+np.array([.9,.2,.01])*(ss(.75,.1,r)*rate*.8)[...,None]
        else: continue
        c=c*power; al=al*power; sub=img[y0:y1,x0:x1]; vis=z<dep[y0:y1,x0:x1][m]; cur=sub[m]; cur=np.where(vis[:,None],cur*(1-al[:,None])+c,cur); sub[m]=cur
    return show(img)
if __name__=='__main__':
    px=float(sys.argv[2]); ims=[]; cols=int(sys.argv[3])
    for a in sys.argv[4:]:
        p,f,cx,cz,W,Hh=a.split(',')[:6]; ims.append(Image.fromarray(one(p,int(f),float(cx),float(cz),float(W),float(Hh),px,bright=float((a+',1').split(',')[6]))))
    w,h=ims[0].size; o=Image.new('RGB',(cols*w,-(-len(ims)//cols)*h))
    for i,im in enumerate(ims): o.paste(im,(i%cols*w,i//cols*h))
    o.save(sys.argv[1],quality=92)
