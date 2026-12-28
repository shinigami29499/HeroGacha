# Playground: every button at least 48 dp

Brief: `D:/AnimeArt/HeroGacha/work/briefs/play-taps.md`. Branch `claude/help-status`. 28 December 2026. Pictures: `D:/AnimeArt/HeroGacha/work/play-taps/`.

## Done
- Every place to touch in the playground is at least 144 units each way; the drawn shape is smaller and lies in its middle.
- What a tab holds is a list that is pushed, with the sign of the help list above and below. A finger that pushes presses nothing; the list keeps its place when a button is pressed. Skills, tabs and Speed / By herself / Reset stay.
- Moved: the dummies to the top bar beside the portraits; the word "Playground" left that bar. The panel is as wide as before (600) and now as high as the screen (1080). The camera is unchanged.
- Help entry "Playground" says where things are now.
- `BookCheck` pushes the list before it presses, measures every place to touch and looks for overlaps, each tab at its start and end. `PlayCheck` presses no buttons on the screen and is unchanged.

## Room
List: 544 high, 400 while the row of a tapped skill is open: three whole rows of buttons then, four without it. In the list a button is drawn at the top of its place (the lead: no empty band under the tabs).

## Open
- A third hero would push the dummies under the panel; the top bar needs another look then.

## Checked
`Tools/compile.sh`, `Tools/comments.py`, drawn outside Unity with stand-in button lists: 696 taps, smallest side 144, no overlap; help book 782 taps, no overlap, no text cut. Unity was not started: `BookCheck` has not run, pushing with a finger is not tried, and whether the top bar hides anything of the fight is not seen.
