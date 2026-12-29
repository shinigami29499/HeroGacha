# draws moves of a sister side by side: e.sh <folder> <every> <columns> move... (env WHO, WAY, SEE, FROM, MODEL)
W=$(pwd -W); O=Logs/$1; rm -rf $O; mkdir -p $O; E=$2; C=$3; shift 3
for m in "$@"; do bash Tools/sim/run.sh draw "$W/Logs/film/${MODEL:-eva}.bin" "$W/$O" "$m" who=${WHO:-eva} way=${WAY:-right} see=${SEE:-side,game} every=$E ${FORM:+form=$FORM} least=${LEAST:-90} from=${FROM:-0} > "$O/$m.txt" 2>&1 & done; wait
for f in $O/*.raw; do python Tools/sim/sheet.py "$f" "${f%.raw}.png" $C; done
