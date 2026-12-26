# Hero Gacha: art storage

Copies of the art of Hero Gacha, kept apart from the game code so that nothing is lost if the PC breaks. This is the branch `art-storage`; it shares no history with the game. The originals stay where they were made.

Adding something: copy it in, add a line here (what, how made, approved or not), there is no limit for the whole folder (owner, 27 December 2026); only keep every single file below 50 MB, GitHub refuses files over 100 MB. Chosen pictures as PNG, others as WebP.

Never in here: pictures of other games or artists, MMD, VRM or Mixamo files, painter models, private things.

## Lin, the fighter

| Folder | What | Approved |
|---|---|---|
| `lin/in-game` | the nine pictures the game uses now, 1152 x 2048 | yes, on 27 December 2026 |
| `lin/second-set-originals` | the eight redrawn pictures of `in-game` at original size, 1536 x 2752 | yes |
| `lin/candidates` | the best of the softer redraw, original size | no, steps on the way to the second set |
| `lin/moving-card` | the main avatar in the new art rule as a moving card: `paintings` (original size), `layers`, the loop and a still. Made by `recipes/lin-moving-card.py` | yes, on 27 December 2026 |
| `lin/third-set-originals` | the other eight cards in the new art rule, 1536 x 2752, WebP to save space. Skin moved to the main card's tone afterwards with `recipes/lin-skin-tone.py` | not yet seen by the owner |
| `lin/neutral-light-originals` | the cards without any fire colour on her, and her main figure on green, 1536 x 2752, WebP. Replaces the third set except the dome. Moving card by `recipes/lin-moving-card-neutral.py` | not yet seen by the owner |
| `lin/first-set-originals` | the first set at original size, with two pictures that were not used | replaced, only the dome is still used |
| `lin/tries` | other tries of the redraw | no |

Made in Google Flow on 26 December 2026 with Nano Banana 3; the two `build-between-*` with Nano Banana 2.1, enlarged to 2K by Flow. The second set was made on 26 and 27 December 2026 with Nano Banana 2.1, enlarged the same way. The prompts are in `recipes/lin-flow-prompts.md`, the notes in `recipes/lin-art-notes.md`. The eight characters at the end of a file name are Flow's own. Google's star in the lower right corner must stay.

## Celeste, the healer

| File | What | Approved |
|---|---|---|
| `celeste/p-liorah-11.png` | the picture the owner chose as her base | yes, as the direction |
| `celeste/fine-p-liorah-11.png` | the same in 1248 x 1824 | same picture |
| `celeste/new/main-picture.png` | main picture in the new art style, 2K, Google Flow, Nano Banana 2.1 | yes, on 27 December 2026 |
| `celeste/new/model-sheet.png` | sheet for the 3D model: front, side, back, staff. In the back view the gap of the halo is missing, it belongs at the upper left there | yes, on 27 December 2026 |
| `celeste/new/portrait2.png` to `portrait5.png` | four more avatars: smile, looking back, quiet, wonder; 2K, Google Flow, Nano Banana 2.1 | yes, on 27 December 2026 |
| `celeste/new/third.png`, `sanctuary.png`, `vow.png`, `return.png` | skill cards Third Light, Sanctuary, Unbroken Vow, Return to Light; 2K, the same tool | yes, on 27 December 2026 |
| `celeste/new/sanctuary-square.png`, `vow-square.png`, `return-square.png` | the same skills painted as squares, 2048 x 2048, the same tool, prompts 36 to 38. Third Light stays a cut from `third.png` | yes, on 27 December 2026 |
| `celeste/moving-card/*.webp` | the six paintings behind her moving main card (and `hair-unused.webp`, a seventh one that was not needed), 2K, Google Flow, Nano Banana 2.1; packed without loss as WebP to save room. Recipe: `recipes/celeste-moving-card.py` and `celeste-moving-export.py`, prompts 34 and 35. The script reads the PNG files from `F:/`: turn these back into PNG first and set its FILES | the moving card, yes, on 27 December 2026 |
| `celeste/p-liorah-12.png` | second try of the same prompt | no |
| `celeste/old` | all other old pictures of her: small figures, coats, cards | no |

The prompts of `celeste/new` are in `recipes/celeste-flow-prompts.md`. Google's star must stay.

She was first called Liorah. Who she is: `Design/celeste/CELESTE.md` in the game's repository.

## Other heroes in the same style

`world/heroes/archer`, `knight`, `swordswoman`, `mage`: candidates for later heroes, none approved. The `fine-p-*` picture is the best start of each. Their old names in the recipes: archer Evander, knight Maren, swordswoman Rhosyn, mage Thessaly.

## How the painted pictures were made

On this PC, free, with `recipes/paint.py`: model Animagine XL 4.0 (`animagine-xl-4.0-opt.safetensors` from huggingface.co/cagliostrolab/animagine-xl-4.0, SHA-256 `6327eca98bfb6538dd7a4edce22484a1bbc57a8cff6b11d075d40da1afb847ac`), Python with torch 2.11.0+cu128, diffusers 0.39.0, transformers 4.57.6. `paint.py` expects the model beside it, the configuration folder of the model in `config`, and writes to `out`.

`python paint.py <job file> [part of a name]`; set `SMALL=1` to use about half the graphics memory. The number at the end of a file name is the seed, the part before it the job:

On the PC the job files lie in `D:/AnimeArt/jobs`.

| Pictures | Job file |
|---|---|
| `p-*` | `heroes.json` |
| `fine-p-*` | `third.json` |
| `c-*` | `chibi.json` (21, 22), `more.json` (31 to 33) |
| `a-*` | `poses.json` |
| `r-*` | `rigA.json`, `rigB.json` |
| `z-*` | `look3.json`, `look4.json`, `look5.json` |
| `b-*` | no job file found; they look like cleaned copies of the matching `z-*big` picture |

`look.json` holds earlier tries (`q-*`) of the same look, whose pictures are not kept here.
