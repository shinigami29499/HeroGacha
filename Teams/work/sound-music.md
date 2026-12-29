# Music and surroundings: redesign of the background

**Task** (from the Sound lead, 30 December 2026; owner: "cherry pick sfx. tell re-design" and "combat, menu, game start, game pace, background... sfx"): redesign the background, meaning the music and the surroundings. The effects belong to another worker.

**Holder:** sound worker, branch `worktree-agent-a039785b60169ef53`, folder `.claude/worktrees/agent-a039785b60169ef53`. Nothing is pushed. Unity is not run.

**Status:** finished, waiting for the Sound lead. The old files and scores are in `D:/AnimeArt/HeroGacha/sound/old-before-redesign/`.

## Plan

1. Music: new scores for `home.txt`, `fight.txt` and `giant.txt` with one melody (the same tonic, D, in all three: major at home, minor in the fight, Phrygian for the giant). A small switch in `Tools/music.py` so that the fight and the giant leave room between 1.5 and 5 kHz.
2. Render, encode into `Assets/Sounds/Resources/Music`, measure with `Tools/hear.py`.
3. Surroundings: cut the recordings again from the Sonniss archives (the old cuts were lost in a cleanup), add layers and our own synthesis, make the nine loops and the bells and thunder again, measure.
4. A clip, old then new, into `D:/AnimeArt/HeroGacha/listen/`.
5. Note the sources in `Design/sounds-sources.txt` and report the lines for `ASSETS.md`.

## Result

**Music, done 30 December.** Three new scores with one theme (head: A, a leap up to E, down to D; long, short, long). Home in D major, 70 a minute, 48 bars, 2:45. Fight in D minor, 140 a minute, 64 bars, 1:50, the theme at double note length, so at the pace of home; the full layer plays from bar 1. Giant in D Phrygian, 92 a minute, 32 bars, 1:24. `Tools/music.py` knows one new line, `clear:`, the decibels around 3,000 Hz.

Measured (nothing was heard): files at -20 LUFS (whole piece), true peaks at most -2.0 dB, one channel -0.8 to -1.5 dB. In the fight 2 % of the energy lies at 1.2 to 4 kHz (old full layer 10 %); against `hear.py mask` at the game's volume 5 effects are under 6 dB above the fight music (old 15). At home 27 effects are under it (old 35), mostly menu taps: the home music's volume in `Cues.Songs.Full` (.75) is the lead's to decide.

Sources 13.2 MB (old 9.8 MB); packed into the APK about 5.2 MB by the ratio of 1.28 (0.39), under the 8 MB budget.

**Surroundings, done 30 December.** The nine loops have more recorded layers (wind in three kinds of tree, a stream, a second forest morning) and small things of our own laid round each loop (drops, gusts, chimes in D, sparks, grains of ice); bells and thunder are made again. Loops at -28 to -35 LUFS (old -23 to -36), all seams pass `surroundings.py seams`. 2.20 MB (old 2.15 MB). The sources in `work-surroundings/originals` were taken out of the Sonniss archives again. `surroundings.py` uses the bricks of `Tools/synth.py`: after a change there, a new render may differ.

**Clip, old then new** (8:42): `D:/AnimeArt/HeroGacha/listen/background-old-then-new-2026-12-30.mp4`. The surroundings are 8 dB louder in it than in the files.

**Not done:** nobody has listened; nothing was run in Unity (no import, no `touch music`); nothing tried on a phone; the size in the APK is an estimate; the clip is not copied to the Drive.

## Next step

The Sound lead merges, has `touch music` run in Unity, and puts these lines into `ASSETS.md` through the release lead: the surroundings line in `Design/sounds-sources.txt`.
