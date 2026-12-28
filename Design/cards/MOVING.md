# Moving cards

Owner, 28 December 2026: "card art look good now. so use my flow credit to make some good animated card art. stop when hit 100 left okay?"

One clip for each hero, made in Google Flow from her own approved card. Pictures of each clip: `Design/cards/waiting/lin-moving.jpg`, `celestia-moving.jpg`, `lielle-moving.jpg`. The owner has not seen them yet.

| Hero | Clip in Flow (project "Hero Gacha - cards") | What happens | Tries | Small flaws |
| --- | --- | --- | --- | --- |
| Lin | "Woman breathing with fire dragon", `edit/47e5643f-ad68-4b9e-9988-dceb5a946a9f` | one blink, then fire races up both forearms at 3 to 4.5 s | 1 | the fire hides one forearm for about a second |
| Celestia | "Anime character holding light", `edit/2266db94-2047-4532-813e-55dca4b890ad` | she closes her eyes as if in prayer, light bursts from the lily, rays and petals | 4 | none seen; her halo hardly turns |
| Lielle | "Woman breathing in wind", `edit/373b9395-6f23-4d9d-bb7e-8a3434b036d8` | she opens her blue eyes at 4 s, the drops hang still, then fall into the water | 1 | the little flower on the rapier's hilt is gone from about 3 to 7 s |

- Each clip: Veo 3.1 Lite, 8 seconds, 720 x 1280, 10 credits, first and last picture both her card. Six tries cost 60 credits; 190 are left, the floor is 100.
- Judged from about ten still pictures of each clip, not yet by watching the saved file.
- What did not work for Celestia: every text that said her lily opens or closes made the model fade the flower or put a new one on her staff. A short text about light that swells and settles worked.
- The clips are not saved on this PC. Flow says the download is done, but no file arrives when Claude clicks. The owner clicks once for each clip (the 720p entry); Chrome saves to `F:\`.

- When the files are there, run `D:\AnimeArt\HeroGacha\card-video\take.py`: it finds the clips and the two full-size cards by name, makes the loops and the sharp cards, and writes check pictures. Written, not tried yet.
- The small mark of the video model sits in the lower right corner of a clip. For Lin it falls outside the card; for Celestia and Lielle a faint rest stays in the corner of the loop.

- Sharper cards without the saved files are not possible (tried 29 December 2026): a screen copy gives 530 x 708 at most, the same as the copies the cards were cut from. Chrome does not make the window taller than its monitor, and the viewer of Flow does not enlarge a picture. Lin's picture: edit/cf55d3f2-e59d-421c-b44b-23f07042f790.

## From clip to game

`D:\AnimeArt\HeroGacha\card-video\make_loop.py <card.png> <clip> <folder> <name>` lines the clip up with the still card, keeps the still card where the clip is narrower, fades the end into the start and writes a loop of 720 x 1008, 24 pictures a second, without sound, 2 megabits a second at most (2 MB at most). Tried with stand-in clips made of screen pictures for Celestia and Lielle: no visible seam. Not tried with a real clip, and not for Lin.

The still for each loop is the card already in the game (`Assets/Art/<hero>/card.png`), so the change from still to moving does not jump.

## How to play it on a phone

- Only on the hero page, only one at a time, only for the hero on show. Every other place keeps the still card.
- Show the still first, start the loop when its first picture is ready, stop and release the player when the page closes, the hero changes or the game goes to the background.
- No sound track, the phone's own H.264 decoder, one picture buffer of 720 x 1008 without mipmaps.
- If the phone is in power saving or the loop does not start, the still card stays. Nothing else depends on it.
- Battery use is not measured; it has to be checked on the owner's phone.
- Lielle's clip was saved by the owner on 29 December 2026 (`F:\Untitled_Scene_12-28_17_51_56-clip-1_b1434507.mp4`). The loop is made: `D:\AnimeArt\HeroGacha\card-video\loop\lielle.mp4`, 720 x 1008, 24 pictures a second, 7.7 s, no sound; it begins and ends on her card. `F:\Woman_breathing_with_fire_dragon_7b676be7_720p.mp4` is an old clip of 27 December with Lin's old card, not the accepted one.
