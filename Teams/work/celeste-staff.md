# Work note: Celeste's staff never covers her face

Worker of the Design team lead. Branch `claude/angry-moser-adf22d` (holds a merge of `claude/celeste-model-9471d5`, `7ce3b72`).

## Task, in the owner's words
"Fix staff first. The staff no longer crosses the face; then you see a new film". Neither staff, staff head nor hands may cover her face as the game camera sees it, in every move and between poses. Change nothing else; hands stay on the staff, staff stays out of body and cape, hit times unchanged. Blender tools and `Healer*.cs`. Ask the lead before rendering the film. Film goes to `D:\AnimeArt\HeroGacha\celeste\model\`, show the owner, report READY. No Unity, no merge into main, no push.

## State (stopped at a usage limit)
- Written, NOT yet run to an end: `Tools/celeste_faces.py`, mode `faces` of `Tools/celeste_film.py`. No numbers yet, before or after.
- The fix itself is not started. No motion or C# file is changed. No film rendered.

## Next step
1. `celeste_faces.py` is too slow (over 10 min): vectorise `_cover` with numpy (draw staff/hand triangles first, face only where they overlap), maybe sample 30 steps a second in `more()`.
2. Run: `blender -b --factory-startup -P Tools/celeste_film.py -- E:/Project/HeroGacha/hero.vrm $env:TEMP/celeste faces`, lines `CHECK face` = before.
3. Fix `clear_face` in `Tools/play_moves.py` and `OffFace` in `Assets/Game/HealerBody.cs` together.

## Seen while reading (not yet measured)
- Both only test three points near the staff head (not the lower shaft, not the hands) and skip lying.
- Python uses a fixed camera direction (.72, .69, .25); C# uses the camera forward without perspective.
- Game camera (`FollowCam.cs`): 44 degrees down, 12 m away; she faces up to about 50 degrees into or out of the picture, mirrored to the west.

## Log (27 December 2026)
Work copy for files Git does not take: `D:\AnimeArt\HeroGacha\work\celeste-staff\`.
- start: merged model branch, wrote face check; commit f4bd4cb; result: check too slow, no numbers; next: vectorise.
- resumed: log rule read (bcc1ed6); half done: `Tools/celeste_faces.py` (`_cover`); next: vectorise, measure before.
- measure before (D:\AnimeArt\HeroGacha\work\celeste-staff\faces-before.txt): 4746 moments, staff covers face in 3899, hands in 130; next: fix in play_moves.py.
- first fix in Tools/play_moves.py (clear_face, clear_hand), check re-poses per view; WIP commit; after-run in faces-after.txt; next: tune until 0, then same in HealerBody.cs.
- clearances raised to measured face (screen radius up to .158); after-run in faces-after.txt. HELD: no new Blender job until the main session says the Unity test is done. Baseline "staff stuck in body" run still to do (old play_moves.py from f4bd4cb, mode faces). `Tools/celeste_film.py` holds a temporary `raise SystemExit` line: remove it (git checkout Tools/celeste_film.py).
- C# port of the solve in Assets/Game/HealerBody.cs; compiles outside Unity (exit 0), not played. WIP until the Blender numbers are 0. Next: read faces-after.txt, tune OFF_* in play_moves.py and HealerBody.cs together.
