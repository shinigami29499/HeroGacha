"""Last touches on the four fine pictures: no light spot on the nose, no grey patches in Celestia's hair. Writes lin.png, celestia.png, nashira.png, evamor.png, the big originals that mark.py cuts."""
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
def soft(m,r=1.2): return np.asarray(Image.fromarray((m*255).astype('uint8')).filter(ImageFilter.MaxFilter(5)).filter(ImageFilter.GaussianBlur(r)),float)[...,None]/255
def nose(a,x,y,r=16):
    q=a[y-r:y+r,x-r:x+r]; skin=np.median(q.reshape(-1,3),0); w=(q-skin).min(2)>6; k=soft(w); q[:]=q*(1-k)+skin*k; print('spot',int(w.sum()))
for n,f in (('lin','lin-fine-40-24'),('nashira','nashira-fine-40-24'),('celestia','celestia-fine2-33-24'),('evamor','evamor-fine-33-24')):
    if not os.path.exists(f'out/{f}.png'): print(n,'not painted yet'); continue
    a=np.asarray(Image.open(f'out/{f}.png').convert('RGB')).astype(float).copy()
    if n=='lin': nose(a,635,650)
    if n=='nashira': nose(a,614,650,20); a=np.pad(a,((0,0),(24,24),(0,0)),'edge')
    if n=='celestia':
        m=Image.new('L',(a.shape[1],a.shape[0])); d=ImageDraw.Draw(m); d.polygon([(690,365),(730,385),(768,440),(782,560),(760,560),(735,470),(700,410)],fill=255); d.ellipse((600,475,622,508),fill=255); d.polygon([(476,500),(492,440),(500,440),(488,560),(474,560)],fill=255); d.polygon([(555,395),(585,395),(585,415),(545,420)],fill=255)
        L=a.mean(2); w=(np.asarray(m)>0)&((a.max(2)-a.min(2))<34)&(L>120)&(L<215); k=soft(w); a=a*(1-k)+(L[...,None]/190*np.array([222,196,118.]))*k; print('grey',int(w.sum()))
        a=np.pad(a,((0,0),(24,24),(0,0)),'edge')          # 24 more on each side: the card is a hair wider than the painting
    if n=='evamor':
        a[:,1100:]=np.asarray(Image.fromarray(a[:,1060:1090].mean(1,keepdims=True).astype('uint8')).filter(ImageFilter.GaussianBlur(20)),float)          # the ground at the right rim
        for x,y,r in ((210,836,9),(214,860,9),(92,1165,14)):          # finger rings nobody asked for
            q=a[y-r:y+r,x-r:x+r]; skin=np.median(a[y-26:y+26,x-26:x+26][(lambda v:(v[...,0]-v[...,2]>14)&(v.mean(2)>150))(a[y-26:y+26,x-26:x+26])],0); w=(q[...,2]>q[...,0]-6)|(q.mean(2)<110); w&=np.hypot(*np.mgrid[-r:r,-r:r])<r; k=soft(w,.8); q[:]=q*(1-k)+skin*k
        o=Image.fromarray(a.clip(0,255).astype('uint8')); d=ImageDraw.Draw(o); d.ellipse((268,760,292,775),fill=tuple(int(v) for v in np.median(a[776:784,272:290].reshape(-1,3),0))); B=o.crop((250,740,310,790)).resize((480,400),1); d=ImageDraw.Draw(B); d.arc((110,120,330,235),25,125,fill=(96,62,66),width=11); o.paste(B.resize((60,50),1),(250,740)); a=np.asarray(o).astype(float)          # Mor's faint smile
    Image.fromarray(a.clip(0,255).astype('uint8')).save(f'{n}.png'); print(n)
