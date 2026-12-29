# Music and surroundings: redesign of the background

**Task** (from the Sound lead, 30 December 2026; owner: "cherry pick sfx. tell re-design" and "combat, menu, game start, game pace, background... sfx"): redesign the background, meaning the music and the surroundings. The effects belong to another worker.

**Holder:** sound worker, branch `worktree-agent-a039785b60169ef53`, folder `.claude/worktrees/agent-a039785b60169ef53`. Nothing is pushed. Unity is not run.

**Status:** started. The old files and scores are copied to `D:/AnimeArt/HeroGacha/sound/old-before-redesign/`.

## Plan

1. Music: new scores for `home.txt`, `fight.txt` and `giant.txt` with one melody (the same tonic, D, in all three: major at home, minor in the fight, Phrygian for the giant). A small switch in `Tools/music.py` so that the fight and the giant leave room between 1.5 and 5 kHz.
2. Render, encode into `Assets/Sounds/Resources/Music`, measure with `Tools/hear.py`.
3. Surroundings: cut the recordings again from the Sonniss archives (the old cuts were lost in a cleanup), add layers and our own synthesis, make the nine loops and the bells and thunder again, measure.
4. A clip, old then new, into `D:/AnimeArt/HeroGacha/listen/`.
5. Note the sources in `Design/sounds-sources.txt` and report the lines for `ASSETS.md`.

## Result

Nothing yet.

## Next step

Write the three scores.
