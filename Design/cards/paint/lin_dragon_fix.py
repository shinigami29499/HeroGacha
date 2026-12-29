"""Lin's dragon skill: the ragged ribbon at the end of the braid becomes quiet ground, the dot on the nose goes."""
import cv2, numpy as np
from PIL import Image, ImageDraw
a=np.asarray(Image.open('out/fskn3-s50m52-24-draft.png').convert('RGB')).copy(); m=np.zeros((1024,1024),np.uint8); cv2.circle(m,(285,602),11,255,-1); a=cv2.inpaint(a,m,5,cv2.INPAINT_TELEA)
P=Image.new('L',(1024,1024)); ImageDraw.Draw(P).polygon([(806,748),(826,738),(870,738),(905,790),(985,860),(985,935),(940,1024),(905,1024),(860,930),(800,935),(765,930),(800,860),(800,800)],fill=255); k=np.asarray(P)>0
far=cv2.dilate(k.astype(np.uint8),np.ones((31,31)))>0; g=(~far); g[:, :700]=False; g[:700]=False; y,x=np.mgrid[0:1024,0:1024]; A=np.stack([x[g],y[g],x[g]*y[g]/1024,np.ones(g.sum())],1).astype(np.float64); o=a.astype(np.float32).copy()
for c in range(3): v=a[...,c][g].astype(float); ok=np.abs(v-np.median(v))<16; w,*_=np.linalg.lstsq(A[ok],v[ok],rcond=None); f=w[0]*x+w[1]*y+w[2]*x*y/1024+w[3]; q=cv2.GaussianBlur(k.astype(np.float32),(0,0),2.5); o[...,c]=o[...,c]*(1-q)+f*q
Image.fromarray(o.clip(0,255).astype('uint8')).save('out/fskn3-ok.png'); Image.fromarray(o.clip(0,255).astype('uint8')).resize((820,820),1).save('../cards-redraw-2026-12-29/last.png')
