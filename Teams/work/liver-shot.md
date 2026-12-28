# Lin's liver shot, and the recordings for attack 1 and attack 2

- **Task:** design lead (for the fight lead), 28 December 2026; the owner: "1: front hand hook, back hand hook, then mma med kick / 2: front hand jab, back hand liver shot then mma round house kick"
- **Held by:** local_d1e4cdf2-2159-413e-82bd-9a0b2da09115, since 28 December 2026
- **Status:** ready: pose `liver` made, recordings checked. Not seen in Unity.
- **Checked:** `Tools/compile.sh` compiles, `Tools/comments.py` silent, stick figures `D:\AnimeArt\HeroGacha\work\lin-attacks\stick-liver.png`.
- **Next step:** none here. The fight team wires it: `pose = "liver"` on the strike, `name` a recorded move (rear hand, for times).

## To know before wiring

`Fighter.Keys` shows our key pose for every move that has one, and `hit1` to `hit9` all have one. So a strike named `hit1` or `hit6` does not show the recording today. To show the recordings, the fight code must be able to leave the key pose out.

## Recordings (`Assets/Moves`, read by script, side view `stick-recordings.png`)

All stand with the left foot and left hand in front. Heights: share of the standing height of the head bone (chest about 0.73).

| Recording | Shows | Fits | Cut (start, hit, end in s) |
| --- | --- | --- | --- |
| Lead Jab | front hand, but low: 0.60, under the chest; body moves about 0.5 m | attack 2, blow 1 | 0.20, 0.48, 0.75 |
| Right Hook | **back** hand, head height 0.90, arm nearly straight | attack 1, blow 2 | 0.07, 0.32, 0.60 |
| Hook Punch | **back** hand, chest to head height 0.85, long lead-in | not for the front hand unless mirrored | 0.82, 1.02, 1.30 |
| Mma Kick | back leg, **head high** 0.97: not a middle kick | heights do not match | 0.43, 0.73, 1.10 |
| Roundhouse Kick | **front** leg, middle height 0.72 | attack 2, blow 3 | 0.70, 1.00, 1.40 |

- **No recording shows the front hand hook.** Mirroring Hook Punch gives the front hand but also swaps the feet (right foot in front), which would jump against the stance. Own key pose `hit9` is a front hand hook (its feet step wide).
- **Middle kick:** own key pose `hit6` is a back leg roundhouse at rib height. Or the owner downloads a middle "Mma Kick": the pictures `mma-kick.png` and `roundhouse.png` show only the standing start, so no height can be read from them; their poses match the starts of our two files.
- Wind-up about .2, .25, .3 s: with the cuts above, punches fit; Mma Kick's 0.30 s is its own swing cut short.
- A liver shot with the back hand is a real liver shot only from a left-handed stance. In the game it reads as a deep body hook with the back hand, which is what was asked.
