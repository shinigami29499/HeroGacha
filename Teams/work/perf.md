# Performance and battery, first measure

- **Task:** "Optimzed perf and battery consumption without breaking the game or make it less smooth" (owner, 28 December 2026)
- **Held by:** Orca worker `Orca · HG fight · perf`, under the fight lead `orca_session_id:005b64a7-58ac-478e-b687-ccf2f0b8c7e3`, since 28 December 2026
- **Status:** hair proof failed (13.6 mm in 3 pieces); the check the lead asked for is in `4c8d6e6`, hash sent, the lead runs it, since 28 December 2026
- **Plan:** 1-4 [x] memory, hair and its Burst job, property blocks, weather clock  [x] grouped outlines and shadows: measured, taken out  [ ] the hair's proof  [x] flames: not taken  [x] poses: left, the lead agrees
- **Result:** hair job proven in Unity on `c6deefc` (28 December, 13:17; the lead mended the turn between nearly opposite ways in `c9ce3de`): furthest .89 mm, none over 1 mm; hair .97 to .48 ms. The rest of the second package is dropped (graphics time went up)
- **Next step:** none, the job is done; the release lead ships the hair job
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
| `3d7f414` | own material copies for each fighter, no property block; light vectors in the CBUFFER | set-pass calls, most of about 450; **needs pictures side by side**: fight, a dash with afterimages, Celeste, a dissolving enemy, night with a fire near |
| `8d6eac0` | tool: `where` also lists the worst picture's memory | nothing in the game |
| `897b76d` | idle and win: two poses a picture less; bone turns read only for a half laid pose | memory per picture; a little main thread |
| `7759878` | parts of `Fighter.LateUpdate` named for the profiler | nothing in play |
| `d00e374` | no new pose while paused | memory per picture on pages |

## Measured by the lead (28 December, `D:/AnimeArt/HeroGacha/work/perf-after`, `base-*` before, `join-*` after `4956482`)

Fight: main thread 7.64 to 7.47 ms mean, set-pass 507 to 387, memory 18.1 to 15.8 KB a picture, render textures 286 to 232 MB. Crowd: 9.43 to 9.16 ms, 624 to 479, 21.1 to 18.4 KB. Hair 0.0019 mm at most from the old code; `Sway.LateUpdate` 1.44 to 0.97 ms. Figures and afterimages look the same side by side.

- Draw calls the same before and after: the 14 face materials in the main folder's `Assets/Generated` (ignored by git) already had `SRPDEFAULTUNLIT` disabled, stored at 12:03 from a run that switched the pass off on the shared materials; both runs (12:19, 12:21) used them. So that pair cannot show what leaving the pass out saves. `perf fight lines` against `perf fight` can. The old entry is harmless now: the pass has another name.
- Set-pass only a quarter less: taken as the lead guessed (passes taking turns in one list), answered by `74975e3`, to be measured.

| Commit | Change | Should lower |
| --- | --- | --- |
| `74975e3` | outlines, figures' shadows, garden's shadows each drawn in one go (`Figures.cs`); word `lines` | set-pass calls; **needs pictures side by side** (shadows overlapping each other and the garden's, crater, rocks and dust on a shadow) |
| `9a71424` | `perf` sets the clouds' place and the shaders' clock | nothing in the game |
| `41363ca` | hair sums in a Burst job | main thread, part of 0.97 ms; check with `perf fight sway` |
| `7deda34` | `Flame shapes` named for the profiler | nothing in play |

For the release lead: `41363ca` is the game's first Burst job. The Android build has to compile it with Burst; not tried.

Poses still made anew (4 KB a picture fight, 2.9 KB still pages): the pose a fighter wears, the mixtures of blows, runs, the raised hands. The pose is held on to across pictures (`start`, `from` in `Runner` and `Daze`), so reusing them needs a rule about who owns which in all those places. The collector's share is 0.01 ms a picture (mean), so not done: a wrong owner would bend a figure.

## Second package, measured (28 December, `perf-after`, `base2*`, `join2*`, `try1*`, `try2*`)

With the fixed clock base and new differ only in the turning lotus and in sparks. Main thread 7.61 to 6.91 ms (crowd 9.29 to 8.37), set-pass 379 to 109 (469 to 142), `Sway.LateUpdate` .97 to .48 ms. `perf fight lines`: 576.6 draw calls against 505.6, so leaving out the outline pass without a line saves 71 a picture.

**Grouped outlines and shadows (`74975e3`): taken out (`52811ff`).** Graphics time 1.96 to 2.82 ms (crowd 2.27 to 2.94), twice; board 34 to 55 % at work, about 78 to 98 W. Outlines alone 2.36 ms (330 set-pass), shadows alone 2.38 ms (195). Reason not found. Read in URP's code: the pass is recorded directly between the opaque pass and the sky, and with `m_CopyDepthMode` 2 (prepass) no depth copy falls there; whether Unity merges it with the opaque pass, stores or resolves cannot be read from the code (Render Graph Viewer or a graphics capture would show it). Each half costs about the same and the two add up, which one break of a pass would not explain. A guess only: the change of drawing order itself. Set-pass 379 to 109 would be the prize if somebody finds a cure.

**Hair job:** 13.5 mm from the old code. Unity's `RotateTowards` leaves a way alone under about 4.5 thousandths of a radian, the job's form did not. Mended in `da81ee5`; the check now also compares both forms with the engine's.

After the mend, on `8e0a0c1` (`fin-fight-sway.txt`): still 13.6050 mm, 3 of 3623576 pieces over 1 mm (`Hair_lock_longL_3` of Lin, piece 4, in "hit2"). The small angles were not the cause.

`4c8d6e6` shows the rest, the hair moving as before (the job writes one angle down, only during the check): for every piece over 1 mm the angle between want and next - root, old and new; the old code against itself with the start moved by a millionth of a metre; the two forms told apart near the same way and near opposite ways. What decides:

- Lead's guess, chance: angles near 180 degrees in all cases, and the old code moves the same pieces about as far by itself. Then the lead takes the job.
- Not chance, to be told apart: the engine takes, within about 4.5 mrad of opposite, a side from want alone (my memory of its source, not checked), the job from the target. Then "the engine against itself with the target on one side or the other" is near 0 and "job against engine" near opposite is large. Mend: the engine's side rule in `Mane.Towards`; the check's last line says which turning sense fits.
- Neither: drop `41363ca` and `da81ee5` (the hair then runs as in `ff798fb`, measured the same as before; `SwayCheck.cs` uses the job's `Mane`, so its job parts go with it).

**Flame shapes (.36 ms, 14 calls): not taken.** The hair's sums had their own plain lists in one file. The flames write through `Threads.Lay` into lists that six effects share (38 calls, 5 of them in `Flames.cs`). A job would need either a second copy of that code, which then drifts from the first, or new lists under all six, which changes all of Lin's fire at the very end of this job. On the phone the game's code is compiled, so the gain there is likely much smaller than in the editor.

## Proof that the hair moves as before

`perf fight sway` (and `perf crowd sway`): every picture the old code (`SwayCheck.cs`, a copy of it as it was) and the new one run from the same state on the real bones; the report says the largest distance between them in mm, of the drawn end of a piece and of what a piece remembers. Expected: under 0.01 mm (rounding only). The times of such a run are not to be compared. When the answer is in, `SwayCheck.cs` and the three lines for it can go.

Not done for the hair: a job (the transform reads and writes stay, more code and a new order among the `LateUpdate`s), and no rest while off the screen (13 fighters at most, seldom outside; the hair would jump when they come back). Cloth does not show in the `where` lists.

## Main thread after the hair (from the `where` lists, mean of a picture, fight / crowd)

`Fighter.LateUpdate` 0.88 / 1.18 ms (closed file), `Holy.LateUpdate` 0.19 / 0.30, `Hud.Update` 0.17 / 0.20 (interface), `Threads.LateUpdate` 0.13 / 0.25, `Hero.Update` 0.13 / 0.12. Each small; nothing taken from them.

## Memory still given out

`Pose` is a class (`Poses.cs:6`) and `Pose.Mix` makes a new one at every call. Done: the two in-between poses of a standing or cheering fighter are written into kept ones, and none is made while paused. Left: the pose a fighter wears (`Stage`, one a picture for each posed one) and those of blows and runs. It is held on to (`start = pose`, `from` in `Runner` and `Daze`), so writing into it in place could change a held pose; not done without a measure that says it is worth it.

The 15 KB on still pages is the same on all three pages. Read in the code, not measured: idle fighters under the page made three to four poses each, a picture. What is left after that needs `perf pages where`. The 1 MB once: the new last list of a `where` run names it.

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
