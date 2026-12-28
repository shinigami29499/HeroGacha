#!/bin/bash
# Old and new fire side by side, without Unity: run.sh [a blow of Lin or all (see Blows in Look.cs), beam for the heals of Celestia, call for her call and the way back, halo for her barrier, sanct, vow, shot or pulse for her other lights, hits for the marks of blows, kick for a film of Lin, burn for burning enemies, dragon for the flames on her dragon, or steps for the prints of a run; steps side: seen level, then with TILT=0.0] [west] [fire 0..1]. Opens nothing: the page is Logs/look/page.html. See README.md.
D=$(cd "$(dirname "$0")" && pwd -W 2>/dev/null || pwd); O="$D/../../Logs/look"; mkdir -p "$O"; PY="${PYTHON:-D:/AnimeArt/env/Scripts/python.exe}"
# Her dragon stands in one file with things that need Unity: the class alone is cut out of it.
{ printf 'using System.Collections.Generic;\nusing UnityEngine;\n'; sed -n '/^public class Dragon/,/^}/p' "$D/../../Assets/Game/Forge.cs"; } > "$O/Dragon.cs"
dotnet build "$D/look.csproj" -c Release -o "$O/out" --nologo </dev/null 2>&1 | grep "error" | sort -u | cut -c1-260 | head -20
rm -f "$O/frames.bin.json"; "$O/out/look.exe" "$O/frames.bin" "${1:-all}" $2 $3 && "$PY" "$D/page.py" "$O/frames.bin" "${PICTURE:-E:/Project/HeroGacha/Logs/demo/000.png}" "$O/page.html" $(case "$1" in beam|call|halo|sanct|vow|shot|pulse) echo holy;; hits) echo hit;; slash) echo slash-${2:-water};; burn|steps|kick) echo live;; esac) </dev/null
