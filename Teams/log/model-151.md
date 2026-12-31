# Model 151: new art and models of Lielle, Tansy and Lin (owner, 1 January 2027)

Branch `claude/model-151`.

## Done
- **Lielle, newer set** (`D:/AnimeArt/HeroGacha/work/lielle-owner-2027-01-01b/`, it replaced the first set of the day, whose blue outfit is only in Git history, `84fe55e1`): card, faces, fight sheet (not repainted); model with silver-grey frills, ornate corset and collar, chains and hip flower, lined sleeves, fingerless gloves, strapped boots, violet-grey eyes, pierced cup rapier. Filmed in batch Unity (standing, running, both attacks, both skills), demo fight and menu checks. **Released as 1.50** (`Teams/release.md`).
- **Tansy and Lin cards** (`work/tansy-owner-2027-01-01/`, `work/lin-owner-2027-01-01/`): card, faces and fight pictures in. Not in 1.50; they go out with the next version.
- **Story faces** of all three now come from the drawings' own transparency (`DRAWN` in `Tools/face_cut.py`): the ground finder ate Lin's red hair.

## Stopped here
The owner, as the coordinator recorded it in `STATE.md`: "wrap all up after done release 150". So this session released 1.50 and stopped. No work on the models below was started.

## Waiting, in the order of `STATE.md`
1. Tansy model and skills: new sheet in `work/tansy-owner-2027-01-01/`; today's build is `Tools/make_healer.py`, `Tools/healer_parts.py`. `Design/MODEL_RULES.md` now applies.
2. Lin model: new sheet in `work/lin-owner-2027-01-01/`; `Tools/make_red.py`, `Tools/red_parts.py`.
3. Then the mage, Solenne, Suyin and Celestia (`STATE.md`).

## How
- Lielle build: `D:/AnimeArt/HeroGacha/work/lielle-151/` `build.sh new`, `sim.sh new`, `cmp.py new`, `turn.sh` (running films need a temporary change to the run loop in `FilmCheck.cs`, not committed).
- Release: `work/release-150/turn.sh` (checks) and `ship.py`. Before `ship.py`: 25 GB free on `E:` (delete this worktree's `Library` and `Logs`, both are copied again by `turn.sh`) and 6 GB of free memory (an idle ComfyUI gives it back with `curl -X POST :8188/free -d '{"unload_models":true,"free_memory":true}'`).

## Short of Lielle's sheet
- Hair straighter and ends higher than the sheet's long waves; lace and the cup's openwork are only hinted.
- Still flagged by the film check, as before: "the empty hand leads the blade" in two pictures of Parting Smile.
