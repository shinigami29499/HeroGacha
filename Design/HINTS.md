# Hints of the first minutes, and new words on the screens

By the UI writer, 28 December 2026. The words stand in `Assets/Game/Resources/screens.txt`; this file says where and when they appear. Layout is the Interface lead's.

## The eight hints

| Key | Words | Where | When |
|---|---|---|---|
| `hint.story` | Start here. Read a chapter, then win its fight to open the next one. | Home, at the button Story | Home opens and no chapter is won |
| `hint.fight` | Your heroes move and attack by themselves. You choose when to use their ultimates. | Fight, at the row of heroes | The first story fight, after the words of round 1 are gone. Not with AUTO on |
| `hint.ultimate` | {0} is ready. Tap it. ({0} = name of the ultimate) | Fight, at the picture of that ultimate | The first time an ultimate is full, AUTO off |
| `hint.hold` | Hold the picture of a skill to read what it does. | Fight, at the skill of the leader | Start of round 2 |
<<<<<<< HEAD
| `hint.crush` | This enemy is about to strike a crushing blow. Tap {0} to interrupt it. ({0} = name of an ultimate that is full and reaches the enemy) | Fight, at the picture of that ultimate | The first crushing blow that begins while such an ultimate is full. It comes before every other hint of the fight. With 1.25; it takes the place of `hint.auto` (`HEAVY_ATTACK_WORDS.md`). |
| `hint.pass` | Some enemies walk past you to put out your lights. Tap one to send your heroes to it. | Fight, at the lights | Chapter 6 only: the first enemy who walks past, unless the player has tapped an enemy before |
=======
| `hint.crush` | This enemy is about to strike a crushing blow. Tap {0} to interrupt it. ({0} = name of an ultimate that is full and reaches the enemy) | Fight, at the picture of that ultimate | The first crushing blow that begins while such an ultimate is full. It comes before every other hint of the fight. With 1.25; it takes the place of `hint.auto` (`HEAVY_ATTACK_WORDS.md`). The words of `hint.auto` stay in `screens.txt` until `HudTips.cs` no longer asks for them: a key without words shows its own name |
| `hint.pass` | Some enemies walk past you. Tap one to send your heroes to it. | Fight, near `fight.passed` | Chapter 6 only: the first enemy who walks past, unless the player has tapped an enemy before |
>>>>>>> claude/interface-buttons-join
| `hint.lost` | Level up your heroes, then try again. | Result, at the button Heroes | The first lost story fight |
| `hint.level` | Open a hero and level them up with coins and training books. | Home, at the tile Heroes | Home opens after the first story fight, no hero above level 1 |
| `hint.mark` | An orange mark shows where something is waiting for you. | Home, at the first tile with a mark | The next time Home opens after `hint.level`, and there is a mark |

Rules for all of them:

1. Each is shown once in the life of a save. It also counts as shown when the player has already done the thing.
2. One at a time. If two are due, the one higher in the table comes first and the other waits for its next moment.
3. A tap anywhere closes it, and that tap still does what it was meant to do. In the fight it goes by itself after about 6 s of being readable.
4. The fight does not stop for it (only the first crushing blow may wait for the tap), and it never covers the middle of the field.
5. A save that has won a chapter before the hints came gets none of the first four.

## Words to take out of the code

Said("key") in place of the words in the code:

| Place | Now | Key | Words |
|---|---|---|---|
| `Hud.cs`, big words of a new round | Endless fight / Stronger enemies / A giant is coming | `fight.first`, `fight.next`, `fight.giant`, `fight.last` | In a story fight: round 1 "Chapter 2"; the giant's round "A giant is coming"; the last round without a giant "Last round"; else "Stronger enemies" |
| `Hud.cs`, top bar, Best | Best 12 | `fight.round` | In a story fight "Round 1 of 3", not the best round of the endless fight. The five dots show as many rounds as the fight has, and a giant only where one comes |
| `HudHome.cs`, `HudPages.cs`, `HudStory.cs` | Records | `world` | The page goes out with the review's point 9, for it repeats chapters 1 to 5. As long as it stays, it is called The world |
| `HudHome.cs`, `HudPages.cs`, under Team | positions | `team.note` | Who fights where |
| `HudTeam.cs`, before a hero is chosen | Touch a hero first. | `team.first` | Tap a hero first. |
| `HudTeam.cs`, advice | Drag a hero into a column. Or touch the hero, then the column. | `team.hint` | Drag a hero into a column, or tap the hero and then the column. |
| `HudTeam.cs`, advice | Now choose a column for ... | `team.choose` | the same words |
| `HudTeam.cs`, when it counts | Your heroes move there right away. | `team.now` | the same words |
| `HudTeam.cs`, when it counts | Changes take effect next round. | `team.later` | Changes take effect in the next round. |
| `HudTeam.cs`, when it counts | The new places take effect next round. To use them now, ... | `team.moved` | The new positions take effect in the next round. Restart this round to use them now. |
| `HudTeam.cs`, middle column | Everybody | `team.all` | Everyone |
| `HudNews.cs`, while it loads | You can go back to the fight. | `update.wait` | You can keep playing. |
| `Hud.cs`, AUTO button | only a sign | | The word AUTO under or beside the sign. The help and a hint call it AUTO, and nothing on the button says so |
