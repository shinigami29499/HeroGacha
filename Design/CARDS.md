# Moving hero cards: how much moves

Owner, 28 December 2026: "Create new animated video for 2 animated card hero. Expect same art style. Same base art, expect common rule for the ammount of motion in card, expect some wow effect".

This rule holds for every moving card, Lin, Celestia and later heroes. The numbers are in `Design/cards/card_kit.py`; a card takes them from there.

## Sizes and time

- Card: 720 x 1280. All distances below are card pixels, the largest way from rest to one side.
- 30 pictures a second. Loop 6 s (180 pictures). Entrance 3 s (90 pictures).
- A preview film is the entrance and two rounds of the loop, 15 s, no sound.

## The loop: calm

| What | How much | How often |
| --- | --- | --- |
| Never moves: hall, ground and other painted background, the lower edge of the figure, the face (except blink and the small head movement), the outline of the body | 0 | - |
| Breath: chest | 3 px | 2 in a loop |
| Head, follows the breath late | 2 px, 0.6 degrees | 1 or 2 in a loop |
| Arms, and what they hold | 0.8 degrees at the joint, 6 px at the far end | 1 or 2 in a loop |
| Loose parts: hair, braid, hems, ribbons, tassels. Fixed at the root, the tip lags | tip 16 px | 1 big swing and 1 small one in a loop |
| The hero's own element (Lin: fire and dragon; Celestia: flower, circle, halo). It moves the most | body of it 10 px; flames may flicker up to 8 times a second; a circle turns once in a loop | free within this |
| Small flying things: embers, petals, dust | at most 30 at once, at most 14 px in radius, never over the eyes or mouth | each comes and goes softly |
| Light | a glow swells by at most 15 % of its own strength | 2 in a loop |
| Blink | one in a loop; Lin at 0.35 of the loop, Celestia at 0.65 | |

## The entrance: the wow

The big effect happens once, in the entrance. Both heroes follow the same beats, so the cards feel like one set.

1. **Start** (picture 0): the still drawing, exactly. In the game it is there at once.
2. **Gather** (0.0 to 0.8 s): her power draws together at its source. The card may grow darker, slowly.
3. **Release** (0.8 to 1.6 s): the wow. Her own element, large, from her own source. A ring runs out from that source.
4. **Settle** (1.6 to 3.0 s): it falls back into the places of the loop. Picture 90 is the first picture of the loop, no jump.

- Loose parts may swing 3 times the loop amount, chest and head 2 times.
- The face is never covered for more than 0.3 s, and the hero is never hidden.
- **No flashing** (START.md, the owner reacts badly to it): the brightness of the whole card changes by at most 1 % from one picture to the next in the loop and 2 % in the entrance, and by at most 12 % over the whole film. Every light swells for at least 0.2 s and fades for at least 0.5 s. No picture-long pops.
- Light sources keep their own colour: fire stays red and gold, holy light stays white gold.

## Able to run in the game

Only what the game's card player (`Puppet.cs`, `Tools/moving.py`) can do, or can learn with a small change:

- the painted layers moved, turned, bent or waved by a net of points; their strength may change;
- small pictures (dot, ring, petal, ember, star, flame), drawn over or added as light, moved, sized and turned;
- no blur, noise or other work on single points of the card while it runs;
- at most 150 small pictures at once in the entrance, 40 in the loop;
- all layers and small pictures of one hero fit a sheet of at most 2048 x 2048.

The game plays only the loop today. The entrance needs a change of the player, after the owner's yes to the films. Video files are not an option: Windows refused to play them (START.md). Battery saver: the drawing stays still, as today.

## Background: one level of detail

Owner, 28 December 2026: "Also the background of 2 prev need to commonlize . The level of detail. Current 3rd is good prev should follow it". The third is the water assassin's card A.

This holds for every hero's main card, still or moving.

- Ground: one dark colour of the hero's element, with at most a soft lighter area behind the head. No hall, architecture, landscape, floor or smoke shapes.
- Motif: exactly one large thing behind the hero, in flat tones. It gives the light from behind. Lin: her fire dragon. Celestia: her halo. Water assassin: the full moon.
- Small things: a few of the element (embers, petals, drops), at most 30.
- What the hero holds or casts belongs to the figure, not to the background: fist flames, the flower and its circle, water.

For a moving card the ground never moves, the motif moves within the hero's element limit, and the light on the ground swells by at most 15 %.
