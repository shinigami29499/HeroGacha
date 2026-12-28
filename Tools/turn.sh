# turn.sh begin <commit> "<fight lead: what for>" | turn.sh end: a turn at the Unity window in the main folder. Only when the release lead has given it to you.
# begin: takes the heavy lock, writes down how the main folder looks, puts it on the branch unity-turn at that commit. Unity itself is started by hand if it is closed (Teams/fight.md).
# end: stops the game, keeps Logs/demo as Logs/live-<commit>, puts main back with every uncommitted file as it was, also what others wrote meanwhile, and gives the lock back.
M=/e/Project/HeroGacha; L=/d/AnimeArt/HeroGacha/work/heavy.lock; K=/d/AnimeArt/HeroGacha/work/turn; cd $M || exit 1
if [ "$1" = begin ]; then
  [ -n "$2" ] && [ -n "$3" ] || { echo 'turn.sh begin <commit> "<who: what for>"'; exit 1; }
  mkdir $L 2>/dev/null || { echo "taken: $(cat $L/who.txt)"; exit 1; }
  echo "$3, $(date '+%F %T')" > $L/who.txt; mkdir -p $K; echo "$3" > $K/who.txt; [ "$(git branch --show-current)" = main ] || { echo "the main folder is not on main; lock kept, look first"; exit 1; }
  git status --short > $K/status.txt; git checkout -q -B unity-turn "$2" && git log --oneline -1 | cat; tasklist | grep -qi "^Unity.exe" && echo "Unity runs" || echo "Unity is closed"
elif [ "$1" = end ]; then
  grep -qsF "$(cat $K/who.txt)" $L/who.txt || { echo "not your turn: $(cat $L/who.txt 2>&1)"; exit 1; }
  bash Tools/live.sh stop > /dev/null; for i in $(seq 40); do bash Tools/live.sh state | grep -q "playing False" && break; sleep 1; done
  rm -rf "Logs/live-$(git rev-parse --short HEAD)"; cp -r Logs/demo "Logs/live-$(git rev-parse --short HEAD)"
  if ! git checkout -q main 2> $K/refused.txt; then
    # Somebody wrote a note here meanwhile, on the older file of this turn. Only notes are carried over; anything else is looked at by hand.
    git diff --name-only | while read -r f; do git diff --quiet HEAD main -- "$f" || echo "$f"; done > $K/moved.txt; cat $K/moved.txt
    grep -qv '\.md$' $K/moved.txt && { cat $K/refused.txt; echo "look by hand; lock kept"; exit 1; }
    cp $(cat $K/moved.txt) $K/; git diff -- $(cat $K/moved.txt) > $K/notes.patch; git checkout -q -- $(cat $K/moved.txt); git checkout -q main && git apply $K/notes.patch || { echo "notes kept in $K, not put back; lock kept"; exit 1; }
    echo "written by others meanwhile, put onto main again: $(cat $K/moved.txt)"
  fi
  git status --short | diff $K/status.txt - && echo "the folder is as before"; bash Tools/live.sh refresh | tail -1; rm $L/who.txt && rmdir $L && echo "lock off"
else echo "begin or end"; fi
