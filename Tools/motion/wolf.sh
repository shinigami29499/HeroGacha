# wolf.sh <every> <columns> name...   draws moves of the wolf side by side (env WAY, SEE)
W=$(pwd -W); E=$1; C=$2; shift 2; rm -f Logs/w/*
for m in "$@"; do bash Tools/sim/run.sh wolf "$W/Logs/film/wolf.bin" way=${WAY:-right} "$m" draw="$W/Logs/w" every=$E see=${SEE:-side,game} 2>&1 | head -1 | cut -c1-230 & done; wait
for f in Logs/w/*.raw; do python Tools/sim/sheet.py "$f" "${f%.raw}.png" $C >/dev/null; done
