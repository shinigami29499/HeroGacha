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
- Build q was refused, because the game camera looked into the neckline. The builds r to v followed.
- Build v was installed first. The lead asked for one more round on hair and face, and the builds w to za followed.
- Build hc is installed in `Assets/Solenne/` since the seventh round, build gi in the sixth, build gc in the fifth, build zf in the fourth and build za before it. The `.meta` files came with the merge in the third round.

## Third round: refused in Unity, her skirt opens over both legs

The branch `claude/model-152-solenne-in` was merged first (1.52, the swap of Nashira and Solenne, the `.meta` files).

**The fault is reproduced.** The new check `coat ... panel` in `Tools/sim/Coat.cs` plays nothing, a walk, a run, steps, a turn, a knock-down or a throw, waits two seconds, and then plays idle and both attacks, both ways: 42 sequences. With build za and the old code all 42 are wrong, just as in the film. In idle to the right the knee is covered 0 % of the time, and the shin as good as never.

**The cause is not what her legs did before.** The fault is there in the same way when nothing comes before. Two things in `Cloth.cs` work together:

- The panel wanted to hang where it is cut, while her right leg stands a step away from there.
- The leg pushed the front edge aside instead of ahead, because the hem is cut aslant and the push followed the direction of the cut.

**The change, for her skirt only** (`LayPanel`, `s.drapes`): the place where the panel wants to hang goes along with the right leg, and the leg pushes the panel ahead. With only one of the two parts, 10 to 12 of 12 sequences stay wrong. Besides that, the skirt turns with her hips in a spin, and it stretches by 15 % at most where her knees cross.

**A mistake on the way.** Since the swap the game knows her by the bone `Hair_knot0_0`, but the simulator still gave her `Ribbon_lily_0_0`. She stood in the stance of another hero there, and my first measurements and my first explanation (knees wide apart) were wrong. `Tools/sim/Unity.cs` is corrected, everything was measured again, and the check now stops when her body is not recognised.

| `coat ... panel`, least value of each group | Before: knee, shin | After: knee, shin | After, from the camera: knee, shin |
|---|---|---|---|
| Idle | 0 %, 0 % | 100 %, 100 % | 100 %, 96 % |
| Attack 1 | 0 %, 0 % | 100 %, 100 % | 100 %, 90 % |
| Attack 2 | 8 %, 4 % | 96 %, 90 % | 98 %, 97 % |

- After the change 0 of 42 are wrong, at 60 and at 30 pictures a second. The limits are 90 % for the knee and 80 % for the shin.
- The number from the camera leaves out the pictures in which the camera looks in at her open side. There one sees the right shin through the opening, as in the left view of the sheet. I added this rule after one sequence failed for that reason alone.
- The front edge lies at least 7 cm to the left of the right leg in idle and in Attack 1. In the spin of Attack 2 it crosses over for moments (up to 11 cm to the other side).
- `coat` for Reinhart and Lin gives exactly the same lines as before. `coat` for Solenne: the same 5 of 12 runs are wrong as before, the four falls and Attack 2 to the right, where the skirt sinks 1.8 cm into a leg for a moment.
- `night` is as before (43 wrong, 23 with `BUILD=2`), `attacks 4` has nothing wrong, `Tools/compile.sh` reports no error.
- Pictures in her own stance: `za-film3.png` in the work folder. They were made just before the two lower rows of the panel became 2 cm wider.
- Not checked: Unity itself.

**The dark stripe while she lies.** `WrapLegs` left a fifth of the opening free on purpose. Now the front edge lies over the other one, 8 mm further out. `coat` measures it: the opening stood 7 to 12 cm wide in the six falls, now it is shut or at most 1 cm wide at one row. The sleeves, the depth in the legs and the stretch in the falls are as before. No picture of it has been made yet, because Blender has to wait for 1.53.

## Fourth round: build zf

What changed:

- **Side lock.** Its point lies 1.7 cm further back and .8 cm higher, against the cheek. Looked at from four sides in her idle, with the head bent.
- **Skin of the legs.** The painted shade on legs and feet is halved. In the preview the lit skin of legs and face is now nearly one tone (253, 234, 220 and 247, 232, 218). The shadow of the game itself still falls on the legs and not on the face.
- **Front braids.** In idle the left braid ran through her raised shoulder, in build za as well, and nobody had noticed it. Both braids now hang up to 2.8 cm further forward and lie before the shoulder. Each tail is a short fan of three points.
- **Hair from the front.** One more open curl beside each upper arm, and the pink begins a little higher on the outside.
- **Pendant and straps.** The pendant is one small lily in the place of five balls, which the outline had turned black. The straps are thinner and darker.
- **Sandals.** The upper crossings run straight when seen from the front. On a round leg that makes them rounder from the side than on the sheet. The front strap of the foot reaches the sole.
- **Lashes.** The lid ends in one tapered stroke in the place of a fork, and it is thin towards the nose. The eye pictures of six other heroes, painted with the old and the new script, are the same.
- **Long hair while she gets up (`Sway.cs`).** Cause: while a hero lies, the long strands forget their cut and their place behind her and lie on the floor. When she rises, they start from there with little damping and are thrown forward with her body. The push that keeps hair behind the trunk does not stop that swing in time; this last part is read from the code, not measured on its own. From lying until one second after it, her strands now lose speed faster and bend less. It asks for the bone `Hair_knot0_0`, as `NightHands.cs` does, so it counts for Solenne alone. New check: `bash Tools/sim/run.sh coat <body> mane`.

A trap: the preview and the build take the eye pictures from `Assets/Solenne`, not from the output folder. Paint new eyes there first, or the preview shows the old ones.

### Scores of build zf, by eye against the sheet

| Piece | Score | Build za | What is still different |
|---|---|---|---|
| Face, eyes, smile | 89 | 88 | The nose is flatter than drawn in profile. |
| Fringe and side locks | 90 | 89 | The outlines between the locks are thicker than drawn. |
| Crown, crown braid, knot | 90 | 90 | The strands are fainter than on the sheet. |
| Front braids | 90 | 88 | They lie before the shoulder from the left side too, where the sheet shows none. |
| Long hair from behind | 88 | 88 | Not touched. |
| Long hair from the side | 87 | 87 | Not touched: the lowest third is crowded. |
| Long hair from the front | 87 | 86 | The ends beside the upper arms are short and blunt, where the sheet has long soft waves. |
| Flower | 91 | 91 | From the front it turns further to the side. |
| Choker, straps, pendant, rosettes | 89 | 87 | The engraving of the choker is faint. |
| Top of the dress | 87 | 87 | Not touched. |
| Belt | 92 | 92 | The engraving is simpler. |
| Skirt | 87 | 87 | Not touched. |
| Sleeves | 86 | 86 | They are not transparent. |
| Bands on arms, wrists and thigh | 90 | 90 | No clear difference. |
| Sandals | 88 | 86 | From the side the upper crossings are rounder than drawn, and the ankle band slopes. |
| Legs and feet | 91 | 90 | No clear difference. |

The average is 88.9, after 88.3. The goal of 90 is not reached. What holds it back most are sleeves, skirt, top and the long hair from the side.

Numbers: 154,308 triangles grown, 84,512 in the fight, no open edges, 511 bones. The outlines cover each other by .90 from the front, .88 from the left, .88 from the right and .90 from behind.

### Checks with build zf, without Unity

- Long hair before her chest, counted over 65 pictures of getting up: "knocked down" 0 points (157 with the old code), "thrown away" 4 points in 2 pictures (119 in 20 pictures).
- `panel`: no fault at 60 and at 30 pictures a second. `coat`: Reinhart and Lin exactly as before. Solenne has the same 5 wrong runs as build za: the four falls and Attack 2 to the right.
- `night`: 43 of 54 runs wrong, and 23 with `BUILD=2`, as before. `attacks 4`: nothing wrong. `Tools/compile.sh` reports no error.
- **Still open:** in the falls the leg comes up to 8 cm through the skirt, and while she gets up a patch of skin shows through it at the back of the thigh for a moment. That belongs to `Cloth.cs`, which was not to be touched in this round.
- Not checked: the game itself, her colours in the light of the game, and the grown model in the menus.

## Fifth round: build gc

The branch `claude/model-152-solenne-in` was merged first. The film of build zf in Unity showed two things that the pictures of the fourth round had missed, and they came first.

- **Side lock.** In idle and in the attacks the lock on the far side of her head stood out past her face like a dark blade. There were two causes. The whole lock lay too far forward, and the breath of wind in `Sway.cs` swung it up to 3 cm further. The lock now lies at the temple, and for her alone it is held firmly (2 cm back and 1.3 cm forward at most). From the camera of the game the far lock is hidden behind her cheek in all eight pictures looked at: idle at two moments and Attack 1 at two moments, both ways. My pictures of the fourth round had been taken at a moment when the lock happened to hang back.
- **Sleeves.** The warm tone of the arm shows through the upper part, a few long folds are drawn, the edge falls in broad waves and ends in a long point. Her upper arm also came through the cloth as a pale spot in idle. `Cloth.cs` now knows the upper arm, for her sleeves alone.
- **Long hair.** Eleven broad locks that run to a point hang behind her in the place of fourteen of one width. Their ends lie at different depths, so that single curls can be seen from the side. The curls beside her upper arms are broader and longer, and their pink shows above the sleeve.
- **Skirt and top.** Three broad folds run down from the hip in the place of many even stripes, the turned corner at the hem has a clear line, and long gathers run from both brooches to the middle. The neckline is as closed as before.
- **The falls (`WrapLegs` in `Cloth.cs`).** The laid skirt now goes round each leg, each bent knee and the middle between two falls of cloth, also on the way into the fall and out of it. Where the way round a bent hip is longer than the cut, every piece of a fall gives a part of it.
- **Front panel.** It lies 1.2 cm closer to her bent left thigh. The bump is smaller, but not gone.
- **Hair and skirt.** At the end of Attack 1 the tips of her long hair came through the skirt. Her hair is now kept behind her hips more firmly, except while she falls, lies or gets up.

**Not done: a warmer shadow on her skin.** The colour of the shadow is set in `Assets/Editor/Vrm.cs` (`_Shade`, for skin .74, .58, .66), which is not part of this task. Lin has an entry of her own there (.90, .77, .71), and the same one for Solenne would do what was asked. Her own pictures cannot do it, because the lit skin is nearly white already.

### Scores of build gc, by eye against the sheet

| Piece | Score | Build zf | What is still different |
|---|---|---|---|
| Face, eyes, smile | 89 | 89 | The nose is flatter than drawn in profile. |
| Fringe and side locks | 91 | 90 | The outlines between the locks are thicker than drawn. |
| Crown, crown braid, knot | 90 | 90 | The strands are fainter than on the sheet. |
| Front braids | 90 | 90 | They lie before the shoulder from the left side too, where the sheet shows none. |
| Long hair from behind | 90 | 88 | The tips are a little thinner than drawn. |
| Long hair from the side | 89 | 87 | The curls lie closer together than on the sheet, and the outlines between them are dark. |
| Long hair from the front | 88 | 87 | The curls beside the arms are still shorter than the long waves of the sheet. |
| Flower | 91 | 91 | From the front it turns further to the side. |
| Choker, straps, pendant, rosettes | 89 | 89 | The engraving of the choker is faint. |
| Top of the dress | 88 | 87 | The gathers are thinner than drawn. |
| Belt | 92 | 92 | The engraving is simpler. |
| Skirt | 88 | 87 | The turned corner is only painted. |
| Sleeves | 89 | 86 | The cloth is not really transparent, and in idle the end over the forearm still has two corners. |
| Bands on arms, wrists and thigh | 90 | 90 | No clear difference. |
| Sandals | 88 | 88 | From the side the upper crossings are rounder than drawn. |
| Legs and feet | 91 | 91 | No clear difference. |

The average is 89.6, after 88.9. The goal of 90 is still just missed.

Numbers: 153,828 triangles grown, 84,512 in the fight, no open edges, 511 bones. The outlines cover each other by .89 from the front, .88 from the left, .88 from the right and .89 from behind.

### Checks with build gc, without Unity

- New check `bash Tools/sim/run.sh coat <body> falls`: three falls, both ways, 300 pictures each. No point of the skirt lies inside a leg any more (up to 8.3 cm before). Skin of a thigh that the camera could see: 7 places in 1,800 pictures, one at a time, for one or two pictures. In the pictures drawn of the falls no skin of the thigh can be seen.
- The price: where her hip or knee is bent sharply, a piece of the skirt stretches to three and a half times its length for a moment (a quarter longer before). It moves about as fast between two pictures as before.
- `panel`: no fault at 60 and at 30 pictures a second. `coat`: Reinhart and Lin exactly as before.
- `coat` for Solenne: 6 of 12 runs are wrong, after 5. None of them is wrong because of the skirt. All of them are the sleeves: in the falls a sleeve reaches up to 7.4 cm into the trunk (9.2 before), in Attack 2 to the right 3.2 cm (2.1 before), and in Attack 2 to the left 2.2 cm into the upper arm, which was not measured before.
- `mane`: 0 points and 4 points, as before. `night`: 43 and 23 wrong, as before. `attacks 4`: nothing wrong. `Tools/compile.sh` reports no error.
- The check `coat` now measures the cloth that is shown. Before, it measured the free cloth under it, which differs while she goes into a fall and comes out of it.
- **Still open:** while she gets up, toes and the edge of a sole come through the front of the skirt just above the hem.
- Not checked: the game itself.

## Sixth round: build gi

The branch `claude/model-152-solenne-in` was merged first. The tint and the shade of her white cloth in `Vrm.cs` stay with the lead.

- **The outline of the game was the real cause of several faults.** The hint came from the builder of Amarante. The pass `Outline` in `Toon.shader` pushes the back faces out along the normals, about a centimetre wide in a fight. Where a piece is only millimetres thick and its back looks outwards too, the outline of the back comes through the front. For Solenne this is proven by her own picture from Unity (`e3.jpg`): her white flower stands there dark purple. My pictures had a thin outline and hid it. `posed.py` in the work folder can now draw the outline with the normals of the model and the width of the game (`LINE=.010`, script `line.sh`), and with it build gc's faults appear.
- **What follows from it.** The two sides of a sleeve look away from each other (`sleeve_light` in `Tools/solenne_shape.py`), without the folds, so that the cloth is not dark and bright in turns. The backs of the petals look back. Towards their points the curls lose their outline, which had made thick claws of them. The pendant, the straps, the rosettes and the light hair inside keep their outline behind them (`hair_light` in `Tools/make_solenne.py`). A build in between, gg, had one common normal for both sides of the sleeve. It looked good with the thin outline and would have been nearly black in the game, so it was never installed.
- **Sleeves, the paint.** The inner side is only a little darker than the outer one.
- **Sleeves, the shape.** The edge has nine waves for nine falls of cloth, where it had seven, which bent the folds unevenly. The flap over the forearm in idle is one curve that falls from the front to the back.
- **Sleeves, in the body.** The arm and the trunk now have the last word over the thin cloth (`Cloth.cs`, for her sleeves alone). A piece of her sleeve also turns about its own length with its neighbours (`Facing`), so that the folds do not crumple.
- **Getting up.** In a fall the skirt now sinks in between her knees, falls in folds and its hem follows a little later. `Cloth.cs` knows her feet, for her alone, and keeps them under the cloth down to the real hem, which reaches almost a piece further than the last bone. This also holds while she stands.
- **Hair.** The pink ends are thinner and run in a soft S that points down. One new curl on each side goes down to the elbow, and the three curls beside each arm are broad enough to be seen outside the sleeve, with their pink. One flick that showed as a small dark hook from the side is gone.
- **Front panel.** It lies almost directly on her bent left thigh, its front edge is painted darker where it turns away, and the three long folds on it are stronger.
- **Top.** The gathers are broader and a little stronger. The neckline is as closed as before.

### Scores of build gi, by eye against the sheet

| Piece | Score | Build gc | What is still different |
|---|---|---|---|
| Face, eyes, smile | 89 | 89 | The nose is flatter than drawn in profile. |
| Fringe and side locks | 91 | 91 | The outlines between the locks are thicker than drawn. |
| Crown, crown braid, knot | 90 | 90 | The strands are fainter than on the sheet. |
| Front braids | 90 | 90 | They lie before the shoulder from the left side too, where the sheet shows none. |
| Long hair from behind | 90 | 90 | The middle of the back is smoother than drawn. |
| Long hair from the side | 90 | 89 | The outlines between the curls are dark, and one small hook beside the arm is left. |
| Long hair from the front | 89 | 88 | Two curls with pink stand beside each arm; the sheet shows more of them, and wider open. |
| Flower | 91 | 91 | From the front it turns further to the side. In the game it was dark purple with build gc. |
| Choker, straps, pendant, rosettes | 89 | 89 | The engraving of the choker is faint. |
| Top of the dress | 89 | 88 | The folds are drawn, not modelled. |
| Belt | 92 | 92 | The engraving is simpler. |
| Skirt | 90 | 88 | The turned corner at the hem is only painted. |
| Sleeves | 90 | 89 | The cloth is not really transparent, and in flight a few small dark patches of outline are left. |
| Bands on arms, wrists and thigh | 90 | 90 | No clear difference. |
| Sandals | 88 | 88 | Not touched: from the side the upper crossings are rounder than drawn. |
| Legs and feet | 91 | 91 | No clear difference. |

The average is 89.9, after 89.6. The goal of 90 is missed by a little. The scores of build gc were given without the wide outline, so in the game it was worse than its number.

Numbers: 154,980 triangles grown, 85,408 in the fight, no open edges, 511 bones. The outlines cover each other by 0.884, 0.882, 0.883 and 0.893 (front, left, right, back).

### Checks with build gi, without Unity

- **Sleeves:** in Attack 2 to the right at most 0.8 cm into the trunk (build gc 3.2, build za 2.1). In the knock-down 5.9 cm for a few pictures (build gc 7.4, build za 9.2).
- **Skirt:** at most 2.0 cm in a leg (Attack 2 to the right), and no foot in the cloth in any move. In the falls no point of the skirt is in a leg, but a stretch of cloth between two points still cuts into a thigh in five pictures, up to 5.8 cm.
- `coat`: 2 of 12 wrong, both the knock-down (build gc 6 of 12).
- `panel`: no fault at 60 and at 30 pictures a second. Reinhart and Lin in `coat` are exactly as before. `night`: 43 and 23 wrong, as before. `attacks 4`: nothing wrong. `Tools/compile.sh` reports no error.
- The check `coat` now also measures her feet. Pictures with the wide outline were looked at in idle and Attack 1 to both sides, in the run to the left, and in Attack 2, the knock-down and the throw up to the right.
- **Still open:** in the knock-down a sleeve passes through the trunk and the arm for a few pictures. Where a hip or knee is bent sharply, a piece of the skirt still stretches to three and a half times its length for a moment.
- Not checked: the game itself. The outline and the light have to be seen in Unity, because the pictures here only copy its look.

## Seventh round: build hc

The film of build gi showed two faults: the inner hair beside her arms was a flat brown slab, and the sleeves turned grey and metallic in flight. The branch `claude/model-152-solenne-in` with version 1.54 was merged first.

**How the causes were found.** `look.py` in the work folder is a copy of the whole look of the game in Python: the hard step between light and shade, the depth shadow (`Under`), the lines at depth edges, the bright edges, the outline, and the 18 lights of `Weather.cs` and `Scenery.cs`. `buffers.py` gives it the pictures. Each part can be switched off alone. It showed both faults of build gi as in the film, only a little lighter. It leaves out the lamps, the bloom, the haze and the shadows of other things.

- **The brown hair.** The paint was right: its peach is the colour of the sheet. The hair lies behind other hair, so it is nearly always in the shade, where the shade colour of the orange hair (.74, .60, .60) turns a pale peach into brown. Dark outlines between the strands did the rest.
- **The metallic sleeves.** The cause was not the paint either. Light and shade have a hard edge, and the folds of flying cloth cross it again and again. The shade colour of the dress is right for its large areas but far too dark for such small patches.
- **The cure.** The sleeves and the inner hair have materials of their own, `N00_Solenne_VEIL_CLOTH` and `N00_Solenne_INNER_HAIR`. In `Assets/Editor/Vrm.cs` they have a light shade colour and a thinner line. Only terms that name `_Solenne_VEIL_` and `_Solenne_INNER_` were added, so no other hero changes. `hero_base.py` can now take more materials from a builder (`OWN_KINDS`); without that word it works as before. `Assets/Solenne/materials.txt` names the two new materials and has to go along with the model.
- **The slab** ends behind her shoulder now. In front of it hang seven loose curls on each side, which swing out and in and end at different heights.
- **Sandals.** The crossed straps lie in front of their own outline, which had made the legs look dark brown in the film. From the side the upper crossing comes to more of a point. In front its lines are a little more bent for it.
- **Choker.** It is painted a little brighter.

### Scores of build hc, by eye against the sheet

| Piece | Score | Build gi | What is still different |
|---|---|---|---|
| Face, eyes, smile | 89 | 89 | Not touched. The nose is flatter than drawn in profile. |
| Fringe and side locks | 91 | 91 | The outlines between the locks are thicker than drawn. |
| Crown, crown braid, knot | 90 | 90 | The strands are fainter than on the sheet. |
| Front braids | 90 | 90 | They lie before the shoulder from the left side too, where the sheet shows none. |
| Long hair from behind | 90 | 90 | The middle of the back is smoother than drawn. |
| Long hair from the side | 90 | 90 | The outlines between the orange curls are dark. |
| Long hair from the front | 90 | 89 | The sheet shows more pink beside the arms. |
| Flower | 91 | 91 | From the front it turns further to the side. |
| Choker, straps, pendant, rosettes | 89 | 89 | The engraving of the choker is faint. |
| Top of the dress | 89 | 89 | Not touched. The folds are drawn, not modelled. |
| Belt | 92 | 92 | The engraving is simpler. |
| Skirt | 90 | 90 | The turned corner at the hem is only painted. |
| Sleeves | 91 | 90 | The cloth is not really transparent. |
| Bands on arms, wrists and thigh | 90 | 90 | No clear difference. |
| Sandals | 89 | 88 | From the side the upper crossing is still rounder than drawn. |
| Legs and feet | 91 | 91 | No clear difference. |

The average is 90.1, after 89.9. With the faults seen in the film, build gi was worth less than its number.

Numbers: 156,772 triangles grown, 86,720 in the fight, no open edges, 511 bones. The outlines cover each other by 0.887, 0.882, 0.883 and 0.896 (front, left, right, back).

### Checks with build hc, without Unity

- All results are the same as with build gi: `coat` 2 of 12 wrong (both the knock-down), `panel` no fault at 60 and 30 pictures a second, Reinhart and Lin exactly as before, `night` 43 and 23 wrong as before, `attacks 4` nothing wrong. `Tools/compile.sh` reports no error, in the editor code too.
- The look was checked with the outline of the game: idle to the left and Attack 2 to the right under all 18 lights (with the build just before, ha, in the same colours), and with build hc idle, Attack 2 and the throw up to both sides and the run to the left in cloud, in full sun and at night.
- **Still open:** in the knock-down a sleeve passes 5.9 cm through the trunk for a few pictures. In the falls the skirt cuts into a thigh in five pictures and stretches to three and a half times its length for a moment.
- Not checked: the game itself. The two new materials are made when Unity imports the model again and the heroes are set up.

## What changed from build v to build za

- **Crown.** The even lines and the two dark smudges beside the parting are gone. The parting is clear, and on each side three broad strands of unequal width curve from it towards the braid, only a little darker than the rest.
- **Fringe and side locks.** Two soft bows run from the parting over the fringe. The side lock ends in three points of clearly different length, the longest at the jaw, and the cheek stays free.
- **Long hair.** From the side the main body grows narrower towards the waist, and separate curls leave it and end at different heights. From behind there are 14 strands in the place of 18, and those in the middle are broader. The thin strands from the crown braid bend smoothly, the small hook on her left side is gone, and flicked ends stand out beside the arms.
- **Eyes.** The whites are narrower and the line of the upper lashes is lighter.
- **Choker.** It is higher and carries the engraving of the belt.
- **Opening of the skirt (not asked for).** In idle and in the attacks the bent front leg spread the opening up to her hip, in build v as well. In `Assets/Game/Cloth.cs`, `Swing` now draws the two front edges together in the two upper rows. It asks for `drapes`, so it counts for Solenne's skirt alone. Her hip is covered now.
- `Tools/sim/run.sh` does not build by itself. After a change in `Assets/Game` it needs `run.sh build` first, or it shows the old code.

## Older: scores of build za, by eye against the sheet

| Piece | Score | What is still different |
|---|---|---|
| Face, eyes, smile | 88 | In profile the lashes stand as two small dark tufts, and the nose is flatter than drawn. |
| Fringe and side locks | 89 | The outlines between the locks are thicker than drawn, and the outer pieces are rounder. |
| Crown, crown braid, knot | 90 | The strands are fainter than on the sheet. |
| Front braids | 88 | They lie before the shoulder from the left side too, where the sheet shows none. |
| Long hair from behind | 88 | The strands begin lower than on the sheet, and the pink is darker in the shade. |
| Long hair from the side | 87 | The curls are separate, but the lowest third is still crowded, because the thick outline of the game darkens the gaps. |
| Long hair from the front | 86 | It is still a little thinner beside the upper arms, and less pink can be seen there. |
| Flower | 91 | From the front it turns further to the side. |
| Choker, straps, pendant, rosettes | 87 | The engraving is faint, and the pendant is simpler. |
| Top of the dress | 87 | The V ends higher than on the sheet, on purpose. |
| Belt | 92 | The engraving is simpler. |
| Skirt | 87 | The top of the opening is closed, on purpose. The turned-over corner at the hem is only painted. |
| Sleeves | 86 | They are not transparent, because the shader cannot draw that. |
| Bands on arms, wrists and thigh | 90 | No clear difference. |
| Sandals | 86 | Not touched in this round: from the front the crossings are rounder than drawn. |
| Legs and feet | 90 | No clear difference. |

The average is 88.3. Build v had 87.6, and the goal of 90 is not reached.

Numbers of build za: 153,512 triangles grown, 83,972 in the fight, no open edges, 511 bones. The outlines cover each other by .90 from the front, .88 from the left, .88 from the right and .91 from behind.

## Older: checks with build za, without Unity, with the moves of Nashira

- Simulated pictures from the camera of the game: idle, run, both attacks and both falls, to both sides (`za-proof.png`, `za-idlerun.png`). In idle and run no single strand stands up like a horn. In Attack 2 the pink ends fly up behind her for a moment.
- The opening of the skirt before and after: `za-open.png` (upper row build v) and `za-open4.png`.
- `coat`: 7 of 12 runs are within the limits, as with build v. In Attack 2 to the right the skirt no longer sinks into the leg (2.4 cm before). For the closed opening the cloth stretches more for a moment: up to 50 % in Attack 2 and up to 79 % in "thrown up", where it was about 25 %.
- `night` was run with build z, which differs from za only in the painting of the crown: 23 of 54 runs wrong with `BUILD=2` and 43 without it, as before. `attacks 4`: the one known line is wrong. Both ran before the change in `Cloth.cs`, which does not touch hands or attacks.
- `Tools/compile.sh` reports no error.
- While she gets up after "thrown away", ends of the long hair pass through her chest for a moment.
- Not checked: the game itself, her colours in the light of the game, and the grown model in the menus.

## What changed from build q to build v

- **Neckline.** The edge lies on the skin and moves with the weights of the skin below it. The lowest point of the V is 3.6 cm higher than on the sheet. A closed layer of white cloth lies under both pieces of the top, and the skin below the edge is sunk behind it. The reddish shade and the painted line of the collarbone are gone.
- **Opening of the skirt.** In her stance the skirt swings aside and showed more of the hip than the sheet does. The white cloth under the skirt now closes the top of the opening, about 4 cm, in the resting pose too. This is a small, deliberate difference from the sheet.
- **Hair.** The fringe rises from the parting without the hard dark arch. Seen from above there are a parting and painted strands that run from it. The side hair begins under the crown braid and ends in five separate curls at different heights.
- **Sandals.** The straps run straight when seen from the side.
- **`Assets/Game/Cloth.cs`.** A sheet of cloth now has the mark `drapes`. Only Solenne gets it: her skirt has 22 chains and her sleeves have nine chains of five pieces, and the FBX files of the other heroes contain neither. Her sleeves hang down from a raised arm. In a fall `WrapLegs` lays the skirt round both legs in the place of `FitFallenRobe`.
- **`Tools/sim/Draw.cs`.** There is a new view `above` (68 degrees), and the option `keep` writes the positions of all points, so that Blender can draw a simulated pose with the look of the game.

## Older: scores of build v, by eye against the sheet

| Piece | Score | What is still different |
|---|---|---|
| Face, eyes, smile | 87 | Unchanged: the whites of the eyes reach further out, and the upper lashes are heavier. |
| Fringe and side locks | 88 | The hard arch is gone. The two soft dark bows of the sheet are only hinted at, and the outlines between the locks are thicker than drawn. |
| Crown, crown braid, knot | 88 | The parting is there. From above the painted strands lie too evenly, like the ribs of a pumpkin. |
| Front braids | 88 | They lie before the shoulder from the left side too, where the sheet shows none. |
| Long hair from behind | 87 | The ends are more even in length, and the pink is darker in the shade. |
| Long hair from the side | 84 | The curls are separate now, but they lie closer together than on the sheet. One small dark hook is left on her left side. |
| Long hair from the front | 85 | It is thinner beside the arms than on the sheet. |
| Flower | 91 | From the front it turns further to the side. |
| Choker, straps, pendant, rosettes | 86 | The pendant is simpler, and the straps show a light gap beside their outline. |
| Top of the dress | 87 | The V ends higher than on the sheet, on purpose. |
| Belt | 92 | The engraving is simpler. |
| Skirt | 87 | The top of the opening is closed with white cloth, on purpose. The turned-over corner at the hem is only painted. |
| Sleeves | 86 | They are not transparent, because the shader cannot draw that. |
| Bands on arms, wrists and thigh | 90 | No clear difference. |
| Sandals | 86 | Straight from the side. From the front the crossings are rounder, and the band at the ankle is wider. |
| Legs and feet | 90 | No clear difference. |

Numbers of build v: 156,228 triangles grown, 85,728 in the fight, no open edges, 511 bones. The outlines of the builds r to u cover each other by .90 from the front, .88 from the left, .88 from the right and .91 from behind.

## Older: checks with build v, without Unity, with the moves of Nashira

- The neckline was looked at in 18 simulated pictures from 44 and 68 degrees: idle, both attacks, run and both falls, to both sides (`v-proofchest.png` in the work folder). Below the edge only cloth can be seen in all of them. Whole figures are in `v-proofwhole.png`, and the opening of the skirt before and after is in `v-slit.png`.
- `coat`: 7 of 12 runs are within the limits, with build q it was 9. In the falls and in "thrown up" the skirt now stretches by 25 % in the place of 90 %, but it sinks up to 8.3 cm into the thick leg shapes of the check. The left or right sleeve sinks up to 9.2 cm into the trunk for a moment in a knock-down (6.7 cm with build q). Attack 2 to the right is as before: 2.4 cm.
- While she gets up, the tip of one foot comes through the hem, and now and then a spot of skin of a few pixels shows on the thigh.
- `night` (the hands) gives the same as with build q: 23 of 54 runs wrong with `BUILD=2` and 43 without it. That variable chooses the skills of Nashira.
- `attacks 4`: one line is wrong, and it is a rule of Nashira, not of the model. `braid` looks for the single braid of Lin and says nothing about Solenne.
- `Tools/compile.sh` reports no error.
- Not checked: the game itself, her colours in the light of the game, and the grown model in the menus.

## Older: scores of build q, by eye against the sheet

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

## Older: checks with build q, without Unity, with the moves of Nashira

- `coat`: 9 of 12 runs are within the limits. Three are not: in Attack 2 to the right the skirt sinks 2.4 cm into a leg at picture 82 (3.2 cm with build i), and in the two knock-downs a sleeve sinks 6.7 cm into the trunk at picture 15 and the skirt stretches by about 90 %. Build i had the same stretch, so the wider hem did not cause it.
- `skirt`: all 16 runs count as wrong, because this check counts every bare leg outside the cloth. It says nothing about a skirt that is open from the hip.
- `night` (the hands): 23 of 54 runs are wrong with her body and 38 with Nashira's own. Hands in the face, the usual fault with Nashira's body, do not occur with hers.
- `attacks 4`: one line is wrong, and it is a rule of Nashira (a star on full night stars weakens: 0), not of the model.
- `braid` finds no braid on her, because it looks for the single braid of Lin.
- Pictures in `simq/` of the work folder: idle, run, both attacks, knocked down, thrown away. Hair, skirt and sleeves swing. In falls the skirt swells like a bell, and in idle a sleeve stands off while the arm is raised. Both come from `Cloth.cs`.
- `Tools/compile.sh` reports no error.
- Not checked: the game itself, her colours in the light of the game, and the grown model in the menus.
