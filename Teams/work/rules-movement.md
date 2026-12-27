# Rules and movement

- **Task:** the WRONG lines about rules and movement, then one common set of movement animations. The owner: "movement animation shared same for all all character . animation fall into defined type I mention some special charac with diff animation will be defined as we developing the game, if not mention then use common"
- **Held by:** nobody yet; the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760) carries on until a member starts, since 28 December 2026
- **Status:** waiting for a member, since 28 December 2026
- **Plan:** the list below, in that order, done ones marked [x]
- **Result:** nothing yet
- **Next step:** take the task over (WORKING.md, "Read the log before going on"), then the first open point

Lines of the live test: `E:/Project/HeroGacha/Logs/live-11caecd/touch.txt` (build `11caecd`, which holds the fight team's `5bca802`; not `2f07e6f` with the reactions).

- [ ] "flinch hero, heavy blow during an own blow: WRONG (Flinch, hit3, stunned False)" (`Autopilot.cs`, `Fighter.Take`)
- [ ] "status flinch: stunned False, control bar SHOWN" and "status too much poison: segments 0.655 of life 0.821"
- [ ] "knight nobody fights: ranged shoot at him in 267 of 268 pictures"; "hand to hand: 1 left a duel for somebody from afar"
- [ ] "crowd: ... at most 36.7 cm at once (Celeste, stance)"
- [ ] "run of ...": hips 0.66 to 1.14 legs high in all four lines; the healer's neck -9.6 and her hips (she walks since `16c2fd3` and needs limits of her own)
- [ ] Seen in build `f0c4a06` only: "locks ... 2 WRONG", "camera: sideways 12.1 m of at most 11.1", "dome of the knight ... longest 0.53 s", "ground, standing ... feet 68.6 cm"
- [ ] One common set of movement animations: the owner's words into `Design/MOVEMENT.md`; one animation for each movement type, used by everybody, with an override only for Lin (flying knee as the dash, head-down run). The poses of the dash in `HeroRush.cs` become the common dash, also for the assassin, who only runs today.

Files: `Autopilot.cs` (its fight parts), `Fighter.cs`, `Ranked.cs`, `Locks.cs`, `Runner.cs`, `Hero.cs`, `HeroRush.cs`, `LockCheck.cs`, `RunCheck.cs`, `Design/MOVEMENT.md`.
