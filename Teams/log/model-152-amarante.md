# Model 152: Amarante

This is the work log for the 3D model of Amarante ("The Red Ribbon"). One worker builds her on the branch `claude/model-152-amarante`. The Model lead reviews her, films her in Unity and joins her.

- The owner's sheet and card are in `D:/AnimeArt/HeroGacha/work/redblade-owner-2027-01-01/`. Builds, pictures and enlarged crops of the sheet are in `D:/AnimeArt/HeroGacha/work/model-152-amarante/`.
- The sheet is measured in pixels. Her body is 650 pixels high on it, so one pixel is about 2.35 millimetres in the fight body. The measured places are kept in `Tools/amarante_shape.py`.
- The gold vines, the emblem on her chest and the engraving of her shoulder plates are taken off the sheet by `Tools/amarante_marks.py` and kept in `Tools/amarante_marks.npz`. They will be painted on the model, not modelled.
- The builder follows the way Solenne was built: shapes are written for the fight body and carried over into the grown body.

## 1 January 2027: build e, installed in Assets/Amarante

Builds b to e mended the boots, the shoulder plates, the emblem, the belts, the fur, the long hair, the fringe and the lace, and gave her eyes and a face of her own (`paint_eyes.py` and `paint_face.py`, word `amarante`). Build e is in `Assets/Amarante`. It has 476 bones, 92,170 triangles in Full, 52,222 in Body, and no open edges.

**Scores against the sheet, judged by eye by the one who built her.** Nobody else has looked yet. Face 85, fringe and side locks 80, bun and bow 85, braid 88, long hair 80, blouse with emblem and collar 90, shoulder plates 75, cape sleeves 82, sleeves and cuffs 85, gloves and guards 88, sash and belts 88, hip knot 88, apron 92, coat 85, fur 72, lace shorts 78, stockings 90, boots 83, sword 90. The goal of 90 for every piece is not reached.

**Changes in the game code, all on this branch.** `Cloth.cs` knows the group `Cloth_Apron`. `Dangle.cs` knows `Charm_left`, `Charm_right` and `Thigh_band`. `Sway.cs` keeps her long hair together as it does for Lielle. `RapierHand.cs` gives the blade 1.154 m when the sword has the bone `Charm_left_0`. The coat check, one drawn attack and `attacks 4` give the same results for Reinhart and Severine with the old and the new code.

**The sword needs work from the Motion lead.** The simulator always made Severine's short katana and her scabbard, whatever model it was given, so the first sword check said nothing about Amarante. The switch `SWORD=long` (new, in `Tools/sim/Unity.cs`) gives it the long blade and no scabbard. `katana` then reports 10 WRONG in 50 runs; with the short sword it reports 5, the same as for Severine. With the long blade the point goes 6 to 8 cm under the floor in Attack 2 to the right and in both throws, and the blade leaps in both attacks, in Clean Cut to the left and in the throws. Third Lesson and Clean Cut put the blade into a scabbard, and she has none.

**Not checked.** The braid: the `braid` check only knows Lin's bones and finds none on her. An earlier "braid: ok" was empty, because it took `who=severine` for the name of a move. Also not checked: a view from below, skills and ultimate in pictures, and anything in Unity. In the knock-down a piece of the coat is stretched by up to 320 % for a moment; Reinhart's reaches 166 %.

## 1 January 2027: second round, build j, installed in Assets/Amarante

The Model lead looked at build e and gave nine points. Builds f to j work through them. Version 1.52 (`af06900c`) was merged in first. Build j has 476 bones, 94,208 triangles in Full, 52,784 in Body, and no open edges.

**What changed.**

- Fringe: five locks of different length, traced from the sheet twelve times enlarged, with two bows painted at the parting. The middle lock ends at the bridge of the nose. The brows and both eyes are free from the front. At her right there is one side lock to the jaw with two points, the long strand behind it and the small flick. The temple plait now runs where the left view shows it, from behind the fringe to the ear.
- Face: smaller and deeper red irises, heavy upper lids, slanting brows, eyes a little closer together, hardly any lip colour. `card_face` in `hero_face.py` has a new setting `near` for the distance of the eyes; it is 0 for every other hero.
- Long hair: one smooth body with painted seams and a soft band of shine. Only the last part splits into nine curved points. The strands that looked like leaves are gone. The bun stands halfway between the place the front view shows and the place the back view shows, because these two views contradict each other.
- Fur, shoulder plates, cape sleeves, cuffs, the vines at the front of the coat, the vine on the lining, the lace with flowers and the edge of the boots are shaped or drawn anew. The shorts no longer stand in front of the apron.
- The hem of the shorts lies 3.4 cm deeper at the back. The sheet does not show this place, because the coat covers it in every view. In build h a raised thigh pulled the hem up, and from behind and below more skin showed than on the sheet.

**Scores against the sheet, judged by eye by the one who built her.** Nobody else has looked yet. Fringe and side locks 88, temple plait and braid 91, face 89, long hair 85, bun and bow 86, blouse with emblem and collar 90, shoulder plates 82, cape sleeves 87, sleeves and cuffs 88, gloves and guards 88, sash and belts 88, hip knot 88, apron 92, coat 89, fur 79, lace shorts 87, stockings 90, boots 85, sword 90. Most pieces are still below the goal of 90.

**What still differs from the sheet.** The fur is a roll with soft lumps; on the sheet it has finer, sharper tufts. The shoulder plates are rounder, their crest is lower and their engraving is coarser. The ends of the long hair are stiffer and there are fewer of them. From the left the fringe reaches lower over the temple than in the left view, as the lead asked. From the game camera the fringe covers a part of her left eye when her head is turned to her right. The front vines have smaller leaves than those on the back. The toe is pointed from above, but looks blunt from straight ahead. The small red cord loop beside the strap at the back is missing. The side outline of chest and waist was measured against the sheet again and already followed it, so it was not changed.

**The coat in a knock-down.** In `Cloth.cs`, `Swing` now stops a piece of an open coat from stretching further than `Stretches` (2.1 times its length) before the leg pushes it once more. Her longest piece went from 320 % to 165 % longer (right) and 164 % (left), and the coat check is ok for her. The same check was run with the old and the new code for Angel, Lin, Eva, Isveig, Lielle, Mor, Nashira, Reinhart, Severine and Su Yin. Only Reinhart changed: his knock-down went from 166 % to 140 % and 133 %, and his one old fault (thrown up, left) is still there. `attacks 4` reports 0 WRONG.

**The sword: every fault, for the Model lead.** Checked with `SWORD=long` and `katana` on build f; build j gives the same number, 10 WRONG in 50 runs. The frames are counted from the start of the move at 60 pictures a second. The check now also prints the frame of the deepest point under the floor.

| Move | Side | In her own body | Under the floor | Largest turn in one picture | Scabbard |
|---|---|---|---|---|---|
| Attack 1 | right | 2.7 cm at frame 73 (allowed) | none | 83 degrees at frame 85 | |
| Attack 1 | left | 2.1 cm at frame 73 (allowed) | none | 78 degrees at frame 85 | |
| Attack 2 | right | 8.0 cm at frame 9 | 7.0 cm at frame 17 | 76 degrees at frame 18 | |
| Attack 2 | left | 6.8 cm at frame 9 | none | 82 degrees at frame 18 | |
| Third Lesson | right | none | none | 60 degrees at frame 7 (allowed) | 67 degrees askew |
| Third Lesson | left | none | none | 59 degrees at frame 7 (allowed) | 67 degrees askew |
| Clean Cut | right | none | none | 62 degrees at frame 39 (allowed) | 67 degrees askew |
| Clean Cut | left | none | none | 79 degrees at frame 39 | 67 degrees askew |
| thrown up | right | 8.2 cm at frame 38 | 6.2 cm at frame 105 | 71 degrees at frame 129 | |
| thrown up | left | 5.2 cm at frame 101 | 7.7 cm at frame 107 | 75 degrees at frame 129 | |

Third Lesson and Clean Cut put the blade into a scabbard, and she has none. The limits are 5 cm in her body, 2 cm under the floor, 75 degrees in a blow and 70 degrees while she is thrown about.

**From below and from the game camera.** `draw` has a new view `below`. Run, Attack 2, thrown up and knocked down were drawn from both sides, every sixth frame from 2 to 56. The shorts are closed in all of these pictures and cover the seat. The apron flies up to her waist for a moment when she is thrown up (frames 14 and 32) and in Attack 2; under it there are only the shorts.

**Not checked.** Anything in Unity, so also not the outline and the brightness of the game. Skills and ultimate in pictures. The frames between the drawn ones, and those after 56. The braid has no check of its own. The model in `Assets/Tansy` could not be read by the coat check, before or after the change.
