# Background art: one style, one flow

Owner, 1 January 2027: "refer all in one style. build a flow to generate story background. art theme, screen background. ingame battle top down view environment. do live test so I can view as well".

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
| 1 Story background | a place in the story | 2048 x 944 | `Assets/UI/Resources/Places/*.png` |
| 2 Theme art | a picture of the world | 2560 x 1440 | no slot yet |
| 3 Menu screen background | behind a menu; the left stays empty | 2592 x 1080 | `Assets/Art/menu/menu-bg.png` |
| 4 Battle ground, seen from above | the floor of the fight, 20 x 14 m, left edge meets right edge | 2560 x 1792 | `Assets/Stage/ground.png` |

**To make a new one:** change only the box **SUBJECT** and press Run. Every run gives a new picture. To keep one and change a word, set "control after generate" to *fixed*. Results: `D:/AnimeArt/comfy-style/out/backgrounds`.

A good subject names the place, three or four things in it, the time of day and the colours. Do not write style words there: they are already in the workflow.

The battle ground is painted flat from above. The game's camera adds the slant (44 degrees), so never ask for perspective. A picture of the layout (`ground_layout.png`, made by the script) keeps the view from above and the paved lane in the middle. To see the picture as the camera will:

    E:/Tool/ComfyUI/ComfyUI/ComfyUI/.venv/Scripts/python.exe -I Tools/comfy-style/backgrounds.py preview <ground.png> <out.jpg>

The white shapes in the preview show where fighters would stand and how large they are.

**Without the page:** `backgrounds.py draw story|theme|menu|ground "subject" --seed 7 --name gold`, through `.claude/scripts/heavy.py`, because drawing is a heavy job. `backgrounds.py save` writes the four workflows again (after a change of the script) into ComfyUI and into `Tools/comfy-style/workflows/Backgrounds/`.

Model: WAI-illustrious-SDXL v17.0, the same as for the cards (`ASSETS.md`).

## Refining (optional)

A draft may be refined with Nano Banana 3 (`edit_image`, the draft as the picture): "Repaint this background as a finished anime game painting: keep the composition, the view and the colours; clean up broken architecture and muddy detail; soft warm light, delicate thin lines; no people, no text." It costs about $0.05 for a 2K picture, so only for a picture that is going into the game.

## Before a picture goes into the game

Look at it large and at phone size (2000 x 923): no person, no writing, no broken building, nothing sharper than the heroes. A battle ground: seen through `preview`, and the two side edges laid next to each other.
