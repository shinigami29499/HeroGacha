"""Lielle standing: draft 45 with the boots of draft 55, no skin-coloured spots on the light stocking -> start/stand-lielle-fine.png"""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
A=Image.open('out/std-lie-s50m45-24-draft.png').convert('RGB'); B=Image.open('out/std-lie-s50m55-24-draft.png').convert('RGB'); W,H=A.size; k=H/1300
m=Image.new('L',(W,H)); ImageDraw.Draw(m).rectangle((280*k,1092*k,480*k,1262*k),fill=255); A.paste(B,(0,0),m.filter(ImageFilter.GaussianBlur(3)))
a=np.asarray(A).astype(float); z=Image.new('L',(W,H)); ImageDraw.Draw(z).polygon([(x*k,y*k) for x,y in [(388,690),(462,700),(455,790),(388,790)]],fill=255); w=(np.asarray(z)>0)&(a[...,0]-a[...,2]>-4)&(a.min(2)>150); w=np.asarray(Image.fromarray((w*255).astype('uint8')).filter(ImageFilter.MaxFilter(5)).filter(ImageFilter.GaussianBlur(1)),float)[...,None]/255; a=a*(1-w)+np.array([232,241,248])*w
Image.fromarray(a.astype('uint8')).resize((1248,2208),1).save('start/stand-lielle-fine.png')
