# Lin's guard hands as a triangle, rounder chin on the combat face

- **Task:** design lead, 28 December 2026 (brief `D:/AnimeArt/HeroGacha/work/briefs/guard-chin.md`). Owner: A "Lin posture hand too close to body which hide it something and from thí angle look bad / Hand posture should form a triangle would be better"; B "Also fix common combat face model. Viewing shoul see more rounded chin (add more polygon for curveness?) and chin and mouth feature should not look too close".
- **Held by:** orca_session_id:122f68e6-25f9-42c7-8457-1fa4b6110ba8, design worker, branch `claude/guard-chin`, since 28 December 2026
- **Status:** working, since 28 December 2026 13:20
- **Plan:**
  1. [x] A: guard (`Poses.Boxer`, `Cover`/`CoverJolt` if needed): both hands clear of the body, triangle; sim checks; pictures; mail READY A.
  2. [ ] B: chin and mouth of the face of the body "Body"; rebuild `Assets/Design/Hero.fbx`; pictures and numbers; mail READY B.
- **Result:** A done: `Poses.Boxer`, `Cover`, `CoverJolt` hands forward, elbows apart (triangle). compile ok, comments silent, sim `linc 0 4 lin`, `play 0 4`, `react 0 4 lin`, `posture 0 3 lin` (with `GAIT=E:/Project/HeroGacha/Assets/Generated/Moves.asset`) 0 WRONG. Not seen in Unity. `Cover` is also the block of enemies and others (`Fighter.Shelter`). Pictures (stand-in body, before/after, both facings): `D:/AnimeArt/HeroGacha/work/lin-guard-chin/A-guard-stick-E.png`, `-W.png`, tool beside them.
- **Proposal to the fight lead** (`Fighter.cs`): `LinReel` lead P(.68,-.08,.08) leadElbow P(.10,-1,-.45) rear P(.60,-.22,.06) rearElbow P(.15,-1,.65); `LinFold` lead P(.80,-.06,.08) leadElbow P(.10,-1,-.45) rear P(.68,-.24,.06) rearElbow P(.15,-1,.65). Now their fists are only 3 to 18 cm ahead of the chin, so after a light hit the hands drop back to the body.
- **Next step:** B: the shape is `D:/AnimeArt/HeroGacha/work/lin-guard-chin/scripts/shape.py` (subdivide chin and jaw, chin down 6 mm, mouth up 3 mm at fight size). First try measured: mouth to chin 49.7 to 59.3 mm, rounder. Mend small dark marks at the mouth corner and cheek (`folds.py`), then put it into `hero_base.py`, call it from `make_red.py`, rebuild, keep the committed `picture*.png`.
- **Found:** face = object "Face", shared by both builds, shaped by `hero_base.py` `round_face()` and `chin_back()`. The committed `picture5.png` is exactly `paint_face.py` on `picture5.png` taken out of `hero.vrm` (0 pixels differ); a plain rebuild writes the unpainted one, so restore or repaint it.

## Steps
- 28 Dec 13:45: A done and checked (see Result), committed, READY A mailed. Next: B.
- 28 Dec 14:00: face pipeline read; face picture reproduced exactly; waiting for the heavy lock to build.
- 28 Dec 13:52: before renders and first try (`face/before`, `face/try1` in the work folder); lock with the release lead, fold check queued.
