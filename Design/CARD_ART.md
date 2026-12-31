# Card art: how to create or change a card picture

Owner, 1 January 2027: "document this workflow. so next time if I request create or change art card they should know what to do. importance, do not change given outfit, allow score >90% correct".

Use this whenever the owner asks to create or change a hero's card art.

## Use only "0 - All in one"

Owner, 1 January 2027: "only use all in one. nothing else, do not create or modify flow, do not invent word that change outfit, age, add more, too much detail which is not given originally".

- Card art is made with the workflow **0 - All in one** and no other workflow or tool.
- Do not create a workflow and do not modify this one: no added, removed or rewired boxes, no new or edited nodes or scripts. Only fill in its boxes.
- **The description says only what the given picture shows.** No invented words that change the outfit or the age, add a thing, or add detail that was not given. When unsure whether something is there, leave it out. Keep the style words already in the workflow as they are.
- If this workflow cannot do what was asked, say so. Do not work around it.

## Two rules that decide whether a picture passes

1. **The given outfit does not change.** Every garment, colour, ornament and weapon the owner gave is there, in the same place and shape. A missing, added or redrawn piece fails the picture, however good the rest looks.
2. **More than 90% correct** against what was given (outfit, pose, face, hair, expression) and against the style. Grade by eye, side by side, piece by piece, and tell the owner the score and every difference seen. Under 90%: change the settings and draw again. Never call it 90% without looking.

Heroes are adults and never sexualised. Keep `nsfw` and `child, loli` in "Avoid". Body ratio 7 heads or more; 6 gave a childlike face.

The style picture is someone else's artwork: it is a colour and style reference only and never ships. It is at `D:/AnimeArt/comfy-style/style_ref.webp`, not in Git.

## Setup (on the owner's PC)

- Start: `D:/AnimeArt/comfy-style/Start ComfyUI.bat`, then http://127.0.0.1:8188. Not the Comfy Desktop app.
- Model: WAI-illustrious-SDXL v17.0 (ASSETS.md). Results: `D:/AnimeArt/comfy-style/out`.
- Workflow (press `W`): **0 - All in one**.
- Copies of the workflows, own nodes and helper scripts: `Tools/comfy-style/`. To rebuild, put `custom_nodes/*.py` in ComfyUI's `custom_nodes`, the workflows in `user/default/workflows`, the rest in `D:/AnimeArt/comfy-style`.
- To run without the page: post `all-in-one-api.json` to `/prompt`.

## Generation flow: at least three passes

Owner, 1 January 2027: "make sure each art generated (if requested for card art) need to run minimum 3 time, each after take lastest final result as base input. expect no bg, no white space b2. then run remove background in google ai (not flow) again before generate 4 view tpose (if requested)".

1. **Pass 1:** the owner's picture in STEP 1, run **0 - All in one**.
2. **Pass 2 and 3:** put the newest result in STEP 1 and run again. Three passes at least; more if it still fails.
3. **Check the last result against the owner's original picture**, never only against the pass before it: changes add up over the passes. If the outfit drifts, lower `denoise_art` and start again from the original.
4. **No background and no leftover white:** nothing white left around the figure or in the gaps of the hair, arms and clothes. Look at it on a dark ground, where white leftovers show.
5. **Only if a 4-view T-pose sheet is asked for:** first remove the background once more with Google AI (the Gemini app, **not Flow**), then make the sheet from that picture. This step is the one exception to "only All in one". "0 - All in one" cannot draw the sheet itself. If Google AI cannot be used without paying or signing in, ask the owner to do that step.

## "0 - All in one"

| Box | Set |
|---|---|
| STEP 1: character art | the owner's picture |
| STEP 2: description | only what the picture shows: hair, face, outfit pieces, pose, what she holds. Short, nothing invented. Always replace the old text. |
| `denoise_art` | **0.35 to 0.5**. Lower keeps the outfit. |
| OPTIONAL: pose sketch (`use_sketch`) | off unless asked (see below) |
| WEAPON 1 and 2 | off unless a weapon picture is given; put the grip on a closed hand |
| BODY RATIO | `heads` 7; works only on a full figure on a plain background, else it leaves the picture alone |
| Match colour `strength` | 0.1 for a white or plain picture (higher turned skin pink), up to 0.8 for a scene |

The result is a transparent PNG. Look at it for pale fringes around hair and sleeves, hands, and weapons.

Less oily skin: add `shiny skin, oily skin, glossy skin, specular highlight` to the "Avoid" box. Nothing else.

## What breaks the outfit rule (avoid on a given outfit)

- `denoise_art` above 0.5 redraws garments. At 0.75 ornaments and layers changed.
- A pose sketch draws from the sketch, not from the art: the outfit will not be kept. Leave it off unless the owner gives a sketch and asks, and tell them so first.
- Changing only the outfit, or keeping it in a new pose, is not possible yet: paint-over (inpaint) is not built, and IP-Adapter is not downloaded (needs the owner's yes).

If the redraw cannot pass both rules, say so and use the owner's picture as it is (cut out, never repainted) rather than ship a changed outfit.

## Putting the card in the game

As `make_card.py` under `D:/AnimeArt/HeroGacha/work/lin-owner-2026-12-31/` does it: card, rail, face and fight pictures. Keep the source picture and the accepted result in `D:/AnimeArt/HeroGacha/work/<hero>-owner-<date>/`.
