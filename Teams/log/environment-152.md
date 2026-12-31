# Environment 152: 3D scenery of the battle (1 January 2027)

- **Task:** owner: "can build another flow which allow image input, and keeping story line consistent and new battle ground base on chapter story. now start build. I think need a normal bg art can let design lead do. but model background need another lead". Modelled battle scenery that follows the chapter's place, seen from the game's slanted camera.
- **Held by:** Claude Environment lead 152, branch `claude/environment-152-491b25`, since 1 January 2027.
- **Status:** working.
- **Plan:**
  1. [x] Sets built in Blender: village, yard, lake, avenue, fortress, hidden (`Design/SCENERY.md`)
  2. [x] Loading from code, switched by chapter, own light and air for each place (`Scenery.cs`)
  3. [ ] Pictures of a real fight on each, cost on the graphics levels (`Tools/scenery/turn.sh`)
  4. [ ] READY for each set
  5. [ ] The Design lead's own ground pictures (asked: lin-village, lamp-road, silver-city, red-fortress, hidden-village, then mountain-yard); until then the shared stones in the place's colour
- **Next step:** look at the pictures of the last Unity turn in `D:/AnimeArt/HeroGacha/work/environment-152/run3`, correct light and models, then READY.

## What the camera sees (measured from `FollowCam.cs`, `CamDrag.cs`)
- Never the sky and hardly any wall: it looks 44 degrees down, the picture is 5.2 to 6.6 m high (8.5 m at most when the player zooms out).
- At z = 5 only the lowest 0.4 to 1.6 m of a thing is in the picture, at z = 7 the lowest 0.4 m; zoomed out about 2 m. So the place is told by the ground, by low things from z = 3.4 on and by what lies lower than the court (water, steps, a terrace below).
- Fighters stand in x -6 to 6, z -2.3 to 2.9. In front (z below -3) nothing higher than about 0.3 m: the cards are there and it would hide feet.
