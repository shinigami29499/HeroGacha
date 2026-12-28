# Lin's shoulders (deltoid) on the model

- **Task:** the owner: "lin model fix. this is more like good posture for boxing / also apply to her running motion as well . also I want current detoild of her model to be slightlt smaller and have more curveness". Here only the model: shoulder muscle slightly smaller, more curved outline (posture is another worker's).
- **Held by:** background worker `lin-shoulders` of the main session, since 28 December 2026
- **Status:** ready, 28 December 2026 (not seen in Unity, the owner has not seen it)
- **Plan:**
  1. [x] Take over the shoulder change of `claude/lin-posture` (`Tools/red_parts.py`), build before and after in Blender, compare.
  2. [x] Tune the outline, commit the rebuilt model.
  3. [x] Before/after pictures in `D:\AnimeArt\HeroGacha\work\lin-shoulders\` (`Full-*.png`, `Body-*.png`).
- **Result:** rounder, slightly smaller shoulder cap with a tuck above the arm band, both bodies. Take into the game: `Assets/Design/Hero.fbx` and `Tools/red_parts.py`, nothing else. `picture5.png` (face) of a plain rebuild differs from the committed one without this change too (painted afterwards by `Tools/paint_face.py`), so it was not copied.
- **Next step:** join, look in Unity, show the owner before and after.

## Steps

- 28 Dec: shoulder change of `be390cd` (`claude/lin-posture`) taken into `Tools/red_parts.py` (WIP, not built); review script `D:\AnimeArt\HeroGacha\work\lin-shoulders\scripts\review.py`, old scripts beside it in `scripts\before`. Next: wait for the lock, build.
- 28 Dec 08:16: built `be390cd`'s change: faces, bones.txt fine, but barely visible (about 4 mm, no more curve). Outline retuned (round cap, tuck above the arm band, arm-hole trim 4 mm closer), checked only by `scripts\outline.py`, not built.
- 28 Dec 10:46: rebuilt after the 1.7 turn; 0 open edges, `JOINTS` and `SMALL` lines and `bones.txt` equal to before; pictures looked at; model committed.
