#!/bin/bash
# touch.sh "<parts>" <copy of the result> [seconds]: in a turn at the Unity window. Runs these parts of the big check, waits for the end, keeps a copy of the result and shows every WRONG.
L=/e/Project/HeroGacha/Logs; off(){ bash Tools/live.sh stop >/dev/null; for i in $(seq 60); do bash Tools/live.sh state | grep -q "playing False" && return; sleep .5; done; echo "does not stop"; }
off; rm -f $L/demo/progress.txt; bash Tools/live.sh "touch $1" | head -1; for i in $(seq ${3:-600}); do grep -qs -- "^--- end" $L/demo/progress.txt && break; sleep 1; done
cp $L/demo/progress.txt "$2"; grep "^--- .* took" "$2"; grep "WRONG\|not judged" "$2" | cut -c1-300; off
