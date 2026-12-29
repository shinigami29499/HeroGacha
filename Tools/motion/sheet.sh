#!/bin/bash
# sheet.sh <folder of pictures> <out.png> <step> [first] [columns] [width]: a sheet of every <step>th picture.
d="$1"; cd "$d" || exit 1; s=$3; f=${4:-0}; c=${5:-5}; w=${6:-380}
n=$(ls *.jpg | wc -l); k=$(( (n-f+s-1)/s )); r=$(( (k+c-1)/c ))
ffmpeg -loglevel error -y -start_number $f -i %03d.jpg -vf "select='not(mod(n,$s))',scale=$w:-1,tile=${c}x${r}" -frames:v 1 "$2" </dev/null; echo "$n pictures, $r rows: $2"
