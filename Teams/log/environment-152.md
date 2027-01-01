# Environment 152: 3D scenery of the battle (1 January 2027)

- **Task:** owner: "can build another flow which allow image input, and keeping story line consistent and new battle ground base on chapter story. now start build. I think need a normal bg art can let design lead do. but model background need another lead". Modelled battle scenery that follows the chapter's place, seen from the game's slanted camera.
- **Held by:** Claude Environment lead 152, branch `claude/environment-152-491b25`, since 1 January 2027.
- **Status:** READY for seven sets, 1 January 2027 (the quay: `run11/`). Pictures of the first six: `D:/AnimeArt/HeroGacha/work/environment-152/run4/` (`all.jpg`, `all2.jpg`, `more.jpg`).
- **Plan:**
  1. [x] Sets built in Blender: village, yard, lake, avenue, fortress, hidden (`Design/SCENERY.md`)
  2. [x] Loading from code, switched by chapter, own light and air for each place (`Scenery.cs`)
  3. [x] Pictures of a real fight on each, cost on the graphics levels (`Tools/scenery/turn.sh`)
  4. [x] READY for each set
  5. [ ] The Design lead's own ground pictures (asked: lin-village, lamp-road, silver-city, red-fortress, hidden-village, then mountain-yard); until then the shared stones in the place's colour
- 1.51 is out and joined into this branch. Seventh place: **vellamar-quay** (`quay`), chapters 51, 52, 54 to 60, seen in real fights (`run8/quay.jpg`).
- **Next step, when it is out and the pictures are there:**
  1. `D:/AnimeArt/env/Scripts/python.exe -I Tools/scenery/ground.py D:/AnimeArt/HeroGacha/work/backgrounds-2027-01-01/places Assets/Game/Resources/Scenery lin-village mountain-yard silver-city lamp-road red-fortress hidden-village` (checks shape and seam, writes `<id>-ground.png`; tested on `ground-court-7.png` and a cut picture). The Design lead draws in the order lin-village, lamp-road, silver-city, red-fortress, hidden-village; mountain-yard is in their list of chapters 1 to 12.
  2. Commit, then `turn.sh <folder> size:phone places` through `heavy.py`, look at the pictures: a ground is not tinted by `Scenery.cs`, so one that is too bright for the heroes shows only there. Commit the new `.meta` files.
  3. Further sets, ids and look words from `Design/backgrounds/PLACES.md`: far-glade (7 chapters), then pale-shore, ice-valley, gale-pass, white-vault, kiln (4 each).

## What it costs (editor, RTX 3070, 1920 x 1080, 32 enemies, mean GPU time of a picture)

| Level | Court | Lin's village | Hidden village (the heaviest set) |
|---|---|---|---|
| best (3) | 7.68 ms | 7.66 ms | 7.46 ms |
| lightest (0) | 2.08 ms | 2.13 ms | 2.18 ms |

Not measured on the phone.

Second measurement with 1.51 (`run6`): court 7.8 ms, mountain yard, silver city, gold avenue and red fortress 9.3 to 9.6 ms on the best level; court 2.3 ms, silver and gold 2.4 to 2.5 ms on the lightest.

The quay next to the court (`run9`, `run11`): 9.3 to 7.9 ms on the best level, 3.0 to 2.6 and 3.3 to 3.1 ms on the lightest. Other programs used the graphics card in some runs, so only compare numbers of one run. `run8` (22.7 ms) is worthless for that reason.

## Found by the wider check, not from this branch

Parts ember, slam, ground, dome, areas, columns, camera drag, buttons and menus; the same parts on plain `main` for comparison (`run7-main`, `run10-main`):

- "areas: rim against the reach", circle 6 to 12 % off: fails on `main` too, 3 of 3 alone, passed once after other parts. Fans and lines fit to 1 %.
- "dome of the warrior, pushed out", at most 28 cm in 1/60 s: fails on `main` too.
- Camera drag, foot at the rim of a crater: come and go from run to run; the camera failed on `main` too, the foot only once, on this branch, after other parts.
- Help page "Columns" 35 too high: not compared with `main`; no help page was changed here.

## For the release

- `origin/main` of 1 January 2027 (`90b53de5`) is joined into this branch (`841e578a`). Two conflicts, `Floor.shader` and `Light.hlsl`: the fires keep the loop of their own from `main` (8 fires), the lamps come from the place. Checked again in Unity after the join: `run5`.
- Nothing by hand: no scene, prefab or `Arena.asset` was changed. The normal build of the scene is enough; the sets, their shaders and the shared ground come from `Resources/Scenery`.
- `*.bytes` in that folder go through Git LFS (`.gitattributes`), like the pictures.
- Shared files touched, small additions that change nothing on the court: `Weather.cs`, `Crater.cs`, `Crater.shader`, `Floor.shader`, `Light.hlsl`, `Stage.hlsl`, `Autopilot.cs` (part "places"), `Live.cs` ("place <id>").
- `Assets/Editor/QuietRuns.cs` is the file of commit `861c500e`, unchanged.
- To look at once on the phone: chapter 1 (fire, grass), chapter 14 (water) and the lightest level.

## What the camera sees (measured from `FollowCam.cs`, `CamDrag.cs`)
- Never the sky and hardly any wall: it looks 44 degrees down, the picture is 5.2 to 6.6 m high (8.5 m at most when the player zooms out).
- At z = 5 only the lowest 0.4 to 1.6 m of a thing is in the picture, at z = 7 the lowest 0.4 m; zoomed out about 2 m. So the place is told by the ground, by low things from z = 3.4 on and by what lies lower than the court (water, steps, a terrace below).
- Fighters stand in x -6 to 6, z -2.3 to 2.9. In front (z below -3) nothing higher than about 0.3 m: the cards are there and it would hide feet.
