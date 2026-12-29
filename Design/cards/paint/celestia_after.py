"""After Celestia's face was painted: golden shade in the hair instead of brown, no light spot on the nose. celestia_after.py <picture> <out>"""
import sys
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
im=Image.open(sys.argv[1]).convert('RGB'); s=im.width/1248; a=np.asarray(im).astype(float)
L=a.mean(2); r,g,b=a[...,0],a[...,1],a[...,2]; k=np.clip((g-b-14)/14,0,1)*np.clip((204-L)/10,0,1)*np.clip((L-70)/40,0,1)*np.clip((r-g+2)/4,0,1)
k=k[...,None]; a=a*(1-k)+(a*np.array([1.10,1.06,.84])+np.array([10,8,4]))*k
# the spot: whitest patch right above the nose line
x0,y0,x1,y1=[round(v*s) for v in (610,636,664,674)]; q=a[y0:y1,x0:x1]; skin=np.median(q.reshape(-1,3),0); w=(q-skin)[...,2]>7; w=np.asarray(Image.fromarray((w*255).astype('uint8')).filter(ImageFilter.MaxFilter(5)).filter(ImageFilter.GaussianBlur(1)),float)[...,None]/255; q[:]=q*(1-w)+skin*w
Image.fromarray(a.clip(0,255).astype('uint8')).save(sys.argv[2]); print('spot pixels',int((w>.5).sum()))
