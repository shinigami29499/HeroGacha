# Background art: one style, one flow

Owner, 1 January 2027, the rule (`CLAUDE.md`): every story background, theme picture, menu background and battle ground is made with this flow, and the flow is really run.

The first order: "refer all in one style. build a flow to generate story background. art theme, screen background. ingame battle top down view environment. do live test so I can view as well".

## The style

Anchors: the owner's hero cards and sheets of 1 January 2027 (`D:/AnimeArt/HeroGacha/work/*-owner-2027-01-01*/`) and `D:/AnimeArt/comfy-style/style_ref.webp`. The style picture is somebody else's artwork: it is looked at, never put into a background and never shipped.

A background is the quiet partner of the card: the card is crisp and sharp, the place behind it is soft.

1. **Painted anime.** Soft gradient shading, thin delicate lines, no hard black outlines, no photograph, no 3D render.
2. **Soft warm light** from the side or behind, a gentle rim light, deeper distance paler and bluer.
3. **Large simple shapes.** One thing to look at. Small detail only near that thing.
4. **Calm where something stands on it:** the lower third of a story picture, the left side of a menu picture, the middle of the battle ground. Calm there means less contrast than a figure has.
5. **One mood, all the way** (the game's theme, "1 or 10 never in middle"): very still and tender, or very dramatic.
6. **No people, no animals, no writing.** Only fantasy things: no modern or technical things.

Colours of the four places (from the owner's lore of 1 January, `Design/story/OWNER.md`, last parts; the pictures themselves are our proposal):

| Place | Colours | Light | Things |
|---|---|---|---|
| Gold kingdom, holy city | ivory and gold, pale blue sky | sunrise | domes, spires, broad stairs, golden banners |
| Silver kingdom | silver, lavender, deep blue | moonlight | still lake, silver towers, mirror images |
| Red kingdom | red stone, crimson, dark bronze | ember dusk | cliff fortress, braziers, training yard, sparks |
| Hidden village | pale jade, soft grey | morning mist | bamboo, wooden houses, sword practice posts |

## The flow

**Where:** ComfyUI (`D:/AnimeArt/comfy-style/Start ComfyUI.bat`, http://127.0.0.1:8188), press `W`, folder **Backgrounds**:

| Workflow | For | Size | In the game |
|---|---|---|---|
| 1 Story background | a place in the story | 2048 x 944 | `Assets/UI/Resources/Places/<place>.jpg`; which chapter shows which: `Views` in `Assets/Game/HudScene.cs` |
| 2 Theme art | a picture of the world | 2560 x 1440 | no slot yet |
| 3 Menu screen background | behind a menu; the left stays empty | 2592 x 1080 | `Assets/Art/menu/menu-bg.png` |
| 4 Battle ground, seen from above | the floor of the fight, 20 x 14 m, left edge meets right edge | 2560 x 1792 | `Assets/Stage/ground.png` |
| 5 From a picture | the same place again: another hour, weather or view | twice the pixels of the given one | as the one it replaces |

**To make a new one:** change only the box **SUBJECT** and press Run. Every run gives a new picture. To keep one and change a word, set "control after generate" to *fixed*. Results: `D:/AnimeArt/comfy-style/out/backgrounds`.

A good subject names the place, three or four things in it, the time of day and the colours. Do not write style words there: they are already in the workflow. Say "ivory" or "pale" for stone, not "white": "white" draws snow.

**5 From a picture:** choose the picture in **PICTURE**, say in SUBJECT what it should show, and set two numbers. HOW FAR (the `denoise` of the first Draw box): 0.35 the same picture repainted, 0.55 the same place in another light, 0.75 the same colours and a new view. KEEP COLOURS: 0 the subject's colours, 1 the picture's. For another hour of the day, above all night from a day picture, set KEEP COLOURS to 0: at the saved 0.3 a "night" came out with a moon and lanterns but still as bright as day (`from-village-night-11.png`).

The flow waits while somebody else is drawing in ComfyUI: cards go first.

## One place, one look

`Design/backgrounds/PLACES.md` lists the story's places (39: all 102 chapters, and the red fortress and hidden village, which have no chapter yet). Each has **look** words for its views, **tone** colours for its battle floor and one seed. Draw them with `backgrounds.py place <id>[,<id>] story,ground`; the pictures land in `.../backgrounds-2027-01-01/places/<id>-story|ground-<seed>.png`, and the story picture is the place's reference. A new picture of a place (night, rain, ruin) is made from that reference with workflow 5. A new place, or a changed one: edit its row in `Design/backgrounds/make_places.py` and run it. The floor's layout picture takes the place's two colours, and paving only where the place is paved.

What would keep a place closer still, not installed (the owner's yes is needed): IP-Adapter Plus for SDXL (`ip-adapter-plus_sdxl_vit-h.safetensors`, about 850 MB, with its image encoder CLIP-ViT-H, about 2.5 GB, and the node ComfyUI_IPAdapter_plus) carries a place's look into a new view; a ControlNet for lines (xinsir `controlnet-union-sdxl` promax, about 2.5 GB) keeps the exact buildings at another hour.

The battle ground is painted flat from above. The game's camera adds the slant (44 degrees), so never ask for perspective. A picture of the layout (`ground_layout.png`, made by the script) keeps the view from above and the paved lane in the middle. So that the floor repeats from left to right, it is drawn in stages, and between two stages the half finished picture is shifted by half its width, so the sides are drawn in the middle too. The layout of an earth floor has stones, pebbles and cracks with dark outlines: a flat colour in the layout comes out as flat paint.

A floor's subject names only what lies flat on the ground, and its colours. Name paving stones when the floor has them ("large irregular flagstones, visible joints"), or they are painted away. No fire, embers or night (they were drawn as a whirlpool of fire in the middle), no buildings, carts, lamps, hedges or fences. The floor is drawn evenly bright, as under a cloudy noon sky: the game adds night, lamps and shadows, so a dark picture turns black. Things that stand up, tall grass too, are modelled in 3D. To see the picture as the camera will:

    E:/Tool/ComfyUI/ComfyUI/ComfyUI/.venv/Scripts/python.exe -I Tools/comfy-style/backgrounds.py preview <ground.png> <out.jpg>

The white shapes in the preview show where fighters would stand and how large they are.

A place can differ from the rest in `make_places.py`: `even` floors are one material over the whole height (no soft edge bands), `SEEDS` gives one picture its own seed, `AVOIDS` names words to keep out of one picture. Snow is drawn closest to its layout, or its wind ridges are smoothed away.

What goes wrong, from drawing the first chapters: a word can be taken literally ("fork" of a road painted a table fork, "candle wax" a candle, "patches of rock" black stones); a plain smooth floor can get a small animal painted on it; a scene of fire can come with a painted paper margin; mornings and evenings can get snow. Look at every picture. A small flaw is cheaper to cut off or cover with a piece of the same floor than to draw again (done once each: `lin-village-story-221.png`, `valley-road-ground-234.png`; the untouched ones end in `-raw.png`).

**Without the page:** `backgrounds.py draw story|theme|menu|ground "subject" --seed 7 --name gold`, through `.claude/scripts/heavy.py --need 8`, because drawing is a heavy job. It unloads ComfyUI's models when it ends (they hold about 11 GB that builds need); after drawing in the page, `backgrounds.py free` does the same. `backgrounds.py save` writes the five workflows again (after a change of the script) into ComfyUI and into `Tools/comfy-style/workflows/Backgrounds/`.

Model: WAI-illustrious-SDXL v17.0, the same as for the cards (`ASSETS.md`).

## Refining (optional)

A draft may be refined with Nano Banana 3 (`edit_image`, the draft as the picture; on 1 January 2027 the tool answered "API key not valid", so nothing has been refined yet; Google Flow is the other way, `Teams/design.md`): "Repaint this background as a finished anime game painting: keep the composition, the view and the colours; clean up broken architecture and muddy detail; soft warm light, delicate thin lines; no people, no text." It costs about $0.05 for a 2K picture, so only for a picture that is going into the game.

## Before a picture goes into the game

Look at it large and at phone size (2000 x 923): no person, no writing, no broken building, nothing sharper than the heroes. None of these sizes is a power of two, so on Android such a picture stays uncompressed if it has mipmaps: see `Teams/release.md` before adding one. A battle ground: seen through `preview`, and the two side edges laid next to each other.
