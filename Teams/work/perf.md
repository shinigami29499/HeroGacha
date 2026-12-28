# Performance and battery, first measure

- **Task:** "Optimzed perf and battery consumption without breaking the game or make it less smooth" (owner, 28 December 2026)
- **Held by:** Orca worker `Orca · HG fight · perf`, under the fight lead `orca_session_id:005b64a7-58ac-478e-b687-ccf2f0b8c7e3`, since 28 December 2026
- **Status:** working, since 28 December 2026
- **Plan:** 1. [x] measuring tool (`PerfCheck.cs`, command `perf`)  2. [ ] read the code, table below  3. [ ] READY 1, lead runs `perf`  4. [ ] changes one at a time, each with number before and after
- **Result:** tool compiles (`Tools/compile.sh`, `Tools/comments.py`, `Tools/sim/run.sh build`); not run in Unity
- **Next step:** finish the table (step 2), then send READY 1
- Brief: `D:/AnimeArt/HeroGacha/work/briefs/fight-perf.md`. No change to the motion files until the lead says the motion work is out.

## Steps
- tool written and wired (`Autopilot.cs`, `Assets/Editor/Live.cs`); next: step 2
