# real.sh: whole moves by the real rules, both sisters laid
D=$(pwd -W)/Logs/look/spirit; F=$(pwd -W)/Logs/film
r() { bash Tools/sim/run.sh lit "$F/$1b.bin" "$D/real_$2.bin" "$3" who=$1 way=right from=0 most=$4 twin=$F/$5b.bin 2>&1 | grep -v Elapsed; }
r eva veil "calls" 200 mor & r mor call "calls" 130 eva & r mor howl "alone skill" 330 eva & r eva star "alone skill" 330 mor & r eva wings "alone ultimate" 330 mor & r mor slip "slips" 60 eva & wait
