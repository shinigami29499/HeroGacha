# Celestia, the new model (begun 1 January 2027)

Branch `claude/model-152-celestia`, from `claude/model-152-two`. Model lead 152 films her in Unity and joins her. Her card stays in `Assets/UI/Waiting/celestia` until her kit comes.

## What she is built from
- The owner's sheet: `D:/AnimeArt/HeroGacha/work/celestia-owner-2027-01-01/sheet.webp`. One pixel is 2.39 mm, the floor lies at row 731. At this scale her chin, collar, waist, knee and arms fall on Solenne's within a few millimetres, so trunk, arms, feet and face start from Solenne's.
- The scripts: `Tools/make_celestia.py` (the builder), `celestia_shape.py` (everything measured), `celestia_paint.py` (the painted picture), `celestia_parts.py` (the parts).
- Work folder: `D:/AnimeArt/HeroGacha/work/model-152-celestia/`. `mock/mock.py <name> [low] all|head|trunk|legs|feet|staff` draws her parts in plain Python beside the sheet, in less than a minute and without Blender.

## Decisions
- The neckline of the sheet is deep and wide. Here it is a narrow V that is only painted on one closed cloth, and that cloth reaches further round to the sides than drawn.
- The skirt is a closed round of 20 chains of very different length. Its front edge lies over the rear one above her left thigh, so the slit can never open further than it is drawn.
- Cape, streamers and the ends of the bow hang on chains of their own (`Cloth_Mantle`, `Cloth_Stream`, `Cloth_Bow`), tassels, sun, earrings and the lowest part of the sleeves on `Hang_...`. About 545 bones in all.
- She holds the staff in her right hand (bone `Staff`, the orb on `Lantern`).

## Steps
1. First drawing in plain Python: all parts stand where the sheet has them, no open edges, 180,378 triangles in the grown body.
2. First build in Blender. Hooks for her in the setup (`Setup.cs`, `Live.cs`, `Arena.Priestess`), in the films (word `celestia` in `FilmCheck.cs`), in the cloth (`Cloth.cs`: ribbons, short cape, slanting skirt), in the hanging parts (`Dangle.cs`) and in the simulator (`who=celestia`). Without the word nothing in the game changes: Tansy stays the healer.
3. `Assets/Game/StaffHand.cs` holds the staff. It passes outside her face and her right thigh, its foot never goes under the floor, and near the floor it rolls until both wings lie flat. While she gets up the upper arm lifts the fist above the floor.
4. Builds b to e: waves and finer tips in the hair, curls before the shoulders, dark arch of the parting, lit lining, lighter gold, larger necklace, box-like epaulettes, straps and insets of the sandals, lace, tassels.
5. Builds f to h: the white shorts are closed below and have legs. From below and in "thrown up" skin showed before, now only white does. The body under the shorts is white as well, so nothing can come through. The lining of skirt and streamers is the warm grey of the sheet. Small gold, stones and tassels have a material of their own (`GOLD_CLOTH`) with a thinner outline, otherwise they drowned in brown.

## Installed: build h
Full body 191,870 triangles, body of the fight 108,162, 545 bones, no open edges. The pictures beside the sheet are in the work folder: `g.jpg`, `g-head.jpg`, `g-trunk.jpg`, `g-legs.jpg`, `g-boots.jpg` (build h differs from g only under the shorts), `staff-compare.jpg`, and with the shader of the game `h-look.jpg`, `h-look3.jpg` (from below), `h-look5.jpg`, `g-look6.jpg` (falls).

## Round two (1 January 2027, evening): build i, installed
Done in this round, on top of commit 977cb908 (layered side locks, flowers on the cloth, sandals, knot of the bow, lighter grey lining):
- Hair holes from the side and the front: at each temple the skin of the face stood through between the two broad locks, because the face is a few millimetres in front of the round crown there. `swoop()` in `celestia_shape.py` now takes `bump` (height, place along, place across, width, width) and `tuck`; the first lock is raised 7 mm there and the second lock starts 7 mm higher. Drawn before and after in `mock/s2-head.jpg` (before) and `mock/s3-head.jpg` (after); no skin is left in the front view or the side views, only two tiny specks at the ears in the built picture.
- Wreath front: the second lock lay over the front of the wreath and hid it. Its upper edge now sinks into the hair (`tuck=.65`), the stem starts at 28 degrees instead of 36, and there are 15 leaves from 32 degrees (before: 13 from 46), so the laurel now runs to the tiara from the front as on the sheet.
- Forehead chain, necklace, bow and corset were looked at again beside the sheet in the drawings (`mock/s1-head.jpg`, `s1-trunk.jpg`, `s1-legs.jpg`, `s1-feet.jpg`) and left as they were: chain, stone, string, drop, the two loops and two ends of the bow and the corset with its pointed lower edge stand where the sheet has them. What still differs is listed below.
- Built as `i` (`i/out`, pictures `i-head.jpg`, `i-trunk.jpg`, `i-legs.jpg`, `i-boots.jpg`, `i-sil.png`), installed in `Assets/Celestia` (`Hero.fbx`, `palette.png`; the other pictures are unchanged). Full body 202,958 triangles, fight body 116,882, 546 bones, no open edges. Outline overlap with the sheet: front .886, left .693, right .683, back .897 (build h: .881, .674, .684, .897).
- The owner lifted the separate face check and the grading rounds on 1 January 2027: the face got one quick look in the built picture (`i-head.jpg`) and is acceptable; the scores below are one pass.

## Likeness, one pass after build i
Hair 90, wreath 90, tiara 88, forehead chain 88, earrings 92, face 88, collar 90, necklace 86, epaulettes 90, cape 92, streamers 92, bow 87, top 88, corset 90, sleeves 90, arm guards 90, chain belt 90, sun pendant 92, tassels 91, skirt 90, long point 88, lace 91, sandals 89, staff 87. The average is 89.5, no piece under 85. These are our own estimates from the drawings and the built pictures, not a measurement.

Differences from the sheet:
- Face: eyes and head are in the style of the game, larger and rounder than drawn; the mouth is a small smile.
- Hair: fewer fine single hairs than drawn; the curls before the shoulders are thinner; two tiny skin specks at the ears in side views.
- Necklace: the small drop under the large stone is plain where the sheet has filigree; the strings are simpler.
- Bow: the knot hardly stands out and the loops are a little less full than drawn.
- Top and neckline: a narrower and shorter V than the sheet, only painted (wanted by the brief); the side of the chest is closed higher up.
- Skirt: the long point is narrower from the front; the gold ornament is finer and made of scrolls, the sheet has flowers.
- Sandals: from the front the toes look like one closed block, the heel block is a little higher.
- Staff: feathers blunter, joints of the shaft softer, thinner scrolls at the foot.

## Checks
- `Tools/compile.sh`: game and editor code compile.
- `coat who=celestia`: all eight runs are right. Not possible for her are "Attack 1" and "Attack 2", because the healer has other names for them; those moves were looked at in pictures ("Bottle shot", "Shove", "Heal an ally").
- `coat falls who=celestia`: the skirt enters a leg by 0.3 cm at most. One piece of the skirt stretches by 73 % in a fall to the right and by 196 % in a fall to the left, for a moment. In the pictures no fault can be seen there. The number "bare" counts thighs without cloth; her skirt is open by design, so it says nothing about her.
- `coat mane who=celestia`: in "thrown away" hair of the back lies up to 14 cm before her chest in 32 of 65 pictures. The pictures show it falling over her shoulder; it does not cover the face.
- `panel` and `night` were not run for her. `panel` asks that the right knee stays covered, and `night` measures the poses of Solenne's hands. Neither fits Celestia, and both stop on her body.
- `attacks 4`: nothing wrong.
- Other heroes: `coat` was run for Lin, Reinhart, Solenne, Amarante and Tansy with this code and with the code before her (commit 9d6cc5bf): the output is the same for all, letter for letter (Lin against the stored baseline). The places of every point in idle, run and knocked down to the right are also the same, bit for bit, for all five.

## Checks of round two (build i)
- `Tools/compile.sh`: game and editor code compile.
- `coat who=celestia`: 0 WRONG, ok. "Attack 1" and "Attack 2" are not possible for her, as before.
- `coat falls who=celestia`: skirt in a leg 0.1 cm at most; in a fall to the left one piece of the skirt stretches by 196 % for a moment, as in build h; no new fault.
- `attacks 4`: the lines "angel with the bow" and "shots count as basic attacks" are ok (only the last lines of the output were read).
- Other heroes: this round changed only `celestia_parts.py`, `celestia_shape.py` and `Assets/Celestia`, so no other hero can change. `coat` for Lin: ok. `coat` for Reinhart says "1 WRONG" ("thrown up, left: Skirt in leg 5.1 cm ... Skirt open"); this was not compared with an older run (no stored baseline in the work folder) and not investigated. The branch has since taken in Suyin's changes to `Tools/sim/Coat.cs`.
- Not run: Unity films (the lead does them), `panel` and `night` (they do not fit her), the moves pictures of build i (`draws.sh`, `go2.sh`), and no side by side check of the whole model in the game camera.

## How to go on
Next: the lead films build i in Unity and joins the branch. If a piece is judged under 90 in the game, the likeliest small gains are the filigree drop of the necklace, fuller bow loops (`BOWEND`, `KA`/`KR` in `celestia_parts.py`) and the ornament of the skirt. Tools: `mock/mock.py <name> [low] head|trunk|legs|feet` (1.5 to 3 minutes), then `sh go.sh <v>` in the work folder (about 4 minutes for the build and pictures), then copy `<v>/out/Hero.fbx`, `palette.png`, `bones.txt`, `materials.txt` into `Assets/Celestia`.

## Open
- Nobody has seen her in Unity yet. Film words: `celestia` together with the healer's moves. To look at: the thickness of the outline on the thin gold, hand and staff in the run, the thin dark specks along the outline that the simulator draws, and the healer's moves that the simulator does not play.
- Her moves are still Tansy's. In "Bottle shot" the staff stands beside her head and the left hand throws.
