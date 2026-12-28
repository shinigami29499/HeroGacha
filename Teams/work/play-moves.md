# Playground moves, Lin's block jolt, Celestia's hand light

- **Task:** "fix this list each char will have cate name u choose 1 cate [...] 5. movement: (some is optional), walk, run, dash, teleport, 6. pose: victory, lose, draw, down, defeated, injured..."; plus the jolt in Lin's block (design lead) and Celestia's light at the striking hand, which reads as a flame. Brief: `D:/AnimeArt/HeroGacha/work/briefs/fight-moves.md`.
- **Held by:** fight worker "fight-moves" of the fight lead, since 28 December 2026
- **Status:** ready, 28 December 2026. Checked outside Unity only.
- **Plan:**
  1. [x] A: `PlayMoves.cs` (`174450a`), handoff mail to the interface lead.
  2. [x] B: `Poses.CoverJolt`, only Lin.
  3. [x] C: `HolyHand.cs`. The flame was Lin's fire: `Fighter.LateUpdate` called `Fx.Thrusts`/`Fx.Sweep` for every key-pose blow, hers too.
- **Result:** `compile.sh`, `comments.py`; sim `moves 0 4`, `play 0 4`, `linc 0 4 lin`, `dodge 0 4 lin` without WRONG; `holy 0 4 lin` only the known "own colours" line; `punch 0 6` 0.417 s before and after B; `lin 8 400` 12.00, `mixed 8 400` 10.75 (same as before). Not seen in Unity.
- **Next step:** look in Unity: playground moves (once the list offers them), "Block and counter" of Lin (jolt, spark), Celestia's shot, staff push and Sanctuary (light at the hand, no flame). Unity still has to write the `.meta` files of `PlayMoves.cs` and `HolyHand.cs`.

## D. Smaller blast of Lin's broken Fire Dome

- The owner, 28 December 2026: "Lin dom break aoe need reduce to match it size when aoe scale dơn so should the vfx".
- Done (`58cbd42`): reach `Sizes.Medium` (1.9 m, was 2.4) from `Fx.BlastWide`; effect and scorch marks times `DomeFit`; `LinCheck` puts the enemy behind her at 1.7 m. Also a sim twin for `Swing` (the merged `claude/fight-lead` did not build there) and the sim's `BlastWide`, which still said 2.6.
- Checked: `linc 0 4` lin and mixed, `dome 0 4 lin` without WRONG; `dome 0 4 mixed` one WRONG (mage, "0.00 m between them"), the same before the change. `lin 8 400` 12.00 before and after, `mixed 8 400` 10.63 before, 10.75 after. Effect not seen in Unity.

## E. Dragon Flame obeys the immunities

- Done (`2175afb`): `Fighter.Toss` in `Cyclone.cs`; check "slam of Dragon Flame" in `ReactCheck.cs`.
- Checked: `react 0 6` lin and mixed, `cyc 0 4` lin and mixed, `linc 0 4 lin`, `play 0 4` without WRONG; `lin 8 400` 12.00, `mixed 8 400` 10.63. Not seen in Unity.

