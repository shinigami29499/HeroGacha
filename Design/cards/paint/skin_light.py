"""skin_light.py: skin that lies in shade in a skill picture is lifted to the light tone of the card; white dots on the nose go. The lines stay."""
import cv2, numpy as np
from PIL import Image
def lift(src,dst,boxes,dots=(),aim=225,k=.7):
    a=np.asarray(Image.open(src).convert('RGB')).copy()
    for x,y,r in dots:
        m=np.zeros(a.shape[:2],np.uint8); cv2.circle(m,(x,y),r,255,-1); a=cv2.inpaint(a,m,5,cv2.INPAINT_TELEA)
    lab=cv2.cvtColor(a,cv2.COLOR_RGB2LAB).astype(np.float32); L,A,B=lab[...,0],lab[...,1]-128,lab[...,2]-128; z=np.zeros(L.shape,bool)
    for x0,y0,x1,y1 in boxes: z[y0:y1,x0:x1]=True
    core=(z&(L>138)&(L<232)&(A>3.5)&(A<26)&(B>-4)&(B<24)).astype(np.uint8); core=cv2.morphologyEx(core,cv2.MORPH_OPEN,np.ones((3,3),np.uint8)); m=cv2.GaussianBlur(core.astype(np.float32),(0,0),1.2); tone=np.median(L[core>0]); up=max(0,aim-tone)*k
    print(dst,'skin',tone,'up',round(float(up),1),int(core.sum())); lab[...,0]=np.clip(L+m*np.minimum(up,np.maximum(0,244-L)),0,255); lab[...,1]+=m*(9-A)*.35; lab[...,2]+=m*(8-B)*.35
    Image.fromarray(cv2.cvtColor(np.uint8(np.clip(lab,0,255)),cv2.COLOR_LAB2RGB)).save(dst)
if __name__=='__main__':
    lift('out/fskl1-s50m45-24-draft.png','out/fskl1-ok.png',[(240,190,480,400)],[(345,357,9)]); lift('out/fskl2-s50m45-24-draft.png','out/fskl2-ok.png',[(60,120,760,1024)],[(522,358,9)]); lift('out/fskl3-s50m45-24-draft.png','out/fskl3-ok.png',[(400,250,1000,1024)],[(592,496,9)])
    o=Image.new('RGB',(1640,1090)); [o.paste(Image.open(f'out/fskl{i}-ok.png').resize((544,544),1),((i-1)*548,0)) for i in (1,2,3)]; [o.paste(Image.open(f'out/fskl{i}-s50m45-24-draft.png').resize((544,544),1),((i-1)*548,546)) for i in (1,2,3)]; o.save('../cards-redraw-2026-12-29/last.png')
