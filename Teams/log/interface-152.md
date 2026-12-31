# Interface log 152: screens for a team of seven (1 January 2027)

Branch `claude/interface-152-5e4616`. The number is `Amounts.TeamMost`, taken from the Fight lead (`49d7c1e4`, then its head `3a59ba5a` with packs of three, both merged here).

## Changed

`2ae06e83`, `d546149a`, `a8c1b346`.

- **Team page** (`HudTeam.cs`): a column can hold a fourth hero (`Formation.Shift`, when seven who fight close by are in the team). Then those in it stand closer and farther aside. Three in a column look as before.
- **Saved teams** (`HudTeams.cs`): the boards show seven places. Where each face would be narrower than 52 units in one line (16:9), they stand in two lines, four and three. The boards stay clear of the field.
- **Before a fight** (`HudChapters.cs`): more than five places stand in two lines, four above three. The names on the cards are shaded now; that shading did not show on main either.
- **Fight blocks** (`HudRow.cs`, `Hud.cs`): the blocks stay as they were where seven fit (the phone's shape). On 16:9 the card of the hero becomes 90 wide (106 before), the room between blocks 10 (16) and between the two squares 12 (28). The squares keep their size and the row keeps its margin.
- **Pause page** (`HudPages.cs`): six or more heroes stand in two lines of wider, lower cards, in the middle of their frame. Eva and Mor each show their own face (`Sister`, `HudParts.cs`).
- The page of a lost fight needed no change: its cards share the line.

No player text changed.

## Checked

- `Tools/compile.sh` and `Tools/comments.py`: clean.
- Batch Unity (`E:/Project/HeroGacha-UI`, `a8c1b346`, silent): fight, pause, heroes, before a fight and lost fight, at 2000x923 and 1920x1080, with seven heroes (eight bodies). Pictures: `D:/AnimeArt/HeroGacha/work/interface-152-2027-01-01/`.
- Sizes: no text got smaller and no drawn button got smaller. On 16:9 the finger's area of a fight square is narrower (118 units, 134 before), which is 94 points of 1080.

## Not checked

- No run on a phone.
- Tapping and dragging on the team page, and a column of four (the pictured team stands 3, 2, 3).
- `RowCheck`, `BookCheck`, `HudEdges` and `Tools/sim` were not run. Checks that compare the whole team with five need two more places (Fight lead's note).
- 16:10 and 4:3 windows.
