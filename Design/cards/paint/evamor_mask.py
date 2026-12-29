import numpy as np, cv2
from PIL import Image
A=Image.open('evamor-new.png').convert('RGB'); a=np.asarray(A); lab=cv2.cvtColor(a,cv2.COLOR_RGB2LAB).astype(int)
ref=np.median(lab[:30].reshape(-1,3),0); d=np.abs(lab-ref); near=((d[...,1:].max(2)<8)&(d[...,0]<22)).astype('uint8'); near=cv2.morphologyEx(near,cv2.MORPH_OPEN,np.ones((5,5),'uint8')); c,l,s,_=cv2.connectedComponentsWithStats(near,connectivity=4); g=np.isin(l,[i for i in range(1,c) if s[i,4]>1500]); m=np.uint8(~g)*255; Image.fromarray(m).save('cut/evamor-mask.png')
o=Image.new('RGB',A.size,(78,168,120)); o.paste(A,(0,0),Image.fromarray(m)); s=Image.new('RGB',(1700,1448)); s.paste(A.resize((850,1448),1),(0,0)); s.paste(o.resize((850,1448),1),(850,0)); s.save('../cards-redraw-2026-12-29/two.png')
