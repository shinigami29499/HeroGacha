#!/bin/sh
# build.sh <folder for the results> <hero> [hero ...]   Builds heroes in Blender and draws them (show_form.py), one after the other in one slot. hero: red, lielle, celeste, nashira.
# Waits, up to three hours, for a free slot, for 6 GB of free memory and for the end of a release build (a who.txt with the word "build").
W=D:/AnimeArt/HeroGacha/work; R=$(cd "$(dirname "$0")/../.." && pwd -W); B=D:/Blender/blender-5.3.1-windows-x64/blender.exe; O=$1; shift; L=
end() { [ -n "$L" ] && rm -f "$L/who.txt" && rmdir "$L"; L=; }
trap end EXIT; trap 'exit 130' INT TERM
free() { powershell.exe -NoProfile -Command '$m=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory; if($m.AvailableBytes -lt 6GB -or ($m.CommitLimit-$m.CommittedBytes) -lt 6GB){exit 1}'; }
for try in $(seq 1 540); do
  if ! grep -qi "build" $W/heavy*.lock/who.txt 2>/dev/null && free; then
    for n in heavy.lock heavy-2.lock heavy-3.lock; do if mkdir "$W/$n" 2>/dev/null; then L=$W/$n; break; fi; done
    [ -n "$L" ] && break
  fi
  sleep 20
done
[ -n "$L" ] || { echo "no slot or memory in three hours"; exit 3; }
echo "Model lead: Blender, $* ($(date '+%F %H:%M:%S'))" > "$L/who.txt"; echo "slot $L $(date +%T)"
for h in "$@"; do
  mkdir -p "$O/$h/out" "$O/$h/pics"
  "$B" -b --factory-startup --python-exit-code 1 -P "$R/Tools/show_form.py" -- "$R/Tools/make_$h.py" "$W/lin-model/hero.vrm" "$O/$h/out" "$O/$h/pics" > "$O/$h/log.txt" 2>&1; echo "$h exit $? $(date +%T)"
  grep "Error\|Traceback\|File \"\|FULL JAW\|^FORM\|^RED\|no bone" "$O/$h/log.txt" | tail -8
done
