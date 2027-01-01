# Lin's model after the owner's new sheet (worker of the Model lead, 1 January 2027)

Branch `claude/model-152-lin`. The sheet is `D:/AnimeArt/HeroGacha/work/lin-owner-2027-01-01/sheet.webp`. My pictures and small tools are in `D:/AnimeArt/HeroGacha/work/model-152-lin/`: `go.sh <name>` builds and draws a version, `zoom.py` puts sheet and model side by side in four parts, `sil.py` lays the outlines over each other and measures them row by row.

## State
- Version `m` (the build `m6` in the work folder) is in `Assets/Design/`: version `k` with new ornaments, boots and harness, a rear cloth that hangs closer to the leg, and painted strands in the hair. The fight body has 82,464 triangles (`k` had 74,344), the close body 134,420 (124,228). There are 438 bones with the same names, and no open edges. `picture5.png` is still the one of the Model lead.
- The builder (`Tools/make_red.py`, `Tools/red_parts.py`) is written anew after the sheet. `smaller_head()` in `Tools/hero_base.py` has one new optional value, `ahead`; without it nothing changes for the other heroes.
- `Assets/Game/Cloth.cs`: her red cloth is two pieces, one at each hip, on ten chains of nine pieces, open in front and behind. The new field `split` keeps the two pieces apart, and where her legs cross, the cloth leaves to the back. The coat check gives exactly the same lines as before for Nashira, Severine, Isveig and Lielle. Nothing in the game code changed between `h` and `i`.
- Pictures of `m`: `m6.jpg` (sheet above, model below), `m6-l-orn.png`, `m6-l-boots.png`, `m6-l-harness.png`, `m6-l-hair2.png` and `m6-k-cloth.png` (sheet and model side by side, made by `cmpl.py` and `cmpk.py`), `m6-gm.jpg` (camera of the game and face), and `d-run.jpg`, `d-Attack-1.jpg`, `d-knocked-down.jpg` (`k` above, `m` below; drawn before the last change to the boot straps).
- Pictures of `k`: `k6.jpg` (sheet above, model below), `k6-k-braid.png`, `k6-k-hair.png`, `k6-k-cloth.png` and `k6-k-bracer.png` (sheet and model side by side, made by `cmpk.py`), `k6-game.jpg` (camera of the game and face, `k` above, `j` below), and `moves-k/` (run, attack and fall, `j` beside the build before the last, which differs only in the side locks). Pictures of `j`: `j.jpg`, `j-heads.jpg`, and `j-game.jpg` (from the camera of the game, beside version `i`). Pictures of `i`: `i.jpg` (sheet above, model below), `i-heads.jpg` (face), `i-head.jpg`, `i-trunk.jpg`, `i-legs.jpg`, `i-boots.jpg`, `i-sil.png` (outlines), and in `moves-i/` run and attack.

## Scores of version m
Judged by eye against the sheet, from four sides. The Model lead gives the final scores. The average rises from 89.2 to 90.1, but four pieces are still at 89.

| Piece | k | m | What is still different |
|---|---|---|---|
| Face | 91 | 91 | Not touched. |
| Fringe and side locks from the front | 89 | 89 | It has fine painted strands now, but the strands themselves are still broader than on the sheet. |
| Hair in profile | 89 | 89 | Two small points and painted strands were added, but they hardly show beside the broad side lock. Moving that lock to its place on the sheet hides more of the nearer eye when the hair swings, so it stays. |
| Bun, combed hair, crown braids | 89 | 90 | The crown braids are still a little thick, and from behind small dark gaps show where the locks of the nape meet above the braid. |
| Long braid and its tuft | 90 | 90 | Not touched. |
| Collar and top | 90 | 90 | Not touched. |
| Harness | 87 | 90 | From the side the strap under the arm is a little broader than on the sheet. |
| Corset | 92 | 92 | Not touched. |
| Shorts | 90 | 90 | Not touched. |
| Red cloth, front part from the side | 89 | 89 | Not touched. The hem still climbs about 11 cm instead of 8 cm. |
| Red cloth, rear part | 88 | 89 | From the side its lowest point is at the back edge; on the sheet it is at the front edge. See "Open". |
| Ornaments | 86 | 90 | The sign has one upright stroke through its middle where the sheet hints at two. The knot is a little narrower from the side. |
| Arms and bracers | 90 | 90 | Not touched. |
| Legs | 92 | 92 | Not touched. |
| Boots | 86 | 90 | From behind the cap of the heel is broader than on the sheet, and the crossed straps end before they meet at the back. |

## What changed from k to m
- Ornaments: a pale cord loop, a knot of thin wire with five lobes, a bead, and a tassel with a rounded end and painted strands. The knot is turned partly to the front, so that it reads from the front and from the side. The sign at the hem is woven into the cloth as gold and red fields and can be seen from both directions.
- Boots: a slimmer shaft, belts close to the leg, thinner buckles, a fold with a rounded corner, painted ribs in front, a shorter toe cap and a lower heel. The crossed straps have twice as many points, lie about 3 mm closer to the leg and have a dark painted edge, so they no longer bulge at the outline.
- Harness: narrower straps, smaller and thinner buckles, a side piece closer to the armhole, and a lower crossing on the back.
- Rear cloth: of the versions built, the one was chosen that covers the sheet best in the sum of side and back view. The overlap (`rear.py`, an average of both sides plus the back) is 1.361; `k` had 1.315, and the other versions of this round lie between 1.206 and 1.357. The gain comes from the sides (left .640 to .708, right .655 to .679); the back stays at .667 (`k`: .668). The cloth hangs closer to the leg below the hip (`back_` in `coat()`), and its hem is that of `k`. Bending its inner edge further forward shows a hook from the side.
- Hair: painted strands on the bun, the combed hair, the temples, the crown, the fringe and the nape; a slimmer bun and slimmer crown braids; thinner flicks; two small points at the temples.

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
- `coat` with version `m`: ok in all nine moves tried, also in the run, Dragon Flame and the stagger.
- `braid` with version `m`: ok, 18 of 18. The "3 WRONG" that this log gave for `h` to `k` was my mistake: I had run the check with `BUILD=2`, which tries another build of body. Without it `m` passes, and the Model lead gets 18 of 18 for `k`.
- Both checks follow the bones and not the surface. For that reason run, first attack and fall were drawn with the surface of `k` and of `m`. In these small pictures nothing tears, and the two move alike.
- Eyes with swinging hair, average and most hidden of the nearer iris: stance right 3 and 24 %, stance left 5 and 29 %, run right 9 and 38 %, first attack right 0 and 0 %. These are the same numbers as with `k`. They were measured on the build before the last change, which touched only the straps of the boots.
- `attacks` was last run with version `j`. It checks the rules of the blows, not the model.
- `Tools/compile.sh` and `Tools/comments.py` are clean.

## Open
- The rear hem: the back view of the sheet and its side views do not fit together there. In the side views the lowest point is at the front edge of the rear piece, in the back view at its inner edge, which seen from the side is the back. The model follows the back view, with the piece drawn in towards the leg. Versions with more bend at the inner edge showed a hook from the side.
- The front corner of the red cloth hangs at .471 m in the front view of the sheet and at .561 m in its side views. The model now has .522 m, between the two.
- The Model lead filmed version `i` in Unity: braid, cloth and light on the hair are good. He also filmed version `j`: the eyes are free, and coat and braid move well. Version `k` is good in Unity as well: the braid and its tuft read well, the eyes are free, and nothing tears. Version `m` has not been seen in Unity yet.
