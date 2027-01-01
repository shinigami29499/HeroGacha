# 3D scenery of the battle: one set for each main place

Owner, 1 January 2027: "new battle ground base on chapter story", "model background need another lead". The Environment lead's work; painted pictures and the ground picture come from the Design lead's flow (`Design/BACKGROUNDS.md`).

## The sets

| Place (id of the art flow) | Set | Chapters | What is there |
|---|---|---|---|
| lin-village | `village` | 1 | Lin's burned-down house, the fallen door, the bucket, her father's axe in the block, clay houses under straw, well, hand cart; night |
| mountain-yard | `yard` | 2, 4, 92 to 102 | the small wooden house, pot on its fire, old pine, washing, fence, a sea of clouds with peaks; first gold of the morning |
| silver-city | `lake` | 14 | quay with a landing stair, mirrors in silver frames, lilies and paper lights, towers and moon as images in the still lake; moonlight |
| lamp-road | `avenue` | 31 | ivory stair with red carpet between two kneeling angels, bronze lamps, orange trees, golden cloth; the domes of the holy city lie below; low sun |
| vellamar-quay | `quay` | 51, 52, 54 to 60 | painted planks and a pier, sailing boats, stalls with striped awnings, glowing green bottles, paper lights, houses on piles over a turquoise sea; sunset |
| far-glade | `glade` | 74 to 80 | one long grave and four small ones under blue flowers with a yellow eye (no stones: Lielle needs a moment to see them), the roots of the Heart Oak, bread and honey on a flat stone, the swept path, can and spade; below on the right the crowns of the wood with the hanging villages; early light through leaves |
| pale-shore | `shore` | 81 to 84 | white river, landing and flat ferry, the boy's post and his bundle, the bell, a small camp, still pools; in one pool stands a low house with an open door that is nowhere on the bank; evening in the mist |
| white-vault | `vault` | 36 to 39 | the pale stone in its ring of lamps, the robes on their pegs with gold in the hem, the great book, ledgers; behind the last door the goddess of beaten gold; candle light |
| gale-pass | `gale` | 41, 48 to 50 | wall of ice with the carved woman and the flame in her hand, her cloak over the sleeping guard, Odo's bell, ropes with strips of cloth, Tansy's pot; the long low halls below |
| ice-valley | `valley` | 44 to 47 | the sleepers in ranks under clear ice, an axe beside each right hand; the post of the garden gate with the watches cut in; axes laid down with the handle towards us; cold early light |
| kiln | `kiln` | 64, 65, 68, 69 | a round pit of shelves with the thrown away figures of clay, the heap with the iron hoop at the bottom, moulds, wheel, the wall with a stroke for every day, the dish of salt |
| red-fortress | `fortress` | none yet | red wall with bronze caps, fire bowls, weapon racks, straw men, crimson cloth, cliffs and towers below; ember dusk |
| hidden-village | `hidden` | none yet | open halls with paper doors, bamboo, practice posts, wooden swords, drum, spring and basin, stone lanterns; morning mist |

Every other chapter, the endless fight and the playground keep the court.

## What the camera sees

It looks 44 degrees down from 12 m, the picture is 5.2 to 6.6 m high (8.5 m when the player zooms out). It never sees the sky.

- z 3.4 to 5.5 is the stage for what tells the place: things up to about 1.2 m. At z 5 only the lowest 0.4 to 1.6 m of a thing is seen, at z 7 the lowest 0.4 m.
- What lies lower than the court is seen well: water, a city, clouds, a drop.
- Behind the edge of the court things are seen only above a line that falls .7 m for each metre of distance: at z 13 above y -5.3, at z 17 above y -8. The near camera shows almost nothing behind z 5.5; what tells the place stands before that.
- Still water shows what the camera cannot see: the image of a tower hangs down into the picture (`s.wet(...)`).
- Clear ice is the `water` part with the look `ice`: it does not move and gets cracks and frost from `Water.shader`; what lies under it is modelled in `back`.
- Fighters stand in x -6 to 6, z -2.3 to 2.9. Nothing stands there. In front of z -3 nothing is higher than 0.3 m.

## Making or changing a set

1. A script in `Tools/scenery/sets/<set>.py` with `build(s, k)`: `s` takes the parts, `k` is `kit.py` (boxes, rocks, turned bodies, tubes, cloth, leaves), `things.py` has bigger pieces (rail, lamp, stair, banner, angel, hall, pine).
   Parts: `court` (near, throws the painted shadow), `back`, `fine` (grass and leaves, left out on the lightest level), `fire`, `water`, and `s.wet(...)` for things in still water. At most six `s.lamp(...)`. `s.height` shapes the ground outside the court.
2. `bash Tools/scenery/make.sh <set> <ground.png> night|dawn|moon|dusk|mist|even` builds it in Blender in about 6 seconds and draws two pictures as the camera sees it, without Unity.
3. Copy `<set>.bytes` and `<set>-shade.png` to `Assets/Game/Resources/Scenery/` and give the place a row in `Scenery.cs`: chapters, light, air, colour of the ground.
4. Its ground picture from the art flow: `Assets/Game/Resources/Scenery/<place id>-ground.png` (2560 x 1792, bare floor, evenly bright). Without one the place gets the shared stones (`stones-ground.png`) in its colour. `python -I Tools/scenery/ground.py` checks it and puts it there; `<id>:wave` bends a ruler-straight edge of a painted band, `<id>:dry=.25-.82` keeps only this part of the height (used: far-glade:wave, ice-valley:wave, pale-shore:dry=.58-.82, gale-pass:dry=.55-.77); `strength` and `colour` in `Scenery.cs` show it darker or calmer than painted (an average of about .5 in brightness is right for a floor).
5. `python -I .claude/scripts/heavy.py "<who>: Unity" -- bash Tools/scenery/turn.sh <folder> places` plays a real fight at every place and takes pictures; `perf:<place>:crowd round5 level0` measures it. `places:<id>,<id>` takes only these places in full and still looks at every chapter. In an open editor, `place <id>` through `Tools/live.sh` keeps the next fields there, `place` alone ends it.

Nothing of this is in the scene or in a prefab. Weather that the player chooses (rain, thunder, snow, night) goes over the place's own light; "Evening", the usual one, is the place's own hour.
