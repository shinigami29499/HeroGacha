# Fails of the combined run of 28 December (`live-4a48a1c`)

- **Task:** the release lead: combined run failed on `5318bb2`; fix the fight team's lines and rejoin the queue. Log `E:/Project/HeroGacha/Logs/live-4a48a1c/touch.txt` (read only)
- **Held by:** background agent "fix the run" of the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760), since 28 December 2026
- **Status:** working, since 28 December 2026
- **Plan:**
  1. [ ] `status hero/enemy: asked for .2 s: 1.5 s WRONG` and `status later ... stun 0.00 of -1.00`: likely the check, since a second stun no longer makes a running one longer (`Design/REACTIONS.md`, `Reactions.cs` `Daze_`). Prove it.
  2. [ ] `stun, enemy: asked for .3 s: 1.93 s`: likely the time in the air, which no longer counts. Prove it.
  3. [ ] `reactions: gave up after 300 s`, paused True, page "hero", round 4 (`ReactCheck.cs`): who opened the hero page? The part must never hang.
  4. [ ] `leap, out of reach ... the others fell WRONG`
  5. [ ] `fallen, way after coming to rest: heroes hips 4.6 cm`
  6. [ ] `hits alone, usual ... covers 0 % of the body` (`HitCheck.cs`, changed in `2205f2f`)
  7. [ ] `soft, menu to the notes ... 56.4` is the interface team's: leave it.
- **Result:** nothing yet
- **Next step:** point 1
