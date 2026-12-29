- **Task:** the silver soldiers go into the game (owner, 30 December 2026: "The silver soldiers: put in game plz"). Brief: `Teams/confirmed/enemies.md` (last section, commit `cbec175f`).
- **Held by:** Claude Soldiers lead, `local_f514b5ab-0744-42a6-b42c-d8c5ff2f59a8`, branch `claude/jolly-cray-ff390a`, since 30 December 2026
- **Status:** working
- **Plan:**
  1. [x] `main`, `claude/watch` and `claude/soldiers` joined; stacks converted to the new scale (one stack is 10 %)
  2. [x] Stance behind the shield, spear thrust, captain's stance, wounded walk off the court (`Soldiers.cs`, `PoleHand.cs`, `FoeWatch.cs`)
  3. [x] Sounds of steel (`Cue.Steel*`) and a silver trail behind the blade (`Steel.cs`, `Steel.shader`)
  4. [x] Playground: button "Soldiers" (the UI writer lead is asked for the word). Endless fight: round 4 with eight, then every fifth round with ten
  5. [x] Balance in the simulator
  6. [x] Silver bodies from the Model lead (`claude/silver-soldiers-model`, `190af0f1`), the spear 1.32 m before the fist
  7. [ ] Unity: seen and filmed from the battle camera; `perf crowd squad8` and `squad10`, each also with `nosquad`; note; READY
- **Names** (Story lead, final, `Design/story/ENEMIES.md` on `claude/cranky-gould-fc1df7`): the Bright Guard of Argenmere; Mirror Shield, Lake Spear, Silver Captain. They are beaten, never killed.
- **Chapters:** the story wants them only in chapters 8 and 12 of the new twelve, in none of the eight old ones. The fight code for twelve chapters does not exist yet. For then: `Trial.Rule.watch` names the round, `watchMany` how many; a chapter of soldiers alone, or one won by lasting, still needs a rule of its own.
- **Simulator, long spear:** `run.sh squad <fights> <first seed>`: 7 from 6, 13 from 6, 6 from 0 and 6 from 19 all ok. Side by side 80 to 88 % of the time, wall 36 to 40 %. The round takes 18.4 to 18.6 s on AUTO and costs 203 to 230 damage, as usual 18.9 to 19.7 s and 253 to 260; with the captain tapped 17.9 to 18.3 s and 153 to 180. One fight alone (seed 6) may fall below the limit for the wall; the limit is meant for several.
- **Also run, 0 WRONG:** `play 0 1`, `play 1 2`, `progress`, `linc 0 2 mixed`, `blow 2`, `places 2`. **WRONG here and in the older build as well:** `locks 2 60 mixed` (1, "aims back again within 2 s"), `cues 2` (2, sounds of Evamor never asked for). **Not run:** `crowd`, `fights`, `daze`.
- **Unity turn:** scripts in `Logs/turn` of this worktree (after the Motion lead's), `Library` and the borrowed folders are copied in, all ignored by Git. `turn.sh begin` in the background, `live.sh unquiet`, `live.sh build`, `glass wide`, `turn.sh film <name> "squad,squad 9"`. A close look at one body: `film soldier,Stand` (also `spearman`, `captain`). Afterwards put back the scene and project settings Unity rewrote, keep the new `.meta` files.
- **Next step:** step 7
