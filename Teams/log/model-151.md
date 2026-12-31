# Model 151: Lielle's new card and model (owner, 1 January 2027)

Branch `claude/model-151`. Sources: `D:/AnimeArt/HeroGacha/work/lielle-owner-2027-01-01/` (card, sheet, rapier).

## Done
- Card, portrait, faces, fight sheet from `card.webp`, not repainted (`make_card.py`, `make_faces.py` there, then `Tools/cards.py`, `Tools/face_cut.py lielle`). `Assets/Art/lielle/face.png` removed: the small card is cut from the card itself. Skill pictures unchanged.
- Model: silver corset, lace collar, blue frills under a white overskirt cut up on her left, long tail, white sash, silver bow and chains, blue-lined sleeves, white flower and silver leaves, earrings, silver hair, violet-grey eyes (`Tools/paint_eyes.py ... lielle`), cup-hilt rapier. In `Assets/Lielle/`. Cloth simulator 16 of 16 ok.
- Build: `D:/AnimeArt/HeroGacha/work/lielle-151/` `build.sh new`, `sim.sh new`, `cmp.py new`; copy `new/out/*` to `Assets/Lielle/`. heavy.py needs free memory: an idle ComfyUI frees it with `curl -X POST :8188/free -d '{"unload_models":true,"free_memory":true}'`.

## Next
- Film: `python -I .claude/scripts/heavy.py "model lead" --need 4 -- bash D:/AnimeArt/HeroGacha/work/lielle-151/turn.sh` (running films need a temporary change to the run loop in `FilmCheck.cs`, not committed). Judge, then release as 1.50 (`Teams/release.md`).

## Short of the sheet
- Hair straighter and ends higher than the sheet's long waves; lace on bodice and hems only hinted.
