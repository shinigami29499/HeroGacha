"""Lin standing: the greenish yellow of her eyes turned to the amber of her card -> out/stand-lin-ok.png"""
from PIL import Image; import numpy as np
a=np.asarray(Image.open('out/stand-lin-fine-42-24.png').convert('RGB')).astype(float); y,x=np.mgrid[0:a.shape[0],0:a.shape[1]]; m=np.zeros(a.shape[:2],bool)
for X,Y in ((571,614),(678,607)): m|=((x-(X*.7962+72))**2+(y-(Y*.7962-187.5))**2)<26**2
r,g,b=a[...,0],a[...,1],a[...,2]; k=np.clip((np.minimum(r,g)-b-50)/50,0,1)*m; a[...,1]=g*(1-.15*k); a[...,0]=np.minimum(255,r*(1+.06*k)); Image.fromarray(a.astype('uint8')).save('out/stand-lin-ok.png'); print(int((k>.5).sum()),'points')
