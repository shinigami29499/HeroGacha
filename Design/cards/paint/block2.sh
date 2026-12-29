#!/bin/bash
# Block 2 on the graphics card, first drafts. Run from D:/AnimeArt.
cd /d/AnimeArt; Y=env/Scripts/python.exe; C=HeroGacha/cards-xl
python - <<'P'
import json
a=[]
skills=json.load(open('HeroGacha/cards-xl/jobs/skill1.json'))
for n in ('style11','style13','style12'): a+=json.load(open(f'HeroGacha/cards-xl/jobs/{n}.json'))
a+=[dict(j,seeds=[24]) for j in skills]+[dict(j,seeds=[31]) for j in skills]; a+=json.load(open('HeroGacha/cards-xl/jobs/stand3.json')); json.dump(a,open('HeroGacha/cards-xl/jobs/block2.json','w'),indent=1)
P
# the parts of the finished cards first (Celestia's rim, small faces), then the drafts
$Y $C/paint_part.py $C/jobs/rim-celestia.json 2>&1 | grep cards-xl
$Y $C/paint_part.py $C/jobs/faces1.json 2>&1 | grep cards-xl
DRAFT=1 $Y $C/paint_style.py $C/jobs/block2.json 2>&1 | grep -i "cards-xl\|error"
echo done
