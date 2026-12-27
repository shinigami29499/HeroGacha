# Lin's basic attacks: attack 1 and attack 2

- **Task:** the owner, 28 December 2026, words unchanged: "lin need redesign basic attack / not punch chain or kick chain. instead -> attack 1, attack 2 / both is 3 combo combined / 1: front hand hook, back hand hook, then mma med kick / 2: front hand jab, back hand liver shot then mma round house kick". Kick pictures: `D:/AnimeArt/HeroGacha/work/lin-attacks/`
- **Held by:** background agent "lin attacks" of the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760), since 28 December 2026; branch `worktree-agent-af02e6ecb2849836e`
- **Status:** working, since 28 December 2026
- **Main's reading:** both attacks have the same hit beats, total time and damage, picked at random, stand in place, can be interrupted as before; the flying knee stays the dash; the owner sees a film before it counts
- **Recordings** (`Assets/Moves`): Hook Punch, Right Hook, Lead Jab, Mma Kick, Roundhouse Kick; the liver shot is an own key pose
- **Plan:**
  1. [ ] Three beats in place of five for the warrior, same damage and hits a second as today, the kick is the heavy third blow.
  2. [ ] Attack 1 and attack 2 from the recordings and the design pose; checks and `Design/FIGHT.md` follow.
  3. [ ] Film for the owner.
- **Design (`3d60ae2` on `claude/liver-shot`, details in its `Teams/work/liver-shot.md`):** pose `liver` is ready. `Fighter.Keys` shows our key pose for `hit1` to `hit9`, so a recording shows only if the key pose is left out. Lead Jab: front hand, low, cut 0.20 to 0.75, hit 0.48. Right Hook: back hand, head height, cut 0.07 to 0.60, hit 0.32. Hook Punch is a back hand too. Mma Kick: back leg, head high. Roundhouse Kick: front leg, middle, cut 0.70 to 1.40, hit 1.00.
- **Asked to the owner (through main), build with these until answered:** front hand hook = own pose `hit9`; middle kick of attack 1 = own pose `hit6`.
- Log 1: merged `claude/class-stats` and `3d60ae2`; read code. Next: baseline numbers, then three beats and cut recordings.
