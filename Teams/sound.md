# Sound team

Brief: `D:/AnimeArt/HeroGacha/work/briefs/sound-lead-1.md`. Branch `claude/sound-lead`, folder `.claude/worktrees/sound-lead`.

- **Task:** the owner, 29 December 2026: "Hmm maybe I need a sfx department for it. Create, invest let them go learn how to do sfx, soundtrack and stuff". Earlier the same day: "Current is dêcnt but i want sth more clear, beautifully. Also add environment sfx while u at it".
- **Held by:** orca_session_id:0d970703-0afb-469c-8775-73166c9c3f47, since 29 December 2026, 11:35
- **Status:** working, since 29 December 2026, 11:35
- **Plan:**
  1. [x] Study: `Design/sound/GUIDE.md`
  2. [x] Measuring: `Tools/hear.py`
  3. [x] Sketches of the home theme and one fight theme
  4. [x] First round of effects, worst first (all blows, the bells, seven new cuts)
  5. [x] Music player in the game: home, story talk, fight, giant. [ ] Its run in Unity
  6. [x] Sounds for the recruiting scene (`DrawWait` to `DrawCard`) and for taps and pages (`Tap` to `NoPlace`), asked for by the Interface lead on 29 December (owner: "Improve gâcha system, interface", "Make the ui more alive. Onlick, bg motion stuff..."). The Interface lead builds them into the screens
  7. [ ] Second round of effects and music after the owner's word
- **Result:** two clips are on the owner's Drive (`listen/music-first-sketches-2026-12-29.mp4`, `listen/effects-old-then-new-2026-12-29.mp4`), `listen/music-giant-and-story-2026-12-29.mp4` and `listen/recruiting-and-menu-sounds-2026-12-29.mp4`. Passed: compile, simulator build, `run.sh cues 6` (all of it read), comments, loop seams, loudness. **Not run in Unity, not on a phone, heard by nobody.**
- **Joined on 29 December, afternoon:** `claude/interface-realms` `21540d3b` (interface and surroundings, with the release lead for 1.26.4) and the settings row for the music (`cb41444c`). On the joined state passed: `Tools/compile.sh`, `Tools/sim/run.sh build`, `run.sh cues 6` (all of it read), `Tools/comments.py`.
- **Import fault: solved.** New sound files that arrive with a new rule in `Assets/Editor/SoundFiles.cs` were imported with the old one. The rule now has a number (`GetVersion`): raise it with every change. The release lead ran it in Unity for 1.26.4: imported again, no `.meta` changed.
- **Check in the running game:** `bash Tools/live.sh touch music` (`Assets/Game/MusicCheck.cs`, about two minutes, lines that begin with "music"): which piece plays on each page, in the round of a giant, in the pause and after a fight, surroundings by place, both layers over the seam, `Sound.Breath`, stepping back, volume at nothing, every sound once. Compiled on `df246f7d` (with `main` 1.26.4), where the simulator build, `cues 6` and comments passed too. **Not run in Unity yet**, so the check itself may still be wrong.
- **Music and surroundings passed in Unity** (Interface lead, 29 December, `touch music` with `6a68d524`): no line says WRONG. They ship with `claude/interface-pages`. In a long run after "playground" the same check said WRONG, because the clock of `Sound.cs` changes with `Time.captureFramerate`; `Sound.Update` now forgets the old times when that happens.
- **Import rule:** raise `GetVersion` in `Assets/Editor/SoundFiles.cs` with every change of the rule. It is 3.
- **Evamor (Fight lead, 29 December, msg_fa3064268086; the owner's words: `D:/AnimeArt/HeroGacha/work/briefs/evamor-2-words.md`, rules: `Design/EVAMOR.md` on `claude/evamor-2`):** 30 sounds in 71 recordings, `EvaBlade` to `AngelFall`, clip `listen/evamor-sounds-2026-12-29.mp4`. She was silent in every version up to 1.27.1; her blows and Mor's arrows sound now, also with the old rules (`Cues.Of`, `Hero.Loose`). `Cues.Begins(move)` and `Cues.Blow(move)` know all 25 names of the moves.
- **Connected (29 December, evening):** `Cues.Moves` says what each move of Evamor sounds like and when (impacts at the landing, dropped if she falls first), `Cues.Forms` the changes of form, `Cues.Sister` her blows. `Sound.cs` and the simulator both use them. `cues 6` lets one sister fall in two arranged fights and wants every sound of hers. The Fight lead joined it: `claude/evamor-2` `cfd1e494`, `cues 6` all ok there.
- **Next step:** the turn in Unity, together with the Interface lead's (`claude/interface-evamor-2`), agreed on 29 December. To check: no changed `.meta` in `Assets/Sounds`, `touch music` by itself without a WRONG, no audio error in a fight with Evamor. If it does not run there, we keep our place at the end of the release lead's queue.
- **Still open:** nobody has listened to anything in the running game (crackle, stutter, beauty), no phone, the row "Music" by hand, a great and a skipped draw, the size of the music in `contents.txt`.
- **For the second round of music:** the full layer of the fight rests for its first 15 s and its last 5 s, so a round that begins there does not sound fuller. Give it something to play from the first bar.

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

- `claude/sound-surroundings` is done: its work came here through `21540d3b`.
- Volume rows: the Interface lead. Words: the UI writer lead.
