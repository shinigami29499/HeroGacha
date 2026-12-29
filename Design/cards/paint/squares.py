"""squares.py <set> <picture> [quarter=picture ...] : cuts a painted 2 x 2 picture into its four squares -> painted/<name>.png (1024). The seams are looked for near the middle, a thin rim is left out.
squares.py sheet : all painted squares, large and at 90 points -> painted/sheet.jpg"""
import sys, os
import numpy as np
from PIL import Image
os.chdir(os.path.dirname(os.path.abspath(__file__))); os.makedirs('painted',exist_ok=True)
N=dict(lin=['rising','dome','ember','dragon'],celestia=['third','sanctuary','vow','return'],lielle=['water','current','trust','smile'],
 eva1=['breath','arrow','slip','call'],eva2=['step','turned','veil','twinsoul'],wolf=['trail','smoke','night','howl'],angel=['descent','guard','far','wings'],more=['star','fang','steady','aim'])
def seam(a):          # the strongest straight step from one column to the next, near the middle
    d=np.abs(np.diff(a.astype(float).mean(2),axis=1)); s=np.median(d,0)+d.mean(0)*.5; m=a.shape[1]//2; r=a.shape[1]//40; return m-r+int(np.argmax(s[m-r:m+r]))+1
if sys.argv[1]=='sheet':
    row=[r for r in N if any(os.path.exists(f'painted/{n}.png') for n in N[r])]; S=Image.new('RGB',(1600,300*len(row)),(20,22,32))
    for j,r in enumerate(row):
        for i,n in enumerate(N[r]):
            if os.path.exists(f'painted/{n}.png'): q=Image.open(f'painted/{n}.png').convert('RGB'); S.paste(q.resize((294,294),1),(i*400,j*300)); S.paste(q.resize((90,90),1),(i*400+300,j*300))
    S.save('painted/sheet.jpg',quality=93); print(S.size)
else:
    P=[sys.argv[2]]*4
    for a in sys.argv[3:]: k,v=a.split('=',1); P[int(k)]=v
    for i,(n,p) in enumerate(zip(N[sys.argv[1]],P)):
        im=Image.open(p).convert('RGB'); a=np.asarray(im); x=seam(a); y=seam(a.transpose(1,0,2)); e=max(6,im.width//150); W,H=im.size
        b=[(e,e,x-e,y-e),(x+e,e,W-e,y-e),(e,y+e,x-e,H-e),(x+e,y+e,W-e,H-e)][i]; w,h=b[2]-b[0],b[3]-b[1]; s=min(w,h); cx,cy=(b[0]+b[2])/2,(b[1]+b[3])/2
        im.resize((1024,1024),Image.LANCZOS,box=(cx-s/2,cy-s/2,cx+s/2,cy+s/2)).save(f'painted/{n}.png'); print(n,(x,y),s)
