# A light melee hit holds the feet

- **Task:** the owner, 28 December 2026: "Fix issue where a model start walking when being hit by mele. Mele Hit that not ministun will not interrupt nor mini stun but should lock target movment for a brief moment to look more realisstic that they being hit". Brief `D:/AnimeArt/HeroGacha/work/briefs/fight-light-hit.md`
- **Held by:** worker "light hit" of the Fight team, branch `claude/light-hit` (from `claude/fight-lead`), since 28 December 2026
- **Status:** taken over
- **Plan:**
  1. [ ] Balance before; find the cause: count steps that begin within 0.3 s after a light hit, by cause
  2. [ ] Mend the cause and hold the feet
  3. [ ] Checks in the simulator and `ReactCheck.cs`, scene "Light hit" in `FilmCheck.cs`
  4. [ ] Balance after, other checks, paragraph in `Design/REACTIONS.md`, READY
- **Next step:** step 1

## Log
- 28 December: task taken over.
