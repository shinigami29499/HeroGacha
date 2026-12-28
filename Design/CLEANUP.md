# Clean-up of 28 December 2026: what went, what it saves, what is left

Branch `claude/cleanup`, on top of `bd4ded5d` (1.23). Everything was checked without Unity: by compiling, by the simulator and by reading the built files. **Nothing here has run in Unity or on a phone yet.** Each number says whether it was measured, counted, calculated or estimated.

## What changed

| Change | What it saves | How we know |
| --- | --- | --- |
| Every fighter wears a small mesh (`Slim.cs`, made by `Assets/Editor/Slimmer.cs`). The leader has levels 1 and 3, all others have 2 and 3. The same triangles are drawn as before. | The processor bends about 134,000 corners for a picture with 11 fighters instead of 417,700, which is 68 % less. | Counted in `Generated/Chibi.asset`. The time saved is not measured. |
| The large body for close-ups ("Full") no longer goes into the game. No code showed it. | 42,562 corners in the file and in memory. | Counted |
| The floor, the menu background and the old portraits are stored as ASTC 4x4 on Android. | 39.7 MB become 12.1 MB, in the unpacked game and in memory. | Before: measured in the 1.22 build. After: calculated. What the APK itself saves is not known. |
| The meshes of the arena are no longer readable. | About 13 MB of memory on the phone. | Estimated from the size of the file |
| The checks are compiled only in the editor, in development builds and in the simulator. | The game code shrinks from 1,311,744 to 743,424 bytes before IL2CPP. | Measured by compiling the phone's version |
| The mouth throws no floor shadow of its own. | One draw call for each fighter. | Counted. Its shadow lay inside that of the head in all 350 directions tried, with the face at rest. |
| Unused members are gone, and so is the "red night", whose value was always zero. | A few operations for each point of sky and stage. | Read in the code |
| The welcome page and the 2D scene of Unity's template are gone. | Nothing on the phone. | They were not in the build. |

## The checks and the phone's version

The check files begin with `#if UNITY_EDITOR || DEVELOPMENT_BUILD`. In the editor they run as before. `Tools/compile.sh` sees only the editor's version, so **run `Tools/compile_player.sh` before a release**: it reports game code that needs a check. A new check file should begin with the same line. A release build no longer understands `-demo`; no tool in the project used it there.

## What has to be looked at in Unity

1. Build the fight (`Setup.Build`). The log must show "Mesh Body near", "Body far", "Face near" and "Face far" with their corners, and no line "could not be cut down". If that line appears, the full mesh is used and nothing breaks, but nothing is saved.
2. Run `perf fight` twice before and twice after, with the same seed. "Same fight if the same", triangles and picture must agree. Draw calls should fall by about one for each fighter. Compare the main thread, the render thread and the memory of the meshes.
3. Change the leader in a fight. The face must keep its expression, and the body must not jump or vanish at the edge of the picture. Look at a dodge (after-images), at a fallen fighter (height above the floor) and at the floor shadow.
4. Look at the live commands `bones`, `bones full` and at Game/Face pictures. They fetch the full meshes again (`Slimmer.Whole`).
5. On Android, look at the floor close by, at the menu background (soft gradients) and at the sky, whose shader lost the red night.
6. Run the release checks once, because every check file was touched.

## What the phone really draws

- **Quality:** Android starts with "Medium" (two bones for a corner, although `Joints.cs` asks for four on the bodies). The editor measured "Ultra".
- **Pipeline:** the file named in Git is `Assets/Settings/UniversalRP.asset`, but `Setup.Pipeline` puts `Assets/Generated/Pipeline.asset` in its place on every level at each build. The phone therefore gets the same expensive settings as the editor: MSAA 4, HDR, a depth texture made by a pass of its own, full resolution, and SMAA on the camera.
- **Triangles of one fighter (Lin):**

| Level | Depth | Colour | Outline | Floor shadow | Together |
| --- | --- | --- | --- | --- | --- |
| 1, leader | 26,247 | 26,247 | 24,739 | 26,247 | 103,480 |
| 2, everybody else | 13,373 | 13,373 | 12,673 | 13,373 | 52,792 |
| 3, only after-images today | 7,037 | 7,037 | 6,673 | 7,037 | 27,784 |

Eleven fighters make about 631,000 of the 918,000 triangles measured. The other 287,000 are stage and effects. One fighter also makes about 36 draw calls (11 parts in three passes, four of them with an outline, less the mouth's shadow), so eleven make roughly 400 of the 487.

## A budget for the phone

Proposed for a fight with 11 fighters: at most 650,000 triangles, 300 draw calls and one kind of anti-aliasing. These limits are a starting point and must be corrected after the first measurement on a phone. The steps are calculated for five heroes and six enemies. All of them can change the look or need a test, so none was taken.

| Step | Exact change | Calculated result |
| --- | --- | --- |
| Lighter enemies | `Foe.cs`, `Awake`: `Light(2)` becomes `Light(3)`. The small mesh already holds that level. | 918,000 to 768,000 triangles |
| Lighter companions | `Hero.cs`: `Light(leads ? 1 : 2)` becomes `Light(leads ? 1 : 3)`. | to 668,000 |
| Lighter leader | the same line: `leads ? 2 : 3` | to 617,000 |
| One face, one draw | Put the seven small face parts on one sheet and into one submesh. `_Cutoff` and `_Front` then have to come from the corners, because they differ between the parts. | about 17 draw calls less for each fighter: 487 to about 300 |
| One anti-aliasing | In `Setup.Scene`, `view.antialiasing = AntialiasingMode.None` for Android, and keep MSAA 4. Thin lines get rougher; soften the inner lines in `Toon.shader` first. | three passes over the whole picture less |

The batcher works: the fighters' materials are copies, not property blocks. Set-pass calls stay high because every part changes material and pass. Drawing outlines and shadows in one go was tried before: set-pass calls fell from 379 to 109, but the desktop GPU needed 2.82 ms instead of 1.96 ms, so it was taken out. It deserves a second look on a phone only.

## Further gains, the largest first

1. **Measure on a phone.** Nobody has done it yet, and every order below is a guess until then. Use a development build, which still contains the checks.
2. **Lighter bodies and one face**, as in the budget.
3. **SMAA off on Android.** Measure with `perf fight nosmaa` and compare the pictures.
4. **Render scale of .85 on weak phones** (`pipe.renderScale` in `Setup.Pipeline`). That is 28 % fewer points; text of the interface is not affected if its canvas stays an overlay.
5. **The depth pass.** It costs a full drawing of all bodies (about 160,000 triangles) and exists for the lines inside the figures. Leaving out the face parts, or drawing it only for the leader, would need a look at the lines.
6. **The bodies bent by the GPU** (`gpuSkinning` in the player settings). Compare the main and render threads on the phone.
7. **Packages of the 2D template** (`com.unity.2d.*`, `visualscripting`, `timeline`, `collab-proxy`, `learn.iet-framework`). No game code names them, and the 2D animation package runs a small update for every picture. Remove them in Unity's Package Manager, one at a time, and then run both compile scripts.
8. **Poses are made anew for every picture**, about 4 KB. A pool would remove most of it, but the poses are passed on and kept in places, so the fight lead has to decide.
9. **The rest of the code in the APK:** stripping level "Medium" and IL2CPP "smaller builds". Both need a complete test on a phone.
10. **Old portraits** (`faces.png`, 3.4 MB after this change). Heroes without drawings now borrow Lin's, so the sheet seems to be unreachable. `skills.png` is still used.
11. **Unity's logo at the start** takes 2.7 MB unpacked. That is the owner's choice.
12. **`Assets/UnityChan`** lies only on this PC (142 MB), not in Git and not in the game. Deleting it cannot be undone, so the owner has to say yes.
13. `Hud.Try`, `FollowCam.Close` with the close-up behind it, and the counters `Live` in `Alight.cs` and `Footfire.cs` are unused as well. They stayed because other teams are working on those lines.
