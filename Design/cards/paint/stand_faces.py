"""stand_faces.py <hero>: the face of the finished card laid into the finished standing figure (out/stand-<hero>-fine-*.png) -> out/stand-<hero>-ok.png; sheet of the face before and after."""
import sys,glob
from PIL import Image, ImageDraw, ImageFilter
import numpy as np, cv2
H={'evamor':('evamor-new.png',.8854,78,-228,[(468,664,92,60),(806,584,96,62)]),'lin':('lin-new.png',.7962,72,-187.5,[(624,640,98,74)]),'celestia':('celestia-final.png',.72,156.7,-30,[(652,648,104,76)])}
h=sys.argv[1]; f,k,ox,oy,E=H[h]; F=Image.open(sorted(p for p in glob.glob(f'out/stand-{h}-fine-*.png'))[0]).convert('RGB'); C=Image.open(f).convert('RGB'); G=F.copy(); g=np.asarray(F)
L=Image.new('RGB',F.size); r=C.resize((round(C.width*k),round(C.height*k)),1); L.paste(r,(round(ox),round(oy))); l=np.asarray(L)
for x,y,a,b in E:
    x,y,a,b=x*k+ox,y*k+oy,a*k,b*k; B=(int(x-a-14),int(y-b-14),int(x+a+14),int(y+b+14))
    p=l[B[1]:B[3],B[0]:B[2]].astype('uint8'); best=None          # the fine pass may have moved the face by some points: find the best place
    e=lambda im:cv2.cvtColor(im,cv2.COLOR_RGB2GRAY); W=e(np.ascontiguousarray(g[B[1]-24:B[3]+24,B[0]-24:B[2]+24])); q=cv2.matchTemplate(W,e(np.ascontiguousarray(p)),cv2.TM_CCOEFF_NORMED); _,v,_,m=cv2.minMaxLoc(q); dx,dy=m[0]-24,m[1]-24; print(h,'moved',dx,dy,'likeness',round(v,2))
    M=Image.new('L',F.size); ImageDraw.Draw(M).ellipse((x-a+dx,y-b+dy,x+a+dx,y+b+dy),fill=255); T=Image.new('RGB',F.size); T.paste(L,(dx,dy)); G.paste(T,(0,0),M.filter(ImageFilter.GaussianBlur(7)))
G.save(f'out/stand-{h}-ok.png'); x0=int(min((x-a)*k+ox for x,y,a,b in E)-60); x1=int(max((x+a)*k+ox for x,y,a,b in E)+60); y0=int(min((y-b)*k+oy for x,y,a,b in E)-90); y1=int(max((y+b)*k+oy for x,y,a,b in E)+90); s=700/(x1-x0); o=Image.new('RGB',(1410,int((y1-y0)*s))); [o.paste(i.crop((x0,y0,x1,y1)).resize((700,o.height),1),(j*710,0)) for j,i in enumerate((F,G))]; o.save(f'cuts/face-{h}.png')
