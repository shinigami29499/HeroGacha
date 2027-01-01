# Suyin, new model from the owner's sheet (1 January 2027)

Branch `claude/model-152-suyin`. Builder: `Tools/make_suyin.py` with `suyin_shape.py` (measures), `suyin_paint.py` (painted picture) and `suyin_parts.py` (all pieces). Own builds and pictures: `D:/AnimeArt/HeroGacha/work/model-152-suyin/`. The owner's pictures in `work/suyin-owner-2027-01-01/` are only read.

## What was decided before the first build

- All sizes are measured on the sheet: one pixel is .00235 m of the fight body, the floor is row 724. Depth 0 is column 481 of the left view and 690 of the right view.
- The head of the sheet is smaller than the common one and sits about 4 cm lower; the arms are 4 per cent longer.
- Her materials keep the word `Assassin`, because `Assets/Editor/Vrm.cs` knows her by it, and the sword keeps the bone name `Rapier`.
- The game cannot draw half transparent cloth (`Toon.shader` is opaque). The sheer sleeves are therefore light opaque cloth with the arm painted on them as a warm tone.
- Both panels are cloth of their own: seven chains of nine bones each (`Cloth_Apron`, `Cloth_Train`). Each sleeve has eight chains of six. Hat bands, side locks, cords, tassels and gourd have chains of their own.
- The sword is in her right hand; the empty scabbard lies across the back of her hips, as the card shows it.

## Redo log
