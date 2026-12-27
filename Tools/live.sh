# live.sh <command>: sends one command to the open Unity window and waits up to 55 s. "live.sh touch status,flinches" runs only these parts of touch (names: Autopilot.cs, Parts and Mixes; an unknown one is reported with the list)
cd /e/Project/HeroGacha/Logs; n=$(cat live-done.txt 2>/dev/null | wc -l); s=$(wc -l < editor.log); rm -f live-errors.txt; echo "$*" > live.txt
for i in $(seq 110); do [ "$(cat live-done.txt 2>/dev/null | wc -l)" -gt "$n" ] && break; sleep .5; done
tail -n +$((n+1)) live-done.txt 2>/dev/null | head -12; head -c 2500 live-errors.txt 2>/dev/null; tail -n +$s editor.log | grep -E "^(Hero:|Missing|Test fight|[a-z0-9]+: [0-9.]+s, hit)|error CS|Shader error" | head -30
