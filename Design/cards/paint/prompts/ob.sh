# source ob.sh : short helpers for Orca's browser. ob <command> [options] runs on the pinned page.
export PG=a7fd9c57-f4b3-4fa3-994f-b3e1d702a317
ob(){ local c="$1"; shift; "$ORCA_CLI_COMMAND" browser $c --page $PG "$@"; }
act(){ local c="$1"; shift; "$ORCA_CLI_COMMAND" browser $c --page $PG "$@" --json | python -c "import json,sys;d=json.load(sys.stdin);print('ok' if d.get('ok') else json.dumps(d.get('error'))[:600])"; }
ref(){ ob snapshot --interactive | grep -F "$1" | head -1 | grep -o "ref=e[0-9]*" | head -1 | cut -c5-; }
addref(){ local r=$(ref "Search assets"); [ -z "$r" ] && { act click --element @$(ref "Add ingredients"); sleep 1; }
 act click --element @$(ref "$1"); sleep 1; act click --element @$(ref "Add to prompt"); sleep 1; }
# start only when Flow itself says 0 credits
start(){ act click --element @$(ref "Settings trigger"); sleep 1; local s; s=$(ob snapshot --interactive); echo "$s" | grep -E 'Aspect|credit|checked=true'
 if echo "$s" | grep -q 'link "0 credits"'; then act keypress --key Escape; sleep 1; act click --element @$(ref "Start generation"); echo STARTED; else echo "NOT STARTED: cost is not 0"; fi; }
# save <file> : from an opened picture, its original size
save(){ act click --element @$(ref "Download media"); sleep 1; timeout 40 "$ORCA_CLI_COMMAND" browser download --page $PG --selector "@$(ref 'Original size')" --path "D:/AnimeArt/HeroGacha/flow-full/$1" --json | grep -m1 '"ok"'; }
grab(){ act "mouse click" --x $1 --y $2; sleep 2; save $3; act click --element @$(ref "Done editing"); sleep 1; }
# ready : wait up to a minute until no picture shows a percentage any more
ready(){ local z=0; for i in $(seq 14); do if [ "$(ob snapshot | grep -c -E '"[0-9]+%"')" = 0 ]; then z=$((z+1)); [ $z -ge 2 ] && { echo ready; return; }; else z=0; fi; sleep 3; done; echo "still drawing"; }
prep () 
{ 
    act goto --url https://flow.google.com/project/92bc9274-607c-482e-832f-a196f6f1d3b4;
    ob wait --selector textarea --timeout 9000 > /dev/null 2>&1;
    sleep 3;
    up ref/$1;
    addref "$1 Image";
    act click --element @$(ref "Settings trigger");
    sleep 1;
    ob snapshot --interactive | grep -q "Aspect ratio: 3:4" || { 
        act click --element @$(ref "Aspect ratio");
        sleep 1;
        act click --element @$(ref "3:4 Portrait");
        sleep 1
    };
    act keypress --key Escape;
    sleep 1;
    act fill --element @$(ref "What do you want to create?") --value "$(cat $2)";
    ob screenshot
}
up(){ act click --element @$(ref "Add ingredients"); sleep 1; act upload --element @$(ref "Upload media") --files "$1"; for i in $(seq 12); do [ -n "$(ref "$(basename $1) Image")" ] && break; sleep 1; done; sleep 3; }
# mood <project id> <head> <name> <words> : draws the same head again with another face, 1:1, starts only at 0 credits
mood(){ act fill --element @$(ref "What do you want to create?") --value "Redraw this exact picture. Same person, same head position, same size, same hair, every strand in the same place, same clothes, same line work, same flat anime shading, same pure green background. Change ONLY the expression of the face: $3 Nothing else changes. No text."; [ -n "$(ref "Remove $1")" ] || addref "$1 Image"; }
# card <refs in ref/, spaces> <prompt file> : a new page of the cards project, Nano Banana 3, 3:4, all references attached
CARDS=https://flow.google.com/project/2f4ce340-0452-4911-a9e9-bd138ccdef12
upone(){ [ -n "$(ref "$1 Image")" ] && return; act click --element @$(ref "Add ingredients"); sleep 1; act upload --element @$(ref "Upload media") --files "ref/$1"; sleep 4; act keypress --key Escape; sleep 1; }
model(){ act click --element @$(ref "Settings trigger"); sleep 1; act click --element @$(ref "Select model family"); sleep 1; act click --element @$(ref "Nano Banana $1\""); sleep 1; [ -n "$(ref "Aspect ratio: $2")" ] || { act click --element @$(ref "Aspect ratio"); sleep 1; act click --element @$(ref "menuitemradio \"$2 "); sleep 1; }; act keypress --key Escape; sleep 1; }
# act tries again when Orca's focus guard blocks an input; start says STARTED only when the button took it
act(){ local c="$1" o; shift; for i in 1 2 3 4; do o=$("$ORCA_CLI_COMMAND" browser $c --page $PG "$@" --json | python -c "import json,sys;d=json.load(sys.stdin);print('ok' if d.get('ok') else json.dumps(d.get('error'))[:300])"); echo "$o" | grep -q "focus" || break; sleep 1; done; echo "$o"; }
start(){ act click --element @$(ref "Settings trigger"); sleep 1; local s; s=$(ob snapshot --interactive); echo "$s" | grep -E 'Aspect|credit|checked=true'
 if echo "$s" | grep -q 'link "0 credits"'; then act keypress --key Escape; sleep 1; [ "$(act click --element @$(ref "Start generation"))" = ok ] && echo STARTED || echo "NOT STARTED: button refused"; else echo "NOT STARTED: cost is not 0"; fi; }
# draw "<refs>" <prompt file> : opens the cards project, attaches the references (uploaded before), fills in, starts at 0 credits
draw(){ act goto --url $CARDS; ob wait --selector textarea --timeout 9000 >/dev/null 2>&1; sleep 3; for f in $1; do addref "$f Image"; done; act fill --element @$(ref "What do you want to create?") --value "$(cat $2)"; sleep 1; ob screenshot; start; }
# stricter: a reference must be found, else nothing starts
addref(){ local r i; r=$(ref "Search assets"); [ -z "$r" ] && { act click --element @$(ref "Add ingredients") >/dev/null; sleep 1; }
 for i in 1 2 3 4 5 6 7 8; do r=$(ref "$1"); [ -n "$r" ] && break; sleep 1; done; [ -z "$r" ] && { echo "MISSING $1"; return 1; }
 act click --element @$r; sleep 1; act click --element @$(ref "Add to prompt"); sleep 1; }
upone(){ [ -n "$(ref "$1 Image")" ] && return; act click --element @$(ref "Add ingredients"); sleep 1; act upload --element @$(ref "Upload media") --files "ref/$1"; local i; for i in $(seq 15); do [ -n "$(ref "$1 Image")" ] && break; sleep 1; done; act keypress --key Escape; sleep 1; }
draw(){ act goto --url $CARDS; ob wait --selector textarea --timeout 9000 >/dev/null 2>&1; sleep 3; local f; for f in $1; do upone $f; done; for f in $1; do addref "$f Image" || { echo "NOT STARTED"; return 1; }; done; act fill --element @$(ref "What do you want to create?") --value "$(cat $2)"; sleep 1; ob screenshot; start; }
# model <2.1|3> <shape> : picks both and checks the shape, up to three tries
model(){ local i; act click --element @$(ref "Settings trigger") >/dev/null; sleep 1; ob snapshot --interactive | grep -q "Nano Banana $1.*Settings\|$1" ; act click --element @$(ref "Select model family") >/dev/null; sleep 1; act click --element @$(ref "Nano Banana $1\"") >/dev/null; sleep 1
 for i in 1 2 3; do [ -n "$(ref "Aspect ratio: $2\"")" ] && break; act click --element @$(ref "Aspect ratio") >/dev/null; sleep 2; act click --element @$(ref "menuitemradio \"$2 ") >/dev/null; sleep 1; done
 [ -n "$(ref "Aspect ratio: $2\"")" ] && echo "shape $2 ok" || echo "SHAPE WRONG"; act keypress --key Escape >/dev/null; sleep 1; }
# start : checks 0 credits, then presses until the button has gone dark again (the prompt is taken)
start(){ local i s; act click --element @$(ref "Settings trigger") >/dev/null; sleep 1; s=$(ob snapshot --interactive); echo "$s" | grep -E 'Aspect|credit'
 echo "$s" | grep -q 'link "0 credits"' || { echo "NOT STARTED: cost is not 0"; return 1; }; act keypress --key Escape >/dev/null; sleep 1
 for i in 1 2 3 4 5; do act click --element @$(ref "Start generation") >/dev/null; sleep 2; ob snapshot --interactive | grep "Start generation" | grep -q disabled && { echo "STARTED"; return; }; done; echo "NOT STARTED: button refused"; }
