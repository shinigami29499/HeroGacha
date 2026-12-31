# Lin's model after the owner's new sheet (worker of the Model lead, 1 January 2027)

Branch `claude/model-152-lin`. The sheet is `D:/AnimeArt/HeroGacha/work/lin-owner-2027-01-01/sheet.webp`. My pictures and small tools are in `D:/AnimeArt/HeroGacha/work/model-152-lin/`: `go.sh <name>` builds and draws a version, `zoom.py` puts sheet and model side by side in four parts, `sil.py` lays the outlines over each other and measures them row by row.

## State
- Version `h` is in `Assets/Design/`. The fight body has 61,900 triangles, the close body 99,196. There are 448 bones and no open edges.
- The builder (`Tools/make_red.py`, `Tools/red_parts.py`) is written anew after the sheet. `smaller_head()` in `Tools/hero_base.py` has one new optional value, `ahead`; without it nothing changes for the other heroes.
- `Assets/Game/Cloth.cs`: her red cloth is two pieces, one at each hip, on ten chains of nine pieces, open in front and behind. The new field `split` keeps the two pieces apart, and where her legs cross, the cloth leaves to the back. The coat check gives exactly the same lines as before for Nashira, Severine, Isveig and Lielle.
- Pictures: `h.jpg` (sheet above, model below), `h-heads.jpg` (face), `h-head.jpg`, `h-trunk.jpg`, `h-legs.jpg`, `h-boots.jpg`, `h-sil.png` (outlines), and in `moves/` idle, run, turn, attack and fall.

## Checks
- `coat` for Lin: ok in every move tried, also in the run, Dragon Flame and a stagger (the old model had 2 WRONG in the usual moves). The limit is 2 cm inside a leg; the cloth never gets inside one.
- `braid`: 3 WRONG (the old model had 2). The braid touches an arm by 2.4 cm in the run to the right and by 4.0 cm in the fall; the limit is 2 cm.
- `Tools/compile.sh` and `Tools/comments.py` are clean.

## Open
- The rear hem of the cloth differs from the sheet: the back view of the sheet and its side views do not fit together there, so the model stands between them.
- The front corner of the red cloth hangs at .471 m in the front view of the sheet and at .561 m in its side views. The model has .487 m.
- The braid against the arm in the run and in the fall (`Sway.cs`) is not mended.
- Nothing of this has been seen in Unity yet. That is the turn of the Model lead.
