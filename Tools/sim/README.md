# The fight without Unity

The real code of `Assets/Game` with a small stand-in for Unity (`Unity.cs`, `Game.cs`). It shows rules, times and distances; no pictures, no materials, no camera. It replaces no test in Unity.

- `bash Tools/sim/run.sh build`: after every change of game code. New game files go into `sim.csproj`; what the simulator does not take (`Holy`, `FollowCam`, `Fx`, `Hud`) has an empty twin in `Game.cs`. A build changes the class `Joints` in `Game.cs` when the bone sizes changed.
- `bash Tools/sim/run.sh linc 0 4 lin`: a check, seeds from and to, team `lin` (five Lins) or `mixed`. Checks: `linc` (Lin), `dodge`, `dome`, `cyc` (cyclone), `daze`, `holy` (Celeste), `posture`; `play 0 4` (every button of the demo playground, both heroes and the plain model, once and with Repeat; add `all` to see every line); `chk` (feet on the ground) needs no arguments.
- `bash Tools/sim/run.sh crowd 4 200 lin`: how far feet slide because neighbours push (four fights of 200 s; add `loud` to see each slide). The line `ALL STANCE` counts every standing foot that moves over the floor, pushed or not. A slide may only show in many long fights: `crowd 60 400 lin`.
- `bash Tools/sim/run.sh locks 6 150 mixed`: speeds, locks, targets and dashes of warrior, assassin and support (`Design/MOVEMENT.md`; add `loud` to see each miss).
- `bash Tools/sim/run.sh watch react 0 4 lin`: the check of `locks` beside any other mode, as `touch` in Unity runs it beside its parts.
- `bash Tools/sim/run.sh light 0 8`: the light blow that holds the feet (`LightCheck.cs`). `held 8 200 mixed`: what a body does right after such a blow.
- `bash Tools/sim/run.sh afar 8 120`: from the live check of the mixed team, who leaves a duel for somebody from afar, and the healer's distance and attack rate (add `loud`; `loud auto`: the hero also plays by herself).
- Copies of live checks of `Autopilot.cs`, which is not compiled here: `firm 0 60 mixed` (the real stun of "stun, hero/enemy"; a try that is off says who hit it), `leap 0 60 mixed` (Dragon Flame out of reach, how far away the untouched stood). `rise 0 4 mixed`: a fallen hero is called back while `BodyCheck` watches.
- `bash Tools/sim/run.sh progress`: the saved progress and the story rules (`ProgressCheck.cs`, in a folder of the run only), then real story fights with their rewards and hero levels.
- `bash Tools/sim/run.sh lielle 8`: every rule of Lielle and of bleed, silence and defense break, eight seeds. `classes 32 400 Assassin` (or another class, or `all`; add `alone`): the class in the place of one Lin; rounds, damage, falls (`Design/LIELLE.md`).
- `bash Tools/sim/run.sh blow 6`: every rule of the crushing blow. `fights endless 24 all`, or `fights 0..7 24 all 4` for a chapter with heroes of level 4: whole fights, untouched, on AUTO and played well. A sixth number shifts the seeds: check a choice on fights it was not made on.
- `bash Tools/sim/run.sh cues 6`: compares `Design/sound.md` with `Cues.cs`, counts how often each sound is asked for in whole fights and checks the limit on the sum of all sounds.
- `bash Tools/sim/run.sh tones`: writes the calculated sounds as wave files into `Logs/sim/.../tones` and measures them (shrill, clicks, what a phone can play).
- `bash Tools/sim/run.sh feel 24 700`: how the fight of the game's team feels in numbers: length of the rounds, first ultimate, danger, and for each kind of blow wind-up, hit stop and what it does to whoever is hit. A wind-up of 0.00 there means that the blow does not carry one (shots, Dragon Flame, the dome), not that there is none. Takes two minutes.
- `bash Tools/sim/run.sh lin 8 400`: rounds reached, eight fights of 400 s.
- `bash Tools/sim/run.sh tough 0 6 lin 30`: the team against one enemy that never falls, 30 s each: damage a second, of it the burn, in every fifth of the time. `fire 0 6 lin`: the same in real rounds, by kind of blow.
- `bash Tools/sim/run.sh film Logs/sim/now.txt warrior "Attack 1,Only block,+Throw"`: plays buttons of the playground, facing right and left, and writes where every bone is (`+Throw`, `+Launch`, `+Slam`: the enemy thrown). `Tools/sim/film.py sheet out.png "Attack 1, right" 40 90 4 before.txt now.txt` draws stick figures of it, `film.py movie out.mp4 "Attack 1, right" before.txt now.txt` a film; two files stand under each other.
- With `GAIT=<file>` it runs with the sampled poses of the owner's recording, otherwise with the key poses. That file is made from the recording and is not in Git. `GAIT=E:/Project/HeroGacha/Assets/Generated/Moves.asset` reads the run as the setup has made it, the same numbers the game uses.
- Always WRONG here and no fault: `holy` "called Celeste ... own colours" (no materials), and 32 lines of `daze` for eight seeds (known since 27 December 2026, not looked into).

`bash Tools/compile.sh` compiles the game code against Unity's own dlls without opening Unity.
- `Tools/comments.py` finds code that a comment in the middle of a line has switched off. Run it before every commit of game code.
