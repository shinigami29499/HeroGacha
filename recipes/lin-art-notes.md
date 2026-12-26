# Lin card art: notes from the designer

All pictures: `Assets/Art/lin/*.png`, 1152 x 2048. Crop areas are x, y, width, height in pixels, y from the TOP (Unity counts from the bottom).

## Crops

| Use | Picture | Area |
|---|---|---|
| Hero page portrait (352 x 564) | portrait | 0, 0, 1152, 1846 |
| Small portrait card (about 101 x 148) | portrait | 386, 370, 620, 911 |
| | portrait2 (shout) | 330, 300, 620, 911 |
| | portrait3 (profile) | 230, 340, 620, 911 |
| | portrait4 (laugh) | 300, 330, 620, 911 |
| | portrait5 (glare) | 280, 400, 620, 911 |
| Fire Dome medal (circle) | dome | 76, 440, 1000, 1000 |
| Dragon Flame small card (70 x 104) | dragon | 40, 140, 1090, 1620 |
| Skill cards on the hero page (207 x 380) | dome, dragon, rising, ember | full height, 1116 wide, x 18 |

The skill pictures are meant to fill the whole card, not a small window: action in the upper 70 %, plain dark below for the text. White text reads on it. Rising Flame has the arm in the lower left, so give its text a dark fade.

## Star mark

Google's grey star is centred at about x 957, y 1847 in every file. Flow forces it for accounts in Vietnam. It was not removed.

- Out of view with the areas above: small portrait cards, medal, small dragon card. On the hero page portrait its upper half shows at the lower right edge.
- In view: skill cards on the hero page when the full height is shown, faint, in the text area.

## Generations (all Nano Banana 3, 2K, 9:16)

Balance before the first: 250. After every row read or at the end: 250. Cost 0 each.

1. Rising Flame, first version, 1 picture, rejected (stock pose)
2. Fire Dome, first version, 1, rejected (realistic fire, scenery)
3. Fist, comic ink, 2, rejected (American comic, man's hand)
4. Fist, anime cel, 2, one kept: rising.png, style model for the rest
5. Dome with ring, 2, rejected (reads as a ball)
6. Upright dome, 2, one kept: dome.png
7. Dragon, 2, one kept: dragon.png
8. Dodge and counter, 2, one kept: ember.png
9. Portrait, 2, one kept: portrait.png
10. Four expressions, 4, three kept: portrait2, 3, 4
11. Glare, 2, one kept: portrait5.png

Balance was read after 1, 2, 10 and 11.

## Text for ASSETS.md

- **Card art of Lin** (`Assets/Art/lin`): made on 26 December 2026 in Google Flow with the picture model Nano Banana 3, from the owner's own design sheet and our own prompts. No pictures of other games were given to the model. Google's terms (version for Vietnam, effective 30 July 2026) say Google claims no ownership of generated content; Flow's help page answers the question about commercial use only by pointing to those terms, it gives no explicit yes. Nobody may pretend the pictures were made by a human. All carry the invisible SynthID mark and Google's visible star, which Flow forces for accounts in Vietnam (only the Ultra 20x plan is exempt); the star has not been removed. Read the terms again before release. Sources: https://policies.google.com/terms , https://support.google.com/flow/answer/16353333

## Redraw in the softer style: state on 26 December 2026 (not in the project yet)

The nine pictures in `Assets/Art/lin` are still the old set. The owner has not approved a new set.

Decided by the owner:
- Soft, pretty anime face like their style picture, but clearly an adult; small head, short upper body, long strong legs.
- Always serious, never smiling. A lone warrior who lost her family and loves small things. The laugh is replaced by Lin holding a small sparrow.
- Avatar cards: always standing in a normal, cool posture, no fighting stance. The look over the shoulder is accepted as main avatar.
- Clothes must match the current game model (design sheet): plain wine-red sash, corset, dark shorts, hip plates, side panels only, bracers, bare hands, dark leggings with wraps, tall boots.
- Build: in between "light" (`Woman_standing_relaxed_and_cool_2b2161b8.png`) and "strong" (`Muscular_woman_posing_efe88fa7.png`). Shoulders, waist and thighs, drawn simply, not detailed or realistic.

Best pictures so far, all in `F:/`, all slimmer than the chosen build:
over the shoulder `Woman_looking_over_shoulder_174829be.png`, bracer `Warrior_standing_adjusting_bracer_523c31a4.png`, sparrow `Warrior_holding_small_bird_588a22e6.png`, dragon `Kung_fu_warrior_punching_downward_50bf8a75.png`, counter slash `Woman_executing_kung_fu_counter..._4e129d82.png`, rising punch `Kung_fu_warrior_punching_fire_74a89478.png`. The dome stays.

To do: redraw five avatars (different head angles: over the shoulder, side profile, sparrow looking down, front with fist-in-palm salute, arms crossed) and three skill cards with the chosen build; show the owner; after their yes scale to 1152 x 2048 over the same names, find new crop areas for `HEROES` in `Tools/cards.py`, commit.

Limit: Nano Banana 3 has a daily limit of pictures in Flow. It was used up on 26 December; Flow said it resets in about 22 hours. Credits still 250, nothing spent.

## New set, drawn in the night to 27 December 2026 (shown to the owner, waiting for the answer; not in the project)

Made with Nano Banana 2.1 (0 credits, 1K enlarged to 2K by Flow, 1536 x 2752), build "in between". Balance after it: 250. The owner also asked: no fire on the braid tip, fire on both hands and a dragon behind her on the over-the-shoulder avatar.

| Name in the project | File in F:/ (all end in _2K.png) |
|---|---|
| portrait | `Woman_with_burning_hands_and_6b819f5e` (calm dragon) or `Modify_woman_painting_with_fire_e70c5f89` (roaring dragon) |
| portrait2 | `Woman_performing_kung_fu_salute_6331f735` |
| portrait3 | `Kung_fu_warrior_adjusting_bracer_4a8ff132` |
| portrait4 | `Woman_holding_tiny_sparrow_e59a0ec5` |
| portrait5 | `Woman_crossing_arms_with_fire_c4509f01` |
| dragon | `Kung_fu_warrior_punching_downward_07009117` |
| ember | `Kung_fu_warrior_counter_attacking_e888c6b4` |
| rising | `Warrior_delivering_rising_punch_155144a4` |
| dome | old file stays |

Main avatar, newer: the owner wants the dragon made of pure fire like the skill, not a real animal. This replaces both files named for `portrait` above. Candidates, also Nano Banana 2.1: `Woman_with_fire_dragon_a3b7431c_2K.png` (1, calm) and `Woman_summoning_fire_dragon_f7bd8848_2K.png` (2, roaring; one flame crosses her back). Waiting for the owner's pick.

## Final: in the project since 27 December 2026

The owner chose the calm fire dragon (`Woman_with_fire_dragon_a3b7431c_2K.png`) as `portrait` and said yes to the whole set in the table above. Eight files in `Assets/Art/lin` were replaced under their old names, `.meta` files untouched; `dome.png` is unchanged. This replaces the crop table at the top of this file.

New entry for `HEROES` in `Tools/cards.py` (tried in the designer's scratch folder, result in `lin-new-crops.png` beside this file). `Tools/cards.py` and `Assets/UI/Resources/Cards/lin` were not touched, so the screens show the old cards until someone enters this, runs the script and lets Unity import:

```python
"lin": dict(
    faces=[("portrait", (190, 120, 600, 897)), ("portrait2", (290, 170, 560, 837)), ("portrait3", (290, 130, 600, 897)), ("portrait4", (310, 110, 600, 897)), ("portrait5", (290, 180, 560, 837))],
    eyes=[("portrait", (140, 370, 720, 266)), ("portrait2", (205, 365, 700, 258)), ("portrait3", (190, 350, 700, 258)), ("portrait4", (310, 385, 700, 258)), ("portrait5", (205, 370, 700, 258))],
    skill=("dome", (76, 440, 1000, 1000)), ultimate=("dragon", (200, 50, 920, 1369)),
    portrait=("portrait", (0, 0, 1152, 1995)), cards=[("rising", CARD), ("dome", CARD), ("ember", CARD), ("dragon", CARD)]),
```

The star is out of view in the faces, the eye bands and the small ultimate card. It shows on the skill cards and, over the burning far hand, on the large portrait.

Moods changed: portrait2 is now the salute, 3 the profile, 4 the sparrow, 5 the crossed arms. If `Kit.cs` or `Hud.cs` picks a face by mood (shout, laugh, glare), check that it still fits.

Known small flaws, told to the owner: brighter sash on dragon and ember, no band on the visible upper arm in the sparrow picture.

Change for ASSETS.md: the card art of Lin was redrawn on 26 and 27 December 2026 in Google Flow with Nano Banana 2.1 (all files except `dome.png`, which is still from Nano Banana 3), from our own earlier pictures and our own prompts; enlarged to 2K by Flow. The rest of the entry stays true.

## Moving main avatar, test of 27 December 2026 (nothing in the project)

The owner asked for one of ours against one cheap Google video and paid for the video with 5 credits; balance now 245. Files in `moving-card/`. Waiting for the owner's choice.

- Ours: `live.py`, a trial renderer, not Unity code. Layers from Nano Banana 2.1, free, matching the card: her on green `Editing_woman_with_green_background_46a1d44b`, dragon alone `Edit_fire_dragon_and_ground_0f199745`, eyes closed `Modify_woman's_closed_eyes_bc21bac8` (all in `F:/`, ending in `_2K.png`). Loop of 6 s without a jump. The same bending of the picture can be written as a shader.
- Google: Omni 1.2 Flash, 360p, 5 s, the card as first and last picture, enlarged to 720p at no cost. 24 pictures a second, 3.1 MB, with a sound track that must be dropped. Small step at the loop: 5.4 against 3.0 to 3.8 between neighbouring pictures.

Second version of ours (`moving-card/live2.py`, `lin-mine-2.mp4`), because the first looked like one picture being bent: true cut-outs. Body without braid, flames and tassels `Remove_specified_parts_and_repaint_15076842`, braid alone `Red_braid_on_green_background_5d224d13`, face without side locks `Removing_strands_of_hair_95308769` (free, Nano Banana 2.1, `F:/..._2K.png`). Braid, side locks and one tassel hang on bones, the second tassel only slides, flames climb and break up, the eyelid slides down (34 pictures at 60 a second). Loop of 6 s without a jump. Still a trial renderer, not in Unity; waiting for the owner's opinion.

## Main avatar in the new art rule, moving, version 3 (27 December 2026)

The owner called version 2 "very good", said the cards are being redesigned and asked to take the change from Celeste's session. Source of the rule: `Design/celeste/style.md` on `claude/nostalgic-antonelli-1019ef` (thin lines, flat muted colours, white light from behind and above, light ground). Further wish of the owner: "body need to be layered as well. back arm, body, left arm ... also the dragon with flying out animation could be cool".

Pictures, all Nano Banana 2.1, free, `F:/..._2K.png`:
- new card `Editing_character_image_details_3894e602`, the same without fire on the fists `Editing_image_details_1fcce9a8`
- on green: complete `Editing_picture_background_green_e5ed7c35`, without braid and tassels `Editing_image_background_and_hair_a1775753`, without arms too `Editing_picture_background_and_arms_351008fc`, without side locks `Edit_picture_hair_removal_5eba1894`, eyes closed `Editing_picture_eyes_closed_c19cdadd`, near arm with its whole shoulder `Edit_picture_background_and_arm_0cd38bf8`
- dragon as a straight strip on blue `Fire_dragon_flying_left_45399cc2`

What we learnt:
- Restyling an old card works when the old card is attached as "ONLY the design" and its painting style is ruled out in words. Words alone lose her face and build.
- The painter cannot cut out a single part, but it can take parts away. "Both arms folded in front of her body, hidden by the torso" gives a clean body without arms. All such edits fit to the pixel.
- A dragon painted straight like a ruler can be laid along any path, so it can really fly.

`moving-card/live3.py`: frames 0 to 270 the entrance (the dragon is born from the far fist, sweeps before her, loops behind her), then a loop of 360 frames. Layers: ground, dragon behind, far arm, body, tassels, near arm, side locks, braid, fire, dragon in front, petals. Trial only, not in Unity.

Owner's wishes for version 3, 27 December 2026: a dark ground is fine for Lin because of the dragon (now deep wine red); light comes from the fire, but it must not change her skin colour. So skin, hair and clothes are not shaded by the fire; only the painted white edges are warm and the dragon glows on the ground. Her skin was lifted from the new painting's reddish tone to Lin's light peach (`skin()` in `live3.py`). Checked: 630 frames, no jump at the start of the loop or at its seam. Video `lin-mine-3.mp4`. Waiting for the owner's opinion. The still card in `Assets/Art/lin` is unchanged.

## Shipped: moving main avatar, version 4 (27 December 2026)

Owner on version 3: "look good. ship it for now. but need minor change on the dragon since the animation is really bad. so just let the dragon stay in the back. fix light, either reduce the effect of red light or remove it completely, only use the lighting direction. and red effect on the lighten part". Done: no entrance and no flight, the dragon only sways behind her; ground dark and nearly neutral, no red glow; the red of the fire only on the painted bright edges that face it.

On branch `claude/designer-ba6add`, folder `Assets/Art/lin/moving` (no .meta files yet, Unity makes them on import):
- `loop.mp4`: 720 x 1280, 30 frames a second, 6 s, repeats without a jump, no sound. Simplest way into the game: a VideoPlayer on the large card.
- `still.png`: one frame of it, for places where nothing should move and while the video loads.
- the layers as see-through pictures of 720 x 1280, `dragon-straight.png` as a strip, and `joints.json` with their order, bones, the dragon's path and the timing of the blink, for building it with bones or a shader later.
How each layer moves: `moving-card/live4.py`. Not done: the smaller cut-outs in `Assets/UI/Resources/Cards/lin`, `ASSETS.md`, anything in Unity or on the phone. Lin's other cards still have the old style.

## Third set: all of Lin's cards in the new art rule (27 December 2026)

Owner: "Yes, do the rest". All nine pictures in `Assets/Art/lin` replaced under their old names and size on `claude/designer-ba6add`; `.meta` files untouched. Not yet seen by the owner as a set. All Nano Banana 2.1 in Flow, enlarged to 2K, free; balance still 245.

| file | Flow name |
|---|---|
| portrait | `moving/still.png`, enlarged from 720 x 1280 |
| portrait2 | `Lin_performing_kung_fu_salute_d713181e` |
| portrait3 | `Lin_tightens_bracer_near_fire_05e2ca35` |
| portrait4 | `Kung_fu_fighter_holding_sparrow_c82c08eb` |
| portrait5 | `Lin_standing_with_crossed_arms_ad95c322` |
| ember | `Kung_fu_fighter_lunges_forward_2d780287` |
| rising | `Woman_forearm_with_fire_ribbon_c8149c67` |
| dome | `Spear_striking_stone_dome_with_982967ed` |
| dragon | `Editing_dragon_in_picture_a609d6cc` |

What we learnt: only the old card as reference and the style in words is better than old card plus new card as style (that came out flat). Several cards in one order work when each prompt names its one reference. "No halo, no red glow" is needed. The ultimate's dragon became one of pure fire by an edit with the main card as second picture. Skin moved to the light peach of the main card with `lin-skin-tone.py`.

For the main session: the areas in `Tools/cards.py` fit unchanged. Run `python Tools/cards.py` after the merge, or copy the trial cut from `lin-third-set-cut/` over `Assets/UI/Resources/Cards/lin` (it was not written there, that folder is not the designer's). `ASSETS.md` needs: the dome is now also from Nano Banana 2.1, and the folder `moving`.

## Neutral light: no fire tint on her (27 December 2026)

Owner: "rework. remove all fire tint coloring effect". The fire itself stays, but it colours nothing on her. White light from behind with pure white edges, skin fair light peach, hair clear crimson, cloth charcoal black, leather plain brown. All of Lin's cards were changed except the dome, which does not show her.

Way: one free edit per picture in Flow with Nano Banana 2.1, "EDIT the attached picture. Keep the drawing exactly. Change ONLY the colours and the light on the woman, so that nothing on her is tinted by the fire", followed by her true colours one by one. It lines up with the old picture to the pixel. `lin-skin-tone.py` is no longer needed. Balance still 245.

Moving card: `lin-moving-card-neutral.py` takes the shapes from the old green pictures and the colours from the neutral figure `main_green_6dc46e79`; hidden places get the nearest known colours. The fire light on her edges is gone from the script. 360 frames, no jumps, the seam is as smooth as the rest.

Files: `lin/neutral-light-originals` (WebP, original size). Rule for new pictures of Lin: never "warm orange edge", never "coral where light shines through".
