# Work note: Celeste's 3D model, her cloth and her own moves

Worker of the Design team lead (`local_4f44660a-4681-4433-bb4b-5434ae25ca4d`). Branch `claude/celeste-model-9471d5`. Written 27 December 2026.

## Task, in the owner's words

On the earlier film (no yes then): "need to update clothing physic, polish it / change pose. only walk, no run. basic attack use staff. posture is less of a good fighter since she is a healer class". Also: "Clothes are good". While working: "tell all child session to predict and go with their work . if need info from web. they r allowed to use cic (claude in chrome to check)".

Order from the coordinator (not the owner's words): in a hurry she turns and walks away forwards; the free hand really holds the robe; the staff's head never covers her face; no smile when hit or falling; both hands grip the staff. Film: standing, walking in several directions, ranged attack, push, heal, being hit, lying. **She goes into the game only after the owner's yes to the film.**

## Done

Commits `ac70766`, `42cbf72`, `fc07d78`: her poses and walk, softer heavier cloth, staff grip and face kept clear, "Lantern" bone at the staff head, film tool, C# side, film.

- Film (in Git): `Design/celeste/model/celeste-moves.mp4`, 650 frames at 20 fps. Sent to the owner in the worker's chat. **No answer yet.**
- C# side: `Assets/Game/HealerCloth.cs`, `HealerMoves.cs`, `HealerBody.cs`; changes in `Cloth.cs`, `Sway.cs`, `Poses.cs`.
- Checked: film frames looked at; C# compiled outside Unity (only old CS0108 warnings).
- Not checked: nothing compiled or played in Unity. Nothing calls `HealerBody` yet. Model export not rebuilt with the new "Lantern". Phone cost not measured.

## Next step

1. Get the owner's answer to the film.
2. Yes: follow `Design/celeste/model/PLAN.md` (export, prefab in `Setup.cs`, sizes in `Joints.cs`, lines in `Fighter.cs` and `Hero.cs`). Prefabs, scenes and `Setup.cs` belong to the main session; ask before changing `Joints.cs` or `make_red.py`.
3. No: change `Tools/healer_moves.py` / `Tools/play_moves.py`, render again, then carry the same change into the `Healer*.cs` files.

The main session is about to test in Unity and the plan limit was at 83 percent: **no heavy render until told**.

## Known faults in the film

- Dark leggings show through the robe slit in some frames (mostly while turning into the hurry).
- Hair and cape still cut into each other a little in attacks and hits.
- The hand that holds the robe is hidden behind her when she is turned away.

## Tried and dropped

- Earlier film: not accepted by the owner (words above).
- Dragging the whole robe side with the holding hand: drew a long blade in the turn. Now only one point follows the hand (at most .09), and only after the turn.
- Second hand on the staff in the send pose: gap .17 until the lead hand was at (.50, -.04, .10) with `above` -.12.
- 2.2 m/s: judged from frames as still a walk; the skills session ("holy") was told, with shot .38 s, push .34 s, heal .45 s (heal now sinks over .75 s).

## Outside Git

- Source body: `E:/Project/HeroGacha/hero.vrm` (main folder, read only; our own VRoid character, see `ASSETS.md`).
- Copies of the film and pose sheet: `D:/AnimeArt/HeroGacha/celeste/model/celeste-moves-fc07d78.mp4`, `celeste-poses-2026-12-27.png`. The pose sheet is older than the last small fixes.
- No `.blend` file is kept: the model is built from the scripts every time (`Tools/make_celeste.py`).
- Programs used: `D:/Blender/blender-5.3.1-windows-x64/blender.exe`, Python with PIL `D:/AnimeArt/env/Scripts/python.exe` (plain `python` can hang on this PC), ffmpeg on PATH.
- Older rescued helper scripts: shared notes folder of the session group, `celeste-model/` (not needed to go on).

## Render again

From the worktree root, PowerShell. Only with 4 GB free and no other Blender running; about 6 minutes, peak about 0.9 GB.

```powershell
& D:/Blender/blender-5.3.1-windows-x64/blender.exe -b --factory-startup -P Tools/celeste_film.py -- E:/Project/HeroGacha/hero.vrm $env:TEMP/celeste film
```

Result: `$env:TEMP/celeste/celeste-moves.mp4`. Use `poses` instead of `film` for stills of the key poses (`poses.png`). The log prints `CHECK worst` cut counts for each part.

C# check without opening Unity: Roslyn `csc.dll` and `dotnet.exe` from `C:/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Data`, `-target:library -nostdlib -langversion:9`, references: `netstandard.dll` 2.1 from `DotNetSdk/packs/NETStandard.Library.Ref`, `Managed/UnityEngine/UnityEngine*.dll`, the main folder's `Library/ScriptAssemblies/*.dll` (without `Assembly-CSharp*` and `*Editor*`); sources `Assets/Game/*.cs` and `Assets/UI/OldPictures.cs`.

## Build the model (only after the owner's yes)

From the worktree root. It writes her files into `Assets/Celeste`; needed so the "Lantern" bone at the staff head is in the export. Not run since that change.

```powershell
& D:/Blender/blender-5.3.1-windows-x64/blender.exe -b --factory-startup -P Tools/make_celeste.py -- E:/Project/HeroGacha/hero.vrm Assets/Celeste
```

## Open questions

- Owner: is the film a yes?
- With "holy" (`local_1260dec0-16aa-481d-b326-e85e25e777cb`), see `Design/celeste/model/PLAN.md`: hit times set to the wind times; light leaves at the staff head; walking speed (2.2 m/s still reads as a walk); the keyed fall needs the knock-down code; sad eyes in `Mood.cs`. Their rules are on `claude/holy-2cc73f` (`1d4b440`, switched off).
