# Design lead 152 (1 January 2027)

Task from the coordinator: one style for all backgrounds, a flow the owner can run again, a live test. Added: a workflow that takes a picture, one look per place, battle floors for the story's places.

## Done
- Style rule and how to use the flow: `Design/BACKGROUNDS.md`.
- Flow: `Tools/comfy-style/backgrounds.py`; five workflows in ComfyUI, folder "Backgrounds" (copies in `Tools/comfy-style/workflows/Backgrounds/`).
- Places: `Design/backgrounds/` (39 places; edit `make_places.py`, run it).
- Pictures in `D:/AnimeArt/HeroGacha/work/backgrounds-2027-01-01/`: samples (story gold, silver, red, village; theme; menu; battle floor), one run of workflow 5 (`from-village-night-11.png`).
- `places/`: view and floor of every place of chapters 1 to 12; floors for lamp-road, silver-city, red-fortress, hidden-village, vellamar-quay, far-glade, pale-shore, ice-valley, gale-pass, white-vault, kiln (the Environment lead's orders).
- Nano Banana answered "API key not valid": nothing refined, nothing spent.

## Chapters 1 to 12 (view / floor, in `places/`)
lin-village story-221 / ground-101; mountain-yard 202 / 102; ford 203 / 103; valley-road 214 / 234; elm-cross 105 / 105; herb-village 106 / 106; dawn-road 227 / 107; evening-road 208 / 208; sheepfold-fork 209 / 209.

## Checked
- Each picture listed above looked at once, small (not at full size, not at phone size through the game camera).
- Floors: left and right sides meet (measured on the first seven; the later ones use the same drawing).
- The five saved page workflows read back to the same jobs as the script (offline check against ComfyUI's node list, then opened on the page after 1.53: same node counts, no missing node).

## Not checked, or weak
- No floor looked at in the running game by me (the Environment lead put them in).
- Weaker views: valley-road (no table with cups), sheepfold-fork (no gold milestone; drawn before the last word change, so the flow does not repeat it exactly), dawn-road (no old milestone).
- Night from a day picture stays bright at KEEP COLOURS 0.3; 0 not tried.

## In the game (coordinator's next order, after 1.53)
- The views of chapters 1 to 12 are on the scene, result and chapter pages and on the shut cards of the chapter list: `Assets/UI/Resources/Places/<place>.jpg`, `Views` in `HudScene.cs`. Later chapters keep the court. `village.png` is gone (Git holds it).
- Mipmaps off, so the phone can compress them although their sides are no powers of two. Not looked at in a build or on a phone.
- Check: `touch views` (`ViewCheck.cs`). Run without a window, wide and phone glass: all ok. Pictures in `D:/AnimeArt/HeroGacha/work/backgrounds-2027-01-01/ingame/` (`sheet-scenes-wide.jpg`, `sheet-pages.jpg`). The result page was not photographed; it takes the same picture as the scene.
