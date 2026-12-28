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

## The look: ground rule for every hero card

Owner, 28 December 2026: "I want above art style. Model portion, etc , new ratio as ground rule", "re background rule now will be simple art, bg color following char main theme". The picture meant is `D:/AnimeArt/HeroGacha/rapier/draft/rapier2-hush-24.png`, the water assassin. It holds for card art, still and moving, not for the 3D models.

- Shape: 5:7. The master is 1440 x 2016. A wider shape is painted on to the sides, the figure is not cut.
- Drawing: as the approved card of the new hero, Lielle (owner, 28 December 2026: "Lirlle is good", the art style must match the anime model that made her): thin clean tapered line, flat cel shading with two tones and hard edges, pale cool shadows, bright light from behind; no gloss, no soft airbrush, no painterly or 3D look. This replaces the earlier wish for shading "in middle".
- Proportions: a clearly adult woman, small head, long legs, about seven to eight heads tall, never chibi, modest.
- Framing: the figure is cut between mid-thigh and knee and is wide in the frame.
- Same scale for every hero (owner, 28 December 2026: "All portion for diff char should have same ratio with card so no one feel stand out"). Guide lines, measured from the upper edge of the card: skull top about 10 %, eyes 26 %, chin 33 %, waist 56 %, hips 69 %, lower edge at mid-thigh to knee. A leaning or crouching pose keeps the size of the head and body, not the line positions. Hair, weapons, dragon or halo may reach further. Before showing a card, lay the lines over it beside the other heroes' cards.
- Ground: simple, in the hero's theme colour. Water assassin: pale water blue. Lin: fire red. Celestia: white and gold light.
- Lin's fire (owner, 28 December 2026): "Fire should be soft, like that dragon vfx. Fire like her character. Powerful but gentl". Rounded, flowing flames, no sharp spikes, drawn with the same line and shading as the card.
- At most one motif of the hero behind her (Lin: the fire dragon, Celestia: her halo) and a few small things of the element. No hall or landscape.
- Way of making (owner, 28 December 2026): "If need to wait. Then use flow, otherwise use pc then refine it". PC busy (heavy lock held): paint in Google Flow. PC free: paint with the local model (Animagine XL 4.0), one picture at a time, then refine. Either way it must look like the approved card of the new hero (Lielle) before it is shown.

### Owner's verdicts, newest last

Every round of pictures: write here and into the Flow project's saved rule what the owner liked and disliked (owner, 28 December 2026: "Advice creating new project then refine as we go").

- Liked: Lielle, the standard. Lin's pose and face on the local draft.
- Disliked: a lower body that does not match the 3D model; glossy, soft fire laid on top of the drawing; sharp spiky fire; Celestia's flower of light; too much empty ground around Lin and Celestia; a figure scale that differs between heroes; a look that does not match the anime model; painting in old Flow projects ("Using old project might have bad result").
- Liked (28 December, later): the first Lin of the new Flow project ("Lin art is okay now").
- Celestia, after her rework: "it better if celese look a bit up". Head and gaze lifted a little.
- Lin, the pose the owner picked: "and this pose look stronger" (`D:/AnimeArt/HeroGacha/work/card-style/owner-pick-lin-pose.png`, the first Flow test, `flow-test-1`). It replaces the Lin accepted before. Brought to the common scale by zooming the whole picture, not by repainting a part ("not just the face. u can like zoom in so ratio match").
- Lin, on the three side by side (owner, 28 December 2026, evening): "lin portion need updated just saying". Measured against Lielle: her head was about a tenth smaller (skull top to chin 18 % of the card, Lielle 20 %) and sat lower. The owner's pose is now zoomed to 1.12 times more, chin at 31 % (`work/card-style/round-5-lin.png`, script `zoom-lin.py`); Google's star, which fell below the cut, is put back in its corner.
- Lin, final picture (owner, 28 December 2026, later the same evening): "i think this is is final for lin but need posture update like the 1 i just gave." Read by the coordinator as: the saved picture `work/card-style/lin-final-owner-2026-12-28.webp` (upright guard, fist by the chin) is Lin, and her card takes its posture. It replaces the lunge. Cut to 5:7 at Lielle's head size, around the knees (`work/card-style/round-6-lin.png`, script `final-lin.py`); the sparkle mark, which fell just below the cut, is put back in the corner.
- Celestia, the card with a face painted again on this PC (owner, 28 December 2026: "celestia is what the fuck bro?"). Never paste a repainted face or part onto a card: the whole figure is drawn as one picture. Her new card (`work/card-style/round-7-celestia.png`, script `final-celestia.py`) is one drawing from Google Flow (Nano Banana 3, style from Lielle's card, 0 credits), painted on above so the halo is whole. A plain edit did not move her; choosing a taller shape and asking to paint on above did. Not yet judged by the owner, not yet in the game.
- In the game (28 December): Lin's final card and Lielle's approved card are the game's still cards (`Assets/Art/lin/card.png`, `Assets/Art/lielle/card.png`; cuts in `Tools/cards.py`). Celestia keeps her old one until the owner decides about her look.
- Lielle is the basic standard for how cards are drawn (line, colour, shading, finish, framing), never for a face (owner, 28 December 2026: "set lilly art as basic standard", then "no . long face an like same feature with lielle is bad"). Heroes are told apart by the face alone.
- Lin, hands and chin (owner, 28 December 2026: "for lin use this pos (hand placement) but use 2nd image art", and a minor chin fix like Lielle's). Drawn in Google Flow from the final picture: both fists low and out, fire on both; then three small fixes (lower fist, chin, far elbow). `work/card-style/round-8-lin.png`, script `final-lin-8.py`; waiting in `Design/cards/waiting/lin.jpg`. Lesson: check that each arm can be followed from shoulder to fist; a fist that moved can leave the forearm floating.
- Celestia looks up (owner, 28 December 2026: "celes tia is represnet of hope. she should look up in her pose card"). A first try that reused the old drawing as reference barely lifted her head; saying "do not keep the head angle of image 2; seen from slightly below, head tipped far back" did it. `work/card-style/round-9-celestia.png`, script `final-celestia-9.py`; waiting in `Design/cards/waiting/celestia.jpg`. It replaces round-7.
- Lin's fire (owner, 28 December 2026: "bad fire. like fire should wrap around hand both"): the same ball of flame round each fist, nothing on the forearms or the arm guards. `work/card-style/round-10-lin.png`, script `final-lin-10.py`; waiting in `Design/cards/waiting/lin.jpg`. It replaces round-8.
- Celestia's face (coordinator, 28 December 2026): a dark stroke hung under the far eye and she had no nose. Every redraw in Flow kept the stroke, so it was painted out and the nose tip drawn by hand (`work/card-style/face-celestia-13.py`); nothing else changed. `work/card-style/round-13-celestia.png`, waiting in `Design/cards/waiting/celestia.jpg`. It replaces round-9.
- Lin's fists burn (owner, 28 December 2026: "like the fire cover the hand . like firestorm in fantasic 4 sth like that"): the hand itself is alight, yellow-white on the knuckles to orange at the edges, flames rising from it, no ball drawn round an ordinary hand. Only that way of burning, nothing of the character. `work/card-style/round-14-lin.png`, script `final-lin-14.py`; waiting in `Design/cards/waiting/lin.jpg`. It replaces round-10.
- Owner, 28 December 2026: the fist fire should span wider, with small swirls of flame round her arm up to near the elbow. Round 15 has that (`D:\AnimeArt\HeroGacha\work\card-style\round-15-lin.png`, `Design/cards/waiting/lin.jpg`); the arm and arm guard stay readable. The owner sees it before it goes into the game.
- Celestia's face again (owner, 28 December 2026: "celestia face look a lil out of art. posture is good"). Flow redrew it without blush, with flatter eyes and a closed smile, but copied the stray stroke from its source every time (region edit, whole edit, redraw). Finished by hand: stroke out, nose, one hard-edged shadow down the far cheek as on Lielle, chin a little more pointed (`work/card-style/face-celestia-19.py`). `work/card-style/round-19-celestia.png`, waiting in `Design/cards/waiting/celestia.jpg`. It replaces round-13.
- Celestia, a face of her own (owner, 28 December 2026, on round 19: "no . long face an like same feature with lielle is bad"). Shorter and rounder, eyes a quarter larger with a bright light in each, a small open smile. Google Flow was at its usage limit, so round 19 was reshaped on this PC with a smooth warp and the mouth and eye lights drawn by script (`work/card-style/face-celestia-20.py`, `round-20-celestia.png`, waiting in `Design/cards/waiting/celestia.jpg`). Not yet seen by the owner.
- Lin's card approved (owner, 28 December 2026: "lin good"): `work/card-style/round-15-lin.png` is `Assets/Art/lin/card.png`. Her skill pictures, face pictures and dragon layer are made from it. Celestia is reworked (same message: "celes rework"): no more patching by hand, two or three versions to pick from.
- Celestia reworked (28 December 2026). Flow's Nano Banana 3 was at its usage limit; the owner allowed Nano Banana 2.1 for this redraw only (relayed by the coordinator: "Yes, try 2.1"). Drawn as whole new pictures from her earlier picture with her own face, 0 credits. Three versions to pick from in `Design/cards/waiting/celestia-three.jpg`: A lily at the waist (nearest to the posture the owner liked), B lily low at her side with a finer halo, C lily raised.
- Celestia's card B picked (owner, 28 December 2026: "b is good. ship"). It is `Assets/Art/celeste/card.png`; her old moving card is removed until a new loop is painted.

The sizes and measures above this section were written for 720 x 1280. When the card videos are taken up again, the moving card is 720 x 1008 and `card_kit.py` changes with it.
