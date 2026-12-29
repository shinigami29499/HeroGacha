# trial.sh <folder> <sim.exe> <jobs file>: whole fights on AUTO in parts of 12; a line of the jobs file: name|variables|chapter from 0|level|fights. One at a time while a release builds, else four; each part waits for 4 GB of free memory; a part that is done is not run again
F=$1; S=$2; mkdir -p "$F"; export RAW=1
free(){ powershell -NoProfile -Command "[int]((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1024)"; }
while IFS='|' read -r name vars ch lv n; do [ -z "$name" ] && continue
 for ((from=0; from<n; from+=12)); do o="$F/$name-$from.txt"; grep -q "^exit 0" "$o" 2>/dev/null && continue
  while [ "$(free)" -lt 4000 ]; do sleep 20; done
  while :; do m=4; grep -q release D:/AnimeArt/HeroGacha/work/heavy*.lock/who.txt 2>/dev/null && m=1; [ $(jobs -rp | wc -l) -lt $m ] && break; sleep .5; done
  (d=$(mktemp -d -p "$F"); cd "$d"; env $vars "$S" fights $ch 12 auto $lv $from > "$o" 2>&1; echo "exit $?" >> "$o"; cd /; rm -r "$d") & sleep .3
 done; done < "$3"; wait; echo done
