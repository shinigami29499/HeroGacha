#!/bin/bash
# make.sh <set> <ground.png> <light> [<folder for the pictures>] : builds a set in Blender (through heavy.py) and draws two views of it with preview.py, both at once.
# It stays in that folder; when it is good: cp <folder>/<set>.bytes <folder>/<set>-shade.png Assets/Game/Resources/Scenery/
D=$(cd "$(dirname "$0")/../.." && pwd -W 2>/dev/null || pwd); cd "$D" || exit 1; O=${4:-D:/AnimeArt/HeroGacha/work/environment-152}; mkdir -p "$O"; PY=D:/AnimeArt/env/Scripts/python.exe
python -I .claude/scripts/heavy.py "environment 152: $1" --need 2 -- "D:/Blender/blender-5.3.1-windows-x64/blender.exe" -b --factory-startup --python-exit-code 1 -P Tools/scenery/build.py -- "$1" "$O" --blend "$O/$1.blend" > "$O/$1.log" 2>&1; e=$?; grep -v "^Blender\|^$\|^Info\|^slot" "$O/$1.log" | tail -14; [ $e = 0 ] || exit $e
B=$O/$1.bytes; $PY -I Tools/scenery/preview.py $B "$2" "$O/$1-near.jpg" --light $3 --z 1.2 & $PY -I Tools/scenery/preview.py $B "$2" "$O/$1-wide.jpg" --light $3 --tall 8.5 --z 2.4 & wait
