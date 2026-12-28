# Lower guard, no raised block, common walk and run for Lin, gait fitted to each speed

- **Task:** design lead, 28 December 2026 (brief `D:/AnimeArt/HeroGacha/work/briefs/guard-gait.md`). Owner: "remove curreny block posture as it hand raise too high look weird / combat posture is current but qwith two hand lowering guard a bit / walk when not combat will use common montion / running will use common motion / Walk and run motion of lin shouldnt have her hand raise guard".
- **Held by:** design worker, branch `claude/guard-gait`, since 28 December 2026
- **Status:** READY A sent (lower guard), 28 December 2026. Final split from the lead: mine are `Poses.cs`, `PosesSkills.cs`, `Design/MOTION.md`, this note; `Runner.cs`, `RunCheck.cs`, `Footwork.cs`, `Fighter.cs`, `Stance.cs`, `Daze.cs`, `Tumble.cs` are the fight lead's. Merged `claude/fight-lead` 80efff3.
- **Next step:** floor states with a weird hand (owner: "Also fix lin down posture with weird hand"), then `Design/MOTION.md` for 1.1, 1.7, 2.2, 3.6, 5, 6.6 m/s (READY B).
- **Pictures and tool:** `D:/AnimeArt/HeroGacha/work/lin-posture/guard-gait/` (`before.png`, `after.png`, `cover_before.png`, `tool/`).

## Steps
- [x] A raised block poses: the fight lead removes them (80efff3); boxing guard with lower hands, `Cover` and `CoverJolt` too
- [ ] Floor states: arms
- [ ] B `Design/MOTION.md`

## Log
- 28 Dec: merged 80efff3; `Boxer`, `Cover`, `CoverJolt` hands lowered. compile ok, comments ok, sim linc, react, play 0 4 no WRONG; posture WRONG only for Lin in `RunCheck.cs` (its limits still ask for the guarded run, fight lead's file). Next: floor states.
