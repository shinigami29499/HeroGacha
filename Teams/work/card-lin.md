- **Task:** "Create new animated video for 2 animated card hero. Expect same art style. Same base art, expect common rule for the ammount of motion in card, expect some wow effect" (owner, 28 December 2026). This worker: Lin's card.
- **Held by:** temporary worker of the Design lead (agent worktree agent-ae2d3b3fac22cc68d), since 28 December 2026
- **Status:** working (render 3), since 28 December 2026
- **Plan:** [x] 1 rest picture out of the layers, equal to still.png; [x] 2 calm loop inside Design/CARDS.md; [x] 3 entrance; [ ] 4 full film, faults 0; [ ] 5 contact sheet looked at, fixes
- **Result:** render 2 had faults 0 (commit 3a79d3b); then the braid and tassels were made to fly in the blast (braid was 12 px, now 31 px)
- **Next step:** render 3 (scratch/render.sh takes and frees the lock), read the faults, contact sheet

Files not in Git: `D:/AnimeArt/HeroGacha/work/card-lin/`.

## Steps
- start: read the rule, kit, old renderer, layers. still.png is the old renderer's loop at moment 0, so the rest pose is that pose, not the unbent layers.
- rest pose = old renderer at moment 75/180 (diff to still.png 3.2 of 255, mended to 0 in picture 0); entrance built (gather, fire ring, dragon flight as a net like Tools/moving.py). Commit WIP. Tried and dropped: flame-tongue sprites (looked like tulips and candles), dragon drawn by nearest-point search (cut edges), one mirrored dragon with a flip through zero (bow-tie cut).
- full render 1: faults 1 (brightness over film 12.1 %); seen on the contact sheet: tail see-through over her hips at 66-72, ground fire faded as stripes. All three mended, single pictures looked at. Commit. Next: render 2.
- render 2: faults 0. Measurement showed braid thrown only 12 px: throw now set in card pixels (braid 31, near tassel 35, locks 12-15). Commit. Next: render 3.
