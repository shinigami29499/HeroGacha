"""Celestia standing: the shaded skin of face, neck and hands brought to the light skin of her card, then the card's own face laid in with an even skin round it -> out/stand-celestia-ok.png"""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np, cv2, glob
F=Image.open(sorted(glob.glob('out/stand-celestia-fine-4*.png'))[0]).convert('RGB'); C=Image.open('celestia-final.png').convert('RGB'); a=np.asarray(F).astype(float); H,W=a.shape[:2]; y,x=np.mgrid[0:H,0:W]
k,ox,oy=.72,156.7,-30; L=Image.new('RGB',F.size); L.paste(C.resize((round(C.width*k),round(C.height*k)),1),(round(ox)-1,round(oy))); l=np.asarray(L).astype(float)
hsv=cv2.cvtColor(np.uint8(a),cv2.COLOR_RGB2HSV).astype(int); h,s,v=hsv[...,0],hsv[...,1],hsv[...,2]
skin=((h<13)|(h>172))&(s>28)&(s<110)&(v>120)          # brown to rosy, not the gold of the hair (hue over 17)
where=((x-625)**2/105**2+(y-440)**2/130**2<1)|((x>540)&(x<700)&(y>780)&(y<810+20)&(y<840))|((x>930)&(x<1080)&(y>770)&(y<910))|((x>520)&(x<700)&(y>740)&(y<840))
m=cv2.GaussianBlur(cv2.morphologyEx((skin&where).astype('uint8')*255,cv2.MORPH_CLOSE,np.ones((3,3),'uint8')),(0,0),.8)/255.
ref=np.median(a[(m>.9)&(y<470)],0); to=np.median(l[int((700)*k+oy)-6:int(700*k+oy)+6,int(650*k+ox)-14:int(650*k+ox)+14].reshape(-1,3),0); print('shaded',ref.round(),'card',to.round())
neck=(y>468)&(y<540)&(x>560)&(x<700); goal=np.where(neck[...,None],to*np.array((.90,.84,.86)),to); q=np.clip(a/ref,0,1.12); lift=np.clip(goal*np.minimum(q,1.02)**1.0,0,255); a=a*(1-m[...,None])+lift*m[...,None]
P=Image.new('L',F.size); ex,ey=652*k+ox,655*k+oy; ImageDraw.Draw(P).ellipse((ex-86*k,ey-66*k,ex+86*k,ey+72*k),fill=255); p=np.asarray(P.filter(ImageFilter.GaussianBlur(6))).astype(float)[...,None]/255; a=a*(1-p)+l*p
o=Image.fromarray(a.clip(0,255).astype('uint8')); o.save('out/stand-celestia-ok.png'); z=Image.new('RGB',(1500,900)); z.paste(o.crop((430,200,830,700)).resize((720,900),1),(0,0)); z.paste(o.crop((400,640,1140,1000)).resize((770,375),1),(730,0)); z.save('../cards-redraw-2026-12-29/last.png')
