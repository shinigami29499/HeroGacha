# Interface log 152: screens for a team of seven (1 January 2027)

Branch `claude/interface-152-5e4616`. The number is `Amounts.TeamMost`, taken from the Fight lead's commit `49d7c1e4` (merged here).

## Changed (`2ae06e83`)

- **Team page** (`HudTeam.cs`): a column can hold a fourth hero (`Formation.Shift`, when seven who fight close by are in the team). Then those in it stand closer and farther aside. Three in a column look as before.
- **Saved teams** (`HudTeams.cs`): the boards show seven places. Where each face would be narrower than 52 units in one line (16:9), they stand in two lines, four and three.
- **Before a fight** (`HudChapters.cs`): more than five places stand in two lines, four above three.
- **Fight blocks** (`HudRow.cs`): the blocks stay as they were where seven fit (the phone's shape). On glass of 16:9 the card of the hero becomes 94 wide (106 before) and the room between the two squares 12 (28 before). The squares keep their size.
- **Pause page** (`HudPages.cs`): six or more heroes stand in two lines of wider, lower cards.
- The page of a lost fight needed no change: its cards share the line.

No player text changed.

## Checked

- `Tools/compile.sh` and `Tools/comments.py`: clean.
