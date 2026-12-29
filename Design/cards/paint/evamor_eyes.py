"""Gives the sisters their own eye colours back (Mor violet, Eva brown) and puts the picture on the 832 x 1472 canvas of the style painter. evamor_eyes.py <picture> <out>"""
import sys, colorsys
import numpy as np
from PIL import Image
im=Image.open(sys.argv[1]).convert('RGB'); s=im.width/960; a=np.asarray(im).astype(float)
h=np.asarray(im.convert('HSV')).astype(int)
def eyes(box,frm,to,least,gain=(1,1)):
    x0,y0,x1,y1=[round(v*s) for v in box]; q=np.asarray(im.crop((x0,y0,x1,y1)).convert('HSV')).astype(int).copy(); m=(q[...,1]>least)&((q[...,0]-frm+128)%256-128).__abs__().__lt__(26)
    print(box,int(m.sum()),'pixels'); q[...,0]=np.where(m,to,q[...,0]); q[...,1]=np.where(m,np.clip(q[...,1]*gain[0],0,255),q[...,1]); q[...,2]=np.where(m,np.clip(q[...,2]*gain[1],0,255),q[...,2]); im.paste(Image.fromarray(q.astype('uint8'),'HSV').convert('RGB'),(x0,y0))
eyes((168,262,282,322),16,190,100,(1.0,1.05)); eyes((420,395,545,480),182,16,60,(1.1,.95))
im.save(sys.argv[2]); im.crop((round(150*s),round(170*s),round(600*s),round(520*s))).resize((1350,1050),1).save('../cards-redraw-2026-12-29/last.png')
if len(sys.argv)>3:
    k=247/238/s; p=im.resize((round(im.width*k),round(im.height*k)),1); x,y=round(416-480*s*k),round(405-405*s*k); a=np.asarray(p)[max(0,-y):,-x:-x+832]; t=max(0,y); a=np.pad(a,((t,0),(0,0),(0,0)),'edge')[:1472]; a=np.pad(a,((0,1472-a.shape[0]),(0,0),(0,0)),'reflect'); Image.fromarray(a).save(sys.argv[3]); print(a.shape,t)
