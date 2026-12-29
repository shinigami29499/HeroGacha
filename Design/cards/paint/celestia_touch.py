"""Small hand repairs on Celestia's third and fourth skill: nose dots away, the face of the ultimate out of the shadow."""
import cv2, numpy as np
from PIL import Image, ImageDraw
def load(p): return np.asarray(Image.open(p).convert('RGB')).copy()
def dot(a,x,y,r):
    m=np.zeros(a.shape[:2],np.uint8); cv2.circle(m,(x,y),r,255,-1); return cv2.inpaint(a,m,5,cv2.INPAINT_TELEA)
a=dot(load('out/fskc2-s50m45-24-draft.png'),515,388,11); Image.fromarray(a).save('out/fskc2-ok.png')
a=dot(load('out/fskc3-s50m40-24-draft.png'),625,309,13)
lab=cv2.cvtColor(a,cv2.COLOR_RGB2LAB).astype(np.float32); f=Image.new('L',(1024,1024)); ImageDraw.Draw(f).polygon([(505,190),(735,250),(725,350),(590,425),(515,370),(480,260)],fill=255); f=np.asarray(f)>0
L,A,B=lab[...,0],lab[...,1]-128,lab[...,2]-128; print(lab[330,600],lab[300,560])
m=(f&(L>165)&(L<232)&(A>3)&(A<24)&(B>1)&(B<24)).astype(np.float32); m=cv2.GaussianBlur(m,(0,0),1.3); lab[...,0]=np.clip(L+m*(234-L)*.6,0,255); lab[...,1]-=m*(A-6)*.3; lab[...,2]-=m*(B-8)*.3
a=cv2.cvtColor(np.uint8(np.clip(lab,0,255)),cv2.COLOR_LAB2RGB); Image.fromarray(a).save('out/fskc3-ok.png')
