# Lin's model after the owner's new sheet (worker of the Model lead, 1 January 2027)

Branch `claude/model-152-lin`. The sheet is `D:/AnimeArt/HeroGacha/work/lin-owner-2027-01-01/sheet.webp`. My pictures and small tools are in `D:/AnimeArt/HeroGacha/work/model-152-lin/`: `go.sh <name>` builds and draws a version, `zoom.py` puts sheet and model side by side in four parts, `sil.py` lays the outlines over each other and measures them row by row.

## State
- The builder (`Tools/make_red.py`, `Tools/red_parts.py`) is written anew after the sheet: top, collar, harness, corset, shorts, bare legs, boots, the red cloth in two pieces at each hip, ornaments, bracers, hair with bun, crown braids and long braid. The first three versions are `before`, `a`, `b` and `c`.
- Version `c`: 62,972 triangles in the fight body, 448 bones, no open edges. The outlines of sheet and model overlap by 82 to 86 of 100, with the grey guide lines of the sheet and the different height of the arms counted against it.
- Version `d` is in work: real braids of three winding strands instead of rows of leaves, slimmer boots, the cloth reaching further back, a free eye in the profile.
- `Assets/Game/Cloth.cs`: her cloth now has ten chains (five at each hip) and is open in front and behind. Three lines are changed for it: the test for `heavy`, the new field `split`, and the two loops that tie neighbours skip that gap.
- Measured on the old model for comparison (`coat-old.txt`, `braid-old.txt`): coat 2 WRONG, braid 2 WRONG.

## Next
1. Judge version `d`, mend, then copy the good build into `Assets/Design/`.
2. Run `coat`, `braid` and `draw` in the simulator, then the checks for the other heroes, `Tools/compile.sh` and `Tools/comments.py`.
3. Report to the Model lead, who does the Unity turn.
