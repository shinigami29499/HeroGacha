# Lin's shoulders (deltoid) on the model

- **Task:** the owner: "lin model fix. this is more like good posture for boxing / also apply to her running motion as well . also I want current detoild of her model to be slightlt smaller and have more curveness". Here only the model: shoulder muscle slightly smaller, more curved outline (posture is another worker's).
- **Held by:** background worker `lin-shoulders` of the main session, since 28 December 2026
- **Status:** waiting for the release lead's 1.4 build to give back the heavy lock (order of the main session)
- **Plan:**
  1. [ ] Take over the shoulder change of `claude/lin-posture` (`Tools/red_parts.py`), build before and after in Blender, compare.
  2. [ ] Tune the outline, commit the rebuilt model (`Assets/Design`).
  3. [ ] Before/after pictures (front, side, back, three-quarter; relaxed and guard) in `D:\AnimeArt\HeroGacha\work\lin-shoulders\`.
- **Result:** nothing yet
- **Next step:** only after 1.4 is built and the lock is free: `bash D:/AnimeArt/HeroGacha/work/lin-shoulders/scripts/run.sh after`, then `scripts/sheet.py before after`, look at the pictures.

## Steps

- 28 Dec: shoulder change of `be390cd` (`claude/lin-posture`) taken into `Tools/red_parts.py` (WIP, not built); review script `D:\AnimeArt\HeroGacha\work\lin-shoulders\scripts\review.py`, old scripts beside it in `scripts\before`. Next: wait for the lock, build.
- 28 Dec 08:16: built `be390cd`'s change: faces, bones.txt fine, but barely visible (about 4 mm, no more curve). Outline retuned (round cap, tuck above the arm band, arm-hole trim 4 mm closer), checked only by `scripts\outline.py`, not built.
