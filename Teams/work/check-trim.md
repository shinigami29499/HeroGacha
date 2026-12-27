# Checks: only warrior, assassin and healer for movement and stats

- **Task:** the owner, 28 December 2026, words unchanged: "remove all current check defined movement, stat stuff for all sub class , only keep ass , warrior, healer or their class I will defined as we go . so touch does not test work that will be reworked"
- **Held by:** background agent "rules and movement" of the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760), since 28 December 2026
- **Status:** working, since 28 December 2026
- **Plan:**
  1. [ ] List every check in `touch` and `Tools/sim` that judges movement or a stat (run, posture, locks, afar, ranged distances, dashes, columns, health, attack rates and the like) and whom it judges.
  2. [ ] Remove the movement and stat judgements of all other classes and sub classes (knight, mage, ranger and their draft heroes and enemies). Keep them for warrior, assassin and healer. The game itself does not change.
  3. [ ] Keep: crashes and exceptions, skills, menus, effects, marks, of every class.
  4. [ ] List what was removed here, so that it can be brought back (file, check, one line each).
- **Result:** nothing yet
- **Next step:** point 1
