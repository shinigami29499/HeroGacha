# Playground list

- **Task:** "fix this list each char will have cate name u choose 1 cate -> skills..." (owner, 28 December 2026); approved drawing `D:\AnimeArt\HeroGacha\interface\pictures\playground-draft2-*.png`. Brief: `D:/AnimeArt/HeroGacha/work/briefs/playground-list.md`.
- **Held by:** Claude worker "playground list" (branch `claude/playground-list`), since 28 December 2026
- **Status:** ready, since 28 December 2026
- **Plan:**
  1. [x] Merge `claude/fight-lead`.
  2. [x] `Playground.cs` list (partial, groups, labels, rows).
  3. [x] `HudPlay.cs` tabs and opened row.
  4. [x] Checks `BookCheck.cs`, `PlayCheck.cs`.
  5. [x] Draw outside Unity, compare; compile, comments.
  6. [x] Mail the lead.
- **Result:** compile and comments pass; drawn outside Unity, pictures in `D:/AnimeArt/HeroGacha/work/playground-list/` (`compare*.png`: drawing left, built right). Not run in Unity.
- **Next step:** lead joins; in Unity `touch "buttons and menus"` and `touch "playground"`. When `PlayMoves.cs` is on `claude/play-moves`: give its moves to the grey buttons in `Playground.Actions` (`Put(..., null)`).

## Steps
- 28 Dec: log made.
- 28 Dec: merged fight-lead; list, panel and checks written; compiles.
- 28 Dec: drawn and compared, small mends; `PlayMoves.cs` not there yet, its buttons stay grey.
