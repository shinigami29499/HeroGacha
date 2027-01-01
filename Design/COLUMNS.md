# Where the heroes stand

Fight lead 154, 1 January 2027. Code: `Assets/Game/Formation.cs`. Check: `places` in the simulator.

Owner: "remove drag drop. remove stat boos per position. hello picked now auto take best position / twin count as 2 hero."

- **No position gives anything.** The 40 defense stacks of the front, the 30 attack stacks of the middle and the 25 % more mana of the back are gone everywhere.
- **Nobody is placed by hand.** `Formation.Stand(team)` says where every body of a team stands. It looks only at who is in the team, so the whole team is placed anew when somebody joins or leaves. Nothing about it is saved, and the places of older saves are forgotten.

## The rule

There are three columns, 1 nearest to the enemy, and at most three bodies in each.

1. Whoever fights by hand never stands behind somebody who shoots. Knights go to the front first, then warriors, three at most. Assassins and Mor stand behind them in the middle.
2. If the team has neither a knight nor a warrior, one of the others who fight by hand stands in front, so that the front is not empty.
3. Whoever shoots or heals stands at the back. If there are more than three of them, those with the shortest reach step forward to the middle.
4. If the middle is full, more of those who fight by hand stand in front.

The two sisters are two bodies in two places: Mor by the rule for those who fight by hand, Eva by the rule for bows. They follow each other in the row of heroes along the lower edge.

## For the pages

- `Formation.Stand(team)` gives a list of bodies: place in the team, class, which sister, column, and who stands where in the column. `Formation.Spot(column, index, count, side)` is the point on the ground.
- `Amounts.Places(job)`: 2 for Evamor, 1 for everybody else. `Progress.Taken`, `Fits`, `Join` and `Leave` count in places. A team has seven (`Amounts.TeamMost`).
- A saved team that needs more than seven places loses its last other hero; Evamor stays.

## What the positions are worth

Simulator, AUTO, 1 January 2027, without any bonus: chapter 15 at level 15 (32 fights, give or take 15) and the round reached in endless at level 20 (48 fights, give or take .5). The numbers are the columns.

| Team | Placed | Chapter 15 | Endless |
|---|---|---|---|
| Lin, Severine, Lielle, Nashira, Tansy | 1, 1, 2, 3, 3 (the rule) | 6 % | 11.3 |
| | 1, 1, 1, 3, 3 | 3 % | 11.4 |
| | 2, 1, 2, 3, 3 | 12 % | 11.4 |
| | 1, 1, 2, 2, 3 | 12 % | 10.9 |
| the same with Reinhart and Isveig | 1, 1, 2, 3, 3, 1, 2 (the rule) | 53 % | 14.8 |
| | 2, 1, 2, 3, 3, 1, 2 | 56 % | 15.5 |
| | 1, 1, 1, 3, 3, 2, 2 | 38 % | not finished |

No difference is larger than chance could make it, so the rule follows sense: whoever can take blows stands in front.

## Before 1 January 2027

From 29 December 2026 the columns gave stacks and mana, and the player chose the column of each hero and of each sister. The numbers and what was measured are in Git: `git show d347bfae:Design/COLUMNS.md`.
