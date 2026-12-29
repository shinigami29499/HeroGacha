"""Evamor standing: draft 42 at the fine size, with faces, bodies and dress straight from the card (sharper) -> start/stand-evamor-fine.png. The stray splinter over Mor's head goes."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np, cv2
W,H=1248,2208; D=Image.open('out/std-evamor-s50m42-24-draft.png').convert('RGB').resize((W,H),1); S=.90*1.5; ox,oy=52*1.5,-152*1.5; z=lambda p:[(x*S+ox,y*S+oy) for x,y in p]
g=np.median(np.asarray(D)[:60].reshape(-1,3),0); ImageDraw.Draw(D).polygon([(300,110),(395,110),(398,196),(382,212),(330,215)],fill=tuple(int(v) for v in g))
ImageDraw.Draw(D).polygon([(384,164),(402,164),(410,196),(396,210),(384,210)],fill=tuple(int(v) for v in g))
A=Image.open('evamor-new.png').convert('RGB'); k=S*850/A.width; C=Image.new('RGB',(W,H)); C.paste(A.resize((round(A.width*k),round(A.height*k)),1),(round(ox),round(oy)))
M=Image.open('cut/evamor-mask.png').resize((round(A.width*k),round(A.height*k)),1); F=Image.new('L',(W,H)); F.paste(M,(round(ox),round(oy)))
P=Image.new('L',(W,H)); ImageDraw.Draw(P).polygon(z([(226,330),(235,292),(300,276),(372,290),(412,300),(424,262),(470,222),(540,214),(600,240),(622,310),(640,440),(620,520),(640,700),(700,900),(690,1080),(600,1110),(500,1120),(380,1080),(240,1030),(216,960),(290,880),(300,760),(140,800),(120,730),(230,700),(236,600),(226,470)]),fill=255)
# only well inside the figure, so that no violet rim of the card's ground comes along
inner=cv2.erode(np.asarray(F),np.ones((7,7),'uint8')); m=np.minimum(np.asarray(P),inner); m=cv2.erode(m,np.ones((5,5),'uint8')); m=Image.fromarray(m).filter(ImageFilter.GaussianBlur(2.5)); D.paste(C,(0,0),m); D.save('start/stand-evamor-fine.png')
o=Image.new('RGB',(1500,1105)); o.paste(D.resize((624,1104),1),(0,0)); o.paste(D.crop((300,30,1000,930)).resize((860,1105),1),(634,0)); o.save('../cards-redraw-2026-12-29/last.png')
