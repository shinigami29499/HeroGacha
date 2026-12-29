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
- **Import fault, found by the Interface lead:** when new sound files and a new rule in `Assets/Editor/SoundFiles.cs` arrive in one commit, Unity imports the files with the old rule and rewrites their `.meta` files. Cure in `26a51f2b`: the rule has a number (`GetVersion`), raise it with every change. Not yet proven in Unity. After the first import look at `git status`: no `.meta` in `Assets/Sounds` may be changed; if one is, take it back from Git and import again.
- **Next step:** the turn in Unity, asked for from the release lead. `claude/interface-team` holds the music and the 13 new sounds too (up to `fde757e1`), without the cure. To check: the `.meta` files as above, no error at import, music on title and home, change to the fight, the full layer comes with the round, the giant's piece in the round of a giant, only the bed under a story talk, `Sound.Breath` (music and surroundings are silent and come back), silence at the end of the fight and then the phrase, return home; the row "Music" in the settings; whether both layers of the fight stay together over several loops; what the music adds to the APK. The surroundings have not run with their right settings either: check them in the same turn.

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
