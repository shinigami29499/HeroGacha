# Card: Celestia, new moving card (preview film)

- **Task:** owner, 28 December 2026: "Create new animated video for 2 animated card hero. Expect same art style. Same base art, expect common rule for the ammount of motion in card, expect some wow effect". This worker: Celestia (folders say Celeste).
- **Held by:** temporary worker of the Design lead (Claude Sonnet 5.6), since 28 December 2026
- **Status:** ready, since 28 December 2026
- **Plan:** 1. [x] read rules, layers, old card  2. [x] `Design/cards/celeste_card.py`: loop  3. [x] entrance (first full version)  4. [x] full render, faults 0 (first: 3f9101c's parent; second running after the sheet fixes)  5. [x] contact sheet, fixes, commit
- **Result:** film `D:/AnimeArt/HeroGacha/work/card-celeste/celeste-card.mp4`, sheets `sheet-beats.png`, `sheet-entrance.png`, `sheet-all.png` beside it. Faults 0. Looked at as single pictures only, not watched moving.
- **Next step:** the Design lead watches the film and shows it to the owner.

## Steps

- branch `claude/card-celeste` from `claude/design-lead-2`, log made.
- card file written: rest pose = old card at moment 15/180, loop, entrance (great lotus of 17 petals). Single pictures checked.
- full render 1: faults 0, contact sheets looked at; found outline sway in the loop, short fades, petals fading early; fixed (3f9101c). Re-render queued behind the release lead's lock.
- full render 2: faults 0 (brightness steps 1.12 % entrance, 0.02 % loop, range 11.3 % of 12; loop seam 0.46; picture 0 0.00). Sheets looked at.

## For putting it into the game (estimate, nothing built)

- Loop: today's player can do it (a new function in `Tools/moving.py`).
- Entrance: player change needed. It plays only repeating swings; the entrance needs points and strengths over time, held eyes, and a fade from the still drawing.
- Small pictures: at most 149 in the entrance (limit 150), 32 in the loop (limit 40).
- Sheet: today 2048 x 1420. New: petal of light 256 x 512, great circle 512 x 512, thin ring 512 x 512 (or a quarter of it), beam, three small petals, rim-light pictures at half size. About 0.85 to 1.0 million points more, 1.28 million free: fits 2048 x 2048, tight.
- Halo by segments: its net cut into 10 sectors. Petals that go from behind her to in front: two copies each.

## Missed in card_kit.py (not changed)

- `closed()` blinks Celestia at pictures 27 to 43 of the entrance, because the loop moment wraps round. The card uses it only from picture 90.
- No small picture with colours of its own, no soft glow of any size, no count of small pictures. The card has `paint()` and `glow()` of its own.
