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
