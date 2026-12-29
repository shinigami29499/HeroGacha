# The Unquiet: how the enemies look

Order: coordinator, 28 December 2026, from the outside review ("the enemies are Lin's own model in navy, braid and all"). Not yet seen by the owner. Sheet: `sheet.jpg` (drawn in `sheet.html`).

From the story (`Assets/Game/Resources/scenes.txt`): "The Unquiet woke when magic did, and they come to put out its light." So their heads are candle snuffers: a smooth dark cap, empty inside, without a face. Each carries one small cold light. They are of stone and dark cloth. No hair, no braid, no fire, no gold.

| Who | In the code | Outline | Its light |
| --- | --- | --- | --- |
| Fighter | `Job.Warrior`, `Job.Assassin` | slim and upright, cap swept back to a point, blades for forearms, two cloth tails | in the cap |
| Shield bearer | `Job.Knight` | low and wide, flat cap between two square shoulders, stone shield on the leading forearm | in the cap |
| Caster | `Job.Ranger` | a robe like a bell down to the ground, high cap that bends forward, hanging sleeves | in the cap |
| Giant | `Foe.Giant` | a hill of cracked stone, broken slabs on its back, arms to the knees, empty cap | a round hollow in its chest |

Rules for building: the skeleton and bone names of the heroes, so all motion works; at most 12,000 triangles each; one material and one small palette picture; the same drawn outline and two-tone shading as the heroes.

Colours: stone 5a5e76, light edge 777c96, dark stone 3b3e52, cloth 453d58, dark cloth 2f293e, inside of the cap 0b0b12, light d6fff7.

## Notes of the coordinator on the sheet (28 December 2026) and what was done

- The sheet is accepted. Order: the fighter in motion in the game first, then the rest.
- The camera looks down at 44 degrees, so all caps are tipped back and their openings are wider and higher. Calculated for every way an enemy can face (`D:\AnimeArt\HeroGacha\work\unquiet\light.py`): standing, the light is seen from the front and from at least one side. During a blow that winds up behind the body it can be hidden for a moment.
- Edges are softened and light and shade are painted in, as on the heroes. The giant is made of boulders now, no longer of a box.
- Two relatives come from the giant's body: `eldest` (the Eldest, chapter 4: one arm broken off, moss, roots) and `eater` (the Lantern Eater, chapter 8: seven warm lights in the chest, each with its own place in the palette, so that the game can light them one after the other).
- The cold blue-green belongs to the Unquiet alone. No hero gets it.

## What the fight lead needs to know

- Bodies: `Assets/Unquiet/<kind>/`, made like every other body (`Hero.fbx`, `bones.txt`, `materials.txt`, `palette.png`).
- The blows of the enemies (`hit3`, `hit9`, `hit8`, `hit7`) were calculated with the real poses. The fighter's blades and the caster's hands never touch the ground and pass only briefly through cap or body.
- The shield bearer and the giant need a stance of their own instead of `Guard` and `Sink`: with the boxer's guard the fists are inside the cap and hide the light. Values: `STANCE` in `Tools/unquiet_parts.py`, in the fields of `Pose`.
- Enemies nearly always look to the left of the screen, and then their right hand leads. So the files are made for that side: the shield sits on the right forearm and faces the opponent in `ShieldBlock`. The pictures here show the bodies looking to the right, that is mirrored.
- The look `_Void` (almost black, with cracks) would hide the painted colours. These bodies want it off. Their light needs a glow by its place in the palette: field 6 of 16 for the cold light, fields 9 to 15 for the Lantern Eater.
- Colours of the material (`Lent` in `Assets/Editor/Vrm.cs`): treat it as painted (`_Painted` 1, `_Tint` white, `_Face` 0, `_Line` 1). The shade of the old enemies (.2, .2, .3) is too dark on top of the painted light; start with (.55, .52, .7) as on the heroes' clothes. The rim in cold blue-green may stay, but weaker, so that the light in the cap remains the brightest spot.
- The light must be the brightest thing on the enemy, on the giant above all: it is the one thing to look at. A slow pulse is welcome. When an enemy dies, its light goes out last.
- The giant is drawn for the size 1.45 that the game gives it.
- The Eldest has no left forearm or hand (its rear arm when it looks to the left). A blow with the left hand would strike with nothing, so it needs only blows of the right hand and the feet.

## The six bodies in numbers

Accepted by the coordinator on 29 December 2026 for version 1.25. All of them: one mesh `Body`, one material `N00_Unquiet_PLAIN` with one picture `palette.png` (128 x 64), 65 bones with the heroes' names.

| Folder in `Assets/Unquiet/` | Triangles | Scale in the game | Where | Stance |
| --- | --- | --- | --- | --- |
| `fighter` | 7,456 | 1 | `Job.Warrior`, `Job.Assassin` | as now |
| `shield` | 7,424 | 1 | `Job.Knight` | own |
| `caster` | 6,408 | 1 | `Job.Ranger` | as now |
| `giant` | 7,044 | 1.45 (as now) | `Foe.Giant` | own |
| `eldest` | 9,432 | 1.45 | chapter 4 | own, no blow with the left hand |
| `eater` | 8,620 | 1.45 | chapter 8 | own |

Own stance, in the fields of `Pose`, laid over `Guard` and `Sink`:

- `shield`: `lead` (0.62, -0.42, -0.02), `leadElbow` (-0.2, -0.6, -1), `rear` (0.1, -0.72, 0.3), `rearElbow` (-0.6, -0.3, 1), `pelvis` 6, `chest` 14, `turn` 40, `twist` 34
- `giant`: `lead` (0.34, -0.72, -0.42), `leadElbow` (-0.5, -0.1, -1), `rear` (0.3, -0.74, 0.46), `rearElbow` (-0.5, -0.1, 1), `pelvis` 8, `chest` 20, `turn` 30, `twist` 24
- `eldest`: `lead` (0.34, -0.72, -0.42), `leadElbow` (-0.5, -0.1, -1), `rear` (0.3, -0.74, 0.46), `rearElbow` (-0.5, -0.1, 1), `pelvis` 8, `chest` 20, `turn` 30, `twist` 24
- `eater`: `lead` (0.2, -0.74, -0.56), `leadElbow` (-0.5, -0.1, -1), `rear` (0.14, -0.74, 0.6), `rearElbow` (-0.5, -0.1, 1), `pelvis` 8, `chest` 20, `turn` 30, `twist` 24

## The models

`models.jpg` shows the finished models (Blender, line and shade nearly as in the game). Rows: fighter, shield bearer, caster, giant, Eldest, Lantern Eater; first standing, then in the four blows.

To build again: `bash D:/AnimeArt/HeroGacha/work/unquiet/run.sh <worktree> [kinds]`. It takes the heavy lock itself and needs less than a minute; the result lies in `D:\AnimeArt\HeroGacha\work\unquiet\out` and is copied to `Assets/Unquiet` by hand.

`shapes.jpg` shows the built shapes in the guard of the game: from the front, the side and the back, then twice from the camera of the game. It is drawn by a small script (`D:\AnimeArt\HeroGacha\work\unquiet\draw.py`), so edges are still hard and painted light is missing. Rows: fighter, shield bearer, caster, giant, Eldest, Lantern Eater.

## The soldiers (29 December 2026, not yet seen by the owner)

Owner, with a picture (`D:/AnimeArt/HeroGacha/enemies/owner/soldiers.png`): "sol model. cook some monster". The coordinator read "sol" as soldier. Picture: `soldiers.jpg`.

Empty suits of old armour that got up when magic woke. One body and one armour, three outfits: `soldier` (sword and round shield), `spearman`, `captain` (plume, larger blade). Closed helmet with a blunt crown and a ridge, a dark slit with the cold light in it, nothing else inside. Dull steel and the faded violet cloth of the other Unquiet, torn at its ends; a split in the breastplate, dents in the shield. No gold, nothing warm.

| Kind | Triangles | Scale in the game |
| --- | --- | --- |
| `soldier` | 5,118 | .86 |
| `spearman` | 4,380 | .86 |
| `captain` | 4,608 | .86 |

- Bones, material and the fields of the palette as with the others; field 6 is the light. Their own colours: `PALETTE`, size: `TALL`, stance: `STANCE` in `Tools/unquiet_parts.py`.
- Sword and spear hang on the hand and the shield on the left forearm, so the blows of the others already work with them. A thrust with the spear and a real cut with the sword need moves of their own (motion lead): in `hit9` the weapon points past the opponent.
- The shield is blank; the design lead was asked for a sign, not a cross.
- Not in `Assets/` yet: it goes there after the owner's yes. Build and draw: `sh D:/AnimeArt/HeroGacha/work/soldiers/run.sh`, quick draft without Blender: `draft.sh` beside it, the picture: `sheet.py`.
