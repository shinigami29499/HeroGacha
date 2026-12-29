#!/bin/bash
# After part 1: Lin's dragon skill, Lielle's dodge with ripples (one loading), and Lin's two small faces (needs start/fn-angry.png, fn-soft.png from lin_moods.py).
cd /d/AnimeArt; Y=env/Scripts/python.exe; C=HeroGacha/cards-xl
(DRAFT=1 $Y $C/paint_style.py $C/jobs/lin-skill.json; $Y $C/paint_part.py $C/jobs/lin-faces.json; $Y $C/paint_over.py $C/jobs/village2.json) 2>&1 | grep --line-buffered -i "cards-xl/out\|error"; echo done
