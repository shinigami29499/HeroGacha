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

## Step 2: fighting motion
- Done: own blows (overhead chop, wide sweep, rising cut, thrust past the shield); strikes, times and reach unchanged. Knight walk is Fight's (merge their branch).
- Next: step 3, key pose "shoulder" for the bash, and motion for Acts("counter").
- How: ReinhartMoves.cs; merge origin/claude/priceless-dewdney-f5f41d first.

## Step 3: shoulder bash
- Done: pose "shoulder" (coil, way, hit) for both sides, and the shield punch for Acts("counter"). Fight's branch merged. Seen as key poses in batch Unity, not in a moving fight.
- Next: step 4, ghost trail on the bash.
- How: ReinhartMoves.cs (Bash, Counters), BladeFighter.Moment_.

## Step 4: ghost trail
- Done: Fx.Ghost, a pale steel trail while the bash runs (HeroOath.TurnsHeld). Compiles in Unity; the trail itself is NOT filmed (it only shows in play mode).
- Next: nothing of this brief. For whoever has Unity: film "reinhart" in the playground and judge the trail, the walk and the bash in motion. Not released.
- How: all on claude/model-150, which holds Fight's claude/priceless-dewdney-f5f41d.
