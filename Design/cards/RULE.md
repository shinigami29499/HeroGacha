# The rule for every hero card

Owner, 29 December 2026: "Need to set ground rule for head position to be exactly same position in card, weather the emation or direction. From there start filled in other detail." and "the level of detail in art need to match". It holds for every hero, also for new ones.

## 1. The mark: where the head sits

Card 720 x 1008 (5:7). Guide picture: `waiting/mark-guide.png`; laid over every card: `waiting/mark-over-all.jpg`.

| What | On the card | As a share |
|---|---|---|
| Middle between the eyes, across | x = 360 | 50 % of the width |
| Middle between the eyes, down | y = 264 | 26.2 % of the height |
| Height of the head, top of the hair to the chin | 214 | 21.2 % of the height |

- It is the same whatever the face shows and wherever the head turns or tilts. The point is always the middle between the two eyes, closed eyes too.
- What sits on the head does not count: halo, horns, flower, headband, bow.
- A head may be off by 4 pixels at most.
- Evamor: Eva's head is on the mark, Mor stands behind her.
- **The picture model never decides the place.** Each hero is drawn larger than the card, with room on all sides. The eyes, the top of the hair and the chin are measured once in the big picture and written into `mark.json`. `python mark.py cut` cuts the card, `check` finds the eyes again by their colour and says how far each head is off, `guide` lays the frame over all of them.
- The hero page, the story scene and the face pictures are cut from the same big picture by the same mark.

## 2. The style: Lielle's picture

The standard is the first picture of the owner's sheet, `D:\AnimeArt\HeroGacha\rapier\draft\rapier2-hush-24.png`, painted on our own PC with Animagine XL 4.0. Owner: "lielle art is more of my style".

- **Flat and calm.** Two or three tones for each thing, hard edges between light and shade. No soft gradients, no gloss, no glow haze, no painted texture.
- **Thin lines** in a dark colour of the thing itself, never a thick black outline.
- **One light from behind and above.** The face lies partly in shade, with bright edges on hair, shoulder and cloth.
- **One narrow family of colours** for each hero, taken from their theme, with one strong accent (Lielle: pale blue and white, accent dark blue).
- **Rich in shape, not in finish.** Layers, folds, scalloped or trimmed edges, ribbons, seams, small ornaments. No card may look plainer or busier than the next: judge the five side by side at the same size.
- **Hair** in large sweeping locks that stream to the sides, with a few loose strands.
- **Body:** a clearly grown woman, slim, small head, long legs, with a turn in hips and shoulders. Never stiff, never sexualised.
- **Ground:** one plain quiet tone in the hero's colour, one simple sign behind at most.
- Only the way of drawing is shared. Every hero keeps their own face, hair, clothes and weapon.

## 3. How a card is made

1. **Local base.** `D:\AnimeArt\HeroGacha\cards-xl\paint_cards.py`, one job file for each hero in `cards-xl\jobs`. The style words, the settings and both passes stay as in the first picture; only the words about the hero change. Needs the heavy lock.
2. **Mending in Google Flow**, 0 credits, only a spot: a hand, a weapon, a costume piece, a wider rim. The spot is laid back with a mask, so that line, shading and colour of the local picture stay. Banana keeps the style of the picture it starts from; from words or side pictures alone it falls back into its own thick line (tried on 29 December with Lin and Celestia).
3. **Measure, cut, check** with `mark.py`.
4. Nothing goes into the game before the owner has seen it.

**Fixed settings:** Animagine XL 4.0, EulerAncestral, 28 steps, guidance 5.5, second pass 1.5 times larger with strength 0.4, the quality words and the list of unwanted things in `paint.py`.

**Fixed style words:** backlighting, rim light, muted colors, flat color, thin lineart, anime coloring, simple background; shaded face; "1girl, solo, original, mature female, adult, tall woman, long legs, slender, small head" at the start, "cowboy shot" at the end.

## 4. Recipes of the chosen pictures

| Hero | Base | Mended |
|---|---|---|
| Lielle | `rapier/jobs/drafts2.json`, job `rapier2-hush`, seed 24, 832 x 1472, second pass 1.5 | rim and rapier in Flow with Nano Banana 2.1; `cards-xl/lielle_big.py`, `lielle_hilt.py` |
