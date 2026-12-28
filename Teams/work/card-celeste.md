# Card: Celestia, new moving card (preview film)

- **Task:** owner, 28 December 2026: "Create new animated video for 2 animated card hero. Expect same art style. Same base art, expect common rule for the ammount of motion in card, expect some wow effect". This worker: Celestia (folders say Celeste).
- **Held by:** temporary worker of the Design lead (Claude Sonnet 5.6), since 28 December 2026
- **Status:** working, since 28 December 2026
- **Plan:** 1. [x] read rules, layers, old card  2. [x] `Design/cards/celeste_card.py`: loop  3. [x] entrance (first full version)  4. [x] full render, faults 0 (first: 3f9101c's parent; second running after the sheet fixes)  5. [ ] contact sheet, fixes, commit
- **Result:** first full render passed (faults 0). Fixes after the sheet in 3f9101c. Film: `D:/AnimeArt/HeroGacha/work/card-celeste/celeste-card.mp4`.
- **Next step:** wait for the release lead to free `heavy.lock`, render `python Design/cards/celeste_card.py D:/AnimeArt/HeroGacha/work/card-celeste/frames`, look at the sheets, report.

## Steps

- branch `claude/card-celeste` from `claude/design-lead-2`, log made.
- card file written: rest pose = old card at moment 15/180, loop, entrance (great lotus of 17 petals). Single pictures checked.
- full render 1: faults 0, contact sheets looked at; found outline sway in the loop, short fades, petals fading early; fixed (3f9101c). Re-render queued behind the release lead's lock.
