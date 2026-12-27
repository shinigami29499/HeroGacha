# Lin's boxing posture and shoulders

- **Task:** design lead, 28 December 2026; the owner: "lin model fix. this is more like good posture for boxing / also apply to her running motion as well . also I want current detoild of her model to be slightlt smaller and have more curveness". Picture: `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-guard-2026-12-28.webp`
- **Held by:** local_d1e4cdf2-2159-413e-82bd-9a0b2da09115, since 28 December 2026
- **Status:** prepared, stopped by the owner's 6:00 stop. Not seen in Unity, model not exported. The owner has not seen it.
- **Branch:** `claude/lin-posture`, on `claude/lin-dome` `a34d0ef`.

## Done

- `Assets/Game/PosesSkills.cs`: `Poses.Boxer` (guard: knees bent, back rounded, both fists before the face) and `Poses.Boxed(run)` (run: legs as they are, upper body in the guard, fists swing a little). Nothing calls them without the patch.
- `Teams/work/lin-posture.patch`, for `Assets/Game/Fighter.cs` (fight team's file, not edited): Lin only takes `Boxer` as stance, idle and where a blow starts and ends; her run goes through `Boxed`; chin at least 20 degrees down outside blows and stuns. Enemies and Celestia unchanged. `Runner.cs` and `Poses.cs` need nothing.
- `Tools/red_parts.py`, arms: shoulder muscle smaller (bump .0165 to .0125, radius .049 to .046) and rounder (wider hill, more round to the sides). Only the script; the model is not rebuilt.
- Checked: compiles with and without the patch, `Tools/comments.py` silent, stick figures `D:\AnimeArt\HeroGacha\work\lin-posture\stick-posture.png` (today above, boxing below). The head's tilt does not show in them.

## Next step

1. Design lead and owner judge the stick figures.
2. Fight team applies the patch (`git apply Teams/work/lin-posture.patch`), runs `posture` and `linc` in `Tools/sim` (not run here; a run check that wants her upright may complain), looks in Unity.
3. When Blender is free: rebuild the model with `Tools/make_red.py`, show the owner the shoulder before and after.
