# Moving cards

Owner, 28 December 2026: "card art look good now. so use my flow credit to make some good animated card art. stop when hit 100 left okay?"

One clip for each hero, made in Google Flow from her own approved card. Pictures of each clip: `Design/cards/waiting/lin-moving.jpg`, `celestia-moving.jpg`, `lielle-moving.jpg`. The owner has seen Lielle's and Celestia's.

| Hero | Clip in Flow (project "Hero Gacha - cards") | What happens | Tries | Small flaws |
| --- | --- | --- | --- | --- |
| Lin | "Woman and fire dragon animation", `edit/f6bc5d7c-923e-4e5a-b268-f8daf962abef` (4 seconds) | the dragon lifts and turns its head, opens and closes its jaw, its body rolls; the fire on her hands burns low | 1 new | none seen in 12 still pictures |
| Celestia | "Anime character holding light", `edit/2266db94-2047-4532-813e-55dca4b890ad` | she closes her eyes as if in prayer, light bursts from the lily, rays and petals | 4 | none seen; her halo hardly turns |
| Lielle | "Woman breathing in wind", `edit/373b9395-6f23-4d9d-bb7e-8a3434b036d8` | she opens her blue eyes at 4 s, the drops hang still, then fall into the water | 1 | the little flower on the rapier's hilt is gone from about 3 to 7 s |

- Celestia's and Lielle's clips: Veo 3.1 Lite, 8 seconds, 720 x 1280, 10 credits, first and last picture both her card. The floor is 100 credits; after Lin's new clip (12) there are 228 (read in Flow on 29 December 2026).
- Judged from about ten still pictures of each clip, not yet by watching the saved file.
- What did not work for Celestia: every text that said her lily opens or closes made the model fade the flower or put a new one on her staff. A short text about light that swells and settles worked.
- The clips are not saved on this PC. Flow says the download is done, but no file arrives when Claude clicks. The owner clicks once for each clip (the 720p entry); Chrome saves to `F:\`.

- When the files are there, run `D:\AnimeArt\HeroGacha\card-video\take.py`: it finds the clips and the two full-size cards by name, makes the loops and the sharp cards, and writes check pictures. Written, not tried yet.
- The small mark of the video model sits in the lower right corner of a clip. For Lin it falls outside the card; for Celestia and Lielle a faint rest stays in the corner of the loop.

- Sharper cards without the saved files are not possible (tried 29 December 2026): a screen copy gives 530 x 708 at most, the same as the copies the cards were cut from. Chrome does not make the window taller than its monitor, and the viewer of Flow does not enlarge a picture. Lin's picture: edit/cf55d3f2-e59d-421c-b44b-23f07042f790.

## The loops (29 December 2026)

**Lielle.** Owner: "only loop the first 2 sec". File for the game: `D:\AnimeArt\HeroGacha\card-video\lielle-loop-2s.mp4` (720 x 1008, 48 pictures, no sound, 0.4 MB; the same file is in `loop\lielle.mp4`). Only the first 64 pictures of the clip go in, blended over 16 with a soft curve, crf 20; with 8 the seam stepped more. In the script: `make_loop.py <card> <clip> <folder> lielle 64 16`. The owner said it about Lielle only: ask before cutting Lin the same way. The clip as saved: `F:\Untitled_Scene_12-28_17_51_56-clip-1_b1434507.mp4`.

- Second cut, 29 December: the clip is narrower than the card, and hair and sleeve no longer met the still edge on the right. `make_loop.py` now lets the movement of the figure die away over 240 px towards an edge where the clip ends; loose petals and drops are left alone. Same file name; the first cut is kept as `lielle-loop-2s-first-cut.mp4`. Step at the seam 2.19 of 255 (before 2.36). For a new clip, ask for a picture in which the whole card fits with room on both sides.

**Celestia.** Owner, about the clip from Flow: "i want short loop. 2-4sec is okay. / bg light -> actual holy beam not static / the flower beam too bright, soften , reduce range". So that clip is out. New: `D:\AnimeArt\HeroGacha\card-video\celestia-loop-4s.mp4` (720 x 1008, 96 pictures, 4 seconds, no sound, 0.4 MB); four times in a row for judging: `celestia-loop-4s-x4.mp4`; strip: `waiting/celestia-light-loop.jpg`. The owner has not seen it yet.

- Painted in code over her card, no credits: `D:\AnimeArt\HeroGacha\card-video\celestia-light\` (`parts.py` takes the card apart, `light.py` paints, `film.py` writes the files). Run in that folder with `D:\AnimeArt\hy3d\venv\Scripts\python.exe`.
- The still wedge is taken out of the ground. Seven shafts from one place above drift and swell out of step behind her, with dust in them; they catch hair, shoulder and staff a little. Her face is the same as on the card.
- The lily only breathes: it dims a little and comes back, at its brightest as on the card. No rays; its light stays within one and a half flower widths.
- One strand of hair, the front locks and the ribbon sway, the petals fall. No blink; the hair tips beside the lily stand still.
- The painted pictures close exactly. In the video file the picture jumped a little twice in every round, where the compression starts afresh (1.42 of 255 at the seam and 1.34 in the middle, usual 0.27). Saved again on 29 December with one full picture for the whole loop: 0.93 at the seam, nothing in the middle, same file name. `card-video\steps.py <mp4>` measures it.
- Her still card has the old wedge, so going from the card to the loop changes the light. Blend over about a third of a second, or show `celestia-loop-4s-first.png` as the still on that page.

**Celestia, again in Flow** (owner, 29 December 2026, 02:15: "use flow. fix what I asked"). The owner saved the clip at 03:11. They have accepted it. File for the game: `D:\AnimeArt\HeroGacha\card-video\loop\celestia.mp4` (720 x 1008, 82 pictures, 3.4 seconds, no sound, 0.8 MB); the still for her page is its first picture, `loop\celestia-first.png`; strip: `waiting/celestia-moving-2.jpg`. The loop painted in code (above) stays as a reserve. The owner has not seen the finished loop.

- Clip and script: `card-video\celestia-light2\` (`clip.mp4`, `loop.py 62 14`: cut from y = 62, 14 pictures blended; `celestia-x4.mp4` for judging). Step at the seam 2.54 of 255, the usual step between two pictures is 2.67: no seam to be seen.
- Real shafts of holy light drift behind her instead of the fixed wedge, with fine dust; hair and ribbon sway, petals fall, she blinks once. The lily has only a small glow. Face, staff, halo and clothes stay as on the card.
- The clip came from a new still, her card in 9:16 with those shafts, so the whole width of the card fits and nothing had to be enlarged. Faint stray stars at the lower edge of the clip and the mark of the video model fall outside the cut.
- Her still card has the old wedge of light. Use the first picture of the loop as the still on her page, or going from still to loop changes the light.
- Flow project "Hero Gacha - cards", `edit/6baf94df-fa14-41fc-9d46-1f9b025047c0`. Two tries of 12 credits; 204 left.

**Lin is stopped.** Owner, 29 December 2026: "stop the animation for lin. I think lin art card can be better". No loop, no more clips, no credits; the files stay where they are.

**Lin.** Owner, 29 December 2026, about the first clip: "shorter cut as well. more lively dragon / too must burst". So that clip (`edit/47e5643f-ad68-4b9e-9988-dceb5a946a9f`) is out. New: the 4-second clip in the table, made with Omni 1.2 Flash (the only model there with a length of 4 seconds; 12 credits), first and last picture both her card. Strip: `waiting/lin-moving.jpg`. No burst, no spark shower; fists and arms can be read in every picture looked at. The owner has not seen it yet and has to save it (720p). Then `take.py` makes the loop; the whole 4 seconds go in. `F:\Woman_breathing_with_fire_dragon_7b676be7_720p.mp4` is an old clip of 27 December with her old card; `take.py` leaves it out.

## From clip to game

`D:\AnimeArt\HeroGacha\card-video\make_loop.py <card.png> <clip> <folder> <name>` lines the clip up with the still card, keeps the still card where the clip is narrower, fades the end into the start and writes a loop of 720 x 1008, 24 pictures a second, without sound, 2 megabits a second at most (2 MB at most). Tried with stand-in clips made of screen pictures for Celestia and Lielle: no visible seam. Not tried with a real clip, and not for Lin.

The still for each loop is the card already in the game (`Assets/Art/<hero>/card.png`), so the change from still to moving does not jump (Celestia: see above).

## How to play it on a phone

- Only on the hero page, only one at a time, only for the hero on show. Every other place keeps the still card.
- Show the still first, start the loop when its first picture is ready, stop and release the player when the page closes, the hero changes or the game goes to the background.
- No sound track, the phone's own H.264 decoder, one picture buffer of 720 x 1008 without mipmaps.
- If the phone is in power saving or the loop does not start, the still card stays. Nothing else depends on it.
- Battery use is not measured; it has to be checked on the owner's phone.
