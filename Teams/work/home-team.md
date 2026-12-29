- **Task:** "refind UI ... make it better. add more option." and "add even missing feature." Home gets the chosen hero; the Heroes and team page gets a real ground, sorting and remembered filters.
- **Held by:** worker of the Interface lead (Claude, worktree agent-a50135649a33a3465), since 30 December 2026
- **Status:** ready for the lead, since 30 December 2026
- **Plan:**
  1. [x] Home: hero in the middle with a line on tap, change button, hide button, Story and Recruit once each, chapter hero on the Story banner.
  2. [x] Heroes and team: stone ground, larger figures, column bonuses in one wide row, class filters at the foot, sorting, remembered sort and filters.
  3. [x] Compile and comment checks, overlap by calculation at 2000 x 923 and 1529 x 860.
- **Result:** Home: HudHome.cs, HudStand.cs. Heroes and team: HudTeam.cs, HudBook.cs (roster only), HudShelf.cs (one new saved value, "shelf"). Compile and comment checks pass. Overlap was checked by calculation only; nothing was seen in Unity.
- **Next step:** the lead looks at Home and Heroes in Unity at 2000 x 923 and 1529 x 860 and runs the page, book and team checks.

## Steps
- 04:05 Home built: hero card with soft edges, lines on tap, Change and hide buttons, Story and Recruit once each. Compile and comments pass. Next: Heroes and team.
- 04:20 Heroes and team built: stone ground, larger figures, column bonuses across the width, class filters and sorting at the foot, remembered. Compile and comments pass. Next: the Unity turn of the lead.
