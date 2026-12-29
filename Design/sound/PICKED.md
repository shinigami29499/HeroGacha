# Points picked for the sound redesign

Owner, 30 December 2026: "cherry pick sfx. tell re-design" and "combat, menu, game start, game pace, background... sfx". Read with `GUIDE.md`; where the two differ, the newer redesign decides and `GUIDE.md` is updated.

Sources, rewritten in our own words: [owoevan-dev/sfx-skill](https://github.com/owoevan-dev/sfx-skill) (MIT, copyright (c) 2026 sfx-skill contributors) and [Mimogu procedural-sfx](https://www.skillsdirectory.com/skills/mimogu-procedural-sfx) (no licence file found for that skill, so only general facts and numbers are taken, no text or code). Nothing is installed or downloaded.

## Building a sound

1. A hit has four parts: a short contact (2 to 20 ms), a body (50 to 400 ms), a low thump, a tail. Each part sits in its own band; the contact snaps around 1.2 to 3.5 kHz.
2. The low thump is a sine that falls in pitch: about 160 to 55 Hz for a hit, lower and longer for heavy and boss hits.
3. No bare square or saw waves. Sine or triangle with a few harmonics, filtered noise, gentle saturation. Little energy above 6 kHz.
4. What rings and how long tells the material: wood dies at once, glass longer, steel longest. A parry starts from a metal hit: bright contact and a short free ring. Ice leans glassy.
5. A recording (CC0 or public domain, noted in `ASSETS.md`) may be the base with our own low layer under it.
6. Dark magic: a low layer that flutters (about 60 Hz) sounds uneasy; keep that off friendly sounds.
7. Upward movement for start, open and reward; downward for close and fail.

## Not tiring

8. The same sound has a cooldown (hits about 80 to 100 ms), so a crowd does not become noise.
9. Repeats vary a little in pitch, length and take. Too much pitch shift changes what the sound is.
10. Big death and shatter sounds are for elites and bosses; common enemies get a soft one or none.
11. Coins and counts may climb a pentatonic step each, and start again after half a second of quiet.

## Menu and pace

12. Menu sounds start at once, are short, and sit low: a tap or hover well under a confirm.
13. The player hears the pace: start of a fight, a new wave, the boss arriving, low health, the last enemy, win and loss each have their own cue, and the music's low and full beds follow the fight.

## Level and checks by code

14. Peaks at or below -1 dBTP, 2 to 6 ms attack, the release never cut; sounds of one kind matched by their loudest 200 ms; a limiter on the sound bus.
15. Heard on a phone speaker: enough energy above 400 Hz; add a higher layer to bass-heavy sounds.
16. A script checks every file: clipping, offset, a click at the start, a tail cut off, variants that differ too much in level.
