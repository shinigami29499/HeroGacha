- **Task:** "Create new animated video for 2 animated card hero. Expect same art style. Same base art, expect common rule for the ammount of motion in card, expect some wow effect" (owner, 28 December 2026). This worker: Lin's card.
- **Held by:** temporary worker of the Design lead (agent worktree agent-ae2d3b3fac22cc68d), since 28 December 2026
- **Status:** working, since 28 December 2026
- **Plan:** [x] 1 rest picture out of the layers, equal to still.png; [x] 2 calm loop inside Design/CARDS.md; [x] 3 entrance; [ ] 4 full film, faults 0; [ ] 5 contact sheet looked at, fixes
- **Result:** `Design/cards/lin_card.py` renders rest, loop and entrance; single pictures looked at. Full film not yet checked.
- **Next step:** take the heavy lock, `python Design/cards/lin_card.py D:/AnimeArt/HeroGacha/work/card-lin/frames`, read the faults, contact sheet of every fifth picture

Files not in Git: `D:/AnimeArt/HeroGacha/work/card-lin/`.

## Steps
- start: read the rule, kit, old renderer, layers. still.png is the old renderer's loop at moment 0, so the rest pose is that pose, not the unbent layers.
- rest pose = old renderer at moment 75/180 (diff to still.png 3.2 of 255, mended to 0 in picture 0); entrance built (gather, fire ring, dragon flight as a net like Tools/moving.py). Commit WIP. Tried and dropped: flame-tongue sprites (looked like tulips and candles), dragon drawn by nearest-point search (cut edges), one mirrored dragon with a flip through zero (bow-tie cut).
