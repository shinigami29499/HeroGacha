# Lin's model after the owner's new sheet (worker of the Model lead, 1 January 2027)

Branch `claude/model-152-lin`. The sheet is `D:/AnimeArt/HeroGacha/work/lin-owner-2027-01-01/sheet.webp`. My pictures and small tools are in `D:/AnimeArt/HeroGacha/work/model-152-lin/`: `go.sh <name>` builds and draws a version, `zoom.py` puts sheet and model side by side in four parts, `sil.py` lays the outlines over each other and measures them row by row.

## State
- Version `k` (the build `k6` in the work folder) is in `Assets/Design/`: version `j` with a new braid, layered side locks, a flatter front hem and ribbed bracers. The fight body has 74,344 triangles (`j` had 63,080), the close body 124,228 (100,776). There are 438 bones with the same names, and no open edges. `picture5.png` is the one of the Model lead, with the shade down to her brows.
- The builder (`Tools/make_red.py`, `Tools/red_parts.py`) is written anew after the sheet. `smaller_head()` in `Tools/hero_base.py` has one new optional value, `ahead`; without it nothing changes for the other heroes.
- `Assets/Game/Cloth.cs`: her red cloth is two pieces, one at each hip, on ten chains of nine pieces, open in front and behind. The new field `split` keeps the two pieces apart, and where her legs cross, the cloth leaves to the back. The coat check gives exactly the same lines as before for Nashira, Severine, Isveig and Lielle. Nothing in the game code changed between `h` and `i`.
- Pictures of `k`: `k6.jpg` (sheet above, model below), `k6-k-braid.png`, `k6-k-hair.png`, `k6-k-cloth.png` and `k6-k-bracer.png` (sheet and model side by side, made by `cmpk.py`), `k6-game.jpg` (camera of the game and face, `k` above, `j` below), and `moves-k/` (run, attack and fall, `j` beside the build before the last, which differs only in the side locks). Pictures of `j`: `j.jpg`, `j-heads.jpg`, and `j-game.jpg` (from the camera of the game, beside version `i`). Pictures of `i`: `i.jpg` (sheet above, model below), `i-heads.jpg` (face), `i-head.jpg`, `i-trunk.jpg`, `i-legs.jpg`, `i-boots.jpg`, `i-sil.png` (outlines), and in `moves-i/` run and attack.

## Scores of version k
Judged by eye against the sheet, from four sides. The Model lead gives the final scores.

| Piece | j | k | What is still different |
|---|---|---|---|
| Face | 91 | 91 | Not touched. |
| Fringe and side locks from the front | 89 | 89 | The strands are broader than on the sheet. |
| Hair in profile | 88 | 89 | The locks now lie in layers and end in points, but the fringe is still broader and smoother than on the sheet. |
| Bun, combed hair, crown braids | 89 | 89 | Not touched. |
| Long braid and its tuft | 88 | 90 | It narrows less towards the tie than on the sheet, and its top leaves sit on the hair instead of growing out of it. |
| Collar and top | 90 | 90 | Not touched. |
| Harness | 87 | 87 | Not touched. |
| Corset | 92 | 92 | Not touched. |
| Shorts | 90 | 90 | Not touched. |
| Red cloth, front part from the side | 88 | 89 | The hem is flatter but still climbs about 11 cm; on the sheet it climbs about 8 cm. |
| Red cloth, rear part | 88 | 88 | Its point lies at the back instead of at the front edge, see "Open". |
| Ornaments | 86 | 86 | Not touched. The sign at the hem is still narrow from the side. |
| Arms and bracers | 89 | 90 | The ribs are softer than on the sheet, and the flap stands off a little because her hand is straight. |
| Legs | 92 | 92 | Not touched. |
| Boots | 86 | 86 | Not touched. |

## What changed from j to k
- Braid: `leaves()` in `red_parts.py` builds round leaves that overlap and meet in a seam in the middle, seen from behind and from both sides. Their strands are painted. The end is one full tuft with flicked points, and its long point turns to the same side as on the sheet.
- Hair in profile: the front side locks end in points and stand apart from the long ones, which carry painted strands, and three small points were added to the fringe above the brows. An earlier build had the side locks further forward, closer to the sheet. With swinging hair they then hid 7 % of the nearer iris in the stance facing right (`j`: 3 %) and 11 % facing left (`j`: 6 %), so they went back.
- Eyes of the installed version, hair swinging, average and most hidden of the nearer iris, `j` in brackets: stance right 3 and 24 % (3 and 25), stance left 5 and 29 % (6 and 30), run right 9 and 38 % (10 and 37), first attack right 0 and 0 % (0 and 0).
- When the fringe swings, corners on its inner side get up to 12 mm into the forehead (`j`: 5 mm). That is hidden inside the head.
- Red cloth: the front corner hangs at .522 m instead of .487 m, so the hem is flatter. The rear part begins further back and reaches lower at its front edge. The chains and the drape are unchanged.
- Bracers: upright ribs are painted between the belts, the sleeve is narrower towards the wrist, the lower edge flares and is notched at the sides, and a longer, rounded flap lies over the back of the hand.

## What changed from i to j
- In the film of version `i` the fringe hung over both eyes. Its strands stood 15 to 18 mm off the forehead and reached down over the irises. Now their ends lie 2 to 6 mm off the skin and stop at the brows; the strand between the eyes is about 2 cm shorter. The parting and the long side locks are as they were.
- Five strands of the fringe have two bones instead of four, so they cannot fall as far forward when her head leans. `Sway.cs` is unchanged.
- Measured in the simulator with the real `Sway.cs` (`swing.py` and `Draw-tilt.cs` in the work folder): how much of the nearer iris the hair hides on average. In the stance with the head tilted 20 degrees, about as in the film: 16 % before and 3 % now facing right, 9 % and 6 % facing left. In the first attack facing right: 6 % and 0 %.
- What still crosses an eye for a moment is a long side lock (25 to 43 % of the nearer iris at most, in the stance and in the run).
- With the head tilted 20 degrees the far eye lies behind her own face, with or without hair, and brow and lid cover about half of the near one. Only a head held higher in the stance would change that.
- When the fringe swings, corners on its inner side get up to 5 mm into the forehead.

## What changed from h to i
- Eyes: a larger iris, a lower opening above all at the outer end, dark amber above and light gold below (`Tools/paint_eyes.py`, `picture3.png`).
- The white stripes on the hair were not only in our pictures. `Toon.shader` draws its band of light wherever the surface looks up at a certain slant (`_Shine`), and every rounded strand has such a place on both sides. The hair now carries its own normals: what is combed over the head takes the normals of the head, so one band runs across the fringe; bun, braids and nape stay out of the band and keep only their painted light (`hair_light()` in `make_red.py`, `one_light()` in `red_parts.py`). The game takes the normals from the FBX.
- The hair at the nape runs into the first strand of the braid without a step. The rear hem is one slant with its point at the inner back corner. Three smooth strands cover the roots of the fringe. The shorts have creases. The braid ends in curled strands.

## Checks
- `coat` and `braid` were run again with version `k`. They give exactly the same lines as with `j`, `coat` ok and `braid` 3 WRONG, because they follow the bones and not the surface. So they do not show whether the fuller leaves touch her.
- For that reason run, attack and fall were drawn with the surface of `j` and of `k`. In these small pictures nothing tears, and the braid lies as before. From the side the braid of `k` reaches as far back as that of `j`, within 3 mm, and is 8 mm slimmer at the top.
- `attacks` was last run with version `j`.
- `coat` for Lin: ok in every move tried, also in the run, Dragon Flame and a stagger. The worst is .7 cm in the first two attacks to the right; the limit is 2 cm.
- `attacks`: 0 WRONG. It checks the rules of the blows, not the model.
- `braid`: 3 WRONG, the same as with `h` (the model before the rebuild had 2). The braid gets into an arm by 2.4 cm in the run to the right and by 4.0 cm in both falls; the limit is 2 cm.
- `Tools/compile.sh` and `Tools/comments.py` are clean.

## Open
- The braid against the arm is not mended. `Sway.cs` knows nothing of arms yet, so this would be a new rule and not a small change.
- The rear hem: the back view of the sheet and its side views do not fit together there. In the side views of the sheet the point lies about 10 cm further forward than on the model. Built that way, the cloth showed its lining from the side.
- The front corner of the red cloth hangs at .471 m in the front view of the sheet and at .561 m in its side views. The model now has .522 m, between the two.
- The Model lead filmed version `i` in Unity: braid, cloth and light on the hair are good. He also filmed version `j`: the eyes are free, and coat and braid move well. Version `k` has not been seen in Unity yet.
