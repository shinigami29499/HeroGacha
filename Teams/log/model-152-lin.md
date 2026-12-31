# Lin's model after the owner's new sheet (worker of the Model lead, 1 January 2027)

Branch `claude/model-152-lin`. The sheet is `D:/AnimeArt/HeroGacha/work/lin-owner-2027-01-01/sheet.webp`. My pictures and small tools are in `D:/AnimeArt/HeroGacha/work/model-152-lin/`: `go.sh <name>` builds and draws a version, `zoom.py` puts sheet and model side by side in four parts, `sil.py` lays the outlines over each other and measures them row by row.

## State
- Version `i` is in `Assets/Design/`. The fight body has 63,080 triangles, the close body 100,776. There are 448 bones and no open edges.
- The builder (`Tools/make_red.py`, `Tools/red_parts.py`) is written anew after the sheet. `smaller_head()` in `Tools/hero_base.py` has one new optional value, `ahead`; without it nothing changes for the other heroes.
- `Assets/Game/Cloth.cs`: her red cloth is two pieces, one at each hip, on ten chains of nine pieces, open in front and behind. The new field `split` keeps the two pieces apart, and where her legs cross, the cloth leaves to the back. The coat check gives exactly the same lines as before for Nashira, Severine, Isveig and Lielle. Nothing in the game code changed between `h` and `i`.
- Pictures: `i.jpg` (sheet above, model below), `i-heads.jpg` (face), `i-head.jpg`, `i-trunk.jpg`, `i-legs.jpg`, `i-boots.jpg`, `i-sil.png` (outlines), and in `moves-i/` run and attack.

## What changed from h to i
- Eyes: a larger iris, a lower opening above all at the outer end, dark amber above and light gold below (`Tools/paint_eyes.py`, `picture3.png`).
- The white stripes on the hair were not only in our pictures. `Toon.shader` draws its band of light wherever the surface looks up at a certain slant (`_Shine`), and every rounded strand has such a place on both sides. The hair now carries its own normals: what is combed over the head takes the normals of the head, so one band runs across the fringe; bun, braids and nape stay out of the band and keep only their painted light (`hair_light()` in `make_red.py`, `one_light()` in `red_parts.py`). The game takes the normals from the FBX.
- The hair at the nape runs into the first strand of the braid without a step. The rear hem is one slant with its point at the inner back corner. Three smooth strands cover the roots of the fringe. The shorts have creases. The braid ends in curled strands.

## Checks
- `coat` for Lin: ok in every move tried, also in the run, Dragon Flame and a stagger. The worst is .7 cm in the first two attacks to the right; the limit is 2 cm.
- `attacks`: 0 WRONG. It checks the rules of the blows, not the model.
- `braid`: 3 WRONG, the same as with `h` (the model before the rebuild had 2). The braid gets into an arm by 2.4 cm in the run to the right and by 4.0 cm in both falls; the limit is 2 cm.
- `Tools/compile.sh` and `Tools/comments.py` are clean.

## Open
- The braid against the arm is not mended. `Sway.cs` knows nothing of arms yet, so this would be a new rule and not a small change.
- The rear hem: the back view of the sheet and its side views do not fit together there. In the side views of the sheet the point lies about 10 cm further forward than on the model. Built that way, the cloth showed its lining from the side.
- The front corner of the red cloth hangs at .471 m in the front view of the sheet and at .561 m in its side views. The model has .487 m.
- From behind, the curled end of the braid closes to a small loop.
- Nothing of this has been seen in Unity yet. That is the turn of the Model lead.
