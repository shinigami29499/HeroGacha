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

## 1 January 2027: third round, build k6, installed in Assets/Amarante

The Model lead filmed build j in Unity and gave eight points, in the order in which they show in the game. Version 1.53 was merged in first (`f43d1ea2`). Build k6 has 476 bones, 102,926 triangles in Full, 56,606 in Body, and no open edges.

**Why the crown and the stockings had brown patches.** They were not painted. `Toon.shader` adds a warm edge light to every surface that faces up, and a band of shine to hair at one height. From the game camera this made a brown cap on her crown and glossy patches on a raised thigh. The normals of her hair and stockings are now set in `hair_light()` in `make_amarante.py`, so that they turn less towards the sky. The shader and the other heroes are unchanged. `lit.py` in the work folder draws her with the light of the game, and it showed the same faults on build j.

**What changed.**

- Crown: the large patch is gone and the hair is dark brown from above. The painted shine is small and broken into strands.
- Stockings: one even grey-brown, a little lighter down the middle.
- Shoulder plates: they rise to a point beside the neck, with finer engraving, a scroll at both ends and a calmer gold.
- Fur: tufts of different length and direction along both edges, with painted shade between them.
- Long hair: ten ends of different length that bend to the side, and four loose strands. The loops of the bun are thinner.
- Boots: one black toe cap with a thin gold edge.
- Face: the angry mouth keeps a fifth of its bend and the clenched one two thirds, so the corners no longer hang. The eyes are a little smaller.
- Small things: the loop of red cord beside the strap and the cord over the belts, the clasp at the collar with its drawing, and the hip knot with two wide loops. The sleeves, cuffs, gloves and sash were not touched.
- Fringe: the lock at her left temple begins further out, so that the eye and the brow are freer from above.

**Scores against the sheet, judged by eye by the one who built her.** Nobody else has looked yet. Crown 88 (new line), fringe 88, temple plait 91, face 90, long hair 86, bun and bow 86, blouse with emblem and collar 91, shoulder plates 85, cape sleeves 87, sleeves and cuffs 88, gloves and guards 88, sash and belts 89, hip knot 90, apron 92, coat 89, fur 81, lace shorts 87, stockings 92, boots 88, sword 90. Many pieces are still below the goal of 90.

**What still differs from the sheet.** When she faces the camera in the court, the lit half of her crown is still lighter than the other half, with a visible border in the middle. The fur has more and sharper tufts, but at the front corners they still lie side by side like a comb. The raised point of the plates ends in a small blunt tip, and from the side the plate is narrower at the top than the round arch of the sheet. The ends of the long hair are still straighter than on the sheet. The bun stands between the front and the back view, which contradict each other. From straight ahead the toe is rounder and its gold edge flatter than on the sheet. The cord loop is thin.

**The eyes from the game camera.** Idle and run were drawn large, facing right and facing left. In both directions the eye on the side of the camera is free. The other eye is behind the turned face or the fringe. In some pictures of the run to the right only a part of the iris shows, because the head turns further away.

**Checks.** The coat check is ok and gives the same numbers as for build j (longest piece 165 % and 164 %). `attacks 4` reports 0 WRONG. `katana` with `SWORD=long` reports 10 WRONG in 50 runs, as before; these belong to the Motion lead. Run, Attack 2, thrown up and knocked down were drawn from below and from the game camera, from both sides, every sixth frame from 2 to 56. The shorts are closed in all of them.

**Not checked.** Anything in Unity. Skills and ultimate in pictures. The frames between the drawn ones. In the Blender pictures two small dark specks appear above the brows when the angry brow and the angry eye are both at full strength (aim, shout). They are not in the textures and not in the outline, and the game does not shade the face, so they are probably an effect of Blender only. Nobody has looked for them in the game yet.

## 1 January 2027: fourth round, build r, installed in Assets/Amarante

The Model lead filmed build k6 in Unity. Two faults came first, the dark specks between the brows and the crown when she faces right, and then seven points from the comparison with the sheet. Build r has 476 bones, 112,990 triangles in Full, 57,074 in Body, and no open edges.

**Why there were dark specks.** They were real and not an effect of Blender, as the third round had guessed. The card that carries the brow lay directly on the skin. With the angry brow and the angry eye both near full strength, parts of the card sank into the skin, and its inner end showed as a dot. With only that card hidden, the specks were gone. `brows_off()` in `make_amarante.py` now holds the card 1.4 mm further out, in the resting face and in every expression. Seven strengths of the brow (0 to 1.25) were measured against seven of the eye (0 to 1.15). In all 49 mixes the card stands at least 1.01 mm in front of the skin.

**Why half of the crown was light when she faced right.** Every battle place has its own sun, and the normals of build k6 did not suit all of them. The edge light of `Toon.shader` then fell on one half of the crown. The normals of both halves now point to their own side and half backwards. They were chosen by a search over the 18 suns of `Scenery.cs` and `Weather.cs`. The shader and the other heroes are unchanged.

**What changed besides.**

- Shoulder plates: a round arch, widest in the middle, with a raised crest towards the neck, a soft keel, a separate lower rim with two straps and scrolls at the sides. The engraving is calmer and no longer has double horizontal lines.
- Cape sleeves: narrower and hanging, two layers with one fold and a straight hem.
- Fur: a soft roll with painted streaks, and single tufts of different length on it. The normals of the tufts are set so that the game should draw no outline around them.
- Long hair: eight broad locks that taper and curve. The loose strands at the sides are thinner and lie closer.
- Lace shorts: a dark scalloped hem on the outside and finer drawing. On the inside of the thigh the shorts are plain cloth down to the hem and reach 9 mm lower than in the build before, because a dark border there looked like a second garment from below.
- Cuffs, gloves and coat: flared cuffs with a vine, straight ends on the gloves, a red band around the whole wrist, a wrist guard with a waist, and a vine with leaves along the front edge of the coat.
- The bow and the bun were not changed. The fringe only became a little lighter.

**Scores against the sheet, judged by eye by the one who built her.** Nobody else has looked yet. The number in brackets is build k6. Crown 89 (88), fringe 88 (88), temple plait 91 (91), face 91 (90), long hair 87 (86), bun and bow 86 (86), blouse with emblem and collar 91 (91), shoulder plates 88 (85), cape sleeves 89 (87), sleeves and cuffs 90 (88), gloves and guards 88 (88), sash and belts 89 (89), hip knot 90 (90), apron 92 (92), coat 90 (89), fur 84 (81), lace shorts 89 (87), stockings 92 (92), boots 88 (88), sword 90 (90). Eleven of the twenty are still below the goal of 90.

**What still differs from the sheet.**

- Crown: when she faces the camera, some suns still leave a border between a dark and a lit part. With the sun behind her (thunder, night) a part of the crown or all of it turns light brown, with a hard edge when she faces right at night and when she faces the camera in thunder.
- Shoulder plates: the gold is lighter and flatter, the scrolls are smaller, the keel ends less sharply, and the straps sit a little high.
- Fur: the tufts are still small and pointed and show as light specks on the shaded side. On the sheet they are larger and softer.
- Long hair: the curls at the side are thin where the sheet has one broad lock, and some tips end in a small hook.
- Gloves: from the front and from behind, the wrist guard stands off like a flat board. The fingers are shorter than on the sheet.
- Cape sleeves: the gold chain above the hem is simpler and smaller.
- Coat: the blossoms at the front are rounder and sparser.
- Bow and bun: the bow is flatter, and the bun stands between the front and the back view of the sheet.

**Checks on build r.** The coat check is ok, and the longest piece is 165 % to the right and 164 % to the left, as before. `attacks 4` reports 0 WRONG. `katana` with `SWORD=long` reports 10 WRONG in 50 runs, as before; these belong to the Motion lead. Run, Attack 2, thrown up and knocked down were drawn from below and from both sides, every sixth frame from 2 to 56. The shorts are closed in all of these pictures. The view from the game camera was looked at for build q, which differs from r only in the shorts.

**Not checked.** Anything in Unity, so also not whether the fur really has no outline there. Skills and ultimate in pictures. The frames between the drawn ones.

## 1 January 2027: fifth round, build t, installed in Assets/Amarante

The Model lead filmed build r in Unity and refused it for one reason: facing left her whole crown turned light blonde, and facing right there was a hard border between brown and nearly black. Build t has 476 bones, 109,822 triangles in Full, 57,046 in Body, and no open edges.

**Why the pictures of the fourth round did not show it.** They missed two things. In her stance the head is turned to the camera, by about 31 degrees facing right and 43 degrees facing left, and the old pictures had drawn it straight ahead. And `Vrm.cs` did not know her as a hero built by us, so the game blurred her painted palette into five steps of brightness. New pictures in the work folder (`gbuf.py`, `game.py`) do what `Toon.shader` does, with the head turned. With them build r is blonde facing left and has the hard border facing right, as in the Unity film (`proof-r.png`, `proof-r2.png`). The score of 89 for the crown of build r was therefore too high.

**What solves it.**

- `Toon.shader` has one new number, `_Backlight`, which multiplies exactly the two edge lights from behind. It is 1 by default. With the new number taken out, the text of the shader is the same as before. All passes share one constant buffer.
- `Vrm.cs`: Amarante is now in the list `Hers`, so her palette is shown as it was painted. For her alone the hair has `_Backlight` .2, `_Shine` .3 and a shade close to its brown. Her cloth is no longer lifted (`_Tint` .95, .97, 1.06), because white and gold were bleached, and it has a shade of its own. The shine, the shades and the tint go beyond the one number that was asked for.
- The normals of the crown are plain and round again, from the middle of the head.

**Judged** under all 18 suns, with seven turns of the head and two cameras, 252 pictures in all. The largest light area is 0.6 % of the hair; a strand is about 1 %. On build r, judged with the game camera only, it was up to 45 %, and 44 of 126 pictures had an area over 1.5 %. Under the warmest suns the crown is a warm middle brown and not a dark one, but it is even.

**What changed besides.**

- Fur: only the outline is torn now, as on the sheet. The small tufts over the middle, which showed as specks, are gone, and the painted streaks are softer.
- Long hair: the side locks are a little broader with a softer bend, and the light rings at the tips are mostly gone.
- Bun and bow: the two loops stand off further, the strands are finer, and the bow is fuller from the side.
- Shoulder plates: larger curls with more depth. Cape sleeves: a larger gold chain. Wrist guard: it follows the slant of the hand a little more.
- Painted creases on the boots were tried and taken out again, because they looked like scratches. The fringe, the sash, the lace shorts and the boots were not changed.

**Scores against the sheet, judged by eye by the one who built her.** Nobody else has looked yet. The number in brackets is build r. Crown 89 (89, too high), fringe 88 (88), temple plait 91 (91), face 91 (91), long hair 88 (87), bun and bow 87 (86), blouse with emblem and collar 91 (91), shoulder plates 89 (88), cape sleeves 90 (89), sleeves and cuffs 90 (90), gloves and guards 88 (88), sash and belts 89 (89), hip knot 90 (90), apron 92 (92), coat 90 (90), fur 85 (84), lace shorts 89 (89), stockings 92 (92), boots 88 (88), sword 90 (90). Ten of the twenty are still below the goal of 90.

**What still differs from the sheet.**

- Fur: the tufts at the edge are still pointed and hard, and at the front corners the roll is now smoother than on the sheet.
- Bun and bow: the ends of the bow are narrow when seen from the side, and the bun stands between the front and the back view of the sheet.
- Long hair: it is straighter than on the sheet, and some tips still end in a small hook.
- Crown: the dark painted strands above the fringe form two arches that are stronger than on the sheet.
- Wrist guard: from the front and from behind it still stands off like a flat board.
- Boots: the zigzag folds above the ankle are missing. Shoulder plates: the engraving is flatter than on the sheet.

**Checks on build t.** The coat check is ok, and the longest piece is 165 % to the right and 164 % to the left, as before. `attacks 4` reports 0 WRONG. `katana` with `SWORD=long` reports 10 WRONG in 50 runs, as before; these belong to the Motion lead. The brow card stands at least 1.01 mm in front of the skin in all 49 mixes. Run, Attack 2, thrown up and knocked down were drawn from below and from the game camera, from both sides, every sixth frame from 2 to 56. The shorts are closed in all of them. In idle and run the eye on the side of the camera is free, except in the turn at the start of the run.

**Not checked.** Anything in Unity: the shader and `Vrm.cs` were not compiled there, and her materials must be built again before the new numbers count. The new pictures were compared with a Unity film only for build r and its old material numbers, so how the painted palette arrives in the game is still to be seen. Skills and ultimate in pictures. The frames between the drawn ones.

## 1 January 2027: sixth round, build u3, installed in Assets/Amarante

The Model lead saw build t in Unity and accepted it as the base. This round was for what Unity still showed: a nearly black fringe, fur like torn paper, a narrow bow, and the parts below 90. `claude/model-152-amarante-in` was merged in first. Build u3 has 476 bones, 111,142 triangles in Full, 58,128 in Body, and no open edges.

**Why the fringe was black.** It was neither paint nor shade, it was the outline. The game draws the outline along the normals of the model, and in a fight it is about a centimetre wide. A lock of the fringe is 2.4 mm thick, and since the fifth round all its normals looked outwards, those of its back too. So the outline of the back came through the front, and the whole fringe stood there in the colour of the outline. Now the front looks outwards, the back looks back into the head, and the narrow sides look sideways (`hair_light()` in `make_amarante.py`). The tips of the loose strands had the same fault in a small way and were put right too.

**Why my pictures did not show it.** They drew the outline 4 mm wide instead of a centimetre, gave the backs another direction than `Chibi.Round` does, and through a wrong test of a name lit the outline like hair. All three are put right, and the pictures now show build t with the black fringe just as the Unity film does (`t1-cmp.png`, film above, my picture below). What the earlier rounds said about outlines from my pictures is not reliable, for example that the tufts of the fur have none.

**What changed.**

- Crown and fringe: the two painted dark arches are soft now, and the fringe is brown with single dark strands.
- Fur: the roll is a sixth thicker and round. It has one soft light, a warm grey below and short broad tufts only at the rim. The tufts take the light of the roll, and the outline of the game runs on beyond their tips as a grey torn rim.
- Bow: the loops stand out further, and the ends are turned so that they are broad from the side as well.
- Long hair: the curls at the sides follow the sheet. They fall first and then swing out, they end 4 cm further in than before, and their tips are pointed. A third lock on each side bends back inwards, as the left view of the sheet shows it.
- Wrist guard: a sixth shorter, closer to the hand, with two domes instead of a flat board.
- Boots: soft zigzag shades over the ankle and deeper folds in the outline. Sash: the line at its upper edge is orange as on the sheet, not gold.
- The shoulder plates and the lace were not changed.

**Scores against the sheet, judged by eye by the one who built her,** from pictures that do what the game does. The number in brackets is build t. Crown 90 (89), fringe 90 (88), temple plait 91 (91), face 91 (91), long hair 89 (88), bun and bow 90 (87), blouse with emblem and collar 91 (91), shoulder plates 89 (89), cape sleeves 90 (90), sleeves and cuffs 90 (90), gloves and guards 89 (88), sash and belts 89 (89), hip knot 90 (90), apron 92 (92), coat 90 (90), fur 89 (85), lace shorts 89 (89), stockings 92 (92), boots 90 (88), sword 90 (90). The average is 90.05, for build t it was 89.35. Six of the twenty are at 89. The fringe of build t was worth less than 88 in the game.

**What still differs from the sheet.**

- Fur: the rim is calmer than on the sheet, and the shaded half is more violet, because the light of the game colours it.
- Long hair: from behind, the ends are straighter and harder than the curved ends of the sheet.
- Shoulder plates: the engraving is flatter. Belts: the gold clasps are closed plates, on the sheet they are openwork.
- Gloves: the fingers are shorter than on the sheet, and the guard begins a little lower.
- Fringe: when she looks straight at the steep game camera, its tips lie in a mild brown shade. This is the thrown shade of `Toon.shader` (`Under`), which lies on every upright surface of every hero from that camera, so it was left alone.

**Checks on build u3.** Under all 18 suns, with seven turns of the head and two cameras, the largest light area is 0.6 % of the hair. The coat check is ok, and the longest piece is 165 % to the right and 163 % to the left. `attacks 4` reports 0 WRONG, and `katana` with `SWORD=long` 0 WRONG in 50 runs, with the new sword poses. The brow card stands at least 1.01 mm in front of the skin in all 49 mixes. Run, Attack 2, thrown up and knocked down were drawn with the new poses from below and from the game camera, from both sides, every sixth frame from 2 to 56. The shorts are closed in all of them. In idle and run the eye on the side of the camera is free, except in the turn at the start of the run.

**Not checked.** Build u3 in Unity. Skills and ultimate in pictures. The frames between the drawn ones. The moving fur and bow with the wide outline, because the simulator draws no outline.
