# Motion team

Written by the Motion lead only (rules: "Teams", "Write it down as you go" and "One task per session" in WORKING.md). The long history up to 30 December 2026: `git show 62f84f5d:Teams/motion.md`.

- **Task:** how every body in the fight moves. Owner, 29 December 2026: "should fight lead handle both motion and fight rule?", then "Yes, start one".
- **Held by:** Claude Motion lead, session of worktree `cool-goldwasser-ec5584` (branch `claude/cool-goldwasser-ec5584`), since 30 December 2026, 00:45, from the Claude Motion lead on `claude/motion-lin` (`62f84f5d`), under the coordinator `local_1269bfa5-8fc0-4a4b-aac2-a014d2d3417f`.
- **Status:** batch done offline; waits for its Unity turn (30 December 2026, 01:20: 1.30 is being built, 2.1 GB of RAM free).

## This batch (for the release after 1.30)

Owner: "K expect better model , better form as well", and "i think ur model and motion of the unquiet is very good. So i will let u decide the motion from now on. after model confirm please redesign current motion (all) as u see fit. no limit". Lin first: how she stands, runs, strikes and falls at fight size. Celestia and Evamor wait for their new bodies.

**Done, checked offline only. Nothing of it has been seen in Unity** (30 December: the Release lead held the slot and 3.4 GB of RAM was free, 6 are needed).

- **Lin stands** in an open triangle: feet .35 and -.33 apart, the back knee turned out, the chest open to us (`Boxer`, `BoxerLow`). **Runs** with a little more lean.
- **Lin strikes**: hooks and jab wind up further from the hips and drift on after the hit (`Poses.Past`); reach is the same within .003. The critical back hook sweeps down across her: away from us it looked like a raised arm. In the side kick the free fist is off her face.
- **Lin is hit**: her own two hit poses are bigger, and the light flinch of every body is 14 degrees in place of 9 (`Jolt`).
- **Falls, every body**: lying bodies touch the floor (6.6 to 8.6 cm above it before), legs closer together, the arms of the dead beside the body. Celestia keeps the back leg lower (`Tumble.Gown`): a raised knee lifted her hem.
- **Lielle is hit**: poses of her own in place of the unarmed ones (`Struck`, `Folded`, `Totters` in `LielleMoves.cs`); the blade stays in front of her. To see them: `draw ... "staggered,struck low" who=lielle`.
- Knight and Mage lean less in their guard.

For the owner: `D:\AnimeArt\HeroGacha\work\motion\lin-form-2026-12-30\lin-before-after.mp4` (42 s, simulator, before and after side by side). The stance, the lying body and the hit show the difference most; run and punches changed only a little.

**Still WRONG in the checks, all of it also before this batch:** `daze`, hero knocked away and stunned, 2.6 cm off the floor (limit .5, was 8.6); `CRIT=1 straight 0 2 mixed`, Lielle's victory pose (69 pictures); `robe`, Celestia "Defeated", hem 35 cm; `sleeve`, 3 lines; `lielle 8`, her skill from 12 places works in 10 (a rule line, for the Fight lead).

**Checked at the sizes of build 2 as well** (`BUILD=2`, team `lin`): guard, straight, posture, linc, light, dodge, chin, play, held and blow are clean. `daze` is WRONG there: the hips move up to 16.5 cm in a picture when a stunned body lies down (the same before this batch) and, in some runs, the enemy lies 1.1 to 1.4 cm off the floor (8.4 before).

**Next step: one Unity turn** (coordinator, 30 December: on this branch with the new Lin, `8a2f596a`, merged in `9df08811`; look at today's Lin only if the new one fails). `main` with 1.30 (`c4633af5`) is merged in `a7981726`, checks and films without a window (`Live.cs`) included. 1.30 had taken the changes of `claude/motion-lin` out (`1911e875`); `09489c76` undoes that before the merge, so they are here, and later merges of `main` are plain ones. When 1.30 is out, a slot is free and 6 GB of RAM are free: film Lin's stance, run, both attacks with the kicks, a light and a heavy hit, a fall and her victory, Lielle staggered, Celestia knocked down; judge at fight size, and for the Model lead her brows over the fringe, blinking, the locks at the temples, the coat in the kicks and Lielle's rapier in the hand; close the editor this turn started, and only that one (owner's rule, 30 December, through the coordinator: `live.sh quit`); give the slot back; report READY with what was seen. The project folder is this worktree itself: pictures filled in with `git lfs checkout`, `Library` and the borrowed folders copied from the main folder (all ignored by Git). `Logs/turn/turn.sh begin`, `ready`, `film <name> <scenes>`, `end` runs the turn (ignored too; copies of `live.sh` and `film.sh` that point here). The film run empties `Logs/film` first, so nothing else may lie there. The merged state compiles (game and editor code), and the simulator checks show only the faults listed above. After the turn: Lielle's longer stillness before the thrust with the Fight lead.

**After the turn: the moves of the frost warrior** (`Teams/confirmed/frost-warrior.md`; coordinator, 30 December: after the turn, not before). Stance, run, dash, attacks, skills, reactions, fall and victory with two axes, chains and tail; attacks only once the Fight lead has settled the kit. Agreed with the Model lead on 30 December (build 2, sizes and rest pose of Lin; folder `Assets/Frost`, `Tools/make_frost.py`): dragon tail `Drake_0..8` under the hips, which gets code of its own here (heavy, slow, holds itself up, off the legs, above the floor); long locks `Hair_tail_L_0..6` and `_R_` under the head; short hair and bows `Hair_lock_*`; hip cloth `Cloth_Skirt_0..4_0..3`, open, to be tried with the coat check as soon as the first file is here; crystal `Charm_0..1`; `Axe_R` and `Axe_L` under the hands, origin in the fist, shaft and edge as Lielle's blade lies; hanging chains `Chain_R_0..5` and `_L_` under the axes, and `Link.fbx` for a chain of any length between hand and axe.

**After the frost warrior: the katana tank who parries** (`Teams/confirmed/katana-tank.md` on `main`; coordinator, 30 December: for later, nothing to do yet).

## Where the earlier work stands

- **In `main` or in 1.30, nothing left to do:** skirts and Celestia's closed robe (`550cfa7d`), Evamor's moves (through Interface), critical blows, the crushing blow, victory poses, Lin's boxing stance B, Celestia's robe in falls.
- **On this branch only, never run in Unity** (from `claude/motion-lin`): walk and run upright in the picture, hips leaning less than chest, more swing of shoulders and arms (`Runner.cs`, `Fighter.Stage`, `HealerFighter.Upright`); Lin's fists closed in code (`Fist.cs`); Celestia known by the bone `Staff` in place of her cape bones; the angel's poses and draw for "At Your Side" (`Rallies_`, also alone as `ed7f3098` on `claude/motion-angel`).
- **Lin's body `13aea0ea` is dropped** (30 December: the owner says her face looks bad). The Model lead builds a new Lin on `claude/great-jepsen-5dbf3f`; the coordinator wanted this branch to go in together with her. It does not need her: the body in the game now (build 1) was drawn in all new poses and looks right, and the checks ran at both sizes. So it ships alone (coordinator, 30 December).

## Waits for others

- **The new Lin** (Model lead, `local_88c3671c-d1d7-4ce1-a74d-2e5e3547ef73`): final since 30 December, face accepted by the Design lead: `8a2f596a` on `claude/great-jepsen-5dbf3f` (also `D:/AnimeArt/HeroGacha/work/lin-model/build4-2026-12-30/red/out/`). She needs this branch. The join of both branches has no conflict, its game code is the same as here, and it compiles. **Her coat needs no change in `Cloth.cs`**: on the moves of this branch `BUILD=2 run.sh coat <lin.bin> who=lin` is clean with the final body in 24 of 24 runs (stance, run, both attacks, dash, flying knee, steps, three falls, two staggers), the hem at most 2.9 m/s while she stands. Closer spacing was tried and is worse: with 11 and 10.5 cm 2 of 12 are wrong, with 10 and 10 cm 6 of 12. The jumping hem seen before was Nashira's coat, not hers. Agreed: sizes of `FORM 2` stay equal to build 2 in `Builds.cs`; finger bones and rest pose stay; braid `Hair_tail_*`; coat `Cloth_Skirt_0..7_0..3`, open in front; no bones with the names of other heroes' things. Simulator only, not seen in Unity.
- Celestia's new short dress (Model lead, after the Design card). Rules agreed: comes in only with `a0d9b98c` (on this branch); keeps the bone `Staff`, no other body gets a bone of that name; skirt `Cloth_Skirt_<chain>_<row>`, 10 chains of 4, one closed ring with even gaps (a gap over 1.4 times the others counts as an open coat); built at the size of her hips as Lielle's, not with the .805 of the robe; opaque tights, the hem rises in falls. After the export check skirt, staff and falls before Unity.
- Evamor's four new bodies (Design card first): then prefabs `Resources/Angel` and `Resources/Wolf`, the wings (bones `Wing_L_0..3`, `Wing_L_Fan_0..4`, same for R, no movement written), build 2 sizes in the second entry of `Builds.all`, take the stand-in `Ring` out of `SpiritHand.Find` once Eva has `Sword_L`. The sisters' motion redesign waits too.

## Redesign order, after Lin

Fixed: the hit moments, reach and numbers of the fight rules; no body leans left or right; no chevron shapes; the fight camera decides what reads. The mark is the Unquiet: one outline per hero, told apart at fight size without colour, few poses, each clean.

1. **Lin** (hot, forward, never still). Stance, punches, hits and falls are done (above); open: her kicks, block and victory.
2. **Celestia** (upright, soft, hopeful). Each of the four spells gets its own gathering gesture with the staff; victory and defeat of her own; getting up by planting the staff.
3. **Lielle** (narrow, still, sudden). Her own hit and stagger are done; open: longer stillness before the thrust and a quicker blade. The last lunge of Attack 1 and 2 already opens towards us facing right.
4. **Evamor** (two that move as one). Each sister's rhythm set off from the other's; plain poses, skirts kept down, no low camera.
5. **Shared reactions and falls.** Weight and order (head first, then chest, then arms), no body lying above the floor.
6. **The Unquiet** stay the mark; touched only where a hero's new reaction needs an answer. The soldiers are parked (owner).

## Who owns what

- **Mine:** `Poses.cs` (with `Poser`), `PosesSkills.cs`, `Gait.cs`, `Footwork.cs`, `Runner.cs`, `Sway.cs`, `Cloth.cs`, `Fist.cs`, `HealerBody.cs`, `HealerCloth.cs`, `HealerMoves.cs`, `HealerFighter.cs`, `HolyDress.cs`, `RapierHand.cs`, `LielleMoves.cs`, `LielleFighter.cs`, `Tools/play_moves.py`, and in `Tools/sim` the files `Staff.cs`, `Sleeve.cs`, `Robe.cs`, `Draw.cs`, `Cape.cs`, `Chin.cs`, `Guard.cs`, `Blade.cs`.
- **Shared, ask the Fight lead first:** `Fighter.cs`, `Hero.cs`, `HeroDodge.cs`. When a blow counts, reach and numbers are theirs.
- **Model lead's:** `Assets/Celeste/*`, `Assets/Lielle/*`, `Tools/make_celeste.py`, `Tools/celeste_parts.py`. Bone names, rest pose, the open hand and the origin of `Staff` stay.
- **Design lead's:** the verdict on looks.
- Two small lines of Motion are in Fight's files: `Sign(...)` in `HeroTwins.cs` and `HeroForms.cs` delay her next blow by about 0.4 s so that the look can be seen; the Fight lead measures whether it costs too much.

## Traps and tools

- `run.sh` ends with 0 even after a crash: look for "Unhandled exception" as well as "WRONG". `play` needs its numbers, `light` also a team (`light 0 8 lin`): without it, it prints nothing and checks nothing. `CRIT=1` before a command makes every blow critical, `BUILD=2` takes Lin's new body sizes.
- The pose of a hero is mirrored in the middle of a turn: hips leap about 177 degrees in one picture while the root turns smoothly. Whatever hangs on a body must notice that (`Cloth.Leaps`).
- The training place raises a fallen hero after 2.4 s, and Evamor as soon as both sisters are down; a check of a fall holds that back (`Lately` in `Tools/sim/Wolf.cs`).
- The simulator cannot play recordings; stances from recordings are not judged there. Its bodies: `D:/AnimeArt/HeroGacha/work/motion/sim-bodies`, copied to `Logs/bodies`, never to `Logs/film`, which a film run in Unity empties. It wants whole paths to them.
- Judge at the size of a fight; large close-ups misled twice. `draw ... aside=-3.4 see=leftmost` shows the edge of the screen.
- `Tools/motion`: `moves.sh`, `wolf.sh`, `skirts.sh`, `lining.py`, `ghost.py`, `union.py` (conflict in `sim.csproj`: keeps both sides), `unity.sh` (the old windowed turn; turns now run without a window, `Tools/turn.sh`).
- `measure.sh` leaves the game playing: `Tools/live.sh stop` before a refresh.
- After a Unity turn keep only what the owner needs to see; copy no test output to the Drive.
