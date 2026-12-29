- **Task:** the silver soldiers go into the game (owner, 30 December 2026: "The silver soldiers: put in game plz"). Brief: `Teams/confirmed/enemies.md` (last section, commit `cbec175f`).
- **Held by:** Claude Soldiers lead, `local_f514b5ab-0744-42a6-b42c-d8c5ff2f59a8`, branch `claude/bright-guard`, since 30 December 2026
- **Status:** working
- **Plan:**
  1. [x] `main`, `claude/watch` and `claude/soldiers` joined; stacks converted to the new scale (one stack is 10 %)
  2. [x] Stance behind the shield, spear thrust, captain's stance, wounded walk off the court (`Soldiers.cs`, `PoleHand.cs`, `FoeWatch.cs`)
  3. [x] Sounds of steel (`Cue.Steel*`) and a silver trail behind the blade (`Steel.cs`, `Steel.shader`)
  4. [x] Playground: button "Bright Guard" (word of the UI writer lead, final; if it does not fit the button in Unity, ask them for a shorter one, never shrink or cut it). Endless fight: round 4 with eight, then every fifth round with ten
  5. [x] Balance in the simulator
  6. [x] Silver bodies from the Model lead (`claude/silver-soldiers-model`, `190af0f1`), the spear 1.32 m before the fist
  7. [x] Beaten soldiers let their weapon fall (`Dropped.cs`, bone "Held" made by `Setup.Held_`; the shield is strapped on and stays)
  8. [ ] Crest: the shield shows a crescent, the story wants a round moon above one wavy line. The Model lead is asked, a commit of its own on `190af0f1`; READY does not wait for it
  9. [ ] Unity, **not before the coordinator says that release 1.31 is out**: seen and filmed from the battle camera; `perf crowd squad8` and `squad10`, each also with `nosquad`; note; READY
- **Two branches:** `claude/bright-guard` is the one to deliver: `main`, the soldiers, nothing of other teams. `claude/jolly-cray-ff390a` is the same work joined with the Fight lead's `aaa52861`; it holds the old body of Isveig, which must not reach `main` (coordinator, 30 December 2026; hers comes from `claude/great-jepsen-5dbf3f`). **Never deliver it.** Its commit `977b60fd` shows how the two sides fit together (six files: `Fighter.cs`, `FilmCheck.cs`, `Poses.cs`, `Stacks.cs`, `Tools/sim/Main.cs`, `sim.csproj`; both sides are kept).
- **Names** (Story lead, final, `Design/story/ENEMIES.md` on `claude/cranky-gould-fc1df7`): the Bright Guard of Argenmere; Mirror Shield, Lake Spear, Silver Captain. They are beaten, never killed.
- **Chapters:** the story wants them only in chapters 8 and 12 of the new twelve, in none of the eight old ones. The fight code for twelve chapters does not exist yet. For then: `Trial.Rule.watch` names the round, `watchMany` how many; a chapter of soldiers alone, or one won by lasting, still needs a rule of its own.
- **Simulator, long spear:** `run.sh squad <fights> <first seed>`: 7 from 6, 13 from 6, 6 from 0 and 6 from 19 all ok. Side by side 80 to 88 % of the time, wall 36 to 40 %. The round takes 18.4 to 18.6 s on AUTO and costs 203 to 230 damage, as usual 18.9 to 19.7 s and 253 to 260; with the captain tapped 17.9 to 18.3 s and 153 to 180. One fight alone (seed 6) may fall below the limit for the wall; the limit is meant for several.
- **Also run, 0 WRONG:** `play 0 1`, `play 1 2`, `progress`, `linc 0 2 mixed`, `blow 2`, `places 2`. **WRONG here and in the older build as well:** `locks 2 60 mixed` (1, "aims back again within 2 s"), `cues 2` (2, sounds of Evamor never asked for). **Not run:** `crowd`, `fights`, `daze`.
- **Unity turn:** scripts in `Logs/turn` of this worktree (after the Motion lead's), `Library` and the borrowed folders are copied in, all ignored by Git. `turn.sh begin` in the background, `live.sh unquiet` (the log must say "Held: ... ok" three times), `live.sh build`, `glass wide`, `turn.sh film <name> "squad,squad 9"`. A close look at one body: `film soldier,Stand` (also `spearman`, `captain`). Afterwards put back the scene and project settings Unity rewrote, keep the new `.meta` files.
- **To look at first in Unity:** the dropped weapon and the silver trail (neither can be seen in the simulator), sounds, lying and getting up, the word on the button, ten soldiers on the clock (if they cost more than 1 ms on the PC: four shields, three spears and the captain).
- **After READY** (coordinator, 30 December 2026): the golden soldiers, once the Design lead has sent the sheet. The twelve story chapters belong to Story lead 2, not to us. For them: `Foe.Flee_` (`Soldiers.cs`) is how a beaten soldier runs off the court; `Trial.Rule.watch` names the round of the squad and `watchMany` its size; a chapter of soldiers alone, or one won by lasting or getting through, still needs a rule.
- **Next step:** step 9

## The golden soldiers

- **Task:** the owner: "i need golden kingdom soldier. design it."; the Soldiers lead puts them in the game. Branch `claude/golden-guard`, on top of `claude/bright-guard`, so that the silver ones can be delivered first and alone.
- **Done:** rules, playground button and simulator check (`GOLD=1 bash Tools/sim/run.sh squad 5 0`; all in `Design/ENEMIES.md`, "The golden soldiers"). `GOLD=1 ... play 0 1 all`: 0 WRONG. Parts of five fights from seeds 5, 10 and 15 all ok; from seed 0 "side by side" 71 % where the limit is 75 %, over all twenty 81 %.
- **Waiting for:** the bodies (Model lead: folders `Assets/Unquiet/goldguard`, `goldspear`, `goldcaptain`; asked on 30 December); names, side and places (Story lead 2, asked); then the word on the button from the UI writer lead ("Golden Guard" is only a stand-in).
- **When the bodies are there:** draw the moves with them (tower shield against the legs in the crouch, mace, pennant), set `Foe.Golds = true`, build in Unity ("Held: ... ok" for each), film, `perf crowd squad10`.
