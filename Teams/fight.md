# Fight team

Written by the Fight team lead only (rules: "Teams" and "Write it down as you go" in WORKING.md). Older text was cut on 30 December 2026; Git keeps it (`git show 4cdec1ec:Teams/fight.md`).

- **Held by:** Claude Fight lead, worktree `interface-lead-3-dd015b`, branch `claude/lucid-chatelet-20cec9`, since 30 December 2026. Coordinator: `local_1269bfa5-8fc0-4a4b-aac2-a014d2d3417f`.
- **Area:** rules, skills and numbers of the heroes, bodies in the fight, camera, playground, the systems behind the screens, their checks. Effects belong to VFX, blessings and the speed of play to the Gameplay lead (their balance to us), chapters 1 to 21 and how strong a chapter is to Story lead 2, screens to Interface lead 2.

## Now (30 December): the balance is ready for a release

**On the branch, with `main` 1.31 and the Gameplay lead's blessings joined:** the balance of all seven heroes, elements, Isveig, Severine and Nashira with their rules, saved teams, the end of a fight. Measured in the simulator and seen in Unity on 30 December, 05:34 to 06:03 (without a window): it builds, the demo fight passes, the three bodies stand and fight, chapter 7 runs, the blessing screen works, no new text is cut off and every number in the texts is right.

- **Balance:** what changed and the measurement stand in `Design/STATS.md`, "Balance of 30 December 2026". Elements: `Design/ELEMENTS.md`, `Assets/Game/Elements.cs`. Everybody is within 7 points of the others, before within 19.
- **How to measure again:** `python -I Tools/sim/roster.py <store.csv> 12 6` for all teams of five, about five minutes on a free computer. `Teams/work/fight-checks/trial.sh` and `sum.py` for one line-up. `ELEMENTS=0`, `BOONS=0`, `BOONFOE=<x>` switch things off. Our stores: `Logs/balance`, not in Git.
- **Texts:** written by a writer with the UI writer's rules (skills of the three new heroes, elements, blessings, AUTO's setting). They fit: `WordCheck` and `BookCheck` found nothing in them.
- **AUTO's setting "At once"** holds for every hero. Celestia still keeps Return to Light for somebody who is hurt or has fallen, or it would be wasted.

**The three new bodies** lie here exactly as in `5de7f1fd` (`claude/great-jepsen-5dbf3f`). Motion lead 2 turns on `Hero.FrostBody` and `Hero.KnightBody` on their branch together with the moves; `Amounts.Frost` and `Amounts.Severine` follow these switches, so both heroes are playable from then on. Nashira stays hidden (`Amounts.Nashira`) until she has moves.

**Unity turn from this folder:** start it through `.claude/scripts/heavy.py`; after a checkout send `build` first, because the scene in Git is an old one and a film then finds no camera. Unity rewrites files of other teams (`Assets/Base`, `Lielle`, `Scenes`, `Stage`, `Packages`, `ProjectSettings`): put them back, never commit them. New film word: `blessings` beside a chapter.

**When the 102 chapters are joined:** the Story lead's table replaces `Elements.Fights` (`Design/ELEMENTS.md`, "The 102 chapters"). The chapter worker measures how strong the chapters are.

**Open for others**
1. Interface lead 2: signs and places for the elements (built on their side, `33504776`), and the grey line under "Choose a blessing", which is hard to read over the field. `Hud.Element(Kit)` still goes by names and shows fire for three heroes.
2. Motion: `daze 0 4 mixed`, a thrown and stunned enemy lies 1.5 to 2.3 cm above the floor.
3. VFX: the hits of Isveig, Severine and Nashira still carry Lin's fire and the orange marks; they need ice, steel and night.
4. Joining the soldiers (`claude/bright-guard`): `Fighter.cs`, `FilmCheck.cs`, `Poses.cs`, `Stacks.cs`, `Tools/sim/Main.cs`, `sim.csproj` meet; keep both sides. `977b60fd` shows how; take only the way of joining from it, because its branch may hold the open shirt.

## A Unity turn, what worked

1. Outside Unity first: join `main` if it moved, `bash Tools/compile.sh`, `Tools/comments.py`, simulator (`holy` and `daze` need the team as an argument).
2. `bash Tools/turn.sh begin <branch> "fight lead: ..."`, start Unity if it is closed, wait for "playing False", `live.sh refresh`, `live.sh healer` (her prefab only). Stop the game before a refresh: a compile while it runs fills the log with thousands of NullReferenceExceptions that mean nothing.
3. Films: `bash Tools/film.sh 150 film/log.txt "film Attack 1,long dash"`. New words before the names: `healer` (Celestia, Lin as ally), `ally` (cut around the ally), `wide` (whole height). `bash Tools/movie.sh <folder>` turns them into mp4, `movie.sh beside <out> <a> <b> [slow]` puts two next to each other.
4. A WRONG line on the branch: run the same part again there **and** on `main` in the same turn (`git -C E:/Project/HeroGacha checkout -q -B unity-turn main`, refresh) before saying where it comes from.
5. `bash Tools/turn.sh end`, and **leave Unity running**, also when we opened it (owner, 28 December 2026: "no just don't close it"). Limits for effects: brightness changes by at most 8 % between two pictures, no new draws, faces and bars stay readable.

Outside Unity the drafts can be seen with `bash Tools/look/run.sh beam`, `steps` or `kick` and `Tools/look/near.py`. Pictures of today: `D:/AnimeArt/HeroGacha/work/soft-light`; the dragon from the real game: `D:/AnimeArt/HeroGacha/work/poses-skills/game-6daaf03`. Largest step of brightness in the preview: beam 1 %, steps and hands under .2 %.

Known in the simulator and no fault: `daze` "off the floor", one `dome mixed` distance of the knight, `holy` "called Healer 5".

## Decisions that hold

- **Player text is not ours to reword** (owner, 28 December 2026): the words of the UI writer (tooltips, help, menus) and of the Story lead (story) are final and go into the game unchanged. If a change of ours makes a text wrong or needs a new one, a writer writes it; we put in exactly what they send.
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
