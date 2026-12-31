# Model 152: Solenne

The owner's sheet and card: `D:/AnimeArt/HeroGacha/work/mage-owner-2027-01-01/`. Scripts: `Tools/make_solenne.py` (the build), `Tools/solenne_shape.py` (what was measured), `Tools/solenne_parts.py` (the parts). Work folder with pictures and helpers: `D:/AnimeArt/HeroGacha/work/model-152-solenne/`.

- Measured from the sheet: one pixel is .00225 m of the fight body, she is 6.5 heads high, and her arms are a tenth shorter than those of the common body.
- The first version of the three scripts is written. It has not run in Blender yet, because version 1.51 is being released and all heavy runs are held until the lead says that it is out.
- The hero shader of the game draws no cloth that can be seen through. The sleeves are therefore closed cloth whose colour runs into that of the skin where the arm lies behind them.
- The parts were drawn and compared with the sheet in plain Python (`mock/mock.py` in the work folder, last picture `mock/h-all.jpg`, head `mock/h-head.jpg`, camera of the game `mock/g-game30.jpg`). This preview has no real face, hands or light of the game. After it, the ends of the long hair, the crown, the fringe, the edge of the sleeves, the belt, the folds of the skirt and the heel straps were done again.
- Numbers of the preview: 140,362 triangles grown and 78,434 in the fight for her own parts, no open edges, about 532 bones.
- Her eyes and her mouth have entries in `Tools/paint_eyes.py` and `Tools/paint_face.py`. `Assets/Game/Cloth.cs` now also treats an open skirt with 22 chains as parted. The change has not been compiled yet.
- The right view of the sheet shows the skirt open over her right leg too, but the front view and the task show one opening, over her left leg. The model follows the front view.
- Next step, once the lead says that version 1.51 is out: `sh go.sh a` in the work folder builds her in Blender and draws the comparison. Then the face, the neck and the wrists have to be judged, `Assets/Solenne/` has to be written, and the movement check has to be run.
