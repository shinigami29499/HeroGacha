# Sound team

## Now

- READY on `claude/zealous-gagarin-4da7b3`, for the version after 1.32: Severine, Isveig and Nashira have their own sounds (21 cues, 33 files), so no hero borrows Evamor's any more (`Cues.Moves` now asks whose move it is).
- Checked: compiles, `cues 6` all ok. Not run in Unity, not heard by anybody. No new recordings or licences: cut from the same library as before, with our calculated layers.
- One fault of `hear.py check` is in the soldiers' sounds, not in these: `SteelBlock-2` peaks at -0.9 dB.
- To listen for in the game: Severine's cut, parry, stance and the one cut; Isveig's axes, the chains, the turning ring and the ice; Nashira's falling stars, the dark star and her night.

**Held by:** Claude Sound lead, session started by the coordinator on 30 December 2026 (branch `claude/zealous-gagarin-4da7b3`, folder `.claude/worktrees/zealous-gagarin-4da7b3`).

- **Task:** the owner, 30 December 2026: "cherry pick sfx. tell re-design" and "combat, menu, game start, game pace, background... sfx".
- **Status:** READY, run in Unity, nobody has heard it.

| Part | What changed | Made by |
|---|---|---|
| Combat | approved recordings kept underneath; our own contact, falling low thump, material ring and sweeps on top | `Tools/synth.py` (table `VOICE`), `Tools/sounds.py cut` |
| Menus, win, loss | calculated anew, one short motif for rewards, counting climbs in pitch | `Tools/menu_sounds.py` |
| Game start and pace | new cues `Opening`, `Embark`, `Wave`, `Boss`, `Danger`, `LastFoe`, `RoundWon` | `Cues.Pace`, called by `Sound.Update` |
| Music | eleven tracks from Google Flow Music (see below) | `Tools/flow_music.py` |
| Surroundings | nine loops, bells and thunder made again | `Tools/surroundings.py` |

**Checked on the joined branch:** `run.sh cues 6` all ok (88 sounds, 200 recordings); game and editor code compile; `hear.py check` 200 files, one fault (`FoeHit` recordings differ by 3.7 dB); music files -18 to -24 LUFS, true peak at most -3.8 dB. **Unity, 30 December:** import without compile errors; `touch music` all ok. It first failed on most lines because a source that had never played kept Unity's volume of 1 (fixed in `Music.cs`). **Not checked:** a phone, the APK, whether the pace cues fall at the right moment on screen.

**Size:** music about 6 MB in the APK (budget 8); effects 10.1 MB as sources (9.7 before); surroundings 2.2 MB (2.15 before).

**Next step:** with the release: one fight on a phone and listen for errors.

**Under the music by measurement** (`hear.py mask`, fight): `Tap`, `Tick`, `Press`, `HeroSet`, `NoPlace`, `CelestiaHeal` (soft on purpose). Raise them if the owner misses them.

## Listening list for the owner

1. Start the game: the title sound, then the home music.
2. Tap around the menus, turn pages, lift and set a hero in the team, claim a gift, raise a hero.
3. Enter a fight: the entry sound, the new fight music, fuller while a round is running.
4. In the fight: Lin's fists and dome, Celestia's light, Lielle's blade, Evamor's steel and bow, a block, a crushing blow.
5. Pace: a new round, the giant's round (its own cue and music), a hero nearly falling, the last enemy, win and loss.
6. Weather: evening, rain, thunder, snow and night each have their own surroundings.

The new soundtrack, one file each: `D:/AnimeArt/HeroGacha/sound/flow-2026-12-30/`. It replaces the calculated music in the background clip below.

Old against new without the game, in `D:/AnimeArt/HeroGacha/listen/`: `effects-redesign-old-then-new-2026-12-30.mp3` (times in the `.txt` beside it) and `background-old-then-new-2026-12-30.mp4`.

## For `ASSETS.md` (release lead)

- **Sounds:** add to the line: "Since the redesign of 30 December 2026 the sounds of the fight carry layers of our own, calculated by `Tools/synth.py`; menu, win, loss, start and pace sounds are calculated by `Tools/menu_sounds.py`, with VSCO 2 CE and VCSL instruments (CC0) under the tunes."
- **Sounds of the surroundings** (`Assets/Sounds/Resources/Surroundings`): loops and thunder cut, layered and filtered by `Tools/surroundings.py` from recordings of the Sonniss #GameAudioGDC Bundle 2024, under the same licence; no new download. Bells, drops, gusts, chimes, sparks and ice are worked out by the script and are our own.

- **Music** (replaces the line about five loops): "`Assets/Sounds/Resources/Music` (nine loops) and the sounds `Victory-1` and `Defeat-1`: made with AI in Google Flow Music (Lyria) from our own descriptions, 30 December 2026, on the owner's account; under the Google Terms of Service and the Generative AI Prohibited Use Policy, Google claims no ownership of the output. Cut and levelled by `Tools/flow_music.py`. The originals stay outside Git."

## Soundtrack with Flow Music (30 December 2026)

The owner: "write sound track. use google flow . u can use at least flow credit music. i think i have 3k . if not just use 50% of what it is now". Confirmed: `Teams/confirmed/soundtrack.md` (read the balance first, spend at most half, buy nothing).

- **Status:** done, checked in Unity. Signed in by the owner, 30 December.
- **Credits (Flow Music):** 3590 before, 3535 after: 55 spent on 11 tracks, one take each. Limit was 1795. Google Flow (pictures, 240 credits) was not used.
- **Where:** `https://www.flowmusic.app/`, built-in browser on this PC (the connected Chrome is the company machine, whose proxy blocks it). The session there is "Make one instrumental track..." and the library holds all eleven. The site's Download button saves nothing in that browser; each song's WAV is at `https://media.flowmusic.app/clips/<song id>.wav`.
- **Originals:** `D:/AnimeArt/HeroGacha/sound/flow-2026-12-30/<title|home|battle|boss|victory|defeat|world1|world2|world3|tender|shatter>.wav`.
- **Into the game:** `Tools/flow_music.py` (cuts, joins the loops, sets loudness, writes `Music/*.ogg` and the sounds `Victory-1`, `Defeat-1`).
- **Where each plays** (`Songs` in `Cues.cs`): title page; home and its pages; a fight (quieter between rounds); a round with a giant; the talk before a fight has its world's theme (chapters 1-12, 13-21, 22 on); the talk after it the tender piece; after a world's last chapter, and after the last one there is so far, the shattering piece; victory and defeat end a fight, and the music waits for them.
- **Today only world 1 is in the game**, so `World2` and `World3` are never heard yet.
- **One line in the Interface lead's file:** `HudScene.Tell` now tells `Songs` which talk is open.
- **The five calculated pieces are gone** (`HomeBed`, `HomeTune`, `FightLow`, `FightFull`, `Giant`); they and their scores (`Design/sound/music`) stay in Git's history and folder as a fallback.
- **Size:** nine loops, 10.9 MB as sources; with the import at Vorbis .3 and 32 kHz about 6 MB in the APK (estimate; budget 8).
- **Licence, read 30 December:** Flow Music is under the Google Terms of Service and the Generative AI Prohibited Use Policy, and "Google doesn't claim ownership of original content you create". The terms forbid passing AI output off as made by a person, so `ASSETS.md` says the music is made with AI.

**Track plan.** All instrumental, no artist or work named. Theme: betrayal, lies, broken, beauty; either very quiet or overwhelming. Make the title first and base the others on its melody where the site allows it.

| Track | Seconds in game | Prompt |
|---|---|---|
| Title | 40 | anime fantasy overture, a lone piano states a fragile five-note theme, then full orchestra and choir break in overwhelmingly, D major turning to minor |
| Home | 100 | very quiet, felt piano and a distant flute, warm but with one wrong note of doubt, long pauses, seamless loop |
| Battle | 100 | driving orchestral rock, taiko, staccato strings, minor key, the theme twisted into an ostinato, no vocals, room for sword hits |
| Boss | 80 | crushing choir and low brass, organ, slow enormous drums, a lullaby turned into a threat |
| Victory | 8 | short bright fanfare on the theme that ends on an unresolved chord |
| Defeat | 10 | a single piano, the theme falling apart and stopping before its last note |
| World 1, the awakening | 70 | burned village at dawn, solo cello, sparse harp, faint choir, grief and a first ember |
| World 2, the Silver Kingdom | 70 | a cold elegant waltz of liars, harpsichord, clockwork ticks, muted strings, smiling and false |
| World 3, the Lampless | 70 | deep underground, very quiet drone, far bells, a hushed wordless voice, endless dark water |
| Tender | 60 | two voices of strings and piano, intimate, someone called by their true name, barely above silence |
| Shattering | 50 | the betrayal, sudden overwhelming orchestra and choir, strings screaming, then silence and one broken piano note |

## What one has to know

- **Study and targets:** `Design/sound/GUIDE.md`. What each sound should feel like: `Design/sound.md`. Recipes: `Design/sounds.txt`. Sources and lines for `ASSETS.md`: `Design/sounds-sources.txt`; the lines for the music and for Evamor are in `ASSETS.md` already on the branches above.
- **Evamor:** `Cues.Moves` says what each move sounds like and when (impacts at the landing, dropped if she falls first), `Cues.Forms` the changes of form, `Cues.Sister` her blows. The game (`Sound.cs`) and the simulator (`Tools/sim/Cues.cs`) use the same functions. A renamed move is silent, and the simulator does not notice it if its own list of names is not changed too. Up to 1.27.1 her blows were silent.
- **A new sound** needs a row in `Cues.cs`, a row in `Design/sound.md` with the same numbers, a recipe, and a `.meta` file: compression 1 (Vorbis) for files over one second, 2 (ADPCM) for shorter ones. `run.sh cues 6` compares all of it.
- **Import rule:** raise `GetVersion` in `Assets/Editor/SoundFiles.cs` with every change of the rule (it is 3), or Unity keeps the settings of the old rule.
- **`touch music` runs alone.** After "playground" it said WRONG, because the clock of `Sound.cs` changes with `Time.captureFramerate`. The cure is on Evamor's branches, not in `main`, and has not run in Unity.
- **Originals outside Git:** `D:/AnimeArt/HeroGacha/sound/picked` (cuts by their short names; `picked.txt` says what each one is), `sonniss-gdc2024` (never into Git, never to an AI), `instruments` (CC0), `nps-wolf` (the wolf of the US National Park Service, public domain, with both licence pages).
- `HANDS=3` before `Tools/sounds.py cut` lets it use three processes instead of eight, when somebody else needs the PC.

## How to make it again

The redesign of 30 December: run `Tools/sounds.py cut` for the fight and `Tools/menu_sounds.py` for the rest.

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
