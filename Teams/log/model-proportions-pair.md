# Proportion rebuild: Lin and Reinhart proof pair

- **Task:** Rebuild Lin and Reinhart to the body proportion standard, then check the pair in the game.
- **Held by:** Copilot Model lead, Orca session dabe0fb6-d1cd-4b36-b343-c63325a7e051, since 2 January 2027; taking over after the proof worker failed.
- **Status:** Working. The prior worker made no changes on this branch.
- **Plan:** [x] Read the standard and base handoff. [ ] Build both proof models without installing them. [ ] Check their proportions, appearance, weapons and motion. [ ] Add the game-side build support before any Unity test, then report the evidence and gaps.
- **Result:** The starting branch is `claude/proportions-pair` at `8e97a966`. No proof model has been built or checked in this session.
- **Next step:** Check how the existing builders interact with the new standard, especially their face changes and Reinhart's hand-parented weapons. Build only into a separate review folder.

The standard applies to body features, not collision or camera settings. The owner asks for one quick face look and an acceptable result until the Blender rules are set next week; the coordinator confirmed the old 90% gate is lifted.

`Tools/hero_base.py` writes `build 3` for standard models. `Assets/Game/Builds.cs` has only two builds, so do not install a standard model into the game until build 3 is supported. Weapon sizes must still match the sheet after the body transformation. The supplied sheets are `D:/AnimeArt/HeroGacha/work/lin-owner-2027-01-01/sheet.webp` and `D:/AnimeArt/HeroGacha/work/reinhart-owner-2027-01-01/sheet.webp`. Existing base measurements and other risks are in `Teams/log/model-proportions.md`.
