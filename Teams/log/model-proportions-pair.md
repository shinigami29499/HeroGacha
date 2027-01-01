# Proportion rebuild: Lin and Reinhart proof pair

- **Task:** Rebuild Lin and Reinhart to the body proportion standard, then check the pair in the game.
- **Held by:** Copilot coordinator, Orca session b86d1192-7577-4fd6-84d9-d7422caa7de6, since 2 January 2027, from Copilot Model lead dabe0fb6-d1cd-4b36-b343-c63325a7e051.
- **Status:** Working. The owner lifted the modeling gate and authorized installing missing tools; Blender MCP is not connected yet.
- **Plan:** [x] Read the standard and base handoff. [x] Build both proof models without installing them. [x] Record body and face comparison results. [ ] Find the causes and make both faces follow the shared-face rule. [ ] Rebuild and rerun both comparisons. [ ] Check appearance, weapons and motion. [ ] Add game-side build support before any Unity test, then report evidence and gaps.
- **Result:** The starting branch was `claude/proportions-pair` at `f3a41dec`. Lin and Reinhart meet body measurements but both face comparisons fail. The face widths and eye spacing differ; topology also differs. Blender 5.3.1 and MCP add-on 2.11 were verified connected on protocol 23; the GUI is now closed because the builders call `read_factory_settings()`. `.local/plan` reports 100, Team Premium; owner allows up to five leads and one worker per lead for this task.
- **Next step:** Render the current proof pair with `Tools/show_form.py` for face comparison, then reconcile the builders' face transforms. Preserve each character's eyes, brows, hair and paint. Do not retry the same failing check without a change.

The standard applies to body features, not collision or camera settings. The owner asks for one quick face look and an acceptable result until the Blender rules are set next week; the coordinator confirmed the old 90% gate is lifted.

`Tools/hero_base.py` writes `build 3` for standard models. `Assets/Game/Builds.cs` has only two builds, so do not install a standard model into the game until build 3 is supported. Weapon sizes must still match the sheet after the body transformation. The supplied sheets are `D:/AnimeArt/HeroGacha/work/lin-owner-2027-01-01/sheet.webp` and `D:/AnimeArt/HeroGacha/work/reinhart-owner-2027-01-01/sheet.webp`. Existing base measurements and other risks are in `Teams/log/model-proportions.md`.

## Prototype results, 2 January 2027

- Files and full logs: `D:/AnimeArt/HeroGacha/work/proportions-pair-copilot/`. Neither prototype was copied into `Assets/`.
- Lin: height 168 cm, head 30 cm, torso 49 cm, neck 8 cm, legs 81 cm, floor 0 cm; 438 bones. `--face` against the female plain base failed: `faces 5177 corners against 5102: not the same face FAIL`.
- Reinhart: height 174 cm, head 30 cm, torso 52 cm, neck 8 cm, legs 84 cm, floor 0 cm; 407 bones. `--face` against Lin failed: `faces 5230 corners against 5177: not the same face FAIL`.
- The measured face widths at eye level were 25.93 cm for Lin and 23.74 cm for Reinhart; the eye spacing was 12.84 cm and 9.05 cm. Different topology means the point-by-point check also cannot determine whether other points match.
- Build method: execute `Tools/make_red.py` or `Tools/make_reinhart.py` in a Python namespace containing `STANDARD` set to the appropriate sex and `__file__` set to that builder's full path. The other Blender arguments are the existing `hero.vrm` and a separate output folder. Use `Tools/proportions.py -- <folder> <sex> --face <comparison folder>` through the heavy-job guard.
- Not checked: reference-matched pictures, appearance in Unity, sword or shield dimensions after transformation, grips, clothing motion, poses, device performance and the comparison of individual facial points. The existing builders alter the skull and face separately before `to_standard()`, and weapon bones inherit their parents' size. The result cannot be assumed compliant merely because the body measurements pass.
- 2 January 2027: a Blender MCP status check failed because Blender is not connected at `localhost:9876`. The owner then lifted the gate and authorized installing required tools. No model files have been changed by the coordinator; only this takeover log was committed.
- 2 January 2027: Blender 5.3.1 and `blender_mcp.py` are present, but the add-on is disabled. Blender reports 10.7 GiB free memory; check heavy-job slots before opening the GUI.
- 2 January 2027: enabled the installed add-on and verified the MCP connection with Blender 5.3.1, add-on 2.11, protocol 23. No add-on update or model changes made yet.
- 2 January 2027: closed the Blender GUI launched for MCP setup (PID 40360) before headless builds; the heavy-job wrapper released its slot.
