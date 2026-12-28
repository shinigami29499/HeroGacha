# Motion team

Written by the Motion lead only (rules: "Teams" and "Write it down as you go" in WORKING.md).

- **Task:** how every body in the fight moves. Owner, 29 December 2026: "should fight lead handle both motion and fight rule?", then "Yes, start one".
- **Held by:** Claude Code session "Motion lead", branch `claude/motion-lead-0f59e7`, since 29 December 2026, 02:05, from the fight lead (`claude/celestia-staff` `67df973d`, which held merges only).
- **Status:** job 1 is built and checked in the simulator; waiting for the Unity window (queue of the release lead, after the VFX lead's turn for 1.25).
- **Running programs, workers:** none.
- **Next step:** the Unity turn of job 1 (below). Until then job 2.

## Who owns what

- **Mine:** `Poses.cs` (with `Poser`), `PosesSkills.cs`, `Gait.cs`, `Footwork.cs`, `Runner.cs`, `Sway.cs`, `Cloth.cs`, `HealerBody.cs`, `HealerCloth.cs`, `HealerMoves.cs`, `HealerFighter.cs`, `HolyDress.cs`, `Tools/play_moves.py`, and in `Tools/sim` the files `Staff.cs`, `Cape.cs`, `Chin.cs`, `Guard.cs`.
- **Shared, ask the fight lead first:** `Fighter.cs`, `Hero.cs`, `HeroDodge.cs`. When a blow counts, reach and numbers are the fight lead's.
- **Design lead's:** `Assets/Celeste/*`, `Tools/make_celeste.py`, `Tools/celeste_parts.py`, `Assets/Lielle/*`, and the verdict on looks. Asked for (29 December, 02:05): bone names, rest pose and the origin of the bone `Staff` stay the same.

## Job 1: Celestia's own body, for 1.25

Owner: "hand should be close like grabing the staff"; "why is celes model still haven t go in yet?"; "The physic on her sleeve and staf still bad". Off behind `Celeste.OwnBody`. The switch goes on only after the film is good.

### What is wrong (from the films of 28 December, `D:/AnimeArt/HeroGacha/work/owner-fixes-2026-12-28`)

1. **The staff is not in her fist.** Her fingers come from Lin's boxing recording, a tight fist with no room for a shaft. The staff stands in front of the knuckles; only the fingertips touch it.
2. **The check could not see that.** `Grasp` measures from a calculated point of the palm, not from the fingers. `Gap` is 0 whenever the second hand is not on the staff. The simulator's `staff` leaves out every picture in which she lies: "Defeated" counted 0 pictures.
3. **The robe swings up to her hips** when she turns round quickly (`third light, right, from the side`, pictures 38, 45, 73).
4. **The sleeves stand up like cups** on a raised arm: their rest shape turns with the forearm. Plan of the design lead: `Design/celeste/PHYSICS.md` on `claude/design-lead-3-396d51`, changes 1 to 3.

### What was done (29 December 2026)

- **Fingers** (`HealerBody.Close`): four fingers and the thumb close round the shaft, 150 degrees round it. The numbers were worked out on the corners of her hand; tool and picture: `D:/AnimeArt/HeroGacha/work/motion/grip` (`grip2.py`, `hand3.png`).
- **Turning round** (`Pass`): the old hand brings the staff to the middle, both hold it, the new hand takes it. It leapt to the other hand in one picture before.
- **Falls** (`Floor`): she lies with the staff in her hand, along her body. It does not leap when she rolls over and no end goes into the floor.
- **Weight** (`Weigh`): a staff that is only carried stays behind when she sets off and rocks 2 degrees with her steps. Off in blows, spells and falls: no hit comes later.
- **Robe** (`HealerCloth.Drape`): it goes round with her hips, no longer with her as a whole, and is left behind by 1.1 m/s at most. The hem flew up 43 to 55 cm in turns, now 5 cm; 27 cm at most when she is thrown.
- **Sleeves** (`Hang`): the heavy side slips under the arm; the steeper the arm, the closer the wide end. The rows of the plan in `PHYSICS.md` do not exist: a sleeve has three strips with one joint each. If it still reads as a cup in the game, the model needs a second joint in the sleeve (design lead).

### Checks (all on the commit of this note)

`staff`: 44 runs ok. `robe` (new): 44 runs ok, the old cloth fails in 16. `cape`, `chin`, `guard`, `vow`, `holy`, `linc ... mixed`, the last two also with `OWN=1`: ok. `play`: no fault. Game and editor code compile, `comments.py` ok. `daze` says WRONG for bodies thrown away: they lie 6 to 8 cm above the floor. The code from before this work (`67df973d`) says exactly the same, so it is an old fault: open, see "Open".

Not checked: anything in Unity. The simulator cannot play recordings, so stances from recordings (Idle and Victory when no enemy is left, common falls) are not judged; hair stands still in its pictures.

### Films without Unity

`draw` in `Tools/sim` puts her real model on the real game code in seconds, no Blender, no lock. How: `Tools/sim/README.md`. The films of this state, from the game camera and from the side: `D:/AnimeArt/HeroGacha/work/motion/celestia-2026-12-29`.

### Steps

- [x] Fingers, staff from hand to hand, falls, weight
- [x] Sleeves that hang, robe that stays calm in turns
- [x] Checks `staff` and `robe`
- [ ] Unity turn: `live.sh healer`, `celeste` check, films of walk, run, turn, stop, every spell, being hit, launched, falling; `live.sh dress`; frame time with the new cloth on the phone build
- [ ] Films to the design lead (looks) and the coordinator; then `Celeste.OwnBody` on, or 1.26

### Open

- `Tools/play_moves.py` (films in Blender) still has the old hand, staff and cloth. Do not judge by its films; use `draw`.
- Bodies thrown away lie 6 to 8 cm above the floor (`daze`), every hero.
- Getting up she carries the staff level beside her; planting it and pulling herself up on it would look better.

## Job 2: Lielle, for 1.26

Not begun. `Teams/confirmed/lielle.md` (coordinator's branch `claude/elastic-antonelli-8d5ed8`), rules on `claude/lielle`, model `Assets/Lielle` on the design lead's branch, slashes on `claude/vfx-slash`.

## Job 3: Evamor, for 1.27

Plan only, not begun. `Teams/confirmed/twins.md`, same branch.
