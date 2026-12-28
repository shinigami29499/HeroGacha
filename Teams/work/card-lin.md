- **Task:** "Create new animated video for 2 animated card hero. Expect same art style. Same base art, expect common rule for the ammount of motion in card, expect some wow effect" (owner, 28 December 2026). This worker: Lin's card.
- **Held by:** temporary worker of the Design lead (agent worktree agent-ae2d3b3fac22cc68d), since 28 December 2026
- **Status:** on hold: the owner put the card videos on hold (told by the Design lead), since 28 December 2026
- **Plan:** [x] 1 rest picture out of the layers, equal to still.png; [x] 2 calm loop inside Design/CARDS.md; [x] 3 entrance; [x] 4 full film, faults 0; [x] 5 contact sheet looked at, fixes
- **Result:** mend for the lead's fault is in the code, NOT rendered as a film and NOT checked. The film `D:/AnimeArt/HeroGacha/work/card-lin/lin-card.mp4` and its sheets are the OLD ones (commit bf4fb43, faults 0) with the dragon crossing in front of her hips and thighs: do not show or ship them
- **Next step:** only when the owner takes the card videos up again: take the heavy lock, `python Design/cards/lin_card.py D:/AnimeArt/HeroGacha/work/card-lin/frames`, read the faults, look at pictures 10 to 55 full size (skirt, thighs: also the fist flames, and whether the burst still reads with the dragon behind her and the ring), commit

Files not in Git: `D:/AnimeArt/HeroGacha/work/card-lin/`.

## Steps
- start: read the rule, kit, old renderer, layers. still.png is the old renderer's loop at moment 0, so the rest pose is that pose, not the unbent layers.
- rest pose = old renderer at moment 75/180 (diff to still.png 3.2 of 255, mended to 0 in picture 0); entrance built (gather, fire ring, dragon flight as a net like Tools/moving.py). Commit WIP. Tried and dropped: flame-tongue sprites (looked like tulips and candles), dragon drawn by nearest-point search (cut edges), one mirrored dragon with a flip through zero (bow-tie cut).
- full render 1: faults 1 (brightness over film 12.1 %); seen on the contact sheet: tail see-through over her hips at 66-72, ground fire faded as stripes. All three mended, single pictures looked at. Commit. Next: render 2.
- render 2: faults 0. Measurement showed braid thrown only 12 px: throw now set in card pixels (braid 31, near tassel 35, locks 12-15). Commit. Next: render 3.
- render 3: faults 0 (brightness over film 11.9 %). Contact sheet looked at. Ready.
- Design lead: the front pass of the dragon (pictures 12-50) crosses hips and thighs, its flame tongues over skin read like hands. Cannot ship. Everything of the flight goes behind her; only forearm and fist flames stay in front.
- mend: dragon, both halves of the ground ring and the blast sparks are drawn behind her; only the flames on forearms and fists (and the loop's own tiny embers) are in front. Single pictures 14, 24, 31, 34, 38, 42, 46, 50 looked at small: dragon behind her, its low sweep and head much hidden by her legs and the ring. After that the ring was ordered far half, dragon, near half: not tested at all. The waiting render was stopped before it began (another lead held the lock).
