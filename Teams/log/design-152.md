# Design lead 152 (1 January 2027)

Task from the coordinator: one style for all backgrounds, a flow the owner can run again, a live test. Added: a workflow that takes a picture, one look per place, battle floors for the story's places.

## Done
- Style rule and how to use the flow: `Design/BACKGROUNDS.md`.
- Flow: `Tools/comfy-style/backgrounds.py`; five workflows in ComfyUI, folder "Backgrounds" (copies in `Tools/comfy-style/workflows/Backgrounds/`). All five open on the page and give the same job as the script.
- Places: `Design/backgrounds/` (39 places; edit `make_places.py`, run it).
- First pictures in `D:/AnimeArt/HeroGacha/work/backgrounds-2027-01-01/`: story (gold, silver, red, village), theme, menu, battle floor (`ground-court-11.png`).
- Nano Banana answered "API key not valid": nothing refined, nothing spent.

## Held
The coordinator stopped new drawing while 1.51 is built (needs 6 GB free). The file `HOLD` in the picture folder makes the flow refuse to draw: delete it when the release is out.

Where the batch stopped (all of my drawing has ended, no heavy slot held, models unloaded): the only place picture drawn was the lin-village floor, renamed `places/lin-village-ground-101-rejected.png`. Every other place is still to draw, and so are the three redraws and the workflow 5 test.

## Then
1. Draw: `backgrounds.py place <ids> story,ground` through `.claude/scripts/heavy.py`. Order for the Environment lead: lin-village, lamp-road, silver-city, red-fortress, hidden-village; then the rest of the first chapters (mountain-yard, ford, valley-road, elm-cross, herb-village, dawn-road, evening-road, sheepfold-fork), then the other places.
2. Redraw: story-gold (flawed; say "ivory"), story-red (too much fire), story-village (one lone shrine).
3. Run workflow 5 (never run yet).
4. Look at the floor's left-right joint: the old blend left ghost stones; it is now drawn again instead, not yet tried.
5. Show a floor in the running game.
