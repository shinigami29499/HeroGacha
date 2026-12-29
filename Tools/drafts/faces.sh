#!/bin/sh
# faces.sh: Celestia's own build, then face pictures of every hero; one lock for all, memory checked before each start
W=D:/AnimeArt/HeroGacha/work; L=$W/heavy.lock; R=E:/Project/HeroGacha/.claude/worktrees/model-lead-5-df2c8d; O=$W/faces; B=D:/Blender/blender-5.3.1-windows-x64/blender.exe
until mkdir "$L" 2>/dev/null; do sleep 15; done
trap 'rm -f "$L/who.txt"; rmdir "$L"' EXIT
echo "Model lead: faces of the heroes (Blender), about 2 minutes, $(date '+%H:%M:%S')" > "$L/who.txt"
free() { powershell.exe -NoProfile -Command '$m=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory; if($m.AvailableBytes -lt 3GB -or ($m.CommitLimit-$m.CommittedBytes) -lt 3GB){exit 1}'; }
C=$W/celestia-model/card-turn
free || { echo "memory too low"; exit 3; }
:
for h in ${*:-celeste red lielle nashira}; do
  free || { echo "$h: memory too low"; exit 3; }
  mkdir -p $O/$h/out $O/$h/pics
  $B -b --factory-startup --python-exit-code 1 -P $R/Tools/show_form.py -- $R/Tools/make_$h.py $W/lin-model/hero.vrm $O/$h/out $O/$h/pics > $O/$h/log.txt 2>&1; echo "$h $? $(date +%T)"
  grep "Error\|Traceback\|File \"\|FULL JAW\|^FORM\|triangles" $O/$h/log.txt | tail -8
done
