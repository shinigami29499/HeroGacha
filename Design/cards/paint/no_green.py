"""no_green.py <cut-out> ...: takes the rest of the green ground out of the colours of a cut-out (heroes without green only)."""
import sys, numpy as np; from PIL import Image
for f in sys.argv[1:]:
    a=np.asarray(Image.open(f).convert('RGBA')).copy(); m=np.maximum(a[...,0],a[...,2]).astype(int); g=a[...,1].astype(int); n=(g>m+8)&(a[...,3]>0); a[...,1]=np.where(n,m,g); Image.fromarray(a).save(f); print(f,int(n.sum()),'points')
