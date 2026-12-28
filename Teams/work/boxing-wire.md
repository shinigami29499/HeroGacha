# Wire Lin's boxing poses, then the block stance

- **Task:** "Lin posture in some move is bad. Plz go study some boxing motion then apply" (owner, 28 December 2026); brief `D:/AnimeArt/HeroGacha/work/briefs/fight-boxing-wire.md`.
- **Held by:** worker of the Fight team, orca session bf7d8e45, since 28 December 2026.
- **Status:** working.
- **Plan:**
  1. [x] The six blows, `Reach`, `Hits`/`Swing`/`Wind` names, cuts out of `Setup.cs`.
  2. [ ] Guard hands: `HeroDodge`, `HeroRush`, `Ranked` (`Low_` of Lin's own), `Daze`.
  3. [ ] "side" word in `FilmCheck.cs`.
  4. [ ] Last, after the light hit is joined: `LinReel`, `LinFold`, chin, order of the feet.
  5. [ ] Checks, READY. Then the block stance on `claude/block-stance`.
- **Next step:** 2.

## Steps

- Merged `claude/boxing-study` (56835fa) into the branch; log made.
- Six blows wired (`linhook`, `backhook`, `linkick`, `leadjab`, `linround`, `linknee`); cuts `jab` and `roundhouse` out of `Setup.cs` and the simulator: one build in Unity is needed. `Reach` asks pose, then name. All basic blows carry `far = .64`, so their step does not change; the only step that changes is the counter after an evade (`evadeblow`): 10.2 cm closer. Knight and assassin chains unchanged (they carry `far` too). Names: `Hits.Shape` takes `backhook` as swung; `Swing` and `Wind` need no new name (the blows are basic); `coverfist` and `evadeblow` stay for the counters. Arcs: same swing and side as before, `linround` mirrored because it is the front leg now.
