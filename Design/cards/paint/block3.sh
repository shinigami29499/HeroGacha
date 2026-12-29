#!/bin/bash
# Block 3 on the graphics card: Celestia's moods, fine pictures, skill pictures, then standing drafts, items and the place behind the draw. Part 1 for the lock: block3.sh faces skills fine village. Part 2: block3.sh stands lin2 items
cd /d/AnimeArt; Y=env/Scripts/python.exe; C=HeroGacha/cards-xl
for part in ${@:-faces skills fine}; do case $part in
faces) $Y $C/paint_part.py $C/jobs/faces2.json;;
village) $Y $C/paint_over.py $C/jobs/village.json;;
fine) $Y $C/paint_over.py $C/jobs/block3-fine.json;;
skills) DRAFT=1 $Y $C/paint_style.py $C/jobs/block3-skills.json;;
lin2) DRAFT=1 $Y $C/paint_style.py $C/jobs/lin-skills2.json;;
stands) DRAFT=1 $Y $C/paint_style.py $C/jobs/block3-stands.json;;
finestands) $Y $C/paint_over.py $C/jobs/fine-stands.json;;
owner2) DRAFT=1 $Y $C/paint_style.py $C/jobs/owner2.json;;
owner3) DRAFT=1 $Y $C/paint_style.py $C/jobs/owner3.json;;
owner1) DRAFT=1 $Y $C/paint_style.py $C/jobs/owner1.json;;
items) $Y $C/paint_cards.py $C/jobs/items1.json; $Y $C/paint_cards.py $C/jobs/place1.json;;
esac 2>&1 | grep --line-buffered -i "cards-xl/out\|error"; done; echo done
