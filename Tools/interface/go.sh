# go.sh <commit>: the turn's folder goes on to this commit; only generated files equal to the commit are replaced
cd /e/Project/HeroGacha || exit 1; [ "$(git branch --show-current)" = unity-turn ] || exit 1; bash Tools/live.sh stop >/dev/null
for f in $(git diff --name-only HEAD $1); do if [ -e $f ] && ! git diff --quiet HEAD -- $f 2>/dev/null || { [ -e $f ] && ! git ls-files --error-unmatch $f >/dev/null 2>&1; }; then if [ "$(git hash-object $f)" = "$(git rev-parse $1:$f)" ]; then git ls-files --error-unmatch $f >/dev/null 2>&1 && git checkout -q -- $f || rm $f; else echo "differs: $f"; fi; fi; done
git merge -q --ff-only $1 && git log --oneline -1 | cat; bash Tools/live.sh refresh | tail -3
