# Effects and what is measured of them

- **Task:** the WRONG lines about effects, then the other fire effects once the owner has said yes to the cyclone. The owner: "I want all fire vfx better"
- **Held by:** background agent "effects" of the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760), since 28 December 2026, branch `worktree-agent-ac466ad637f013383`
- **Status:** working, since 28 December 2026
- **Plan:** the list below, in that order, done ones marked [x]
- **Result:** nothing yet
- **Next step:** take the task over (WORKING.md, "Read the log before going on"), then the first open point

Lines of the live test: `E:/Project/HeroGacha/Logs/live-11caecd/touch.txt` (build `11caecd`, which holds the fight team's `5bca802`; not `2f07e6f` with the reactions).

- [x] "hits alone": the check was wrong. The two squares of a strong sign cannot put more than about 132 % of a body on screen, older builds logged 174 to 244 %. `Covered` now looks only inside the sign's square (`Hitmarks.Corner`) and leaves out what moves without any sign (`HitCheck.Restless`); it saves `cover-<kind>-off/on.png`. What moved is not proven (no pictures of that moment). Compiles; not run in Unity.
- [ ] "marks: lightning ... seen for 2.08 s"
- [ ] "areas: rim against the reach: ... Circle 4.2 %", single rays at 32 to 38 only
- [ ] Two lines of `holy`, now and then: "Sanctuary: cleansed both", petals let 100 % through to the ally; the check seems to look at an ally another one covers. In the simulator `holy 0 12 lin`
- [ ] Waits for the owner's yes to the cyclone: the other fire effects one by one, `Teams/work/fire-vfx.md`

Files: `HitCheck.cs`, `Hits.cs`, `Hitmarks.cs`, the marks and areas with their checks, `HolyCheck.cs`, fire and light effects and their shaders.
