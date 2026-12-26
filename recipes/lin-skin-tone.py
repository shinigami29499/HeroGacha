"""tone.py <original 2K> <out png> [strength]: moves the skin of a new card of Lin to the light peach of her main card; hair, cloth, leather and fire stay. Saves 1152 x 2048."""
import sys, numpy as np
from PIL import Image, ImageFilter
step=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def tone(im,k=1.):
    c=np.asarray(im,np.float32)/255; mx,mn=c.max(-1),c.min(-1); sat=(mx-mn)/np.maximum(mx,.02); d=c[...,0]-c[...,1]
    m=step(.40,.54,c[...,0])*(1-step(.41,.47,sat))*step(.10,.16,d)*step(.68,.80,c[...,2]/np.maximum(c[...,1],.02))*(1-step(.93,1.,c[...,0])*step(.80,.88,c[...,1]))
    m=np.asarray(Image.fromarray((m*255).astype(np.uint8)).filter(ImageFilter.MedianFilter(5)).filter(ImageFilter.GaussianBlur(1.2)),np.float32)/255
    g=np.array([.48,.67,.87],np.float32); up=1-(1-c)*(1-(1-g)*k); m=m[...,None]
    return Image.fromarray((np.clip(c*(1-m)+up*m,0,1)*255+.5).astype(np.uint8)), m
if __name__=='__main__':
    a,_=tone(Image.open(sys.argv[1]).convert('RGB').resize((1152,2048),Image.LANCZOS),float(sys.argv[3]) if len(sys.argv)>3 else 1.); a.save(sys.argv[2],optimize=True)
