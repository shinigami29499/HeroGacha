# Motion team

Written by the Motion lead only (rules: "Teams", "Write it down as you go" and "One task per session" in WORKING.md). The long history up to 30 December 2026: `git show 62f84f5d:Teams/motion.md`.

- **Task:** how every body in the fight moves. Owner, 29 December 2026: "should fight lead handle both motion and fight rule?", then "Yes, start one".
- **Held by:** Claude Motion lead, session of worktree `cool-goldwasser-ec5584` (branch `claude/cool-goldwasser-ec5584`), since 30 December 2026, 00:45, from the Claude Motion lead on `claude/motion-lin` (`62f84f5d`), under the coordinator `local_1269bfa5-8fc0-4a4b-aac2-a014d2d3417f`.
- **Status:** working, since 30 December 2026, 00:45.

## This batch (for the release after 1.30)

Owner: "K expect better model , better form as well", and "i think ur model and motion of the unquiet is very good. So i will let u decide the motion from now on. after model confirm please redesign current motion (all) as u see fit. no limit". Lin first: how she stands, runs, strikes and falls at fight size. Celestia and Evamor wait for their new bodies.

**Plan** (done ones marked):

1. [x] `main` merged, game and editor code and the simulator compile, baseline checks run.
2. [ ] Lin on her new body (build 2, `Logs/film/lin2.bin`): a page of every motion, judged at fight size.
3. [ ] Pose faults of the baseline: `guard`, `straight 0 2 mixed`, `daze`.
4. [ ] Lin: stance, walk, run, Attack 1, Attack 2, dash and knee, her own flinch, block, victory, fall.
5. [ ] Checks again, pictures and a film for the owner in `D:\AnimeArt\HeroGacha\work\motion\lin-form-2026-12-30`.
6. [ ] A Unity turn when a heavy slot and 6 GB of RAM are free.

**Baseline on the merged branch** (30 December): clean: `light 0 8`, `play 0 2 mixed`, `linc 0 3 mixed`, `chin`, `blow 3`, `dodge 0 3 mixed`, `straight 0 2 lin`, `blade`. Wrong: `guard` (Attack 2 right, rear fist .20 beside the middle of the face); `straight 0 2 mixed` (Knight and Mage, chest 3.2 and 3.3 degrees, limit 3); `daze` (knocked away: 6.6 to 8.6 cm off the floor); `lielle 8` (the skill from 12 places: 10 of 12, a rule line, told to the Fight lead with the report).

## Where the earlier work stands

- **In `main` or in 1.30, nothing left to do:** skirts and Celestia's closed robe (`550cfa7d`), Evamor's moves (through Interface), critical blows, the crushing blow, victory poses, Lin's boxing stance B, Celestia's robe in falls.
- **On this branch only, never run in Unity** (from `claude/motion-lin`): walk and run upright in the picture, hips leaning less than chest, more swing of shoulders and arms (`Runner.cs`, `Fighter.Stage`, `HealerFighter.Upright`); Lin's fists closed in code (`Fist.cs`); Celestia known by the bone `Staff` in place of her cape bones; the angel's poses and draw for "At Your Side" (`Rallies_`, also alone as `ed7f3098` on `claude/motion-angel`).
- **Lin's new body** (`13aea0ea` on `claude/model-ready`) goes into the game only together with this branch. It is not in 1.30.

## Waits for others

- Celestia's new short dress (Model lead, after the Design card). Rules agreed: comes in only with `a0d9b98c` (on this branch); keeps the bone `Staff`, no other body gets a bone of that name; skirt `Cloth_Skirt_<chain>_<row>`, 10 chains of 4, one closed ring with even gaps (a gap over 1.4 times the others counts as an open coat); built at the size of her hips as Lielle's, not with the .805 of the robe; opaque tights, the hem rises in falls. After the export check skirt, staff and falls before Unity.
- Evamor's four new bodies (Design card first): then prefabs `Resources/Angel` and `Resources/Wolf`, the wings (bones `Wing_L_0..3`, `Wing_L_Fan_0..4`, same for R, no movement written), build 2 sizes in the second entry of `Builds.all`, take the stand-in `Ring` out of `SpiritHand.Find` once Eva has `Sword_L`. The sisters' motion redesign waits too.

## Redesign order, after Lin

Fixed: the hit moments, reach and numbers of the fight rules; no body leans left or right; no chevron shapes; the fight camera decides what reads. The mark is the Unquiet: one outline per hero, told apart at fight size without colour, few poses, each clean.

1. **Lin** (hot, forward, never still). Bigger wind-up and follow-through in the hips for every punch and kick; her own flinch, block and victory in place of the shared ones.
2. **Celestia** (upright, soft, hopeful). Each of the four spells gets its own gathering gesture with the staff; victory and defeat of her own; getting up by planting the staff.
3. **Lielle** (narrow, still, sudden). Longer stillness before the thrust and a quicker blade; her own hit and stagger; the lunge turned so that we do not see only her back facing right.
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

- `run.sh` ends with 0 even after a crash: look for "Unhandled exception" as well as "WRONG". `play` and `light` need their numbers.
- The pose of a hero is mirrored in the middle of a turn: hips leap about 177 degrees in one picture while the root turns smoothly. Whatever hangs on a body must notice that (`Cloth.Leaps`).
- The training place raises a fallen hero after 2.4 s, and Evamor as soon as both sisters are down; a check of a fall holds that back (`Lately` in `Tools/sim/Wolf.cs`).
- The simulator cannot play recordings; stances from recordings are not judged there. Its bodies: `D:/AnimeArt/HeroGacha/work/motion/sim-bodies`, copied to `Logs/film`. It wants whole paths to them.
- Judge at the size of a fight; large close-ups misled twice. `draw ... aside=-3.4 see=leftmost` shows the edge of the screen.
- `Tools/motion`: `moves.sh`, `wolf.sh`, `skirts.sh`, `lining.py`, `ghost.py`, `union.py` (conflict in `sim.csproj`: keeps both sides), `unity.sh` (the old windowed turn; turns now run without a window, `Tools/turn.sh`).
- `measure.sh` leaves the game playing: `Tools/live.sh stop` before a refresh.
- After a Unity turn keep only what the owner needs to see; copy no test output to the Drive.
