#!/bin/bash
# heavy.sh <what for> <command...>: waits for the heavy lock, runs the command, gives the lock back
L=/d/AnimeArt/HeroGacha/work/heavy.lock; w="$1"; shift
until mkdir $L 2>/dev/null; do sleep 5; done; echo "VFX lead: $w, $(date '+%F %T')" > $L/who.txt; echo "lock taken $(date +%T)"
trap 'grep -q "^VFX lead: '"$w"'" $L/who.txt && rm $L/who.txt && rmdir $L && echo "lock off $(date +%T)"' EXIT
timeout 900 "$@"
