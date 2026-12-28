# Model team

Lead: Model lead, since 29 December 2026 (owner: "Yes, split it"). Area: the 3D bodies, that is shape, face, hair, clothes, skeleton, weights, solid weapons, textures, light meshes, export into Unity. Not here: drawings, cards and the verdict on looks (design lead), how bodies move (motion lead), effects and Evamor's weapons of light and smoke (VFX lead), rules (fight lead).
Held by: session local "Model lead", branch `claude/model-lead-390293`, since 29 December 2026, 02:05, from the design lead (`33e9af43`).

## Tasks

| Task | Files | Status | Next step |
| --- | --- | --- | --- |
| **Lielle's body**, for 1.26 | `Tools/make_lielle.py`, `Tools/lielle_parts.py`, `Assets/Lielle/`; pictures `Design/models/lielle.jpg` | second version built and exported, 38,652 triangles and 9,600 for the face (Lin 41,194 and 9,052 in the first count); since 29 December, 02:47, with open light-blue eyes after the owner's picture (`D:/AnimeArt/HeroGacha/work/ui/faces-owner-2026-12-29/faces-blue.png`); seen in Blender only | the design lead's verdict on the picture, also beside the face cards (`0c561f3b`, `Design/cards/waiting/faces.jpg`); then the Unity queue, with her own `_Shade` colours. The motion lead builds her moves on `ea97edda`: same bones, only the eyes are newer here |
| **Heads from the side**, Lin and Celestia (owner: "when she facing enemy direction horizontal to her. then her head look weird") | `Tools/red_parts.py`, `Tools/celeste_parts.py`, `Assets/Design/`, `Design/models/heads.jpg` | Lin done and exported: temple free, fringe close to the forehead, lips and chin in the profile (`soft_profile()` in `hero_base.py`), `Design/models/heads-lin.jpg`; Blender only | design lead's verdict; Celestia gets the same with `soft_profile()` in `make_celeste.py` once she is mine |
| **Evamor**, for 1.27 | `Tools/make_twins.py`; the design lead's new sheet, not ready yet | **stopped on 29 December, 03:16:** the owner raised their ages. Eva is about as old and tall as Lin, Mor the younger sister, slightly smaller. The chibi bodies of `f68cd6c8` (1.18 m and 1.02 m, `Design/models/evamor-grey.jpg`) are out of date: do not show them, do not build on their sizes. Of use again: the dress with its closed skirt, the band, the bows, `closed()`, which counts gaps under the skirt | the design lead says when the new sheet is ready; as tall as Lin they can stand on the heroes' skeleton and `hero_base.py`, like Lielle |
| **Soldiers**, new enemies | `soldier()` in `Tools/unquiet_parts.py`, `Tools/make_unquiet.py`; `Design/unquiet/UNQUIET.md`, `soldiers.jpg` | three outfits on one body, in colour (dull steel, faded violet cloth), 4,380 to 4,868 triangles. No yes needed (coordinator, 29 December, 03:16) | final pictures and bodies: `sh D:/AnimeArt/HeroGacha/work/soldiers/run.sh`, then `sheet.py`; copy `out/body/<kind>` to `Assets/Unquiet/`; Unity makes the `.meta` files; sign for the shield from the design lead; moves for spear and sword from the motion lead. Beasts only after the owner has picked a sketch |
| **Celestia** | `Tools/make_celeste.py`, `Tools/celeste_parts.py`, `Assets/Celeste/` | mine since `d80bf64b`. `c3209ce3`: gold on the shoulders whole (the white upper sleeve stood higher than the cape and came through), softer profile, fringe closer; exported, seen in Blender only; bones, palette, open hand unchanged; 35,794 triangles | design lead's verdict on `Design/models/heads-celestia.jpg`; motion and release lead decide whether it goes into 1.25 |

## Lielle, what the first version lacked beside her card

1. Fringe of short spikes; the card has long strands that sweep from a parting to her left.
2. The back of the head ends in a hard edge like a helmet, with the long hair coming out under it.
3. White cloth without shadow; the card lives from the blue-grey shade in the folds.
4. Skirt and sleeves stand like stiff bells; the card has folds and a wide, cut hem.
5. The face has the round outline made for Lin and Celestia; hers is slimmer with a small chin.

**29 December, 02:42:** all five are done and exported. Checked in Blender: front, sides, back, battle camera, close views of the hand, and three poses (guard, lunge, arm raised). Skirt and hair hang still there; how they swing is not checked before Unity. Strips to look at: `python D:/AnimeArt/HeroGacha/work/lielle-model/sheet.py <folder>`.
Known and left: where two strands of the fringe nearly touch, a small jagged seam shows close up, not at the size of the fight.

**Her hand on the rapier** (turns in the axes of the standing body, as `hero_view.py` uses them): fingers 72, 72 and 50 degrees; the thumb as `THUMB` in `make_lielle.py`. The rapier has a bone of its own, `Rapier`, under the right hand; at rest the blade points where the thumb points, across the forearm. For a thrust it turns 35 degrees in the fist towards the fingers and the wrist bends the rest; see `guard` and `lunge` at the end of `make_lielle.py`.
For the setup in Unity: white cloth and pale hair need a cool `_Shade` of their own, about (.62, .64, .84) for the cloth as in `HolyDress.cs` and (.72, .80, .92) for the hair. The `.meta` files of `Assets/Lielle` are in `d96c8649`; never make new ones.

## How to build

- One hero: `sh D:/AnimeArt/HeroGacha/work/lielle-model/model.sh` builds and draws Lielle from this branch's worktree (under a minute); it waits for the heavy lock and frees only its own. Then copy `out/` to `Assets/Lielle/`, except the pictures of the face that `Tools/paint_eyes.py Assets/Lielle lielle` and `Tools/paint_face.py lielle` make there.
- Heavy lock: `D:/AnimeArt/HeroGacha/work/heavy.lock/who.txt`, one heavy job on this PC at a time.
- A new model shows in Unity only after the live command `build`; `refresh` alone keeps the old fight body. The release lead runs the Unity queue.

## What the game expects of a body

- Bones named as in `bones.txt`, helper bones `Fix_L_Elbow` and so on (`Assets/Game/Joints.cs`), sizes of the fight build the same in `Joints.cs` and `Tools/hero_base.py` (`SIZES`).
- Cloth: chains `Cloth_<name>_<chain>_<row>`, moved by `Assets/Game/Cloth.cs`. `Skirt` keeps clear of the legs, names that end in `L` or `R` keep clear of that arm. Long hair hangs from `Hair_tail_0`.
- **Agreed with the motion lead, 29 December** (their branch `claude/motion-lead-0f59e7`, `d3f8fcf3`): in Celestia keep the bone names, the rest pose, the origin of the bone `Staff` (child of `J_Bip_L_Hand`) and the **open** hand; their code (`HealerBody.Closed`) closes the fingers and puts the shaft at (-.0747, -.0246) m from the wrist. Never bake a closed hand or move the shaft without telling them first. A second joint in her sleeve strips only if the design lead says that a raised sleeve still looks like a cup.
- Lielle's hands are open in the file as well; the closed fist in the pictures is a pose. Rapier in the right hand, skeleton final. Any change of bones is told to the motion lead first.
