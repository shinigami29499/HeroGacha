#!/bin/sh
# Purpose: the three checks that stand before a release (owner, 30 December 2026), each with an exit code.
# Job: "saves" runs the old-save and story checks in the simulator; "fight <project folder>" reads the log of a demo
#      fight that was just played there; "update" asks the download address, after publishing. Changes no project file.
# If it fails: run "bash Tools/sim/run.sh build && bash Tools/sim/run.sh progress", read Logs/editor.log of the
#      project the demo ran in for "Exception", "error CS" and "Shader error", and run "Tools/release.py --check".
cd "$(dirname "$0")/.." || exit 1
case "$1" in
saves)
    bash Tools/sim/run.sh build > /dev/null 2>&1
    out=$(bash Tools/sim/run.sh progress 2>&1)
    echo "$out" | grep -E "WRONG|all ok|error" | head -20
    echo "$out" | grep -q "progress and fights: all ok" && ! echo "$out" | grep -q "WRONG" || { echo "old saves: FAILED"; exit 1; }
    echo "old saves: passed" ;;
fight)
    log="$2/Logs"
    [ -n "$2" ] && [ -f "$log/editor.log" ] || { echo "fight: no Logs/editor.log in '$2'"; exit 1; }
    # The demo writes its log at the end of the fight: none, or one older than an hour, means no fight was played.
    [ -n "$(find "$log/demo/log.txt" -mmin -60 2>/dev/null)" ] || { echo "fight: FAILED, no demo fight of the last hour in $log/demo"; exit 1; }
    if grep -nE "Exception|error CS|Shader error" "$log/editor.log" | head -10 | grep .; then echo "fight: FAILED"; exit 1; fi
    echo "fight: passed" ;;
update)
    D:/AnimeArt/env/Scripts/python.exe -B Tools/release.py --check ;;          # not -I: release.py imports patch.py beside it
*)
    sed -n '2,6p' "$0"; exit 1 ;;
esac
