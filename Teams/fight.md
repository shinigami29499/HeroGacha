# Fight team

Written by the Fight team lead only (rules: "Teams" and "Write it down as you go" in WORKING.md). Last change: 28 December 2026, 22:26: **Celestia's cape, her smaller Sanctuary and the pushes after her vow are built, not seen in Unity yet.** The longer rows of finished work: `git show 963136c0:Teams/fight.md`; the history before that: `git show 1ccd934:Teams/fight.md`.

- **Held by:** Claude Code session 13a8a54e-5fbc-413d-a5e3-23e4b0b92053 (branch `claude/fight-lead-3-bb67d8`), since 28 December 2026, 20:07, from orca_session_id:89cba57f-d86f-4a27-baac-6b48d1243251 (wrapped up on 28 December 2026).
- **Area:** rules, skills, bodies and motion of the heroes, camera, playground, the systems behind the screens, their checks. **Since 28 December, evening, the VFX lead owns how fire, smoke, beam, crater and ground marks look and are built**; handover: `vfx-handover.md` in the shared notes folder of the sessions. Briefs of the main session: `D:/AnimeArt/HeroGacha/work/briefs/common.md` and `fight.md` (the first one is still right about limits)
- **Running programs, monitors, workers:** none. The main folder was given back on `main`, without a lock of ours, Unity closed (28 December 2026, 21:43).

## Start here

**The corrections of 28 December (evening) are done and seen in Unity.** The owner had turned down Celestia's body and Lin's stance: "lin need posture fix. celestia is what the fuck bro?" They wait for the design lead's judgement of the films, then READY goes to the coordinator, who does not wait for the owner's yes any more.

| Branch | Holds |
| --- | --- |
| `claude/owner-fixes` (`3022137b`) | **goes out first:** the staff stays in Celestia's closed hand and falls with her, Lin's guard at the face like the owner's picture, rays instead of chevron arrows in the ground marks, dark outlines and hard colour steps on the crater, the new heal beam. **Without** the soft fire, which the owner turned down. After the refresh her body has to be made with `live.sh healer` |
| `claude/celestia-next` (`f7499dc2`, holds `claude/owner-fixes` and the UI writer's new line for the vow) | three wishes of the owner, passes in the simulator, **not seen in Unity**: the cape on her shoulders swings, Sanctuary as small as Lin's dome, Unbroken Vow with a jump to a safe place and three pushes. Numbers: `Design/celeste/CELESTE.md`, constants in `Celeste.cs`. Goes out after `claude/owner-fixes` |
| `claude/next-join` (`f29ec660`: also `main` 1.22, the new screens, the boards for the playground's list, the orange button sizes (`claude/interface-buttons-join`), `claude/celestia-next` and the grey body `Assets/Base`) | everything above plus the saved progress plus the playground and the home screens of the interface lead. Compiles, passes in the simulator, not run in Unity. The interface lead writes the new screens on it |
| `claude/progress-checked` (`ca29cfd3`) | saved progress, coins, levels, draws, chapters, missions, mail, shop, daily gift; checked by a second worker, who found and fixed seven faults. How to use it: `progress-contract-answer.md` in the shared notes folder of the sessions |
| `claude/fight-lead-3-bb67d8` | this note and the helper scripts, nothing of the game |

Next steps, in this order:

1. **One short film of Lin's guard, then READY for `claude/owner-fixes`.** The design lead approved all of it (28 December, 22:07) but wanted the near fist forward, off her mouth. That is done and measured in the simulator, not seen in Unity. It joins `main` 1.22 without a conflict.
2. `claude/celestia-next` in Unity (after the release lead and the interface lead): refresh, `live.sh healer`, films of the cape while she walks, turns, stops and casts, to both sides, of the vow and of Sanctuary; parts `celeste, areas, playground, daze, reactions, skills of a hero, buttons and menus`. Then the UI writer gets the numbers for the new tooltips of Sanctuary and Unbroken Vow.
3. **A new export of Celestia** from the design lead (asked 28 December, 21:55): cape with 2 rows of bones (now 1; with 3 it folds on itself), a staff head about 1.3 times as big. The head cannot be scaled alone in the game, the whole staff hangs on one bone. With it `OffHead` (now .272) and `HeadAt` (.51) in `HealerBody.cs` and the same two in `Tools/play_moves.py` must grow, for 1.3 to about .301 and .539; then `staff` and `celeste` again.
4. The grey body in Unity: on `claude/next-join` refresh, `live.sh common`, film it in the playground, commit the meta files of `Assets/Base`. With the new export of Celestia also look at her raised sleeve in "third light" at .70 and .75: a long cone that swallows the hand (design lead).
5. `claude/next-join` in Unity: `progress`, `playground`, `buttons and menus`, then all of `touch`. On a phone first of all a fresh install: is a new save written?
6. **The playground as a list** (the owner said yes on 28 December, through the coordinator). Our part is done in `Playground.cs`: `Act.tab`, Idle and Defeated for both heroes, Lin's headings (`f29ec660`; simulator only). The interface lead writes `HudPlay.cs`, `Hud.PlayTab` and the presses in `BookCheck.cs`; until then the old screen mixes Actions and Poses on Celestia's board. Then the part `playground` in Unity. The UI writer was told that the lines of Attack 1 (two punches, a kick) and Attack 2 (a punch, two kicks) do not match.

### `claude/celestia-next`, what was found (28 December, 22:05)

- **Cape:** it was stiff because each strip has one hinge and a strong spring. Two faults of the rules came out too: the front strip was pushed off a lowered arm to the wrong side, and nothing kept the cape off her trunk. New check in the simulator: `cape [rows]`, with the real rules of `HealerCloth.cs`. One row: ok for every button tried. Two rows: ok but for 2 to 4 cm into an arm for a moment while she tumbles (Launch, Defeated). `Tools/play_moves.py` has the same rules, only compiled, no film made.
- **Vow:** on a fixed beat 55 of 57 pushes met nobody in 16 fights, because whoever the first push threw down is not moved while lying. Now a push waits for an enemy in reach: 16 enemies pushed by 63 pushes; the others come when nobody is near. Checks: simulator `vow` and `vow real`, `celeste` in the game.
- **Rounds:** `mixed 8 400 0 100` 10.63 before and after, so the balance did not move.
- Old, not ours: the simulator's `play` now and then says WRONG for "Healer, Shot: 0 blows"; `claude/owner-fixes` does it too.

### The turn of 28 December, 21:11 to 21:43

- **Checks:** `celeste`, `lin`, `run`, `daze`, `reactions`, `hits`, `ember`, `slam`, `marks`, `areas`, `ground`, `columns`, `skills of a hero`, `buttons and menus`, `playground` without a WRONG. After that only the staff check, Celestia's second hand and the old fire coming back were changed; `celeste` and `ember` ran again, `ember` before the change of the second hand.
- **New checks:** the staff against both hands in every picture (`celeste, staff`; simulator `staff`), Lin's guard (simulator `guard`). Both fail on the old code. The game's check found what the simulator did not: her second hand was up to 5.4 cm off the shaft for a moment, because the limits of her joints come after the staff. Now at most 1.9 cm.
- **Cost**, `perf fight`, one run: main thread 9.49 ms, GPU 2.16 ms, 473 draw calls (`main`: 8.67, 1.93, 483). Not the same fight, so this only says that nothing stands out.
- **Not run:** the full `touch`, a build, a phone.
- **Open:** her robe swings up for a moment when she turns round quickly (design lead's list of sleeve and staff physics). Lin's arms swing in walk and run, as the owner asked earlier; the guard is for standing and between blows.
- **Pictures and clips:** `D:/AnimeArt/HeroGacha/work/owner-fixes-2026-12-28/show` and `films`.

Known, not ours alone: `MissingReferenceException` in `Ranked.Help` (`Ranked.cs:169`, from `Targets.cs:73`) once on `main`, cause not proven.

### The turn before it (20:07 to 21:00), `claude/body-and-light`

- **Checks on `claude/celestia-body`:** `celeste`, `daze`, `reactions`, `skills of a hero` without a WRONG. `playground`: one WRONG, "Healer, Shot: 0 against her" (see "Known"). `buttons and menus`: "hold down" and "27 of 28 marked words"; the page was made anew under the finger in that run.
- **Checks on `claude/body-and-light`:** at `f1ba713e` `celeste` and the light check `holy` without a WRONG, largest step of brightness of the beam 1.06 % (Third Light) and 1.80 % (heal of an ally). At the last commit `lin`, `run`, `hits` without a WRONG, `ember` one WRONG in four runs ("line of the block 1.00 of 0.93", most likely a heal in that very picture), `buttons and menus` twice, 28 of 28.
- **Not run:** `playground` and `celeste` again after the last change of the fire; a brightness step for hands and steps alone in Unity (preview: under .2 %, `hits` with the fire on 2.7 %); the full `touch`; a build; a phone.
- **Cost**, `perf fight`, two runs each, mean of the main thread / GPU / draw calls: `main` 8.67 and 9.43 ms / 1.9 ms / 482; body 9.13 and 9.21 / 2.5 / 492; all three 9.04 and 7.91 / 2.0 / 492. The fights are not the same ones, so this only says: about ten draw calls more, no difference in time that stands out of the noise.
- **Own judgement.** Body: **turned down by the owner, see above**; robe and hair do not tear, she fits beside Lin. The staff stays upright for a moment after she already lies; the glow of the bolt sits at her hand and not at the head of the staff; her hair is yellower than on the card (design). Beam: clearly better than the grey old one, belongs to the dragon. Fire: hands, feet and steps are full and soft; the arcs of the blows and the flames on the enemy beside them are still thin and sharp and now stand out.
- `Resources/Celestia.prefab` and her materials are made by the setup and ignored by Git. They were moved out of the main folder to `generated-celestia` beside the films, so that a build from `main` does not pack them; `live.sh healer` makes them again.

## Open tasks

| Task | The owner's words | State |
| --- | --- | --- |
| **Celestia's own model into the game** (goes first) | 28 December: "The physic on her sleeve and staf still bad. Do some resarch, throe in game for now. Refind after rseach". That is the yes for the game, passed on by the main session (`msg_66ecec0b9893`) and the design lead (`msg_ad94a8db6923`) | Plan `Design/celeste/model/PLAN.md`, steps 1 to 5 are done, step 6 (look at it in Unity) is done, the owner has not seen it yet. The setup makes her prefab (menu Game / Build Celestia, `bash Tools/live.sh healer`, also at the end of every full build); `HealerFighter.cs` moves her on her feet, she walks and never runs; in the air and on the floor she moves like everybody, the staff lies beside her. The staff rules are on (`Celeste.Staff`). The old dress is gone (`HolyDress.cs`, `celeste.png`, `celeste_dress.py`). Rounds over 24 mixed fights: 10.75 with the staff rules off, 10.63 on (chance). Better cloth and staff physics come later, as an own task. The release lead updates `ASSETS.md` when it ships |
| **Celestia's effects in the manner of the dragon**, first the beam of Third Light | 28 December: "Celestia vfx need rebuild to match current vfx style. Refer the dragon" / "From now the dragon is a perfect design" / "Need better holy beam when doing 3rd lightf" / "celestia healing effet just need a holy vertical beam on target. no need a flower effect" / "Reduce aoe of celestia vfx" / "No need a flower on projectile impact" | Only the beam is made, seen in Unity (`HolyArt.Heal`, `Coil`, `Stream`; `Stream` in `Holy.shader`), used by every heal of hers: a gold column with a pale heart that drains into the ally, two ribbons that never cross the face, small rising drops, narrower on the floor. Not begun: bolt, Sanctuary, Return to Light, vow, hits, marks. For them: smaller on the ground; where a ring shows a real reach (Sanctuary, vow) picture and rule shrink one size class together, with the balance before and after; where a shot hits only a small soft burst, no flower. They start after the owner has said yes to the beam |
| **Soft fire on Lin's hands and steps** | 28 December, to the design lead: "Some fire effect of lin is too sharp. Fire hand and step. Fire should be soft, like that dragon vfx. Fire like her character. Powerful but gentl" | **Turned down by the owner, not in any branch that ships; a new fire is step 2 of "Start here".** What was made: `Threads.Lay` with `many` 0 is one soft flame in the tones of the dragon (`Flame` in `Thread.shader`), used by `Flames.Lick` (hands, feet) and `Footfire.Lay` (steps). Blows, dome and burning enemies keep their thin threads. When it ships, ask the release lead to correct `START.md`: "every strip needs pointed ends" no longer holds, the dragon is the reference |
| **Playground: common moves on a plain model** | 28 December, to the interface lead: common moves are shown once on a plain base model under "Common", each hero lists only their own, the row "Once / Over and over" goes, the button area is new | Nothing is built, and nothing is to be built before the owner has picked a drawing (`D:/AnimeArt/HeroGacha/interface/pictures/playground-common-choices.png`). Answered to the interface lead (`msg_1cf427b32445`): the same on everybody are Knockdown, Down, Get up, Launch, Slam, Defeated; not the same are Walk (Celestia), Run (Celestia never), Light hit (Lin, Celestia), Push back and Stun (Celestia). Proposed: "Common" shows the base version, a hero lists a common move again only where theirs differs. The plain model would be a `Hero` for the code with its own prefab, loaded like Celestia's in `Arena.Of`; the design lead makes it. The fight team writes `Playground.cs`, `PlayMoves.cs`, `Orders.cs`, `PlayCheck.cs`; the interface team the screen, key names and order |
| **Small checks to see once in Unity** | | `touch daze,reactions`: "daze, knocked away" was never judged before, because the fighter still had the breath after the stun before it; the dome check now waits for a free enemy |

**Waits for the owner:**

- the look of the beam, of the soft fire and of Celestia's body, as films from the running game ("Start here"); the design lead was not at work, so they go through the main session
- whether the arcs of Lin's blows shall become soft too, once they have seen hands and steps
- the pick of the playground drawing
- attacks of the knight and the assassin and drafts of other heroes (**a new class is never filled in by guessing**, CLAUDE.md), a second move for Celestia's staff

Waits for design: poses for "Lose, Draw, Injured" in the playground.

## A Unity turn, what worked

1. Outside Unity first: join `main` if it moved, `bash Tools/compile.sh`, `Tools/comments.py`, simulator (`holy` and `daze` need the team as an argument).
2. `bash Tools/turn.sh begin <branch> "fight lead: ..."`, start Unity if it is closed, wait for "playing False", `live.sh refresh`, `live.sh healer` (her prefab only). Stop the game before a refresh: a compile while it runs fills the log with thousands of NullReferenceExceptions that mean nothing.
3. Films: `bash Tools/film.sh 150 film/log.txt "film Attack 1,long dash"`. New words before the names: `healer` (Celestia, Lin as ally), `ally` (cut around the ally), `wide` (whole height). `bash Tools/movie.sh <folder>` turns them into mp4, `movie.sh beside <out> <a> <b> [slow]` puts two next to each other.
4. A WRONG line on the branch: run the same part again there **and** on `main` in the same turn (`git -C E:/Project/HeroGacha checkout -q -B unity-turn main`, refresh) before saying where it comes from.
5. `bash Tools/turn.sh end`, and **leave Unity running**, also when we opened it (owner, 28 December 2026: "no just don't close it"). Limits for effects: brightness changes by at most 8 % between two pictures, no new draws, faces and bars stay readable.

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

- `playground`, "Healer, Shot: 0 against her": the heavy hit before it was critical and set off Unbroken Vow, which stuns the dummy; most likely the dummy then swallows the order to throw (`Orders.cs`, `Serve`). `main`'s own code does the same in 7 of 36 simulated runs. A player can meet it in the playground too.
- `buttons and menus` on plain `main`, one of two runs: the playground page was gone halfway and 30 lines said WRONG. The log is full of `Ranked.Help` reaching for an enemy that no longer exists (`Ranked.cs:169`, from `Targets.cs:73`); whether that closed the page is not proven.
- "her own body, second hand 0.0 cm off the staff" may measure nothing: `Gap` in `HealerBody.cs` is 0 whenever that hand does not hold the staff. In the film the grip looks right.
- Rare: "locks", 4 or 5 pictures of 45000 to 64000 in which a locked enemy fights somebody outside the lock. `holy` "Sanctuary: cleansed both" now and then in the simulator (another ally was covered).
- When Lin evades on her way to a blow, the way takes about .95 instead of .55 s.
- `touch` with "playground" after parts like "ball", "text" or "daze" runs in real time and not at the fixed step, so it needs longer than its 420 s, gives up at the healer, and "light hit" after it fails too (the healer is still on the field). Run "playground" alone (183 s). A run that gave up leaves its listeners: restart Unity or compile.
- The editor keeps static values between plays: after a hung test, compile or restart.

## Workers and branches

No worker is at work. All worker sessions are closed (folders kept). Branches that wait: "Start here" above; these older ones are not in `main` either, and nobody has checked again whether something in them is left to take: `claude/guard-chin`, `claude/lin-posture`, `claude/no-stick`, `claude/pose-shot`, `claude/pose-shot2` (the last two hold a temporary shot routine). Trial branches with measurements only, never to be joined: `claude/perf-try1`, `claude/perf-try2`, `claude/perf-base`, `claude/perf-join`; deleting them needs the owner's yes. `Teams/work/perf.md` stays: `Teams/release.md` points to it.
