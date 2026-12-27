# Test team

Test lead: merges READY branches into the main folder, builds and tests them in the Unity window, pushes `main` after a pass, keeps `START.md` and `ASSETS.md` up to date. Writes no game code. `STATE.md` belongs to the main session.

- **Task:** "test and ship what is merged" (from the main session, 27 December 2026)
- **Status:** working, since 27 December 2026
- **Plan:** 1. log [x] 2. `live.sh build` 3. `touch`, `demo`, `combo`, `show` 4. logs and pictures 5. commit Lin's four `.meta`, push, notes, push 6. tell Celeste worker, report
- **Result:** none yet. Main folder at `64d09d6` (fight `bf0a3c0`, interface `8855d41`), not pushed.
- **Next step:** `bash Tools/live.sh build` in `E:\Project\HeroGacha`; `Logs/editor.log` must say `run: ok, from the recording`.

Pass: builds, all four run to the end, no exception, no new WRONG line. Fail: exact lines to the area lead, no push.

Do not commit in the main folder: `Fight.unity`, `Arena.asset`, `loop.mp4.meta`, `ProjectSettings`, `Packages`, `AGENTS.md`, `CLAUDE_GLOBAL.md`, `HEROGACHA_*.md`, `SESSIONS_HANDOVER.md`.

## Steps
- 21:40 `live.sh build` on `64d09d6`: ok. `touch` started.
- about 21:50 Unity ended with the restart of the main session, during `touch`. No crash in the log (`Logs/editor-ended-2150.log`).
- 22:00 Unity started again by the test lead, `refresh` and `build` ok, `touch` started again. Unity left `Assets/_Recovery/` behind (not committed, not deleted).
- Waiting after this run: fight READY `58e69f2` (cyclone fire, `claude/rules-30db51`). Merge after the four tests, then build and test again, check console for `Game/Thread`, pictures `cyclone0` to `cyclone7`, and show the owner.
