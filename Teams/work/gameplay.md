# Gameplay batch 1

- **Task:** "start improve code ... refine gameplay. make it better. add more option. what every tf u think of do it." (owner, 30 December 2026; `Teams/confirmed/improve.md`, Gameplay row)
- **Held by:** Claude Gameplay lead (session started by coordinator `local_1269bfa5`), since 30 December 2026
- **Status:** code committed (`0e085a59`), compiles outside Unity, reviewed once, not seen in Unity. **Balance is the Fight lead's** (coordinator, 30 December, `Teams/confirmed/balance.md`): no number of it is changed from here any more
- **Plan:** [x] 1. blessings between story rounds (`Design/BLESSINGS.md`) [x] 2. AUTO ultimates "Wisely/At once" [x] 3. speed x3 [x] 4. heavier hit numbers [ ] 5. blessing balance: Fight lead (`Boons.FoeMore` and the shares at the top of `Boons.cs`) [ ] 6. words from a UI writer (the lead is archived; `boon.*`, `set.ult*`, `set.blessings` in `screens.txt` are placeholders, patch lines too) [ ] 7. main with 1.31 is taken in (`332acc0e`); still to take in `claude/lucid-chatelet-20cec9` once on main, and to see in Unity; `.meta` files of `Boons.cs` and `HudBoons.cs` come then
- **Result:** story chapters 3 to 8, level 4, AUTO, 48 fights each, mean share won: blessings off 49 %; on with `FoeMore` 0: 71 %; .02: 68 %; .04: 55 %. So about .05 keeps the chapters as hard as before; the .06 in the code is a little harder. The table is `Logs/gameplay/m2.txt` (not in Git). An earlier note that .06 is far too much came from 8 fights and was noise
- **Blessings are off by default** (`Saved.Blessings`), so that Interface lead 2 can ship the merged batch; switch it on again with the set numbers
- **Next step:** Fight lead sets the numbers and turns `Saved.Blessings` on by default; then see the screen in Unity
- **Measure:** `python -I Tools/sim/many.py Logs/gameplay/m2.csv Logs/gameplay/jobs.txt 4`; variables `BOONS=0`, `BOONFOE=<FoeMore>`, `ATONCE=1`
