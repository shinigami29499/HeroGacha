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
