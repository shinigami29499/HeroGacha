# Work note: Celestia's staff never covers her face

Held by: local_85b6ad3b-ec0a-49da-95af-45fa5af60dcd, since 27 December 2026, 20:00 (about)

Worker of the Design team lead. Branch `claude/angry-moser-adf22d`. Files Git does not take: `D:\AnimeArt\HeroGacha\work\celeste-staff\`. She is called Celestia in texts; folder and code names stay.

## Task
Owner: "Fix staff first. The staff no longer crosses the face; then you see a new film". Neither staff, staff head nor hands may cover her face as the game camera sees it, in every move and between poses. Change nothing else; hands stay on the staff, staff stays out of body and cape, hit times unchanged. Blender tools and `Healer*.cs`. Film to `D:\AnimeArt\HeroGacha\celeste\model\`, show the owner, report READY with crossing counts before/after. No Unity, no merge into main, no push.

## Status
Working since 28 December 2026, 00:40: quick measuring run (FACEQUICK) in Blender. Not finished.

## Plan
1. [x] Check that counts face crossings (`Tools/celeste_faces.py`, mode `faces`).
2. [x] Measure before.
3. [x] Fix in `Tools/play_moves.py` and `Assets/Game/HealerBody.cs` (written; numbers not yet 0).
4. [ ] 0 crossing moments; staff no more in body or cape than before.
5. [ ] Render the film, show the owner, report READY.

## Result
- Before: 3899 of 4746 moments crossed (hands in 130). Last measured fix, with too small clearances: 835 (hands 112).
- Larger clearances (measured face): no numbers yet; the run took over 30 minutes and was stopped.
- C# compiles outside Unity, not played.

## Next step
1. When Blender is free: run mode `faces` with `FACEQUICK=1` (6 views, prints PROGRESS lines) into `faces-after.txt`, tune `OFF_*` in `Tools/play_moves.py` and `Assets/Game/HealerBody.cs` together until 0.
2. Then the full run (no FACEQUICK), and the baseline for the "stuck" lines (staff in body): `Tools/play_moves.py` of f4bd4cb in place, run, restore.
3. Heal (hands high) and moves out of a walk are the worst places.

## Log (27 December 2026)
Work copy for files Git does not take: `D:\AnimeArt\HeroGacha\work\celeste-staff\`.
- start: merged model branch, wrote face check; commit f4bd4cb; result: check too slow, no numbers; next: vectorise.
- resumed: log rule read (bcc1ed6); half done: `Tools/celeste_faces.py` (`_cover`); next: vectorise, measure before.
- measure before (D:\AnimeArt\HeroGacha\work\celeste-staff\faces-before.txt): 4746 moments, staff covers face in 3899, hands in 130; next: fix in play_moves.py.
- first fix in Tools/play_moves.py (clear_face, clear_hand), check re-poses per view; WIP commit; after-run in faces-after.txt; next: tune until 0, then same in HealerBody.cs.
- clearances raised to measured face (screen radius up to .158); after-run in faces-after.txt. HELD: no new Blender job until the main session says the Unity test is done. Baseline "staff stuck in body" run still to do (old play_moves.py from f4bd4cb, mode faces). `Tools/celeste_film.py` holds a temporary `raise SystemExit` line: remove it (git checkout Tools/celeste_film.py).
- C# port of the solve in Assets/Game/HealerBody.cs; compiles outside Unity (exit 0), not played. WIP until the Blender numbers are 0. Next: read faces-after.txt, tune OFF_* in play_moves.py and HealerBody.cs together.
- evening: own long run stopped (over 30 min, during Unity test), temporary hold line removed; next: faster solver.
- Blender allowed again (owner: "yes"); measuring the larger clearances into faces-after.txt.
- 22:40 full run too slow to follow (over 30 min); added PROGRESS lines and FACEQUICK (6 views) to celeste_faces.py for tuning; ended at 23:00 at latest (Unity test waits).
- 23:00 full run stopped without result; Unity test running. Next: after the test lead's word, run with FACEQUICK=1 and tune.
- 28 Dec 00:40: Blender free (lead's go); FACEQUICK run into faces-after.txt.
