# Lin's boxing posture, joined onto the fight branch

- **Task:** the owner, 28 December 2026: "lin model fix. this is more like good posture for boxing / also apply to her running motion as well"; for the run: "head tit down a bit like a boxing master. need to kee head down". Model part (shoulders, curves) is another worker's.
- **Held by:** background fight worker "lin-posture-join" of the main session, since 28 December 2026
- **Status:** working
- **Plan:**
  1. [ ] Merge `d9e56a5` onto `claude/lin-attacks`.
  2. [ ] Stance, guard and the new attacks fit: no jump of hands or feet from stance into a blow and back.
  3. [ ] `RunCheck.cs`: own limits for Lin's run, nothing looser for others.
  4. [ ] Checks: compile, comments, sim linc, dodge, dome, posture, react, `lin 8 400` (12.00 before).
- **Own files:** `Runner.cs`, `RunCheck.cs`, Lin's stance and guard in `Poses*.cs`, `Fighter.cs`/`Hero.cs` for the merge. Not `Sole`, `Limb`, `Off` in `Poses.cs`, not `CrowdCheck.cs`, `GroundCheck.cs`.
- **Result:** nothing yet
- **Next step:** merge `d9e56a5`.

## Steps
