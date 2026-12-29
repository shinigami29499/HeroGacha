"""Puts the three cut-outs into the game (stand_in.py) with eyes and head measured on the card and carried over."""
import subprocess,sys,numpy as np,cv2; from PIL import Image
for hero,cut,full,k,ox,oy,(ex,ey),top,chin in (('evamor','evamor','out/stand-evamor-ok.png',.8854,78,-228,(639.2,614.5),400,720),('lin','lin','out/stand-lin-ok.png',.7962,72,-187.5,(624.5,610.5),363,727),('celeste','celestia','out/stand-celestia-cut.png',.72,156.7,-30,(652.7,619),360,741)):
    c=Image.open(f'cuts/stand-{cut}.png'); F=cv2.cvtColor(np.asarray(Image.open(full).convert('RGB')),cv2.COLOR_RGB2GRAY); a=np.asarray(c); h,w=a.shape[:2]; best=0; X,Y=round(ex*k+ox),round(ey*k+oy)
    q=cv2.cvtColor(a[...,:3],cv2.COLOR_RGB2GRAY); T=F[Y-60:Y+60,X-60:X+60]; r=cv2.matchTemplate(q,T,cv2.TM_CCOEFF_NORMED); _,v,_,p=cv2.minMaxLoc(r); dx,dy=X-60-p[0],Y-60-p[1]; print(hero,'offset',dx,dy,'likeness',round(v,3))
    subprocess.run([sys.executable,'stand_in.py',hero,f'cuts/stand-{cut}.png',str(ex*k+ox-dx),str(ey*k+oy-dy),str(top*k+oy-dy),str(chin*k+oy-dy)],check=True)
