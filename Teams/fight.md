# Fight team

Written by the Fight team lead only (rules: "Teams" and "Write it down as you go" in WORKING.md). Last change: 28 December 2026, evening: **handoff, nobody holds the team now.** The longer rows of finished work: `git show 963136c0:Teams/fight.md`; the history before that: `git show 1ccd934:Teams/fight.md`.

- **Held by:** nobody. Last lead: orca_session_id:89cba57f-d86f-4a27-baac-6b48d1243251 (Orca, folder `Orca-HG-fight-lead`), stopped on 28 December 2026 because the owner said: "start wraping up for claude session. delete all un use claude session" (`msg_1b5748a9377b`).
- **Area:** rules, skills, effects, ground markers, camera, their checks. Briefs of the main session: `D:/AnimeArt/HeroGacha/work/briefs/common.md` and `fight.md` (the first one is still right about limits)
- **Running programs, monitors, workers:** none of this team. The main folder was given back on `main`, without a lock of ours.

## Start here

Three pieces of work are written and wait for one Unity turn of about an hour. **None of them has run in Unity.** They exist only as local branches in the repository on this PC (`git branch`); GitHub has only `main`.

| Branch | Holds | Built on |
| --- | --- | --- |
| `claude/fight-lead-2` | only this note and the helper scripts `Tools/touch.sh`, `Tools/film.sh`, `Tools/sim/one.sh`, `Tools/look/near.py`. Nothing of the game; may go into `main` at any time | `main` 1.20 (`1f6f72f`) |
| `claude/celestia-body` | Celestia's own body with the export of the design lead (`0927158`) and the staff rules | the one above |
| `claude/body-and-light` | the same, and the new heal beam, and Lin's soft fire. For the films | `claude/celestia-body` |
| `claude/soft-light`, `claude/soft-fire` | the beam alone (`cd3f890`), the beam and the soft fire (`17fd0bf`), without the body, if they are to ship apart from it; `main` 1.20 is not in them | `main` 1.19 |

Next step: ask the release lead for the turn (they had booked it as the next one after the interface team, `msg_fa0a25c3fa23`), then follow "The next Unity turn" below.

## Open tasks

| Task | The owner's words | State |
| --- | --- | --- |
| **Celestia's own model into the game** (goes first) | 28 December: "The physic on her sleeve and staf still bad. Do some resarch, throe in game for now. Refind after rseach". That is the yes for the game, passed on by the main session (`msg_66ecec0b9893`) and the design lead (`msg_ad94a8db6923`) | Plan `Design/celeste/model/PLAN.md`, steps 1 to 5 are done, step 6 (look at it in Unity) is open. The setup makes her prefab (menu Game / Build Celestia, `bash Tools/live.sh healer`, also at the end of every full build); `HealerFighter.cs` moves her on her feet, she walks and never runs; in the air and on the floor she moves like everybody, the staff lies beside her. The staff rules are on (`Celeste.Staff`). The old dress is gone (`HolyDress.cs`, `celeste.png`, `celeste_dress.py`). Rounds over 24 mixed fights: 10.75 with the staff rules off, 10.63 on (chance). Better cloth and staff physics come later, as an own task. The release lead updates `ASSETS.md` when it ships |
| **Celestia's effects in the manner of the dragon**, first the beam of Third Light | 28 December: "Celestia vfx need rebuild to match current vfx style. Refer the dragon" / "From now the dragon is a perfect design" / "Need better holy beam when doing 3rd lightf" / "celestia healing effet just need a holy vertical beam on target. no need a flower effect" / "Reduce aoe of celestia vfx" / "No need a flower on projectile impact" | Only the beam is drafted (`HolyArt.Heal`, `Coil`, `Stream`; `Stream` in `Holy.shader`), used by every heal of hers: a gold column with a pale heart that drains into the ally, two ribbons that never cross the face, small rising drops, narrower on the floor. Not begun: bolt, Sanctuary, Return to Light, vow, hits, marks. For them: smaller on the ground; where a ring shows a real reach (Sanctuary, vow) picture and rule shrink one size class together, with the balance before and after; where a shot hits only a small soft burst, no flower. They start after the owner has said yes to the beam |
| **Soft fire on Lin's hands and steps** | 28 December, to the design lead: "Some fire effect of lin is too sharp. Fire hand and step. Fire should be soft, like that dragon vfx. Fire like her character. Powerful but gentl" | Drafted. `Threads.Lay` with `many` 0 is one soft flame in the tones of the dragon (`Flame` in `Thread.shader`), used by `Flames.Lick` (hands, feet) and `Footfire.Lay` (steps). Blows, dome and burning enemies keep their thin threads. When it ships, ask the release lead to correct `START.md`: "every strip needs pointed ends" no longer holds, the dragon is the reference |
| **Playground: common moves on a plain model** | 28 December, to the interface lead: common moves are shown once on a plain base model under "Common", each hero lists only their own, the row "Once / Over and over" goes, the button area is new | Nothing is built, and nothing is to be built before the owner has picked a drawing (`D:/AnimeArt/HeroGacha/interface/pictures/playground-common-choices.png`). Answered to the interface lead (`msg_1cf427b32445`): the same on everybody are Knockdown, Down, Get up, Launch, Slam, Defeated; not the same are Walk (Celestia), Run (Celestia never), Light hit (Lin, Celestia), Push back and Stun (Celestia). Proposed: "Common" shows the base version, a hero lists a common move again only where theirs differs. The plain model would be a `Hero` for the code with its own prefab, loaded like Celestia's in `Arena.Of`; the design lead makes it. The fight team writes `Playground.cs`, `PlayMoves.cs`, `Orders.cs`, `PlayCheck.cs`; the interface team the screen, key names and order |
| **Small checks to see once in Unity** | | `touch daze,reactions`: "daze, knocked away" was never judged before, because the fighter still had the breath after the stun before it; the dome check now waits for a free enemy |

**Waits for the owner:**

- the look of the beam, of the soft fire and of Celestia's body, as films from the running game; the design lead judges them first
- whether the arcs of Lin's blows shall become soft too, once they have seen hands and steps
- the pick of the playground drawing
- attacks of the knight and the assassin and drafts of other heroes (**a new class is never filled in by guessing**, CLAUDE.md), a second move for Celestia's staff

Waits for design: poses for "Lose, Draw, Injured" in the playground.

## The next Unity turn

1. Outside Unity first: join `main` if it moved, then `bash Tools/compile.sh`, `Tools/comments.py`, simulator.
2. `bash Tools/turn.sh begin claude/celestia-body "fight lead: Celestia's body"`, start Unity if it is closed, wait until `bash Tools/live.sh state` says "playing False", then `bash Tools/live.sh refresh` and `bash Tools/live.sh healer` (builds only her prefab).
3. Unity makes the `.meta` files of `Assets/Celeste`, `HealerFighter.cs` has one already. Copy them from `E:/Project/HeroGacha/Assets/Celeste` (and `Assets/Celeste.meta`) into the own folder and commit them on `claude/celestia-body`; delete them in the main folder before that commit is taken there or the turn ends, otherwise Git refuses.
4. `bash Tools/touch.sh "celeste,playground,daze,reactions,skills of a hero,buttons and menus" <copy>`. The line `celeste: called Celeste` must say "her own body ok" and give how far the second hand is off the staff (at most 3 cm).
5. Look at: cloth and sleeves, grip, the side she faces west, lying, standing up, her size beside Lin. Cost: `bash Tools/measure.sh <label> "fight"` on `main` and on the branch.
6. Films. `film.sh` shows only Lin (`FilmCheck.cs` starts the playground with her), so a film of Celestia needs a small addition there. Her light alone: `bash Tools/live.sh holy`, pictures in `Logs/holy`.
7. For the looks: `git -C E:/Project/HeroGacha merge -q --ff-only claude/body-and-light`, refresh, film the beam with the dragon beside it, and Lin's hands and steps. Limits for effects: brightness changes by at most 8 % between two pictures, little overdraw, no new draws, faces and bars stay readable.
8. `bash Tools/turn.sh end`, close Unity if we opened it. Films go to the design lead **before** the release lead gets a READY; the owner sees them through the main session.

Outside Unity the drafts can be seen with `bash Tools/look/run.sh beam`, `steps` or `kick` and `Tools/look/near.py`. Pictures of today: `D:/AnimeArt/HeroGacha/work/soft-light`; the dragon from the real game: `D:/AnimeArt/HeroGacha/work/poses-skills/game-6daaf03`. Largest step of brightness in the preview: beam 1 %, steps and hands under .2 %.

Known in the simulator and no fault: `daze` "off the floor", one `dome mixed` distance of the knight, `holy` "called Healer 5".

## Done and out on 28 December

Zoom and Lin's guard as a triangle 1.14; kicks, flying knee, motion in the air, hands up to block, Fire Dome, light sources 1.16; critical hits 1.17; burn levels with their own time 1.18; Third Light only heals 1.20. Two real fingers on the zoom were never tried. Nothing of these was tried on a phone.

Numbers to compare with, rounds over 24 fights: five Lins 12.21, mixed team 10.79. `Kit.Often` .15 and `Kit.Times` 2 for criticals, the assassin keeps 25 %, giants never. `Hero.StacksLast` 6 s, `Hero.BurnLasts` 8 s for one level of burn, its damage fixed when it is made; 8 s because the burn then does as much damage in a round as before.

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
3. **Unity, only in our turn.** The release lead keeps the queue: ask with a `question`, wait for the window. Then `bash Tools/turn.sh begin <commit> "fight lead: ..."`, `bash Tools/live.sh refresh`, `bash Tools/touch.sh "<parts>" <copy>` (runs them, waits, shows every WRONG; `bash Tools/live.sh touch <parts>` with an unknown name lists the parts), `bash Tools/turn.sh end`, tell the release lead at once. If Unity is closed: `"C:/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Unity.exe" -projectPath E:/Project/HeroGacha -logFile E:/Project/HeroGacha/Logs/editor.log` in the background. Stop a run before the next one. After new key poses or recordings one `live.sh build` is needed.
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

No worker is at work. All worker sessions are closed (folders kept). Branches that wait: "Start here" above; these older ones are not in `main` either, and nobody has checked again whether something in them is left to take: `claude/guard-chin`, `claude/lin-posture`, `claude/no-stick`, `claude/pose-shot`, `claude/pose-shot2` (the last two hold a temporary shot routine). Trial branches with measurements only, never to be joined: `claude/perf-try1`, `claude/perf-try2`, `claude/perf-base`, `claude/perf-join`; deleting them needs the owner's yes. `Teams/work/perf.md` stays: `Teams/release.md` points to it.
