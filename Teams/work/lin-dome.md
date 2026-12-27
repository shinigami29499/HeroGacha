# Lin: dome and ultimate

- **Task:** the owner, 28 December 2026, words unchanged: "lin dom / lin body animation change: refer this motion. like from standing then like that. dom should be smaller / ulti mate remove the swirling and pull up effect. / dom spear should not create cradle and lower ground" (with `D:/AnimeArt/HeroGacha/work/lin-dome/Sword And Shield Crouch Block Idle.fbx`)
- **Held by:** background agent "lin dome and ultimate" of the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760), branch `worktree-agent-a649b074135e17424`, since 28 December 2026
- **Status:** ready for the lead, since 28 December 2026
- **Plan:**
  1. [x] Ultimate (Dragon Flame): remove the swirl (look) and the pulling up of enemies (mechanic), its ground mark, the stun on leaping and its text. The leap and the two-area smash stay (the smash does not depend on the pull: it measures from the landing).
  2. [x] Fire Dome smaller: radius 1.2 m to about 0.95 m (ball, ring on the floor, every rule that uses the size), still high enough for her head.
  3. [x] No pit look under the Fire Dome. No code digs there: the dark lava plates painted on the floor (`Crater.shader`, the dome branch, reaching 1.58 times the radius) read as lowered ground. Leave only a thin ring at her feet, no dark fill. ("dom spear" read as "dome sphere"; asked. If the owner meant the crater of the ultimate, it is the `Crater.Dig` in `Fx.Slammed`: do not change that unless the lead says so.)
  4. [x] Dome stance: from standing down into a low crouch block and hold it while the dome stands. The poses come from the design team (lead passes them on); until then leave the pose as it is.
- **Result:** points 1 to 4 done; checked in the simulator only, not in Unity
- **Next step:** lead joins; then the live test in Unity (parts in the report) and a picture of the crouch for the owner (`touch skills of a hero`, picture "dome")

Files: `Cyclone.cs`, `CycloneCheck.cs`, `Whirl.cs`, `HeroAreas.cs`, `Hero.cs`, `HeroCounter.cs`, `Kit.cs` (Lin's texts), `Fx.cs` (dome and slam parts), `Crater.shader` (dome branch), `Design/FIGHT.md`, their checks and the matching parts of `Tools/sim`.

## Log

- 28 Dec: taken over, lead branch joined (merge of STATE.md: main's newer line kept). Next: point 1.
- 28 Dec: point 1 done (pull, swirl with Whirl/Threads, pull mark, leap stun, text; slam mark from the start). Simulator: compiles, cyc/linc/dome/play/chk 0 WRONG, daze only the known lines; rounds lin 12.88 to 11.88, mixed 10.75 to 10.50. Not seen in Unity. Lead added point 4: design crouch 0ae1a31. Next: point 2.
- 28 Dec: points 2 and 3 done (Hero.DomeFit .95/1.2 for Lin only; Crater.shader dome branch is a thin ring, no snow patch). compile ok (shaders only compile in Unity), sim dome 0 2 mixed and linc all ok. Next: point 4, merge 0ae1a31.
- 28 Dec: point 4 done (crouch 0ae1a31 wired in HeroCounter.Shelter, blend speed 12). compile ok; sim linc, cyc, dome, play, chk 0 WRONG; head bone 0.88 m, inside the ball; rounds lin 12.13 (before all work 12.88), mixed 10.88 (10.75). Not compiled or played in Unity. Ready for the lead.
- 28 Dec, lead: joined with the check trim on `claude/lin-dome` (DomeCheck keeps both); compiles, `linc`, `cyc`, `dome`, `chk`, `play`, `tall` without WRONG.
