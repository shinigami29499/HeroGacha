"""Evamor's starting picture from the two sisters painted singly: Eva's head on the mark, her arm out before Mor, who stands behind her shoulder with a finger at her smile. 960 x 1344 as in start.py."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
W,H=960,1344
g=np.linspace(0,1,H)[:,None,None]; c=(np.array([206,203,214])*(1-g)+np.array([184,180,196])*g)*np.ones((H,W,1)); C=Image.fromarray(c.astype('uint8')).convert('RGBA')
def ribbon(pts,wide,col,seed=0):
    """a tapering ribbon along a smooth line"""
    t=np.linspace(0,1,240); k=np.linspace(0,1,len(pts)); f=np.polyfit(k,np.array(pts,float),min(len(pts)-1,4)); q=np.stack([np.polyval(f[:,i],t) for i in (0,1)],1)
    d=np.gradient(q,axis=0); n=np.stack([-d[:,1],d[:,0]],1)/np.hypot(*d.T)[:,None]; w=(wide*np.sin(np.pi*t)**.7*(1+.25*np.sin(t*17+seed)))[:,None]
    L=Image.new('RGBA',(W*2,H*2)); ImageDraw.Draw(L).polygon([tuple(p*2) for p in np.concatenate([q+n*w,(q-n*w)[::-1]])],fill=col); C.alpha_composite(L.resize((W,H),1))
def put(p,eye,head,to,h):
    s=h/head; p=p.convert('RGBa').resize((round(p.width*s),round(p.height*s)),3).convert('RGBA'); L=Image.new('RGBA',(W,H)); L.paste(p,(round(to[0]-eye[0]*s),round(to[1]-eye[1]*s))); C.alpha_composite(L)
def darken(p,poly,by,least=0):
    m=Image.new('L',p.size); ImageDraw.Draw(m).polygon(poly,fill=255); m=np.asarray(m.filter(ImageFilter.GaussianBlur(1)),float)[...,None]/255; a=np.asarray(p).astype(float); a[...,:3]*=1-m*(1-np.array(by)); return Image.fromarray(a.astype('uint8'),'RGBA')
eva=Image.open('cut/eva26.png')
eva=darken(eva,[(392,300),(420,287),(470,296),(530,287),(549,306),(540,335),(520,372),(480,342),(400,344),(389,326)],(.36,.33,.34))      # her dress is black: the bodice
eva=darken(eva,[(412,535),(480,600),(505,650),(560,700),(640,760),(700,850),(840,900),(870,1040),(700,1230),(690,1120),(580,1090),(500,1090),(270,1180),(270,1240),(90,1100),(110,960),(170,850),(230,700),(300,690),(330,600)],(.55,.5,.5))
import sys
if len(sys.argv)>1:
    ribbon([(960,150),(820,300),(760,560),(860,800),(960,900)],20,(238,244,250,255)); ribbon([(700,60),(850,200),(905,420),(850,640)],9,(240,246,252,255),3)
    ribbon([(0,120),(120,60),(330,90),(420,190)],16,(44,38,46,255)); ribbon([(20,60),(200,20),(380,60)],7,(56,48,58,255),2)
put(Image.open('cut/mor26.png'),(478,143),188,(232,290),212); put(eva,(467,136),168,(480,405),238)
C.convert('RGB').save('start/evamor%s.png'%('-signs' if len(sys.argv)>1 else '2')); C.convert('RGB').crop((80,80,880,1200)).save('../cards-redraw-2026-12-29/last.png')
