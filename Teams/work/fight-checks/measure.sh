# measure.sh <folder beside the build o1> <sim.exe of an older build>: whole fights in parts of 12, one at a time while a release builds, else four; each part waits for 4 GB of free memory; a part that is done is not run again
F=$1; NEW=$F/../o1/sim.exe; OLD=$2; mkdir -p $F/m; export RAW=1
free(){ powershell -NoProfile -Command "[int]((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1024)"; }
part(){ exe=$1; name=$2; ch=$3; lv=$4; from=$5; o=$F/m/$name-$from.txt; grep -q "^exit 0" $o 2>/dev/null && return
 while [ "$(free)" -lt 4000 ]; do sleep 20; done
 while :; do m=4; grep -q release D:/AnimeArt/HeroGacha/work/heavy.lock/who.txt 2>/dev/null && m=1; [ $(jobs -rp | wc -l) -lt $m ] && break; sleep .5; done
 (d=$(mktemp -d -p $F/m); cd $d; "$exe" fights $ch 12 auto $lv $from > $o 2>&1; echo "exit $?" >> $o; cd /; rm -r "$d") & sleep .3; }
for i in 0 12 24 36; do part $NEW end-new endless 1 $i; part $OLD end-old endless 1 $i; done
export TEAM=Warrior,Warrior,Warrior,Supporter,Healer COLS=1,1,1,2,3
for i in 0 12 24 36 48 60; do part $NEW ev8 7 8 $i; done; unset TEAM COLS
for i in 0 12 24 36 48 60; do part $NEW lin8 7 8 $i; done
for i in $(seq 0 12 204); do part $NEW ch4-new 3 4 $i; part $OLD ch4-old 3 4 $i; done
wait; echo done
