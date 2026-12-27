- **Task:** "fix lin running motion. head tit down a bit like a boxing master. need to kee head down" (owner, 27 December 2026)
- **Status:** waiting for the design lead: which files may be edited, since 27 December 2026
- **Plan:**
  1. [x] Read rules and run code
  2. [ ] Lead says which files (Fight team owns them)
  3. [ ] Chin tucked while Lin runs, no bobbing; run check for Lin
  4. [ ] Compile outside Unity, before/after picture (Blender only when the test lead says Unity is free)
  5. [ ] READY to the lead
- **Result:** nothing changed in game files yet. Found: the head is aimed in `Fighter.Present` (run nod `(0,20,0)`, about 1 degree down, plus a step dip of up to +-4 degrees from `Nod`); limits in `Assets/Game/RunCheck.cs` `Tell`: neck -8..10, head -7..9 degrees.
- **Next step:** after the answer, make the change: `Fighter.cs` small hook, `RunCheck.cs` limits for Lin. `claude/rules-30db51` has uncommitted edits in `Fighter.cs`.

Owner's reference photo (never into Git): `D:\AnimeArt\HeroGacha\work\lin-run\owner-head-down-2026-12-27.png`.
