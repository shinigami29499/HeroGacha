# How we make sound

Sound lead, 29 December 2026. Written after a study of how good game sound is made. Numbers marked *ours* are our own choice and may be changed; the others have a source at the end.

## What we can and cannot know

Nobody who makes these sounds can hear them. `Tools/hear.py` measures loudness, peaks, attack, brightness, the seam of a loop and whether music hides an effect. That finds faults: too quiet, too late, muddy, a click, a jump. It does not find beauty, and it cannot say whether a punch feels like a punch or a tune is moving. Only a person listening can. So every change goes to the owner as a short clip, old then new, and we never write "sounds better" on the strength of a number.

## The redesign (30 December 2026)

The points in `PICKED.md` are now in use: a hit is contact, body, falling low thump and tail; what rings tells the material; menu sounds are calculated; the pace of a fight has its own cues. Where this guide and `PICKED.md` differ, `PICKED.md` decides.

Since the evening of 30 December 2026 the music is made with Google Flow Music, on the owner's order; "Music that follows the game" below describes the calculated music before it. What plays where now: `Songs` in `Cues.cs`, and `Teams/sound.md`.

## A hit

A hit has three parts that begin at the same instant:

| Part | What it does | Where (*ours*) | How long (*ours*) |
|---|---|---|---|
| Attack | says "now", gives clearness | 2,000 to 8,000 Hz | under 10 ms to its peak |
| Body | says what hit what | 200 to 1,200 Hz | 60 to 150 ms |
| Tail | says how big it was | falls from bright to dark | short for small blows, up to 1.5 s for great ones |

- A strong body without an attack sounds muffled; an attack without a body sounds thin, like a toy.
- A sound that comes even a little after the picture feels loose. The strongest point lies at the start of the file, not 50 ms in.
- A deep layer is short. A long one smears quick blows into each other.
- Three to five recordings of each small sound, never the same twice in a row, with a small change of height.
- Great blows get their size from contrast: a short quiet before them does more than more loudness.

## The place of each kind of sound (*ours*)

| Kind | Its place |
|---|---|
| Lin | body 200 to 800 Hz, fire as a soft noise around 1,500 to 4,000 Hz |
| Celestia | clear tones 800 to 3,000 Hz with air above, no body |
| Lielle | thin and bright, 2,500 to 8,000 Hz, a drop of water |
| The Unquiet | dull, 150 to 1,000 Hz, no sparkle: heroes stay easy to tell apart |
| Buttons | one short tap, 1,000 to 3,000 Hz |
| Music in a fight | leaves room between 1,500 and 5,000 Hz, where blows have their attack |
| Surroundings | under everything |

## The phone

- A phone speaker gives almost nothing below roughly 200 to 500 Hz (sources differ, every phone does). A deep blow is heard there only by its overtones, so it gets some.
- We check every sound twice: as it is, for headphones, and through a rough stand-in for a small speaker.
- The two channels are folded into one on many phones. Music may lose at most 1.5 dB when folded (*ours*).

## Loudness

| What | Target |
|---|---|
| The whole game over a few minutes of play | -18 LUFS, 2 up or down; peaks at most -1 dB (what Sony asks of hand-held games) |
| Music at home (*ours*) | file at -20 LUFS |
| Music in a fight (*ours*) | file at -20 LUFS, played 3 to 6 dB lower |
| Surroundings (*ours*) | -28 LUFS and lower |

## Many sounds at once

- Six effects at most. The more important one takes the place of the less important one.
- A sound that repeats gets quieter.
- Under a great sound the small ones, the surroundings and the music step back by 4 to 6 dB (*ours*), quickly down (0.05 s) and slowly up (0.6 s).

## Music that follows the game

There are two ways, and most games mix them:

- **Layers:** several files of the same length play together, and only their loudness changes. Good for "the fight grows harder": nothing jumps.
- **Pieces in a row:** the music goes on to another piece at the next beat or bar. Good for "now it is something else": a boss, victory.

Our plan (*ours*):

| Moment | Music |
|---|---|
| Title, home and its pages | home theme, two minutes or longer, soft, with pauses in it |
| Story talk | the home theme without its melody |
| Fight | fight theme: a quiet layer always, a full layer when the round is at work |
| Giant, crushing blow | its own piece, changed over at the next bar |
| Victory, defeat | the fight music ends on the next beat, then the short phrase in the key of the theme |

One melody goes through all of it. A player who knows the home theme should find it again in the fight.

- A loop tires the ear when it is short and when its tune is loud. So: long loops, pauses, the tune not in every part.
- A loop ends on a chord that leads to its beginning. Echo that rings past the end is laid over the beginning.
- Unity: `AudioSource.PlayScheduled` with `AudioSettings.dspTime` joins pieces exactly; two sources take turns. Music is Vorbis and streamed (about 200 KB of memory for each file that plays).

**Budget (*ours*):** 8 MB of the APK for all music, two streams at once at most, three for a moment during a change.

## What the games we look up to do

Little is written down about it, and we say so rather than guess.

- **Arknights:** every track is meant to stand alone and tell a small story of its own; styles go from orchestra to electronic and ambient. For one character the composer mixed small gears and air into the beat, so the music says who she is. Idea for us: each hero's material can live in the music, as light drums and warm noise for Lin, glass and bells for Celestia, water for Lielle.
- **Epic Seven:** songs with well-known singers for events. Nothing found on how its fights are mixed.
- **Chaos Zero Nightmare:** separate music for story, lobby, event and battle; songs with rock and electronic sound. Nothing found on its effects.
- We take no sound, tune or arrangement from any of them.

## Free means we can use

| What | Licence | Used for |
|---|---|---|
| VSCO 2 Community Edition (Versilian Studios) | CC0: "you can do whatever you want with these samples" | strings, flute, horn, drums, harp |
| VCSL (Versilian Community Sample Library) | CC0, "even make commercial software", no credit needed | Steinway, harp, dan tranh, recorder, chimes, bells, frame drum |
| Sonniss GDC 2024 | free in games; not to be passed on as sound files, not for training or feeding an AI | effects, surroundings |
| Our own code | ours | chimes, deep layers, echo |
| ACE-Step 1.5, a music model for this PC | code and weights MIT; its page allows commercial use and names licensed, free and calculated training data; its authors ask to say that AI was involved | not used so far. A second way if played instruments are not enough |

**Not usable:** anything marked NC (no commercial use), and Sonatina Symphonic Orchestra, whose author says that some of its sounds have an unknown origin.

## How a sound is finished

1. Say in one line what it should feel like (`Design/sound.md`).
2. Build it: attack, body, tail.
3. `hear.py effects`: attack under 15 ms for a blow, within 2 dB of the others, no mark behind it.
4. `hear.py mask`: at least 6 dB above the music in one band.
5. A clip in `D:/AnimeArt/HeroGacha/listen/`, old then new. The owner decides.

## Sources

- Loudness of hand-held games (Sony's -18 LUFS, peaks -1 dB, as reported in February 2024; the page refused our reader, so this comes from a search summary): https://audiokinetic.com/en/mastering-a-game-with-wwise-part1
- Layers of a hit, timing: https://exputer.com/features/what-makes-combat-hits-feel-heavy-action-games/
- Layers, number of recordings, headroom: https://violetrecording.com/how-to-design-weapon-sounds/
- Bass on phones: https://blog.landr.com/make-bass-audible-phone-speakers
- Layers in music: https://www.gamedeveloper.com/game-platforms/pure-vertical-layering-for-game-music-composers-from-spyder-to-sackboy-gdc-2021-
- Pieces in a row: https://www.gamedeveloper.com/audio/horizontal-resequencing-and-dynamic-transitions-for-game-music-composers
- Loops that tire: https://world.hey.com/thome/game-101-reducing-music-fatigue-d0214e31, https://audient.com/tutorial/composing-music-video-games/
- Unity: https://docs.unity3d.com/ScriptReference/AudioSource.PlayScheduled.html, https://docs.unity3d.com/Manual/class-AudioClip.html, https://developer.android.com/games/engines/unity/unity-reduce-memory
- Arknights, Robert Wolf: https://gameworldobserver.com/2022/05/09/composer-robert-wolf-discusses-his-work-on-arknights, https://www.flickeringmyth.com/exclusive-interview-composer-robert-wolf-on-his-g-a-n-g-nomination-for-arknights-immutable/
- Epic Seven songs: https://newsroom.smilegate.com/bbs/board.php?bo_table=news&wr_id=1019 · Chaos Zero Nightmare: https://www.xportsnews.com/article/2028443
- Instruments: https://versilian-studios.com/vsco-community/, https://github.com/sgossner/VCSL · Model: https://github.com/ACE-Step/ACE-Step-1.5, https://huggingface.co/ACE-Step/Ace-Step1.5
