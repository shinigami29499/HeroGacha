# Model 152: Solenne

The owner's sheet and card: `D:/AnimeArt/HeroGacha/work/mage-owner-2027-01-01/`. Scripts: `Tools/make_solenne.py` (the build), `Tools/solenne_shape.py` (what was measured), `Tools/solenne_parts.py` (the parts). Work folder with pictures and helpers: `D:/AnimeArt/HeroGacha/work/model-152-solenne/`.

- Measured from the sheet: one pixel is .00225 m of the fight body, she is 6.5 heads high, and her arms are a tenth shorter than those of the common body.
- The first version of the three scripts is written.
- The hero shader of the game draws no cloth that can be seen through. The sleeves are therefore closed cloth whose colour runs into that of the skin where the arm lies behind them.
- The parts were drawn and compared with the sheet in plain Python (`mock/mock.py` in the work folder, last picture `mock/h-all.jpg`, head `mock/h-head.jpg`, camera of the game `mock/g-game30.jpg`). This preview has no real face, hands or light of the game. After it, the ends of the long hair, the crown, the fringe, the edge of the sleeves, the belt, the folds of the skirt and the heel straps were done again.
- Numbers of the preview: 140,362 triangles grown and 78,434 in the fight for her own parts, no open edges, about 532 bones.
- Her eyes and her mouth have entries in `Tools/paint_eyes.py` and `Tools/paint_face.py`. `Assets/Game/Cloth.cs` now also treats an open skirt with 22 chains as parted. `Tools/compile.sh` reports no error with it. No other hero has 22 chains: Angel 10, Nashira 10, Mor 10, Eva 10, Lin 10, Isveig 5, Lielle 24, Reinhart 18, Severine 4, Suyin 30, Tansy 24.
- The right view of the sheet shows the skirt open over her right leg too, but the front view and the task show one opening, over her left leg. The model follows the front view.
- After the lead's seven points the hair was made anew: one broad lock on each side of the face, braids behind the ears, a smooth long sheet, separate curls at the ends. `Assets/Game/NightHands.cs` now also knows Solenne, by the bone `Hair_knot0_0`, which only she has.
- `origin/main` (version 1.51) was merged on 1 January 2027. In the conflict in `Assets/Reinhart` the version of our branch was kept.
- The renderer and the game draw a thick dark outline round every thin piece. Fine lines are therefore painted now, in `Tools/solenne_paint.py`: the folds of the dress, the engraving, the strands of the hair and the braids. `palette.png` is 2048 wide for that reason. Its lower left corner holds the plain colours, and a table at the top of the script says where everything else lies.
- The builds c to g ran in Blender. Changed after looking at each of them: smaller and calmer eyes below the fringe, a small smile, free ears, painted braids in the place of a tangle of strands, a lower heel, a broken band of light as on the sheet in the place of the straight one of the shader, and a flower that stays white.
- First movement check with build f in the simulator, with the moves of Nashira: hair, skirt and sleeves swing well in idle, run and attack, and no leg comes through the dress in these pictures.
- The builds i to q followed the lead's second list. Each side of the face now has one surface of hair that ends in three pointed locks, the cheek is free from the side, and single slim locks lie over the fringe. The two front braids come forward over the collarbones. Broad strands reach out beyond the upper arms. The hem is wider and waves, and the painted folds are long wedges that begin as a point and reach the hem. The edge of the sleeves runs in waves.
- In the run the simulator showed her bare hip up to the belt when the skirt swung back. The short white cloth under the skirt therefore now covers both hips and leaves free only the place where the sheet shows skin in the opening.
- Build q is installed in `Assets/Solenne/`. The `.meta` files are still missing, because Unity has to write them.

## Scores of build q, by eye against the sheet

| Piece | Score | What is still different |
|---|---|---|
| Face, eyes, smile | 87 | The whites of the eyes reach further out than on the sheet, and the upper lashes are heavier. |
| Fringe and side locks | 88 | The dark outline between the locks is thicker than the drawn line. From the side the front edge falls straighter. |
| Crown, crown braid, knot | 90 | The crown is a little smoother than drawn. |
| Front braids | 88 | They lie before the shoulder from the left side too, where the sheet shows none. |
| Long hair from behind | 87 | The ends are more even in length, and the pink is darker in the shade. |
| Long hair from the side | 78 | The pink ends lie together as one mass instead of large separate curls, and the roots of a few strands show as small dark hooks. |
| Long hair from the front | 85 | It reaches beyond the arms, but it is thinner there than on the sheet. |
| Flower | 91 | From the front it turns further to the side. |
| Choker, straps, pendant, rosettes | 86 | The pendant is made of five simple drops. The straps show a light gap beside their outline. |
| Top of the dress | 88 | Less shade between the folds. |
| Belt | 92 | The engraving is simpler. |
| Skirt | 88 | The turned-over corner at the hem is only painted. |
| Sleeves | 86 | They are not transparent, because the shader cannot draw that. |
| Bands on arms, wrists and thigh | 90 | No clear difference. |
| Sandals | 83 | From the side the straps run in curves, on the sheet in straight lines. |
| Legs and feet | 90 | No clear difference. |

Numbers of build q: 149,920 triangles grown, 82,716 in the fight, no open edges, 511 bones. The outlines cover each other by .90 from the front, .88 from the left, .88 from the right and .90 from behind.

## Checks with build q, without Unity, with the moves of Nashira

- `coat`: 11 of 14 runs are within the limits. Three are not: in Attack 2 to the right the skirt sinks 2.4 cm into a leg at picture 82 (3.2 cm with build i), and in the two knock-downs a sleeve sinks 6.7 cm into the trunk at picture 15 and the skirt stretches by about 90 %. Build i had the same stretch, so the wider hem did not cause it.
- `skirt`: all 16 runs count as wrong, because this check counts every bare leg outside the cloth. It says nothing about a skirt that is open from the hip.
- `night` (the hands): 23 of 54 runs are wrong with her body and 38 with Nashira's own. Hands in the face, the usual fault with Nashira's body, do not occur with hers.
- `attacks 4`: one line is wrong, and it is a rule of Nashira (a star on full night stars weakens: 0), not of the model.
- `braid` finds no braid on her, because it looks for the single braid of Lin.
- Pictures in `simq/` of the work folder: idle, run, both attacks, knocked down, thrown away. Hair, skirt and sleeves swing. In falls the skirt swells like a bell, and in idle a sleeve stands off while the arm is raised. Both come from `Cloth.cs`.
- `Tools/compile.sh` reports no error.
- Not checked: the game itself, her colours in the light of the game, and the grown model in the menus.
