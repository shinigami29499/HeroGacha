"""Nashira's fine picture -> nashira-new.png: the pale patch on her dress becomes navy cloth with a soft light, 24 px more ground at both sides."""
import cv2, numpy as np
from PIL import Image, ImageDraw
a=np.asarray(Image.open('out/nashira-fine3-38-24.png').convert('RGB')); lab=cv2.cvtColor(a,cv2.COLOR_RGB2LAB).astype(np.float32); L,A,B=lab[...,0],lab[...,1]-128,lab[...,2]-128
z=Image.new('L',(a.shape[1],a.shape[0])); ImageDraw.Draw(z).polygon([(430,745),(560,735),(700,745),(800,860),(800,1010),(420,1010)],fill=255); ImageDraw.Draw(z).polygon([(600,755),(740,755),(760,900),(705,900),(640,835),(600,800)],fill=0); z=np.asarray(z)>0
print('patch',lab[880,500],lab[870,640],'navy',lab[980,480],lab[1060,600])
m=(z&(B>-13)&(A>2)&(L>70)&(L<165)).astype(np.uint8); m=cv2.morphologyEx(m,cv2.MORPH_CLOSE,np.ones((3,3),np.uint8)); c,l,s,_=cv2.connectedComponentsWithStats(m); m=np.isin(l,[i for i in range(1,c) if s[i,4]>300]).astype(np.float32); print(int(m.sum())); m=cv2.GaussianBlur(cv2.dilate(m,np.ones((3,3))),(0,0),1.5)
t=np.array([88,137,104],np.float32); lab[...,0]=L*(1-m)+m*(t[0]+(L-118)*.55); lab[...,1]=lab[...,1]*(1-m)+m*t[1]; lab[...,2]=lab[...,2]*(1-m)+m*t[2]
o=cv2.cvtColor(np.uint8(np.clip(lab,0,255)),cv2.COLOR_LAB2RGB); o=np.pad(o,((0,0),(24,24),(0,0)),'edge'); Image.fromarray(o).save('nashira-new.png')
v=Image.new('RGB',(1500,760)); v.paste(Image.fromarray(o[700:1200,360:1010]).resize((980,754),1),(0,0)); v.save('../cards-redraw-2026-12-29/last.png')
