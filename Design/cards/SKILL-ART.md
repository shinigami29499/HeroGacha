# Skill art: one Flow project

Owner, 31 December 2026: "From now on . All char skill art put in 1 flow project so it follow same style and don't need to generate from my pc any more".

- Every hero's skill pictures are drawn in one Google Flow project, "Hero Gacha - Skill art" (https://flow.google.com/project/36679395-682e-4078-9404-274763b30b6f). Nothing is painted on the owner's PC.
- Style reference for each picture: a painted square of Lielle (`Assets/UI/Resources/Cards/lielle/skill1.png`): one sign, anime line, strong light, the hero's colour. No people, hands or feet, no text, no frame.
- Model: Nano Banana 3, 2k, 1:1, two tries each, 0 credits. Attach the uploaded `skill1.png` to every prompt; reload the page before each, or the picker says "No assets found".
- Flow puts a see-through star in the lower right corner of every picture. It is taken out before the picture goes into `Assets/Art/` (same place and shape in every picture, so the white can be worked back).
- A finished square goes to `Assets/Art/<hero>/<name>-square.png`, then `Tools/cards.py` cuts it (names in the tool).

## Drawn and in the game (31 December 2026)

| Hero (colour) | File | What it shows |
| --- | --- | --- |
| Tansy (leaf green) | `remedy-square` | Third Remedy: a remedy bottle pouring bright green liquid over fresh herb leaves |
| | `cover-square` | Herb Screen: a dome woven of large leaves and stems |
| | `belt-square` | Last Draught: a small corked vial with one last glowing drop |
| | `hand-square` | Wake-Up Draught: an uncorked leather-wrapped bottle, a burst of green vapour and leaves |
| Reinhart (crimson) | `rim-square` | Iron Rim: a round wooden shield with iron rim and boss, the rim striking |
| | `wall-square` | Stand Fast: the same shield planted upright, rings of light around it |
| | `oath-square` | Sworn Word: a longsword crossed before the shield, a red ribbon on the hilt |
| | `unbroken-square` | Unbroken Wall: a wall of overlapping shields, a golden shock on the ground |
| Suyin (grey green) | `measured-square` | Measured Cut: a straight sword and one clean white crescent through a leaf |
| | `draw-square` | Still Water Draw: the sword half drawn over still water, one ripple |
| | `unwatched-square` | Unwatched Blade: a straw cone hat in shadow, a blade gleaming behind it |
| | `crossings-square` | Three Crossings: three crossing white slashes, a tied black gourd, leaves |

## Face moods

Same project, one try each. Attach a square crop of the hero's card around the face (points 172,86 to 548,462 of 720 x 1008, at 1024) and ask to change only the facial expression.
