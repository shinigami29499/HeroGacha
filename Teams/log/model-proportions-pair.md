# Proportion rebuild: Lin and Reinhart proof pair

- **Task:** Rebuild Lin and Reinhart to the body proportion standard, then check the pair in the game.
- **Held by:** Copilot Model lead, Orca session dabe0fb6-d1cd-4b36-b343-c63325a7e051, since 2 January 2027; taking over after the proof worker failed.
- **Status:** Stopped after two face-comparison failures. The prototypes are not READY and are not installed.
- **Plan:** [x] Read the standard and base handoff. [x] Build both proof models without installing them. [ ] Fix and check the shared face. [ ] Check appearance, weapons and motion. [ ] Add the game-side build support before any Unity test, then report the evidence and gaps.
- **Result:** The starting branch was `claude/proportions-pair` at `8e97a966`. Lin and Reinhart were built as review-only prototypes with `STANDARD` set to `female` and `male` respectively, without changing either builder. Both pass the body measurements, but neither passes the face comparison.
- **Next step:** A fresh worker should reconcile both hero builders' face-shaping and mesh cuts with the shared-face rule, then repeat both comparisons. Preserve the characters' individual eyes, brows, hair and paint. Do not retry the same failing check without a change.

The standard applies to body features, not collision or camera settings. The owner asks for one quick face look and an acceptable result until the Blender rules are set next week; the coordinator confirmed the old 90% gate is lifted.

`Tools/hero_base.py` writes `build 3` for standard models. `Assets/Game/Builds.cs` has only two builds, so do not install a standard model into the game until build 3 is supported. Weapon sizes must still match the sheet after the body transformation. The supplied sheets are `D:/AnimeArt/HeroGacha/work/lin-owner-2027-01-01/sheet.webp` and `D:/AnimeArt/HeroGacha/work/reinhart-owner-2027-01-01/sheet.webp`. Existing base measurements and other risks are in `Teams/log/model-proportions.md`.

## Prototype results, 2 January 2027

- Files and full logs: `D:/AnimeArt/HeroGacha/work/proportions-pair-copilot/`. Neither prototype was copied into `Assets/`.
- Lin: height 168 cm, head 30 cm, torso 49 cm, neck 8 cm, legs 81 cm, floor 0 cm; 438 bones. `--face` against the female plain base failed: `faces 5177 corners against 5102: not the same face FAIL`.
- Reinhart: height 174 cm, head 30 cm, torso 52 cm, neck 8 cm, legs 84 cm, floor 0 cm; 407 bones. `--face` against Lin failed: `faces 5230 corners against 5177: not the same face FAIL`.
- The measured face widths at eye level were 25.93 cm for Lin and 23.74 cm for Reinhart; the eye spacing was 12.84 cm and 9.05 cm. Different topology means the point-by-point check also cannot determine whether other points match.
- Build method: execute `Tools/make_red.py` or `Tools/make_reinhart.py` in a Python namespace containing `STANDARD` set to the appropriate sex and `__file__` set to that builder's full path. The other Blender arguments are the existing `hero.vrm` and a separate output folder. Use `Tools/proportions.py -- <folder> <sex> --face <comparison folder>` through the heavy-job guard.
- Not checked: reference-matched pictures, appearance in Unity, sword or shield dimensions after transformation, grips, clothing motion, poses, device performance and the comparison of individual facial points. The existing builders alter the skull and face separately before `to_standard()`, and weapon bones inherit their parents' size. The result cannot be assumed compliant merely because the body measurements pass.
