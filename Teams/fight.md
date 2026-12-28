# Fight team

Written by the Fight team lead only (rules: "Teams" and "Write it down as you go" in WORKING.md). Last change: 28 December 2026, 13:35. Rewritten as a handoff; the long history until then: `git show 1ccd934:Teams/fight.md`.

- **Held by:** orca_session_id:89cba57f-d86f-4a27-baac-6b48d1243251 (Fight team lead in Orca, branch `claude/fight-lead-2`), since 28 December 2026, 13:40, from orca_session_id:005b64a7-58ac-478e-b687-ccf2f0b8c7e3 (retired: its history had grown over 150k)
- **Area:** rules, skills, effects, ground markers, camera, their checks. Briefs of the main session: `D:/AnimeArt/HeroGacha/work/briefs/common.md` and `fight.md` (the first one is still right about limits)

## Open tasks

| Task | Where | State and next step |
| --- | --- | --- |
| **Lin's kicks, flying knee, motion in the air** (owner, 28 December: "Lin need better flying knee / Airborn need better motion / Lin attack 2 convert to 2 kick 1 punch chain instead of current / Change current kick to be more like karate round house kick for attack 1. Do some research on it") | the lead itself, `claude/fight-lead-2`; brief `D:/AnimeArt/HeroGacha/work/briefs/lin-kicks-knee-air.md` | **out in 1.16 (`main` at `95aaa5c`)**; READY sent 28 December, 16:10, tested in Unity 15:00 to 16:05, design passed all; waits for the release lead. Films: `D:/AnimeArt/HeroGacha/work/fight-turn-2026-12-28/films` |
| **Lin raises her hands to block** (owner, 28 December: "Lin block posture is same with combat. She should raise hand to block the attack if it is triggered as default block") | the lead, `claude/fight-lead-2`, same batch as the kicks | **out in 1.16 (`main` at `95aaa5c`)**; READY sent 28 December, 16:10, tested in Unity 15:00 to 16:05, design passed all; waits for the release lead. Films: `D:/AnimeArt/HeroGacha/work/fight-turn-2026-12-28/films` |
| **Fire Dome** (owner, 28 December: "Lin dom now pushed back attacker only instead of stun / Add tooltip for deflect / Dom now immune to crowd control") | rules: the lead, `claude/fight-lead-2`, after the kicks; words: interface lead, their branch | **out in 1.16 (`main` at `95aaa5c`)**; READY sent 28 December, 16:10, tested in Unity 15:00 to 16:05, design passed all; waits for the release lead. Films: `D:/AnimeArt/HeroGacha/work/fight-turn-2026-12-28/films` |
| **Light sources** (owner, 28 December: "Fix light source. Fire and holy beam is light source. Them before tint by battle ground color is bad. Plz fix this") | worker (subagent), `claude/light-sources`; brief `D:/AnimeArt/HeroGacha/work/briefs/light-sources.md` | **out in 1.16 (`main` at `95aaa5c`)**; READY sent 28 December, 16:10, tested in Unity 15:00 to 16:05, design passed all; waits for the release lead. Films: `D:/AnimeArt/HeroGacha/work/fight-turn-2026-12-28/films` |
| **Critical hits** (owner, 28 December: "Critchance base set to 15% critdame base set to +100% currnet damage") | the lead, `claude/fight-lead-2` | **PASS** in the shared turn (`d0a492d`, 0 WRONG in 599 lines, film seen); **out in 1.17 (`main` at `11676ad`)**. `Kit.Often` .15, `Kit.Times` 2; assassin keeps 25%, giants never. Rounds over 24 fights: five Lins 11.96 before, 12.29 after; mixed team 10.88 before, 10.96 after. In the same commit: after a launch the arms sink with the knees (hands at most 10 cm in a picture, before 17; `Fighter.Settles`), and the playground check sets its own 60 steps a second, so its 420 s fit in a long list too |
| **Burn: levels keep their own time** (owner, 28 December: "Change game logic. Burn stack reset duratuon when reapply. Burn dot not, but now burn longer to make up for lost dps, each burn now have it own duation. Ui show the longest") | the lead, `claude/fight-lead-2` | tested in Unity on 28 December, 17:36 to 17:55 (`933a6cb`, with the time line on the burn sign of the interface lead, `a060071`): `lin`, `status`, `text`, `skills of a hero`, `playground`, `buttons and menus`; **Out in 1.18 (`main` at `c37bba9`).** `Burn.cs`: `Hero.StacksLast` 6 s, `Hero.BurnLasts` 8 s for one level, its damage fixed when it is made. Why 8: in rounds the burn does 8.2 damage a second (five Lins, before 8.2) and 6.1 (mixed, before 5.8); at 6 s 7.5 and 5.2, at 10 s 8.4 and 6.3. Rounds over 24 fights 12.29 before, 12.21 after; mixed 10.96, 11.00. One enemy that never falls, 30 s: 112 before, 104 after, mixed 104, 95; 90 s: 179, 117, mixed 168, 99, because levels no longer pile up without end (`bash Tools/sim/run.sh tough 0 6 lin 30`). Words agreed with the interface lead, in the same commit. |
| **Soft fire on Lin's hands and steps** (owner, 28 December, to the design lead: "Some fire effect of lin is too sharp. Fire hand and step. Fire should be soft, like that dragon vfx. Fire like her character. Powerful but gentl") | the lead, `claude/fight-lead-2` | begun. Softer, rounded, flowing shapes like her dragon, still strong; say what else changes with the shared flame; this order beats "every strip needs pointed ends" of START.md; the owner sees it in the running game before it counts |
| **Small things for the next batch** | the lead | arms on the landing and the limit of the part "playground": done in `bf1ac63`. Stick: comments put right; the "led" branch in `Hero.cs` stays, because `RunCheck`, `LightCheck` and `FilmCheck` move her with it (`TouchPad.Demo`); no player reaches it. Mended after that turn, only in checks, to be seen in the next Unity turn (`touch daze,reactions`): "daze, knocked away" was never judged, because the fighter still had the breath after the stun before it; the dome check waits for a free enemy |
| **Zoom** (owner, 28 December: "Add pinch and zoom") and **Lin's guard as a triangle** (owner, the same day: hands too close to the body) | `claude/fight-lead`; `CamDrag.cs`, `FollowCam.cs`, `CamCheck.cs`, `Foe.Appear`; `Poses.Boxer`, `Cover`, `CoverJolt`, light hits in `Fighter.cs` | Out in 1.14 (`50db466`, `main` at `b5b49af`). Seen in Unity 28 December, 13:29 to 13:41; design judged the films (`D:/AnimeArt/HeroGacha/work/lin-posture/unity-triangle-50db466`) and said yes. Next: nothing, unless the owner comes back. Two real fingers were never tried |

Waiting for the owner, nothing to do before: attacks of the knight and the assassin and drafts of other heroes (**a new class is never filled in by guessing**, CLAUDE.md), `Celeste.Staff` (off until her new model has the owner's yes), a second move for Celestia's staff, poses for "Lose, Draw, Injured" in the playground (design).

## The zoom, decided by the lead

- Two fingers on the free part of the fight; the size stays, also in the next round, until the app is closed. The camera goes on following and goes on widening by itself when the team spreads: the player's size is a share of the camera's own.
- 3.1 to 8.5 m of picture height (by itself 4.7 to 6.7, so a spread team can still be seen from further away). In a close picture the camera keeps the leader in it: by itself it looks at the middle between everybody, which was empty floor.
- In a wide picture the place where later enemies come in (7.5 m from the middle, `Arena.Outside`) is seen. They take shape there in half a second (`Foe.Appear`), instead of coming in further out: the zoom must not change the fight.
- Close to the camera's own size (5 %) it takes that again, so the player finds the way back. The finger left over after a pinch does not drag. A finger that rests on the stick or a button never counts. One finger's drag comes back as before.
- On a PC the wheel does the same, so that it can be tried without a phone. `TouchPad.cs` was not needed. Two real fingers: only a phone can try them.

## Decisions that hold

- **Player text is not ours to reword** (owner, 28 December 2026): the words of the interface lead (tooltips, help) and of the story lead (story) are final and go into the game unchanged. If a change of ours makes a text wrong or needs a new one, the interface lead writes it; we put in exactly what they send.
- Owner, 28 December: "not ask for obvious and to do when confident that it suit my style best, for now I dont want to baby sit too much". Decide, and name it in READY. Judge every ask first (CLAUDE.md).
- Performance: never less smooth, no lower frame rate in a fight, nothing may look or play differently. A gain that costs looks is listed, not taken. One change at a time, each with its number. No battery figure without a phone (none was ever connected).
- The hair job (first Burst job of the game) is out with 1.13; its proof: `perf fight sway`, furthest .89 mm from the old code, rounding. The performance job of the owner is done.
- Performance, tried and dropped: outlines and shadows drawn in one go (`74975e3`): set-pass calls 379 to 109, but graphics time 1.96 to 2.82 ms, each half about .4 ms, cause unknown. SMAA off: no gain measured, thin lines rougher. Flames in a job: `Teams/work/perf.md`.
- Performance, proposed to others: fight drawn behind opaque pages and 30 pictures a second on still pages (interface); pictures with mips and sides that are no powers of two are raw on Android, ASTC 4x4 would save about 36 MB (release).
- Only a knight raises the shield; everybody else blocks with the stance. Front angle: knight 180, warrior 150 degrees; only light blows (`Design/FIGHT.md`, `Design/TARGETS.md`, `Design/REACTIONS.md`, `Design/MOVEMENT.md`, `Design/MOTION.md` hold the rules).
- Lin stands in place while she strikes; the dash brings her to the enemy. Her dome leaves no crater, the slam of the ultimate does.
- Walking steps at 1.7 and 2.2 m/s are a person's, scaled (.94 and 1.06 legs), longer than the table in `MOTION.md`, and do not slide. Arms sink onto floor or body after the recorded fall (`Fighter.Sink`).

## Key files

`Fighter.cs` (body, blows, reactions), `Hero.cs`, `HeroCounter.cs`, `HolyHero.cs` and `Celeste.cs` (Celestia; code keeps the old name), `Foe.cs`, `Arena.cs` (rounds), `Targets.cs`, `Locks.cs`, `Ranked.cs`, `Runner.cs` (gait), `Footwork.cs` (feet), `Daze.cs`, `Poses.cs` and `PosesSkills.cs` (design's), `MoveSet.cs` (recordings), `Fx.cs`, `Blaze.cs`, `Flames.cs`, `Thrust.cs`, `Forge.cs` (fire), `Sway.cs` (hair, Burst job `Mane`), `FollowCam.cs`, `CamDrag.cs`, `Playground.cs`, `Orders.cs`, `PlayMoves.cs`. Checks: `Autopilot.cs` (parts of `touch`) and the files ending in `Check.cs`. What fire needs to look detailed: `Teams/work/fire-vfx.md`.

## How to check

1. **Outside Unity, always:** `bash Tools/compile.sh`, and `D:/AnimeArt/env/Scripts/python.exe Tools/comments.py </dev/null` before every commit: many files hold several statements in a line, a `//` in the middle switches off the rest and nothing warns of it.
2. **Simulator** (`Tools/sim`, README there): `bash Tools/sim/run.sh build`, copy `Logs/sim/out` away, run several at once. Expected rounds: `lin 8 400` 12.00, `mixed 8 400` 10.88. `posture 1 5 lin|mixed` needs `GAIT=E:/Project/HeroGacha/Assets/Generated/Moves.asset`. It holds neither hair nor materials nor the camera.
3. **Unity, only in our turn.** The release lead keeps the queue: ask with a `question`, wait for the window. Then `bash Tools/turn.sh begin <commit> "fight lead: ..."`, `bash Tools/live.sh refresh`, `bash Tools/live.sh touch <parts>` (an unknown name lists them), progress in `Logs/demo/progress.txt` until `--- end`, look for WRONG and exceptions, `bash Tools/turn.sh end`, tell the release lead at once. If Unity is closed: `"C:/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Unity.exe" -projectPath E:/Project/HeroGacha -logFile E:/Project/HeroGacha/Logs/editor.log` in the background. Stop a run before the next one. After new key poses or recordings one `live.sh build` is needed.
4. **Films:** `bash Tools/live.sh "film side,A,B"`, result `Logs/film`. Films do not show afterimages.
5. **Performance:** `bash Tools/measure.sh <label> "fight"`; words `fight crowd pages where sway nosmaa nomsaa nohdr nopost`. Compare only runs with the same line "same fight"; the first run after a start of Unity may differ. `perf fight sway` compares the hair with the old code.
6. After joining code that was already tested, run only the parts it touches; the full `touch` before a big release.

A WRONG line is often the check and not the game: look at how it measures, compare with `Logs/live-*/progress.txt` of older runs, and say which one it was.

## Known, not looked into

- Rare: "locks", 4 or 5 pictures of 45000 to 64000 in which a locked enemy fights somebody outside the lock. `holy` "Sanctuary: cleansed both" now and then in the simulator (another ally was covered).
- When Lin evades on her way to a blow, the way takes about .95 instead of .55 s.
- `touch` with "playground" after parts like "ball", "text" or "daze" runs in real time and not at the fixed step, so it needs longer than its 420 s, gives up at the healer, and "light hit" after it fails too (the healer is still on the field). Run "playground" alone (183 s). A run that gave up leaves its listeners: restart Unity or compile.
- The editor keeps static values between plays: after a hung test, compile or restart.

## Workers and branches

One worker is at work: light sources (above). All worker sessions are closed (workspaces completed, folders kept). Trial branches with measurements only, never to be joined: `claude/perf-try1`, `claude/perf-try2`, `claude/perf-base`, `claude/perf-join`; deleting them needs the owner's yes. `Teams/work/perf.md` stays: `Teams/release.md` points to it.
