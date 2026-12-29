# sheets.sh <set> ...: renders these sets side by side and cuts them to viewable size
for i in "$@"; do (bash Tools/look/evamor/art.sh $i > Logs/look/art$i.txt 2>&1; D:/AnimeArt/env/Scripts/python.exe -c "
import cv2;i=cv2.imread('Logs/look/spirit/art$i/sheet.jpg');n=round(i.shape[0]/560);m=(n+1)//2
[cv2.imwrite(f'Logs/look/art$i{c}.jpg',cv2.resize(p,None,fx=.55,fy=.55,interpolation=cv2.INTER_AREA)) for c,p in (('a',i[:m*560]),('b',i[m*560:]))]") & done; wait; grep -h "WRONG\|ERROR\|no answer\|rror" Logs/look/art[1234].txt
