# Fight team

Written by the Fight team lead only (rules: "Teams" and "Write it down as you go" in WORKING.md). Last change: 29 December 2026, end of the Orca sessions: **Evamor, second design, is joined on `claude/evamor-2` `cfd1e494` and waits for Unity, see "Now".** Before that: **1.26 is finished and handed to the release lead: `claude/stacks` `b85f011a`.** Before that: **1.26 is joined on `claude/stacks`, has run in Unity up to `77372081` and has Lielle in it.** Before that: **Evamor's rules run in the simulator, 1.25 is judged READY, the new enemies are on paper.** Before that: **motion went to its own lead; `claude/stacks` holds all of 1.26 so far.** Before that: **Celestia's staff and sleeves are repaired in the simulator, 1.24 has run in Unity.** Before that, 01:36: **attack and defense in stacks is built on `claude/stacks`, simulator only.** Before that, 00:55: **the six bodies of the Unquiet and the lanterns are in `claude/next-125`, simulator only.** Before that: **the crushing blow, eight chapters with their own rules, and calculated sound are built on `claude/next-125`; simulator only, never run in Unity.** Before that, **Lielle's rules are built and proven in the simulator (`claude/lielle`); the feel of the fight is measured.** Before that, 22:49: **Celestia's own body waits behind one switch, `Celeste.OwnBody`, off; `claude/owner-fixes` is READY.** The longer rows of finished work: `git show 963136c0:Teams/fight.md`; the history before that: `git show 1ccd934:Teams/fight.md`.

- **Held by:** Claude Fight lead (session in worktree `interface-lead-3-dd015b`), branch `claude/lucid-chatelet-20cec9` (cut from `claude/fight-lead-5-cd9f04` `7c82de61`, `main` `bb6b7948` joined), since 30 December 2026, from the Fight lead on `claude/fight-lead-5-cd9f04`. Coordinator: `local_1269bfa5-8fc0-4a4b-aac2-a014d2d3417f`.
- **Task of this session (one batch, for a release after 1.30):** mend `linc`; look at `guard`, `firm`, `wolf`; measure the endless fight and the team with Evamor; finish `c19a6896`. The Motion lead (`claude/cool-goldwasser-ec5584`) has `guard`, `straight 0 2 mixed` and the lying bodies of `daze`, pose lines of `Fighter.cs`, `Hero.cs` and `HeroDodge.cs` included: do not mend them here. Plan: [x] linc [x] guard (Motion) [x] firm [x] wolf [x] measure [x] fight's end.
- **Area:** rules, skills, bodies and motion of the heroes, camera, playground, the systems behind the screens, their checks. **Since 28 December, evening, the VFX lead owns how fire, smoke, beam, crater and ground marks look and are built**; handover: `vfx-handover.md` in the shared notes folder of the sessions. Briefs of the main session: `D:/AnimeArt/HeroGacha/work/briefs/common.md` and `fight.md` (the first one is still right about limits)
- **Running programs, monitors, workers:** no Fight run or lock. The two workers returned an aim-check commit and a diagnosis of `firm`; neither ran Unity or the simulator.

## Now (30 December, morning): Evamor's balance, Isveig, Severine, saved teams

Everything is on `claude/lucid-chatelet-20cec9`. **Joined on 30 December:** Model `09bc7598` (Isveig's body, the new Lin, Lielle's rapier) and Motion `63fe7585`, which the new Lin needs. The join was built and filmed in Unity without a window (Isveig, Severine's skills, 25 s of chapter 4): no exception. Pictures: `D:/AnimeArt/HeroGacha/work/fight/isveig-2026-12-30`. Neither new hero is offered to the player: `Amounts.Frost` and `Amounts.Severine` are false until their bodies are in the game.

1. **A hero apart from her class (D5), done** (`ac3280b6`). `Job` is who a hero is, `Kit.Class` her class. Old saved games stay as they are.
2. **Isveig, the second warrior** (`3b755cad`): `Design/FROST.md`, check `frost`. **Her body is out of the game files again:** the open shirt must not reach `main` (coordinator, 30 December). The closed one comes from the Model branch (`ec715eca` or later, `Hero.fbx` not built there yet): then take `Hero.fbx` from there, put back its import file (`git show a9b6f1fa:Assets/Isveig/Hero.fbx.meta`), and set `Hero.FrostBody` to true. The code for it stays (`Setup.Frost`, switch `Hero.FrostBody`; live command `isveig`, film word `isveig`). Before she can be offered: her stance (one axe covers her face), tail and chains (stiff) and her blows are Motion's; fire and orange ground marks still show on her blows and on her ultimate, which is VFX's to turn into ice.
3. **Severine, the first knight:** `Design/SEVERINE.md`, check `parry`. The old draft of the knight is gone. Fights without a knight are the same, blow for blow, as before. **Her body:** the first one was rejected for its face and is not in the game (`abde7bb1` of the Model branch is joined, which holds Isveig's corrected shirt too). The build line is ready: when `Assets/Severine` is there, set `Hero.KnightBody` to true, build in Unity and commit the `.meta` files.
4. **Evamor's balance: measured, no number changed.** The order was to lower one new skill until she wins about as often as a Lin in her place. No new skill is the cause (without Falling Star 79 % in chapter 8, without At Your Side 85, without Howl of Grief 86, without all three 82, with all 86), and the fourth Lin is the wrong yardstick: Lielle in the same place is nearly as strong as Evamor. If she shall be weaker all the same: half the attack of all her bodies gives 74 % in chapter 4 instead of 86, seven tenths give 79 (`strike` on her five lines in `Kit.cs`; the damage of a blow is shown in the help, so the UI writer has to know).
5. **Nashira, the first mage: built** (`Design/MAGE.md`, `Assets/Game/HeroNight.cs`, check `stars`). The draft mage with fireball, dome and rain is gone. She wears the body that lies in `Assets/Nashira` (`Setup.Night`, switch `Hero.NightBody`; live command and film word `nashira`); the Model lead's new body goes into the same folder. Not offered yet: `Amounts.Nashira`. **Not seen in Unity:** a release was being built; to do: build the bodies, film `nashira`, chapter 7.
6. **Saved teams: done.** The Interface lead's branch `claude/admiring-cannon-b15af6` (`5e3b020d`) is joined, `HudBook.cs` solved with `Kit.Class` on their new lines, and `ProgressCheck.Teams_` goes through the three teams (all ok). Still theirs: with two warriors the class filter shows two buttons with the same word.
7. **Fault found, belongs to Motion:** `daze 0 4 mixed` says that an enemy who was thrown and stunned lies 1.5 to 2.3 cm above the floor in some fights. It is there without the pull of Dark Star too.
8. **Join with the soldiers:** they ship from `claude/bright-guard` (no files of Isveig in it). Six files meet: `Fighter.cs`, `FilmCheck.cs`, `Poses.cs`, `Stacks.cs`, `Tools/sim/Main.cs`, `sim.csproj`; both sides are kept. `977b60fd` on `claude/jolly-cray-ff390a` shows how; take only the way of joining from it, because that branch still holds the open shirt.
9. **The twelve chapters of the new story belong to the Story lead** (`claude/twelve-chapters`, which holds this branch and `claude/bright-guard`). Do not build them here, and leave chapter rules, `Amounts.Chapters`, saved chapter progress and the chapter screens alone.
10. **Join with the Gameplay lead** (`claude/musing-lalande-272e06`, from `main`; blessings between rounds, a setting for when AUTO sends ultimates): that setting sits in `Hero.Pays`. Nashira decides in `Worthy_` (`HeroNight.cs`) and Severine partly in `Hero.Worth`, so at the join both must follow the setting too.

The hero in the fourth place, column 2, beside three Lins and Celestia; Severine in the first column, with the fourth Lin behind. AUTO, 72 fights each on the same seeds, heroes at the level of the chapter:

| Chapter | Evamor | Lielle | Isveig | Lin | Severine |
|---|---|---|---|---|---|
| 4 | 86 % | 81 % | 72 % | 53 % | 47 % |
| 5 | 78 % | 65 % | 50 % | 65 % | 64 % |
| 7 | 86 % | 75 % | 67 % | 56 % | 51 % |
| 8 | 86 % | 90 % | 60 % | 65 % | 56 % |
| all four | 84 % | 78 % | 62 % | 60 % | 55 % |

One value of 72 fights is right to about 11 points, one of all four chapters to about 6.

In front of a mixed team (column 1, with a Lin, Lielle, Evamor and Celestia), 72 fights each on the same seeds:

| Chapter | Lin | Severine | Isveig |
|---|---|---|---|
| 4 | 72 % | 75 % | 50 % |
| 8 | 85 % | 83 % | 79 % |

So Severine is as good as a Lin where a tank belongs. **Isveig is as good as a Lin in the second column but weaker in the first, surely so in chapter 4.** A barrier twice as large, or chill that also weakens the enemy, gave 54 to 57 % there, no sure gain, so nothing was changed. To look at again when she is offered.

**Check list with Nashira and the Interface branch:** WRONG are `daze` (see 7), `holy` 4 (no body to judge) and `locks` 1, the old ones. `vow` needs 6 seeds now, because with her in the mixed team fewer enemies stand still. New on the list: `stars`. **On the join before that:** still WRONG are only `daze` 1 (34 cm in a picture for the head of an enemy who is knocked away), `holy` 4 (no body to judge) and `locks` 1; before the join `daze` had 16 and `guard` 1. New on the list: `frost`, `parry`. The D5 commit had broken 11 scenes of `aims` (the class was read from the kit, and the scenes change a hero's `job` afterwards); mended together with Severine.

Tools: `Teams/work/fight-checks/trial.sh` and `sum.py`. The simulator now fields heroes who are not offered yet and stops with an error if a team cannot stand; before, it left such a hero out without a word and fought with four. A column takes three at most, so `COLS=1,1,1,1,3` is refused.

## Claude Fight lead, 30 December, 01:30: this beats everything below

On `claude/lucid-chatelet-20cec9`, for the release after 1.30. **READY** with `main` `fbc9ca1c` (1.30) joined, `d594e1f6`. Compiles, the whole check list ran in the simulator on that commit, **not in Unity**. For the Unity turn: films `won` and `lost`, the parts `lin` and `firm` of the live check, Celestia's Walk in the training hall.

- **The end of a fight** (`c19a6896`) was already finished and joined with `84c69e55`. Three gaps are mended: a won fight no longer leaves its state behind for the training hall (`Arena.Over`), the camera on the winners stays inside the court, and the two seconds count by the real clock (at double speed they were one). To see in Unity: films `won` and `lost`.
- **Celestia's "Walk" in the training hall** ran 6 s against the edge of the narrow court (1.30 has this fault; the Release lead knows). Whoever stands near the edge now goes towards the dummies (`PlayMoves.Away`).
- **`linc`:** the check, not Lin. In the narrow court the others stood 6 m away and shot into it, and it looked for a free enemy in one picture only. Now 9.5 m, and it waits; if it cannot judge, it says why. 20 of 20 seeds right, 17 before.
- **`firm`:** the check, not the rule. Every stun lasts 1.5 s. The last blow of a chain that lands just before its end gives its own mini stun (at most 0.35 s), and that was added to it. The check now times the dizziness and allows that remainder; the same in `Autopilot.Firm`. 144 lines right.
- **`wolf`:** the check sent her 9 m away, against the edge, where she ran on the spot and turned. She now turns before it. No line wrong.
- **`evamor`, `lielle`:** a blow that lands in the picture of the return is told apart; the edge in `lielle` was still that of the wide court. `lielle 24`: after the ultimate she stays in 140 of 144.
- **New checks:** `edge 4 120` (does anybody run against the edge in whole fights? At most 0.38 s, 0.2 % of the running, only enemy rangers) and `hall` (Walk and Run in the training hall).
- **Measured on AUTO** (heroes level 1 in the endless fight, 4 in chapter 4, 8 in chapter 8; the older build is `cd214cd2`, before the new stacks and the narrow court; same seeds; run again with `Teams/work/fight-checks/measure.sh`):

| Fight | Fights each | Now | Compared with |
|---|---|---|---|
| Endless | 48 | falls in 9.4 rounds, give or take 0.4 | older build 9.0, give or take 0.4: no sure difference |
| Chapter 4 | 216 | wins 57 %, give or take 7 | older build 65 %, give or take 6: perhaps a little harder, not sure (the 54 against 67 of before was partly chance) |
| Chapter 8, a team with Evamor | 72 | wins 88 %, give or take 8 | a Lin in her place 65 %, give or take 11: **Evamor is clearly stronger now** (76 against 68 before her new skills) |

- **Next step (done, see above):** Evamor's balance. Find what of the new skills makes the 23 points (Howl of Grief, Falling Star or At Your Side, each switched back alone), in a second chapter as well, then lower that one. Nothing was changed for it here. Chapter 4 may stay.
- **Still WRONG, known:** `daze` 16 and `guard` 1 (Motion lead has them), `holy` 4 (no body to judge), `locks` 1.

## Claude Fight lead, 29 December, 23:45

**READY was sent to the Release lead with `84c69e55`** on `claude/fight-lead-5-cd9f04`, for the combined Unity turn. The weaker enemy blows came after it, in the commit that holds this note. Nothing of all this has been seen in Unity.

| Work | Where the rules are |
|---|---|
| New stack rule: 10 % a stack, at most 10; Lin gets one a hit, up to 5, each with its own duration | `Design/STACKS.md` |
| End of the fight: the field stays about 2 s, the camera goes to the winners | joined with Motion's `34e86a26` |
| Evamor: Howl of Grief and Falling Star have a waiting time, the spear has At Your Side | `Design/EVAMOR.md` |
| Eva and Mor stand in columns of their own, with Interface's team page | `Design/COLUMNS.md` |
| The court is 12 m wide and seen within 1.25 pictures | `Design/FIGHT.md`, `CourtView.cs` |
| Enemy blows 2.1 instead of 2.2, chapter 8 begins at 4.8 | `Design/CHAPTERS.md` |

**Offline, all 27 runs on `84c69e55`.** Still WRONG: `daze` 16, `holy` 4, `firm` 1 and 4, `locks` 4 (known before); `guard` 1 (Lin's rear fist 0.20 beside the face, limit 0.22, since the new stack rule); `linc` 1 (the check of the chains could judge none of its blows, probably because others stand nearer now, not confirmed); `lielle` 1 (chance; 69 of 72 before the merge); `evamor` 1 in one seed (Mor had 8 instead of 21 health right after the sisters came back; right in 12 more seeds); `wolf` 1 (a gallop line, not looked into).

**Next steps**
1. Read the films of the Unity turn: `field,evamor` in both shapes, `won`, the three skills of Evamor's true forms, the team page. Before and after pictures of the court for the owner.
2. Take VFX's effects for At Your Side, the smaller Howl and Falling Star, and Motion's poses "shelter" and "taunt" once checked. Design paints `Cards/evamor/rally.png`.
3. Mend `linc`, look at `guard` with Motion, `firm` (isolate a seed, trace before changing a rule), `wolf`.
4. Measure the endless fight and the team with Evamor again.

**Stopped on 29 December 2026 on the coordinator's order (account at 88 %).** Nothing of this team runs, no lock is held, the branch is pushed. The Release lead has joined `84c69e55` as `f9c5ff46` for the combined Unity turn.

**Shipping:** as far as the balance goes, yes with `30b0e9ce`, no without it. Players get it only after somebody has looked at the films of the Unity turn.

**Do first, it was cut off before it gave a result:**
- Run the whole check list on `30b0e9ce` or later. It ran on `84c69e55` only.
- Chapter 4 on AUTO with more fights (`fights 3 216 auto 4`): 54 % after against 67 % before, 72 fights each. The endless fight (`fights endless 48 auto 1`). The team with Evamor (`TEAM=Warrior,Warrior,Warrior,Supporter,Healer COLS=1,1,1,2,3` before `fights 7 72 auto 8`).
- To compare with the state before: `Logs/base` in this worktree is a build of `cd214cd2` (before the stack rule), `Logs/base2` of `fb253561` (before Evamor's new skills and the narrow court). Neither is in Git.

**How to check quickly:** offline compiles and simulator runs no longer wait for the heavy lock when 4 GB of memory are free (coordinator, 29 December, 23:29). The whole list takes about a minute.

## Claude Fight lead, 29 December, 22:05

- **Status:** offline checks done on `c4e2937f` (the Interface turn's `144ab970` joined). Waiting for the Release lead to call for a Unity turn (asked for 20 minutes).
- **Simulator, all 27 runs of `Teams/work/fight-checks` plus `firm 0 36 lin`:** nothing new. The WRONG lines are the known ones of `main`: `daze` 16, `holy` 4, `locks` 1, `firm` 1 (0 to 4) and 4 (0 to 36). The drag-aimed check of Call Her Down and Falling Star (`c7976e88`) passes in both `evamor` runs.
- **Unity pictures (`D:/AnimeArt/HeroGacha/interface/turn-2026-12-29-night`, `row*.png`, `row.txt`):** both skills and ultimates of every form answer; sisters and angel draw right. **Mor as the wolf is still her own body with the black bow** (no `Resources/Wolf` yet, Model lead). The bow looks wrong for a biter; `SpiritHand.Due` (Motion lead's file) could give her no weapon whenever `Form` is `Wolf`.
- **Not seen:** Evamor's playground, anything that moves (change of form, Eva's thrust after a parry, how smoothly it runs).
- **Next steps:** (1) the Unity turn: playground of Evamor and one ordinary fight, filmed, judged by eye. (2) `firm`: isolate a failing seed and trace `StunLeft`, hit stop, airborne state and the start of the rise before changing a rule.

## Now (29 December 2026, end of the Orca sessions): this beats everything older below

**Copilot pickup, 21:12:** The coordinator assigned Evamor's second design first, then the remaining checks. The owner said, "like no limit. work all out bro". The Interface lead was asked for its live results before any Unity booking. Next: take the tested integration onto this branch and run the outside-Unity gates here.

**Integrated for verification:** `hand4-fsocp-fight-lead` `274ee91a` includes Interface candidate `265e66f1` and Fight's `cfd1e494`. Game and simulator files match `265e66f1`; the branch adds the Fight notes and check helpers. The comment scanner found no switched-off code. The coordinator confirmed Interface started a visible Unity turn at 21:09; do not start a second editor, touch the main checkout, or book another turn before the Release lead calls. The aiming worker is covering a simulator gap: the existing Evamor checks tap both ultimates rather than sending them to an explicit point. No simulator build or live run has been started by Fight.

**Outside Unity:** Release ran `bash Tools/compile.sh` on `347b456b` and reported both `compiles` and `editor code compiles`. Fight is fourth in the shared queue; Release will run any remaining live checks in the owner's editor. Interface's live evidence and Fight's simulator results are still pending.

**Integrated next:** `c7976e88` adds explicit drag-target coverage for Call Her Down and Falling Star while keeping the tap checks. `2ceb5a0f` joins local `main` (`e1de17ff`); no game or editor C# changed from the compiled candidate. Interface asked Fight to wait before building or running the simulator while its timing-sensitive menus and music checks run. Its latest live revision named so far is `22c2a070`; only the hero-page tab labels differ from `265e66f1`.

**`firm` next step:** The worker found that the check times aggregate `Stunned`, which includes the rise after dizziness expires. Run `firm 0 4 lin`, then `firm 0 36 lin` on the same build. If a failure appears, isolate its seed and trace `StunLeft`, hit stop, airborne state, and the start of the rise before changing a rule. `Design/REACTIONS.md` requires the rise to start when the stun ends, not to be finished by then.

**Simulator queued locally:** One build and one simulator at a time, waiting for the shared heavy lock to clear before starting. Results go into `Logs/sim/fight-verification`: Evamor rules and drag targets, the playground, seven ordinary fights, opening camera framing, then the short and long `firm` sweeps. The simulator cannot judge the picture, card presentation, or effect cost.

The owner: "time to swap to claude. wrap ur work all now". This session has stopped; a new Fight lead goes on from here. No worker, background run, lock or Unity turn of this team is open.

**Evamor, second design, is the work in hand** (order of the main session; the owner's words: `D:/AnimeArt/HeroGacha/work/briefs/evamor-2-words.md` and `Teams/confirmed/twins.md`). The Fight lead is in charge of the whole wish; it ships in steps, and nothing waits for a yes.

**Done and pushed, but not in the game: `claude/evamor-2`, `cfd1e494`** (folder `.claude/worktrees/evamor-join`). Joined in it: rules, the UI writer's skill texts and help, the Story lead's texts, the Interface lead's two buttons and pages, the VFX lead's effects (`06e68f7b`), the Motion lead's moves (`3a04b436`), the sounds (`187c2ce1`) and `main` at `f203a165`. `Design/EVAMOR.md` has rules, all names for the other teams, and the measured numbers. **It has run in the simulator only, never in Unity.**

**Next steps, in this order**
1. Run `cfd1e494` in Unity. The Interface lead was asked for it on 29 December and had not answered when the sessions stopped, so take it as not done. To run: the part `row`, the hero pages, Evamor's playground, the two aimed ultimates (Call Her Down, Falling Star) and an ordinary fight with her in the team. To look at: the change into wolf and angel, whether Eva's thrust after a parry meets the enemy, whether the card follows the sister who still stands, how smoothly it runs (the cost of the effects is not measured).
2. Mend what turns up, join the `main` of that day, then hand it to the release lead. The UI writer writes the patch lines; the main session gets READY with what the owner should look at.
3. Later steps: the bodies of wolf and angel and the new weapons (Model lead: white swords for Eva, a black bow for Mor), new card art. Until then the true forms are the sisters' own bodies with light and smoke.

**Numbers, and what they do not say**
- AUTO wins 76 % of 128 fights with her and 68 % with a Lin in her place. That is no sure difference. It was measured with the moves joined, but before the sounds, before the last effects and before AUTO's hunt began at 2 strikes instead of 3 (`HuntWell` in `HeroForms.cs`); the win rate was not measured again after that.
- Eva fell first 18 times and Mor 20 times with 85 and 35 health. Half of these cases are from before the moves were joined.
- Under AUTO the angel's Under Her Wings and Falling Star are seldom seen, about once in seven minutes or less.
- A short run misled me once: 2 and 2 looked like a solution, 21 more cases showed 16 and 5. Take at least 20 cases for who falls first, and 64 fights or more for a win rate.

**Faults that are also on `main` and do not come from Evamor**
- `firm`: 5 of 72 lines, the same five on `main` and here. A heavy blow of a Lin near the end of a stun keeps the enemy 0.1 to 0.3 s too long on the floor. A build of 29 December, 13:25, did not show it on four seeds. Nobody has looked into it.
- `daze` 16, `holy` 4, `locks` 1 (5 in a build of `main`).

**Half done and parked: `claude/soldiers`, `fefa741c`** (owner: "Okay keep the sol their. I Assign later"). Unfinished, not compiled, kept out of releases. Delete nothing.

**Not looked at:** whether the picture moves calmly at the start of a round. The check "columns" was right twice in Unity (Interface lead).

**How to check again:** `Teams/work/fight-checks` on this branch: `checks.sh <sim.exe> <list> <folder for the results>` runs `list.txt`, four simulators at once and one while the release lead builds; use full paths, and a folder for the results inside the repository, because `cues` looks for `Design`. `wolf` needs the file made by `Tools/sim/wolf.py <file>` in place of WOLFBIN. `j4.txt` and `winrates.csv` belong to `Tools/sim/many.py`; in the table `ev4` is her state now, `lins` the team without her, `ev1` to `ev3` older values. Work with a copy of `Logs/sim/out`, or a new build changes a run under way.

## Before that (29 December, 17:09)

Orders of the main session, in this order: unlock every hero (done), the rule for the team page (done), the rules for recruiting (done), the balance (handed over), Evamor playable (waits for Unity). Rules for this lead: simulator only, no Unity, one dotnet build at a time, at most four simulators at once and one while a release builds. Free hand, nothing waits for a yes.

| Branch, folder under `.claude/worktrees/` | Commit | Holds | State |
| --- | --- | --- | --- |
| `claude/unlock-all` | `a38d46b6` | every player owns every built hero | out since 1.26.3 |
| `claude/balance-126` | `2e092cbe` | columns with an effect, at most three in a column, stronger chapters 3 to 8, the texts for it | out in 1.26.4 |
| `claude/lin-alone` | `fec681b0` | Lin's lone first fight (`Trial.Rule.alone`, check `night`) in the Interface lead's `7b4e8214`, and the camera at the start of a round | with the Interface lead: Lin's night ships in one commit with the waiting places and the Story lead's `chapters.txt`, never before them |
| `claude/evamor-join` | `68989305` | main 1.27.1 (Evamor and the pair's rule are in it, `d223200b`) and the camera at the start of a round | the camera reaches the game through the Interface lead; not run in Unity |
| `claude/gacha-rules` | `d2e34ccf` | recruiting: ranks, wish, guaranteed draw, stars (`ProgressDraws.cs`, `Amounts.cs`), with all of `claude/evamor-join` in it | with the Interface lead for the new page; must not ship without it |

- **Main 1.26.4 is joined** into `claude/evamor-join` (`5928bcb5`) and `claude/gacha-rules`; the part "columns" of the play check is corrected there, not yet run in Unity.
- **Checked, 13:30:** all 26 checks of the joined Evamor branch are right, except the known line of `locks`. Five stars are worth about seven levels (`game-rules.md`).
- **Eva stood idle** (Motion, seen in Unity): solved. She may not leave Mor (owner: "always walk together"), so Mor steps up to 2.8 m while Eva has nobody, and Eva fights within 3.2 m of Mor. She has somebody to fight 57 to 60 % of the time, before 33 to 35 %. AUTO wins 65 and 67 % of chapters 5 and 8. Mor turns round as often as before, 12 to 14 times a minute (`Design/EVAMOR.md`).
- **Camera at the start of a round** (Interface, check "columns"): only enemies within 5 m of the leader counted, so the ranger stood outside the picture. Now it aims half way between both teams while they come in (`Arena.Between`; check `view`: 63 of 90 starts with somebody outside at 16:9 before, none now).
- **Next:** (1) The Interface lead runs "columns" again in Unity; mend what they find there, also about Lin's night and the standing models. (2) Recruiting needs no further join: `claude/gacha-rules` `d2e34ccf` is inside `claude/interface-pages` and is kept up there. (3) Evamor was reported as READY to the main session.
- **Asked of others:** the UI writer has the list of Evamor's playground buttons (`playground.txt`). The Model lead rebuilds Eva and draws Mor anew, VFX and sounds come later: all of it is swapped in when it is there.
- **Known and not from us:** `daze` 16, `locks` 1 and `holy` (name of the healer in a mixed team, and in 2 to 3 of 60 fights a weak push of the vow) show the same lines on `main`.
- **Where to read:** `Design/COLUMNS.md`, `Design/CHAPTERS.md`, `Design/EVAMOR.md`, `Teams/confirmed/game-rules.md` (recruiting).

## Start here

**Celestia's own body is kept out of the versions that go out** (coordinator, 28 December, 22:40). The owner had turned it down: "lin need posture fix. celestia is what the fuck bro?"; the reason written down was the staff leaving her hand, which is mended since. The owner has not said yes to it again. `Celeste.OwnBody` off: Lin's body in her colours (`HolyDress`), no staff, no walk-only, `Setup.Build` deletes `Assets/Generated/Resources/Celestia.prefab` so that nothing of the model is built in. On, only for looking: `live.sh healer`; off again: `live.sh dress`. The simulator tests both: `OWN=1` before the command; `staff` and `cape` always with her own body.

| Branch | Holds |
| --- | --- |
| `claude/owner-fixes` (`90556965`) | **READY, for the version after 1.23:** Lin's guard at the face like the owner's picture, rays instead of chevron arrows in the ground marks, dark outlines and hard colour steps on the crater, the new heal beam; Celestia in the old body. `main` at `bcb11a73` is in it. `lin`, `celeste`, `playground` in Unity without a WRONG |
| `claude/celestia-next` (`fca205ea`, holds `claude/owner-fixes`) | **Lin's chin level** (`Tucked` 24 to 0; the owner: the head looks weird when a hero faces an enemy sideways), simulator only, check `chin`; Sanctuary as small as Lin's dome, Unbroken Vow with a jump to a safe place and three pushes, the UI writer's line for it: filmed, `celeste` without a WRONG. Behind the switch: the cape that swings and the design lead's new export (staff head larger, cape with two rows), not seen in Unity. The VFX lead still draws `Holy.Pulse` and `Holy.Blink` |
| `claude/next-join` (`8cc897ee`: also `main` 1.22, the new screens, the boards for the playground's list, the orange button sizes (`claude/interface-buttons-join`), `claude/celestia-next` and the grey body `Assets/Base`) | everything above plus the saved progress plus the playground and the home screens of the interface lead. Compiles, passes in the simulator, not run in Unity. The interface lead writes the new screens on it |
| `claude/lielle` (`3ddf11b9`, from `claude/next-join`) | **Lielle's rules** and bleed, silence and defense break for everybody; `Design/LIELLE.md` has rules, numbers, my decisions and the table against the other classes. Simulator only. No body, not offered to the player; names from the Story lead and texts from the UI writer are still to come (`Kit.cs`, `Glossary.cs`). Unity still has to make the meta files of `Wounds.cs` and `HeroLielle.cs` |
| `claude/progress-checked` (`ca29cfd3`) | saved progress, coins, levels, draws, chapters, missions, mail, shop, daily gift; checked by a second worker, who found and fixed seven faults. How to use it: `progress-contract-answer.md` in the shared notes folder of the sessions |
| `claude/fight-lead-3-bb67d8` | this note and the helper scripts, nothing of the game |

Next steps, in this order:

1. **Unity turn for `claude/celestia-next`:** a film of Lin's level head for the design lead (stand, run, block, attacks, both sides, camera of the game), the part `run`, the parts `areas, playground, daze, reactions, skills of a hero, buttons and menus` with the switch off. Then READY, best with the VFX lead's look of the pushes and the jump.
2. In the same turn her own body, for the owner to judge again: `live.sh healer`, films of the staff head, of the cape while she walks, turns, stops, casts and is launched (simulator: 2 cm into an arm), of the raised sleeve in "third light" at .70 and .75; then `celeste` and `live.sh dress`.
3. After `make_celeste.py` always `paint_eyes.py`, then `paint_face.py celeste`, or her face loses blush, nose and mouth (design lead).
4. The grey body in Unity: on `claude/next-join` `live.sh common` (the interface lead may do it in their turn), film it in the playground, commit the meta files of `Assets/Base`.
5. `claude/next-join` in Unity: `progress`, `playground`, `buttons and menus`, then all of `touch`. On a phone first of all a fresh install: is a new save written?
6. The playground as a list is built (`HudPlay.cs`, interface lead) and waits for the interface lead's Unity turn. While the switch is off, Celestia's board leaves out "Staff push" and "Walk".

### Read this first: 1.26 is finished (29 December, 08:30)

- **1.26 is `claude/stacks` at `b85f011a`; it is merged and with the release lead. This session is closed (coordinator); the Orca main session takes over after 1.26 (`STATE.md`, "Handover").** New since the night: the owner's approved sounds (`claude/sound-126` `f6be65d1`), the UI writer's texts for Lielle (`51e2bceb`), the inside of her hair (`352e8824`), her element "Water" and room for long names in the help (`claude/pages-126` `2e75f5af`), and one repair of her rules (next line). **Celestia keeps Lin's body** (the coordinator's word).
- **Repaired: Lielle's ultimate was spent for nothing 12 times in 100,** because the enemy she stood behind had fallen to somebody else before her blow. Now she goes on to the next one; if nobody is left, the mana comes back. The same for her skill. Check: `spent 24` (195 ultimates, 24 lost before; 197, 1 lost now). She deals 5 % more damage by it (`classes`), rounds within the usual spread. `Design/LIELLE.md` has the rule. The code (`8b60cf63`) ran in Unity in the last two fights: 4 ultimates, 4 blows landed, no error. In none of the four did the target fall first, as the times show, so **going on to the next enemy is proven in the simulator only.**
- **Seen in Unity, 07:50 to 08:23.** Films and checks: `D:/AnimeArt/HeroGacha/work/motion/unity-126/full`, on three commits one after the other: `225955de` (films of defeats, stacks, critical blows; `lin`, `bottom row`, `status`, `celeste`, `light hit`, `skills of a hero`), `6d277c15` (cost, `buttons and menus`, `teams`), `b85f011a` (`text`, `status`, the fights with Lielle). The defeat of Lin, Lielle and an enemy (`lin-fall`, `lielle-fall`, `field`), Lin with 2 and 12 stacks (`fire`: clearly different, higher flames on the fists), critical blows (`crit-lin`, `crit-lielle`), the aiming mark (`demo-fight/row-aim.png`), fights in chapters 4 and 8 with two of Lielle (`fight-lielle`), her pages, the draw and the settings (`demo-pages2`). All right. `celeste` without a WRONG this time, so the Sanctuary line has not come back.
- **What is left as WRONG:** the moving row's 0.6 MB (interface lead, since 1.25). Simulator: the old lines (`holy` "no body to judge", `locks` 1, 2 domes).
- **Cost,** the same as before the sounds: main thread 8.8 ms on average in a fight and 9.0 in a crowd, GPU 1.4 (`work/perf-after/stacks-126-sound-*`).
- **Sounds:** a chapter film writes `sounds.txt`; `Tools/listen.py` makes a clip with sound of it (`full/fight-with-sound.mp4`, `full/lielle-fight-with-sound.mp4`). By the sum in a script nothing is cut off at 60 % volume. **Nobody has listened to a running fight yet;** crackle in a crowd and a stutter at the first sound have to be judged on the phone.
- **Two checks had to learn something new:** the damage numbers in `text` include attack stacks now (`Dealt`). The film word `hard` changes only the swing of a blow; the orange number belongs to real critical blows. New film word `lielle` beside a chapter or `field`: two of Lielle in the team.
- **Open: `playground` did not run to its end in Unity.** My time limit cut it off after Lin's first buttons, clean until then. So the training hall has not been checked with Lielle and her new lines. In a turn: `bash Tools/touch.sh "playground" <file> 900` (three to eight minutes).
- **Accepted by the design lead:** the inside of Lielle's hair and Lin's fall, both sides.
- **Next, for whoever takes over:** 1.27: join the new `claude/stacks` into `claude/evamor` and then into `claude/watch`, run their checks.
- **Not filmed yet:** Lielle's blue revival in the training hall, the gem shop with her, her walk (there is no button "Walk" for her).

### The night before: 1.26 in Unity for the first time

- **The Unity turn of 05:30 to 06:15,** led by the motion lead. Results lie in `D:/AnimeArt/HeroGacha/work/motion/unity-126`.
  - Checks `lin`, `bottom row`, `status`, `celeste`, `light hit`: all ok but one line. Burn is exact (4.0 of 4.0 a second); an ultimate sent by hand lands 0.0 m from the place shown; the bars are right without the poison part.
  - The one line: Celestia, "4 bolts, 2 landed". No fault: in six whole fights of the simulator (427 bolts) 41 flew at an enemy who had just fallen, 15 were blocked or evaded, all others hit. The check counts all three now; that wording has not run in Unity.
  - Critical blows of Lin seen in the film (`hard-lin`): she winds up lower, a broad stroke of fire, a large orange number. Reads well. In a film with the word `hard` every blow only looks critical, so plain numbers there are right.
  - Lin's breaking dome and the crowd with domes (`dome`) seen: right and readable. Two small remarks sent to the VFX lead.
  - **Lielle is switched on (`74e74767`, simulator only):** the design lead has said yes to all of her (`Teams/design.md` on `claude/design-lead-3-396d51`). `LielleMoves.OwnBody` gives her body, page, pictures, place in the team, and opens recruiting and the gem shop (`Amounts.Recruiting`). **None of these pages has been seen in Unity with her.** `live.sh build` makes her body by itself now; `live.sh dress` only concerns Celestia. Small repair, no condition: lying to the left, the inside of her hair is a flat grey area; the model lead gives it strand lines. In the training hall Lin rises in her fire and Lielle in water blue; the others have no light of their own yet.
  - **Dome: right in Unity,** six domes, each enemy turned round at most once. Before, the check added up the turns of all enemies; the trembling itself (up to 27 turns) is mended. In the simulator 2 of 216 domes say "m between them WRONG": two enemies pass each other, or one strikes and the other stands 34 cm beside; over in a third of a second, nobody stays stuck. Left as it is.
  - **Dome and stacks, films `late/fire`:** the breaking dome bursts cleanly, Lin stays visible; with 12 stacks the fire sits on hands and feet while she stands.
  - **Two lines of `celeste` were WRONG once each and are the checks, not the game:** "lightning on Unbroken Vow … she had fallen before it" (the check let an enemy kill her while it waited; mended in `0b666280`) and "Sanctuary … knocked away to 0.7 m" (once in Unity, never in 14 simulator fights; most likely somebody stood in the way or struck him, not proven). `27ca3447` now says so when it happens; if it stays WRONG without that, look at `Celeste.Repel`.
  - `Tools/comments.py` matters: twice a line of code had slid behind a comment and no longer ran (sparks of a blow, smoke of the dome). When it prints something, look whether the code belongs in front of the comment before deleting it.
- **Not explained:** burn showed 13.9 instead of 5.9 a second once in Unity (1.25.1, `3adabdb7`) and never again. Most likely the old line also counted what others did to that enemy.
- **No phone has run 1.26 yet.**
- **`claude/stacks` (`6a15845a`) held at first:** 1.25 as shipped, 1.25.1 up to `e8488c5c`, the stacks, the slashes (`claude/vfx-126`), Lielle's own motion (`claude/motion-lielle` up to `41d85909`). Compiles, simulator checks clean but for the old lines (`holy` 4, `locks` 1), one of `staff` (told the motion lead) and one of `dodge` ("answers with the fist") that came once in 36 fights and is not explained. **Never run in Unity.**
- **New rules in it:**
  - A blow in close combat knows at its start whether it will be critical (`Strike.fate`, `Fighter.Fated`), for the one it is aimed at. The motion lead reads it on `claude/motion-critical` and joins `claude/stacks` there. Check: `fate <first seed> <seeds> [seconds]`.
  - Ultimates go where the player sends them: `Hero.Ask(place)`, `Hero.Aims`, `Hero.AimSize`, `Hero.Aimed_(finger, out at, out who)` (`HeroAim.cs`). A tap is `Ask()` as before. The interface lead has built the finger part (`HudAim.cs`, marks from `Areas`). Check: `aimed <seeds>`.
  - Lielle comes into the game with one switch: `LielleMoves.OwnBody` on gives her body, her page, drawing (`Amounts.Recruiting`) and her place in the team (`Amounts.Lielle`). It is off until she was seen in Unity and the design lead has said yes. `LIELLE=1 ./sim.exe progress` checks the draws with her.
  - Lielle no longer dodges out of her own great thrust (the skill was wasted). Her basic attacks reach 1.2 m, to the point of the blade: 8.2 rounds instead of 7.9.
- **`claude/evamor` (`da482a2f`), 1.27,** holds all of 1.26 (`27ca3447`) and her eight texts. Mor no longer spends Numbered Days on somebody who cannot be marked. `evamor` over 180 fights: no fault, 2 fights not judged because a heavy blow felled a sister early. Balance: 7.4 rounds, with a Lin in that place 7.8 (`Design/EVAMOR.md`). Never run in Unity.
- **Evamor,** her rules on top of this 1.26. 7.7 rounds, Eva left alone in 53 % of the changes (72 fights). Both sisters are older now, about as tall as Lin (owner); the rules stay.
- **Still open for 1.26:** the Unity turn; columns with an effect (changes the balance again, needs texts); the draft skills of the enemy classes, which nobody uses as heroes (the classes themselves stay: enemies, Evamor and the mage need them).
- **`claude/watch` (`6a869087`, with all of 1.26 up to `27ca3447`), on top of `claude/stacks`:** the Old Watch runs in the simulator, switched off (`Foe.Watches`). Numbers in `Design/ENEMIES.md`. Missing: the bodies `Unquiet soldier`, `spearman`, `captain` in `Resources` (the owner has not seen them yet), stance behind the shield and spear thrust (motion lead), and `perf crowd` with 8 and 10. With squads the endless fight lasts 7.8 rounds instead of 8.1.
- **The UI writer** has written everything asked so far.

### Before that: Evamor's rules run, 1.25 is judged, new enemies are on paper (29 December, 04:15)

- **1.25, fight part: READY.** I judged the films in `D:/AnimeArt/HeroGacha/work/fight/1.25`. `main` `b1820245` holds it, with my `9d17b566`. Left for 1.26: the lanterns of chapter 6 are hard to see (VFX lead).
- **`claude/stacks` (`3c2c4c17`), version 1.26:** Lin evades 25 % instead of 40, her dome rests 10 s instead of 7. So that the agreed balance holds, enemy blows are 12 % weaker (`Foe.Blow`) and chapters 3 to 8 begin a little easier (`Trial.cs`). AUTO wins chapters 2 to 8 in 100, 78, 66, 59, 56, 59 and 53 % of the fights. Two checks no longer fail by chance.
- **`claude/evamor` (`22f84774`, on top of `claude/stacks`), version 1.27:** Evamor's rules (`HeroTwins.cs`, `Design/EVAMOR.md`). Simulator only: `evamor [last seed] [first seed]` checks each rule, `twins <fights> <seconds> [seed offset]` measures. Eva is left alone in 47 % of the changes; 7.9 rounds against 8.2 with a Lin. She has no body, no texts, no card and is offered to nobody. In a fight `Hero.Team` holds six bodies then.
- **New enemies:** roles in `Design/ENEMIES.md` on this branch. No code before the owner has seen the pictures.
- **The dark mage** is accepted as a draft; her marks are called night stars now (`Design/MAGE.md`). No code before the owner has picked her look. Then the first step is measuring Dark Star together with Dragon Flame.
- **Open for 1.26:** a Unity turn for `claude/stacks` (never run there; the word check needs Unity); Lielle's prefab and offering her to the player; ultimates aimed by hold and drag; columns with an effect; poison and the unused draft classes out (keep `Job.Mage`; `Job.Supporter` is Evamor's place now); playground boards for attack down and defense down (tell the UI writer); join `claude/vfx-slash`.

### Before that: motion has its own lead, 1.26 is joined, Lielle stands longer (29 December, later)

- **Motion is no longer ours** (owner, through the coordinator; WORKING.md, "Teams"). The motion lead (branch `claude/motion-lead-0f59e7`, note `Teams/motion.md`) owns how bodies move: `Poses, PosesSkills, Poser, Gait, Footwork, Runner, Sway, Cloth, HealerBody, HealerCloth, HealerMoves, HealerFighter, HolyDress`, Celestia's own body, its film in Unity, Lielle's and Evamor's poses. We keep rules, skills, numbers, classes, targeting, enemies, balance, camera, saved progress and when a blow counts. `Fighter.cs`, `Hero.cs`, `HeroDodge.cs` are shared: each asks the other first. The handover was sent; everything below about Celestia's body is history.
- **Expected conflict:** the motion lead repaired the staff on their own before my handover reached them. Their branch and `929e6e48` conflict in `HealerBody.cs`, `HealerFighter.cs` and three simulator files. Theirs counts. `claude/stacks` holds my version until 1.25 is joined into it.
- **`claude/stacks` (`bfe4850c`) is the branch for 1.26:** the 1.25 state `929e6e48`, the stacks, the UI writer's words and the interface lead's four signs (`claude/interface-126`, `4c92100d`), Last Ember in steps of 5, Lielle standing longer. Compiles, simulator checks clean but for the old lines of `holy` (4) and `daze` (12). Not in Unity; the word check needs Unity.
- **Lielle stands longer:** an enemy she brings down makes her skill ready 3 s sooner and gives back 10 % of her health. 8.5 to 8.9 rounds, falls a minute 0.98 to 0.76. Numbers and what was tried: `Design/LIELLE.md`. New check `why <fights> <class>`: what hurts a hero and when it falls. The skill text still has to say it (facts `preyrest`, `preymend`; UI writer).
- **Unity queue after 1.24** (release lead): VFX, motion lead, then we with the fight checks of 1.25.
- **Evamor (1.27):** newest words `Teams/confirmed/twins.md`: two sisters, black Eva (1.18 m, long white sword, white ring shield) and white Mor (1.02 m, black bow). Rules and numbers are filled in there; the older lines on weapons further down are out of date. Next for us: the rules, in the simulator.
- **Open for 1.26:** Lielle's prefab and offering her to the player, ultimates aimed by hold and drag, Lin's evade 40 to 25 %, dome rest 10 s, columns with an effect, poison and unused draft classes out.

### Newest of all: Celestia's own body, 1.24, stacks (29 December, after 02:00)

| Branch | Holds |
| --- | --- |
| `claude/fight-124` (`d96c8649`) | **READY for the fight part of 1.24.** Interface branch `6bb34793`, the fix of the lost target, 22 meta files. Run in Unity at `d66dca8a` (01:40 to 02:01): skills of a hero, daze, reactions, areas, run, columns, celeste, playground clean. "Buttons and menus" had 24 WRONG, all layout or words; the interface lead has the list. Not run: hits, ember, fallen |
| `claude/celestia-staff` (`929e6e48`) | **For 1.25**, on the interface lead's `d419bd26` plus `d96c8649`: Celestia's staff and sleeves, the design lead's turned Unquiet (`d7dd3801`), Lielle's body and the repaired heads (`a346dc64`). Simulator only. `Celeste.OwnBody` is still off |
| `claude/stacks` (`38360070`) | **For 1.26:** the stacks, now with everything of `claude/celestia-staff`; Last Ember in steps of 5; facts `stackworth, atkmost, atkleast, defmost, defleast`; no word over the head for a broken defense. Waits for the UI writer's texts and the interface lead's signs |

- **Lost target** (heroes stood and threw errors for ever): a living enemy was taken away and stayed named as opponent. In the game only the playground does that (fewer dummies). 1.23 and 1.24 before `d66dca8a` have it. Check: `gone 40`.
- **Celestia's staff, cause:** `HealerBody.Keep` took it out of her hand on purpose when she fell and laid it beside her; the check `staff` skipped those pictures. Facing left, moving the second hand also dragged the staff, which hangs on that hand's bone. Now it stays in the fist in every picture. The check measures falls, floor, body, face and flips. What is left: for a moment while she falls or gets up it cuts up to 5 cm into her body, and up to 3 cm nearer to her face than the rule wants, the margin that rule always had.
- **Celestia's sleeves, cause:** the cut turned stiffly with the forearm, so the wide side stood out 70 degrees away from hanging down, and the rules for single points pulled against each other. Now `HealerCloth.Hang`: the wide side sinks down round the arm, the hem trails softly, on a raised arm it slides down. Check: `sleeve` (32 faults with the old rules, none now). `Tools/play_moves.py` still has the old sleeves, so Blender films show them wrong.
- **Simulator:** `Unity.cs` now keeps every turn at length one, as the engine does; before that `staff` measured up to 2.5 cm that were not there.
- **In the 1.25 Unity turn:** `live.sh healer`, then `build` for the new models (`refresh` alone keeps the old body); film a whole fight with her and every move close up, also falling, lying and getting up; send it to the coordinator and the design lead. If the staff holds and nothing looks broken, `OwnBody` goes on; else 1.26, and 1.25 does not wait. Also: `unquiet` (shield now on the right arm, the Eldest without its left hand), each chapter once, sound on, meta files of `Assets/Lielle` and `Assets/Unquiet`.
- **The design lead is building a new Celestia** (hand closed round the staff, rose, halo after her new card): not built yet. When it comes, run `staff`, `sleeve` and the film again.
- **Next for 1.26:** Lielle's prefab from `Assets/Lielle` like `Setup.Healer`, Lielle stronger (part of her cooldown back for a kill), then the rest of the list below.

### 1.24 and 1.25 (29 December, 00:20)

| Branch | Holds |
| --- | --- |
| `claude/next-124` (`e496feee`) | **Candidate for 1.24, needs a Unity turn.** Joins `claude/lielle`, the writer's words, the interface's buttons, `main` 1.22 and the VFX branch; mends the small faults of the review (a tapped portrait no longer moves the targets, best round only when beaten, texts name the damage at the hero's level) |
| `claude/next-125` (`89d9960f`, from `claude/next-124`) | **Crushing blow** (`Crush.cs`, `Design/CRUSH.md`), **rules of the eight chapters** (`Trial.cs`, `Design/CHAPTERS.md`), tap on an enemy (`Wanted.cs`), voice events (`Voice.cs`), **calculated sound and vibration** (`Tones.cs`, `Sound.cs`), two playground moves, help and glossary in the writer's words |

- **Result, at the levels the story pays for (1 to 8):** AUTO wins chapters 1 and 2 always, 3 and 4 in 75 %, 5 to 8 in 50 to 58 %; well played wins 92 to 100 % everywhere; untouched 8 to 21 % from chapter 4 on. In the endless fight good play leads AUTO by about 2 rounds. "Well" is a program, not a person. Table: `Design/CHAPTERS.md`.
- **The coordinator's five decisions of 29 December are in:** last kick of a chain shows in 94 to 98 %; an ultimate every 7 to 10 s, none in the first 5 s, AUTO waits for three enemies, a giant or a badly hurt one; the last two enemies come; from second 25 of a story round blows grow and healing fades, a few rounds still last over 45 s (Celestia alone against the giant); `Arena.TeamHealth` and `Arena.FoeHealth` for the bar.
- **Whole fights last 70 to 107 s,** less than the 2 to 4 minutes the coordinator had in mind.
- **Lielle against the other classes, after the slower ultimates** (`classes 32 400`, one Lin replaced, rounds with crushing blows): Healer 9.7 rounds, Ranger 9.2, Mage 9.0, Supporter 9.0, Warrior 8.8, Knight 8.5, **Lielle 8.3**. She falls most often after the knight and needs more before 1.26.
- **Open, for 1.26:** in one of 16 seeds her skill missed 2 of 12 targets, which were invulnerable at that moment, near the edge of the court (`lielle 16`).
- **Checks in the simulator:** `blow, play, progress, lielle, linc, react, vow, crowd, light, dome, dodge, guard, chin, tones` without a WRONG. `locks` still says WRONG in its three old lines; `holy` and `daze` were last run before the sound was added and showed only their old lines.
- **Not done:** nothing of 1.25 has run in Unity; nobody has heard the sounds (measured only; files in `D:/AnimeArt/HeroGacha/sounds/1.25-draft`); vibration and tap on an enemy were never tried on a phone; the pose "crush" was never seen; chapter 6 has no mark at the goal.
- **Conflicts to expect:** both branches with the interface branches in `Hud.cs` and `screens.txt` (theirs to join), with the VFX branch only in `FilmCheck.cs` (mine).
- **First in the next Unity turn:** `next-124` with `areas, playground, daze, reactions, skills of a hero, buttons and menus, run, progress`; meta files for `Wounds.cs`, `HeroLielle.cs`, `Assets/Base`. For `next-125` also those of `Crush.cs, Trial.cs, Wanted.cs, Voice.cs, Tones.cs, Sound.cs`, a film of the crushing blow landing and interrupted, and chapters 2, 4, 6 and 8.
- **After that, 1.26:** Lielle to play, ultimates aimed by hold and drag, Lin's evade 40 to 25 %, dome rest 10 s, columns with an effect, poison and unused draft classes out.

### Attack and defense in stacks, for 1.26 (29 December, 01:36)

Branch `claude/stacks` (first built at `a556cd83`; newest state above). Rule: `Teams/confirmed/stacks.md`; how it is built, the table of skills and all numbers: `Design/STACKS.md`; code: `Assets/Game/Stacks.cs`; check: `sim.exe stacks 6`.

- Done: one place for all stacks, nine sources moved over, `States` with `AttackUp`, `AttackDown`, `DefenseUp`, `DefenseDown`, all simulator checks clean but for the old lines of `holy` and `daze`.
- The balance of the chapters holds. The defense break stays at 30: its number makes no difference (0, 30 and 60 measured with 96 fights each), because it catches 1 % of the damage. So Lielle must become stronger another way: first try part of her skill's cooldown back for a kill (coordinator), then a short moment untouchable after a kill, before more health.
- Open: not in Unity; the signs in `HudRow.cs` are only a stopgap until the interface lead draws them; the texts still say per cent until the UI writer has changed them.

### Newest state (29 December, 00:55)

| Branch | Holds |
| --- | --- |
| `claude/fight-124` (`6bb34793`) | **This is what I test for 1.24:** the interface lead's `e1bfb799` and one repaired line in `HolyCheck.cs`. The check "the enemy beside her is stunned" could pick an enemy who had just been stunned and cannot be stunned again for 1 s; found by reading, still to be confirmed in Unity. Compiles. If the clean-up goes into `main` first, join `main` before the turn. |
| `claude/next-125` (`f9c5f7e9`) | everything of 1.25: interface `c478a452`, UI writer `2d350ec5`, VFX `9a05cce2`, 1.24, the six bodies of `36e0ad28`, lanterns in chapters 6 and 8, chapter 7 without a healer. Compiles; the simulator checks show only the old lines of `holy` and `daze`. Not in Unity. |

- **Waiting for:** the Unity turn (the release lead writes), and the design lead's turned models (shield on the right arm, the Eldest without its left hand). With them set `ShieldLeft` in `Unquiet.cs` to false; it changes both.
- **In the 1.25 turn:** `live.sh unquiet`, then the film words `fighter, shield, caster, giant, eldest, eater` put that body on the dummy. Look at: stance, shield in front on both sides, light, being hit, falling, lying, thrown, the camera going to the light in chapter 6, one lost fight for the bar. The lamp in the Lantern Eater lights at once, the light flies 0.8 s: decide after the film.
- **Lielle's kills** (`classes 16 400`, all 16 fights each): 24 % of all enemies, 12.8 a minute on her feet, the most of all classes (Mage 10.0, Warrior 9.5, Ranger 6.7), but 13.9 before each fall (Mage 27.1, Warrior 25.0, Ranger 18.8). She kills fast enough and falls too early.
- **The twins: Evamor together, alone Eva (black, knight) and Mor (white, ranger)** (1.27; words and rules: `Teams/confirmed/twins.md` of the coordinator, branch `claude/elastic-antonelli-8d5ed8`). Nothing is built. For the plan:
  - Two `Hero` bodies with one shared core (mana, skill, ultimate, level); a class that can change in a fight; "down only when both are down". The shown name changes with the form: Evamor, then Eva or Mor when the other falls, and back when both stand. Eva counts as a knight for enemies, Mor as a ranger.
  - Who falls first: balance through how damage is shared, not through threat. My proposal: Eva passes one third of each blow to Mor. It is the coordinator's or the owner's call.
  - Weapons: a bow of light for Mor, short sword and round shield for Eva. Own key poses to make, bow: stance, draw, loose, walk and run with it, skill, ultimate. Sword and shield: stance, two basic attacks, block, walk and run, skill, ultimate. Weapons appear when a fight begins.
  - A body changes its leading hand with the side it faces (`Poser.Bone`), but a weapon stays in its hand. The shield bearer of the Unquiet has the same question (`Unquiet.cs`, `Crossed`): see in the film how that looks before poses for Eva are drawn.

### Feel of the fight, measured (28 December, 23:40)

Simulator `feel 24 700`: the game's team of four Lins and Celestia, 24 fights with Auto. It complements `Design/REVIEW.md` of the coordinator. Not looked at in a film yet.

1. **No sound at all:** no audio source or clip anywhere in the code. 5.0 hits a second are silent.
2. **The strong kick at the end of a chain looks like any other blow to whoever is hit:** 84 % of 9,701 kicks caused only a flinch, 91 % of the usual blows. Its hit stop is twice as long (0.16 s against 0.08 s), its wind-up is 0.20 s against 0.15 s.
3. **Rounds drag from round 10 on:** 8 s in round 1, 28 s in round 5, 56 s in round 10, 101 s in round 14. The last two enemies alone take 6.7 s of round 5 and 9.1 s of round 14.
4. **Ultimates are never missing, there are too many:** none of the rounds won went by without one; in round 10 it is 12.5, one every 4.5 s. The first comes on average within 6 s, in round 2 after 0.1 s, often into an unhurt crowd.
5. **Nobody can see who is winning:** the screen counts enemies, not their health. A lost fight goes on for 39.6 s after the team fell below half its health, and 10.2 numbers and words hang in the air on average.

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
- **Pictures and clips:** `D:/AnimeArt/HeroGacha/work/owner-fixes-2026-12-28/show` and `films`; of the turn at 22:37 `guard-4`, `old-body`, `vow`, `check-switch-off.txt`, `check-vow.txt`.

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
