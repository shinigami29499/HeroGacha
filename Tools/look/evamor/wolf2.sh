D=$(pwd -W)/Logs/look/spirit; F=$(pwd -W)/Logs/film; W=D:/AnimeArt/HeroGacha/work/handover/wolf/wolf.bin
r() { bash Tools/sim/run.sh lit "$F/morb.bin" "$D/w_$1.bin" "$2" who=mor way=right from=0 most=$3 beast=$W turned=1 2>&1 | grep -v Elapsed | head -4; }
r howls "art howls" 130 & wait
D:/AnimeArt/env/Scripts/python.exe Tools/look/spirit.py $D/wolf2 "howls=$D/w_howls.bin,high=5,up=.7,row=4+10+15+19+24+30+40+55" 2>&1 | grep -iE "wrong|error"
D:/AnimeArt/env/Scripts/python.exe -c "
import cv2,numpy as np
i=cv2.imread('Logs/look/spirit/wolf2/sheet.jpg')
[cv2.imwrite(f'Logs/look/fall{k}.jpg',cv2.resize(np.vstack([i[k*560:k*560+560,:2880],i[k*560:k*560+560,2880:]]),None,fx=.6,fy=.6,interpolation=cv2.INTER_AREA)) for k in range(1)]"
