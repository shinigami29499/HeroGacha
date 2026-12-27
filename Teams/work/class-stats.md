# Base stats by class

- **Task:** the owner, 28 December 2026: the table in `Design/STATS.md` (main `16a6fb7`, word for word there). Main: judge it, build it, show the owner the table with what was changed; the three open questions of `STATS.md` stay easy to change
- **Held by:** the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760), no member yet
- **Status:** waiting for the fix of the failed run and Lin's join to go to release, since 28 December 2026
- **Today in `Kit.cs`** (health, damage taken off, dodge): Warrior 130, 15 %, 40 % (block 15 %); Knight 210, 45 %, 8 %; Assassin 95, 0, 50 %; Mage 80, 0, 10 %; Ranger 85, 0, 22 %; Healer 90, 0, 0; Supporter 95, 0, 15 %. Enemies have no defense.
- **Proposed numbers** (not built, to be tuned with the simulator): health low 90, med 120, high 190. Defense, damage taken off: very low 0, low 10 %, med 20 %, high 35 %. Attack, damage a second of the plain attacks against Lin today: low 70 %, med 100 %, high 120 %, very high 145 %.

| Class | Health | Defense | Attack | Special |
| --- | --- | --- | --- | --- |
| Warrior | med | high | med | dodge 10 %, block 10 % |
| Knight | high | high | low | block 25 % |
| Assassin | med | **low** (owner: med) | **very high** (owner: high) | dodge 25 %, long range targets first |
| Ranger, Supporter | med | low | high | none |
| Mage, Healer | low | very low | very high | 10 % penetration, or 10 % healing |

- **Plan:**
  1. [ ] One table of numbers in `Kit.cs` that every class reads; nothing per hero.
  2. [ ] Dodge and block as class specials; knight blocks; assassin targets long range first.
  3. [ ] Penetration and healing specials, after the owner's answers.
  4. [ ] Stat checks of warrior, assassin and healer move to the new numbers; balance run; table to the owner.
