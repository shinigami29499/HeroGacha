# Lower guard, no raised block, common walk and run for Lin, gait fitted to each speed

- **Task:** design lead, 28 December 2026 (brief `D:/AnimeArt/HeroGacha/work/briefs/guard-gait.md`). Owner: "remove curreny block posture as it hand raise too high look weird / combat posture is current but qwith two hand lowering guard a bit / walk when not combat will use common montion / running will use common motion / Walk and run motion of lin shouldnt have her hand raise guard".
- **Held by:** design worker, branch `claude/guard-gait`, since 28 December 2026
- **Status:** READY A sent (lower guard), 28 December 2026. Final split from the lead: mine are `Poses.cs`, `PosesSkills.cs`, `Design/MOTION.md`, this note; `Runner.cs`, `RunCheck.cs`, `Footwork.cs`, `Fighter.cs`, `Stance.cs`, `Daze.cs`, `Tumble.cs` are the fight lead's. Merged `claude/fight-lead` 80efff3.
- **Next step:** `Design/MOTION.md` for 1.1, 1.7, 2.2, 3.6, 5, 6.6 m/s (READY B).
- **Pictures and tool:** `D:/AnimeArt/HeroGacha/work/lin-posture/guard-gait/` (`before.png`, `after.png`, `cover_before.png`, `tool/`).

## Steps
- [x] A raised block poses: the fight lead removes them (80efff3); boxing guard with lower hands, `Cover` and `CoverJolt` too
- [x] Floor states: arms (study and proposal below, `Daze.cs` is the fight lead's)
- [ ] B `Design/MOTION.md`

## Log
- 28 Dec: merged 80efff3; `Boxer`, `Cover`, `CoverJolt` hands lowered. compile ok, comments ok, sim linc, react, play 0 4 no WRONG; posture WRONG only for Lin in `RunCheck.cs` (its limits still ask for the guarded run, fight lead's file). Next: floor states.
- 28 Dec: READY A sent (1b2bc5f). Floor states looked at, proposal below. Next: MOTION.md.

## Floor states (owner: "Also fix lin down posture with weird hand")

The poses of lying and getting up stand in `Assets/Game/Daze.cs` (fight lead's file, not edited). Seen on stick figures only (`D:/AnimeArt/HeroGacha/work/lin-posture/guard-gait/floor_before.png`, `floor_proposed.png`), not in Unity. The poses mirror by themselves, so both facings get the same.

| State | Arms come from | What is wrong |
| --- | --- | --- |
| Flat (lying, stunned lying, died while down) | `Daze.cs`, `Flat` | lead elbow points up: the arm stands as a tent over the body, the hand hovers |
| Getting up, last part | `Daze.cs`, `Push` | lead hand is still the old raised guard (.58, .13, .07) before the face, while she is on the floor |
| Getting up, first part | `Daze.cs`, `Prop` | lead elbow is aimed across the chest (z +1), the upper arm grazes it |
| Upright again | `Daze.cs`, `Show`: `Pose.Mix(Push, Poses.Guard, e)` | Lin ends in the common guard, then moves over to her own |
| Thrown, dizzy on the feet (`Thrown`, `Swim`) | `Daze.cs` | nothing found |
| Falling dead on the feet, resting | recordings, not in Git | not seen |

Proposed values for `Daze.cs` (only these fields change):

- `Flat`: `lead = P(.50f, .01f, .06f)`, `leadElbow = P(.4f, -.7f, -1)` (the hand lies on her lower ribs, the elbow near the floor)
- `Prop`: `leadElbow = P(-.2f, -.3f, -1)`
- `Push`: `lead = P(.18f, -.65f, .20f)`, `leadElbow = P(-.5f, -.3f, -1)`, `open = 1` (the hand rests on the lead knee, the other stands on the floor)
- `Show`, last part of getting up: end in her own stance (`Poses.Boxer` for Lin) instead of `Poses.Guard`
- `Design/BOXING.md` rule S1 (the free hand held out as guard while getting up) gives way to the hand on the knee.
