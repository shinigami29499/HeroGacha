# Help list: taller rows that scroll; small taps

Brief: `D:/AnimeArt/HeroGacha/work/briefs/help-rows.md`. Branch `claude/help-status`. 28 December 2026. Pictures: `D:/AnimeArt/HeroGacha/work/help-rows/`.

## Done
- List at the left of the help book: a row is 144 units, the list is pushed up and down, a dark sign with an arrow head above and below says there is more. The chosen row is wholly in sight; a row in sight does not move when tapped.
- Help book taps: back button and the `?` of the hero page 144 high (invisible), First fight strip 144 high (the tiles below moved 40 down and became lower).
- Playground: drawing unchanged, tap areas grown into free gaps.
- `BookCheck`: pushes the left list, checks chosen row in sight, no jump, every help tap at least 144 and none over another, the `?` button.

## Checked
`Tools/compile.sh`, `Tools/comments.py`, drawn outside Unity: 782 help taps, smallest side 144, no overlap, 13 chapters, no text cut; playground with stand-in button lists, no overlap. Unity was not started: `BookCheck` has not run, scrolling by finger is not tried.

## Playground sizes (units; drawn, tap). To reach 144
| Button | Drawn | Tap | For 144 |
|---|---|---|---|
| Back | 118x64 | 184x144 | reached |
| Speed, By herself, Reset | 168x70 | 180x144 | reached |
| Hero portraits | 92x92 | 104x144 | 144 apart instead of 104 |
| Skills | 100x100 | 134x153 | 4 x 144 = 576 wide instead of 537: a wider panel or less margin |
| Row of a tapped skill | 169x52 | 180x79 | 65 more height |
| Tabs | 126x67 | 134x80 | 4 x 144 wide and 64 more height |
| Actions | 259x57 (Flying knee 528x57) | 270x116 | 28 more per row of the three |
| Defense: Block, Evade | 259x69 | 270x93 | 51 more height |
| Rows of Block and Evade | 259x61 | 270x70 | 74 more per row |
| Movement | 528x69 | 539x82 | 62 more per row |
| Poses | 169x49 | 180x55 | 89 more per row, 7 rows: only with a list that is pushed or a second page |
| Dummies 1, 3, 8 | 67x61 | 74x119 | 2 x 144 wide: two rows |
| Stand still, Fight back | 144x61 | 151x119 | 25 more height |

The panel has no free height for this (1032 of 1080), so 144 everywhere needs a new layout: the owner's choice.
