# Fails of the run of 1.3 (`live-9b8025d`)

- **Task:** the release lead, 28 December: `0e05687` went out in 1.3 with these lines ("ship minor bugs, send them back"); fix, then join the release queue. Log `E:/Project/HeroGacha/Logs/live-9b8025d/touch.txt` (read only)
- **Held by:** orca_session_id:7f390958-ba90-45a5-b8f7-7ea4dad754b5 (main session, doing the fight role), since 28 December 2026, from the fight team lead
- **Status:** working, since 28 December 2026
- **Lines** (find first whether the game or the check is wrong):
  1. [ ] `status too much poison, bar / block: segments 0.000 of life 0.665` and `status deadly poison: WRONG`
  2. [ ] `status enemy after 1.01 s: ... stun 1.02 to 1.17`
  3. [ ] `ground, standing (Lin 1, idle): ... rim at 0.12 m: feet 13.3 cm off`
  4. [x] (lead, 28 December: the check now says "not tried" when the round starts again under her; compiles, not run) `leap: broke off after 22 s`, `MissingReferenceException` (a destroyed `Hero`), `Autopilot.cs:307`
  5. [ ] `daze, hero, knocked away and stunned: lay`, `stars`
  6. [ ] `reactions, hero and enemy, Slam and Stun: acts again after 2.37 s`
  7. [ ] `crowd: ... at most 24.5 cm at once (Lin 3, stance)`
  8. [ ] `dome of the warrior ... size -0.001`
  9. Not ours as far as seen: the button and menu lines (`before the buttons`, `help`, `playground screen ... no button`) are the interface team's; `chains, fists and feet ...` is a line to look at (cut off in the log here)
- **Result (28 December, compiles, simulator clean, not run in Unity yet):**
  - 1: game fault: the last tick of burn or poison went through `Parry`, so it could be blocked, evaded or answered; `Wither` now uses `Take`. The bars: most likely Celestia cleansed him; the check tries again.
  - 2: check: an ultimate begins a running stun anew by rule.
  - 3: not found; the check now says which foot, picture and state. It came again in the run of 07:28 (middle, 18 cm).
  - 5: check: Celestia took the stun off (`Fighter.Cleaned`); once more then.
  - 6: check: a stun holds the body .1 s first, limit .31 s.
  - 7: not found; simulator at most 8 cm; the check now says when and how hard it was pushed.
  - 8: check: sums as floats lose a thousandth, doubles now.
- **Next step:** Unity run of this commit: `touch status,ground,daze,reactions,dome`
