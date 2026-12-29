"""Lielle's dodge: the blade goes into her as into still water. Round ripples instead of the tendrils of the draft."""
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from skill_tools import *
s=Sheet(Image.open('out/fskl0-s50m45-24-draft.png')); C=(548,585); T=np.radians(9)
def ring(a,b,wob=0,seed=0):
    r=np.random.RandomState(seed); p=r.rand(3)*6.28; t=np.linspace(0,2*np.pi,28,endpoint=False); k=1+wob*(np.sin(3*t+p[0])+.6*np.sin(5*t+p[1])); x,y=a*k*np.cos(t),b*k*np.sin(t); return list(zip(C[0]+x*np.cos(T)-y*np.sin(T),C[1]+x*np.sin(T)+y*np.cos(T)))
INK=(70,86,116)
for a,b,c,w in ((322,196,(236,244,250),4),(290,170,(178,208,232),3),(236,134,(236,244,250),3),(204,112,(160,196,226),3),(142,74,(240,247,252),3),(112,54,(140,182,218),3),(52,24,(246,250,253),2)): s.shape(ring(a,b,.018,int(a)),c,INK,w)
# the blade goes in from the left and comes out as light at the right
s.poly([(0,452),(400,536),(470,560),(400,598),(0,560)],(62,70,96),(40,44,64),4); s.poly([(0,452),(400,536),(470,560),(380,556),(0,484)],(92,102,132))
for a,b,x0,x1 in ((60,26,-.9,.9),(150,78,-.6,.7)):
    t=np.linspace(2.4,3.9,12); s.stroke([(C[0]-60+a*np.cos(q),C[1]-20+b*np.sin(q)) for q in t],9,(246,250,253))
for x,y,r in ((250,380,13),(830,420,14),(880,470,8),(800,770,12),(300,770,11),(700,372,9)): s.shape([(x,y-r*1.5),(x+r,y+r*.3),(x,y+r),(x-r,y+r*.3)],(244,249,253),INK,3)
s.done('sk-l0b').save('../cards-redraw-2026-12-29/two.png')
import json
j=json.load(open('jobs/block3-skills.json')); k=dict(next(q for q in j if q['name']=='fskl0')); print(k['prompt']); k.update(name='fskl0b',start='sk-l0b',much=[.48]); k['prompt']=k['prompt'].replace('upper body, ','upper body, concentric ripples, water surface, ripple rings, blade entering water, ',1); k['negative']=k.get('negative','')+', tentacles, tendrils, slime, flames'
l=json.load(open('jobs/lin-skill.json')); l=[q for q in l if q['name']=='fskn3']+[k]; json.dump(l,open('jobs/lin-skill.json','w'),indent=1)
