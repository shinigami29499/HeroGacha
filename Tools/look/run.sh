#!/bin/bash
# Old and new fire side by side, without Unity: run.sh [beam for the heals of Celestia, call for her call and the way back, halo for her barrier, sanct, screen, vow, shot or pulse for her other lights, hits for the marks of blows, fight <stacks> <1, 2 or run> [left] for her real attack 1, attack 2 or run out of the simulation (Tools/sim must be built), lin for a run, a kick and a blow with stand-in moves, burn for burning enemies, dragon for the flames on her dragon, or crafts <ice|steel|night scene, see Look.cs> for the effects of Isveig, Severine and Nashira (Crafts.cs), steps for the prints of a run; steps side: seen level, then with TILT=0.0] [west] [fire 0..1]. Opens nothing: the page is Logs/look/page.html. See README.md.
D=$(cd "$(dirname "$0")" && pwd -W 2>/dev/null || pwd); O="$D/../../Logs/look"; mkdir -p "$O"; PY="${PYTHON:-D:/AnimeArt/env/Scripts/python.exe}"
# Her dragon stands in one file with things that need Unity: the class alone is cut out of it.
{ printf 'using System.Collections.Generic;\nusing UnityEngine;\n'; sed -n '/^public class Dragon/,/^}/p' "$D/../../Assets/Game/Forge.cs"; } > "$O/Dragon.cs"
# The same for the pieces of the broken floor (Crater.Clay), without the call that makes a Unity mesh of them.
{ printf 'using System.Collections.Generic;\nusing UnityEngine;\npublic partial class Crater\n{\n'; sed -n '/^    public class Clay/,/^    }/p' "$D/../../Assets/Game/Crater.cs" | sed '/public Mesh Make(/,/^        }/d'; echo '}'; } > "$O/Clay.cs"
dotnet build "$D/look.csproj" -c Release -o "$O/out" --nologo </dev/null 2>&1 | grep "error" | sort -u | cut -c1-260 | head -20
if [ "$1" = fight ] && [ -z "$KEEP" ]; then bash "$D/../sim/run.sh" film "$(cd "$O" && pwd -W 2>/dev/null || pwd)/blows.txt" warrior "Attack 1,Attack 2,Run" >/dev/null; fi          # KEEP=1: the moves of the last time
# rim writes only a mesh: rim.py makes its own picture of it.
if [ "$1" = rim ]; then "$O/out/look.exe" "$O/frames.bin" rim $2; exit; fi
rm -f "$O/frames.bin.json"; "$O/out/look.exe" "$O/frames.bin" "$1" $2 $3 $4 && "$PY" "$D/page.py" "$O/frames.bin" "${PICTURE:-E:/Project/HeroGacha/Logs/demo/000.png}" "$O/page.html" $(case "$1" in beam|call|halo|sanct|screen|vow|shot|pulse) echo holy;; hits) echo hit;; slash) echo slash;; deluge) echo deluge;; crafts) echo crafts;; burn|steps|lin|dome) echo live;; fight) echo fight;; esac) </dev/null
