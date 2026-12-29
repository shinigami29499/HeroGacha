#!/bin/sh
# Git Bash: sh Tools/drafts/three.sh <staged hero.vrm> [--grown]
set -eu
if [ "$#" -lt 1 ] || [ "$#" -gt 2 ] || [ "${2:---grown}" != --grown ]; then
    echo "Usage: sh Tools/drafts/three.sh <staged hero.vrm> [--grown]" >&2
    exit 2
fi
W=D:/AnimeArt/HeroGacha/work
L=$W/heavy.lock
R=$(cd "$(dirname "$0")/../.." && pwd -W)
B=D:/Blender/blender-5.3.1-windows-x64/blender.exe
V=$(cygpath -am "$1")
[ -s "$V" ] && [ -f "$B" ] || { echo "Missing VRM or Blender: $V; $B" >&2; exit 2; }
shift

mkdir "$L" || { [ ! -f "$L/who.txt" ] || cat "$L/who.txt" >&2; exit 1; }
trap 'rm -f "$L/who.txt"; rmdir "$L"' EXIT
trap 'exit 130' INT
trap 'exit 143' TERM
printf 'Model lead: Blender (%s), %s\n' "$R" "$(date '+%H:%M:%S')" > "$L/who.txt"
O=$(mktemp -d "$W/lin-model/form/turn-$(date +%Y%m%d-%H%M%S)-XXXXXX")
echo "Output: $O"

failed=0
render() {
    job=$1
    shift
    # Read live memory for each launch; run serially to preserve the headroom.
    powershell.exe -NoProfile -NonInteractive -Command '
        $ErrorActionPreference = "Stop"
        $m = Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
        $headroom = [long]$m.CommitLimit - [long]$m.CommittedBytes
        Write-Output ("RAM {0:N2} GiB available; {1:N2} GiB commit headroom" -f ($m.AvailableBytes / 1GB), ($headroom / 1GB))
        if ($m.AvailableBytes -lt 3GB -or $headroom -lt 3GB) { exit 1 }
    ' || { echo "Cannot launch $job: memory check failed under heavy.lock." >&2; exit 3; }

    status=0
    "$B" -b --factory-startup --python-exit-code 1 "$@" > "$O/$job.log" 2>&1 || status=$?
    echo "$job exit $status $(date +%T)"
    if [ "$status" -ne 0 ]; then
        tail -n 20 "$O/$job.log" >&2
        failed=1
    fi
}

render lin -P "$R/Tools/show_form.py" -- "$R/Tools/make_red.py" "$V" "$O/lin/out" "$O/lin/review"
for w in eva mor angel; do
    render "$w" -P "$R/Tools/make_evamor.py" -- "$V" "$O/$w/out" "$O/$w/review" "$w" "$@"
done
render weapons -P "$R/Tools/make_evamor_weapons.py" -- "$O/weapons"
render wolf -P "$R/Tools/make_wolf.py" -- "$O/wolf/out" "$O/wolf/review"
exit "$failed"
