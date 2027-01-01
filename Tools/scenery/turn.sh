#!/bin/bash
# turn.sh <folder for the results> <step>... : one unattended, silent Unity turn in this worktree. Steps: "places" (SceneryCheck; "places:far-glade,pale-shore": only these in full, and every chapter), "demo:<place>" (the demo fight there), "perf:<place>:<words>", "touch::<parts of the big check>" on the court, "size:phone" or "size:wide" for the steps after it.
# Through heavy.py: python -I .claude/scripts/heavy.py "environment 152: Unity" -- bash Tools/scenery/turn.sh <folder> places demo:lin-village
# The build is needed every time: the scene in Git has no court in it.
# Commit first: the build of the scene changes files, and at the end what it changed in Assets and ProjectSettings is put back.
H=$(cd "$(dirname "$0")/../.." && pwd); HW=$(cygpath -m "$H"); T=$H/Logs/turn; W=$1; shift; cd "$H" || exit 1; mkdir -p "$T" "$W"; L=$W/run.txt; echo "start $(date +%T)" > "$L"
[ -z "$(git status --porcelain -uno -- Assets ProjectSettings Packages)" ] || { echo "NOT STARTED: commit Assets first" | tee -a "$L"; exit 1; }
copy(){ MSYS_NO_PATHCONV=1 robocopy "$(cygpath -w $1)" "$(cygpath -w $2)" /E /MT:16 /NFL /NDL /NJH /NJS /NP /R:0 /W:0 >/dev/null; }
O=$H/../release-134; [ -d Library ] || { copy $O/Library $H/Library; echo "library copied $(date +%T)" >> "$L"; }
[ -d Assets/Moves ] || copy /e/Project/HeroGacha/Assets/Moves $H/Assets/Moves; [ -d Assets/Generated ] || copy $O/Assets/Generated $H/Assets/Generated
for f in live film touch; do sed "s#/e/Project/HeroGacha/Logs#$H/Logs#; s#Tools/live.sh#$T/live.sh#g" Tools/$f.sh > $T/$f.sh; done
rm -f Logs/live.txt Logs/live-done.txt Logs/demo.txt; : > Logs/editor.log; live(){ bash $T/live.sh "$@"; }
"/c/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Unity.exe" -batchmode -projectPath $HW -buildTarget Android -logFile $HW/Logs/editor.log & p=$!
ready(){ for i in $(seq 30); do live state | grep -q "^state ok\|playing False" && { echo "ready $(date +%T)"; return 0; }; grep -q "error CS\|Scripts have compiler errors\|Aborting batchmode" Logs/editor.log && break; kill -0 $p 2>/dev/null || break; done; echo "NOT READY"; grep "error CS\|Aborting" Logs/editor.log | sort -u | head; return 1; }
stop(){ live stop > /dev/null; for i in $(seq 40); do live state | grep -q "playing False" && break; sleep 1; done; }
if ready >> "$L"; then
  live build 2>&1 | tail -3 >> "$L"; ready >> "$L"; live "glass wide" >> "$L"
  for step in "$@"; do
    IFS=: read -r what place words <<< "$step"; echo "== $step $(date +%T)" >> "$L"; stop; [ $what = size ] || live "place $place" | tail -1 >> "$L"
    case $what in
      size) live "glass $place" >> "$L"; continue;;
      places) bash $T/touch.sh places "$W/places.txt" 1500 >> "$L" 2>&1; cp Logs/demo/place-*.png "$W" 2>/dev/null; grep "^place\|^the \|^after" "$W/places.txt" >> "$L";;
      touch) bash $T/touch.sh "$words" "$W/touch.txt" 1500 >> "$L" 2>&1;;
      demo) rm -rf Logs/demo; bash $T/film.sh 600 demo/end.png demo >> "$L" 2>&1; rm -rf "$W/demo-$place"; cp -r Logs/demo "$W/demo-$place";;
      perf) k="perf-${place:-court}-${words// /-}"; rm -f Logs/perf.txt; live "perf $words" | tail -1 >> "$L"; for i in $(seq 150); do grep -qs -- "--- end" Logs/perf.txt && break; sleep 2; done; cp Logs/perf.txt "$W/$k.txt"; grep "a second\|place: \|^picture, by\|^GPU  \|^draw calls\|^triangles\|^meshes" "$W/$k.txt" >> "$L";;
    esac
  done
  stop; live place > /dev/null; grep -h "Shader error\|Shader warning.*Scene\|Exception\|error CS\|Scenery:" Logs/editor.log | sort | uniq -c | head -20 >> "$L"
fi
live quit 2>&1 | head -1 >> "$L"; for i in $(seq 90); do kill -0 $p 2>/dev/null || break; sleep 1; done
kill -0 $p 2>/dev/null && { echo "Unity did not quit, stopping my own process" >> "$L"; kill $p; sleep 5; }
for f in $(git ls-files --others --exclude-standard -- Assets | grep '\.meta$'); do echo "new: $f" >> "$L"; done
git checkout -q -- Assets ProjectSettings Packages; echo "end $(date +%T)" >> "$L"; cat "$L"
