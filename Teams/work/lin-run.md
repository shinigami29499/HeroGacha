- **Task:** "fix lin running motion. head tit down a bit like a boxing master. need to kee head down" (owner, 27 December 2026)
- **Status:** waiting for the design lead: fight lead's OK for the two files, since 27 December 2026
- **Plan:**
  1. [x] Read rules and run code
  2. [ ] Lead says which files (Fight team owns them; do not edit before)
  3. [x] Change worked out as a patch, not applied here
  4. [x] Compiled outside Unity, measured in the simulator
  5. [ ] Apply and commit (or fight team takes the patch), READY to the lead
- **Result:** `D:\AnimeArt\HeroGacha\work\lin-run\lin-run-head-down.patch` (`Fighter.cs`, `RunCheck.cs`). Applies to this branch (`dea6ae6`) and to the fight team's folder with its uncommitted edits. `Tools/compile.sh` passes. `Tools/sim/run.sh posture` (key poses, no recording): Lin's head ahead 1.3-1.5 before, 10.6-12.0 after; neck 4.8 before, 7.7-9.0 after; others unchanged; all head lines ok. Not checked: Unity, the recorded run, how it looks. No new assets.
- **Next step:** after the OK: `git apply --ignore-whitespace` the patch, commit. In Unity look at Lin running and the `run of Lin` line of `touch`.

Owner's reference photo (never into Git): `D:\AnimeArt\HeroGacha\work\lin-run\owner-head-down-2026-12-27.png`.
