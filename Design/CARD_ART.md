# Card art: how to create or change a card picture

Owner, 1 January 2027: "document this workflow. so next time if I request create or change art card they should know what to do. importance, do not change given outfit, allow score >90% correct".

Use this whenever the owner asks to create or change a hero's card art.

## Two rules that decide whether a picture passes

1. **The given outfit does not change.** Every garment, colour, ornament and weapon the owner gave is there, in the same place and shape. A missing, added or redrawn piece fails the picture, however good the rest looks.
2. **More than 90% correct** against what was given (outfit, pose, face, hair, expression) and against the style. Grade by eye, side by side, piece by piece, and tell the owner the score and every difference seen. Under 90%: change the settings and draw again. Never call it 90% without looking.

Heroes are adults and never sexualised. Keep `nsfw` and `child, loli` in "Avoid". Body ratio 7 heads or more; 6 gave a childlike face.

The style picture is someone else's artwork: it is a colour and style reference only and never ships. It is at `D:/AnimeArt/comfy-style/style_ref.webp`, not in Git.

## Setup (on the owner's PC)

- Start: `D:/AnimeArt/comfy-style/Start ComfyUI.bat`, then http://127.0.0.1:8188. Not the Comfy Desktop app.
- Model: WAI-illustrious-SDXL v17.0 (ASSETS.md). Results: `D:/AnimeArt/comfy-style/out`.
- Workflows (press `W`): **0 - All in one** and **4 - Pose from stick figure**.
- Copies of the workflows, own nodes and helper scripts: `Tools/comfy-style/`. To rebuild, put `custom_nodes/*.py` in ComfyUI's `custom_nodes`, the workflows in `user/default/workflows`, the rest in `D:/AnimeArt/comfy-style`.
- To run without the page: post `all-in-one-api.json` to `/prompt`.

## "0 - All in one"

| Box | Set |
|---|---|
| STEP 1: character art | the owner's picture |
| STEP 2: description | hair, face, **every outfit piece**, pose, what she holds. Always replace the old text. |
| `denoise_art` | **0.35 to 0.5**. Lower keeps the outfit. |
| OPTIONAL: pose sketch (`use_sketch`) | off unless asked (see below) |
| WEAPON 1 and 2 | off unless a weapon picture is given; put the grip on a closed hand |
| BODY RATIO | `heads` 7; works only on a full figure on a plain background, else it leaves the picture alone |
| Match colour `strength` | 0.1 for a white or plain picture (higher turned skin pink), up to 0.8 for a scene |

The result is a transparent PNG. Look at it for pale fringes around hair and sleeves, hands, and weapons.

Less oily skin: add `shiny skin, oily skin, glossy skin, specular highlight` to "Avoid", `matte skin, soft flat shading` to the style words, cfg about 4.

## What breaks the outfit rule (avoid on a given outfit)

- `denoise_art` above 0.5 redraws garments. At 0.75 ornaments and layers changed.
- A pose sketch or **4 - Pose from stick figure** draws from the sketch or from text, not from the art: the outfit will not be kept. Use them only for new designs, or tell the owner first.
- Changing only the outfit, or keeping it in a new pose, is not possible yet: paint-over (inpaint) is not built, and IP-Adapter is not downloaded (needs the owner's yes).

If the redraw cannot pass both rules, say so and use the owner's picture as it is (cut out, never repainted) rather than ship a changed outfit.

## Putting the card in the game

As `make_card.py` under `D:/AnimeArt/HeroGacha/work/lin-owner-2026-12-31/` does it: card, rail, face and fight pictures. Keep the source picture and the accepted result in `D:/AnimeArt/HeroGacha/work/<hero>-owner-<date>/`.
