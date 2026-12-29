# Gameplay batch 1

- **Task:** "start improve code ... refine gameplay. make it better. add more option. what every tf u think of do it." (owner, 30 December 2026; `Teams/confirmed/improve.md`, Gameplay row)
- **Held by:** Claude Gameplay lead (session started by coordinator `local_1269bfa5`), since 30 December 2026
- **Status:** working: code written, compiles outside Unity; balance being measured
- **Plan:** [x] 1. blessings between story rounds (`Design/BLESSINGS.md`) [x] 2. AUTO ultimates "Wisely/At once" [x] 3. speed x3 [x] 4. heavier hit numbers [ ] 5. tune `Boons.FoeMore` in the simulator [ ] 6. agree words with UI writer, screen with Interface lead 2 [ ] 7. take in 1.31, see in Unity
- **Result:** not committed yet; not seen in Unity
- **Next step:** `python -I Tools/sim/many.py Logs/gameplay/m1.csv Logs/gameplay/jobs.txt 4`, pick `FoeMore` so that the win rate with blessings is near the one without
