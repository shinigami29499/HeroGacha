# ev2.sh <page> <shape> "<refs>" <prompt> [...more "<refs>" <prompt>] : pictures with Nano Banana 2.1 (3 has reached its limit), only at 0 credits; waits for the panel
cd /d/AnimeArt/HeroGacha/cards-redraw-2026-12-29; source ob.sh; export PG=$1; SH=$2; shift 2
act(){ local c="$1" o i; shift; for i in $(seq 40); do o=$("$ORCA_CLI_COMMAND" browser $c --page $PG "$@" --json | python -c "import json,sys;d=json.load(sys.stdin);print('ok' if d.get('ok') else json.dumps(d.get('error'))[:200])"); echo "$o" | grep -q "focus" || break; sleep 1; done; echo "$o"; }
model(){ local i s; for i in 1 2 3 4; do act click --element @$(ref "Settings trigger") >/dev/null; sleep 1; s=$(ob snapshot)
  if echo "$s" | grep -q "Aspect ratio: $2\"" && [ -n "$(echo "$s" | grep -A1 'Select model family' | grep "Nano Banana $1\"")" ]; then echo "model $1, shape $2"; act keypress --key Escape >/dev/null; sleep 1; return; fi
  [ -n "$(echo "$s" | grep -A1 'Select model family' | grep "Nano Banana $1\"")" ] || { act click --element @$(ref "Select model family") >/dev/null; sleep 1; act click --element @$(ref "Nano Banana $1\"") >/dev/null; sleep 1; }
  [ -n "$(ref "Aspect ratio: $2\"")" ] || { act click --element @$(ref "Aspect ratio") >/dev/null; sleep 1; act click --element @$(ref "menuitemradio \"$2 ") >/dev/null; sleep 1; }; act keypress --key Escape >/dev/null; sleep 1; done; echo "MODEL NOT SURE"; return 1; }
act goto --url $CARDS >/dev/null; sleep 4; model 2.1 $SH || exit 1
while [ $# -gt 1 ]; do echo "== $2 $(date +%T)"; draw "$1" $2 | grep -v "^ok"; shift 2; done
sleep 45; ob snapshot --interactive | grep -i "limit\|%\|Favorite\|fail" | head; cp "$(ob screenshot --json | grep -o 'C:.*\.png' | head -1 | sed 's/\\\\/\//g')" seen-$PG.png; date +%T
