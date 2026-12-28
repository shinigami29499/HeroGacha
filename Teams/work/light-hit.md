# A light melee hit holds the feet

- **Task:** the owner, 28 December 2026: "Fix issue where a model start walking when being hit by mele. Mele Hit that not ministun will not interrupt nor mini stun but should lock target movment for a brief moment to look more realisstic that they being hit". Brief `D:/AnimeArt/HeroGacha/work/briefs/fight-light-hit.md`
- **Held by:** worker "light hit" of the Fight team, branch `claude/light-hit` (from `claude/fight-lead`), since 28 December 2026
- **Status:** hold built; checks next
- **Plan:**
  1. [x] Balance before; find the cause: count steps that begin within 0.3 s after a light hit, by cause
  2. [x] Mend the cause and hold the feet
  3. [ ] Checks in the simulator and `ReactCheck.cs`, scene "Light hit" in `FilmCheck.cs`
  4. [ ] Balance after, other checks, paragraph in `Design/REACTIONS.md`, READY
- **Next step:** step 3

## Log
- 28 December: task taken over.
- 28 December: cause found (`Tools/sim`, mode `held <fights> <seconds> <lin|mixed>`, `Held.cs`). Not the neighbour's push: it is the body's own way round the opponent (`Circle`, `Around`) that just goes on. Light blows by hand on somebody free to walk, 8 fights of 200 s, before: mixed 425 blows, 98.1 % go more than 2 cm in 0.2 s (mean 28.5 cm), a step begins within 0.3 s in 71.1 %; lin 578, 99.1 % (29.5 cm), 72.3 %. Of those steps about 95 % own walk or run, about 3 % a neighbour's push.
- 28 December: hold built (`Fighter.Plant`, `Stays` .2 s, `Between` .3 s; blows that come out of `Land` carry `Strike.hand`). After, held blows: mixed 338, 0.3 % go more than 2 cm (a blocked blow's shove), no step begins in 0.2 s; lin 419, 1.2 %, none. Held are 3 of 4 light blows, the others fall into the 0.3 s after a hold. Another body nearer than 36 cm: 1.2 % of the held pictures (before 0.1), lin 1.0 % (0.5); nearer than 20 cm 0.0 and 0.1 %.
