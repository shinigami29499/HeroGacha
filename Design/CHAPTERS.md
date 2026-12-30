# The chapters

## Plain story fights (30 December 2026)

Owner: "Between round there is a choose mechanic. Plz remove that for story", "Fix isse taht enemy spawn from behind", "Story should have any special mechanic, only boss fight have wwarning is enough" (read as: should not have any).

- No blessing between the rounds. Blessings were only ever offered in story fights, so they are gone (Git keeps them).
- No enemies from behind, no waves, no lights to guard, no hero hunted by everybody, no lights swallowed by the Lantern Eater, no blow that cannot kill. Whoever comes later comes from the enemies' side.
- Crushing blows, with their warning, only in a fight whose giant has a name (`Trial.Rule.named`). The Eldest keeps its wider ring.
- Kept: the first fight is Lin's alone, with a full ultimate and warriors only, as the story tells it. Soldiers stay soldiers, with their line and captain.

Strengths were set again after this: every chapter from 3 on is aimed at the share of wins it had before (at least 55, at most 80 %), default team on AUTO. Average 61 %, as before.

The sections below tell how the chapters were before.

## 102 chapters in ten worlds (30 December 2026)

Code: `Assets/Game/Trial.cs`. Words: `Resources/chapters.txt` and `scenes.txt`, chapters 1 to 102 in order. Chapters 1 to 30 have a row of numbers each; 31 to 102 have one letter each (`Trial.Later`: plain, from behind, waves, one hero hunted, light behind the heroes, boss, soldiers). A "soldiers" fight is nothing but a squad of the Bright Guard each round, without a giant. The line `rule.N` shows only in the chapter where its rule is new (`Trial.Rule.says`). Measured on 30 December with the balance of `b633d7f0` (blessings on) and the Story lead's elements (`Design/story/FIGHT-ELEMENTS.md`, in `Elements.cs`): the default team on AUTO at the level the story pays for (the chapter's number, at most 30), 48 fights a chapter. Chapters 1 and 2 are won 100 and 98 %; chapter 5 65 %. Chapters far outside 52 to 86 % then got their own start strength (rows in `Trial.cs`, `Trial.Tuned` for chapters after 30), checked with the same 48 seeds only. Still outside, not tuned: 67 (50 %), 72 (90 %), 81 (48 %), 85 (44 %), 88 (44 %), 90 (50 %), 94 (38 %), 98 (90 %).

Stand-ins, because the enemy is not built: the cult (7), the golden Vigil (22 and later), the great one (18), Nashira (20), the Wickmen and the other new beings, the Lady Underneath (30), and every enemy and boss of chapters 31 to 102.

## Before that: the eight chapters

Fight lead, 29 December 2026. Code: `Assets/Game/Trial.cs` (one line of numbers for each chapter). Story: `Resources/scenes.txt`. A chapter's strength is the round of the endless fight that its first round equals.

| Chapter | Strength | New rule the player sees and answers |
|---|---|---|
| 1 | 0 | The night of the ember: **Lin fights alone**, whoever is in the team. Plain warriors only, and her ultimate is full from the start |
| 2 | 2 | A giant leads them, and crushing blows. Here a crushing blow never kills |
| 3 | 4 | They lie in wait: a second group comes from behind |
| 4 | 4.5 | The Eldest: a giant whose ring is 4 m wide and who strikes again after 5 s |
| 5 | 6.2 | A large crowd in waves of seven, each enemy weaker |
| 6 | 6 | A third of them walk past the heroes to a goal. Five of them there and the chapter is lost. Tapping an enemy sends the free heroes to it |
| 7 | 4 | All of them turn on one hero: Lielle, and until she can be played the healer; without a healer the first hero who stands |
| 8 | 5.4 | The Lantern Eater swallows a light with each blow that is not interrupted: +10 % health, +15 % damage, a little larger, at most six times |

All enemies have 70 % of the usual health, so that a round stays short; chapter 5 has 49 %, chapter 1 has 45 % (see "Lin alone").

The numbers here count the fights, 1 to 8. The player reads other numbers once story mode follows the order of time (`Design/story/STORYMODE.md`): three waiting places come first, so fight 1 is chapter 4 and fight 8 is chapter 11.

## Who wins

Heroes at the level of the chapter's number, as the story alone pays for (`Amounts.cs`). Chapters 3 to 8 were measured again on 29 December 2026 with the columns (`COLUMNS.md`) and the stronger start values: 64 new fights for each value of AUTO in the usual line-up 1, 1, 1, 2, 3 (give or take 12), 32 for each of the other two in 1, 1, 1, 1, 3 (give or take 16 at most). Chapter 1 is Lin alone, 64 new fights each, all of them won. Chapter 2 is from before, 24 fights. The seconds are from before as well.

| Chapter | Level | Never | AUTO | Well | Seconds a round | Longest round |
|---|---|---|---|---|---|---|
| 1, Lin alone | 1 | 100 % | 100 % | 100 % | 14-16 | 31 |
| 2 | 2 | 96 % | 100 % | 100 % | 15-17 | 49 |
| 3 | 3 | 28 % | 78 % | 100 % | 18-19 | 48 |
| 4 | 4 | 16 % | 61 % | 94 % | 17-18 | 46 |
| 5 | 5 | 31 % | 62 % | 91 % | 21 | 44 |
| 6 | 6 | 6 % | 56 % | 84 % | 18-19 | 62 |
| 7 | 7 | 9 % | 56 % | 94 % | 18-19 | 43 |
| 8 | 8 | 12 % | 56 % | 100 % | 17-18 | 44 |

Chapter 7 gets its real shape when Lielle can be played.

## How long a fight is (coordinator, 29 December)

- No round over 45 s is the aim. From second 25 of a story round every blow does 15 % more each second, on both sides, and healing gets weaker by the same factor (`Arena.Pressing`). A few rounds in a hundred still last longer. It is always Celestia alone against the giant.
- The last one or two enemies of a round go for the heroes: throwers come closer, knights leave their post, nobody waits in a second ring (`Foe.Final`).
- A whole fight of five rounds is 70 to 107 s of fighting, without the way in and the pauses. That is less than the 2 to 4 minutes in mind. Fewer enemies would shorten it further, so their number stays.

## The light and the new enemies (29 December)

- **Chapters 6 and 8 have a visible light:** a ring of small lanterns behind the heroes (`Lanterns.cs`, VFX lead; place `Trial.Light`, x = -5.5). One goes out for each enemy who gets through; in chapter 8 one flies into the Lantern Eater for each blow it lands.
- The fight by itself keeps the light near the middle of the picture only 20 to 37 % of the time. So the camera goes softly to it when an enemy comes within 3 m of it (chapter 6: 27 to 34 % of the fight) and when a light is lost. To be judged in the film.
- After that change, 24 fresh fights each, untouched, AUTO, well played: chapter 6 won 13, 46, 88 %; chapter 8 won 13, 63, 100 %.
- **Bodies of the Unquiet** (`Unquiet.cs`, `Arena.Body`): warrior and assassin wear `fighter`, knight `shield`, everybody from afar `caster`, the giant `giant`, in chapter 4 `eldest`, in chapter 8 `eater`. Looks only: the rules, health and blows are those of the class. A body that is not built (`live.sh unquiet`) is replaced by the old dark one.

## Ultimates (coordinator, 29 December)

- They charge 2.2 to 2.3 times as long as before (Lin 46 s, Celestia 56 s, Lielle 35 s), and a blow that lands gives half the mana. In the team one comes every 7 to 10 s.
- None in the first 5 s of a fight. In chapter 1 the first hero's is full and can be used after that.
- AUTO waits for three enemies in reach, a giant, or an enemy below 40 % of its health. A crushing blow is no reason for it.

## The last kick of a chain

A hero's last blow always goes through and pushes back, however much poise the enemy has left. Whoever has just been stunned is only shoved. Blocked, evaded and giants as before. 94 to 98 % of these kicks now show (before: 16 %). The enemies' own chains are unchanged, so heroes do not lose control more often.

## Check

`bash Tools/sim/run.sh fights 5 24 all 4` plays chapter 6 (counted from 0) with heroes of level 4 in all three ways. `TUNE="start=5;through=6"` before it tries other numbers without a change in the code.

## 1.26: Lin protects herself less (29 December 2026)

Lin evades 25 % instead of 40 %, and her dome rests 10 s instead of 7 s (review of 28 December, accepted by the coordinator). By itself that made the later chapters too hard: chapter 8 fell from 58 to 25 % won on AUTO. So enemy blows start at 2.2 instead of 2.5 times their damage (`Foe.Blow`), and chapters 3 to 8 begin a little earlier in strength (table above). A fight then depends less on luck: more small hits, fewer that vanish.

32 fights each (`fights <chapter> 32 <how> <level> 100`), with the stacks of 1.26. With 32 fights a share can be off by about 9 points.

| Chapter | AUTO | Well |
|---|---|---|
| 2 | 100 % | 100 % |
| 3 | 78 % | 97 % |
| 4 | 66 % | 94 % |
| 5 | 59 % | 97 % |
| 6 | 56 % | 84 % |
| 7 | 59 % | 91 % |
| 8 | 53 % | 94 % |

## After the new stacks and the narrow court (29 December 2026)

The stacks of 10 % that Lin gains one by one, and the court of 12 m instead of 28, made AUTO weaker with four Lins and Celestia: the share of won fights in chapters 3, 5 and 8 fell from 70 to 60 % with the stacks and to 52 % with the narrow court. Played well nothing changed (about 96 %). So enemy blows start at 2.1 instead of 2.2 times their damage (`Foe.Blow`), and chapter 8 begins at 4.8 instead of 5.4.

AUTO, usual line-up, heroes at the level of the chapter. 72 fights for each value, 144 for the values of chapters 3, 5 and 8 after the change; with 72 fights a share can be off by about 11 points, with 144 by about 8.

| Chapter | Before | After |
|---|---|---|
| 3 | 75 % | 72 % |
| 4 | 67 % | 54 % |
| 5 | 71 % | 65 % |
| 6 | 58 % | 56 % |
| 7 | 53 % | 53 % |
| 8 | 63 % | 63 % |

Chapter 8 afterwards: well played 98 %, untouched 6 % (48 fights each). Chapter 4 may have become harder or it may be chance. The endless fight and the team with Evamor were not measured again after the weaker blows.

## Lin alone (29 December 2026)

Coordinator: in the night her village fell, 50 years ago, Lin was alone, and a new player begins with this fight. So it is hers alone.

- One Lin takes the field, at the level the player has raised her to and in the column of her first place in the team. Without a Lin in the team she stands in the first column. The saved team and its columns are not touched, and the next fight takes the whole team again (`Trial.Rule.alone`, `Trial.Field`).
- Three rounds against 8, 10 and 13 of the Unquiet, five, six and seven of them on the field at once. Each has 45 % of the usual health, so she cuts through a full street, and strikes one and a half times as hard as usual, so she is in danger.
- Measured at level 1, 64 fights each: untouched, AUTO and well played were all won, 192 of 192. In an average fight she falls to 60, 67 and 66 % of her health, and the worst fight of all went down to 29 %. A round lasts 14 to 16 s, the longest 31 s. With 1.9 times the damage she was still never beaten, but in the worst fights she kept only 2 %, which is too close for a first fight.
- On AUTO a fight shows her dome four times, a step aside seven or eight times and her ultimate twice.

Check: `bash Tools/sim/run.sh night 16`.
