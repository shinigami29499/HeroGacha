# Performance and battery, first measure

- **Task:** "Optimzed perf and battery consumption without breaking the game or make it less smooth" (owner, 28 December 2026)
- **Held by:** Orca worker `Orca · HG fight · perf`, under the fight lead `orca_session_id:005b64a7-58ac-478e-b687-ccf2f0b8c7e3`, since 28 December 2026
- **Status:** waiting for the lead's run of `perf fight where` and `perf crowd where`, since 28 December 2026
- **Plan:** 1. [x] measuring tool  2. [x] likely places  3. [x] first run by the lead (`D:/AnimeArt/HeroGacha/work/perf-before`)  4. changes: [x] memory, rows 1, 2, 3, 5, 6  [ ] main thread (needs the `where` run)  [x] set-pass  [x] rows 13, 14
- **Result:** commits below; compiles, comments silent, simulator `lin 8 400` 12.00 and `mixed 8 400` 10.63; none of the changes seen in Unity yet
- **Next step:** read the `where` lists; then main thread and whatever gives out the 15 KB a picture and the 1 MB once
- Brief: `D:/AnimeArt/HeroGacha/work/briefs/fight-perf.md`. No change to the motion files until the lead says the motion work is out.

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

## Set-pass calls: why about 48 a fighter

- A fighter is 11 parts (`Body` 3 materials, `Face` 8) and each part is drawn 4 times: depth prepass, painted shadow (`Cast`), colour, outline. 44, and the blob shadow.
- Every part and pass is its own set-pass: the fighter's values go by `MaterialPropertyBlock` (`Fighter.cs:466`), which keeps a renderer out of the SRP batcher. `_Key`, `_KeyTone`, `_Drop` also stand outside `UnityPerMaterial` (`Toon.shader:77`).
- Done: 8 outline passes that drew nothing.
- Larger, written down only (`Fighter.cs` is closed): each fighter its own material copies, values set on them instead of the block, the three vectors moved into the CBUFFER. The batcher then sets a pass about once per pass kind: most of the remaining 450 should go. Cost: about 11 materials a fighter and 7 values set on each a picture; draw order stays. To be tried and measured, not promised.
- Not taken: merging the face materials (needs one atlas, model work); skipping the face parts in `Cast` (their shadow should lie inside the head's, not proven).

## Row 14, ground picture

`Assets/Stage/ground.png` is set to compressed in its import settings. It lies uncompressed in the editor because the PC format cannot compress a picture with mips whose sides are not powers of two (2560 x 1792). Android's ASTC can, so the phone should hold about 3 MB, not 41. Not verified: that needs the Android build target (release lead). Nothing changed. To check there: the build report's size for `ground.png`.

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
