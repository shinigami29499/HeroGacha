# Rules and movement

- **Task:** the WRONG lines about rules and movement, then one common set of movement animations. The owner: "movement animation shared same for all all character . animation fall into defined type I mention some special charac with diff animation will be defined as we developing the game, if not mention then use common"
- **Held by:** background agent "rules and movement" of the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760), since 28 December 2026, branch `worktree-agent-a00f23d693ceefd3a`
- **Status:** ready for the live test, since 28 December 2026, 00:59
- **Plan:** the list below, in that order, done ones marked [x]
- **Result:** `touch` in parts and all points of the plan; checked outside Unity only
- **Next step:** live test in Unity (lead): `touch`, and look at an assassin and an enemy warrior dashing

Lines of the live test: `E:/Project/HeroGacha/Logs/live-11caecd/touch.txt` (build `11caecd`, which holds the fight team's `5bca802`; not `2f07e6f` with the reactions).

- [x] (lead, 28 December: the check picked a hero who cannot be thrown) "flinch hero, heavy blow during an own blow: WRONG (Flinch, hit3, stunned False)" (`Autopilot.cs`, `Fighter.Take`)
- [x] (lead: both checks; an earlier stun's bar was still fading, and 100 damage was no longer more than the health) "status flinch: stunned False, control bar SHOWN" and "status too much poison: segments 0.655 of life 0.821"
- [x] (both checks; sim mode `afar`) "knight nobody fights: ... 267 of 268": whose opponent is driven off has nobody until its own next step, one picture; "hand to hand: 1 left a duel": a warrior thrown off by Sanctuary counted as leaving
- [x] (the check: it also measured bodies that other checks had just set into each other) "crowd: ... at most 36.7 cm at once (Celeste, stance)"
- [x] (lead: the game was wrong since `bf6aa5a`, a crater anywhere made runners sink; reproduce with `posture 0 1 mixed holes`) "run of ...": hips 0.66 to 1.14 legs high in all four lines
- [x] (the check: a walker now may bend the neck back to -11) "run of the healer": neck -9.6, limit -8; she walks since `16c2fd3` and needs limits of her own (`RunCheck.cs`)
- [x] (ground: the check, cured after `64d09d6`; locks: the check, a carried one cannot choose; camera and knight dome: not seen in the two newer builds, nothing changed) Seen in build `f0c4a06` only: "locks ... 2 WRONG", "camera: sideways 12.1 m of at most 11.1", "dome of the knight ... longest 0.53 s", "ground, standing ... feet 68.6 cm"
- [x] (dash pose common, not seen in Unity; walk and run were common already; teleport has no user) One common set of movement animations: the owner's words into `Design/MOVEMENT.md`; one animation for each movement type, used by everybody, with an override only for Lin (flying knee as the dash, head-down run). The poses of the dash in `HeroRush.cs` become the common dash, also for the assassin, who only runs today.

Files: `Autopilot.cs` (its fight parts), `Fighter.cs`, `Ranked.cs`, `Locks.cs`, `Runner.cs`, `Hero.cs`, `HeroRush.cs`, `LockCheck.cs`, `RunCheck.cs`, `Design/MOVEMENT.md`.

- 28 Dec 00:38: worker took over on branch `worktree-agent-a00f23d693ceefd3a`. First (lead): `touch` in parts, then the open points. Unity turn 01:35, report by 01:20.
- 28 Dec 00:41: `touch` in parts done (`Autopilot.cs`, `Live.cs`, `live.sh`): `bash Tools/live.sh touch status,flinches`. Game and editor code compile outside Unity; never run in Unity. Next: knight nobody fights / hand to hand.
- 28 Dec 00:45: the two afar checks fixed, sim `afar 24 110 loud auto` 0 WRONG. Next: crowd 36.7 cm.
- 28 Dec 00:47: run of the healer: the check (walk holds chest at 3 degrees, neck bends back to hold the head level, head within 1.4). Next: crowd 36.7 cm.
- 28 Dec 00:50: crowd: a foe set 0.2 m into another body in the simulator gave 52 cm at once, without it 6 to 9 cm in 32 fights. The watcher now waits 1.5 s after any `Put`. Next: the items of build `f0c4a06`.
- 28 Dec 00:55: locks "2 outside of the lock" (seen again in `locks 24 150 mixed`): a carried assassin; the check skips carried ones, 0. Next: common movement animations.
- 28 Dec 00:59: common dash (`Ranked.Evading`), words and table in `Design/MOVEMENT.md`. Compiles; `posture`, `locks`, `react`, `chk` 0 WRONG, rounds 12.88 and 10.75 as before. All points done; left: live test in Unity.
