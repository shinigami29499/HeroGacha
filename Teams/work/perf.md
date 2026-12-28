# Performance and battery, first measure

- **Task:** "Optimzed perf and battery consumption without breaking the game or make it less smooth" (owner, 28 December 2026)
- **Held by:** Orca worker `Orca · HG fight · perf`, under the fight lead `orca_session_id:005b64a7-58ac-478e-b687-ccf2f0b8c7e3`, since 28 December 2026
- **Status:** READY sent to the fight lead, waiting for the lead's measurement, since 28 December 2026
- **Plan:** 1. [x] measuring tool  2. [x] likely places  3. [x] first runs by the lead (`D:/AnimeArt/HeroGacha/work/perf-before`)  4. changes: [x] memory, rows 1, 2, 3, 5, 6  [x] main thread: hair  [x] set-pass  [x] rows 13, 14
- **Result:** commits below; compiles, comments silent; simulator `lin 8 400` 12.00 and `mixed 8 400` 10.63 last run before the hair and face changes, neither of which the simulator contains; none of the changes seen in Unity yet
- **Next step:** all files open since `a020c31` (merged): `Fighter.LateUpdate` and the property blocks, then the memory of the still pause page and the 1 MB once
- Brief: `D:/AnimeArt/HeroGacha/work/briefs/fight-perf.md`. The motion files are open since the lead's handoff of 28 December (motion work out, `a020c31`).

## Steps
- tool written and wired (`Autopilot.cs`, `Assets/Editor/Live.cs`), commit `3d4c79c`
- code read, table below; no phone on `adb devices` (28 December), so no battery figure is claimed

## Changes, one commit each (expected, not measured)

| Commit | Change | Should lower |
| --- | --- | --- |
| `5e4d23e` | `MoveSet.Find` plain loop | memory per picture, fight |
| `7c2fae9` | `Team.Exists` for `Team.Any` (`Hero.cs`) | same |
| `43ad549` | dissolving enemy: one list for its shadow | memory per picture after kills |
| `db1f263` | target choice without delegate and closure | same, slightly |
| `e47cc63` | afterimage meshes used again, 16 kept | worst picture at dashes; "meshes" may show the 16 kept. Probably not the 1 MB once |
| `353ba9f` | outline pass off where `_Line` is 0 (`Mood.cs`) | set-pass and draw calls, 8 of about 45 a fighter; picture identical (every pixel was clipped) |
| `55147d3` | afterimage picture borrowed, not held | render textures about 55 MB between dashes |
| `41f7c11` | tool: its own coroutines left out of the `where` list | nothing in the game |
| `ff798fb` | hair: same maths, far fewer engine calls (`Sway.cs`) | main thread, part of the 1.44 ms (fight) / 1.83 ms (crowd) of `Sway.LateUpdate`; how much is not known yet |
| `16e960f` | faces set without a new list (`Mood.cs`) | memory per picture, about 640 bytes fight, 830 crowd |

## Proof that the hair moves as before

`perf fight sway` (and `perf crowd sway`): every picture the old code (`SwayCheck.cs`, a copy of it as it was) and the new one run from the same state on the real bones; the report says the largest distance between them in mm, of the drawn end of a piece and of what a piece remembers. Expected: under 0.01 mm (rounding only). The times of such a run are not to be compared. When the answer is in, `SwayCheck.cs` and the three lines for it can go.

Not done for the hair: a job (the transform reads and writes stay, more code and a new order among the `LateUpdate`s), and no rest while off the screen (13 fighters at most, seldom outside; the hair would jump when they come back). Cloth does not show in the `where` lists.

## Main thread after the hair (from the `where` lists, mean of a picture, fight / crowd)

`Fighter.LateUpdate` 0.88 / 1.18 ms (closed file), `Holy.LateUpdate` 0.19 / 0.30, `Hud.Update` 0.17 / 0.20 (interface), `Threads.LateUpdate` 0.13 / 0.25, `Hero.Update` 0.13 / 0.12. Each small; nothing taken from them.

## Memory still given out

`Fighter.LateUpdate`: 4.7 KB a picture in the fight, 6.6 KB in the crowd. `Pose` is a class (`Poses.cs:6`) and `Pose.Mix` (`Poses.cs:24`) makes a new one at every call: `Fighter.cs:372` (three for each standing fighter), `Fighter.cs:376` (one for each posed fighter), `Fighter.cs:374`, `Fighter.cs:401`-`415` (blows). Also `Poses.cs:393`: a new array at every pose with open hands. Read in the code, not measured line by line. Fix, not made (closed files): a `Mix` that writes into a pose the caller keeps; care where a pose is held on to (`start = pose` in `Fighter.Begin`, `from = Shown` in `Daze.cs`), those need a copy.

## Set-pass calls: why about 48 a fighter

- A fighter is 11 parts (`Body` 3 materials, `Face` 8) and each part is drawn 4 times: depth prepass, painted shadow (`Cast`), colour, outline. 44, and the blob shadow.
- Every part and pass is its own set-pass: the fighter's values go by `MaterialPropertyBlock` (`Fighter.cs:466`), which keeps a renderer out of the SRP batcher. `_Key`, `_KeyTone`, `_Drop` also stand outside `UnityPerMaterial` (`Toon.shader:77`).
- Done: 8 outline passes that drew nothing.
- Larger, written down only (`Fighter.cs` is closed): each fighter its own material copies, values set on them instead of the block, the three vectors moved into the CBUFFER. The batcher then sets a pass about once per pass kind: most of the remaining 450 should go. Cost: about 11 materials a fighter and 7 values set on each a picture; draw order stays. To be tried and measured, not promised.
- Not taken: merging the face materials (needs one atlas, model work); skipping the face parts in `Cast` (their shadow should lie inside the head's, not proven).

## Row 14, ground picture

`Assets/Stage/ground.png` is **not** compressed on Android either: the build report of 1.9 (`E:/Project/HeroGacha-Build/Build/contents.txt`) shows 17920 KB, which is 3 bytes a pixel with mips. The same holds for `faces.png`, `page.png`, the portraits and the large skill pictures: all have mips and sides that are not powers of two. The project sets no Android texture format; ETC2 as the default would explain it. The lead proposed ASTC 4x4 for these pictures to the release lead. No change of code here. (An earlier note here guessed about 3 MB on the phone; that was wrong.)

## How to run

- `bash Tools/live.sh perf` (about 3 minutes). Result: `Logs/perf.txt` (ends with `--- end`), pictures `Logs/perf/<scene>.png`.
- One scene: `perf fight`, `perf crowd`, `perf pages`. To price a setting, camera only, nothing kept: `perf fight nosmaa`, `nomsaa`, `nohdr`, `nopost` (picture names get the word, for side by side).
- Time runs at 60 steps a second of game, so seed and fight are the same; cost is read from the real clock. Line "same fight if the same" proves it: run twice without change first.
- Editor figures: quality "Ultra" (Android uses "Medium": 2 bones, not all), editor overhead in the threads (shown as its own line), drawing counters can hold editor drawing. Compare before and after, not with a phone.

## Likely places (read in the code; none measured yet)

| # | Place | Cost, and why | Proof with the tool | Gain / risk | Owner of the file |
| --- | --- | --- | --- | --- | --- |
| 1 | `Assets/Game/MoveSet.cs:34` `Find` (called from `Fighter.cs:263,800`, `Foe.cs:143`, more) | `Array.Find` with a capturing lambda: new memory at every call, every picture for each runner and each dying enemy | "memory given out for a picture", collector runs, fight and crowd | small to middle / none: a plain loop, same result | fight |
| 2 | `Assets/Game/Hero.cs:455` `Team.Any(...)` | enumerator made for every hero, every picture | same line | small / none | fight |
| 3 | `Assets/Game/Foe.cs:144` | `GetComponentsInChildren<MeshRenderer>()` makes an array every picture while an enemy dissolves | same line, after kills | small / none: find once | fight |
| 4 | `Assets/Game/Hud.cs:107`, `HudRow.cs:114` | `ToString()` every picture for round and waiting seconds, even when unchanged | same line | small / none | interface |
| 5 | `Assets/Game/Targets.cs:69,106` | delegate or closure at each choice of target (about twice a second for each fighter) | same line | very small / none; leave unless it shows | fight |
| 6 | `Assets/Game/Fx.cs:693` (`Trace`) | each afterimage bakes new meshes and destroys them: spikes at dashes, collector work | worst picture and collector in crowd | middle (evenness) / low: keep and reuse meshes, looks the same | fight |
| 7 | `Assets/Editor/Setup.cs:264,404` | MSAA 4x and SMAA together: edges smoothed twice, SMAA is three passes over the whole screen | `perf nosmaa`, GPU and render thread, pictures side by side | probably large on a phone / looks must be shown equal | release |
| 8 | `Assets/Editor/Setup.cs:268,283` | HDR picture, bloom in 5 steps over the whole screen | `perf nohdr`, `nopost` (price only: both change the look) | large / looks change, not to be taken as it is | release |
| 9 | `Assets/Editor/Setup.cs:266` | depth prepass: every body drawn once more (prepass, colour, outline = 3 draws each); needed for the inner lines | draw calls and triangles | middle / high, look; only if the lines can read a copy instead | release |
| 10 | Android renders at the full screen size (`resolutionScalingMode: 0`, render scale 1) | every full-screen pass costs by pixel | only on a phone | largest battery lever / softer picture, needs side by side on the phone | release |
| 11 | `Assets/Game/HudPages.cs:12` | pages lie opaque over the fight (a soft still picture), yet the camera keeps drawing the 3D scene and its effects below | `perf pages`: draw calls and GPU on the pages | large on pages / middle: camera must stay on (`Camera.main`), so empty its culling mask and post only while a page covers all and none fades | interface |
| 12 | `Assets/Game/TouchPad.cs:21` | 60 pictures a second also on pages and the defeat box standing still; moving cards only change 30 times | `perf pages`, time of a picture | large on pages / less smooth scrolling and fades: 30 only with no finger and no fade (`OnDemandRendering.renderFrameInterval`) | interface |
| 13 | `Fx.cs:637` | picture for the afterimages: screen size, 4x, 24 bit depth, stays once made | "render textures" and the list at the end | memory only / none if freed when no shades | fight |
| 14 | Pictures of `Assets/Art`, `Assets/UI`, `Assets/Stage` | imported compressed, with mips although drawn near 1:1 (a third more memory); stage layers up to 4096 | list "textures of the project" at the end | memory / looks must be equal; decide after the list | design, release |

Looked at, nothing to take: shadows (the sun casts none, `Setup.cs:396`; the painted ones are cheap), moving cards (only those in sight, 30 a second, off on battery saver, `HudFilm.cs`), crater, marks and areas (one draw each, only while there), weather beams (no pixels when they are off), background on Android (Unity stops the player), unused fog variants in `Toon.shader` (size only, fog is off). Fighters off the screen: at most 13, seldom outside; not worth it.
