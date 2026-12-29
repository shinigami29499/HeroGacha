#!/bin/bash
# Block 2 on the graphics card, first drafts. Run from D:/AnimeArt.
cd /d/AnimeArt; Y=env/Scripts/python.exe; C=HeroGacha/cards-xl
python - <<'P'
import json
a=[]
for n in ('style11','style13','style12'): a+=json.load(open(f'HeroGacha/cards-xl/jobs/{n}.json'))
a+=json.load(open('HeroGacha/cards-xl/jobs/skill1.json')); a+=json.load(open('HeroGacha/cards-xl/jobs/stand3.json')); json.dump(a,open('HeroGacha/cards-xl/jobs/block2.json','w'),indent=1)
P
DRAFT=1 $Y $C/paint_style.py $C/jobs/block2.json 2>&1 | grep -v Warn
