#!/bin/bash
# Block 3 on the graphics card: Celestia's moods, fine pictures, skill pictures, then standing drafts, items and the place behind the draw. Each part can be called alone: block3.sh faces|fine|style|items
cd /d/AnimeArt; Y=env/Scripts/python.exe; C=HeroGacha/cards-xl
for part in ${@:-faces style fine items}; do case $part in
faces) $Y $C/paint_part.py $C/jobs/faces2.json;;
fine) $Y $C/paint_over.py $C/jobs/block3-fine.json;;
style) DRAFT=1 $Y $C/paint_style.py $C/jobs/block3-style.json;;
items) $Y $C/paint_cards.py $C/jobs/items1.json; $Y $C/paint_cards.py $C/jobs/place1.json;;
esac 2>&1 | grep --line-buffered -i "cards-xl/out\|error"; done; echo done
