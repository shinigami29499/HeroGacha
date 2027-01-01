# Environment 152: 3D scenery of the battle (1 January 2027)

- **Task:** owner: "can build another flow which allow image input, and keeping story line consistent and new battle ground base on chapter story. now start build. I think need a normal bg art can let design lead do. but model background need another lead". Modelled battle scenery that follows the chapter's place, seen from the game's slanted camera.
- **Held by:** Claude Environment lead 152, branch `claude/environment-152-491b25`, since 1 January 2027.
- **Status:** READY for seven sets with their own floors, 1 January 2027: pictures in `run13/`. Older ones, with the shared stones: `D:/AnimeArt/HeroGacha/work/environment-152/run4/` (`all.jpg`, `all2.jpg`, `more.jpg`).
- **Plan:**
  1. [x] Sets built in Blender: village, yard, lake, avenue, fortress, hidden (`Design/SCENERY.md`)
  2. [x] Loading from code, switched by chapter, own light and air for each place (`Scenery.cs`)
  3. [x] Pictures of a real fight on each, cost on the graphics levels (`Tools/scenery/turn.sh`)
  4. [x] READY for each set
  5. [ ] The Design lead's own ground pictures (asked: lin-village, lamp-road, silver-city, red-fortress, hidden-village, then mountain-yard); until then the shared stones in the place's colour
- 1.51 is out and joined into this branch. Seventh place: **vellamar-quay** (`quay`), chapters 51, 52, 54 to 60, seen in real fights (`run8/quay.jpg`).
- **Own grounds** (Design lead, 1 January 2027): all seven places have one. `strength` and `colour` in `Scenery.cs` show a ground darker or calmer than it was painted; the pictures themselves are not changed. Seen in rain (`run12`): floors fit, heroes stand out, the painted water and grass at the edges stay out of the fight.
- All seven looked at in their own light too (`run13/a.jpg`, `b.jpg`), all 17 place checks ok: READY. The check sets dry weather itself now, because the menu's weather is kept on the computer.
- **Six more places** (coordinator, 1 January 2027: "go on with the next places, the far glade first"): far-glade, pale-shore, ice-valley, gale-pass, white-vault, kiln. All six scripts are in `Tools/scenery/sets/`, all six have their row in `Scenery.cs`. 1.52 is merged in. The Design lead draws the six floors (asked 1 January, same folder and names as before); until then they have the shared stones.
- The painted floors had a faint line where left and right edge meet; `ground.py` paints those few columns over (mountain-yard, silver-city, lamp-road, red-fortress are replaced).
- **Next step:** build what is not yet built (`make.sh <set> <ground.png> <light>`), look, copy `<set>.bytes` and `-shade.png` to `Assets/Game/Resources/Scenery/`, one Unity turn `size:phone places:far-glade,pale-shore,ice-valley,gale-pass,white-vault,kiln`, correct, put the floors in with `ground.py`, speed with `perf:`, READY for each.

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
