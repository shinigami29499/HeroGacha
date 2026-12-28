- **Task:** "fix lin running motion. head tit down a bit like a boxing master. need to kee head down" (owner, 27 December 2026)
- **Status:** ready, since 27 December 2026
- **Plan:**
  1. [x] Read rules and run code
  2. [x] Fight lead's OK: apply on top of `16c2fd3`
  3. [x] Merge `16c2fd3`, apply the change (`Fighter.Present`, `RunCheck.cs`)
  4. [x] Compiled outside Unity, measured in the simulator
  5. [x] READY to the lead
- **Result:** commit `2c5c9ea`. `Tools/compile.sh` passes, `Tools/comments.py` silent. `Tools/sim/run.sh posture` (key poses, no recording), teams lin and mixed: Lin's head 10.6-12.0 degrees ahead (before 1.3-1.5), neck 7.5-9.0 (before 4.8), all lines ok. Not checked: Unity, the recorded run, how it looks. No picture. No new assets.
- **Next step:** test lead: watch Lin running in Unity, read the `run of Lin` and `run of the leader (warrior)` lines of `touch`.

Owner's reference photo (never into Git): `D:\AnimeArt\HeroGacha\work\lin-run\owner-head-down-2026-12-27.png`.

Closed, 27 December 2026: READY sent to the design lead; nothing half done, no program running. The patch in `D:\AnimeArt\HeroGacha\work\lin-run\` is the first draft only; commit `2c5c9ea` is what counts.
