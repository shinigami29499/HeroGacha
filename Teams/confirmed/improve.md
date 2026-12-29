# Improve the game: confirmed decisions

The owner, 30 December 2026, as typed:

> start improve code. remove dead code, remove stpid code but not break the game. refind UI, refine gameplay. make it better. add more option. what every tf u think of do it.

Free hand: nothing is asked first; the owner judges in the game.

| Part | Lead | What |
| --- | --- | --- |
| Code | Code clean-up lead | Remove dead code, mend clumsy code. The game behaves as before: proven by the simulator, the checks and one built fight. Git keeps what is removed; delete nothing Git does not hold. Saved games, updates and signing are checked by a second worker |
| Screens | Interface lead (new) | `ui-czn.md`, the gamer review's findings (`Design/review/2026-12-30.md`: empty pages, hero on the home screen, pause and defeat, heroes and team), the playground tab overlap (`Teams/interface.md`), checked with `Design/UI-CHECKS.md`. More options where players would want them |
| Gameplay | Gameplay lead | Make fights feel and play better (the review: hits and damage numbers look weak; faces unreadable from the battle camera is Model's), pace, choice, more options. Balance measured in the simulator |

Shared: start from `main`; take 1.31 in as soon as it is out; no Unity job before that. Do not touch files another lead has unmerged work in without telling it (Fight: heroes; Soldiers: enemies and `Poses.cs`, `Stacks.cs`; saved teams: `claude/admiring-cannon-b15af6`). Merge small and often. Words for players come from the UI writer.
