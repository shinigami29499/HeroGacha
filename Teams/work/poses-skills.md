- **Task:** six new blow poses (design lead, 27 December 2026), for the owner's "each model should have . 2 basic attack animation. which both should share same keyfram timmer (like lin for now) each other skill should have 1 animation"
- **Held by:** local_d1e4cdf2-2159-413e-82bd-9a0b2da09115, since 27 December 2026, 23:36
- **Status:** waiting for the fight lead's commit (the design lead says when), since 27 December 2026, 23:36
- **Plan:**
  1. [ ] Design lead says the fight lead's commit is there; merge it
  2. [ ] Write `Assets/Game/PosesSkills.cs` and its `.meta`; no other game file
  3. [ ] Compile outside Unity, commit, report to the design lead
- **Result:** nothing yet.
- **Next step:** wait for the design lead's go. Do not start before.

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
