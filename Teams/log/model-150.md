# Model lead 150: Reinhart's look

Branch `claude/model-150`. Task: Teams/confirmed/reinhart.md, "Changes asked after 1.47", look only.

## Start
- Done: read the task, branch and log made.
- Next: step 1, greatsword and smaller shield, visibly held and used.
- How: Tools/reinhart_parts.py (sword from line 197, shield from 218), Tools/make_reinhart.py; run under .claude/scripts/heavy.py.

## Step 1: greatsword and smaller shield
- Done: bigger sword (1.32 m), shield at .74, bone renamed Greatsword and aimed by RapierHand, own stance, guard and walk (ReinhartMoves.cs), shield face turned to the front. Seen in batch Unity (D:/AnimeArt/HeroGacha/work/model-150).
- Next: step 2, own blows. Fight lead already made knights walk (claude/priceless-dewdney-f5f41d).
- How: build.sh / unity.sh / ReinhartShot.cs in that work folder; copy ReinhartShot.cs to Assets/Editor for a run, never commit it. A new worktree also needs Library and Assets/Generated copied from another one.
