D=$(pwd -W)/Logs/look/spirit; F=$(pwd -W)/Logs/film; W=D:/AnimeArt/HeroGacha/work/handover/wolf/wolf.bin
r() { bash Tools/sim/run.sh lit "$F/morb.bin" "$D/w_$1.bin" "$2" who=mor way=right from=0 most=$3 twin=$F/evab.bin beast=$W $4 2>&1 | grep -v Elapsed | head -4; }
r howl "alone skill" 260 & r hunt "art hunts" 130 turned=1 & r chain "attack" 130 turned=1 & wait
D:/AnimeArt/env/Scripts/python.exe Tools/look/spirit.py $D/wolf "howl=$D/w_howl.bin,high=3.4,with=0,up=.7,row=3+7+11+14+18+22+52+60" "hunt=$D/w_hunt.bin,high=4,up=.6,row=2+5+8+11+14+18+24+30" "chain=$D/w_chain.bin,high=3,up=.6,row=3+7+11+15+20+25+30+36" 2>&1 | grep -iE "wrong|error"
D:/AnimeArt/env/Scripts/python.exe -c "
import cv2,numpy as np
i=cv2.imread('Logs/look/spirit/wolf/sheet.jpg');h=i.shape[0]//560
[cv2.imwrite(f'Logs/look/wolf{k}.jpg',cv2.resize(np.vstack([i[k*560:k*560+560,:2880],i[k*560:k*560+560,2880:]]),None,fx=.65,fy=.65,interpolation=cv2.INTER_AREA)) for k in range(h)]"
