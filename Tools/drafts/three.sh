#!/bin/sh
# three.sh   Lin on the new base, Eva, Mor, the angel, the wolf and the weapons, side by side under one lock, about three minutes; stops if the lock is taken.
W=D:/AnimeArt/HeroGacha/work; L=$W/heavy.lock; R=E:/Project/HeroGacha/.claude/worktrees/model-lead-4; B=D:/Blender/blender-5.3.1-windows-x64/blender.exe; V=E:/Project/HeroGacha/hero.vrm; O=$W/lin-model/form; E=$W/evamor-model
mkdir "$L" 2>/dev/null || { echo "lock taken: $(cat $L/who.txt)"; exit 1; }
echo "model lead: Lin, Eva, Mor, angel and wolf (Blender), three minutes, $(date '+%H:%M:%S')" > "$L/who.txt"; trap 'rm -f "$L/who.txt"; rmdir "$L"' EXIT
( $B -b --factory-startup --python-exit-code 1 -P $R/Tools/show_form.py -- $R/Tools/make_red.py $V $O/new-files $O/new > $O/new.log 2>&1; echo "lin exit $? $(date +%T)" ) &
for w in eva mor angel; do mkdir -p $E/$w/out $E/$w/review; ( $B -b --factory-startup --python-exit-code 1 -P $R/Tools/make_evamor.py -- $V $E/$w/out $E/$w/review $w $1 > $E/$w.log 2>&1; echo "$w exit $? $(date +%T)" ) & done
( $B -b --factory-startup --python-exit-code 1 -P $R/Tools/make_evamor_weapons.py -- $E/weapons > $E/weapons.log 2>&1; echo "weapons exit $? $(date +%T)" ) &
mkdir -p $E/wolf/out $E/wolf/review; ( $B -b --factory-startup --python-exit-code 1 -P $R/Tools/make_wolf.py -- $E/wolf/out $E/wolf/review > $E/wolf.log 2>&1; echo "wolf exit $? $(date +%T)" ) &
wait; grep -h "^FORM\|Error\|line [0-9]" $O/new.log | tail -5; grep "WEAPON\|Error" $E/weapons.log; grep "Error\|Traceback\|line [0-9]\|triangles\|BELOW\|SIZE \|EYES\|CHIN\|no bone" $E/eva.log $E/mor.log $E/angel.log $E/wolf.log | cut -d: -f3- | cut -c1-300 | tail -60
