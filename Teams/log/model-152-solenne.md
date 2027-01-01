# Model 152: Solenne

The owner's sheet and card: `D:/AnimeArt/HeroGacha/work/mage-owner-2027-01-01/`. Scripts: `Tools/make_solenne.py` (the build), `Tools/solenne_shape.py` (what was measured), `Tools/solenne_parts.py` (the parts). Work folder with pictures and helpers: `D:/AnimeArt/HeroGacha/work/model-152-solenne/`.

- Measured from the sheet: one pixel is .00225 m of the fight body, she is 6.5 heads high, and her arms are a tenth shorter than those of the common body.
- The first version of the three scripts is written.
- The hero shader of the game draws no cloth that can be seen through. The sleeves are therefore closed cloth whose colour runs into that of the skin where the arm lies behind them.
- The parts were drawn and compared with the sheet in plain Python (`mock/mock.py` in the work folder, last picture `mock/h-all.jpg`, head `mock/h-head.jpg`, camera of the game `mock/g-game30.jpg`). This preview has no real face, hands or light of the game. After it, the ends of the long hair, the crown, the fringe, the edge of the sleeves, the belt, the folds of the skirt and the heel straps were done again.
- Numbers of the preview: 140,362 triangles grown and 78,434 in the fight for her own parts, no open edges, about 532 bones.
- Her eyes and her mouth have entries in `Tools/paint_eyes.py` and `Tools/paint_face.py`. `Assets/Game/Cloth.cs` now also treats an open skirt with 22 chains as parted. `Tools/compile.sh` reports no error with it. No other hero has 22 chains: Angel 10, Nashira 10, Mor 10, Eva 10, Lin 10, Isveig 5, Lielle 24, Reinhart 18, Severine 4, Suyin 30, Tansy 24.
- The right view of the sheet shows the skirt open over her right leg too, but the front view and the task show one opening, over her left leg. The model follows the front view.
- After the lead's seven points the hair was made anew: one broad lock on each side of the face, braids behind the ears, a smooth long sheet, separate curls at the ends. `Assets/Game/NightHands.cs` now also knows Solenne, by the bone `Hair_knot0_0`, which only she has.
- `origin/main` (version 1.51) was merged on 1 January 2027. In the conflict in `Assets/Reinhart` the version of our branch was kept.
- The renderer and the game draw a thick dark outline round every thin piece. Fine lines are therefore painted now, in `Tools/solenne_paint.py`: the folds of the dress, the engraving, the strands of the hair and the braids. `palette.png` is 2048 wide for that reason. Its lower left corner holds the plain colours, and a table at the top of the script says where everything else lies.
- The builds c to g ran in Blender. Changed after looking at each of them: smaller and calmer eyes below the fringe, a small smile, free ears, painted braids in the place of a tangle of strands, a lower heel, a broken band of light as on the sheet in the place of the straight one of the shader, and a flower that stays white.
- First movement check with build f in the simulator, with the moves of Nashira: hair, skirt and sleeves swing well in idle, run and attack, and no leg comes through the dress in these pictures.
