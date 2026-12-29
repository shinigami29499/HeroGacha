# Skirts lie over a raised knee

- **Task:** main session, 29 December 2026, after the owner's "Limit for phone is lifted. Go all out": Motion may raise the detail of cloth and hair where it shows.
- **Held by:** Motion lead, orca_session_id:0a415650-2394-4574-b617-1dee4d9b199c, since 29 December 2026. Branch `claude/fine-cloth`, folder `.claude/worktrees/evamor-moves`, on top of main 1.27.
- **Status:** done in the simulator, waits for a Unity turn.
- **What was wrong:** when Eva, Mor or Lielle ran, lunged or sat up, the thigh came straight through the front of the skirt. A point of the cloth was pushed towards its place at rest, and that place lies under a raised thigh. Only the points kept clear of the legs, not the cloth between them.
- **What was done (`Cloth.Swing`, for closed skirts):**
  - Each chain of the skirt has a fixed outer side, and that side turns with the leg. So a raised thigh lifts the front of the skirt.
  - The middle between two chains keeps clear of the legs too.
  - The hem may not fold back into the skirt, where it stayed stuck.
  - Cloth that comes free glides back with 12 m/s at most.
  - A shin folded under its thigh leaves the cloth that lies on the thigh alone.
- **Measured (`Tools/sim/run.sh skirt`, corners of the legs outside the cloth, on average for each picture over all moves):** Eva 43.8 before and 0.9 now, Mor 23.2 and 1.1, Lielle 48.6 and 0.8. It is the same with 30, 60 and 120 pictures a second.
- **Cost:** in the simulator 0.19 ms a picture for one skirt, before 0.13. That is why it runs on every graphics level and has no switch. Not measured in Unity or on a phone.
- **Also joined:** the cloth and hair code of `claude/motion-nashira` (open coat and cloak, hair on the cloak). No hero in the game uses it yet, and it takes away the conflicts for the day Nashira comes. Her model is not in this branch.
- **Left:** for a few pictures of a fall or while getting up a leg still comes through. The sleeves of Lielle work as before.
- **Next step:** Unity turn: film the three heroes running, striking, falling and getting up; compare with the films in `D:/AnimeArt/HeroGacha/work/motion/unity-evamor`.
