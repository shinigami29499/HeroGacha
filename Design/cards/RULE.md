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
- **A pair counts as one head** (owner, 29 December 2026: "Twine position so that mid view can see both char"). For Evamor the mark is the middle between the two faces: x = 360, their eyes near y = 264. Both faces and upper bodies stand close together in the middle, so that every narrow or square piece the game cuts out of the middle still shows both sisters. Each of the two heads is about 190 high instead of 214, so that both fit.
- **The picture model never decides the place.** Each hero is drawn larger than the card, with room on all sides. The eyes, the top of the hair and the chin are measured once in the big picture and written into `mark.json`. `python mark.py cut` cuts the card, `check` finds the eyes again by their colour and says how far each head is off, `guide` lays the frame over all of them.
- The hero page and the story scene get their own standing drawings, never a piece cut out of a card (section 5).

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

Everything is painted on our own PC, in `D:\AnimeArt\HeroGacha\cards-xl`; needs the heavy lock.

1. **Beside Lielle.** `paint_style.py` paints the hero and the first Lielle picture (seed 24) at the same time; while painting, the hero also looks at her picture and takes over line, shading and the richness of the cloth (the published StyleAligned method; nothing downloaded, nothing trained). `share` says how much: 0.45 to 0.6. At 1.0 the hero also takes over her white.
2. **Own colours and the place of the head.** The first result has the right drawing but too much of Lielle's colour. A small script (`lin_start.py`, `nashira_start.py`, `celestia_start.py`, `evamor_outfit.py`) gives cloth, hair and ground their own colours, puts missing things in roughly (horns, staff, rose) and sets the head to the mark. Step 1 is then painted again from that picture, strength 0.5 to 0.65.
3. **Small repairs** (`lin_fix.py`, `nashira_fix.py`, `celestia_fix.py`, `evamor_fix.py`), a face alone with `paint_part.py`.
4. **Fine pass**, 1.5 times larger, strength 0.33 to 0.4 (`paint_over.py`), then `finish.py`. The big originals are `lin.png`, `celestia.png`, `lielle.png`, `nashira.png`, `evamor.png`.
5. **Measure, cut, check** with `mark.py`, and look at every face enlarged.
6. Google Flow only mends a spot, laid back with a mask. Banana keeps the style of the picture it starts from; from words alone it falls back into its own thick line.
7. The finished card goes into the game as one set with everything cut from it (`hero_set.py`, Evamor: `Tools/evamor_art.py`); the owner judges it there (29 December 2026: "Put ingame dont ask me, i review ig").
8. **Small faces:** eyes, brows and mouth are drawn roughly on the hero's own card face first (`celestia_moods.py`, `lin_moods.py`), then repainted at 0.35 to 0.45 with `paint_part.py`. Words alone change too little.
9. **Skill pictures are signs, not portraits** (owner, 29 December 2026: "Putting dont put too much char inside. Likr a wholr face is actually bad. Maybe full body but in far view is okay"). One bold thing that shows what the skill does, large in the square, readable at 90 points. No face; a hero only small and whole, seen from afar, or a hand. One ground colour for each hero (Evamor grey violet, Lin red, Celestia dawn, Lielle blue). Things that come back: white flame = Mor, black flower = Eva, white lotus = Celestia's light, white lily = Lielle. `icons.py` draws the starts and shows them at 90 points; `icon_jobs.py` writes the job; then `paint_style.py` with `"square": 1`, share 0.5, strength 0.34 to 0.50. The main sign stays in the middle two thirds, because the fight also shows a narrow cut of the ultimate.
10. **Sizes** (the limit for the phone is lifted, 29 December 2026): card and portrait 1336 x 1872, squares 1024, fight sheet 2048, small faces 512, standing figure 1024 x 2048. `hero_set.py` and `evamor_set.py` put a whole set in. A lower graphics level leaves out the largest mipmap.

**The clothes are the ones the owner gave.** Compare them piece by piece with the hero's sheet before a picture is shown. No long gowns or trains that the sheet does not have: the motion team has to move them (owner, 29 December 2026: "Eva twin art need to use my given outfit. Shorter long dress. So motion team dont suffer").

**Celestia's face** is open and bright: no face shadow, open round eyes, a soft smile (owner on the old one: "weird face"). The words "shaded face" stay out of her pictures.

**Fixed settings:** Animagine XL 4.0, EulerAncestral, 28 steps, guidance 5.5, the quality words and the list of unwanted things in `paint.py`.

**Fixed style words:** backlighting, rim light, muted colors, flat color, thin lineart, anime coloring, simple background; "1girl, solo, original, mature female, adult, tall woman, long legs, slender, small head" at the start, "cowboy shot" at the end.

## 4. Recipes of the chosen pictures

All seeds are 24. The job files with the full words are in `cards-xl\jobs`.

| Hero | Beside Lielle | From the own colours | Fine pass |
|---|---|---|---|
| Lielle | the first picture itself: `rapier/jobs/drafts2.json`, `rapier2-hush`, 832 x 1472 | | 1.5; rim and rapier in Flow with Nano Banana 2.1 (`lielle_big.py`, `lielle_hilt.py`) |
| Lin | `style1.json`, share 0.6 | `style4.json`, share 0.6, strength 0.5; fire and dragon ring `lin_fire_fix.py` | `block3-fine.json`, `lin-fine3`, 0.35 (`lin-new.png`) |
| Celestia | `style1.json`, share 0.6 | `style7.json`, share 0.5, strength 0.65 | face 0.6, `fine-all.json` 0.33; sky of the dawn and clean edges by hand (`celestia_dawn.py`, `celestia_rim.py`, `celestia_edge.py`: `celestia-final.png`) |
| Nashira | `style1.json`, share 0.6 | new pose `nashira2_start.py`, `nashira3_fix.py` | `block3-fine.json`, `nashira-fine3`, 0.38, then `nashira_done.py` (`nashira-new.png`) |
| Evamor | from `waiting/card-evamor.png`, which has the owner's outfit | pair `evamor_pair.py`, Mor as a spirit `evamor_spirit.py`, `evamor_spirit_fix.py` | `block3-fine.json`, `spirit-fine`, 0.36 (`evamor-new.png`) |

## 5. The standing drawing for the hero page

Owner, 29 December 2026: "Art card look bad whn cut out to plcae in hero". A card is a painting with a ground; it is never cut out.

- **A drawing of its own** from the same recipe: the whole figure from the hair to the boots, room on every side, nothing cut off.
- **No effects** in the figure or at the edge: no fire, water, halo, petals or glow. If one is wanted, it is a separate layer.
- **Plain green ground**, because no hero wears green. The first try with words alone (`stand1.json`) gave Lielle a long train and dark legs; the standing drawings start from a picture that already has the right clothes, like the cards.
- **Cut** with `cards-xl\cut_stand.py`: it measures how much of the green shines through each pixel and takes that share out, also between the strands.
- **One canvas for all**, 1100 x 2300: middle between the eyes at x 550, y 332, head 270 high.
- **Look before handing over:** the script lays the figure on dark and on light, shows four places of the edge enlarged, and counts green pixels that are left.
