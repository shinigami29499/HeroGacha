# Remodel step 1: female and male base, and the check script

- **Task:** step 1 of `Design/MODEL_REMODEL_PLAN.md`: a female base and a male base to the proportion standard, and a script that checks it.
- **Held by:** a builder worker of the Model lead, 1 January 2027. Branch `claude/proportions-base` (from `claude/model-152-suyin-in`, with `main` merged in).
- **Status:** done. Both plain bodies pass `Tools/proportions.py`. Nothing is installed in `Assets/` and no game code changed.
- **Plan:** a standard stage as a choice of `hero_base.py`, plain bodies built the way heroes are built, the check, pictures, and the checklist for step 3.
- **Result:** female 168.0 cm and 5.60 heads, male 174.0 cm and 5.80 heads, head 30.0 on both. The numbers are below.
- **Next step:** step 2, the proof pair (Lin and Reinhart). Read "How to build a hero to the standard" and the checklist first.

## What was decided

- The owner settled the open points while this ran (`MODEL_RULES.md`, "Settled points" and "Faces"): neck 8, torso 49 and 52, no footprint, and one head and face for men and women. The neck comparison and the footprint check asked for at the start were therefore left out.
- The head and face are the same mesh for both. A man's jaw line lies at most 0.75 cm further in than a woman's, below the mouth only. The chin keeps its height.
- The standard says nothing about widths and thickness. I chose them in `STD_SHAPE` in `hero_base.py`. My first try looked thin, so the limbs were thickened after looking at the pictures.
- The neck tolerance of 1 cm is ours (`NECK_TOL` in `Tools/standard.py`).

## Measured (`Tools/proportions.py`, centimetres)

| | Female | Male | Today's figure on screen |
| --- | --- | --- | --- |
| Head | 30.00 | 30.00 | 27.3 |
| Height | 168.00 | 174.00 | 155.5 |
| Heads | 5.60 | 5.80 | 5.70 |
| Torso | 49.00 | 52.00 | 44.7 |
| Neck | 8.00 | 8.00 | 5.4 |
| Legs | 81.00 | 84.00 | 78.1 |
| Floor | 0.00 | 0.00 | 0.00 |
| Upper arm, forearm across | 7.3, 7.7 | 8.5, 8.8 | 6.0, 5.9 |
| Thigh, calf across | 11.1, 9.7 | 11.7, 10.4 | 10.0, 7.7 |

**The table in the remodel plan measured the stored file, not the screen.** `Hero.fbx` holds the grown body (about 167 tall, legs 87), and the game sizes its bones with `Builds.cs` before it is shown. On screen a hero of today is about 155 tall. A hero at 168 is therefore about 8 per cent taller than what the owner sees now, not the same height. The standard is followed as written; the lead may want to tell the owner.

## How to build a hero to the standard

Set `FORM = 2` and `STANDARD = "female"` or `"male"` before `hero_base.py` is run. Nothing else changes: the parts are written in the same places as before, and `save()` moves the finished body into the standard as its last step. The builder then writes `build 3` into `bones.txt` and a new file `proportions.txt` with sex, chin and crown.

Check: `blender -b --factory-startup --python-exit-code 1 -P Tools/proportions.py -- <folder> [female|male] [--face <folder of the female base>]`. Plain bases: `Tools/make_plain.py -- hero.vrm <out> female|male|present` (parts in `plain_parts.py`). Pictures: `Tools/plain_view.py -- <folder of the three> <out.png>`.

Traps to watch in step 2:

- `--face` compares the face corner by corner with the female base. A hero whose builder changes the shape of the face or skull (a narrower or lower skull as in `make_solenne.py`, `card_face`, `smaller_head` with `wide` or `deep`) will fail it. The owner's "one head and face for both" speaks about men and women; whether each hero may keep a face shape of their own is for the lead to settle.
- The crown is measured when `cut()` is called. A builder that reshapes the skull after `cut()` would leave it stale.
- Hair grows with the head (about 12 per cent on screen), long hair included.
- Anything on a hand bone grows with the hand, weapons included. The real-scale rule needs weapon bones with a size of their own before a hero with a weapon is rebuilt.
- The builders share one space with `hero_base.py`. Do not add names there that a builder already uses (`HEAD`, `CROWN`); this broke Solenne during this work.

## Checklist for step 3: what leans on the old skeleton (from reading the code, nothing changed)

- [ ] **`Assets/Game/Builds.cs`:** add a third build with every size 1, also `braid`, `hair`, `tassel`, `halo`, `staff`, `robe` and `cape`. Until then `Builds.Of` takes a "build 3" body for build 2 and sizes it a second time. **No such body may be installed before this.** The comment names the places that keep the same numbers.
- [ ] **`Assets/Game/Joints.cs`:** with all sizes 1 the close-up build and the fight build are the same. Check `Settle`, and the `Named` sizes of Celestia's cloth, hair, halo and staff.
- [ ] **Key poses (`Poses.cs`, the `*Moves.cs` files):** hips and feet are written in leg lengths and hands in arm lengths, so they scale by themselves. Still to look at: arms are now 6 to 13 per cent longer than on screen today, shoulders wider (men most), and `above` in a pose is in metres. `Poses.cs` line 435 bends the hip height of the small build (`small ?`), which was made for short legs.
- [ ] **Hands and weapons** (`RapierHand.cs`, `SwordHand.cs`, `StaffHand.cs`, `AxeHands.cs`, `SpiritHand.cs`, `NightHands.cs`, `HolyHand.cs`, `Fist.cs`, `BowString.cs`): blade lengths, guard, grip and clearance values are constants in metres. Hands are about 22 per cent larger than on screen today, so the closing of the fingers round a grip must be looked at.
- [ ] **Cloth and hair** (`Cloth.cs`, `Sway.cs`, `Dangle.cs`, `HealerCloth.cs`, `SpiritTail.cs`): the capsules of legs, arms and trunk and many gaps are in metres. The trunk is longer and the limbs thicker.
- [ ] **Recorded motion:** `Assets/Editor/Vrm.cs` builds the avatar from the file, so it follows the new skeleton at import. The setup must run again for `MoveSet` (reach, running pace) and the recorded run (`Gait`, `Stride.cs`).
- [ ] **Reach and distances:** `Poser.Reach` is measured on the body, so reach grows with the arms. Run `strikes` in the simulator. `Fighter.Body` (52 cm) stays by the owner's decision.
- [ ] **Fixed heights:** the capsule in `Assets/Editor/Setup.cs` (line 527, height 1.5), and many places that add a fixed height over a body (`Vector3.up * .7f` and similar, effects, marks and signs over heads, `FollowCam.cs`, the hero page in `Exhibit.cs`).
- [ ] **Face crops of the fight cards:** `Tools/cards.py` cuts them from the painted art, not from the models, so they need no change. Only the stand-in portraits of `Assets/Editor/Faces.cs` are drawn from the body.
- [ ] **Simulator (`Tools/sim`):** its twin of `Joints` is written again when the sizes change; new body files for the heroes come from `mesh.py`; run the checks with the new build (`BUILD=3`).
- [ ] **Enemies and the playground body** (step 7): `make_unquiet.py` and `make_base.py` stand on the hero skeleton of today. Scale-ups in the game (1.45, 1.32, 1.08) stay on top.

## Done, and checks

1. `Tools/standard.py` (the numbers), the standard stage in `Tools/hero_base.py`, `Tools/proportions.py`, `Tools/make_plain.py`, `Tools/plain_parts.py`, `Tools/plain_view.py`.
2. **Old builders unchanged:** `make_lielle.py` and `make_solenne.py` were built before and after. A dump of each `Hero.fbx` (bones, corners, weights, faces, UVs, normals, shape keys) is identical, and every other file in the output folder is byte for byte the same. The other old builders were not built.
3. Both plain bodies pass `proportions.py`. The male face is identical to the female from the mouth up and 0.75 cm apart at most below it. The script fails today's figure, as it should.
4. Pictures: `D:/AnimeArt/HeroGacha/work/proportions/bases.png` (front, three quarters, the camera of the fight at 44 degrees, and the heads at one scale). The built bodies lie beside it in `female/`, `male/` and `present/`.

Not checked: nothing was opened in Unity and the simulator was not run. No motion, pose or bent joint was looked at; the plain bodies stand in the rest pose. The plain bodies have 169 bones, which is fine for a check but not a combat model (the rule of 400 bones is for those).
