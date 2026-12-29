# Unity turn for the screens of batch 1 (Interface worker, 30 December 2026)

Branch `claude/interface-unity-turn`, from `claude/gifted-lehmann-df5795` at `86a5e3c4`, in the copy `E:/Project/HeroGacha-UI`.

## Run

- `build`, then `touch pages` at 2000x923 and 1920x1080, `touch teams`, `touch buttons and menus` (BookCheck is inside it), in an editor without a window. A run without `build` first breaks off at once (the editor starts with no scene open).
- `glass wide` without a window draws 1920x1080, not the 1529x860 of the before pictures; both are 16:9.

## Mended

- BookCheck brings a world tab and a chapter into sight before it taps, and leaves the "? " lines of world pages out.
- The pages check also looks at: the home screen with a line, the hero board and the hidden menu; a lost story fight; the fight at x3 with AUTO; the blessing cards and held blessings.
- Level up: the button for a star crossed the lower edge of its panel.
- Settings: the three groups had moved up under the Back button (from 104 to 40); they are at 104 again.
- Home: a long chapter name ran over the drawing without a ground (and was too wide at 16:9); "The world" and "News" touched.
- Items: a shard tile shows the hero's card (Evamor's fight tile was two faces with a hard seam); four columns for eight things; long names shrink by their real width.
- Heroes: "Needs a living hero in front" was higher than its box at 16:9.
- Blessings: the line under the title could not be read over the fight.
- A lost story fight no longer lays the note "hint.lost" over the cards; the page itself says the same words.

## Result

- `pages`: 75 looked at, 0 with faults, at both shapes. `teams`: all ok.
- `buttons and menus`: all ok but five `soft` lines (brightness changes by 9.8 to 12.5 of 255 between two pictures; the limit is 8): pause to heroes, menu to and from the help book, menu to the notes. The pause menu and the dark page panels are darker than before. Not mended.

## Pictures

`D:/AnimeArt/HeroGacha/work/ui/screens-batch1-2026-12-30/` (after-phone, after-wide, sheet-*.jpg).
