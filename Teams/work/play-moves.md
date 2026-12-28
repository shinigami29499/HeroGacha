# Playground moves, Lin's block jolt, Celestia's hand light

- **Task:** "fix this list each char will have cate name u choose 1 cate [...] 5. movement: (some is optional), walk, run, dash, teleport, 6. pose: victory, lose, draw, down, defeated, injured..."; plus the jolt in Lin's block (design lead) and Celestia's light at the striking hand, which reads as a flame. Brief: `D:/AnimeArt/HeroGacha/work/briefs/fight-moves.md`.
- **Held by:** fight worker "fight-moves" of the fight lead, since 28 December 2026
- **Status:** working on A, since 28 December 2026
- **Plan:**
  1. [ ] A: `PlayMoves.cs`, orders in `Orders.cs`, sim check; handoff to the interface lead.
  2. [ ] B: `Poses.CoverJolt`, only Lin.
  3. [ ] C: her own light instead of the fire lance. Found: `Fighter.LateUpdate` calls `Fx.Thrusts`/`Fx.Sweep` (Lin's fire) for every key-pose blow, hers too.
- **Result:** nothing yet.
- **Next step:** write `Assets/Game/PlayMoves.cs`.
