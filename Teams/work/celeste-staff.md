# Work note: Celestia's staff never covers her face

Held by: background worker of the main session, from local_85b6ad3b-ec0a-49da-95af-45fa5af60dcd, since 28 December 2026, 07:40

Worker of the Design team lead. Branch `claude/angry-moser-adf22d`. Files Git does not take: `D:\AnimeArt\HeroGacha\work\celeste-staff\`. She is called Celestia in texts; folder and code names stay.

## Task
Owner: "Fix staff first. The staff no longer crosses the face; then you see a new film". Neither staff, staff head nor hands may cover her face as the game camera sees it, in every move and between poses. Change nothing else; hands stay on the staff, staff stays out of body and cape, hit times unchanged. Blender tools and `Healer*.cs`. Film to `D:\AnimeArt\HeroGacha\celeste\model\`, show the owner, report READY with crossing counts before/after. No Unity, no merge into main, no push.

## Status
Running again since 28 December 2026, 07:40: the owner gave the go for all open work. Not finished.

## Plan
1. [x] Check that counts face crossings (`Tools/celeste_faces.py`, mode `faces`).
2. [x] Measure before.
3. [x] Fix in `Tools/play_moves.py` and `Assets/Game/HealerBody.cs` (written; numbers not yet 0).
4. [ ] 0 crossing moments; staff no more in body or cape than before.
5. [ ] Render the film, show the owner, report READY.

## Result
- Before (16 views): 3899 of 4746 moments crossed (hands in 130).
- Quick check, 6 views, current code, whole sequence in two pieces: **1 crossing moment in 4746**. Moments 0 to 2999: 0 (`faces-after-quick-stopped-3000.txt`); 3000 to 4746: 1 (`faces-after-rest.txt`): moment 4177, "moves out of a walk", yaw -50, staff, solver found no room (0.075 m short). The 16-view run is not done.
- Staff in body (only moments 3000 to 4746): "moves out of a walk" 99 of 501 looked at, "hit out of a walk" 0 of 81. **No baseline yet**, so not known whether worse than before.
- **Grip gap (second hand to shaft) is larger than before:** "moves out of a walk" 0.200 m (before 0.176); earlier runs of the fix also showed more in shy, push, hit and lying (up to 0.10, before 0.04 to 0.07). Must be fixed: hands stay on the staff.
- C# holds the same clearances, compiles outside Unity (at the C# port), not played.

## Next step
Owner's order: stand by since 6:00 on 28 December 2026. Go on only on a new word from the owner or the design lead.
1. Baseline: `git show f4bd4cb:Tools/play_moves.py > Tools/play_moves.py`, run mode `faces` with `FACEQUICK=1` into `faces-before.txt` (about 20 min), `git checkout Tools/play_moves.py`. Gives "before" gap and "stuck" lines.
2. Fix the grip gap (`clear_hand` slides the second hand lower than the arm reaches) and the one crossing, in `Tools/play_moves.py` and `Assets/Game/HealerBody.cs` together.
3. Full 16-view run (about 50 min; `FACEFROM=<moment>` goes on after a stop), then ask the design lead before rendering the film.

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
- 28 Dec 05:49: quick check complete: 1 crossing in 4746 moments (6 views); grip gap grew; stopped for the owner's 6:00 order.
- 28 Dec 07:40: taken over by a background worker of the main session (owner: go for all open work). Heavy lock is with the Unity test, so code first: grip gap, one crossing, faster check.
- 28 Dec 07:55: pose solver faster (only what hangs on a turned bone is placed again, own cross product): 1242 poses bit-equal, 1.7x faster. Blender-free harness for gap and clearance: D:\AnimeArt\HeroGacha\work\celeste-staff\harness.py (joints read from hero.vrm, same 4746 moments).
- 28 Dec 08:10: grip fixed (second hand: hold point within arm reach, hand turn searched round the shaft, arrives early) and final lean taken from the real fist (moment 4177 clear in the harness), in play_moves.py and HealerBody.cs; compiles. Blender check still to run (lock with the Unity test).
- 28 Dec 08:30: harness numbers (6 views, all 4746 moments): largest second-hand gap per move before the fix .042/.175/.052/.057/.040/.037/.176/.056 (shy/ranged/push/heal/hit/lying/walk/hit walk), now .018/.025/.024/.025/.025/.019/.035/.025. Slide .18 to .04 while both hands hold; reach arrives early (1-(1-grip)^4); film posed for its own camera. Compiles. Open: 49 moments where the staff fist jumps over 25 cm in 1/30 s (same as the first fix, none before): she turns in a walk, the asked fist crosses under her face, the staff changes side in one step.
- 28 Dec 08:30: waiting for the heavy lock behind the release lead (coordinator's order).
- 28 Dec 09:25: baseline "staff stuck in body" done (stuck_before.json). First third of the 16-view Blender run: 12 crossing moments (open free hand in heal by 4 cm2 at most; staff while lying down). Fixed: fist radius .20 to .22, solver knows the staff is drawn to the floor while she lies. The check now also runs in plain Python on meshes dumped once (dump.py, fcheck.py in the work folder; same pixel counts as Blender). Running: full 16-view check (fcheck.py), stuck count (Blender).
- 28 Dec 09:45: full run with radius .22: 7 moments with 7 to 20 pixels of the staff fist (yaw -50, -4 m), radius raised to .235; full run again.
- 28 Dec 10:12: full 16-view run with radius .235: 1 moment left of 4746 (4482, 2 pixels of the staff head), stuck count 141 of 1564 (before 222). Head clearance .26 to .265; full run and film now.
- 28 Dec 10:36: with .265 still 2 pixels (4482: edge of the head ring, radius .106). Head clearance .272; full run again, then the film again.
- 28 Dec 11:00: full check on the final code (02052df), 16 views, all 4746 moments: 0 crossings (staff, staff head, hands). Staff stuck in body, hair or clothes: 142 of 1582 samples, before the fix 222 (worse only: walk to the enemy 0 to 3 of 20, hit out of a walk 0 to 2 of 81). Second-hand gap now / before: shy .026/.042, ranged .027/.175, push .044/.052, heal .023/.057, hit .026/.040, lying .024/.037, moves out of a walk .045/.176, hit out of a walk .026/.056. Next: render the film with this code, look at it.
