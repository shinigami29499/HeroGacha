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

## Likeness, judged piece by piece
Hair 88, wreath 90, tiara 88, forehead chain 86, earrings 92, face 88, collar 90, necklace 84, epaulettes 90, cape 92, streamers 92, bow 86, top 88, corset 91, sleeves 90, arm guards 90, chain belt 90, sun pendant 92, tassels 91, skirt 90, long point 88, lace 91, sandals 86, staff 87. The average is 89.2, so she is just short of the 90 that the rules ask for.

Differences from the sheet:
- Wanted by the brief: the neckline is a narrower and shorter V and only painted; the side of the chest is closed higher up; the white cloth is solid.
- Face: eyes and head are in the style of the game, larger and rounder than drawn. The mouth is a little smile.
- Hair: seen from the side, the front edge falls straight behind the earring and hides less of it than drawn; fewer fine single hairs; the curls before the shoulders are thinner.
- Necklace: the small drop under the large stone is plain where the sheet has filigree; the strings are simpler.
- Bow: the knot hardly stands out, and the loops are less full.
- Skirt: the long point is narrower from the front than drawn. The gold ornament on cloth is finer and made of scrolls, the sheet has flowers.
- Sandals: from the front the toes look like one closed block, and the heel block is a little higher.
- Staff: feathers are blunter, the joints of the shaft are softer, the ornament at the foot has thinner scrolls.

## Checks
- `Tools/compile.sh`: game and editor code compile.
- `coat who=celestia`: all eight runs are right. Not possible for her are "Attack 1" and "Attack 2", because the healer has other names for them; those moves were looked at in pictures ("Bottle shot", "Shove", "Heal an ally").
- `coat falls who=celestia`: the skirt enters a leg by 0.3 cm at most. One piece of the skirt stretches by 73 % in a fall to the right and by 196 % in a fall to the left, for a moment. In the pictures no fault can be seen there. The number "bare" counts thighs without cloth; her skirt is open by design, so it says nothing about her.
- `coat mane who=celestia`: in "thrown away" hair of the back lies up to 14 cm before her chest in 32 of 65 pictures. The pictures show it falling over her shoulder; it does not cover the face.
- `panel` and `night` were not run for her. `panel` asks that the right knee stays covered, and `night` measures the poses of Solenne's hands. Neither fits Celestia, and both stop on her body.
- `attacks 4`: nothing wrong.
- Other heroes: `coat` was run for Lin, Reinhart, Solenne, Amarante and Tansy with this code and with the code before her (commit 9d6cc5bf): the output is the same for all, letter for letter (Lin against the stored baseline). The places of every point in idle, run and knocked down to the right are also the same, bit for bit, for all five.

## Open
- Nobody has seen her in Unity yet. Film words: `celestia` together with the healer's moves. To look at: the thickness of the outline on the thin gold, hand and staff in the run, the thin dark specks along the outline that the simulator draws, and the healer's moves that the simulator does not play.
- Her moves are still Tansy's. In "Bottle shot" the staff stands beside her head and the left hand throws.
