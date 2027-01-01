# Model 152: Anselm, "The White Rampart"

**Task:** Build the knight Anselm from the owner's sheet (`D:/AnimeArt/HeroGacha/work/knight-owner-2027-01-01/`), with his own spear and sheathed sword, and install him in `Assets/Anselm`.
**Held by:** builder worker (Sonnet 5.5) for the Model lead. Branch `claude/model-152-anselm`, made from `origin/claude/model-152-suyin-in`.
**Status:** Round three done (build o installed). Average about 86 by my reading, four parts still under 85. The coordinator read round two (build l) as about 80, so the coordinator's reading of o is probably a few points under mine. Not seen in Unity.
**Plan:** Round three fixed five shape faults named by the coordinator: pauldrons, back of the head, face, short cape, long cape.
**Result:** 460 bones, 86,466 triangles in the full body, 48,130 in the fight body, no open edges. compile.sh: compiles. coat who=anselm: ok, 0 WRONG (all 12). attacks 4: 0 WRONG.
**Next step:** Unity film by the lead. Remaining faults: the face is still smooth and boyish, the hair is a stylised cap, the tassets are plainer than the sheet, the arms are in T-pose.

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

## Likeness to the sheet, round three (own reading of `cmp.py o`; round one average 84, round two 85)

| Part | Score | What differs |
|---|---|---|
| Hair | 82 | The back of the skull is rounded now (the skull depth behind the ears is pressed in by 22 percent) with seven short layered locks down to the nape, and the top locks lie flat. Still a stylised cap, not the sheet's softer layers. |
| Face | 80 | Stronger jaw line, thinner lower brows, smaller eyes; the goatee runs along the jaw. Still smoother and younger than the sheet's man: no smile lines, eyes not lowered (the face script has no control for that), mouth unchanged. |
| Collar and gorget | 88 | Close. |
| Chest tabard, sunburst, cross | 85 | Emblem simpler than the sheet's. |
| Medallions and chain | 88 | Close. |
| Pauldrons | 86 | About 22 percent shorter and 12 percent narrower, rounded with a gold rim and cross, the standing spike flange is now a small low edge. The sheet's plate slopes more and has a scalloped edge. |
| Arms and gauntlets | 85 | Same parts and gold bands; T-pose against the sheet's A-pose. |
| Belt, strap, buckle | 90 | Close. |
| Tabard and fleur-de-lis | 85 | Shape and gold edge right, ornament simpler. |
| Tassets | 82 | Unchanged in this round: curved, flared, with lames, plainer than the sheet. |
| Legs, knees, greaves, sabatons | 88 | Close. |
| Long cape | 86 | Now flares toward the hem, has larger soft folds and an uneven hem. Ornament as before (three gold lines, diamonds, star diamond). The sheet has a scroll band and a scalloped hem. |
| Short cape | 83 | Two parts: a sleeve of cream cloth over each upper arm from under the pauldron to above the elbow, wavy at the hem, 1.6 cm clear of the steel, and the back drape with a curved hem. The sheet's is one piece. |
| Spear | 88 | Close. |
| Sword and scabbard | 88 | Close. |

Average about 86 (1284 of 1500). Under 85: face, hair, tassets, short cape. This is under the aim of 90, and I say so plainly. My own reading has run about 4 points above the coordinator's so far.

## Checks (round three, build o)

- `bash Tools/compile.sh`: "compiles" and "editor code compiles".
- `bash Tools/sim/run.sh coat o.bin who=anselm`: "coat: ok", all 12 ok, 0 WRONG. The first try of this round had 1 WRONG (the long cape 3.4 cm in the arm, knocked down left) because the flare and folds were too strong near the hips; the flare now starts low (only at the hem) and the folds are a little smaller. The new cape sleeves are fixed to the arm bones and so cannot clip the arm.
- `bash Tools/sim/run.sh attacks 4`: 0 WRONG.
- Spear and sword pose checks of the simulator: do not apply.
- The arms are still in the file's T-pose. Not done: the avatar and all cloth and armour (pauldron, cape sleeve, cape chains) are built for the level arm, Unity's humanoid setup expects it, and turning the arms 20 degrees down would change the weights of every part of the arm. The sheet's A-pose is a pose matter for the Motion lead.
- No `.meta` files are checked in for `Assets/Anselm`, none made by hand. Unity makes them on import.

## Not checked

- Unity itself: no import, no prefab build, no film, no panel or night picture, no phone speed. No `.meta` files.
- The face in the game camera, Unity import, films.
- Motion with the spear and sword in hand (he plays Reinhart's moves), the defeated fall with the sword and spear.
- A second look at the face in the game camera (only the turnaround pictures and one head picture).
