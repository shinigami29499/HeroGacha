# Lin's basic attacks: attack 1 and attack 2

- **Task:** the owner, 28 December 2026, words unchanged: "lin need redesign basic attack / not punch chain or kick chain. instead -> attack 1, attack 2 / both is 3 combo combined / 1: front hand hook, back hand hook, then mma med kick / 2: front hand jab, back hand liver shot then mma round house kick". Kick pictures: `D:/AnimeArt/HeroGacha/work/lin-attacks/`
- **Held by:** background agent "lin attacks" of the Fight team lead (local_7b4b30c7-db77-4216-b75e-dca98d03b760), since 28 December 2026; branch `worktree-agent-af02e6ecb2849836e`
- **Status:** built, checked outside Unity only; waits for a Unity turn (28 December 2026, 05:43)
- **Main's reading:** both attacks have the same hit beats, total time and damage, picked at random, stand in place, can be interrupted as before; the flying knee stays the dash; the owner sees a film before it counts
- **Recordings** (`Assets/Moves`): Hook Punch, Right Hook, Lead Jab, Mma Kick, Roundhouse Kick; the liver shot is an own key pose
- **Plan:**
  1. [ ] Three beats in place of five for the warrior, same damage and hits a second as today, the kick is the heavy third blow.
  2. [ ] Attack 1 and attack 2 from the recordings and the design pose; checks and `Design/FIGHT.md` follow.
  3. [ ] Film for the owner.
- **Design (`3d60ae2` on `claude/liver-shot`, details in its `Teams/work/liver-shot.md`):** pose `liver` is ready. `Fighter.Keys` shows our key pose for `hit1` to `hit9`, so a recording shows only if the key pose is left out. Lead Jab: front hand, low, cut 0.20 to 0.75, hit 0.48. Right Hook: back hand, head height, cut 0.07 to 0.60, hit 0.32. Hook Punch is a back hand too. Mma Kick: back leg, head high. Roundhouse Kick: front leg, middle, cut 0.70 to 1.40, hit 1.00.
- **Asked to the owner (through main), build with these until answered:** front hand hook = own pose `hit9`; middle kick of attack 1 = own pose `hit6`.
- Log 1: merged `claude/class-stats` and `3d60ae2`; read code. Next: baseline numbers, then three beats and cut recordings.

## Where it stands (member, 28 December 2026, 05:43)

**Done** (branch `worktree-agent-af02e6ecb2849836e`, last code commit on it):
- Plan 1: three beats for the warrior (`Hero.LinBeats`): 8, 10, 16.2 damage (34.2; five blows were 57), the third is heavy; 2.08 s of moves (was 3.47); pause after the third 0.45 to 0.75 s (was 0.7 to 1.15 after five, and 40 % of 0.35 to 0.6 after the second). Knight and assassin keep the five blows.
- Plan 2: attack 1 = `hit9`, `backhook` (Right Hook 0.07/0.32/0.60), `hit6`; attack 2 = `jab` (Lead Jab 0.20/0.48/0.75), `liver` (times from `hit2`), `roundhouse` (0.70/1.00/1.40). The three cuts are new states (`Setup.Cuts`, `MoveSet.Move.end`); `hit1`, `hit8`, `hit6` stay as they were for everybody else. A missing cut shows a key pose (`hit1`, `coverfist`, `hit6`).
- After anything that breaks it off, her next attack starts with its first blow.
- Playground buttons "Attack 1", "Attack 2"; checks and `Design/FIGHT.md` follow. No player text spoke of five blows.

**Checked outside Unity only:** `compile.sh` (game), `Assets/Editor` compiled by hand against it, `comments.py`; simulator `play 0 2` and `linc 0 4 lin` without WRONG; balance `lin 8 400` 12.00 (before 12.00), `mixed 8 400` 10.75 (before 10.75). Hits while attacking, five Lins against a stunned dummy at 12 stacks: 0.90 s a hit (before 0.92), damage a second 12.7 (before 12.6); this measure is rough, about 5 %.

**Not done, not checked:** nothing compiled or played in Unity; no film (plan 3); the three recordings never seen on her.

**Next step:** in the Unity window `bash Tools/live.sh build` (needed: the cuts are built there), then `touch`, then film "Attack 1" and "Attack 2" in the playground. Look at: stance and feet when a recording takes over from a key pose, which hand and foot strike facing both ways, her chest in the jab and hook, the fire on the striking limb.
