# Celeste card art: notes from the designer

State on 27 December 2026: the owner approved the whole set ("good ship it"). All nine files are in `Assets/Art/celeste`, 1152 x 2048, without .meta files yet. The 2K originals are in `D:/AnimeArt/HeroGacha/celeste/new`.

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
