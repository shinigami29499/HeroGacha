# Threat, search range, one place that chooses targets

- **Task:** "Introduce search range ... add threat system. Higher threat = more likely to being targeted" (owner, 28 December 2026; full words in `D:/AnimeArt/HeroGacha/work/briefs/threat-and-targets.md`).
- **Held by:** worker of the Fight team, orca session bf7d8e45, since 28 December 2026.
- **Status:** working.
- **Plan:**
  1. [x] Baseline in the simulator.
  2. [x] `Assets/Game/Targets.cs`: the whole choice; threat and search range in `Stats`.
  3. [x] Checks (`aims`, and in `touch`).
  4. [x] `Threaten` in `PlayMoves.cs`, `Design/TARGETS.md`, `Design/MOVEMENT.md`.
  5. [ ] Report; hand over to the interface lead.
- **Result:** none yet.
- **Next step:** report.

## Steps

- Read brief, order, worker rules and the choosing code; made this log.
- Baseline: `lin 8 400` 12.00, `mixed 8 400` 10.88, locks/linc/cyc/react/play/afar/crowd without WRONG. New mode `aims` (Tools/sim/Aims.cs), 8 fights of 300 s: changes of a living target a minute, mixed heroes 10.81 (2.00 back within 2 s), foes 6.77 (0.98); lin heroes 7.05 (0.93), foes 6.04 (0.44). Ranged hand to hand 9.6 % of the time (mixed) / 10.1 % (lin), a warrior of their own after the attacker 27 % / 14 % of that time.
- Second and third part of the rules read (threat-and-targets-2.md wins). Dash baseline with the old rules (aims 8 300), dashes a minute of life: mixed warrior 3.17, assassin 7.07, 47 % of the assassins stopped, 2.01 critical first hits a minute of an assassin; lin (only enemies dash as assassins) warrior 4.58, assassin 12.41, 82 % stopped, 1.05 critical.
- Targets.cs and the rules of all three parts (knight 8000, search only out of combat, a dash on each way into the lock, warrior leaves his lock for a dash, knight first for a free warrior). Stats columns threat and search. `lin 8 400` 12.00, `mixed 8 400` 10.75. Check `Fits` rewritten: it held "long range first" without room and knight rule; now: longest range, then weakest, among those with a place, a knight only when nobody else is there.
- Checks: AimCheck.cs (74 set scenes; 22 of them turn WRONG when the knight line and the threat order are broken on purpose) and watching lines in LockCheck ("aims:"), so `touch` has them. Fixed on the way: the long dash of a hero warrior made her unhittable and cut the ordered dash of the playground at 3 m. All modes without new WRONG (daze 16 lines over eight seeds and holy "own colours" are known). `lin 8 400` 12.00, `mixed 8 400` 10.63.
- Balance split. Part one and the search rules with the old dashes: lin 12.00, mixed 11.00; dashes a minute mixed warrior 3.46, assassin 7.74, critical 2.80. With the new dashes: lin 12.00, mixed 10.63; warrior 4.08, assassin 8.66, critical 3.39, assassins stopped 37 %. Ranged hand to hand, share of that time with a warrior of their own after the attacker: 27 % before, 15 % now (mixed), 14 % to 4 % (lin).
- Playground move `Threaten` (PlayMoves.cs; dummies keep raised threat, their waiting state cleared it). Design/TARGETS.md; MOVEMENT.md points there.
