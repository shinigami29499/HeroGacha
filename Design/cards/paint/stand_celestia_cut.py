"""Celestia: the green leaves behind the lilies become ground, then cut_figure.py does the rest."""
import glob, subprocess, sys, numpy as np, cv2; from PIL import Image
a=np.asarray(Image.open(sorted(glob.glob('out/stand-celestia-face-*.png'))[-1]).convert('RGB')).copy(); i=a.astype(int); ref=np.median(a[:40].reshape(-1,3),0); g=(i[...,1]-i[...,0]>18)&(i[...,1]-i[...,2]>-4)&(i[...,1]<190); g=cv2.dilate(cv2.morphologyEx(g.astype('uint8'),cv2.MORPH_OPEN,np.ones((3,3),'uint8')),np.ones((3,3),'uint8'))>0; g&=np.abs(i-ref).max(2)>14; g&=~((i.max(2)<70)); a[g]=ref; Image.fromarray(a).save('out/stand-celestia-cut.png'); subprocess.run([sys.executable,'cut_figure.py','out/stand-celestia-cut.png','cuts/stand-celestia.png'],check=True)
# the loose pale petal beside the sleeve goes, hair and sleeve stay; the rest of the green goes out of the colours
f='cuts/stand-celestia.png'; a=np.asarray(Image.open(f)).copy(); k=a.shape[0]/980; y,x=np.mgrid[0:a.shape[0],0:a.shape[1]]; i=a[...,:3].astype(int)
from PIL import ImageDraw
z=lambda q:[(u/.8896,v/.8896) for u,v in q]; M=Image.new('L',(a.shape[1],a.shape[0])); ImageDraw.Draw(M).polygon(z([(90,715),(288,690),(287,699),(262,737),(241,772),(222,793),(90,797)]),fill=255); b=np.asarray(M)>0; hair=cv2.dilate((b&(i[...,0]-i[...,2]>40)).astype('uint8'),np.ones((3,3),'uint8'))>0; a[b&~hair,3]=0
A=Image.fromarray(a); ImageDraw.Draw(A).polygon(z([(272,722),(262,737),(241,772),(256,764),(276,736)]),fill=(152,164,192,255)); ImageDraw.Draw(A).line(z([(273,720),(262,737),(241,772),(224,793)]),fill=(62,58,80,255),width=3,joint='curve'); a=np.asarray(A).copy()
n,l,s,_=cv2.connectedComponentsWithStats((a[...,3]>40).astype('uint8')); small=np.isin(l,[j for j in range(1,n) if s[j,4]<400]); a[small,3]=0
m=np.maximum(a[...,0],a[...,2]).astype(int); g=a[...,1].astype(int); a[...,1]=np.where((g>m+4)&(a[...,3]>0),m,g); Image.fromarray(a).save(f)
