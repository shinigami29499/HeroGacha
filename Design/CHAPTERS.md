# The eight chapters

Fight lead, 29 December 2026. Code: `Assets/Game/Trial.cs` (one line of numbers for each chapter). Story: `Resources/scenes.txt`. A chapter's strength is the round of the endless fight that its first round equals.

| Chapter | Strength | New rule the player sees and answers |
|---|---|---|
| 1 | 0 | Plain warriors only. The first hero's ultimate is full from the start |
| 2 | 2 | A giant leads them, and crushing blows. Here a crushing blow never kills |
| 3 | 4 | They lie in wait: a second group comes from behind |
| 4 | 6 | The Eldest: a giant whose ring is 4 m wide and who strikes again after 5 s |
| 5 | 7 | A large crowd in waves of seven, each enemy weaker |
| 6 | 7 | A third of them walk past the heroes to a goal. Five of them there and the chapter is lost. Tapping an enemy sends the free heroes to it |
| 7 | 6 | All of them turn on one hero: Lielle, and until she can be played the healer |
| 8 | 9 | The Lantern Eater swallows a light with each blow that is not interrupted: +10 % health, +15 % damage, a little larger, at most six times |

All enemies have 70 % of the usual health, so that a round stays short; chapter 5 has 49 %, chapter 1 has 140 % and more enemies, because its rounds lasted only 6 s.

## Who wins

24 new fights for each line, heroes at the level a player has about then.

| Chapter | Level | Never | AUTO | Well | Seconds a round |
|---|---|---|---|---|---|
| 1 | 1 | 100 % | 100 % | 100 % | 16-20 |
| 2 | 2 | 100 % | 100 % | 100 % | 14-17 |
| 3 | 3 | 63 % | 100 % | 100 % | 17-20 |
| 4 | 3 | 25 % | 92 % | 96 % | 18-21 |
| 5 | 4 | 38 % | 96 % | 100 % | 22-25 |
| 6 | 4 | 17 % | 83 % | 100 % | 19-20 |
| 7 | 5 | 4 % | 54 % | 100 % | 19-20 |
| 8 | 5 | 0 % | 67 % | 100 % | 21-22 |

An earlier set of 24 with the same numbers gave AUTO 75 % in chapter 4, 71 % in chapter 6, 50 % in chapter 7 and 58 % in chapter 8: read each value as give or take 20.

Chapter 7 is the hardest on AUTO, harder than 8. It gets its real shape when Lielle can be played.

## Check

`bash Tools/sim/run.sh fights 5 24 all 4` plays chapter 6 (counted from 0) with heroes of level 4 in all three ways. `TUNE="start=5;through=6"` before it tries other numbers without a change in the code.
