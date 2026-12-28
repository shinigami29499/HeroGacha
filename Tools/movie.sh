#!/bin/bash
# movie.sh <folder> [scene...]: after a film run ("live.sh film ..."): every scene of Logs/film (or only the named ones) becomes <folder>/<scene>.mp4, 30 pictures a second, several at the same time.
# movie.sh beside <out.mp4> <a.mp4> <b.mp4> [slow]: two films next to each other, the shorter one holds its last picture; slow 2: half speed.
F=/e/Project/HeroGacha/Logs/film; X="-c:v libx264 -crf 18 -pix_fmt yuv420p -movflags +faststart"
if [ "$1" = beside ]; then
  s=${5:-1}; p="setpts=$s*PTS,scale=-2:720,tpad=stop_mode=clone:stop_duration=20"; len=$(for f in "$3" "$4"; do ffprobe -v error -show_entries format=duration -of csv=p=0 "$f"; done | sort -n | tail -1)
  ffmpeg -v error -y -i "$3" -i "$4" -filter_complex "[0]$p[a];[1]$p[b];[a][b]hstack" -t "$(awk "BEGIN{print $len*$s}")" $X "$2" </dev/null
else
  out=$1; shift; mkdir -p "$out"; n=0
  for d in "$F"/*/; do s=$(basename "$d"); [ $# -gt 0 ] && { ok=; for w in "$@"; do [ "$w" = "$s" ] && ok=1; done; [ $ok ] || continue; }
    ffmpeg -v error -y -framerate 30 -i "$d%03d.jpg" -vf "scale=trunc(iw/2)*2:trunc(ih/2)*2" $X "$out/${s//, /-}.mp4" </dev/null & n=$((n+1)); [ $((n%4)) = 0 ] && wait; done; wait; ls "$out" | grep -c mp4
fi
