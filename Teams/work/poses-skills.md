- **Task:** six new blow poses (design lead, 27 December 2026), for the owner's "each model should have . 2 basic attack animation. which both should share same keyfram timmer (like lin for now) each other skill should have 1 animation"
- **Held by:** local_d1e4cdf2-2159-413e-82bd-9a0b2da09115, since 27 December 2026, 23:36
- **Status:** waiting for the start signal of a 10 minute Unity window (release lead or design lead), since 28 December 2026
- **Plan:**
  1. [x] Six poses (`0ffc35a`), wired to the strikes by the fight lead (`5370bf3`, merged)
  2. [x] Temporary shot routine `Assets/Game/PoseShot.cs` (`dcbd946`, not for joining); compiles
  3. [ ] In the window: pictures
  4. [ ] Paths to the design lead
- **Result:** release run `E:\Project\HeroGacha\Logs\live-4a48a1c`: only `dragon` has pictures (`D:\AnimeArt\HeroGacha\work\poses-skills\game-dragon-4a48a1c.png`), its landing hidden by fire. No picture for `coverfist`, `evadeblow`, `shoot2`, `sanctuary`, `rebirth`. No log line names a pose.
- **Next step:** on the start: in `E:\Project\HeroGacha` `git checkout -B unity-turn main`, `git merge 6daaf03` (branch `claude/pose-shot2`, fight `85ab890` + main + shot routine, compiles), `bash Tools/live.sh refresh`; write any word to `Logs/poses.txt`, `bash Tools/live.sh play`; wait for `Logs/poses/done.txt`; `bash Tools/live.sh stop`; read the log; `git checkout main`; leave uncommitted files; tell the release lead; send paths to the design lead. No push.

## What to write

`public static partial class Poses { static readonly Dictionary<string, Blow> skills = new() { ["name"] = new() { coil, way, hit, part } }; }`

Times are windup / hold / recover in seconds, hit at the end of windup; the times belong to the fight lead.

| Name | For | Times |
| --- | --- | --- |
| `shoot2` | Celestia's second shot | .24 / .08 / .26 (staff .38 / .10 / .37) |
| `sanctuary` | Sanctuary | .20 / .16 / .22 (staff .45 / .30 / .75) |
| `rebirth` | Return to Light after the call, light sent (the call keeps `pray` unless a better one, 1.55 s) | hold .45, recover .40 |
| `coverfist` | Lin's punch after a block | .26 / .12 / .22 |
| `evadeblow` | Lin's blow after an evade | .20 / .16 / .24 |
| `dragon` | Dragon Flame, last, its leap start is changing | 1.22 / .62 / .50 |

Feet must end where the stance pose can take over, like `snap` and `low` in `Poses.cs` on `claude/rules-30db51`. Nothing counts as done before the owner sees films.
