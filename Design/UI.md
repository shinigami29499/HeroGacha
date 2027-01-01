# The whole interface

## One interface scale (owner, 1 January 2027): a lasting rule, it beats every size below

Owner: "add rule for project global font. ui icon size, button size, blah blah blah. improve ui consistency", with "reduce + fontsize" on a picture of the home menu.

Every screen takes these from `Assets/Game/HudScale.cs` and from nowhere else. A new need is added there first, and here. `python -I Tools/ui_scale.py` finds text sizes, fonts and shadows written as numbers.

Sizes are units of the sheet: 1 unit is 0.8 points of 1080. No letters are drawn below 30 units (24 points).

**Font.** Roboto Medium for reading, Roboto Bold for names, heads, buttons and numbers. No other font. Letters are made by `Word` only.

| Text role | Units | For |
|---|---|---|
| `TextNote` | 30 | counts, times, levels, small labels |
| `TextBody` | 32 | descriptions, explanations, second lines |
| `TextRow` | 38 | names of rows and tiles, words on buttons |
| `TextHead` | 44 | names of pages, heads of panels, heroes' names |
| `TextTitle` | 54 | the one larger title; the chosen way of the home menu |
| `TextGreat` | 64 | the large number or name a page is about |
| `TextHuge` | 84 | Victory, Defeat, Paused |
| `TextLogo` | 112 | the name of the game on the title page |

Words that must stand in a width use `Into(words, role, width)`: the role's size, smaller only where they would not fit.

**Icons:** `IconXS` 26 (marks inside the fight), `IconS` 32 (beside words), `IconM` 44 (in a button, pill or wallet), `IconL` 52 (a sign that is a button by itself), `IconXL` 64 (on a tile).

**Buttons:** the main button `MainW` x `MainH` 450 x 120 and `SmallW` x `SmallH` 290 x 84; Back 128 x 80; head pills 128 x 72, wallet 212 x 72; home menu rings `RingChosen` 124 and `Ring` 100. What the finger can hit is `Finger` (132 points) or `RowOf` (108 points, a row). Only the home menu uses `Close` (`TouchClose`, 120 points, 48 dp without spare), so that it can stand tighter.

**Spacing:** `Gap1` to `Gap4`: 8, 16, 24, 32. **Corners:** `CornerS` 12, `CornerM` 18, `CornerL` 26. **Colours:** the named ones in `HudScale.cs`; `Shade` under tiles and buttons. A hero's own colours stay with the hero.

What is not in the scale: where things stand on a page, and the sizes of pictures and cards, which are laid out page by page ("Every size by its worth").

## The heroes, the team, one hero (owner, 1 January 2027): counts before what is older about these three pages

The owner gave pictures of another game for the layout only. Art, icons, colours and words are ours, no chevrons, no card art is repainted. Pictures: `D:/AnimeArt/HeroGacha/work/owner-feedback-2027-01-01/`.

- **Heroes** (`Gallery`): all heroes as tall cards in a grid, standing still. On a card: the class tile at the upper left, the level large at the lower left, the name at the lower right, on a band of the hero's colour; a star for who is in the team. A column of filters at the left, all heroes first (the people sign, as there is no written word for it). Sorting and the team with its count at the upper right.
- **Team** (`TeamPage`): the field at the left with the team as it will stand, the faces of all heroes at the right. A tap on a face puts the hero in or takes them out, a tap on a figure takes them out. Nothing is dragged and no place is chosen (`Formation.Stand`). Where heroes are picked as faces, they stay faces.
- **A small head** is always cut from the fight sheet (`Head`), so that every head fills its square alike.
- **One hero** (`Book`): Back and title, the faces of the heroes in a rail, beside it the list "Skills" and "Story" with the chosen one on a dark pill, the whole card in the middle on light paper with the three expressions at its foot, one dark panel at the right with name, class, level, numbers as a plain table, skills and "Level up". This replaces "48 % of the glass, cut at the foot" for this page.

## Shapes and motion (29 December 2026; counts before everything older in this file)

The owner: "Not all stuff need to be sharp border box check all uu" and "Make the ui more alive. Onlick, bg motion stuff...". This replaces the straight cut corners of 27 December.

**The shapes, and no others:**
1. **Nothing at all.** Words, signs and pictures stand on the background itself, kept apart by space. This is the first choice.
2. **A soft fade** behind words that stand on a picture (`Ramp`), never a box.
3. **A thin line** between two parts that would run together.
4. **A soft plate** (`Round`), only for what is touched as a whole (a card, a tile) or read as one long text. No frame around it, no plate inside a plate.
5. **Round ends** (`Capsule`) for buttons, switches, filters and small labels.
6. **A small diamond** as the mark of the game: a dot of news, a divider, a rank. Never larger than a word is high.

No chevrons. All corners are decided in one place, `Slab.Form`.

**Motion** (`Assets/Game/HudLife.cs`, `Tap` in `Slab.cs`): what is touched gives way around its middle, springs back and lights up; the parts of a page rise to their places within half a second; numbers count; specks drift over the ground, a painted view drifts, a hero breathes. A button works from the first picture on. The motion behind a page runs at 30 pictures a second and stops with the switch "shake" in the settings.

## Every size by its worth (owner, 29 December 2026): a lasting rule, it beats every size below

This replaces the rule "Small interface", which made everything smaller by one number. The owner, in this order: "i am the kind of guy who dknt like big ui, big font"; then, on the hero page on their phone, "This look pretty bad. I think part of the request to have smaller ui and font kind break the beatiful ui of some screen"; then "Some can be bigger, some shoul same, some small. Not the whole request is scale down".

- **For every thing on every page choose bigger, the same or smaller by what it is worth there.** Large: the hero, the name of the hero, the one main action, the number that is compared, what is read most. Small: labels, units, ways to pages one opens now and then, everything in the fight that would cover the picture. No factor decides that. `Hud.Size` only says how many units the height of the glass has (1350).
- **A page fills the glass.** The owner's phone is 2000 x 923, 2925 units wide; 16:9 is 2400. `PageW` is as wide as the glass, `Broad` is the board of lists, letters and settings. Never place anything for one width. No large empty field in the middle, nothing pressed to one side: the art and the contents share the width.
- **The hero has almost half of the page** (`ArtW`, 48 % of the glass) on the hero page and the recruiting page. The card fills that part, is cut at its foot and fades only in the last sixth. The words have the rest.
- **No hard white box** for what belongs to the page itself: numbers stand on the ground, parted by a thin line, and keep their distance from every edge.
- **One margin** (owner: "some ui too close to edge"): nothing to read or to touch stands nearer than 64 units to the sides, 34 to the top and 36 to the foot, more beside a camera hole, round corners and the bar for gestures (`EdgeL`, `EdgeR`, `EdgeT`, `EdgeB` in `HudSize.cs`). Grounds and drawings go on to the edge. The invisible part of a button may reach into it.
- **One Back button** (owner: "Back button not consitent location"): `BackOn` in `HudParts.cs`, the same place, size and look on every page, note and overlay. No page draws its own.
- **The finger:** a place to touch is at least 132 of 1080 each way (`Finger`), a row of a list as wide as the list 108 (`RowOf`), also where the drawn button is smaller.
- **Letters** never fall under 20 of 1080 (`Sized`); text that is really read (story, help, skills) is about 24 to 32.
- **Two shapes are looked at, always:** `bash Tools/live.sh "glass phone"` shows the game at 2000 x 923, `"glass wide"` sets the window back. The part "pages" of the big check (`HudEdges.cs`) opens every page, takes its picture and says WRONG where Back stands elsewhere, something crosses the margin or words run out of their place, also with a camera hole.

Sizes named further down were written for a sheet 1080 high. They are units now: 100 there is 80 on the glass.

## Where a hero stands (owner, 29 December 2026): a lasting rule

Owner, with three pictures of the hero page from the phone: "Also diff postion see?".

- **The card pictures fill their frames, and no standing cut-outs are made** (owner, 29 December, evening: "Whole stamind figurre is forr what. I only need the art to fit the frame . Nothing more"). Hero page and recruiting: 48 % of the glass wide, cut at the foot. Chapters and result: the whole card, as high as the page, fading into it at its inner side. `Staged` in `Assets/Game/HudBook.cs`.
- **Nothing lies over her:** no name panel, no line of speech, no buttons over her head. On the hero page all of that stands at the right: name with element and class, title, what she does, what she says behind a short orange line, then the numbers and skills.
- **No slabs and no large ring lines behind her.** The ground alone carries her colour. A chapter without a hero shows only its number.
- "Level up" is the main button of the hero page and has its size.
- All three laid over each other: `D:/AnimeArt/HeroGacha/interface/small/heroes-overlaid.jpg`.

## Settings (owner, 29 December 2026: "Setting ui is bad")

Three groups at the left, one panel at the right. A row is a name at the left and its control at the right: a switch, a rail, or choices side by side in one groove with the chosen one orange. No setting has a box of its own. Figures for us (the frame times) are not shown to the player; a tap on the name "Frame rate" shows them.

## The story scene (owner, 29 December 2026)

Owner: "Ex the story chat ui not very emersive". One is in the scene now, not in front of a chat over a fight. Code: `Assets/Game/HudScene.cs`.

- **The place fills the glass.** It is a little larger than the glass and moves slowly to the side of whoever speaks. Nothing moves while the player reads.
- **The speaker is a face card** (owner, 29 December, evening: "Throw in the face card better, u csn create diff emotion if needd"): square, 520 units, at the left of the words, with an edge in the hero's colour, always at the same place. The face follows the mood that the story lead has written behind the name in `scenes.txt`. It changes softly in 0.22 s; another speaker comes in from the side in half a second.
- **No box** round the words. The name stands above them in the hero's colour, with a short orange line below. The small orange square says that the line is whole.
- **What nobody says** (the lines with "!" and ">"): the card goes, the place grows dark, the words come alone.
- **Tap anywhere** for the whole line and then the next. "Skip" is a plain word at the upper right, not on the last line. No part of the fight is seen.
- **The result and the title stand in the same place:** no paper, no white board; the words on a soft dark, the hero cut out in front (dimmed after a lost fight). `Behind_` in the code draws the place for all three.
- All words and moods are the story lead's (`Design/story/STORYMODE.md`).

**Art that is needed (design lead), most important first:**
1. Done: the painted temple court with lanterns (design lead, `Places/court.png`, 2048 x 944). The scene and the result stand in it, the title keeps the view of the home screen.
2. Lielle standing with open eyes. Her cut-out has closed eyes and a finger on her lips in every line, also when she is "so very frightened".
3. Faces: the same standing drawing of each hero in three or four moods (calm, glad, worried, angry; for Lielle also the false smile), same pose and size, so that one fades into the other. The face cards cannot be used, they are other drawings on coloured ground. Which line has which mood is the story lead's word.
4. Celestia's cut-out has pieces of the old yellow ground left between her hair and the hand with the staff.

## CZN screen by screen (28 December 2026, night): this replaces A, B and C

Owner, through the coordinator: "out ui still look like shit. can u copy czn ui exactly as it is then we reconfig from there". Each screen follows theirs as closely as it can: layout, places, sizes, spacing, order of importance, colour mood, motion. No ideas of our own in this first pass. Ours are every picture, sign, letter face and word. Nothing of theirs goes into the game or the repo; their pictures stay in `D:/AnimeArt/HeroGacha/interface/czn-screens/`. Left out: modes and paid things we do not have, and chevrons. No screen is rebuilt from memory: the owner sends the pictures. One screen is shown beside the original before the rest is built.

**Hero page** (owner: "event hero art -> layering sth like this / the background color -> transparent then create our own style"). Picture `hero-intro-layers-owner-2026-12-28.webp`, 568 x 855; its right side is cut off. Drawn beside it: `ui3/pictures/czn-hero-beside.png`, script `Design/ui3/heropage.py`. Not built.

- Layers from the back: pale ground with a faint grid (`back-<name>`), large flat shapes in the hero's colour (`shape-<name>`), the hero on transparent (`hero-<name>`), the panels. The design lead makes them, 2340 x 1080, the hero 2048 high, three faces of 256 (`face-<name>-1..3`).
- Measured in the picture's own pixels (times 1.263 for 1080): name panel x 23 to 539, y 651 to 816 with a clear rim of 6; dark head 45 high, name 27 bold in the middle; signs 38 with words of 22; a thin line; two centred rows of 14.5. Faces 91, every 104, from x 517, y 260. Spoken line from x 425, y 163, rows of 20 (ours starts at 462, because Lin's hair reaches further). Mark at the upper right 35 high from x 511, y 49.
- Different from theirs on purpose: the way back stands where their logo is; the mark says "In the team".
- Open: the right side of the screen, and where numbers, skills and Level up go. The words are here and fit: spoken line (story lead, `662c2a0d`, WORLD.md), role line (UI writer, `bb031798`, Teams/words.md). Lin's layers are in `D:/AnimeArt/HeroGacha/interface-art/` (`hero-lin.png`, `shape-lin.png`, `back-lin.png`). The hero fits. On the red ground her hair and the text sink in (`ui3/pictures/czn-hero-two-grounds.png`), so the design lead made a pale ground and softened red blocks, as in the original (22:47); `czn-hero-beside.png` shows them. Coordinator: Lin further right, both fists whole. On 2340 x 1080 `hero-lin.png` is 1190 high with its corner at x 33, y 130 (face at x 595, y 296); name panel from x 171, 652 wide; spoken line at x 778, y 189; faces 115 wide at x 1118, past her braid; right of x 1270 is free. Waits for the owner's word.

**Heroes in the fight** (owner, with `battle-face-cards-owner-2026-12-28.png`: "ing card when in battle ground -> use this ui . crop the char art model close up face with same portion / verical line -> use element color"). Measured: card 74 x 120, strip 5 at the left, straight corners, soft shadow, eyes at 44 % of the height, head two thirds of it. Ours: 106 x 172, strip 8 in the element's colour (`HudRow.cs`, branch `claude/interface-faces`). The picture shows neither name nor class sign, so both are gone from the card; that replaces the owner's word of 27 December about them. The leader keeps the white edge, the others have none. Areas of the crops: `Tools/cards.py` (design lead).

## Second round: three directions (28 December 2026, evening; stopped)

The owner threw the first look out and gave a free hand with CZN as the base (`Teams/confirmed/ui.md`). The 22 older drawings below no longer count for the look; what each screen reads and calls still does. Three screens set the look: home, hero page, story chapters. **Nothing here is built. The owner picks first.**

Pictures: `D:/AnimeArt/HeroGacha/interface/ui3/pictures/` (`three-directions.jpg`, then A1 to C3 at 2340 x 1080). Scripts: `Design/ui3/`, run from their copy in `D:/AnimeArt/HeroGacha/interface/ui3/`.

Taken from CZN: the hero nearly full height and running off the screen, a dark home, the ways on in one group at the right, one of them much larger, numbers and level at the right of the hero page, faces down the left. Not taken: its pictures, signs, words, near-white menus, drawer, small text.

All three share one idea of our own: **one place seen through time.** The plain under the great ring of the gods: whole and golden, falling, under snow, with the first green shoot, in chaos (`TIMES` in `world.js`). Each chapter is that place at its time.

- **A, The Ring (my pick).** Tonight, snow, the broken ring; the hero is the only warm light. No boxes: the ways on are lights on a piece of the ring under the right thumb. In Story the ring lies along the foot, and turning it takes the whole screen to another time.
- **B, The Colour.** The hero's card fills the screen with its colour. Black, cream and one colour, everything leaning one way, huge names, pictures inside the slabs. The loudest, and the nearest to other games with leaning black menus.
- **C, The Hall.** The dark hall of the gods, lit by windows of coloured glass. Open is lit, locked is dark. The richest; pictures behind the lead are harder to read, and the glass must be painted once and stored.

Planned motion, not shown yet: hair, fire and snow drift at rest; layers slide a little against each other when a screen opens; A turns the ring, B slides its slabs in, C lights its windows one by one.

Known limits of the drawings: the heroes are my own cuts from the 720 x 1008 cards, enlarged, so they are soft; the backgrounds are drawn by code; numbers are examples. Not placed yet on the hero page: the Story tab, movement speed, the passive of the class, the way to the team places. Letters: Be Vietnam Pro (SIL Open Font License 1.1, copied from the ShinigaCim folder on this PC); it goes into `ASSETS.md` when it goes into the game.

## The orange button

Owner, 28 December 2026: "fix in consitent main ui orange button size. . some is extremtly big". Orange means one thing: what this page is for. It has two sizes and no third, in every look, also in the drawings:

- **Main, 400 x 120**, letters 48: one on a page at most, at the lower right under the thumb (in a panel in the middle: centred). Story on home, Resume, Fight, Fight again.
- **Small, 290 x 80**, letters 30, the finger hits `Finger` high: inside a card, a panel or a strip. Team positions, Restart round, Got it, Update, Claim.

Both stand in one place in code, `Orange` in `Assets/Game/HudParts.cs`; no screen draws its own. A switch that is on may still be orange, for it is a state, not a button. A play button in a list is dark, not orange.

## The Playground as a list

Owner, 28 December 2026: "still shit maybe detail list with play button like epic seven is better", and "poses still have too much shit". Ordered by the owner through the coordinator on 28 December and **built** (`HudPlay.cs`, branch `claude/interface-buttons-join`; compiles, not run in Unity). Drawings: `playground-list.png` and `playground-list-tabs.png` in `ui3/pictures/`, script `Design/ui3/plist.py`. Lines: the UI writer's `Design/PLAYGROUND_LINES.md`.

- One row for each move, 120 high: sign or skill picture, name, one line, a dark play button; the whole row takes the finger. The one that plays has an orange button and an orange edge.
- Tabs: Skills, Actions, Defense, Poses. The skills are rows as well, so they no longer stand above the tabs. A list that is longer than the panel is pushed; a cut row shows that it goes on.
- Poses: Idle, Victory, Defeated. Nothing that is not built is shown. The keys at the foot are 68 high, none of them orange.
- What is the same for all heroes when they are hit stays on the board Everyone (owner, the same day: "A blank model or base model can be use for common stuff"); a hero's Defense has only her own reactions under "Reactions".
- The tab and the heading of a move come from `Playground.cs` (fight lead, `f29ec660`), its line from `Assets/Game/Resources/playground.txt`, a copy of the writer's table.
- A thin mark at the right edge shows how long a list is (`Hud.Thumb`).

**Changed on 1 January 2027 (owner: "less height for this is okay", "skill should also show basic info. on press show tool tips", "show her card instead. or better show dropdown or combo box but in better position", "dummies also dropdown or combo box", "wording need to be more general"). This counts before what is above.**

- The panel is only as high as the first tab needs (four rows at the least), not the whole page.
- The head of the panel is the hero who is tried, as a card with name and class. Pressed, the list of all heroes and the plain model drops over the panel. The row of faces across the top is gone.
- The dummies are two drop-down buttons at the top beside Back: which of them stand there, and whether they stand still or fight back.
- A skill row shows its number under the play button (waiting time in seconds, or 100 mana for an ultimate; a passive has none). Only the play button plays it; a tap anywhere else on the row opens the whole text of the skill beside the panel, and a second tap or a tap on the text closes it. A move row still plays wherever it is tapped.
- Words on keys and headings fit any hero: "Auto fight" (was "By herself"), "Targeting" (was "Her own way").

## The skill page

Owner, 28 December 2026, through the coordinator: "lin good. start buildinng other ui skill". Built in the present look (`HudSkill.cs`, same branch; compiles, not run in Unity). Drawn with the same sizes: `skill-page-0.png` and `skill-page-1.png` in `ui3/pictures/`, script `Design/ui3/skillpage.py`.

- A short tap on a skill card of the hero page opens it; a small plus on each picture shows that there is more. Press and hold on a marked word still explains it there.
- Left: all skills with their pictures. Right: the chosen one with a picture of 360, name, kind, cost and the whole text at up to 31, beside it every marked word explained, so nothing has to be held.
- The small orange button plays the skill in the playground. If one came from the home screen, the way back leads to this page again. A skill that has no move in the playground (Last Ember) has no button.
- No new words: names, texts and explanations come from `Kit.cs`, `Celeste.cs` and `Glossary.cs`, the button's "Try it" is the UI writer's.
- Push back has the sign with the lines ("pace"); the two triangles looked like chevrons.
- Pictures: `Cards/<hero>/skill0..3.png`, square. Skill 0 and 2 are only 176 now and look soft at 360; 512 or more is wanted for all four.

Owner, 28 December 2026, to the coordinator: "i want interface lead to go learn how to make good ui and actually make a good UI . now we start design whole thing . take chaos for example. add all ui like that, except game mode current have story mode? got it. go go amazed me".

One game mode: Story. No real money anywhere. No chevron arrows anywhere. Our own look: nothing is copied from Chaos Zero Nightmare or another game. Words come from the UI writer, story text from the story lead. Game rules that are not decided are stand-ins, marked in the drawings with a dotted underline and listed below.

## Study

Researched 28 December 2026. "Seen" is something visible in a screenshot, a video frame or a source; "our rule" is what we take from it. Sounds, haptics and transition timings of the example could not be seen.

### How Chaos Zero Nightmare builds its screens (seen)

Sources: a Japanese UI designer's critique with screenshots (<https://note.com/togetogedesign/n/nc2f1042fe54e>) and player videos (<https://www.youtube.com/watch?v=h1W84idIB5A>, <https://www.youtube.com/watch?v=X7KgZDmBqP8>, <https://www.youtube.com/watch?v=jI_V4i3DjKI>, <https://www.youtube.com/watch?v=2V8qDNR7nd0>).

- **Home:** the chosen hero nearly the full screen height in the middle; one column of destinations at the right, the story largest with the current chapter under it; player level and one current task at the top left; stamina and the menu at the top right; banners in the lower corners. No tab bar. Mail, storage, shop, achievements and settings sit in a drawer.
- **Every other screen:** back and the screen's name at the top left, home and menu at the top right, and only the money that screen spends.
- **Hero page:** a column of hero faces, so you change hero without going back; tabs beside it; large art in the middle; numbers and one orange button at the right.
- **Before a fight:** three tall slots at the left; the stage, its three star goals and Enter at the right. The result screen ticks the same three goals.
- **Fight:** one health bar for the team at the top left; cards at the bottom centre; special skills bottom left; end turn bottom right. (It is turn based; ours is not.)
- **Look:** menus pale with thin lines, home and fight dark; badges are small red diamonds, repeated at each level down to the thing that waits.
- **Locked things** stay in place, greyed with a padlock. Items say where to get them and lead there.

### What makes game interface good (the rules we build by)

1. One largest "next thing" a screen; everything else clearly quieter.
2. The common tasks lie on the home screen, not in a drawer. A few more taps are fine if each step is obvious.
3. Back, name and home always in the same place; the Android back key closes what is on top first.
4. Frequent buttons near the lower corners, under the thumbs; every place to touch at least 144 units (48 dp) with space between; nothing to touch in the camera cutout or right at the side edges (<https://support.google.com/accessibility/android/answer/7101858>, <https://developer.apple.com/design/human-interface-guidelines/game-controls>).
5. A press answers within a tenth of a second; a page comes in 200 to 300 ms and leaves a little faster (<https://www.nngroup.com/articles/animation-duration/>). Ours fade in 450 ms, chosen earlier so that the step from the dark fight to the light page does not flash; between two light pages it can be shorter.
6. Readable text: the example's smallest text is about 8 pt on a phone, under Apple's 11 pt minimum, so we do not copy its sizes (<https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/101>).
7. A badge only for something the player can act on, gone when done.
8. A locked thing says how to open it; an empty screen says what will be there and how to get it (<https://www.nngroup.com/articles/empty-state-interface-design/>).
9. Never tell two things apart by colour alone.

### What we take, and what we leave

- Take: the hero large on the home screen, back and name left with home right, only the money a screen spends, a strip of hero faces on the hero page, star goals carried from the stage to the result, "where to get it" on items.
- Do better: mail, missions and items on the home screen itself (our game is small enough to need no drawer); larger text.
- Leave: its arrow shapes (they are chevrons, which the game never shows), thin pale labels, many kinds of money.

## Our look

- The light card style the game already has: paper ground, white plates with soft corners, an ink head, orange only for the main action, the chosen thing and what waits.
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
| `02-title.png` | title, tap to start | built on `claude/interface-home`, not yet run in Unity |
| `03-home.png` | home: the chosen hero large, Story, Heroes, Team, Recruit, Items, Shop, Playground, Mail, Missions, News, Records | built on `claude/interface-home`, not yet run in Unity, with what the game has today (Heroes, Team, Playground, Story, News, Records, Settings, Help) |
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

1. The sheet of new signs and the common parts (top bar, buttons, plates). *Signs and tile done.*
2. Home, with what exists wired to it, and the title. *Written; waits for Unity. Until there are chapters, Story goes on with the fight there is.*
3. Heroes and hero page with the 5:7 cards, settings, records.
4. Story: chapters, stages, team before the fight, results. Stand-in: the chapter's stages are the rounds of today's fight until the story rules are decided.
5. Recruit, items, missions, mail, shop, raising a hero: after the rules above are answered.
