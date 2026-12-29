"""Celestia, avatar of the spirit of the first dawn (owner, 29 December 2026): only the ground behind her changes, to the light of a first dawn: quiet blue-violet above, gold behind the halo, rose near the horizon, and a few broad soft rays out of the halo. Usage: celestia_dawn.py <in> <out>"""
import sys
from PIL import Image
import numpy as np, cv2
a=np.asarray(Image.open(sys.argv[1]).convert('RGB')).astype(np.float32); H,W=a.shape[:2]
L=cv2.cvtColor(a/255,cv2.COLOR_RGB2LAB); g=cv2.cvtColor((np.median(a[4:60].reshape(-1,3),0)/255).astype(np.float32)[None,None],cv2.COLOR_RGB2LAB)[0,0]; print('ground',g)
d=np.hypot(L[...,1]-g[1],(L[...,2]-g[2])*.8)+.55*np.abs(L[...,0]-g[0]); k=np.clip((17-d)/7,0,1)
m=(k>.4).astype(np.uint8); m=cv2.morphologyEx(m,cv2.MORPH_OPEN,np.ones((5,5),np.uint8)); c,l,s,_=cv2.connectedComponentsWithStats(m,connectivity=4); m=np.isin(l,[i for i in range(1,c) if s[i,4]>900]); soft=cv2.GaussianBlur((cv2.dilate(m.astype(np.uint8),np.ones((5,5),np.uint8))).astype(np.float32),(0,0),1.2)*np.clip(k*1.6,0,1)
y,x=np.mgrid[0:H,0:W].astype(np.float32); cx,cy=653,470; r=np.hypot(x-cx,y-cy); t=y/H
stops=np.array([0,.16,.36,.60,.80,1]); col=np.array([[176,186,216],[214,206,214],[247,226,178],[246,206,170],[236,180,172],[206,160,180]],float)
sky=np.stack([np.interp(t,stops,col[:,i]) for i in range(3)],-1); sun=np.exp(-(r/430)**2)[...,None]; sky=sky*(1-.75*sun)+np.array([255,240,196])*.75*sun
th=np.arctan2(y-cy,x-cx); ray=np.clip(np.cos(th*9+.35)*3-1.2,0,1)*np.clip((r-250)/160,0,1)*np.exp(-r/900); sky=sky+(np.array([255,244,210])-sky)*(ray*.32)[...,None]
lum=(L[...,0]/g[0])[...,None]; out=a*(1-soft[...,None])+(sky*np.clip(lum,.8,1.06))*soft[...,None]
Image.fromarray(out.clip(0,255).astype('uint8')).save(sys.argv[2]); print('share of ground',round(float(soft.mean()),3))
