# Model team

Lead: Model lead, since 29 December 2026 (owner: "Yes, split it"). Area: the 3D bodies, that is shape, face, hair, clothes, skeleton, weights, solid weapons, textures, light meshes, export into Unity. Not here: drawings, cards and the verdict on looks (design lead), how bodies move (motion lead), effects and Evamor's weapons of light and smoke (VFX lead), rules (fight lead).
Held by: session local "Model lead", branch `claude/model-lead-390293`, since 29 December 2026, 02:05, from the design lead (`33e9af43`).

## Tasks

| Task | Files | Status | Next step |
| --- | --- | --- | --- |
| **Lielle's body**, for 1.26 | `Tools/make_lielle.py`, `Tools/lielle_parts.py`, `Assets/Lielle/`; pictures `Design/models/lielle.jpg` | first full version taken over; second version in work (list below) | build, compare with the card, design lead's verdict |
| **Heads from the side**, Lin and Celestia (owner: "when she facing enemy direction horizontal to her. then her head look weird") | `Tools/red_parts.py`, `Tools/celeste_parts.py`, `Assets/Design/`, `Design/models/heads.jpg` | the side strands were moved off the face by the design lead; seen in Blender only | after Lielle: look at the outline of the face in profile |
| **Evamor**, for 1.27 | `Tools/make_twins.py`, `Design/cards/TWINS.md` | grey model from the design lead | waits for the design lead's new sheet |
| **Celestia** | `Tools/make_celeste.py`, `Tools/celeste_parts.py`, `Assets/Celeste/` | the design lead finishes the grip of her hand and the look of her new card | take over when the design lead names the commit; the motion lead needs the file for 1.25, change nothing without telling them |

## Lielle, what the first version lacked beside her card

1. Fringe of short spikes; the card has long strands that sweep from a parting to her left.
2. The back of the head ends in a hard edge like a helmet, with the long hair coming out under it.
3. White cloth without shadow; the card lives from the blue-grey shade in the folds.
4. Skirt and sleeves stand like stiff bells; the card has folds and a wide, cut hem.
5. The face has the round outline made for Lin and Celestia; hers is slimmer with a small chin.

**29 December, 02:20:** all five are changed in the scripts, **not built yet**: `model.sh` waits for the heavy lock (interface lead, 1.24 in Unity). Pictures of the first version for comparing: `lielle-model/first/review`; strips: `python D:/AnimeArt/HeroGacha/work/lielle-model/sheet.py <folder>`. Next: look at the pictures, count triangles (first version 38,880 and 9,274 for the face; Lin 41,194 and 9,052), correct, then the hand round the rapier.
For the setup in Unity: white cloth and pale hair need a cool `_Shade` of their own, about (.62, .64, .84) for the cloth as in `HolyDress.cs` and (.72, .80, .92) for the hair. The `.meta` files of `Assets/Lielle` are in `d96c8649`; never make new ones.

## How to build

- One hero: `sh D:/AnimeArt/HeroGacha/work/lielle-model/model.sh` builds and draws Lielle from this branch's worktree (under a minute); it waits for the heavy lock and frees only its own. Then copy `out/` to `Assets/Lielle/`, except the pictures of the face that `Tools/paint_eyes.py Assets/Lielle lielle` and `Tools/paint_face.py lielle` make there.
- Heavy lock: `D:/AnimeArt/HeroGacha/work/heavy.lock/who.txt`, one heavy job on this PC at a time.
- A new model shows in Unity only after the live command `build`; `refresh` alone keeps the old fight body. The release lead runs the Unity queue.

## What the game expects of a body

- Bones named as in `bones.txt`, helper bones `Fix_L_Elbow` and so on (`Assets/Game/Joints.cs`), sizes of the fight build the same in `Joints.cs` and `Tools/hero_base.py` (`SIZES`).
- Cloth: chains `Cloth_<name>_<chain>_<row>`, moved by `Assets/Game/Cloth.cs`. `Skirt` keeps clear of the legs, names that end in `L` or `R` keep clear of that arm. Long hair hangs from `Hair_tail_0`.
