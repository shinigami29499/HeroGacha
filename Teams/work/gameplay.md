# Gameplay batch 1

- **Task:** "start improve code ... refine gameplay. make it better. add more option. what every tf u think of do it." (owner, 30 December 2026; `Teams/confirmed/improve.md`, Gameplay row)
- **Held by:** Claude Gameplay lead (session started by coordinator `local_1269bfa5`), since 30 December 2026
- **Status:** code committed (`0e085a59`), compiles outside Unity, reviewed once, not seen in Unity. **Balance is the Fight lead's** (coordinator, 30 December, `Teams/confirmed/balance.md`): no number of it is changed from here any more
- **Plan:** [x] 1. blessings between story rounds (`Design/BLESSINGS.md`) [x] 2. AUTO ultimates "Wisely/At once" [x] 3. speed x3 [x] 4. heavier hit numbers [ ] 5. blessing balance: Fight lead (`Boons.FoeMore` and the shares at the top of `Boons.cs`) [ ] 6. words from a UI writer (the lead is archived; `boon.*`, `set.ult*`, `set.blessings` in `screens.txt` are placeholders, patch lines too) [ ] 7. take in 1.31 and `claude/lucid-chatelet-20cec9`, see in Unity; `.meta` files of `Boons.cs` and `HudBoons.cs` come then
- **Result:** `FoeMore` stands at .06, which is too much: chapter 7, level 4, AUTO, 8 fights, won 50 % without blessings and 38 % with them. Without any growth of the enemies (older shares as multipliers, 32 fights) chapter 8 went from 38 % to 94 %
- **Blessings are off by default** (`Saved.Blessings`), so that Interface lead 2 can ship the merged batch; switch it on again with the set numbers
- **Next step:** Interface lead 2 gets the commit to merge (`HudSettings.cs`: two added lines); the measurement below is read and handed to the Fight lead
- **Measure:** `python -I Tools/sim/many.py Logs/gameplay/m2.csv Logs/gameplay/jobs.txt 4`; variables `BOONS=0`, `BOONFOE=<FoeMore>`, `ATONCE=1`
