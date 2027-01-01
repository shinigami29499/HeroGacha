# Model 152: Amarante

This is the work log for the 3D model of Amarante ("The Red Ribbon"). One worker builds her on the branch `claude/model-152-amarante`. The Model lead reviews her, films her in Unity and joins her.

- The owner's sheet and card are in `D:/AnimeArt/HeroGacha/work/redblade-owner-2027-01-01/`. Builds, pictures and enlarged crops of the sheet are in `D:/AnimeArt/HeroGacha/work/model-152-amarante/`.
- The sheet is measured in pixels. Her body is 650 pixels high on it, so one pixel is about 2.35 millimetres in the fight body. The measured places are kept in `Tools/amarante_shape.py`.
- The gold vines, the emblem on her chest and the engraving of her shoulder plates are taken off the sheet by `Tools/amarante_marks.py` and kept in `Tools/amarante_marks.npz`. They will be painted on the model, not modelled.
- The builder follows the way Solenne was built: shapes are written for the fight body and carried over into the grown body.
