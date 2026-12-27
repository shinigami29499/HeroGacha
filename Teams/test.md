# Test team

Test lead: merges READY branches into the main folder, builds and tests in the Unity window, pushes `main` after a pass, keeps `START.md` and `ASSETS.md` up to date. Writes no game code. `STATE.md` belongs to the main session.

- **Held by:** local_7a698b2b-ecad-45ca-8cbc-7bb147924780 (test lead), since 27 December 2026, 21:35
- **Task:** "test and ship what is merged" (from the main session, 27 December 2026)
- **Status:** working, since 27 December 2026, about 23:35. Unity window in use, Blender must wait.
- **Plan:** 1. log [x] 2. `64d09d6` [x] 3. `76573f3` [x] 4. `94b5087` [x] 5. `f0c4a06` (+`2c5c9ea`) [x] 6. `11caecd` (+`5bca802`) running 7. if pass: commit untracked `.meta` files, push, tell the release lead (APK), notes, push. If one branch keeps everything failing: take it out, ship the rest 8. tell the Celestia worker and design lead when Blender is free
- **Result:** **nothing pushed yet.** `94b5087`: `touch` 10 WRONG. `f0c4a06`: `touch` 33 WRONG (lin and playground parts gave up: role movement `16c2fd3`), `demo`, `combo`, `show` clean. Logs `Logs\live-<commit>\touch.txt`. Lines sent to the fight lead. Lin run pictures sent to the design lead.
- **Next step:** read `Logs\live-11caecd\` when the run ends. A run by hand: each test after `live.sh stop` and `playing False`; `touch` ends with `--- end` in `Logs/demo/progress.txt`, `demo` and `combo` write `Logs/demo/log.txt`, `show` writes `Logs/show/done.txt`.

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
- 23:00 Blender face run ended. 23:09 `touch` of `94b5087`: 932 ok, 10 WRONG. Sent to the fight lead.
- 23:11 `demo`, `combo` (0 WRONG), `show` of `94b5087` done. 23:12 merged `2c5c9ea` as `f0c4a06`, comments check clean, build ok, all four tests started (`Logs/live-f0c4a06/`).
- Rule from the main session (WORKING.md, "Taking over and shipping", point 6): after every passed test and push, tell the release lead (local_7d82a21d-3bea-4bc0-a823-d90fd629ab12) to ship an APK and give it the Unity window when it asks. Do not hold a passed state back for newer work. If one branch keeps the whole set failing, take it out and ship the rest.
- Queued: fight `5bca802` on `claude/rules-30db51` (three area sizes `Sizes.cs`, Dragon Flame pull-up mark, Rising Flame chains, beam heals, Return to Light, knock away, swirl with height). Merge after the run of `f0c4a06`. Check: `Area.shader` not pink, both marks told apart, swirl with bars readable and frame rate on a full court, Celestia's call, float and landings, both Rising Flame chains (poses "snap", "low"). Notes text: "Areas have three sizes, 1.4, 1.9 and 2.4 m (`Sizes.cs`, `Design/FIGHT.md`). Dragon Flame pulls up within 1.4 m and hits within 2.4 m. Rising Flame is a chain of punches or of kicks by chance, equal in time and damage. Celestia's heals are a vertical beam; Return to Light: call 1.55 s, landing 0.75 s; Sanctuary and Unbroken Vow knock away." The older "pulls 2.8 m, slam 2.5 m" line is out of date.
- 23:30 `touch` of `f0c4a06`: 33 WRONG. 23:32 merged `5bca802` as `11caecd`, build ok, four tests started.
