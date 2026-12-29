#!/bin/bash
# Unity turn of the graphics levels, in parts: build | film "<words>" <name> [seconds] | cost <label> "<words>" | log. begin and end: Tools/turn.sh
W=/d/AnimeArt/HeroGacha/work/vfx-graphics; K=/d/AnimeArt/HeroGacha/work/turn; cd /e/Project/HeroGacha || exit 1
grep -q "^VFX lead: graphics" /d/AnimeArt/HeroGacha/work/heavy.lock/who.txt || { echo "not my lock"; exit 1; }
case $1 in
build) bash Tools/live.sh stop >/dev/null; for i in $(seq 40); do bash Tools/live.sh state | grep -q "playing False" && break; sleep 1; done; wc -l < Logs/editor.log > $K/log-from.txt; bash Tools/live.sh refresh | tail -1; for i in $(seq 90); do bash Tools/live.sh state | grep -q "state ok" && break; sleep 1; done; bash Tools/live.sh build | tail -2; date +%T; ls -la Library/ScriptAssemblies/Assembly-CSharp.dll; git status --short | diff $K/status.txt - && echo "no new files";;
film) bash Tools/film.sh ${4:-100} film/log.txt "film $2" | tail -1; cat Logs/film/log.txt | tail -12; rm -rf "$W/unity/$3"; mkdir -p "$W/unity"; cp -r Logs/film "$W/unity/$3"; date +%T;;
cost) bash Tools/measure.sh "$2" "$3" 90; date +%T;;
esac
tail -n +$(cat $K/log-from.txt) Logs/editor.log | grep "error CS\|Shader error\|Shader warning\|Exception\|^Missing" | sort | uniq -c | tail -10
