"""Celestia's hair in the healing skill back to the blonde of her card: only the grey-green tones of the hair turn, the lines, skin and clothes stay."""
import cv2, numpy as np
from PIL import Image, ImageFilter
a=np.asarray(Image.open('out/fskc0-s50m40-24-draft.png').convert('RGB')); lab=cv2.cvtColor(a,cv2.COLOR_RGB2LAB).astype(np.float32); L,A,B=lab[...,0],lab[...,1]-128,lab[...,2]-128
from PIL import ImageDraw
P=Image.new('L',(1024,1024)); d=ImageDraw.Draw(P); d.polygon([(640,120),(700,40),(820,0),(960,60),(1024,180),(1024,1000),(985,985),(930,860),(880,700),(830,520),(800,380),(740,440),(690,560),(560,770),(600,620),(680,400),(690,200)],fill=255); inside=np.asarray(P)>0
y,x=np.mgrid[0:1024,0:1024]; low=(y>620)&(x>860)
hair=(inside&(L>70)&(((A<1)&(B>3)&(B<34))|(low&(A<4)&(B>-9)&(L>150)&(L<238)))).astype(np.uint8)
c,l,s,_=cv2.connectedComponentsWithStats(cv2.morphologyEx(hair,cv2.MORPH_CLOSE,np.ones((3,3),np.uint8)),connectivity=4); keep=[i for i in range(1,c) if s[i,4]>250]; m=np.isin(l,keep).astype(np.float32); Image.fromarray(np.uint8(m*255)).save('../cards-redraw-2026-12-29/mask.png')
m=cv2.GaussianBlur(m,(0,0),1.2)
lab[...,1]+=m*4; lab[...,2]+=m*(np.clip(26-np.maximum(0,L-205)*.35,6,26)+np.clip(12-B,0,14)*low); lab[...,0]=np.clip(L+m*6,0,255)
f=np.asarray(Image.new('L',(1024,1024))).copy(); q=Image.fromarray(f); ImageDraw.Draw(q).polygon([(560,140),(690,50),(760,60),(650,250),(600,420),(560,640),(470,640),(500,330)],fill=255); q=(np.asarray(q)>0)&(L>236)&(np.abs(A)<5)&(np.abs(B)<7); q=cv2.GaussianBlur(q.astype(np.float32),(0,0),1.2); lab[...,2]+=q*13; lab[...,0]-=q*3      # the light side of the hair: cream, not white
o=cv2.cvtColor(np.uint8(np.clip(lab,0,255)),cv2.COLOR_LAB2RGB); Image.fromarray(o).save('out/fskc0-warm.png')
w=Image.new('RGB',(1500,750)); w.paste(Image.fromarray(o).resize((750,750),1),(0,0)); w.paste(Image.open('../cards-redraw-2026-12-29/mask.png').resize((750,750)),(750,0)); w.save('../cards-redraw-2026-12-29/two.png')
