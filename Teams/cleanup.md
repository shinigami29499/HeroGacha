# Code clean-up lead

## Now (30 December)

**READY** on `claude/angry-kowalevski-1e7606`: 1.31 is in, the game compiles, one fight was built and played, old saves load. Not tried: a phone, a release build. The task is done; a later round takes the lists below once the open branches are in.

- **Task:** "start improve code. remove dead code, remove stpid code but not break the game." (owner, 30 December 2026; `Teams/confirmed/improve.md`, row "Code")
- **Held by:** code clean-up lead, session started by the coordinator, since 30 December 2026

## What went, and why

| What | Why it was dead |
| --- | --- |
| The "red night" in `Fx.cs` and three shaders | nothing set it, so it was always zero |
| Unused effects code in `Fx.cs`, the camera close-up in `FollowCam.cs` | nothing called them |
| Fields, methods and counters in about 30 game files, `Progress.Slot`, `Updates.CheckLine` | never used, or written and never read |
| `Feet.cs`, `FeetSource.cs`, the Unity template's welcome page and 2D scene, two one-off art scripts, a tracked `.pyc` | nothing referred to them |
| `Guest.cs`, `Assets/Hero`, the borrowed-model and Unity-chan fallbacks (one commit, can be dropped) | `Guest.Wanted` was false, and `Assets/Design/Hero.fbx` is always there, so none could run |
| 22 copies of the check files' `Say` | one in `Verdict.cs` |
| The same hand maths in `RapierHand.cs` and `SpiritHand.cs` | one helper |

## Proof that nothing changed

- Simulator, 18 modes and `blade`, `spirit`, fixed seeds: same output byte for byte before and after, on 1.31 (only the random-draw lines of `progress` differ, as between two runs of the same code).
- Game, editor and player code compile. `Tools/comments.py` is silent.
- No new merge conflict with the unmerged branches.
- A second worker that wrote none of it found no fault in saves, updates, signing or behaviour.
- Built fight in Unity (Android target, no window): build, demo and `Tools/three.sh fight` passed, 0 exceptions, compile or shader errors; the picture looks whole. `Tools/three.sh saves` passed.

## Left for the owners of the files

- **Interface (`Hud*.cs`):** no caller: `Hud.Balance`, `Hud.Try`, the six-argument `Sheet_`, `Tile`, `Edge`. Never read: `wash`, `Violet`, `Lane.who`, `HelpChapter.id`, `Ticket.at`. Written, never read: `Bar.trough`, `endBack`. Unused parameter: `hero` of `Staged`.
- **Gameplay:** `Fighter.cs`: `FaceTurn` never read, `Fine(bool)` never called (so `small` is always true), `Stagger` ignores `seconds`. `Hero.cs`: `Kicking`, `first`, `wish` never read. `Autopilot.cs`: `Columns` ignores `touch`, `Footwork.Look` ignores `log`, own `Say` copies.
- **After the open branches are in:** `Hero.Drinks`, `Setup.BuildAndPack`.
- **Release lead, lines that are now stale:** `START.md` 19, 23, 35, 61, 67, 68, 80, 81, 85, 145; `ASSETS.md` 3, 4, 13; the usage line of `Tools/vrm2fbx.py`.

## The old clean-up (`claude/cleanup` `934d75f9`)

Held because its full check in Unity showed "fallen, hips 108.9 cm WRONG" and 269 `MissingReferenceException`; `main` showed neither. It is not merged or copied. Its phone savings (small meshes, ASTC) are not taken over: this job is dead and clumsy code only.
