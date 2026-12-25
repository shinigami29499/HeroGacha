# live.sh <command>: sends one command to the open Unity window and waits up to 55 s
cd /e/Project/HeroGacha/Logs; n=$(cat live-done.txt 2>/dev/null | wc -l); s=$(wc -l < editor.log); rm -f live-errors.txt; echo "$1" > live.txt
for i in $(seq 110); do [ "$(cat live-done.txt 2>/dev/null | wc -l)" -gt "$n" ] && break; sleep .5; done
tail -n +$((n+1)) live-done.txt 2>/dev/null | head -12; head -c 2500 live-errors.txt 2>/dev/null; tail -n +$s editor.log | grep -E "^(Hero:|Missing|Test fight|[a-z0-9]+: [0-9.]+s, hit)|error CS|Shader error" | head -30
