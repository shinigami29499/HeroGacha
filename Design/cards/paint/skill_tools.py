"""Drawing helpers for the square starting pictures of the skills (1024 x 1024)."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
K=2
def spline(p,closed=False,n=30):
    p=np.array(p,float); q=np.vstack([p[-1],p,p[:2]]) if closed else np.vstack([2*p[0]-p[1],p,2*p[-1]-p[-2]]); o=[]
    for i in range(1,len(q)-2):
        for t in np.linspace(0,1,n,endpoint=False): a,b,c,e=q[i-1:i+3]; o.append(tuple(.5*(2*b+(c-a)*t+(2*a-5*b+4*c-e)*t*t+(3*b-a-3*c+e)*t**3)))
    return o if closed else o+[tuple(p[-1])]
class Sheet:
    def __init__(s,im): s.b=im.convert('RGB').resize((1024*K,1024*K),1); s.d=ImageDraw.Draw(s.b)
    def z(s,p): return [(x*K,y*K) for x,y in p]
    def poly(s,p,col,ink=None,w=4): p=s.z(p); s.d.polygon(p,fill=col); ink and s.d.line(p+[p[0]],fill=ink,width=round(w*K),joint='curve')
    def shape(s,p,col,ink=None,w=4): s.poly(spline(p,True),col,ink,w)
    def stroke(s,p,w,col):
        q=spline(p); n=len(q)
        for i,(x,y) in enumerate(q): r=w*K/2*(.3+.7*np.sin(np.pi*i/(n-1))); s.d.ellipse((x*K-r,y*K-r,x*K+r,y*K+r),fill=col)
    def petal(s,base,ang,L,wide,col=(250,250,252),shade=(206,214,232),ink=(92,96,128),bend=0):
        """A lily petal from base, ang degrees from straight up."""
        t=np.linspace(0,1,40); half=wide*np.sin(np.pi*t**.8)**.8*(1-t**6); x=bend*t*t; y=-L*t; a=np.radians(ang)
        def f(X,Y): return [(base[0]+u*np.cos(a)-v*np.sin(a),base[1]+u*np.sin(a)+v*np.cos(a)) for u,v in zip(X,Y)]
        l,r,m=f(x-half,y),f(x+half,y),f(x,y); s.poly(l+r[::-1],col,ink); s.poly(m+f(x+half*.96,y)[::-1],shade); s.poly(l+r[::-1],None or col,None) if 0 else None
        s.d.line(s.z(m),fill=ink,width=2*K,joint='curve'); s.d.line(s.z(l+r[::-1]),fill=ink,width=4*K,joint='curve')
    def glow(s,x,y,r,col,k=1):
        m=Image.new('L',s.b.size); ImageDraw.Draw(m).ellipse([(x-r)*K,(y-r)*K,(x+r)*K,(y+r)*K],fill=round(255*k)); s.b=Image.composite(Image.new('RGB',s.b.size,col),s.b,m.resize((256,256)).filter(ImageFilter.GaussianBlur(r/9)).resize(s.b.size)); s.d=ImageDraw.Draw(s.b)
    def star(s,x,y,r,thin,col,ink=None,turn=0):
        p=[]
        for i in range(8): t=np.pi*i/4+turn; q=(r if i%4==0 else r*.7) if i%2==0 else thin; p.append((x+q*np.sin(t),y-q*np.cos(t)))
        s.poly(p,col,ink,2)
    def done(s,name): o=s.b.resize((1024,1024),1); o.save(f'start/{name}.png'); return o
def dawn():
    t=np.linspace(0,1,1024); c=np.array([[186,192,216],[247,226,184],[246,208,174],[236,184,174]],float); a=np.stack([np.interp(t,[0,.4,.72,1],c[:,i]) for i in range(3)],-1)[:,None].repeat(1024,1); return Image.fromarray(a.astype('uint8'))
def cut(pic,ground,k=14,box=None):
    """The figure of a draft on its flat ground: what differs from the ground that is connected with the rim."""
    import cv2
    a=np.asarray(pic.convert('RGB')).astype(int); near=(np.abs(a-np.array(ground)).max(2)<k).astype('uint8'); near=cv2.morphologyEx(near,cv2.MORPH_OPEN,np.ones((3,3),'uint8')); c,l,s,_=cv2.connectedComponentsWithStats(near,connectivity=4); g=np.isin(l,[i for i in range(1,c) if s[i,4]>400]); return Image.fromarray(((~g)*255).astype('uint8')).filter(ImageFilter.GaussianBlur(.8))
