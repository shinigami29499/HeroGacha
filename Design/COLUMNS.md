# What a column gives

Fight lead, 29 December 2026. Code: `Assets/Game/Formation.cs` (the numbers), `Stacks.cs` (`Hero.Holds`, `Standing`), `Hero.cs` (mana). Checks: `places` in the simulator.

Until now it made no difference where a hero stood. Now every column gives something, as long as somebody living stands in a column before it.

| Column | What it gives | Condition |
|---|---|---|
| 1, front | 40 defense stacks, shared by everybody who stands there | none |
| 2, middle | 30 attack stacks for each hero in it | a living hero stands in column 1 |
| 3, back | 25 % more mana | a living hero stands in column 1 or 2 |

- It holds during a round only, not in the playground. If the last hero in front falls, those behind lose theirs at once.
- The stacks count against the same limits as all others (attack at most +100, defense at most +60). Lin already gives herself many, so the columns are worth less to a Lin with full stacks.
- The front shares its defense. With 40 for each, "everybody in front" was the best answer to everything.
- Allowed columns are as before: melee in 1 or 2, ranged and support in 2 or 3.

## At most three in a column

Owner, 29 December 2026: "Sllow max 3 per col only".

- `Formation.Most`. What the player has chosen comes first, then the usual columns, in the order of the places. Whoever finds a column full stands in the nearest other one that is open to her. Old saved teams are put right by the same rule. The usual team stands 1, 1, 1, 2, 3 now.
- The columns belong to the place in the team, empty places counted. Before, an empty place moved the columns of all who came after it.
- When one hero is moved, everybody else keeps the column she stands in.
- For the page: `Formation.Fits`, `Put`, `Swap`, `Of`.

## The two sisters stand apart

Owner, 29 December 2026: "vermoe special. 2 sister can be put on diff position".

- Evamor is still one hero in one place of the team, but Eva and Mor each have a column of their own, chosen separately.
- Each follows the rule of her weapon: Eva with her swords stands in 1 or 2, Mor with her bow in 2 or 3. As long as the player has not chosen, Eva stands in 2 and Mor in 3.
- Each takes what the column she stands in gives, also in her true form: the column stays hers when the other sister has fallen.
- Each counts as one of the three who fit into a column. Six bodies always find a place.
- In the code the number of the place in the team means Eva and `Formation.Mor` means Mor, in `Of`, `Fits`, `Put`, `Swap`, `Allowed`, `Usual` and `Arena.Stands`. `Hero.Berth` is that number for a body on the field.
- Saved teams from before have one column for both. Mor keeps it if she may stand there (2 or 3). Eva keeps it if it is 2; where it was 3, she moves to 2. The first change on the team page saves a column for each.
- Not measured yet: what a front row with Eva is worth against two sisters in the back.

## What it does to a fight

AUTO, chapters 3 to 8 with heroes at the level of the chapter, 64 new fights for each value, start values as in `CHAPTERS.md`. Read each value as give or take 12, the middle as give or take 5.

| Columns (four Lins, Celestia) | 3 | 4 | 5 | 6 | 7 | 8 | Middle |
|---|---|---|---|---|---|---|---|
| **1, 1, 1, 2, 3 (the usual one now)** | 78 | 61 | 62 | 56 | 56 | 56 | 61 % |
| 1, 1, 1, 1, 3 (the usual one until now) | 78 | 67 | 77 | 56 | 53 | 50 | 64 % |
| 1, 1, 2, 2, 3 | 80 | 70 | 70 | 67 | 59 | 64 | 68 % |
| 2, 2, 2, 2, 3 (nobody in front) | 66 | 52 | 56 | 47 | 52 | 50 | 54 % |

- **An empty front costs about 10 points.** That is certain.
- **Filling the middle** is worth about 5 points, which may still be chance. It does no harm.
- Well played (1, 1, 1, 1, 3): 100, 94, 91, 84, 94, 100 %. Never touched: 28, 16, 31, 6, 9, 12 %. So playing well is worth far more than any line-up.
- The second and the fourth row can no longer be set since the limit below; they show what the columns are worth.

## What did not need a rule

An ultimate that is sent by hand is no better than a tap: the tap already finds the best place. That is a comfort for the player and was left alone.
