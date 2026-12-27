# Test team

Test lead: merges READY branches into the main folder, builds and tests in the Unity window, pushes `main` after a pass, keeps `START.md` and `ASSETS.md` up to date. Writes no game code. `STATE.md` belongs to the main session.

- **Task:** "test and ship what is merged" (from the main session, 27 December 2026)
- **Status:** working, since 27 December 2026, 22:25
- **Plan:** 1. log [x] 2. `live.sh build` [x] 3. `touch` [x], `demo`, `combo`, `show` 4. second `touch` 5. if pass: commit Lin's four `.meta`, push, notes, push 6. tell Celestia worker and design lead that Blender is free, report
- **Result:** `64d09d6`: `touch` 8 WRONG lines (some new), `demo`, `combo`, `show` clean, not pushed. `76573f3` merged locally as `a07e605`, under test.

- **Next step:** wait for `touch` of `a07e605`, then `demo`, `combo`, `show`; compare WRONG lines with `Logs\live-64d09d6\touch.txt` and `live-6e51fab\touch.txt`.

Pass: builds, all four run to the end, no exception, no new WRONG line. Fail: exact lines to the area lead, no push.

Do not commit in the main folder: `Fight.unity`, `Arena.asset`, `loop.mp4.meta`, `ProjectSettings`, `Packages`, `Assets/_Recovery`, `AGENTS.md`, `CLAUDE_GLOBAL.md`, `HEROGACHA_*.md`, `SESSIONS_HANDOVER.md`.

## `touch` of `64d09d6`

Log and pictures: `E:\Project\HeroGacha\Logs\live-64d09d6\` (`touch.txt`, `touch-progress.txt`, `touch-editor.txt`, `touch-pictures\`). Run before it: `Logs\live-6e51fab\` (10 WRONG lines).

New WRONG lines, sent to the fight lead:
1. `ground, standing (Lin 1, idle)`: `rim at -0.22 m: ... feet 80.1 cm off (32 judged) WRONG`
2. `stun, hero` and `stun, enemy`: `asked for .3 s: 1.63 s WRONG` (stun is 1.5 s now; probably the check, not verified)
3. `dome of the warrior / knight, against the stance on flat ground`: hips 2.8 / 4.4 cm, head 4.8 / 7.8 cm, `WRONG`

Still WRONG: `hits alone` usual 111 %, cold 134 %, holy 182 %.

Cured: between two who stand firm, neck of the other heroes, Gentle Flame, marks, Unbroken Vow, Return to Light, hold less.

## Queue (merge after `64d09d6`, one branch at a time)

1. Fight `9befef6` on `claude/rules-30db51` (holy beam of the third attack; includes `58e69f2`, the cyclone fire). Check: console without `Game/Thread` errors or pink fire, pictures `cyclone0` to `cyclone7` and `celeste0`, log line `every third one a holy beam: N sent, N as a beam ok`, brightness and draws. Then show the owner both. For `START.md`: "Fire threads: `Threads.cs` and `Thread.shader` draw fire as many thin streaks in five tones; first used by the cyclone (`Whirl.cs`). `Tools/look` shows it outside Unity." and "The heal of Celeste's third attack is a holy beam (`HolyArt.Ray`), there after 0.3 s."
2. Interface `5b0e1a6` on `claude/interface-e197ac` (Celeste is named Celestia wherever the player reads it). Check: Heroes page, her hero page, team positions, bottom block, What's new.
3. Fight `0b1b2d7` on `claude/rules-30db51` (demo playground logic, includes `9befef6`, so merging it takes item 1 too). Check: `touch` part `playground` after `celeste`; last line says the fight came back in the right round with five heroes. No notes text yet.
4. Interface `76573f3` on `claude/interface-e197ac` (includes `5b0e1a6` and `0b1b2d7`, so one merge takes items 1 to 4). Check: Pause, "Playground" (hero switch, every button, speed, "By herself", Reset, back to fight, stick still leads), hold a skill (frosted panel, also on a hero page), small hero cards without number, card animation. Because it holds all queued work, the second `touch` on `64d09d6` is dropped: the run on the merged state repeats those checks.

## Steps
- 21:40 `live.sh build` on `64d09d6`: ok. `touch` started.
- about 21:50 Unity ended with the restart of the main session, during `touch`. No crash in the log (`Logs/editor-ended-2150.log`).
- 22:00 Unity started again by the test lead, `refresh` and `build` ok, `touch` started again. Unity left `Assets/_Recovery/` behind (not committed, not deleted).
- 22:09 `touch` ended: 8 WRONG lines, 0 exceptions. Sent to the fight lead. `demo` started.
- 22:22 `demo` and `combo` of `64d09d6`: 0 WRONG, 0 exceptions. 22:23 `show` done. (First `demo` start did not run: play mode had not stopped. After `live.sh stop`, wait for `playing False` before the next test.)
- 22:23 merged `76573f3` into the main folder (`a07e605`, not pushed), compiled without errors, build ok, `touch` started.
