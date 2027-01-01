# Model 152: Anselm, "The White Rampart"

**Task:** Build the knight Anselm from the owner's sheet (`D:/AnimeArt/HeroGacha/work/knight-owner-2027-01-01/`), with his own spear and sheathed sword, and install him in `Assets/Anselm`.
**Held by:** builder worker (Sonnet 5.5) for the Model lead. Branch `claude/model-152-anselm`, made from `origin/claude/model-152-suyin-in`.
**Status:** Round two done (build l installed). Not shippable under the 90 percent rule: the average is about 85 and five parts are under 85. Not seen in Unity.
**Plan:** Round two went after the biggest silhouette differences (hair, pauldrons, tassets, capes) and the cape clipping. The face got only a quick brow and eye change.
**Result:** 425 bones, 82,402 triangles in the full body and 46,026 in the fight body, no open edges. Simulator coat check: 0 WRONG. attacks 4: 0 WRONG. compile.sh: compiles.
**Next step:** Unity film by the lead. To reach 90, the remaining work is the head (hair shape at the back, narrower older face), a wider short cape that drapes over the arms, and pauldron shape. Each needs a closer look at the head mesh than the quick pass allowed.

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

## Likeness to the sheet, round two (own reading of `cmp.py l`; round one was build e, average 84)

| Part | Score | What differs |
|---|---|---|
| Hair | 79 | Fewer spikes and the nape tufts are gone, but the back is a flat slab that sticks out behind the neck, the sheet's hair is short and layered there. |
| Face | 79 | Brows heavier and eyes a little smaller (older), still narrower and smoother than the sheet's man. |
| Collar and gorget | 88 | Close. |
| Chest tabard, sunburst, cross | 85 | Emblem simpler than the sheet's. |
| Medallions and chain | 88 | Close. |
| Pauldrons | 82 | Lower and more angular now with a broad flange; the sheet's plate slopes more and its edge is scalloped. |
| Arms and gauntlets | 85 | Same parts and gold bands; T-pose against the sheet's A-pose. |
| Belt, strap, buckle | 90 | Close. |
| Tabard and fleur-de-lis | 85 | Shape and gold edge right, ornament simpler. |
| Tassets | 82 | Curved, flared and with gold and iron lames now; still plainer than the sheet. |
| Legs, knees, greaves, sabatons | 88 | Close. |
| Long cape | 85 | Hem band of three gold lines, a row of diamonds and a star diamond with leaves; the sheet's band is a scroll, and its hem is scalloped. |
| Short cape | 78 | A back drape with a curved hem, as on the sheet, but narrower: it stops short of the arms so that it never touches them in falls. The sheet's mantle reaches over the upper arms. |
| Spear | 88 | Close. |
| Sword and scabbard | 88 | Close. |

Average about 85 (1270 of 1500). Under 85: hair, face, pauldrons, tassets, short cape. This is under the aim of 90, and I say so plainly.

## Checks (round two, build l)

- `bash Tools/compile.sh`: "compiles" and "editor code compiles".
- `bash Tools/sim/run.sh coat l.bin who=anselm`: all 12 ok, 0 WRONG. Round one had 3 WRONG (short cape 2.3 to 2.4 cm from the upper arm in falls). A wider cape made it worse (up to 6 WRONG), so the short cape now hangs from the neck down the back only, with its side radius kept inside the shoulder joint. The price is the narrower cape in the table.
- `bash Tools/sim/run.sh attacks 4`: 0 WRONG.
- The sword and spear pose checks of the simulator do not apply (written for Reinhart's greatsword and shield, Suyin's blade and Celestia's staff).
- No `.meta` files are checked in for `Assets/Anselm`, and none were made by hand. Unity makes them on import, which the lead does on the first film.

## Not checked

- Unity itself: no import, no prefab build, no film, no panel or night picture, no phone speed. No `.meta` files.
- The face in the game camera, Unity import, films.
- Motion with the spear and sword in hand (he plays Reinhart's moves), the defeated fall with the sword and spear.
- A second look at the face in the game camera (only the turnaround pictures and one head picture).
