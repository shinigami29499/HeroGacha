- **Task:** six new blow poses (design lead, 27 December 2026), for the owner's "each model should have . 2 basic attack animation. which both should share same keyfram timmer (like lin for now) each other skill should have 1 animation"
- **Held by:** local_d1e4cdf2-2159-413e-82bd-9a0b2da09115, since 27 December 2026, 23:36
- **Status:** pictures taken 28 December 2026, 01:43; reported to the design lead, who judges; the owner has not seen them
- **Plan:**
  1. [x] Six poses (`0ffc35a`), wired to the strikes by the fight lead (`5370bf3`, merged)
  2. [x] Temporary shot routine `Assets/Game/PoseShot.cs` (`dcbd946`, not for joining); compiles
  3. [x] In the window: pictures (merge `6daaf03`; all seven shots ran, no error in the last 400 editor log lines)
  4. [x] Paths to the design lead
- **Result:** `D:\AnimeArt\HeroGacha\work\poses-skills\game-6daaf03\` (every third frame, `sheet-<name>.png` per shot; `dragonbare` is Dragon Flame's poses without the dragon or the hop). All six poses show on screen. Seen on the sheets: `rebirth` holds arms up, nearly still, for about half of the shot; the blonde hero has no staff in `shoot2`, `sanctuary`, `rebirth`.
- **Next step:** none unless the design lead asks for changes. `claude/pose-shot` and `claude/pose-shot2` (temporary shot routine) are never joined.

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
