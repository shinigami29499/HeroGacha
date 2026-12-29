# Sound team

**Held by:** Claude Sound lead (branch `claude/sound-lead-5-cc7eeb`, folder `.claude/worktrees/sound-lead-5-cc7eeb`), since 29 December 2026, 21:40, from the Copilot Sound lead (`4f14f3f1`).

Brief: `D:/AnimeArt/HeroGacha/work/briefs/sound-lead-1.md`.

- **Task:** the owner, 29 December 2026: "Hmm maybe I need a sfx department for it. Create, invest let them go learn how to do sfx, soundtrack and stuff". Earlier the same day: "Current is dêcnt but i want sth more clear, beautifully. Also add environment sfx while u at it".
- **Status:** stopped cleanly; everything is committed and pushed.

## Start here

**Copilot handover, 29 December, evening.** The Interface lead has the Evamor
import, music smoke test, combat console, and listening checklist. Results are
pending. Release booked Sound as number 7, with earlier turns able to pass if
not ready. No editor was opened or closed here.

The 1.28 Android build (34) lists HomeTune 924.0 KiB, HomeBed 912.4 KiB,
FightLow 717.2 KiB, FightFull 559.8 KiB, and Giant 557.5 KiB. Together they use
3,670.9 KiB (3.585 MiB), below the 8 MB budget. This is the packed asset report
for 1.28, not the size of the round-two audio.

The cue simulator passed all checks on this branch, including the timing of
Evamor's 21 combat moves. Game and editor code also compiled against the
release build copy's Unity libraries. This is not an in-editor check.

The fight score now has a lighter string and drum answer on bars 1–8 and
33–40. It begins on the first beat and leaves the plucked melody in front.
The score check found full-layer notes in all 40 bars, with the loop still
3,360,000 samples at 44.1 kHz. The old in-game file measures −92.7 dBFS RMS
at bar 1, compared with −24.5 at bar 9. Regenerate both synchronized fight
stems before testing: the renderer rides the gain of the two stems together.
The audio render is waiting for Interface to release the heavy lock and for
the watch to show at least 5 GiB available RAM and commit headroom. Main at
`e1de17ff` is merged into this branch. The render and Unity checks are not
complete yet.

The effect pass clarifies one wooden button contact (`Press-1`) and
brings out the first impact in all three blocks. It uses the same licensed
source collection, without new downloads, runtime gain changes, or importer
changes. Against the 1.28 fight bed, the worker measured an improvement of
4.3 dB for the press and 1.1 to 2.5 dB for the blocks in the 1.2–4 kHz band.
The four new recordings peak below −1.35 dBTP. The cue check passed again
after integration. Check the mix again with the round-two stems and listen
to the press and block in the editor; neither has been heard in the game.
**29 December, 21:50, Claude lead.** `Press-2` and `Press-3` are cut again with
the wooden contact. In the 1.2-4 kHz band they are 0.9 and 0.8 dB above the old
ones (`Press-1`: 1.6 dB), with true peaks between -1.53 and -1.41 dBTP. This is
the level of the files themselves; the margin over the fight bed was not measured
again. `run.sh cues 6` is all ok. Nothing was heard in the game.

**Interface's Unity turn, 29 December, night** (`claude/interface-evamor-2`):
no changed `.meta` in `Assets/Sounds` after the import; `touch music` alone all
ok, no WRONG (`D:/AnimeArt/HeroGacha/interface/turn-2026-12-29-night/music.txt`);
no audio error and no "sound without a place" in their runs. No separate Evamor
fight was watched, and nobody has listened. Music file sizes: ask Release after
the next build.

**Blocked:** at 21:56 on 29 December every file in the sound Python environment
(`D:/AnimeArt/HeroGacha/sound/measure/env`: `python.exe`, all `.py` and `.pyd`)
and `measure/start.txt` disappeared in the coordinator's cleanup, with the files of
`work-surroundings` (copies of Sonniss recordings: cut them again from
`sonniss-gdc2024` by `Design/sounds-sources.txt`). `picked` and `instruments` are there. Rebuilding needs a download of numpy,
scipy, soundfile, pyloudnorm, matplotlib and pillow, which the coordinator is asking the owner about. Do not download before that.

**Next:** once the environment is back and the Fight lead releases `heavy.lock`, render the two fight stems
(`Tools/music.py play fight` uses six processes), encode them into
`Assets/Sounds/Resources/Music` and check that bar 1 of `FightFull` is heard.

**Celestia's healing sound, 29 December, late** (owner: "the mp3 for healing of
celestia is not actually heal my ear"). `CelestiaHeal` is made again from the CC0
harp and violins (`Tools/music.py`): a soft swell, two rising harp notes and a
bowed pad, no bell and no noise. Energy at 2-5 kHz fell from 5-8 % to 1-1.6 %,
the cue is 3 dB quieter, its gap went from .3 to 1 s so that two never stack, and
it is 1.6 s long. In the simulator it plays 7.8 times a minute on average with her
in the team. `CelestiaReturn` (rare, not changed) still uses the old chimes.
Clip: `D:/AnimeArt/HeroGacha/listen/celestia-heal-old-then-new-2026-12-29.mp4`
(also on the Drive). Not heard in the game. For `ASSETS.md` (release lead): this
effect now uses the VSCO 2 CE and VCSL instruments too.

**Second try, the same night** (owner: "can u remove the eh eh sound at 15s. the
sound not very holy"). The bowed pad and the backwards harp are out: they rose
again and again in the first half second. Now it is one quiet chord of hand
chimes with a low harp under it and a short echo, all at once, rising in .12 s;
this replaces the description above. No rise after .2 s by measurement, and
nothing left at 2-5 kHz. Clip: `listen/celestia-heal-holy-2026-12-29.mp4`.

**Fight music, second round, rendered** 29 December, 23:29: `FightFull` bar 1 now
measures -31.7 dB RMS (it was -92.7), both stems 3,360,000 samples. This ends the
wait described above. In the combined Unity turn that the Release lead runs:
`bash Tools/live.sh touch music`, no changed `.meta` in `Assets/Sounds`, no audio
error in a fight with Evamor.

**Where everything is**

| What | Where | State |
|---|---|---|
| Music (home, story talk, fight, giant), surroundings, clearer effects, 13 sounds for recruiting and taps, volume rows | `main` `f203a165`, so in 1.28, which the release lead was building when this was written | passed `touch music` in Unity |
| Evamor's 30 sounds (71 recordings) and their connection to her second design | `claude/evamor-2` `cfd1e494` (Fight lead), `claude/interface-evamor-2` `88285724` (Interface lead), `claude/sound-lead` | **not in the game yet.** `cues 6` all ok on `cfd1e494` by the Fight lead's report. I compiled it before the last join (`b6dd796a`), not `cfd1e494` itself. Never run in Unity |

`claude/sound-lead` is `cfd1e494` plus this note: nothing else of the sound team is waiting to be joined.

**Next step**

1. Evamor's sounds go to Unity together with the second Evamor, in the Interface lead's turn (`claude/interface-evamor-2`), as agreed with them and the release lead on 29 December. Compile that branch first. Then check:
   - after the import `git status` shows no changed `.meta` in `Assets/Sounds`;
   - `bash Tools/live.sh touch music`, by itself, has no line with WRONG (about two minutes, longer than `live.sh` waits: read the lines that begin with "music" in the progress file). Its line "every sound once" covers Evamor's too;
   - no audio error in the console in a fight with Evamor;
   - in the fight: the slam, the spear from heaven and the shield are heard when they land, Mor's string when the arrow leaves.
2. Read the size of the five music files in `contents.txt` of the 1.28 build. Budget 8 MB, estimate 6 MB.
3. Second round of the music: the full layer of the fight (`FightFull`) rests for its first 15 s and its last 5 s, so a round that begins there does not sound fuller. Give it something to play from the first bar (`Design/sound/music/fight.txt`).
4. Second round of effects, after the owner's word on the clips. No answer about the music or the clips has come yet.

**Not done by anybody:** no person has listened to the sound in the running game (crackle in a crowd, a stutter at the first sound, beauty), nothing was tried on a phone, nobody moved the row "Music" by hand while music plays, and a great and a skipped draw have not been listened to. All judgement so far is measurement.

**Clips for the owner**, in `D:/AnimeArt/HeroGacha/listen/` and on the Drive in `Art storage/listen`: `music-first-sketches-2026-12-29.mp4`, `effects-old-then-new-2026-12-29.mp4`, `music-giant-and-story-2026-12-29.mp4`, `recruiting-and-menu-sounds-2026-12-29.mp4`, `evamor-sounds-2026-12-29.mp4`.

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
