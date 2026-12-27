# Effects and what is measured of them

- **Task:** the WRONG lines about effects, then the other fire effects once the owner has said yes to the cyclone. The owner: "I want all fire vfx better"
- **Held by:** background agent "effects" of the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760), since 28 December 2026, branch `worktree-agent-ac466ad637f013383`
- **Status:** working, since 28 December 2026
- **Plan:** the list below, in that order, done ones marked [x]
- **Result:** four WRONG lines cured (all were checks) and the poses named; see the list
- **Next step:** look at the live test of this work; the fire effects wait for the owner's yes

Lines of the live test: `E:/Project/HeroGacha/Logs/live-11caecd/touch.txt` (build `11caecd`, which holds the fight team's `5bca802`; not `2f07e6f` with the reactions).

- [x] "hits alone": the check was wrong. The two squares of a strong sign cannot put more than about 132 % of a body on screen, older builds logged 174 to 244 %. `Covered` now looks only inside the sign's square (`Hitmarks.Corner`) and leaves out what moves without any sign (`HitCheck.Restless`); it saves `cover-<kind>-off/on.png`. What moved is not proven (no pictures of that moment). Compiles; not run in Unity.
- [x] "marks: lightning ... seen for 2.08 s": the check was wrong. It drops the giant fist 3.2 m beside a hero after 1 s; when that lands on the lightning's burns, the new mark closes the old one, as `Marks.Put` is meant to (1.4 s + 0.6 s). `Autopilot.cs` now picks a place for the fist at least 1.8 m away. Compiles; not run in Unity.
- [x] "areas: rim against the reach ... Circle 4.2 %": the check, as far as can be told without Unity. Only rays 32 to 38 (the near side) read short, and the pictures show the bottom cards and their gradient there. A wrong reach would move all rays. `AreaCheck.cs` now takes only places whose near rim is above 28 % of the screen height. Compiles; not run in Unity.
- [x] Two lines of `holy`: the check was wrong. Sanctuary takes the ally in most danger (`Celeste.Endangered`); the check judged a fixed one, which a Lin in a crowd could outweigh. It now judges the one the rule picks. `holy 0 12 lin`: before 1 of 12 seeds WRONG, after 0 (the colour line stays, known).
- [x] Six blow poses named on their strikes: `dragon` (Lin's slam; the knight keeps `slam`), `coverfist`, `evadeblow`, `sanctuary` (both), `rebirth` (the whole call of Return to Light: hands raised, held, the light sent in the last 0.43 s of the unchanged 1.55 s; `pray` is now unused), `shoot2` (every second shot of Celestia, `HolyHero.NextShot`). No time changed. Simulator: `lin 8 400` 12.88 and `mixed 8 400` 10.75 before and after, `linc`, `holy`, `play`, `chk` no new WRONG. Not seen in Unity.
- [ ] Waits for the owner's yes to the cyclone: the other fire effects one by one, `Teams/work/fire-vfx.md`

Files: `HitCheck.cs`, `Hits.cs`, `Hitmarks.cs`, the marks and areas with their checks, `HolyCheck.cs`, fire and light effects and their shaders.
