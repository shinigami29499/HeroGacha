# runs every line of the list in a folder of its own; four at once, one while a release builds
S=$1; list=$2; out=$3; mkdir -p $out; n=0
while read -r name rest; do
  while :; do m=4; grep -q release D:/AnimeArt/HeroGacha/work/heavy.lock/who.txt 2>/dev/null && m=1; r=$(jobs -rp | wc -l); [ $r -lt $m ] && break; sleep .3; done
  (d=$(mktemp -d -p "$out"); cd $d; timeout 280 $S $rest > "$out/$name.txt" 2>&1; echo "exit $?" >> "$out/$name.txt"; cd /; rmdir $d 2>/dev/null) &
  sleep .2
done < $list; wait
