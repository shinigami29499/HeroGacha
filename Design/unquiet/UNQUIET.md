# The Unquiet: how the enemies look

Order: coordinator, 28 December 2026, from the outside review ("the enemies are Lin's own model in navy, braid and all"). Not yet seen by the owner. Sheet: `sheet.jpg` (drawn in `sheet.html`).

From the story (`Assets/Game/Resources/scenes.txt`): "The Unquiet woke when magic did, and they come to put out its light." So their heads are candle snuffers: a smooth dark cap, empty inside, without a face. Each carries one small cold light. They are of stone and dark cloth. No hair, no braid, no fire, no gold.

| Who | In the code | Outline | Its light |
| --- | --- | --- | --- |
| Fighter | `Job.Warrior`, `Job.Assassin` | slim and upright, cap swept back to a point, blades for forearms, two cloth tails | in the cap |
| Shield bearer | `Job.Knight` | low and wide, flat cap between two square shoulders, stone shield on the left forearm | in the cap |
| Caster | `Job.Ranger` | a robe like a bell down to the ground, high cap that bends forward, hanging sleeves | in the cap |
| Giant | `Foe.Giant` | a hill of cracked stone, broken slabs on its back, arms to the knees, empty cap | a round hollow in its chest |

Rules for building: the skeleton and bone names of the heroes, so all motion works; at most 12,000 triangles each; one material and one small palette picture; the same drawn outline and two-tone shading as the heroes.

Colours: stone 5a5e76, light edge 777c96, dark stone 3b3e52, cloth 453d58, dark cloth 2f293e, inside of the cap 0b0b12, light d6fff7.

## Notes of the coordinator on the sheet (28 December 2026) and what was done

- The sheet is accepted. Order: the fighter in motion in the game first, then the rest.
- The camera looks down at 44 degrees, so all caps are tipped back and their openings are wider and higher. Calculated for every way an enemy can face (`D:\AnimeArt\HeroGacha\work\unquiet\light.py`): standing, the light is seen from the front and from at least one side. During a blow that winds up behind the body it can be hidden for a moment.
- Edges are softened and light and shade are painted in, as on the heroes. The giant is made of boulders now, no longer of a box.
- Two relatives come from the giant's body: `eldest` (the Eldest, chapter 4: right arm broken off, moss, roots) and `eater` (the Lantern Eater, chapter 8: seven warm lights in the chest, each with its own place in the palette, so that the game can light them one after the other).
- The cold blue-green belongs to the Unquiet alone. No hero gets it.

## What the fight lead needs to know

- Bodies: `Assets/Unquiet/<kind>/`, made like every other body (`Hero.fbx`, `bones.txt`, `materials.txt`, `palette.png`).
- The blows of the enemies (`hit3`, `hit9`, `hit8`, `hit7`) were calculated with the real poses. The fighter's blades and the caster's hands never touch the ground and pass only briefly through cap or body.
- The shield bearer and the giant need a stance of their own instead of `Guard` and `Sink`: with the boxer's guard the fists are inside the cap and hide the light. Values: `STANCE` in `Tools/unquiet_parts.py`, in the fields of `Pose`.
- The shield sits on the left forearm so that it faces the opponent in `ShieldBlock`.
- The look `_Void` (almost black, with cracks) would hide the painted colours. These bodies want it off. Their light needs a glow by its place in the palette: field 6 of 16 for the cold light, fields 9 to 15 for the Lantern Eater.
- Colours of the material (`Lent` in `Assets/Editor/Vrm.cs`): treat it as painted (`_Painted` 1, `_Tint` white, `_Face` 0, `_Line` 1). The shade of the old enemies (.2, .2, .3) is too dark on top of the painted light; start with (.55, .52, .7) as on the heroes' clothes. The rim in cold blue-green may stay, but weaker, so that the light in the cap remains the brightest spot.
- The light must be the brightest thing on the enemy, on the giant above all: it is the one thing to look at. A slow pulse is welcome. When an enemy dies, its light goes out last.
- The giant is drawn for the size 1.45 that the game gives it.
- The Eldest has no right forearm or hand. A blow with the right hand would strike with nothing, so it needs only blows of the left hand and the feet.

## The models

`models.jpg` shows the finished models (Blender, line and shade nearly as in the game). Rows: fighter, shield bearer, caster, giant, Eldest, Lantern Eater; first standing, then in the four blows.

To build again: `bash D:/AnimeArt/HeroGacha/work/unquiet/run.sh <worktree> [kinds]`. It takes the heavy lock itself and needs less than a minute; the result lies in `D:\AnimeArt\HeroGacha\work\unquiet\out` and is copied to `Assets/Unquiet` by hand.

`shapes.jpg` shows the built shapes in the guard of the game: from the front, the side and the back, then twice from the camera of the game. It is drawn by a small script (`D:\AnimeArt\HeroGacha\work\unquiet\draw.py`), so edges are still hard and painted light is missing. Rows: fighter, shield bearer, caster, giant, Eldest, Lantern Eater.
