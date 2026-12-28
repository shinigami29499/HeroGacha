# Motion team

Written by the Motion lead only (rules: "Teams" and "Write it down as you go" in WORKING.md).

- **Task:** how every body in the fight moves. Owner, 29 December 2026: "should fight lead handle both motion and fight rule?", then "Yes, start one".
- **Held by:** Claude Code session "Motion lead", branch `claude/motion-lead-0f59e7`, since 29 December 2026, 02:05, from the fight lead (`claude/celestia-staff` `67df973d`, which held merges only).
- **Status:** working on job 1.
- **Running programs, workers:** none.
- **Next step:** see "Job 1", first open box.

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

### Steps

- [ ] Fingers closed round the shaft in code (table from the design lead's `D:/AnimeArt/HeroGacha/work/staff-grip/grip.py`), the shaft in the hollow of the hand
- [ ] Sleeves that hang, robe that stays calm in turns
- [ ] Check: fingers round the shaft, falls and lying included, height of the robe's hem
- [ ] Unity turn: film of walk, run, turn, stop, every spell, being hit, launched, falling; then design lead and coordinator

## Job 2: Lielle, for 1.26

Not begun. `Teams/confirmed/lielle.md` (coordinator's branch `claude/elastic-antonelli-8d5ed8`), rules on `claude/lielle`, model `Assets/Lielle` on the design lead's branch, slashes on `claude/vfx-slash`.

## Job 3: Evamor, for 1.27

Plan only, not begun. `Teams/confirmed/twins.md`, same branch.
