#!/bin/bash
# Old and new fire side by side, without Unity: run.sh [seconds of the leap, beam for the heals of Celestia, or call for her call and the way back] [cut]. Opens nothing: the page is Logs/look/page.html. See README.md.
D=$(cd "$(dirname "$0")" && pwd -W 2>/dev/null || pwd); O="$D/../../Logs/look"; mkdir -p "$O"; PY="${PYTHON:-D:/AnimeArt/env/Scripts/python.exe}"
[ -f "$O/WhirlOld.cs" ] || git -C "$D" show "${OLD:-bf0a3c0}:Assets/Game/Whirl.cs" | sed 's/\bWhirl\b/WhirlOld/g' > "$O/WhirlOld.cs"
dotnet build "$D/look.csproj" -c Release -o "$O/out" --nologo </dev/null 2>&1 | grep "error" | sort -u | cut -c1-260 | head -20
"$O/out/look.exe" "$O/frames.bin" "${1:-1.2}" $2 && "$PY" "$D/page.py" "$O/frames.bin" "${PICTURE:-E:/Project/HeroGacha/Logs/demo/000.png}" "$O/page.html" $([ "$1" = beam -o "$1" = call ] && echo holy) </dev/null
