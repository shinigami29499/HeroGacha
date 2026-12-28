- **Task:** "lin dom / lin body animation change: refer this motion. like from standing then like that. dom should be smaller" (owner, 28 December 2026)
- **Held by:** local_d1e4cdf2-2159-413e-82bd-9a0b2da09115, since 28 December 2026
- **Status:** ready, since 28 December 2026
- **Plan:**
  1. [x] Read the motion with a script (no Blender); it is almost still (0.5 s loop)
  2. [x] `Poses.DomeCrouch` and `Poses.DomeBreath` in `Assets/Game/PosesSkills.cs`
  3. [x] Compiled, stick figures, committed, READY to the design lead
- **Result:** commit `0ae1a31`. `compile.sh` passes, `comments.py` silent. In the simulator the head bone is at 0.86 m (standing 1.13 m), inside a ball of 0.95 m. Pictures: `D:\AnimeArt\HeroGacha\work\lin-dome\stick-*.png`. Not seen in Unity; nothing uses the poses.
- **Next step:** fight team: `Shelter` for Lin, breathing, blend speed, dome radius.
