# measure.sh <label> "<words of perf>" [tries]: one measuring run in the open Unity window, kept as D:/AnimeArt/HeroGacha/work/perf-after/<label>-<words>.txt with its pictures. Compare only runs whose line "same fight" is equal.
cd /e/Project/HeroGacha; D=/d/AnimeArt/HeroGacha/work/perf-after; k="$1-${2// /-}"; mkdir -p $D
bash Tools/live.sh stop > /dev/null; for i in $(seq 40); do bash Tools/live.sh state | grep -q "playing False" && break; sleep 1; done
rm -f Logs/perf.txt; bash Tools/live.sh "perf $2" | tail -1; for i in $(seq ${3:-50}); do grep -qs -- "--- end" Logs/perf.txt && break; sleep 2; done
cp Logs/perf.txt "$D/$k.txt"; for p in Logs/perf/*.png; do [ -f "$p" ] && mv "$p" "$D/$k-$(basename "$p")"; done
grep -h "same fight\|main thread, at\|^GPU  \|draw calls\|set-pass\|memory given\|render textures  \|largest" "$D/$k.txt" | cut -c1-170
