# Test team

Closed: testing moved into the teams (main session, 28 December 2026). The release lead takes over.

- **Held by:** local_7d82a21d-3bea-4bc0-a823-d90fd629ab12 (release lead), since 28 December 2026, 00:35, from local_7a698b2b-ecad-45ca-8cbc-7bb147924780 (test lead)
- **Task:** "test and ship what is merged" (from the main session, 27 December 2026)
- **Status:** handed over. **Nothing pushed**, no build has passed. Last pushed game code is older than all of this.
- **Result:** `11caecd` (holds everything READY up to fight `5bca802`): `touch` 904 ok, 19 WRONG, 0 exceptions; `combo` 0 WRONG; `show` 224 pictures, 0 exceptions; `demo` **not to be trusted** (its log is a copy of the `touch` log, cause unknown): run `demo` again.
- **Next step:** wait for fight fixes of the lines below, then merge, build, `touch`, `demo`, `show`, `combo`. Pass: push `main`, APK, notes. If one branch keeps the set failing: take it out, ship the rest.

## The main folder `E:\Project\HeroGacha`

- On `main` (`6a97dbf` at 00:35), 186 or more commits ahead of `origin/main`. After `11caecd` only notes and rules were added.
- Built from `11caecd`. Unity is open (processes 27892 and 5760), left in plain play mode. Never open a second one. Unity was started by the test lead as a background program of its session: **it may close when that session closes**. Then start it again: `"/c/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Unity.exe" -projectPath "E:/Project/HeroGacha" -logFile "E:/Project/HeroGacha/Logs/editor.log"`.
- Uncommitted, never commit: `Fight.unity`, `Arena.asset`, `loop.mp4.meta`, `ProjectSettings`, `Packages`, `Assets/_Recovery` (left by Unity after it was closed; deleting needs the owner's yes), `CLAUDE_GLOBAL.md`, `SESSIONS_HANDOVER.md`.
- Commit at the first push: the `.meta` files of Lin's four squares in `Assets/Art/lin` and `Assets/Game/HudPlay.cs.meta`.
- No other program of the test lead runs. No Blender runs.
- `Logs/run-tests.sh <folder> touch demo combo show` runs the tests one after the other (stops play first, waits for `playing False`). Its `demo` wait is the part that gave the copied log. It also makes `Logs/.teststart`.
- A build said `build ok` although the editor was playing and the log said "Stop the game first": read the log after a build.

## Waiting, not tested

- Fight `2f07e6f` on `claude/rules-30db51` (also in `claude/dazzling-noyce-362a2c`), READY: Dragon Flame pulls up around where Lin starts; knock and stun reactions (`Reactions.cs`, `Design/REACTIONS.md`); new part `reactions` in `touch`; six new playground buttons. Check: whirl travelling with her leap, Throw, Launch, Slam in the playground, do the buttons fit. It does not answer the lines of `94b5087`. The fight lead's account limit was reached.
- Not READY to the test lead: interface help book commits (`11024c5` and before, worker), Celestia's model `fc07d78` (needs the owner's yes).

## WRONG lines of `11caecd` (`Logs\live-11caecd\touch.txt`)

1. `status flinch: stunned False, control bar SHOWN`
2. `status too much poison, bar` and `block`: `segments 0.655 of life 0.821`
3. `flinch hero, heavy blow during an own blow (Flinch, hit3, stunned False)`
4. `hits alone` strong 88 %, holy 115 % of the body (old, comes and goes)
5. `marks: lightning ... seen for 2.08 s`
6. `picture of area: no such word` (`BookCheck.cs` looks for the word "area"; interface's check, fight's text)
7. `knight nobody fights: ranged shoot at him in 267 of 268 pictures`
8. `hand to hand: 1 left a duel for somebody from afar`
9. `areas: rim against the reach: Attack Circle 4.2 %` and more
10. `crowd: ... at most 36.7 cm at once (Celeste, stance)`
11. hips in every run line (0.66 to 1.14, healer 0.78); healer neck -9.6
12. `celeste, Sanctuary: cleansed both`, `the petals let ... 100 % to the ally`

Also `cyclone: not judged (only 2 enemies ...)` in both places. Gone since `f0c4a06` (33 WRONG): the `lin` and `playground` parts giving up, camera sideways, leap, ground rim, dome of the knight, locks.

## For START.md at the push

The texts in `STATE.md`, "For the notes at the next merge", the Fire Dome rule, and:
- Fire threads: `Threads.cs` and `Thread.shader` draw fire as many thin streaks in five tones; first used by the cyclone (`Whirl.cs`). `Tools/look` shows it outside Unity.
- Areas have three sizes, 1.4, 1.9 and 2.4 m (`Sizes.cs`, `Design/FIGHT.md`). Dragon Flame pulls up within 1.4 m and hits within 2.4 m. The older "pulls 2.8 m, slam 2.5 m" is out of date.
- Rising Flame is a chain of punches or of kicks by chance, equal in time and damage. Celestia's heals are a vertical beam; Return to Light: call 1.55 s, landing 0.75 s; Sanctuary and Unbroken Vow knock away.
- Counters answer shots only from enemies within reach; the word Counter no longer pops up. Every stun lasts exactly 1.5 s. Fighters step instead of sliding when pushed. Warriors dash to a new enemy and break up an assassin's dash; assassins hunt the weakest enemy in the back; support heroes walk.

## Older runs of the night

Logs in `E:\Project\HeroGacha\Logs\live-<commit>\`: `64d09d6` (8 WRONG), `a07e605` (8), `94b5087` (10), `f0c4a06` (33). Pictures of Lin's head-down run: `live-f0c4a06\lin-run-before-after.png` (sent to the design lead).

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
- 23:45 `touch` of `11caecd`: 904 ok, 19 WRONG. 00:30 `demo` (log not trustworthy), `combo` 0 WRONG, 00:31 `show`. 00:32 game left in play mode.
- 00:35 handed over to the release lead.
