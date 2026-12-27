# Celeste card art: notes from the designer

State on 27 December 2026: the owner approved the whole set ("good ship it"). All nine files are in `Assets/Art/celeste`, 1152 x 2048, with their .meta files. The 2K originals are in `D:/AnimeArt/HeroGacha/celeste/new`.

All pictures: Google Flow, Nano Banana 2.1, 0 credits (245 before and after), 1K, enlarged to 2K by Flow when saved, then `card.py` makes 1152 x 2048. Prompts: `prompts.md`, numbers 26 to 33.

| Name in the project | Name in Flow | Shows |
|---|---|---|
| portrait | `Edit background and clothing det...` | main picture, side view, wonder |
| portrait2 | `Woman holding staff and lotus` | front, small smile |
| portrait3 | `Woman holding staff looking back` (the later one, staff at the left) | looks back over her shoulder |
| portrait4 | `Woman holding lotus spell illust...` | eyes closed, quiet |
| portrait5 | `Woman holding staff and looking ...` | looks up, joy |
| third | `Heroine casting light magic` | Third Light |
| sanctuary | `Editing heroine in picture` (the newer, blonde one) | Sanctuary |
| vow | `Woman stopping sword with crystal` | Unbroken Vow |
| return | `Edit skill card warrior` | Return to Light |

## Crop areas

x, y, width, height in pixels of 1152 x 2048, y from the top. Tried on the saved files with the script of `main`, no area is stretched: `crops-trial.png`. This entry replaces the old one of celeste, `source` goes away.

```python
"celeste": dict(
    faces=[("portrait", (250, 155, 600, 897)), ("portrait2", (279, 203, 600, 897)), ("portrait3", (241, 238, 600, 897)), ("portrait4", (353, 230, 600, 897)), ("portrait5", (283, 296, 600, 897))],
    eyes=[("portrait", (198, 329, 700, 258)), ("portrait2", (228, 359, 700, 258)), ("portrait3", (191, 415, 700, 258)), ("portrait4", (303, 440, 700, 258)), ("portrait5", (233, 465, 700, 258))],
    skill=("sanctuary", (76, 380, 1000, 1000)), ultimate=("return", (116, 340, 920, 1369)),
    portrait=("portrait", (0, 0, 1152, 1995)), cards=[("third", CARD), ("sanctuary", CARD), ("vow", CARD), ("return", CARD)]),
```

## Small flaws that are left

- The gap of the halo is not always at the same place: right in portrait, portrait2 and return, at the top in portrait4 and vow, with a ray beside it in portrait3, hidden or missing in portrait5, third and sanctuary.
- The robe is bluer in the main picture than in the other avatars.
- Google's star is visible in the dark text area of the skill cards. It must stay.

## Text for ASSETS.md

- **Card art of Celeste** (`Assets/Art/celeste`): made on 27 December 2026 in Google Flow with the picture model Nano Banana 2.1, from the owner's own picture of her (painted on this PC with Animagine XL 4.0), a style picture given by the owner and our own drawings and prompts; enlarged to 2K by Flow. The terms, the invisible SynthID mark and Google's visible star are as described at the card art of Lin.

## Moving main avatar, approved by the owner on 27 December 2026 ("Yes, ship it")

In `Assets/Art/celeste/moving`, in the format of Lin's folder, with .meta files: `loop.mp4` (720 x 1280, 30 a second, 6 s, repeats without a jump, no sound), `still.png`, the layers as see-through pictures and `joints.json` with order, joints, waves and blink. `moving_export.py` makes the layers; laid on each other at rest they differ from the approved figure by 0.77 of 255 on average, only along thin edges. The entrance is only in `moving-card.mp4`. In the game: `Tools/moving.py` packs the layers for the card, `Puppet.cs` moves it; only the loop is used, not the entrance.

The owner asked for the main card to be animated in the way of Lin's. `moving_card.py` draws it, `moving-card.mp4` shows the entrance and two rounds of the loop (720 x 1280, 60 pictures a second), the loop alone is `loop.mp4`.

- Entrance, 170 frames: eyes closed, sparks gather over her palm, the flower opens, the halo lights up from its gap round, she opens her eyes. Loop, 360 frames: breathing, hair as a slow wave, sleeves and hem, tassel, staff in her hand, flower and magic circle, two blinks, petals.
- Layers in `F:/`, painted from the main picture (prompts 34 and 35), they lie on each other to within 0.3 pixels: `606da443` figure, `21b59456` body, `5ccf7da4` arms with staff, `e6d9ddc3` closed eyes, `44daf1fc` hall, `b934d26e` halo with flower. The same six are in the art storage, `celeste/moving-card`, as WebP without loss.
- Learnt: inside, use the approved picture itself and only the edges from the cut-outs, so her face and colours stay exactly the same. Let each limb reach some way under the part above it with the same picture there, then no seam can open.
- Checked: all 530 frames, no jump at the start of the loop or at its seam (0.32 against 0.29 on average between neighbouring frames, 0.35 at most). Not tried in Unity or on the phone.

Text for ASSETS.md: `Assets/Art/celeste/moving` comes from the same main picture; its layers were painted with Nano Banana 2.1 in Google Flow and moved by our own script `Design/celeste/moving_card.py`.

## Square skill pictures, approved by the owner on 27 December 2026 ("ship")

`Assets/Art/celeste/sanctuary-square.png`, `vow-square.png`, `return-square.png`, each 2048 x 2048, the untouched files from Google Flow (Nano Banana 2.1, prompts 36 to 38). Third Light stays the cut from `third.png`: in small size its hand and face are bigger there. `board-squares.png` shows old and new.

Entry for `cards` of `celeste` in `Tools/cards.py`, tried in a scratch folder, nothing is stretched:

    cards=[("third", (60, 170, 1000, 1000)), ("sanctuary-square", (0, 0, 2048, 2048)), ("vow-square", (0, 0, 2048, 2048)), ("return-square", (0, 0, 2048, 2048))]

`ultimate` stays on the tall `return.png`. Not seen in the running game. The same three files are in the art storage, `D:/AnimeArt/HeroGacha/celeste/new`, and in its copy on the owner's Google Drive, `HeroGacha / Art storage`; kept art no longer goes to Git.
