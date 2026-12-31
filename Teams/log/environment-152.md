# Environment 152: 3D scenery of the battle (1 January 2027)

- **Task:** owner: "can build another flow which allow image input, and keeping story line consistent and new battle ground base on chapter story. now start build. I think need a normal bg art can let design lead do. but model background need another lead". Modelled battle scenery that follows the chapter's place, seen from the game's slanted camera.
- **Held by:** Claude Environment lead 152, branch `claude/environment-152-491b25`, since 1 January 2027.
- **Status:** READY for all six sets, 1 January 2027. Pictures: `D:/AnimeArt/HeroGacha/work/environment-152/run4/` (`all.jpg`, `all2.jpg`, `more.jpg`).
- **Plan:**
  1. [x] Sets built in Blender: village, yard, lake, avenue, fortress, hidden (`Design/SCENERY.md`)
  2. [x] Loading from code, switched by chapter, own light and air for each place (`Scenery.cs`)
  3. [x] Pictures of a real fight on each, cost on the graphics levels (`Tools/scenery/turn.sh`)
  4. [x] READY for each set
  5. [ ] The Design lead's own ground pictures (asked: lin-village, lamp-road, silver-city, red-fortress, hidden-village, then mountain-yard); until then the shared stones in the place's colour
- **Next step:** take the ground pictures of the Design lead when their HOLD for the release is gone (copy to `Assets/Game/Resources/Scenery/<place id>-ground.png`, run `turn.sh ... places`, look). Then the next places by number of chapters: vellamar-quay (9), far-glade (7), pale-shore, ice-valley, gale-pass, white-vault, kiln (4 each).

## What it costs (editor, RTX 3070, 1920 x 1080, 32 enemies, mean GPU time of a picture)

| Level | Court | Lin's village | Hidden village (the heaviest set) |
|---|---|---|---|
| best (3) | 7.68 ms | 7.66 ms | 7.46 ms |
| lightest (0) | 2.08 ms | 2.13 ms | 2.18 ms |

Not measured on the phone.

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
