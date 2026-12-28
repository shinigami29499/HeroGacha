# The whole interface

Owner, 28 December 2026, to the coordinator: "i want interface lead to go learn how to make good ui and actually make a good UI . now we start design whole thing . take chaos for example. add all ui like that, except game mode current have story mode? got it. go go amazed me".

One game mode: Story. No real money anywhere. No chevron arrows anywhere. Our own look: nothing is copied from Chaos Zero Nightmare or another game. Words come from the UI writer, story text from the story lead. Game rules that are not decided are stand-ins, marked in the drawings with a dotted underline and listed below.

## Study

(Being written: what makes game UI good, and how Chaos Zero Nightmare builds its screens.)

## Our look

- The light card style the game already has: paper ground, white plates with straight cut corners, an ink head, orange only for the main action, the chosen thing and what waits.
- Every screen but home, title and the fight has the same bar: back at the top left (an arrow with a shaft), the screen's name, what is owned, and home at the top right.
- One main action a screen, orange and largest, at the bottom right under the right thumb.
- Something that waits shows a small orange square set on its point, never a number bubble and never an arrow.
- Hero art is large: the card at 5:7 everywhere, its element colour as the ground.
- Sizes on the 1080-high screen: names of screens 44, main buttons 46 to 66, tiles 42, text 26 to 36, nothing under 20. Every place to touch is at least 144 units (48 dp).
- Motion (to build): screens fade and rise a little (0.25 to 0.45 s), a tapped tile gives way under the finger, rewards and new heroes come one after another, the chosen hero on the home screen moves (the moving card).

## Screens

Pictures: `D:\AnimeArt\HeroGacha\interface\pictures\ui2\`. Scripts that draw them: `Design/ui/` (`python home.py` and so on).

| Picture | Screen | In the game today |
| --- | --- | --- |
| `01-screen-map.png` | every screen and the ways between them | |
| `02-title.png` | title, tap to start | no |
| `03-home.png` | home: the chosen hero large, Story, Heroes, Team, Recruit, Items, Shop, Playground, Mail, Missions, News, Records | no (the pause menu does some of it) |
| `04-story-chapters.png` | chapters | no |
| `05-chapter-stages.png` | the stages of a chapter and the chosen one | no |
| `06-team-before-fight.png` | team and places before a fight | no |
| `07-fight.png` | the fight screen | yes, to be restyled |
| `08-victory.png`, `09-defeat.png` | results | only "Defeated" |
| `10-heroes.png`, `11-hero-page.png` | all heroes, one hero | yes, to be restyled |
| `12-raise-hero.png` | raising a hero | no |
| `13-recruit.png`, `14-recruit-result.png` | drawing heroes with earned tickets | no |
| `15-team.png` | team | yes (three columns, five places) |
| `16-items.png`, `17-missions.png`, `18-mail.png`, `19-shop.png` | items, missions, mail, shop | no |
| `20-settings.png` | settings | yes, to be restyled |
| `21-story-scene.png` | a story scene | no |
| `22-records.png` | the world's story and the heroes' stories | partly (the Story tile and the hero tab) |

The pause menu, the help book, news and the playground stay as built or being built.

## Rules the owner has to decide

The drawings stand in a guess for each of these; nothing is built on a guess.

1. **Money:** which currencies exist (the drawings show gems, coins and recruit tickets), what each is for, and what they are called.
2. **Where they come from:** stage rewards, missions, mail, a free daily gift in the shop.
3. **Player level:** is there one, what raises it, what does it open?
4. **Raising a hero:** highest level, what it costs, what each level adds, whether stars can be raised, and what "Power" is.
5. **Recruiting:** what a draw costs, the chances, whether a new hero is guaranteed after so many draws, what a second copy gives, and whether all heroes have the same number of stars.
6. **Story:** how many chapters and stages, who stands in each, the weather of a stage, how stars are earned, what opens what, and whether playing has a limit (energy). My advice: no limit.
7. **Team:** may one hero be in the team more than once? Today four Lins and Celestia fight, until there are more heroes.
8. **Missions:** which ones, daily, weekly and story, and their rewards.
9. **Mail:** what is ever sent, since there is no server.
10. **Shop:** what is sold for coins and for gems.
11. **Home:** may the player choose which hero stands there?

## Art the design lead has to make

In the order of use:

1. Each hero cut out from the card ground (standing, transparent), for the home screen and story scenes.
2. A picture for each chapter (wide, landscape) and a painted map for its stages.
3. Signs that are missing from the sheet, or their approval of mine: home, mail, missions, bag, shop, gear, book, cards, ticket, gem, coin, star, check, plus, flag, raise, news.
4. Pictures of the items (training books, shards, tickets, coins, gems).
5. Title art: the three heroes together, if the three cards side by side are not enough.
6. Enemy pictures for the stage screen.

## Words the UI writer has to write

Every new word in the drawings: screen names, tile names and their small lines, buttons, tabs, item names and descriptions, mission names, mail letters, shop notes, "Get stronger", "Coming later", lane names. Story text (chapter and stage names, scenes) is the story lead's.

## Build order

1. The sheet of new signs and the common parts (top bar, buttons, plates).
2. Home, with what exists wired to it, and the title.
3. Heroes and hero page with the 5:7 cards, settings, records.
4. Story: chapters, stages, team before the fight, results. Stand-in: the chapter's stages are the rounds of today's fight until the story rules are decided.
5. Recruit, items, missions, mail, shop, raising a hero: after the rules above are answered.
