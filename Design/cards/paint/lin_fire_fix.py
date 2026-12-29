"""Lin, first draft with fire -> start of the fine pass: stronger fire over both fists (from the starting picture), no white spot on the nose, hair a little redder."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np, cv2
a=np.asarray(Image.open('out/sty-linf-s50m45-24-draft.png').convert('RGB')).astype(np.float32); s=np.asarray(Image.open('start/lin-fire.png').convert('RGB')).astype(np.float32); H,W=a.shape[:2]
m=Image.new('L',(W,H)); d=ImageDraw.Draw(m); d.ellipse((60,650,290,910),fill=255); d.ellipse((670,720,860,985),fill=255); k=np.asarray(m.filter(ImageFilter.GaussianBlur(26)),np.float32)[...,None]/255
fire=np.clip((s[...,:1]-190)/50,0,1)*np.clip((s[...,:1]-s[...,2:]-95)/40,0,1); a=a*(1-k*fire)+np.maximum(a,s)*k*fire
# nose
q=a[424:450,392:410]; w=(q.min(2)>225).astype(np.float32); w=cv2.GaussianBlur(cv2.dilate(w,np.ones((5,5))),(0,0),1)[...,None]; a[424:450,392:410]=q*(1-w)+np.array([240,192,168])*w
# hair
h=cv2.cvtColor(np.clip(a,0,255).astype(np.uint8),cv2.COLOR_RGB2HSV).astype(np.float32); z=Image.new('L',(W,H)); ImageDraw.Draw(z).polygon([(262,430),(330,260),(430,225),(560,270),(832,430),(832,620),(700,600),(560,480),(500,560),(300,540)],fill=255); z=np.asarray(z.filter(ImageFilter.GaussianBlur(4)),np.float32)/255
t=z*((h[...,0]<9)|(h[...,0]>172))*np.clip((h[...,1]-140)/30,0,1)*(np.abs(a-np.array([190,102,88])).max(2)>16); h[...,1]=np.clip(h[...,1]*(1+.14*t),0,255); h[...,2]=np.clip(h[...,2]*(1+.10*t),0,255); h[...,0]=np.where((t>.3)&(h[...,0]>3)&(h[...,0]<9),h[...,0]-1.5,h[...,0]); a=cv2.cvtColor(h.astype(np.uint8),cv2.COLOR_HSV2RGB)
Image.fromarray(a).resize((1248,2208),1).save('start/lin-fire-fine.png'); Image.fromarray(a).resize((736,1300),1).save('../cards-redraw-2026-12-29/last.png')
