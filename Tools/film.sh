#!/bin/bash
# film.sh <seconds at most> <file under Logs that is written at the end> <live command...>: in a turn at the Unity window. Example: film.sh 120 film/log.txt "film side,<names>"
L=/e/Project/HeroGacha/Logs; max=$1; f=$L/$2; shift 2
off(){ bash Tools/live.sh stop >/dev/null; for i in $(seq 30); do bash Tools/live.sh state | grep -q "playing False" && return; sleep .5; done; echo "does not stop"; }
off; rm -f "$f"; bash Tools/live.sh "$*" | cut -c1-200 | head -5
for i in $(seq $((max*2))); do [ -f "$f" ] && break; sleep .5; done; [ -f "$f" ] && echo "done: $f" || echo "TIME OUT: $f"; sleep 1; off
