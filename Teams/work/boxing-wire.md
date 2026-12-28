# Wire Lin's boxing poses, then the block stance

- **Task:** "Lin posture in some move is bad. Plz go study some boxing motion then apply" (owner, 28 December 2026); brief `D:/AnimeArt/HeroGacha/work/briefs/fight-boxing-wire.md`.
- **Held by:** worker of the Fight team, orca session bf7d8e45, since 28 December 2026.
- **Status:** READY.
- **Plan:**
  1. [x] The six blows, `Reach`, `Hits`/`Swing`/`Wind` names, cuts out of `Setup.cs`.
  2. [x] Guard hands: `HeroDodge`, `HeroRush`, `Ranked` (`Low_` of Lin's own), `Daze`.
  3. [x] "side" word in `FilmCheck.cs`.
  4. [x] Last, after the light hit is joined: `LinReel`, `LinFold`, chin, order of the feet.
  5. [x] Checks, READY. Then the block stance on `claude/block-stance`.
- **Next step:** READY sent; block stance on `claude/block-stance`.

## Steps

- Merged `claude/boxing-study` (56835fa) into the branch; log made.
- Six blows wired (`linhook`, `backhook`, `linkick`, `leadjab`, `linround`, `linknee`); cuts `jab` and `roundhouse` out of `Setup.cs` and the simulator: one build in Unity is needed. `Reach` asks pose, then name. All basic blows carry `far = .64`, so their step does not change; the only step that changes is the counter after an evade (`evadeblow`): 10.2 cm closer. Knight and assassin chains unchanged (they carry `far` too). Names: `Hits.Shape` takes `backhook` as swung; `Swing` and `Wind` need no new name (the blows are basic); `coverfist` and `evadeblow` stay for the counters. Arcs: same swing and side as before, `linround` mirrored because it is the front leg now.
- Guard hands set as the table says in `HeroDodge`, `HeroRush`, `Daze`; `LinLow_` (her own low run) in `HeroRush`, used by her dash and her way to a blow (`Running`); knight and assassin keep the common one.
- `film side`: `FollowCam.Level` puts the camera level with her hips straight from the side (4.4 m high picture, foreground cut away), folders "..., from the side"; set back at the end. Not seen in Unity.
- Checks after 1 to 3: compile, comments.py, linc, play, dome, react, punch, crowd, chk, moves, dodge, aims check, posture: no WRONG; daze the known 16 lines. `mixed 8 400` 10.63. `lin 8 400` 11.88 (one fight of eight ends a round earlier); `lin 24 400` 11.96 against 12.00 on claude/fight-lead. The only change of a rule is the step of the counter after an evade.
- Light hit joined (claude/fight-lead merged; FilmCheck conflict: both kept). `LinReel`/`LinFold` in `Fighter.cs` for Lin after a mini stun from a blow that is not heavy (a flinch changes no pose); they stay to its end, no `Totter`. Chin also in `coverfist` and `evadeblow`. `Footwork.cs`: of two feet that are due the one on the side of travel steps first; `Held` kept.
- Checks: compile, comments.py, lin 12.00, mixed 10.88, play, dome, react, punch, crowd, chk, moves, dodge, aims check, posture, locks ok; daze the known 16 lines. `linc 0 256 lin`: the counter after an evade does not hit its enemy in 2 of 256 runs (0 on claude/fight-lead), from the 10 cm shorter step; with `far = .732f` on `Point` it is 0. Block counter 3 and its rest 1 of 256 fail there too. `light 0 4`: "enemy, walking" WRONG in one seed, on claude/fight-lead too.
