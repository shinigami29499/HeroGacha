# Fight lead log, branch claude/fight-154-6d73d8

- **Task:** `Teams/confirmed/team-and-monsters.md`, "Positions and the sisters": no bonus from a position, heroes place themselves, the sisters take two places with their own health and stronger stats.
- **Held by:** Claude Fight lead 154, since 1 January 2027; coordinator `local_6e43f630-bc7d-41a1-acfa-fea484de1c7a`; the team screen is Interface lead 153's (`local_8abd058b-4588-464a-b4b5-3441568da8b8`).
- **Base:** `origin/main` with `claude/release-151-9788ce` (it holds `claude/fight-153-2fa4dd`).
- **Plan:** [x] bonuses and choosing by hand gone, new calls  [x] the sisters' stats  [x] their two blocks in the fight  [x] the sisters change weapons after the new art (the coordinator's decision)  [x] win rates before and after  [x] notes, drafts  [ ] Unity after 1.51 is out  [ ] READY
- **Calls for the screen:** `Progress.Join`, `Leave`, `Fits`, `Taken`, `Amounts.Places`, `Formation.Stand`. `FormationOld.cs` is only a stand-in for the old `HudTeam.cs`; the Interface lead deletes it.
- **Measuring:** `D:/AnimeArt/HeroGacha/work/fight-154/` (`before.csv`, `places.csv`, jobs beside them). The old code for it is a copy in the scratchpad, path in `old-path.txt`.
- **Found:** the simulator's `TEAM=` refused every team with fewer than seven heroes since teams hold seven; mended in `Crush.cs`. `stacks 4` has 6 WRONG lines in the old code too, not looked into.
- **Unity:** `D:/AnimeArt/HeroGacha/work/fight-154/part.sh <name> <parts>` through `heavy.py`, only after `Teams/release.md` on `main` says 1.51 is out.
- **Joined:** `claude/interface-153-9e662a` up to `3e5aae22` (shared scale, new team page).
- **Weapons:** `Hero.Cutter` and `Hero.Bows` say who fights by hand and who shoots; the first two skills went with the weapon, ultimates and true forms stayed. Checked in the simulator: `evamor 4 1 armed`, `yard 2`, `cues`, `places 6`, `night 4`, `progress`, `spirit` (4 lines WRONG for one picture of the stand-in blades, 2 of them already before).
- **After the swap** Eva fell first 28 times, Mor 37 times (`twins 24 240 100` and `200`), so 75 and 165 health stay.

Nashira (asked by the coordinator, found by Model lead 152): her night stars still weaken, the small packs of 1.51 only leave few enemies alive long enough. Checks mended, line in `Teams/bugs.md`. `stars` reads WRONG for "plain attack" on one seed of ten (8 stars fell where more than 8 are asked), on plain `main` too; not looked into.
