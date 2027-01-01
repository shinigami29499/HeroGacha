# Model 152: Anselm, "The White Rampart"

**Task:** Build the knight Anselm from the owner's sheet (`D:/AnimeArt/HeroGacha/work/knight-owner-2027-01-01/`), with his own spear and sheathed sword, and install him in `Assets/Anselm`.
**Held by:** builder worker (Sonnet 5.5) for the Model lead. Branch `claude/model-152-anselm`, made from `origin/claude/model-152-suyin-in`.
**Status:** Built and installed (build e). Relaxed face check (owner, 1 January 2027): one look, acceptable is enough. Not seen in Unity.
**Plan:** Builder on the Reinhart and Celestia pattern, the hero hooks in the game, the simulator checks, this log.
**Result:** 440 bones, 81,834 triangles in the full body and 45,354 in the fight body, no open edges. Average likeness about 84 by my own reading of the pictures, so under the aim of 90, and several parts are under 85 (table below).
**Next step:** Lead films him in Unity (word `anselm`), then the face, hair, cape ornaments and pauldron shape get a second pass if wanted. The arms are in T-pose in the file, the sheet is in A-pose.

## How to go on

- Build: `python -I .claude/scripts/heavy.py "model-152 Anselm: x" --need 2.5 -- sh D:/AnimeArt/HeroGacha/work/model-152-anselm/quick.sh x`, then `python D:/AnimeArt/HeroGacha/work/model-152-anselm/cmp.py x` for the sheet next to the build (four views). About two minutes a build.
- Install: copy `<work>/x/out/*` into `Assets/Anselm`. Unity makes the `.meta` files (none are checked in yet).
- Files: `Tools/make_anselm.py` (builder, head, cape and tabard shapes), `Tools/anselm_parts.py` (all parts). The work folder `D:/AnimeArt/HeroGacha/work/model-152-anselm/` holds builds a to f, pictures, `quick.py`, `cmp.py`, and the simulator meshes `e.bin` and `r.bin`.

## Decisions

- The skull is squashed above the hairline (`Z0_=1.595`, `K_=.45`), because the VRoid skull is taller than the sheet's head. The sheet scale is `PXM=.00254` m per pixel (chin row 205, floor row 718), the same as Reinhart. Result: chin 1.287 m, top 1.506 m (target 1.303 and 1.514).
- The spear is on the bone `Staff` (child of the right hand), so `StaffHand` and `PoleHand` carry it upright as they do for Celestia. The Motion lead may want a spear-specific hand later. The spear is 1.747 m long, the grip .86 m from the butt.
- The sheathed sword is on the bone `Sword` (child of Hips), so it falls with him when he is defeated (`Tumble.Touch`). The medallions and the chain are on `Hang_chain` (child of UpperChest).
- Cloth bones: `Cloth_Cloak_*` (long cape, 13 by 7), `Cloth_MantleL/R_*` (short shoulder cape, 7 by 5), `Cloth_Apron_*` (tabard, 4 by 8; more than six rows makes the game treat it as a strip that collides with the legs, which fixed its leg clipping).
- He has no hair cards from the source; the hair is ours, with `Hair_lock_*` locks. The beard is a goatee and jaw stubble painted on the face.
- Own painted face pictures do not exist in `Assets/Anselm`, so the face uses the source eye pictures (grey-brown iris).

## Game hooks

- `Assets/Editor/Vrm.cs`: `_Anselm_` is in `Hers` and in `pale`, with his own hair shade and cloth tint.
- `Assets/Editor/Setup.cs`: `Setup.Paladin()` builds the prefab `Anselm` (menu `Game/Build Anselm`), and `Build` runs it when `Assets/Anselm/Hero.fbx` exists. `Assets/Editor/Live.cs`: case `anselm`.
- `Assets/Game/Arena.cs`: `Arena.Paladin` makes `Arena.Of(Job.Guard)` load `Anselm` instead of Reinhart. `Assets/Game/FilmCheck.cs`: the film word `anselm` sets it (and resets it after). Without the word the game is unchanged. He plays Reinhart's guard moves with this body; his own spear and sword moves are not written.
- Simulator: `who=anselm` in `Tools/sim/Coat.cs` and `Tools/sim/Main.cs`; `Tools/sim/Unity.cs` gives the guard a `Staff` bone in the right hand when `Component.Paladin` is set.

## Likeness to the sheet (own reading of `cmp.py e`, front, side, back, other side)

| Part | Score | What differs |
|---|---|---|
| Hair | 78 | Spikier and lower than the sheet's swept, softer hair; odd V shape at the nape. |
| Face | 78 | Narrower and younger than the sheet's man; eyes and brows right in place, goatee right. |
| Collar and gorget | 88 | Close. |
| Chest tabard, sunburst, cross | 85 | Emblem simpler than the sheet's. |
| Medallions and chain | 88 | Close. |
| Pauldrons | 80 | Domes with a standing flange; the sheet has a sloped plate with a taller edge. |
| Arms and gauntlets | 85 | Same parts and gold bands; T-pose against the sheet's A-pose. |
| Belt, strap, buckle | 90 | Close. |
| Tabard and fleur-de-lis | 85 | Shape and gold edge right, ornament simpler. |
| Tassets | 78 | Flat plates. |
| Legs, knees, greaves, sabatons | 88 | Close. |
| Long cape | 82 | Shape and length right, gold hem band is plain lines without the sheet's leaf flourishes. |
| Short cape | 80 | Plain dome without the scalloped edge and ornament. |
| Spear | 88 | Close. |
| Sword and scabbard | 88 | Close. |

Average about 84. Under 85: hair, face, pauldrons, tassets, long and short capes. I did not push these up, because the owner asked for acceptable and fast.

## Checks

- `bash Tools/compile.sh`: "compiles" and "editor code compiles" (run after the hook edits, before builds d to f; builds change only the model files).
- `bash Tools/sim/run.sh build` then `coat e.bin who=anselm`: 3 of 12 WRONG. All three are the short cape within 2.3 to 2.4 cm of the upper arm in fall poses (limit 2.05 cm): Attack 2 right, knocked down right and left. The tabard passes everywhere (first build: all 12 wrong because of the tabard in the leg; fixed by the strip rows). For comparison `coat r.bin who=reinhart` gives 1 WRONG (his own skirt, thrown up), not changed by my work.
- `attacks 4`: 0 WRONG.
- The sword and spear pose checks of the simulator do not apply: they are written for Reinhart's greatsword and shield, Suyin's blade and Celestia's staff.

## Not checked

- Unity itself: no import, no prefab build, no film, no panel or night picture, no phone speed. No `.meta` files.
- Motion with the spear and sword in hand (he plays Reinhart's moves), the defeated fall with the sword and spear.
- A second look at the face in the game camera (only the turnaround pictures and one head picture).
