# Base stats by class

- **Task:** the owner, 28 December 2026: the table in `Design/STATS.md` (main `16a6fb7`, word for word there). Main: judge it, build it, show the owner the table with what was changed; the three open questions of `STATS.md` stay easy to change
- **Held by:** background agent "class stats" of the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760), since 28 December 2026, branch `worktree-agent-a25488371a6e68a78` (from `claude/lin-dome` at `6867777`)
- **Status:** ready for the lead's review, 28 December 2026 (not compiled or played in Unity)
- **Answers of the owner:** in `Design/STATS.md`, word for word. Assassin stays as written; ranged classes have no dodge; defense is a number that becomes a share stopped and penetration cuts the number first; tough classes and enemies carry defense; a block stops the hit and plays an animation, looks and shields are decided per character with the owner; Healer and Supporter attack low, healing has its own number (medium)
- **Settled by the owner** (28 December, `Design/STATS.md`: "yes 5m and 8m, block takes no damage. lin add more on top"): med range 5 m, long range 8 m; a blocked hit does no damage; Lin's passive adds on top (dodge 10 + 30, block 10 + 5). No block look is built before the owner has chosen
- **Numbers:** health low 90, med 120, high 190. Damage stopped at defense very low 0 %, low 10 %, med 20 %, high 35 % (defense number n stops n / (n + 100)). Attack, damage a second of the plain attacks against Lin today: low 70 %, med 100 %, high 120 %, very high 145 %. Healing med: as much as today

| Class | Health | Defense | Attack | Special |
| --- | --- | --- | --- | --- |
| Warrior | med | high | med | dodge 10 % (+ her passive), block 10 % (+ her passive) |
| Knight | high | high | low | block 25 % |
| Assassin | med | med | high | dodge 25 %, long range targets first |
| Ranger | med | low | high | none |
| Supporter | med | low | low | none |
| Mage | low | very low | very high | 10 % penetration |
| Healer | low | very low | low | 10 % healing |

- **Plan:**
  1. [x] One table of numbers in the code that every class reads; nothing per hero.
  2. [x] Defense and penetration calculation; tough enemies carry defense.
  3. [x] Dodge and block as class specials; assassin targets long range first; healing its own number.
  4. [x] Stat checks of warrior, assassin and healer move to the new numbers; balance run; table to the owner.

## Steps done

- 28 December: branch merged with `claude/lin-dome` (`6867777`), log taken. Next: read code, point 1.
- 28 December: main merged (the three open points settled). Next: point 1 and 2 in code.
- 28 December: WIP points 1 to 3 in code: table `Stats` in `Kit.cs`, defense in `Fighter.Take`, knight block, assassin order, healing; checks moved. Compiles outside Unity, simulator builds. Next: simulator modes and balance.
- 28 December: points 1 to 3 checked: compile.sh ok, comments.py clean, simulator modes show no new WRONG, lin 12.13 -> 12.00, mixed 10.88 -> 10.75. Next: what each part does to the balance, then the report.
- 28 December: balance per part (final code minus one part, temporary patch, restored): mixed 8 400 = 10.75 full, 10.75 without ranges, health or defense, 10.50 without the class attack, 10.88 without the class dodge and block; lin 8 400 = 12.00 in every one. afar 8 120, healer to the nearest opponent: 5.8 m, 5.2 m with the old ranges (before all of it 4.9 m). Next: the lead reviews, checks in Unity (live parts ember, text, celeste, dodge, dome, lin, afar, teams, playground, status, watch) and shows the owner the table with the open questions.
