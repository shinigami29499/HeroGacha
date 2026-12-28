# Lin's boxing posture and shoulders

- **Task:** design lead, 28 December 2026; the owner: "lin model fix. this is more like good posture for boxing / also apply to her running motion as well . also I want current detoild of her model to be slightlt smaller and have more curveness". Picture: `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-guard-2026-12-28.webp`
- **Held by:** local_d1e4cdf2-2159-413e-82bd-9a0b2da09115, since 28 December 2026
- **Status:** applied for the fight lead to join, 28 December 2026, before the 6:00 stop. Not seen in Unity, model not exported. The owner has not seen it.
- **Branch:** `claude/lin-posture-fight`, on `claude/class-stats` `3617c7c`. `Fighter.cs` changed here (fight lead agreed); no patch any more. `claude/lin-posture` is the earlier patch form, not to be joined.
- **Sim `posture 0 3 lin` with the change:** her run now reads WRONG (chest 29 degrees ahead, was 7; head 18 to 20, was 11 to 12). That is the hunch the owner asks for against limits written for an upright run: `RunCheck.cs` needs new limits for Lin (not changed here). Healer and enemies unchanged.
- **Next step:** fight lead joins it, sets the run limits, looks in Unity. Model rebuild with `Tools/make_red.py` when Blender is free.

## What changed

- `Poses.Boxer` (guard) and `Poses.Boxed` (run upper body) in `PosesSkills.cs`; `Fighter.cs` uses them for Lin only (stance, idle, start and end of a blow, run) and tucks her chin to at least 20 degrees. `Keys` not touched.
- `Tools/red_parts.py`: shoulder muscle smaller and rounder, script only.
- Stick figures: `D:\AnimeArt\HeroGacha\work\lin-posture\stick-posture.png`.
