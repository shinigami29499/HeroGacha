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
