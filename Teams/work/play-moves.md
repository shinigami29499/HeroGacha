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
