# Sound team

**Held by:** Claude Sound lead, session started by the coordinator on 30 December 2026 (branch `claude/zealous-gagarin-4da7b3`, folder `.claude/worktrees/zealous-gagarin-4da7b3`), from the Sound lead on `claude/sound-lead-5-cc7eeb` (its work is in `main`).

- **Task:** the owner, 30 December 2026: "cherry pick sfx. tell re-design" and "combat, menu, game start, game pace, background... sfx". Redesign the sound in all five. Nothing is shown first; the owner judges by ear in the running game. No Unity job until the coordinator says release 1.31 is out.
- **Status:** working.

| Part | Who | Log | Status |
|---|---|---|---|
| Combat: heroes, enemies, hits, block, parry, skills, ultimates | lead (`Tools/synth.py`, `Tools/sounds.py`) | this note | done, `7856300f`; `hear.py check` one fault left (`FoeHit` recordings differ by 3.7 dB); not heard, not run in Unity |
| Menus, game start, fight pace cues and their wiring | worker | `Teams/work/sound-menu.md` | working |
| Music and surroundings | worker | `Teams/work/sound-music.md` | working |

**Next step:** join the two workers' branches, run `Tools/sim/run.sh cues 6`, `hear.py check` and `mask` against the new music, sum the sizes, write the listening list, report READY.

## What one has to know

- **Study and targets:** `Design/sound/GUIDE.md`. What each sound should feel like: `Design/sound.md`. Recipes: `Design/sounds.txt`. Sources and lines for `ASSETS.md`: `Design/sounds-sources.txt`; the lines for the music and for Evamor are in `ASSETS.md` already on the branches above.
- **Evamor:** `Cues.Moves` says what each move sounds like and when (impacts at the landing, dropped if she falls first), `Cues.Forms` the changes of form, `Cues.Sister` her blows. The game (`Sound.cs`) and the simulator (`Tools/sim/Cues.cs`) use the same functions. A renamed move is silent, and the simulator does not notice it if its own list of names is not changed too. Up to 1.27.1 her blows were silent.
- **A new sound** needs a row in `Cues.cs`, a row in `Design/sound.md` with the same numbers, a recipe, and a `.meta` file: compression 1 (Vorbis) for files over one second, 2 (ADPCM) for shorter ones. `run.sh cues 6` compares all of it.
- **Import rule:** raise `GetVersion` in `Assets/Editor/SoundFiles.cs` with every change of the rule (it is 3), or Unity keeps the settings of the old rule.
- **`touch music` runs alone.** After "playground" it said WRONG, because the clock of `Sound.cs` changes with `Time.captureFramerate`. The cure is on Evamor's branches, not in `main`, and has not run in Unity.
- **Originals outside Git:** `D:/AnimeArt/HeroGacha/sound/picked` (cuts by their short names; `picked.txt` says what each one is), `sonniss-gdc2024` (never into Git, never to an AI), `instruments` (CC0), `nps-wolf` (the wolf of the US National Park Service, public domain, with both licence pages).
- `HANDS=3` before `Tools/sounds.py cut` lets it use three processes instead of eight, when somebody else needs the PC.

## How to make it again

Python for all of it: `D:/AnimeArt/HeroGacha/sound/measure/env/Scripts/python.exe` (numpy, scipy, soundfile, pyloudnorm, matplotlib, pillow).

- Effects: `Tools/sounds.py cut D:/AnimeArt/HeroGacha/sound/picked [<sound>...]`, about 25 s for all.
- Music: `Tools/music.py play home`, `play fight` and `play giant`, about 40 s each, to `D:/AnimeArt/HeroGacha/sound/music`; then `ffmpeg -i <wav> -c:a libvorbis -q:a 6` to `Assets/Sounds/Resources/Music` (`home-bed` = `HomeBed`, `home-tune` = `HomeTune`, `giant` = `Giant`, `fight-low` = `FightLow`, `fight-full` = `FightFull`). After new instruments: `music.py tune` once.
- Clips: `Tools/listen2.py`, then `robocopy "D:\AnimeArt\HeroGacha\listen" "I:\My Drive\HeroGacha\Art storage\listen" /E` (never `/MIR`).
- The released sounds of 1.26.2, to compare with: `D:/AnimeArt/HeroGacha/sound/old-1262`.

## Decided by the Sound lead, easy to change

- Music is made of played recordings after our own scores, not by a music model. ACE-Step 1.5 (MIT) stays a second way if the owner finds this too plain.
- Budget for all music: 8 MB of the APK. The five files are 9.5 MB as sources; Unity packs them again at a lower rate, about 6 MB by estimate. To measure in the next build (`contents.txt`).
- The fight music lies about 11 dB under its file.

## Weak spots

- `Block`, `Victory`, `Defeat`, `CelestiaCall`, `CrushRise` and `Press-1` are 2 to 3 dB under the common loudness. The Fire Dome's blow and the button are nearly covered by the fight music by measurement.
- The enemy's blow has become brighter than "always duller than the heroes" asks; two of five were made darker again.
- Pages at audiokinetic.com and asoundeffect.com refused our reader; the loudness targets rest on a search summary.

## Agreed with others

- The old branches `claude/sound-surroundings` and `claude/interface-music-row` are used up: their work is in `main`.
- Volume rows: the Interface lead. Words: the UI writer lead.
