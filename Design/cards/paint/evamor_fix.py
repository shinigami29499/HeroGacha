"""Repairs on Evamor before the fine pass: even ground, no blush on Mor's knee."""
import cv2, numpy as np
from PIL import Image, ImageFilter
im=Image.open('out/sty-evp-s45m50-24-draft.png').convert('RGB'); W,H=im.size; a=np.asarray(im).astype(float); b=np.asarray(im.filter(ImageFilter.MedianFilter(5))).astype(float); g=np.array([190,193,207.])
e=np.asarray(im.convert('L').filter(ImageFilter.FIND_EDGES).filter(ImageFilter.MaxFilter(3))).astype(int); like=(e<22)&(np.abs(b-g).max(2)<16); like[:, 740:]|=(b[:,740:].min(2)>165)&(np.arange(H)[:,None]<1472)
c,n,s,_=cv2.connectedComponentsWithStats(like.astype(np.uint8),connectivity=4); bg=like&((s[n,4]>5000)|((s[n,4]>300)&(np.arange(W)[None]>300))); bg=np.asarray(Image.fromarray((bg*255).astype('uint8')).filter(ImageFilter.MaxFilter(5)).filter(ImageFilter.GaussianBlur(1)),float)[...,None]/255
a=a*(1-bg)+g*np.array([1.05,1.045,1.05])*bg
q=a[1170:1290,150:240]; w=((q[...,0]-q[...,2]>2)&(q.mean(2)>200))[...,None]; q[:]=np.where(w,np.array([236,237,243]),q)
o=Image.fromarray(a.clip(0,255).astype('uint8')); o.resize((1248,2208),1).save('start/evamor-fine.png'); o.crop((0,100,832,1265)).resize((1080,1512),1).save('evamor-new-draft.png'); o.crop((0,100,832,1265)).save('../cards-redraw-2026-12-29/last.png')
