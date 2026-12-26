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
