# Model team

Lead: Model lead, since 29 December 2026 (owner: "Yes, split it"). Area: the 3D bodies, that is shape, face, hair, clothes, skeleton, weights, solid weapons, textures, light meshes, export into Unity. Not here: drawings, cards and the verdict on looks (design lead), how bodies move (motion lead), effects and Evamor's weapons of light and smoke (VFX lead), rules (fight lead).
Held by: session local "Model lead", branch `claude/model-lead-390293`, since 29 December 2026, 02:05, from the design lead (`33e9af43`).

## Tasks

| Task | Files | Status | Next step |
| --- | --- | --- | --- |
| **Lielle's body**, for 1.26 | `Tools/make_lielle.py`, `Tools/lielle_parts.py`, `Assets/Lielle/`; pictures `Design/models/lielle.jpg` | third version built and exported on 29 December, 03:47, after the design lead's verdict: eyes 15 % larger and closer together, chin under the lips and shorter, five waving strands at the back, lily close to the head. Body, dress, sleeves and hand were accepted before. 40,252 triangles and 9,600 for the face; bones, materials and palette identical to `ea97edda`, on which the motion lead builds her moves. Seen in Blender only | **head accepted by the design lead** on 29 December, so all of her is. The motion lead takes this `Hero.fbx` into `claude/motion-lielle` and checks the blade; then the Unity queue, with her own `_Shade` colours (below) |
| **Heads from the side**, Lin and Celestia | `soft_profile()` in `Tools/hero_base.py`; `Design/models/heads-lin.jpg`, `heads-celestia.jpg` | **both accepted by the design lead**, 29 December; exported, Blender only | nothing. If Lin's head is touched again: her chin may go back a little, to about as far as the lips |
| **Evamor**, for 1.27 | `Tools/make_evamor.py`, `Tools/evamor_parts.py`, `Tools/make_evamor_weapons.py`, `Assets/Eva/`, `Assets/Mor/` (weapons in `Weapons/`); sheet `Design/cards/TWINS.md` on the design lead's branch; picture `Design/models/evamor.jpg` | built and exported on 29 December, 05:29. Clothes follow the owner's first picture where the sheet differs. Both on the heroes' skeleton, Eva 1.48 m, Mor the same bones drawn at .892 and slimmer; 24,810 and 25,762 triangles without the face, no open edge, skirts closed from below standing and walking (lines BELOW: open 0). Bones `Sword` and `Ring` (Eva), `Bow` (Mor); plain weapon shapes as separate files for the VFX lead. Seen in Blender only. Last change: paler hair and fuller waves for Mor | design lead's verdict; motion lead and VFX lead have been told. Unity makes the `.meta` files. Build: `sh D:/AnimeArt/HeroGacha/work/evamor-model/model.sh both`, then copy `out/` without the painted `picture*.png`; pictures: `python D:/AnimeArt/HeroGacha/work/evamor-model/sheets.py` in the worktree |
| **Soldiers**, new enemies | `soldier()` in `Tools/unquiet_parts.py`, `Tools/make_unquiet.py`, `Assets/Unquiet/{soldier,spearman,captain}/`; `Design/unquiet/UNQUIET.md`, `soldiers.jpg` | done in colour, with the design lead's open ring on the shield; 5,118, 4,380 and 4,608 triangles, size .86. No yes needed (coordinator, 29 December, 03:16). Built on 29 December, 04:02, gap of the ring at the upper right; seen in Blender only | Unity makes the `.meta` files. Sword cut and spear thrust from the motion lead. Beasts only after the owner has picked a sketch |
| **Celestia** | `Tools/make_celeste.py`, `Tools/celeste_parts.py`, `Assets/Celeste/` | **accepted by the design lead**, `c3209ce3`: gold on the shoulders whole, softer profile, fringe closer; exported, seen in Blender only; bones, palette, open hand unchanged; 35,794 triangles | the release lead decides whether she goes into 1.25.1 |
| **Nashira**, the mage | `Tools/make_nashira.py`, `Tools/nashira_parts.py`, `Assets/Nashira/`; sheet `D:/AnimeArt/HeroGacha/mage/sheet-2026-12-29/body-seen.png`, building notes `Design/cards/NASHIRA.md` on the design lead's branch; picture `Design/models/nashira.jpg` | built and exported on 29 December, 05:30: 21,022 triangles without the face, no open edge. Night sky, star lines and the hair's way from violet to blue are painted into her own `palette.png` (1024 x 1024). Cloth bones: `Cloth_Skirt` (coat, 8 chains), `Cloth_Cloak` (7 chains); the hood is fixed; empty hands. Seen in Blender only | design lead's verdict. `Cloth.cs` knows no cloak yet: it would keep it clear of the right forearm and the trunk only, and it ties the open front edges together (motion lead has been told). Build: `sh D:/AnimeArt/HeroGacha/work/nashira-model/model.sh`, then copy `out/` without the painted `picture*.png` |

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
- What the heroes share: `Tools/hero_base.py` (skeleton, weights, shapes, export), `Tools/hero_face.py` (slimmer face, larger eyes, chin, painted eyes, arms for pictures), `Tools/hero_dress.py` (bows, ribbons, locks of hair), `Tools/hero_view.py` (pictures).
- Draft without Blender and without the lock, in seconds: `work/evamor-model/draft.sh` (Eva, Mor), `work/soldiers/draft.sh`. They find mistakes before the turn at the lock; they show no faces.
- Heavy lock: `D:/AnimeArt/HeroGacha/work/heavy.lock/who.txt`, one heavy job on this PC at a time.
- A new model shows in Unity only after the live command `build`; `refresh` alone keeps the old fight body. The release lead runs the Unity queue.

## What the game expects of a body

- Bones named as in `bones.txt`, helper bones `Fix_L_Elbow` and so on (`Assets/Game/Joints.cs`), sizes of the fight build the same in `Joints.cs` and `Tools/hero_base.py` (`SIZES`).
- Cloth: chains `Cloth_<name>_<chain>_<row>`, moved by `Assets/Game/Cloth.cs`. `Skirt` keeps clear of the legs, names that end in `L` or `R` keep clear of that arm. Long hair hangs from `Hair_tail_0`.
- **Agreed with the motion lead, 29 December** (their branch `claude/motion-lead-0f59e7`, `d3f8fcf3`): in Celestia keep the bone names, the rest pose, the origin of the bone `Staff` (child of `J_Bip_L_Hand`) and the **open** hand; their code (`HealerBody.Closed`) closes the fingers and puts the shaft at (-.0747, -.0246) m from the wrist. Never bake a closed hand or move the shaft without telling them first. A second joint in her sleeve strips only if the design lead says that a raised sleeve still looks like a cup.
- **Agreed with the VFX lead, 29 December:** the bones `Sword` and `Ring` (Eva) and `Bow` (Mor) keep their names, places and axes in every later export; if one has to move, tell them first. They draw light along sword and ring and hide the shapes, so no more work on materials or edges there; the bow stays visible, with smoke and embers on it.
- Lielle's hands are open in the file as well; the closed fist in the pictures is a pose. Rapier in the right hand, skeleton final. Any change of bones is told to the motion lead first.
