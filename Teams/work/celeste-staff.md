# Work note: Celestia's staff never covers her face

Held by: local_85b6ad3b-ec0a-49da-95af-45fa5af60dcd, since 27 December 2026, 20:00 (about)

Worker of the Design team lead. Branch `claude/angry-moser-adf22d`. Files Git does not take: `D:\AnimeArt\HeroGacha\work\celeste-staff\`. She is called Celestia in texts; folder and code names stay.

## Task
Owner: "Fix staff first. The staff no longer crosses the face; then you see a new film". Neither staff, staff head nor hands may cover her face as the game camera sees it, in every move and between poses. Change nothing else; hands stay on the staff, staff stays out of body and cape, hit times unchanged. Blender tools and `Healer*.cs`. Film to `D:\AnimeArt\HeroGacha\celeste\model\`, show the owner, report READY with crossing counts before/after. No Unity, no merge into main, no push.

## Status
Working since 28 December 2026, 05:38: rest of the quick check (from moment 3000); stop at 6:00 (owner). Not finished.

## Plan
1. [x] Check that counts face crossings (`Tools/celeste_faces.py`, mode `faces`).
2. [x] Measure before.
3. [x] Fix in `Tools/play_moves.py` and `Assets/Game/HealerBody.cs` (written; numbers not yet 0).
4. [ ] 0 crossing moments; staff no more in body or cape than before.
5. [ ] Render the film, show the owner, report READY.

## Result
- Before (16 views): 3899 of 4746 moments crossed (hands in 130).
- Quick run, 6 views, current code (larger clearances): **1 crossing moment in 4600** (of 4746), in "moves out of a walk". Stopped at 01:04 before the end, so no per-part, staff-in-body or grip-gap lines. File: `faces-after-quick-stopped-4600.txt` in the work folder. The 16-view run and a 6-view "before" are not done.
- C# holds the same clearances, compiles outside Unity (at the C# port), not played.

## Next step
Owner's order: stop all work at 6:00 on 28 December 2026 and stand by. Start no Blender run that cannot end by 5:55.
1. When the release lead says the APK build is done: `FACEQUICK=1` run of mode `faces` into `faces-after.txt` (about 20 min). Look at the `HIT` and `CHECK` lines.
2. Baseline: `git show f4bd4cb:Tools/play_moves.py > Tools/play_moves.py`, run with `FACEQUICK=1` into `faces-before.txt` (about 20 min), `git checkout Tools/play_moves.py`. It gives "before" for the same 6 views and the "stuck" lines (staff in body).
3. Full 16-view run (about 50 min), then ask the design lead before rendering the film.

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
- 28 Dec 01:04: quick run stopped (owner's Unity test); 1 crossing in 4600 of 4746 moments (6 views); next: faster check, then full runs when the release lead says.
- 28 Dec: check made cheaper without Blender (skins only staff and hands per view, face once a step); Part.places equals Actor.places on random data; not run in Blender yet.
- 28 Dec 01:41: Blender free (lead); quick run (FACEQUICK) to the end, into faces-after.txt.
- 28 Dec 01:42: quick run stopped after 1 min for a Unity turn (no result); pose worker told. Next: restart it when Unity is done.
- 28 Dec 01:43: release lead told "Design Blender gone"; waiting.
- 28 Dec 01:46: both Unity turns done (lead); quick run (FACEQUICK) into faces-after.txt.
- 28 Dec 01:59: quick run stopped for the APK build at 3000 of 4746 moments, 0 crossings so far (faces-after-quick-stopped-3000.txt). Next: restart it when the release lead says so.
- 28 Dec 02:00: owner's 6:00 stop noted; state above is current.
- 28 Dec 05:38: Blender free (lead); quick check from moment 3000 into faces-after-rest.txt, killed at 05:54 if still running.
