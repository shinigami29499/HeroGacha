# Test team

Test lead: merges READY branches into the main folder, builds and tests in the Unity window, pushes `main` after a pass, keeps `START.md` and `ASSETS.md` up to date. Writes no game code. `STATE.md` belongs to the main session.

- **Task:** "test and ship what is merged" (from the main session, 27 December 2026)
- **Status:** working, since 27 December 2026, about 22:40. Testing `9eafae0` (fight `bf6aa5a` with interface), merged locally with the fix `9fa256e` as `94b5087`.
- **Plan:** 1. log [x] 2. build [x] 3. four tests on `64d09d6` [x] 4. merge `76573f3`, build, four tests [x] 5. fix from the fight lead: merge, build, four tests 6. if pass: commit untracked `.meta` files, push, notes, push 7. tell the Celestia worker and design lead before and after each run
- **Result:** **FAIL, not pushed.** Main folder at `a07e605` (all READY work merged). `touch` 830 ok, 8 WRONG, 0 exceptions; `demo`, `combo`, `show` clean. The game is left running in the Unity window (plain play).
- **Next step:** when no `blender.exe` runs: `live.sh touch`, then `demo`, `combo`, `show` (each after `live.sh stop` and `playing False`). Build of `94b5087` is done and ok.

Pass: builds, all four run to the end, no exception, no new WRONG line. Fail: exact lines to the area lead, no push.

Do not commit in the main folder: `Fight.unity`, `Arena.asset`, `loop.mp4.meta`, `ProjectSettings`, `Packages`, `Assets/_Recovery`, `AGENTS.md`, `CLAUDE_GLOBAL.md`, `HEROGACHA_*.md`, `SESSIONS_HANDOVER.md`.

Commit at the push: the `.meta` files of Lin's four squares and `Assets/Game/HudPlay.cs.meta` (its `.cs` came without it).

## `touch` of `a07e605`

Log and pictures: `E:\Project\HeroGacha\Logs\live-a07e605\`. Run of `64d09d6`: `Logs\live-64d09d6\`. Run before: `Logs\live-6e51fab\`.

In both runs of today:
1. `stun, hero` and `stun, enemy`: `asked for .3 s: 1.63 s WRONG` (probably the check, not verified)
2. `dome of the warrior / knight, against the stance on flat ground`: hips 2.8 / 5.3 cm, head 5.0 / 9.7 cm

Only in this run:
3. `knight nobody fights: ranged shoot at him in 303 of 304 pictures`
4. `ball, far, right: ... height at most 24.8 % off that of a true ball`

Also: `cyclone: not judged` on the open floor (pictures `cyclone0` to `cyclone3` missing). A Blender run was going since 22:08.

## For START.md at the push

The texts in `STATE.md`, "For the notes at the next merge", the Fire Dome rule, and from the fight lead: "Fire threads: `Threads.cs` and `Thread.shader` draw fire as many thin streaks in five tones; first used by the cyclone (`Whirl.cs`). `Tools/look` shows it outside Unity." and "The heal of Celestia's third attack is a holy beam (`HolyArt.Ray`), there after 0.3 s."

## Steps
- 21:40 `live.sh build` on `64d09d6`: ok. `touch` started.
- about 21:50 Unity ended with the restart of the main session, during `touch`. No crash in the log (`Logs/editor-ended-2150.log`).
- 22:00 Unity started again by the test lead, `refresh` and `build` ok, `touch` started again. Unity left `Assets/_Recovery/` behind (not committed, not deleted).
- 22:09 `touch` ended: 8 WRONG lines, 0 exceptions. Sent to the fight lead. `demo` started.
- 22:22 `demo` and `combo` of `64d09d6`: 0 WRONG, 0 exceptions. 22:23 `show` done. (First `demo` start did not run: play mode had not stopped. After `live.sh stop`, wait for `playing False` before the next test.)
- 22:23 merged `76573f3` into the main folder (`a07e605`, not pushed), compiled without errors, build ok, `touch` started.
- 22:37 `touch` of `a07e605`: 8 WRONG, sent to the fight lead. 22:39 `demo`, `combo`, `show` clean. Blender released.
- 22:40 merged `9eafae0` (holds fight `bf6aa5a`) as `f3c091b`, compile and build ok. Waiting for a Blender face run to end before `touch`.
- 22:49 merged the bug fix `9fa256e` (hidden blocks, `HudFade.cs`) as `94b5087`, build ok. Somebody had pressed Play after the first build, so that build said "Stop the game first" (log `Logs/editor-play-during-build.log`); stopped and built again. To check: blocks of the fight hidden in the playground and behind pages.
- Queued: fight `16c2fd3` on `claude/rules-30db51` (role movement and locking, `Design/MOVEMENT.md`). Merge after the run of `94b5087`. Check: Celestia's walk, assassin going round its target, Lin's short dash, a stopped assassin, `locks:` lines in `touch` ("hardly seen" is no fault). Notes text: "Warriors dash to a new enemy and break up an assassin's dash. Assassins hunt the weakest enemy in the back, stun it briefly and strike from behind. Support heroes walk."
- Queued: design `2c5c9ea` on `claude/dazzling-noyce-362a2c` (Lin runs with head tipped down; holds `16c2fd3`, so one merge takes both). Check: lines `run of Lin` and `run of the leader (warrior)`, eyes still on the enemy; send the design lead (local_4f44660a-4681-4433-bb4b-5434ae25ca4d) pictures of the run, before (`Logs/live-94b5087/show`) and after.
