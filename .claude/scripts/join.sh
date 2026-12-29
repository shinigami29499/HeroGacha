#!/bin/sh
# Purpose: join READY branches and look at what would be pushed, in one call in place of many.
# Job: merges the named branches into the current branch, stops at the first clash and names its files, then lists any
#      borrowed or secret file among what "origin/main" does not have yet. Commits merges only; never pushes.
# If it fails: "git merge <branch>" one by one, then look through "git diff --name-only origin/main...HEAD" by eye.
#
#   sh .claude/scripts/join.sh [branch ...]
for b in "$@"; do
    if git merge -q --no-edit "$b"; then
        echo "joined $b"
    else
        echo "CLASH in $b:"; git diff --name-only --diff-filter=U; echo "mend and commit, or: git merge --abort"; exit 1
    fi
done
bad=$(git log --name-only --pretty=format: origin/main..HEAD | sort -u |
    grep -E '^Assets/(Guest|Generated|[Uu]nity-?[Cc]han)|^Assets/Moves/.*\.fbx|\.(vrm|vroid|pmx|keystore|jks|pem|p12)$')
[ -z "$bad" ] || { echo "DO NOT PUSH, borrowed or secret:"; echo "$bad"; exit 1; }
echo "ready: $(git rev-list --count origin/main..HEAD) commits over origin/main, no borrowed or secret file"
