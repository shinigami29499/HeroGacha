# A light melee hit holds the feet

- **Task:** the owner, 28 December 2026: "Fix issue where a model start walking when being hit by mele. Mele Hit that not ministun will not interrupt nor mini stun but should lock target movment for a brief moment to look more realisstic that they being hit". Brief `D:/AnimeArt/HeroGacha/work/briefs/fight-light-hit.md`
- **Held by:** worker "light hit" of the Fight team, branch `claude/light-hit` (from `claude/fight-lead`), since 28 December 2026
- **Status:** READY; to be filmed in Unity by the lead
- **Plan:**
  1. [x] Balance before; find the cause: count steps that begin within 0.3 s after a light hit, by cause
  2. [x] Mend the cause and hold the feet
  3. [x] Checks in the simulator and `ReactCheck.cs`, scene "Light hit" in `FilmCheck.cs`
  4. [x] Balance after, other checks, paragraph in `Design/REACTIONS.md`, READY
- **Next step:** none here; the lead takes it over

## Log
- 28 December: task taken over.
- 28 December: cause found (`Tools/sim`, mode `held <fights> <seconds> <lin|mixed>`, `Held.cs`). Not the neighbour's push: it is the body's own way round the opponent (`Circle`, `Around`) that just goes on. Light blows by hand on somebody free to walk, 8 fights of 200 s, before: mixed 425 blows, 98.1 % go more than 2 cm in 0.2 s (mean 28.5 cm), a step begins within 0.3 s in 71.1 %; lin 578, 99.1 % (29.5 cm), 72.3 %. Of those steps about 95 % own walk or run, about 3 % a neighbour's push.
- 28 December: hold built (`Fighter.Plant`, `Stays` .2 s, `Between` .3 s; blows that come out of `Land` carry `Strike.hand`). After, held blows: mixed 338, 0.3 % go more than 2 cm (a blocked blow's shove), no step begins in 0.2 s; lin 419, 1.2 %, none. Held are 3 of 4 light blows, the others fall into the 0.3 s after a hold. Another body nearer than 36 cm: 1.2 % of the held pictures (before 0.1), lin 1.0 % (0.5); nearer than 20 cm 0.0 and 0.1 %.
- 28 December: checks built: `LightCheck.cs` (playground; autopilot part "light hit", simulator `light 0 8`), clean on 8 seeds. Hero and enemy, standing, walking, running: 0.0 cm and no step for 0.19 s, then on without a jump. Own blow of either side lands as soon as without the hit. Three attackers with a blow every 0.05 s: a running hero goes 46 % less far. A real blow by hand holds; a shot, a giant, immune to Move do not. Film scene "Light hit" (only by name).
- 28 December: balance after: `lin 8 400` 12.00 (before 12.00), `mixed 8 400` 10.88 (10.88). `react`, `linc`, `cyc`, `locks`, `play`, `light 0 8`: no WRONG. `crowd 4 200 lin`: one WRONG, a stance foot slides 20.1 cm at once (limit passed; before 9.4). Lin was not held in the second before it; over 16 fights the old build slides 38.8 cm at once and the new one 20.1, so it was there before and is left to the sliding task. Paragraph in `Design/REACTIONS.md`.
- 28 December, second round (`claude/light-hit-2`): `light` walking WRONG was the check: a walker round its opponent is now faster, now slower (`Circle`, up to the stride), locked all the time; the bound is the stride now. `locks` "without a target" was the game, and there before the hold (5e245fe: 1 in 16 fights): an assassin that comes in dashes at once (`Charge`) and nobody had set its target. `Charge` sets it now; 16 fights: 0.
