# How the fire looks in the game

Owner, 28 December 2026: the in-game fire is "out of placed", and fire should wrap around a hand. Design lead's drawing; the fight lead builds it.

Picture: `fire-sheet.jpg`. Sprites: `fire-atlas.png` (1024 x 768, cells of 256, transparent). `draw.py` is the script that drew both (run in `D:/AnimeArt/HeroGacha/work/fire-design-2026-12-28`).

## The look

- Closed flame shapes with pointed, curling tips. No loose threads or slivers floating near a body.
- Flat steps of colour with a dark drawn edge, as on the dragon: edge `#80180A`, body `#E23E12`, then `#FF8616`, `#FFCE3A`, and `#FFF4AC` at the root.
- Cut out (alpha test), not blended, so it costs little. The only soft thing is the glow that is already there.
- The sprites always face the camera and stand upright.

## Atlas cells (column, row)

| Cell | What |
|---|---|
| 0,0 · 1,0 · 2,0 | the ball of flame behind a fist, three drawings |
| 0,1 · 1,1 · 2,1 | the three small licks in front of that fist, same canvas as above |
| 3,0 | ember |
| 3,1 | tall tongue (mirror it for the other side) |
| 0,2 | curled lick |
| 1,2 | the band that winds up a leg |

## Fists (and feet when they burn)

- R is half the width of the fist on screen. A fist cell is 6.4 R wide and high; the fist's centre sits in the middle across and 31 % up from the bottom.
- Back ball: put it about R farther from the camera than the fist, so the fist, forearm and arm guard cover it. Front licks: about R nearer.
- Nothing is drawn on the forearm or the arm guard.
- Three drawings in turn, 10 a second; the two fists one drawing apart.
- Size with the stacks of Rising Flame: none without stacks, 0.7 at the first, 1.0 at a third, 1.2 at all of them.
- While the hand moves fast, lean the ball up to 25 degrees away from the movement. It stays on the fist and leaves no thread behind. The fire of a strike itself stays as it is.
- This takes the place of the tongues and the thread in `Flames.Lick`.

## A burning body

This takes the place of `Alight`. H is the figure's height from the floor to the top of the head; x is measured from the middle of the body, to the right of the screen.

- **Level 1 and 2:** six curled licks round the feet, in front of them, every other one mirrored. x = -0.26, -0.18, -0.06, 0.06, 0.16, 0.26 H. Height at level 1: 0.15, 0.10, 0.07, 0.08, 0.11, 0.16 H, about a third taller by level 6.
- **Level 3 and 4:** five tall tongues behind the body as well. Root x = -0.17, 0.20, -0.08, 0.14, 0.01 H; tips at 0.43, 0.48, 0.48, 0.34, 0.34 H above the floor.
- **Level 5 and 6:** the tongues reach 0.55, 0.61, 0.61, 0.44, 0.44 H, and the band winds up one leg: centre x 0.03 H, 0.28 H above the floor, 0.44 H wide.
- Embers: as many as the level, rising from the hips.
- The face is never covered: nothing in front of the body goes above 0.4 H.
- Level 0 (stacks only): two of the licks at the feet, small.
- Cold fire of the enemies and healing fire are not part of this.
