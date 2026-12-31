# Design team (lead note)

**Skill art moves to one Flow project (owner, 31 December 2026); nothing is painted on the PC any more:** `Design/cards/SKILL-ART.md`, with the twelve pictures waiting for Tansy, Reinhart and Suyin. Stopped for the account switch (31 December 2026); nothing in the game has changed. What is left:

1. Make the project "Hero Gacha - Skill art" on flow.google.com and draw the twelve squares (Flow must show "0 credits"), then import with `Tools/cards.py` for Tansy, Reinhart and Suyin only, check, and put the project link here and in `SKILL-ART.md`.
2. Face moods for Tansy, Reinhart, Suyin and Lielle in the same project, keeping the likeness (`Assets/UI/Resources/Cards/<hero>/face-<mood>.png` at 1024, `faces.png` at 1536x512).

`orca tab create` reported a timeout but did open tabs: check `orca tab list` first; flow.google.com tabs are already open in the HeroGacha workspace.

**Cards judged against the owner's Lin and Lielle (30 December 2026).** Celestia, Nashira and Evamor hold up (Evamor's white sister is very pale, by design). Isveig and Severine fall short: stiff, straight poses and less life; Isveig is also plainer. A local repaint beside Lielle was tried (`Design/cards/waiting/lift-isveig.jpg`, `lift-severine.jpg`, first picture is the current card): **not taken over**, it keeps the stiff pose and changes design (Isveig loses her tail, horn and eye colour change; Severine turns grey and flat). Nothing in the game changed for them. A real lift needs a new pose: Google Flow from the current card, or a card drawn by the owner.

**Lielle's new card is in (30 December 2026)**, cut like Lin's (`make_card.py` beside the owner's files), on a plain blue ground. Her painted skill squares stay. The two owner cards are now the bar. Not seen in Unity. **Next:** grade Lielle's model against `card.webp` and `sheet.webp` when the Model lead reports.

**Lin's newer card is in (31 December 2026)**, the same drawing with softer shading, at the same place on her crimson ground (`make_card.py` and `make_faces.py` in `work/lin-owner-2026-12-31/`). The corner star is cut away; skill squares stay. Every face mood is one crop of the card until the moods are painted. `stand.png` is unchanged.

**Lielle's newest card (`card-3.webp`) is in (31 December 2026)**, the owner's new art style, put in like Celestia's (`make_card.py` and `make_faces.py` in `work/lielle-owner-2026-12-31/`), on her blue ground. The corner star is cut away; skill squares stay. Every face mood is the same closed-eye smile until the moods are painted. `Cards/lielle/stand.png` (story scenes, hero page) still shows the old painting: the new drawing ends at the thighs. **Next:** paint her moods and a standing figure to match.

**Celestia's new card is in (31 December 2026)**, cut like Lin's (`make_card.py` beside the owner's files), on a plain warm gold ground, head on the same mark. The star in the corner is cut away. Her skill squares stay. The old `Cards/celeste/still.png` (first picture of the removed loop) is gone and the card page shows `portrait` for her too. Her face pictures (`Cards/celeste/face-*.png`, `faces.png`) are one crop of the new card (`make_faces.py`), so every mood shows the same calm smile. **Next:** paint her glad and worried faces to match.

**Lin's new card is in (30 December 2026).** The owner's `card.webp`, not repainted, on a plain deep red ground, head on the same mark as before (`make_card.py` beside the owner's files). The grey crumbs of its removed ground and the star in the corner are cut away. The four skill squares keep their pictures. The expression faces (`face-*.png`) are unchanged. Not seen in Unity. **Next:** grade Lin's model against `card.webp` and `sheet.webp` when the Model lead reports.

**Third grade of the Kiln Brute, `claude/model-captain-2` `0a8aa164`: PASS. Quality 7 of 10, likeness 6 of 10.** The plates have ragged rims with single scales and the teeth sit in the mouth. In the battle camera it reads at once as a hunched demon. Still smoother than the concept on legs and back: does not block. Blender renders only; look once in Unity (`Design/models/kilnbrute-grade.jpg`). With the captain's pass in `43897c00`, both new foes may be merged.

**Second grade, `claude/model-captain-2` `43897c00`: the captain passes, the Kiln Brute fails.** Blender renders only, not Unity. Pictures: `Design/models/highcaptain-grade.jpg`, `kilnbrute-grade.jpg`.

**Captain: PASS. Quality 7 of 10, likeness 7 of 10.** All four faults are fixed. His face stays flatter than a hero's, which suits a mini boss. Look once in Unity.

**Kiln Brute: FAIL, close. Quality 6 of 10, likeness 6 of 10.** Head, chest mass, fist and hunch in the fight stance are fixed; keep them. Left:
1. The plates on the hump's back, the thigh and the shins are flat patches with straight edges and read as stickers. Ragged outlines that follow the muscle, breaking into single scales at the rim, as on the concept.
2. The lower teeth are pegs standing on the chin. Seat them inside the mouth behind the lip.

**Main menu art (30 December 2026), `Assets/Art/menu/`, for the Interface lead.** `menu-bg.png` 2592 x 1080: anchor it right and let the left be cut, so the column stays on 16:9; phone fits with about 5% cut. `icon-*.png` 256 px white signs on `icon-ring.png`, gold `icon-ring-chosen.png` for the chosen one. `banner-hero.png` 640 x 240, its right half left empty for words. Not seen in Unity.

**Grade of the captain and Kiln Brute, `claude/model-captain-2` `d9adabd0`: both fail.** Judged in Blender renders only (Model team's pictures, not Unity). Side by side with concept, head and back: `Design/models/highcaptain-grade.jpg`, `kilnbrute-grade.jpg`. A visible flaw blocks the yes. Replaces the two refusals of `4dfb9ba6`.

**Captain: FAIL, close. Quality 7 of 10, likeness to the concept 7 of 10.** He reads as a grown man and a captain, above a soldier and below a hero. Halberd, great shoulder and cape on his left, crescent over the wave: all right, keep. Faults:
1. Two pairs of eyebrows: a grey pair above a black pair. One pair.
2. Hair is separate tubes over a flat grey cap, with a skin wedge between them; from above and behind it looks like a comb or claws. Close the mass, fewer and broader swept locks.
3. Ragged, wavy seams where armour parts cut into each other: bottom of the breastplate, great shoulder, knees. One clean edge each.
4. A plain white band across both thighs reads as a gap or underwear. Make it armour or dark cloth.

**Kiln Brute: FAIL. Quality 5 of 10, likeness to the concept 5 of 10.** Clearly a demon monster now, with horns, fangs, scales, claws and a great right arm. Faults:
1. Head: teeth are flat triangles lying over the lips, chin and lip are loose blobs, eyes are thin broken shards, a dark hole sits in the neck beside the jaw. Make one snout with the teeth inside the mouth and two solid glowing eyes.
2. Scales are equal hexagon coins floating in rows. Make large plates of mixed size that lie on the body, one belly and chest mass as on the concept.
3. Great arm: a shapeless lump with ring seams. In the game view it hides the legs and reads as a sack or pot. Give it a clear forearm, wrist and knuckled fist.
4. Stands upright and narrow. Hunch him, much wider shoulders and chest, shorter thicker lower legs.
5. Painted lines on back, arms and legs are thin black jags that read as cracks or tears. Use soft muscle shade, or orange seams as the design says.

**Now (30 December 2026, Claude Design lead, branch `claude/design-captain`).** The silver mini boss and the demon (Kiln Brute) are drawn: `Design/CAPTAIN-AND-DEMON.md`, pictures in `Design/enemies/`, full size `D:/AnimeArt/HeroGacha/enemies/{captain,brute}/`. Painted on this PC (Animagine); the sheets are drawn by `Design/enemies/*_sheet.py`. Next: the Story lead names the captain; the Model and Fight leads build.

**Lin's face outline (`claude/lin-line` 7d00ef10): accepted.** With it the whole of Lin's new look is a yes: quality 7 of 10, likeness to the card 7 of 10. The tiny tooth low on each jaw side shows only very large and does not block. Seen in Blender only: look once in Unity before it ships.

**Models of the two new foes (`claude/model-captain` 4dfb9ba6): both refused.** Judged against the soldiers and heroes in the game. My brute sheet was too flat and the model followed it; **the concept now wins for the brute's shape and detail.**

**Captain: quality 6 of 10, likeness 6 of 10.** Above a soldier, below a hero. Outline, halberd, one great shoulder and the colours are right. Fix:
1. Face: painted eyes, brows and mouth at the heroes' level; no open dark mouth blob. Stern.
2. Crest: a **crescent** moon over the wave (breast and cape). Now a full disc.
3. Armour: layered plates on the great shoulder, knees and forearms, gold edges on breastplate and tassets. Legs are plain tubes, the waist cloth a flat plank.
4. Dark gaps at shoulders and elbows closed.
5. Hair: swept locks with points, not a ribbed cap.
6. Cape wider, with a clasp and folds; halberd head larger, with gold and a bigger blue stone.

**Kiln Brute: quality 3 of 10, likeness 2 of 10.** Fix:
1. Rounded muscle forms (chest, shoulders, forearms, thighs), no faceted ball for a torso. Hunched, with a neck and a clear waist.
2. The orange **scale plates**: shoulder ridge with spikes, chest and belly, one forearm, knees. Large scales, painted shade.
3. Remove the stray orange rods and zigzag pieces that stick out. Cracks are painted into the skin, not raised bars.
4. Head: brow, snout, toothed glowing mouth, curved horns. Now a box with three dashes.
5. The great arm much bigger and longer, reaching near the floor, with a real fist; feet with three orange claws.

**Check both:** `look.jpg` and `brute.jpg` show the great shoulder and great arm on the other side from `lineup.png` and the beside pictures. Right is: captain's great shoulder and cape on **his left**, brute's great arm on **its right**. Make sure the exported model in the game has it so.

**Lin's hair (`claude/lin-hair` 3bf15368): the hair is accepted, the face outline is not yet.** Quality 7 of 10, likeness to the card 7 of 10. The temple locks frame the face; change nothing more in the hair. The one thing that blocks a full yes: small ragged notches in the face outline low on the jaw by both ears (`face.png`), and a broken, speckled outline at the chin and mouth in profile (`side.png`). One smooth line. The temple lock close behind the eye in profile is fine.

**Lin's hair (`claude/lin-hair` 1ca00767): refused, one flaw left that blocks.** Hair quality 6 of 10, likeness to the card 6 of 10. Better than 0fdf39b5: both eyes clear at close range, locks at different heights with single points, profile shows eye and jaw. The far eye hidden at the battle camera is accepted: it is the head's turn, not the hair. Blocks:
1. The face outline is ragged and stair-stepped from both temples to the jaw, beside the front hair (`face.png`). One smooth line.
2. With the side locks moved back, the temples are bare and the face reads as a tall square. Bring one thin lock down each temple to the cheek, as on the card, clear of the eyes.
Not blocking, for later: more volume and curve in the locks, more thin ones.

**Lin, third grade (`claude/lin-look-2` 0fdf39b5): refused, on the hair.** Quality 6 of 10, likeness to the card 7 of 10. Face, forehead shade, mouth and braid are right: leave them. **In the game it is clearly better than the Lin of 1.35** (gold on the chest, dark stockings, firm outline, braid that reads), judged against `work/lin-look/old/pics` since 1.35 has neither the new bones nor the new look; only the face is no better there, because of the first point. Fix:
1. Battle camera (`new/pics/stand-game.png`): the fringe covers the whole far eye. Both eyes show.
2. Hair: broad flat strips of one width, hanging from one point, with blunt jagged ends. Make 3 sizes of lock (broad, middle, a few thin), starting at different heights, curving out and back like the card, each ending in one clean point. No small teeth at the ends.
3. Profile (`side.png`): sweep the side locks behind the cheek, so the eye and jaw line show.

**Lin, second grade (`claude/lin-look-2` 41a2cc4d): not accepted yet, but close.** Quality 6 of 10, likeness to the card 7 of 10. Fixed and to keep: the eyes are clear of shade, the braid is thin and shows the chest and belts, the gold is one ornament, neck and thighs are warm, the hair has locks. Fix, most visible first:
1. Game view (`new/pics/face-game.png`): the mouth breaks into hatched stripes, and the far eye's line breaks up. One clean mouth line from every angle.
2. Ragged, stair-stepped outline down both cheeks and jaw (`face.png`): white and dark teeth where the face meets the side hair. One smooth line.
3. Hair from the side and above (`side.png`, `face-game.png`): a smooth cap cut into equal flat slabs that all start at one point, with the face hidden in profile. Lift the crown a little, start the locks at different heights, sweep the side locks back behind the cheek so the profile shows the eye, and make the tips rounder and uneven.
4. Forehead shade: the three long spikes become shorter and blunter.
5. Move the braid over her left shoulder, as on the card. The card wins over the painted target.
Seen in Blender only; look again in Unity before it ships.

**Lin's new look (`claude/lin-look` 20f03b07, picture `D:/AnimeArt/HeroGacha/work/lin-look/lin-before-after-target.jpg`): not accepted.** Quality 4 of 10, likeness to the card 6 of 10. Better than before: the dark outline, narrower eyes, parted forehead, highlight band in the hair, ears no longer stick out. Keep those. Fix, most visible first:
1. Forehead shade: the pale pink zigzag blotches go. One shade only, a soft-toned but hard-edged band that follows the hairline, at most a fifth of the forehead, a few large clean points, warm skin shade and not pink.
2. No shade patch at or under the eye on her right side (the viewer's left). Nothing crosses an eye.
3. Braid: about half as thick, over one shoulder and lying to the side of the chest, ending at the waist at the latest. The collar, the gold on the chest and the belts must show from the front.
4. Jagged, stair-stepped shade edges (forehead edge, hair, braid, thighs) become clean lines.
5. Neck and thigh shade is purple; make it the same warm skin shade as the face.
6. Hair hangs as two straight curtains. Give it the card's volume and a few loose, swept locks, without the old thin spikes.
7. Gold on the chest reads as loose "C" shapes; make it one connected ornament as on the card.
Unchanged from before: round U jaw, neck visible, small nose mark without a wedge.

**Lin's model face with 390 bones (`claude/model-bones` 9d0cd5ce): not accepted.** The owner says it looks the same, and it does: the bones change nothing at rest. Against her card: quality 5 of 10, likeness 6 of 10. Target picture, painted over the model's own renders so it has the same angle: `Design/enemies/lin-face-target.jpg` (left the model, middle mild, **right the target**; files in `D:/AnimeArt/HeroGacha/lin/face-target-2026-12-30/`). What a clearly better Lin needs, most visible first:
1. Hard-edged cel shade: under the bangs on the forehead, under the chin on the neck, one side of the hair locks, under the belts and coat. Today she is almost flat light. This is most of the difference and is shader or painted shade, not bones.
2. A dark outline that holds at game distance: jaw, hair locks, arms, clothes.
3. Eyes narrower, the upper lid flatter and cutting the top of the iris, top half of the iris darker.
4. Hair in a few big locks with a highlight band and a parted forehead, a thick braid over the shoulder that shows from the front. Not thin single-colour strips.
5. Arms with a little muscle shape (shoulder, forearm), hands with separate fingers.
6. Clothes with larger, sharper gold trim and buckles; fewer flat brown rings on forearms and thighs.
7. Flaws to remove: pink smudges on the forehead (new in this version), pink lines along the jaw, ears as flat triangles sticking out.
Keep the owner's three corrections of 30 December: round U-shaped jaw (**the target's chin is too pointed; do not copy that**), neck visible, small simple nose mark without a wedge.

**Now (30 December 2026, Claude Design lead).** Card pictures of Severine, Nashira and Isveig are in the game code on `claude/hero-cards-in-game` (main plus the 1.32 batch): `art` in `Kit.cs`, entries in `Tools/cards.py`, pictures in `Assets/Art` and `Assets/UI/Resources/Cards`. Not seen in Unity. They have no painted skill squares yet: the fight shows pieces of the card, the hero page the old pictures. Next: Celestia with less cloth, Lin face sheet, items and draw backdrop.

**Held by:** Claude Design lead, branch `claude/bold-bhaskara-504148`, folder `.claude/worktrees/motion-lead-0f59e7`, under the coordinator `local_1269bfa5-8fc0-4a4b-aac2-a014d2d3417f`, since 30 December 2026. The older "Held by" lines below are history.

**Batch (30 December):** Evamor's card, Celestia's card with much less cloth, then the six item pictures and the place behind the draw. Nothing for 1.30. Nano Banana 3 did not work on 30 December ("API key not valid"), so cards are painted on this PC.

**Owner on Lin's model face, 30 December** (`D:/AnimeArt/HeroGacha/work/lin-model/face-2026-12-30/owner-correction.webp`, red is wrong, green is wanted): 1 a round, smooth U-shaped jaw, not a pointed V; 2 the chin higher, so the neck shows between chin and collar; 3 a small simple nose mark, no shaded wedge from the battle camera. Beats the Design lead's earlier ruling of a pointed chin.

**Owner, 30 December, to the Design lead:** "let vemor to carry and double blade fit assasin type". Read as: Evamor carries the bow and the double blades, and the blades are of an assassin's kind (short, curved, one in reverse grip), not long swords. Model, Motion and VFX need to know.

**Owner, 30 December, later:** "veramore. remind black -> double blade. white bow. mask only black . white a spirit smoke human like b2 black". Read as: the black-haired sister carries the double blades and is the only one masked; the white sister holds the bow and is a human-shaped smoke spirit behind her. Replaces "Read as" above: the two do not share the weapons.

**Held by:** Claude session "Hero Gacha Design lead" (`local_d49bb8ef-437d-427a-9436-388134321514`), branch `claude/design-lead-5-d3b089`, folder `.claude/worktrees/design-lead-5-d3b089`, under the coordinator `local_a4b52b19-3a37-4872-af5c-d1177acc397a`, since 29 December 2026, 21:40. Taken over from the Copilot Design lead (`hand4-fsocp-design-lead-art-compress`). The older "Held by" lines below are history.

**Now (29 December 2026, 22:00, Claude Design lead).** `main` is merged into this branch and the branch is pushed; READY sent to the release lead.
- Not in `main` before this branch: the painted skill squares, the story talk faces, Evamor's portrait, fight sheet and sisters' pictures from her new card, and the mipmaps-off setting of the five hero pictures. Looked at as files, large and beside each other; nothing seen in Unity.
- To check after the build: `contents.txt` lists `Cards/{lin,celeste,lielle,evamor}/portrait` and `celeste/still` at about 1570 KB each; a hero page at 2000 x 923 is not stretched. Evamor's squares show only with the pages of the Interface lead (`SpiritTile`).
- Open: six item pictures and the place behind the draw (`cards-xl/jobs/items1.json`, `place1.json`, `block3.sh items`) need a turn on the graphics card. Evamor's card is drawn flatter than the other three ("level of detail in art need to match"): to be improved.
- Release lead booked `8b31dcbf` for the group after the Interface turn, and a graphics-card turn after the queue (`block3.sh items`). Evamor's card goes into the same turn, painted on this PC (coordinator: Flow in Chrome, else local). Chrome was not tried: a picture from Flow reaches the game only as a downloaded file, a download needs the owner's own yes, and saving through Chrome has failed every time before.
- Owner: "staff need fix to match model. also model need fix to match this card art" (Celestia). Her card's staff is painted over with the model's (bronze ring, pale crystal, brown shaft; Design/cards/paint/celeste_staff.py, before and after Design/cards/waiting/celestia-staff.jpg). The Model lead brings the body to the card; design judges the look.
- Then the owner: "maybe move the halo b2 her into the staff. she is a human after all". Done on the card, her small faces and the fight sheet: no halo behind her; her staff head is the halo (ring with thorns, two open arcs, in its pale gold). Script Design/cards/paint/celeste_staff.py. The Model lead moves the halo on the body; the VFX lead is asked about the barrier halo of Holy.cs.

**Handover, 29 December 2026, evening (Copilot Design lead, branch `hand4-fsocp-design-lead-art-compress`, no merge, no push).**
- **APK size:** the five hero pictures `Cards/{lin,celeste,lielle,evamor}/portrait.png` and `celeste/still.png` (1336 x 1872) were stored raw, 13025.5 KB each (`contents.txt`). They already asked for ASTC 5x5 on Android, but Unity keeps a picture raw when it has mipmaps and its sides are not powers of two (the same fault as `court.png` and `home.png`, fixed in `3ef015cc`). The first try, `80400d3b` (`nPOTScale: 2`), stretched the art in the game: `HudBook.cs:22` takes the shape from the texture size. `23be6bb8` undoes it and turns mipmaps off instead; the size stays 1336 x 1872 and the PNGs are untouched. Expected: about 1570 KB each instead of 13025.5 KB. **Not proven yet:** Unity was held by another lead. To check in a Unity turn: the Android format of `lin/portrait` (ASTC 5x5, 1336 x 1872); after a build, `Build/contents.txt` lists the five at about 1570 KB; a screenshot of a hero page at 2000 x 923, not stretched and without shimmer at the edges.
- **Lielle's sad face:** painted on this PC with Animagine XL 4.0 (`cards-xl/jobs/lielle-sad2.json`, `paint_part.py`, much 0.45, seed 7), starting from her soft face, because the angry face kept the angry brows. Saved as `faces-talk/lielle-sad.png` and cut to `Cards/lielle/face-sad.png` (`383006b3`).
- **Skill squares, painted, no bodies or feet:** Lin (b), Celestia (b), Lielle (a), Evamor eva1 (b), eva2 (b), wolf (b), angel (b), "more" kept. Chosen to avoid the grey sparkle mark where possible; it remains small in `call`, `twinsoul`, `far`, `aim`. In the game folders: `Assets/UI/Resources/Cards/<hero>/skill0..3.png` and Evamor's keys. Sheet: `D:/AnimeArt/HeroGacha/cards-xl/painted/sheet.jpg`, sets `cards-xl/cuts/set-*.jpg`.
- **Evamor:** portrait, fight sheet, `eva.png`, `mor.png` and faces cut from her new card by `cards-xl/evamor_set.py`.
- **Celestia soft face:** `face-soft.png` cut from `talk-celeste_soft-a`.
- **Open:** the files `flow-full/talk-lielle_sad-*` show Lin and must not be used. Lielle surprised, soft, angry and Lin sad, surprised are already in the game folders. The Interface lead's other big raw pictures (`ground.png`, `faces.png`, `page.png`, `Arena.asset`) are not mine.

**Now (29 December 2026, 17:55): the second design of Evamor, all skill squares again, faces for the story talk.** The orders, newest first:

1. **Faces for the story talk** (owner: "Throw in the face card better, u csn create diff emotion if needd"): `Assets/UI/Resources/Cards/<hero>/face-<mood>.png`, 1024. The list is the Story lead's (`Design/story/STORYMODE.md`, "The faces"). Nine are cut from the fine pictures (`D:/AnimeArt/HeroGacha/faces-talk/`); seven are new: Lielle angry, sad, soft, surprised (without the finger at her lips), Lin sad and surprised, Celestia soft.
2. **No wolf and no angel in anything a player sees as a picture** (owner): always the two sisters.
3. **All skill squares again** (owner: "look like a bad child drawing"): the flat signs of 1ad4974c do not ship. New ones are painted, four in one picture: `RULE.md`, point 9; prompts `paint/icons_prompts.py`. Lin, Celestia, Lielle and 19 for Evamor.
4. **No standing figures** (owner: "I only need the art to fit the frame"): the one of Evamor is out again. `main` still loads those of Lin, Celestia and Lielle in the story talk and the chapters; they go when the pages of the Interface lead no longer do.
5. **Evamor's second design:** `Design/cards/TWINS.md`, first block. The card stays with new weapons and clothes; body sheets of Eva and Mor, then angel, then wolf, for the Model lead.

**Handover, 29 December 2026, 19:15, pictures saved after that** (owner: "time to swap to claude. wrap ur work all now"). Branch `claude/design-lead-4`, everything pushed; the newest commit is the one that holds this note. No job of mine runs, I hold no lock. The branch is safe to merge again: the flat squares the owner refused are out, `main`'s versions stand in their place.

*Done and pushed, not in the game:*
- 14 faces for the story talk (`9331d732`, `9dfb94c3`); the Interface lead has taken the first nine and knows of the other five.
- Evamor's new card, `Assets/Art/evamor/card.png`, on the mark. **Her portrait, fight sheet and small faces are not cut from it yet:** `Tools/evamor_art.py` needs the squares `call.png` and `veil.png` first. Until then the game shows the old card.
- Body sheets of Eva and Mor, with the Model lead: `D:/AnimeArt/HeroGacha/twins/sheet-second-2026-12-29/`.
- `TWINS.md` (second design), `RULE.md` points 9 to 11, `Tools/talk_faces.py`, `Tools/evamor_signs.py`, `Tools/evamor_art.py`. Nothing of this was looked at in Unity.

*Half done: drawn and saved, not cut yet.* Every finished picture of the Flow project "Hero Gacha - cards" that is still needed now lies in **`D:/AnimeArt/HeroGacha/flow-full/`**; none is only in Flow any more. All were opened and compared with their names: `flow-full/check-2026-12-29.jpg` shows them side by side. `-a` and `-b` are two versions of the same picture:
- Painted squares, four in one picture, 2048 x 2048: `ic-lin`, `ic-celestia`, `ic-lielle`, and for Evamor `ic-eva1`, `ic-eva2`, `ic-wolf`, `ic-angel`, `ic-more`. Only `ic-more-a.png` is cut (`star`, `fang`, `steady`, `aim` in `cards-xl/painted/`).
- Faces, 1024 x 1024: `talk-celeste_soft`, `talk-lielle_surprised` (its `-b` is the one in use).
- Sheets for the Model lead, 2752 x 1536: `ev2-angel`, `ev2-wolf`. The second version of the card, 1536 x 2752: `ev2-card2-b.png`.
- Lielle's sad face has to be **drawn again** (prompt `p-f-lielle_sad.txt`, picture `ref/talk-lielle.png`): the first try was drawn over Lin's picture. The files called `talk-lielle_sad-*.png` show Lin.

*Next steps, in this order:*
1. Choose between `-a` and `-b` of each picture, and cut Celestia's soft face with `Tools/talk_faces.py`.
2. `cards-xl/squares.py <set> <picture>` for each set, then `squares.py sheet`, and look at them large and at 90 points.
3. `cards-xl/hero_set.py lin`, `celeste`, `lielle`, then `evamor_set.py`; look at `cuts/set-*.jpg`; commit.
4. Tell the release lead (takes nothing from this branch before that word), the Interface lead (the names of Evamor's squares are agreed: the keys in `Tools/evamor_signs.py`), the Model, Motion and VFX leads (angel and wolf), the main session.

*What only I know:*
- Flow: 0 credits for each still picture, with Nano Banana 2.1, because 3 has reached its usage limit. `flow.py` in `D:/AnimeArt/HeroGacha/cards-redraw-2026-12-29/` draws, lists and saves, and starts only when Flow itself shows 0 credits. It works through **Orca's own browser**, where the owner is signed in and where files can be saved; in Chrome the downloads never arrived. Without Orca this step needs another way in, or the owner saves the pictures by hand.
- In a narrow browser panel Flow hides "Download media" inside "More options"; that is why saving failed after the restart of Orca at 19:06. `flow.py` now looks in both places. Saving cost nothing: the balance was 204 before and after.
- Do not run `save-loop.sh`: at its end it draws Lielle's sad face.
- If a wrong picture hangs on a prompt, the result shows it: compare each result with what was asked.
- The recipe that worked for new moods and for the new card: give the finished picture and say "Redraw this exact picture ... Change ONLY ...". Hair, clothes and place stay the same, and no pass on the graphics card is needed.
- Four squares in one picture share one light; that is why the sets look like sets.

**Later:** six item pictures (`items1.json`, into `D:/AnimeArt/HeroGacha/items/`) and the place behind the draw (`place1.json`, 2048 x 944, `place_in.py`) for the Interface lead; Nashira's squares and faces; new moving cards; places sharper than 2048.

Held by: Orca session "Design lead", `orca_session_id:3afc05f5-9ee3-4bb2-b323-b7454c4fa794`, branch `claude/design-lead-4`, folder `E:/Project/HeroGacha/.claude/worktrees/design-lead-4`, under the main session `orca_session_id:7f390958-ba90-45a5-b8f7-7ea4dad754b5`, since 29 December 2026, 08:40, from the Claude app session on `claude/design-lead-3-396d51`.

Lead: Design team lead. Area: card and character art, 3D models, their moves and cloth. Write Celestia in prose; file, folder, session and code names stay. Picking up: read this, WORKING.md (Teams, designer) and `D:/AnimeArt/HeroGacha/README.md`. Fight lead: `local_f7fcbbfb-7911-4f4e-953b-feddba4bcc00`; interface lead: `local_e412d9c7-48c9-4f76-b998-13e12002f268`.

## Open tasks

28 December 2026, evening. Orders from the coordinator: take open picks, show them, ask only about money, sign-ins, downloads, deletion, messages, a new class and the story.

| Task | Where | Status | Next step |
| --- | --- | --- | --- |
| **New cards of Evamor and Nashira** (owner, 29 December 2026, on all five side by side: "Now u see evamore and nashira need update right?") | `Design/cards/waiting/card-evamor.png`, `card-nashira.png`, `all-five-cards.jpg`; originals 896 x 1200, prompts, `ob.sh` and `card.py` in `D:\AnimeArt\HeroGacha\cards-redraw-2026-12-29\` | done, both by Nano Banana 2.1 at 0 credits (Nano Banana 3: "You've reached your usage limit"); nothing in the game is replaced | the owner judges; then faces and skill pictures of both from these cards |
| Lin's and Lielle's still cards | `Assets/Art/lin/card.png`, `Assets/Art/lielle/card.png`, cuts in `Tools/cards.py` | in the project at 5:7 (668 x 936), handed to the interface lead; screen copies, not full size; not seen in Unity | interface lead builds the 5:7 screens; full-size files when Flow can be reached |
| Lin's card, approved by the owner ("lin good") | `Assets/Art/lin/card.png`, `Assets/UI/Resources/Cards/lin/` | in the game files; screen copy; not seen in Unity | release lead joins it; face, skill and dragon art follow |
| Celestia's card B, picked by the owner ("b is good. ship") | `Assets/Art/celeste/card.png`, `Assets/UI/Resources/Cards/celeste/` | in the game files; still card, her loop is removed; screen copy; not seen in Unity | release lead joins it |
| **Three face cards for each hero** (owner, 29 December 2026: "start create facecard like this for their ui") | sheet `Design/cards/waiting/faces.jpg`; nine pictures 256 x 256 `Design/cards/faces/<hero>-1..3.png`; larger ones and `faces.py` in `D:\AnimeArt\HeroGacha\faces-2026-12-29\`; Flow project "Hero Gacha - Faces" (0 credits) | accepted by the owner ("Face cards: good"). Changed after that and not yet seen by them: Lielle's third face is a betrayer's smile, as they asked; Lin's fierce and smiling faces read better when small. Commit 7b9a0b6a | the owner looks in the morning; Evamor and Nashira get theirs once their cards stand |
| **Celestia's closed hand and card look** | `Assets/Celeste/Hero.fbx`, `palette.png`, `Design/models/celestia-grip.md`, `celestia-grip.jpg` | commit d80bf64b; seen in Blender only | handed over: the motion lead takes the finger turns, the Model lead owns the files |
| **New skill pictures as one set** (Lin, Celestia, Lielle, four each; Lielle's are needed for 1.26) | sheets `Design/cards/waiting/lin-skills.jpg`, `celestia-skills.jpg`, `lielle-skills.jpg`; 512 x 512 pictures and `sheet.py` in `D:\AnimeArt\HeroGacha\lin\skills-card-b\`, `celeste\skills-new\`, `lielle\skills-new\`; Flow projects "Hero Gacha - Lin card 2", "- Celestia skills", "- Lielle skills" (0 credits) | all twelve done, drawn from the cards; Lin's from her new card B; not in the game | the owner judges; then into the game as one set |
| New in-game fire | `Design/fire/` (first try) | handed to the VFX lead `local_f29e9944-edd0-4c55-aae5-778284a10a73`, who draws and builds all effects | judge the look of the VFX lead's drawing |
| One level of detail (owner) | `Design/detail/detail-sheet.jpg` | sent to the coordinator; effect items handed to the VFX lead | judge what the VFX lead builds |
| Crater: fire edge and debris | `Design/crater/` | handed to the VFX lead | judge it in the running game |
| Grey base body for the playground (drawing A picked) | `Tools/make_base.py`, `Assets/Base/`, renders `Design/base-body.jpg` | built, smooth, committed; not seen in Unity | fight lead writes `Setup.Common()` |
| Sharp cards for Lin and Celestia (owner: "char art card is having diff resolution") | Flow project "Hero Gacha - cards": Lin "Repaint fire on woman's arms" (2nd of 4, 2K, 3:4), Celestia B "Priestess holding staff and lily" (4th of 4, 1K, 3:4) | today's cards are enlarged screen copies (Lin 390 x 545 cut up to 720 x 1008); the owner said yes (28 December, in the design session), but the files never arrive when Claude clicks download in Chrome, though Flow says done; the owner is asked to click (Chrome saves to `F:\`); target `D:\AnimeArt\HeroGacha\flow-full\` | cut the full sizes with the same framing, run `Tools/cards.py` |
| **The Unquiet**, new enemies (coordinator, from the outside review; comes before everything else new) | `Design/unquiet/UNQUIET.md`, `sheet.jpg`; `Tools/make_unquiet.py`, `Tools/unquiet_parts.py`; goes to `Assets/Unquiet/<kind>/` | sheet and shapes accepted by the coordinator; all six models built (6,000 to 9,500 triangles), also the Eldest and the Lantern Eater; never seen in Unity | accepted for 1.25; the fight lead puts them in; small corrections (light deeper in the cap, two folds in the robe) come as new files under the same names |
| **Evamor**, two grown sisters: Eva, black, the older one; Mor, white, the younger one (owner, 29 December 2026, 03:10) | `Design/cards/TWINS.md`, sheet `Design/cards/waiting/evamor.jpg`; pictures `D:\AnimeArt\HeroGacha\twins\sheet-older-2026-12-29\`; Flow project "Hero Gacha - Evamor" (0 credits) | third sheet done, drawn from the owner's first picture: card, body sheet, looser weapons; sizes 1.48 m and 1.32 m | Model lead starts the bodies, VFX lead the weapons; then faces and skill pictures; the owner looks in the morning |
| **Nashira, the first mage** (owner, 29 December 2026: "she is a dark element, but then u decide"; "Nashira pick b is good") | `Design/cards/NASHIRA.md`, sheet `Design/cards/waiting/nashira.jpg`; pictures `D:\AnimeArt\HeroGacha\mage\sheet-2026-12-29\`; the three sketches `waiting/mage.jpg`; Flow project "Hero Gacha - Mage" (0 credits) | card and body sheet drawn from sketch B; the owner has not seen them | model lead can plan the body; faces and skill pictures after the owner has looked |
| **The beasts of the Unquiet** (owner, 29 December 2026: "cook some monster") | sheet `Design/unquiet/beasts.jpg`; `D:\AnimeArt\HeroGacha\enemies\beasts-2026-12-29\`; Flow project "Hero Gacha - Beasts" (0 credits) | Hushhound, Snufflings, Shutterwing, Cobbleback, the Tolling Hill, after `Design/story/ENEMIES.md`. For the model: fewer and larger stones than drawn, no cross on the chapel roof, wings of six to eight slats | the owner looks before anything is built |
| **Background of the home screen** (owner, 29 December 2026: "more emersive ... I need a background as well") | sheet `Design/ui/waiting/home-background.jpg`; `D:\AnimeArt\HeroGacha\ui\home-background-2026-12-29\` (`A-first-light.png`, `B-morning.png`, `C-moon.png`, `menu-test.png`); Flow project "Hero Gacha - Home" (0 credits) | A, first light, is our pick and stands in the interface lead's new home screen. In two layers of 2532 x 1168: `layers\far.png` (river turquoise), `layers\far-gold.png` (river pale gold, the one for the game: the cold blue-green belongs to the Unquiet) and `layers\near.png` (stone, transparent), script `layers.py`; seen together as a picture, not in Unity | interface lead may let the stone shift slowly; B and C are there if the home screen changes its light |
| **Lin's still card: B, the dragon as a ring** (owner, 29 December 2026: "yeah pick B") | `Assets/Art/lin/card.png`, cuts `Assets/UI/Resources/Cards/lin/` (areas in `Tools/cards.py`); picture, tries and `card.py` in `D:\AnimeArt\HeroGacha\lin\card-better-2026-12-29\`; Flow project "Hero Gacha - Lin card 2"; the three versions `Design/cards/waiting/lin-three.jpg` | in the game files, the fire covers her fists; screen copy of 530 x 708; not seen in Unity. References that worked: a clean Lin on grey plus the owner's style picture `1-style.png` (Flow project "Tạo hình ảnh"), used only for the way it is drawn | release lead takes it into 1.25; her faces, dragon layer and skill pictures are made from it |
| Moving cards (owner: "use my flow credit to make some good animated card art. stop when hit 100 left") | `Design/cards/MOVING.md`; loops `D:\AnimeArt\HeroGacha\card-video\loop\lielle.mp4`, `celestia.mp4` | Lielle 2 seconds; Celestia 3.4 seconds from the clip the owner saved, accepted by the owner; strip `Design/cards/waiting/celestia-moving-2.jpg`. Lin has none ("stop the animation for lin"). 204 credits left | nothing open; no new clip without the coordinator's word |
| Interface art: hero cut-outs (Lin, Celestia, Lielle) | `D:\AnimeArt\HeroGacha\interface-art\` | sent to the interface lead; enlarged screen copies, Lin and Celestia from cards the owner has not approved | full-size files need the owner's yes to download |
| Hero art in layers (owner: "layering sth like this"): hero alone, our own background, three faces. Lin first | `D:\AnimeArt\HeroGacha\interface-art\hero-lin.png`, `back-lin.png`, `shape-lin.png` (scripts `hero_lin.py`, `back_lin.py`), preview `Design/cards/waiting/lin-layers.jpg` | three layers in the interface lead's sizes; faces queued behind the heavy lock; hero layer is an enlarged screen copy | after the yes: Celestia (chosen card) and Lielle |
| Battle heads seen from the side (owner: "her head look weird") | `Tools/red_parts.py`, `celeste_parts.py`; before and after `Design/models/heads.jpg`; one hero: `D:\AnimeArt\HeroGacha\work\head-profile-2026-12-28\one.sh` | Lin and Celestia exported (`Assets/Design/Hero.fbx`, `Assets/Celeste/Hero.fbx`): the side strands no longer cover the face, the crown is smooth; everything below the head is unchanged; seen in Blender only, not in Unity | the owner looks at the picture; fight lead checks both in the game |
| Lielle's battle model (neutral stand, rapier; no attacks or skills) | `Assets/Lielle/`, picture beside her card `Design/models/lielle.jpg`; `Tools/make_lielle.py`, `lielle_parts.py`; build with `D:\AnimeArt\HeroGacha\work\lielle-model\build.sh` (then copy `out/`) | first full version: 38,880 triangles and 9,274 for the face (Lin 41,194 and 9,052); own eyes and face from `Tools/paint_eyes.py Assets/Lielle lielle` and `Tools/paint_face.py lielle`; decided by the coordinator, the owner may change: eyes deep water blue, half open in a fight, closed when she smiles or wins, no scabbard, stockings, ankle boots, knee-long hair; seen in Blender only | the owner looks at the picture; fight lead takes her into the game with a cool shade for the hair |
| Interface art: home and story backgrounds | `interface-art\backgrounds\` (jobs.json, run.sh), pictures in `D:\AnimeArt\out\bg-*` | queued behind the heavy lock | look at them, send the good ones |
| **Celestia for 1.25**: her hand closes round the staff (owner: "hand should be close like grabing the staff"), and her model follows her new card | `Tools/make_celeste.py`, `Tools/celeste_parts.py`; tests in `D:\AnimeArt\HeroGacha\work\staff-grip\` (`run.sh both`, `grip.py`) | the scripts are changed but **not built and not looked at**: paler hair, rose at her right temple, a whole halo with arches and long rays. `Assets/Celeste` is still the old build. Waits for the heavy lock | build, compare old and new with the card, work out the fingers with `grip.py`, export, `Tools/paint_eyes.py`, give the fight lead the finger table |
| Celestia's staff head 1.3 times, cape in 2 rows | `Tools/make_celeste.py`, `Tools/celeste_parts.py` | scripts edited, export queued behind the heavy lock | look, commit, send the fight lead the commit |
| Sleeves and staff | `Design/celeste/PHYSICS.md` | research done, nothing built | after the fight lead's Celestia body is in: sleeve drape first, then staff inertia |

The nanobanana tool is connected on this PC but costs about $0.03 a picture: not used (free only).

## Where things stand, 29 December 2026, 03:50 (to go on from here, also in Orca)

Everything ordered for this night is drawn and committed on `claude/design-lead-3-396d51`. Nothing of it was seen by me in Unity.

- **The owner has not seen yet:** Evamor's third sheet, Nashira's card and body sheet, the five beasts, Lin's four skill pictures, Lielle's new smile, the two layers of the home background.
- **Waiting on others:** the model lead builds the bodies of Eva and Mor after `Design/cards/TWINS.md` (the start needs no yes) and changes three things at Lielle's head; the VFX lead draws Evamor's weapons and corrects Lin's round fire and the bands on the dome; the interface lead has the faces, Celestia's loop, Lin's cut-out `stand.png` and the home background.
- **Celestia's face, settled for 1.26 (29 December):** measured in Unity beside Lin, her skin is lighter than Lin's (brightness about 193 against 178) and her hair throws no shadow on it. It only looks darker because her hair and cape around it are very bright (about 212). Nothing is changed. If the owner still finds it dark, changing a hair shadow would not help; the choice would then be a lighter skin or a softer glow on the hair. Her new sleeve for 1.27 hangs well, but the white outside comes through the blue lining in the simulator picture; the motion lead knows.
- **Lielle for 1.26, design's answer (29 December, 06:15): yes to all of her. `LielleMoves.OwnBody` may be switched on by the next session.**
  - Accepted from the Unity films (`D:/AnimeArt/HeroGacha/work/motion/unity-126/late/lielle`, `late/lielle-end`, `lielle2`): body, face, hair, dress, rapier; stand, dash, both attacks, Parting Smile, the corrected defeat and Victory; the blue-white effects.
  - Small repairs that hold nothing back: the inside of her hair has strands now (352e8824) and is accepted from the Unity film `unity-126/full/lielle-fall`, nothing left to do; Lin's fall accepted from `full/lin-fall`, an enemy's fall not looked at yet; getting up in the training hall she is surrounded by Lin's orange flames (`Playground.cs`, `Rise(1)` calls `Fx.Bless`; fight lead).
  - Not seen yet: her walk; her page, skill pictures and two buttons in Unity after the switch. Until then the training hall shows grey stones for her skills, which is no fault.
  - Celestia's new skill pictures wait for the coordinator's word.
- **Models of Eva, Mor and Nashira, second version (c67621b7 on `claude/model-lead-390293`, 29 December, 06:10, pictures from Blender only):**
  - Nashira: accepted; hair, cape and coat may be set up by the motion lead, and she may be shown to the owner as a model in progress. Small things on the way: fainter blush, slightly longer chin, the dark spot at the ear; later the hood edge, boot plates and the open moth.
  - Eva and Mor: faces, heights (1.48 m and 1.39 m), bows and headband accepted. Still open, because the bodies look younger than the faces: hair wavy and ending at the waist as on the sheet (before anybody sets it up), the skirt closer over the hips before it flares, calves and narrower ankles. No bones move, so the skirt can be planned. Not to be shown to the owner before that.
  - Pictures: `D:/AnimeArt/HeroGacha/twins/sheet-older-2026-12-29/model-check/` (`n-*.jpg` are the second version).
- **Next for design:** faces and four skill pictures for Evamor, then the same for Nashira once the owner has looked at her sheet; look at the new bodies beside their cards.
- **Flow through Orca's own browser** (29 December 2026, 09:05; the owner signed in there): works while the PC is locked, and **files can be saved**, which Chrome never did. `source ob.sh` in `D:\AnimeArt\HeroGacha\cards-redraw-2026-12-29\`: `addref`, `start` (starts only when Flow says 0 credits), `save`. Sizes to save: 1K original, 2K. So the sharp cards of Lin and Celestia can be saved this way next. The mage page id in `page-mage.txt` changes with every new tab.
- **Google Flow** (the owner's account in Chrome; still pictures cost 0 credits; 204 credits, never below 100; never the edit box, it costs 40; Google's star stays). On 29 December, a little after 04:00, Flow refused still pictures: "the usage limit is used up, try again later". Two empty tries lie in the Evamor project. So try again in the morning; the wanted pictures are Eva and Mor alone and larger, then their faces and skill pictures:

| Project | Address |
| --- | --- |
| Hero Gacha - Evamor | https://flow.google.com/project/bf653495-4e3b-407e-94c4-b754d59d3de1 |
| Hero Gacha - Mage | https://flow.google.com/project/505c747c-17e7-477f-a7a6-e7d994732dff |
| Hero Gacha - Home | https://flow.google.com/project/5308370f-88b3-4569-8be6-b8128f7d831c |
| Hero Gacha - Beasts | https://flow.google.com/project/7da5c98c-6cde-413f-bedb-8c5810f4382c |
| Hero Gacha - Lin card 2 | https://flow.google.com/project/a0a3a35f-1dfb-4116-85fe-898bd7d0f444 |
| Hero Gacha - Faces | https://flow.google.com/project/92bc9274-607c-482e-832f-a196f6f1d3b4 |
| Hero Gacha - cards | https://flow.google.com/project/2f4ce340-0452-4911-a9e9-bd138ccdef12 |

Projects named after a date ("Dec 29 - ...") are the owner's own: leave them alone. How a new picture stays the same hero: put her chosen picture in as reference and ask for "the very same" with one change.

## What the lead looks at before a task counts

### Posture

Owner: "lin model fix. this is more like good posture for boxing / also apply to her running motion as well"; "head tit down a bit like a boxing master. need to kee head down". Picture: `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-guard-2026-12-28.webp`.

Pictures from Unity, game camera, both facings, beside the owner's picture:
- Stance: knees bent with feet staggered, back rounded, head low and forward, both fists up in front of the face without entering face or chest, elbows close. The owner's picture crouches deeply; the key pose may be too upright.
- Run in eight directions: the same guard, head down, no bobbing, no double hunch in the first quarter second.
- Attack 1, attack 2, flying knee, liver shot, middle kick: no jumping hands or feet, head does not lift, neck does not look broken.
- Dodge and counter, heavy hit, getting up: ends in the boxing guard.

Numbers: lines "run of Lin" and "run of the leader (warrior)" without WRONG (head 16 to 23 degrees ahead, nodding under 3.5, chest 22 to 34, fists over 0.15 legs above the upper chest, hips over 1.02). The limits are estimates. Limits of other heroes are unchanged.

### Shoulders

Owner: "I want current detoild of her model to be slightlt smaller and have more curveness".

- Before and after with the same camera: front, side, back, three-quarter; relaxed and guard; also at game camera size.
- Shoulder muscle smaller (width measured before and after) and rounder in outline, not boxy.
- No gap or cut-through at armpit, arm band or top; works with the boxing guard.
- Nothing else changed: head, other body parts, bones, materials; triangle count about the same.
- The model files in `Assets/Design` are rebuilt, not only the script.

### Celestia's staff

Owner: "Fix staff first. The staff no longer crosses the face; then you see a new film".

Bar since 28 December (owner: "Allow some level of art tolerance"): brief touches and small overlaps seen only frame by frame or close up are fine. Not fine: the staff through her face, anything a player sees at the game camera in normal play, a jump to the other side in one frame, the staff leaving the hand (lying down excepted, it rests beside her). Hit times unchanged; only the Blender tools and `Healer*.cs` changed. The owner said yes on 28 December (see "Celestia in the game").


A new model shows in Unity only after the live command `build`; `refresh` alone keeps the old fight body.

### Kicks, flying knee, air (owner, 28 December)

Films before and after, both facings, game camera and side. Judged by frames: every fourth frame, then every frame at the fast parts.

- All blows: hands keep the boxing guard (the hand on the far side of the kick stays by the chin), head stays down, no jumping hand or foot, support foot planted, ends in the guard with no snap.
- Roundhouse (attack 1): knee comes up and to the side first, support foot turns (heel toward the target), hips roll over, shin goes near level and snaps out, then back through the knee-up pose. Not a straight leg swung up from the floor.
- Low kick: small step out, hips turn, shin chops down into the thigh. Clearly lower than the roundhouse at game camera size.
- Side thrust kick of the front leg (attack 2 ends with it; no spin, START.md: the owner does not want the spinning kick): knee drawn up across the belly, support foot turns, hips turn over, heel drives straight out, body leans away, back through the knee-up pose. A straight line, so it reads differently from the roundhouse.
- Flying knee: visible dip and push off, hips and knee lead, chest a little back, the other leg trails, lands on bent legs and sinks before the guard.
- Thrown or launched: the hips lead, back arches, head, arms and legs follow late, nothing held stiff; lands back and shoulders first, legs drop after, flows into the down pose with no jump.

## Who decides

Owner, 28 December 2026: "Tell ur agen to not ask for obvious and to do when confident that it suit my style best, for now I dont want to baby sit too much". Decide and name it in one line in READY. Still the owner's: money, sign-ins, downloads, installs, permanent deletion, messages to people, a new class, Tests stay as they are.

## Other wishes

| Wish | State | Proof |
| --- | --- | --- |
| Lin's run, head down | in `main` and 1.3; kept, the boxing posture goes further | `2c5c9ea` |
| Six blow poses (second shot, Sanctuary, rebirth, two counters, Dragon Flame) | in `main` and 1.3; kept as built (lead, 28 December); look at Celestia's three again once her model is in the game | `0ffc35a`; `D:\AnimeArt\HeroGacha\work\poses-skills\game-6daaf03` |
| Lin's dome stance | in `main` and 1.3; no judgement recorded | `0ae1a31` |
| Lin's square skill pictures | in `main` and 1.3; kept | `5a9500a` |
| One common movement set | table done; common dash and teleport open (fight team) | `c50373e`, `Teams/work/move-table.md` |
| Two basic attacks, one animation a skill | partly: table and six poses in `main`; Lin's attack 1 and 2 with the fight team; draft heroes wait for the owner's design | `3ffb0c3`, `0ffc35a` |
| Lin's attack 1 and 2, design part | liver shot pose done, not in `main` (fight team). Open with the owner: front hand hook has no recording, "Mma Kick" is head high | `3d60ae2` |
| Block looks | Lin decided: `Poses.Cover` plus a short jolt, not the recorded block; the fight lead's worker builds `Poses.CoverJolt` on `claude/play-moves` (also turns the gold flame at Celestia's hand into light); not seen yet. The knight's block and design wait for the owner (eight questions) | `c694657`, `Teams/work/block-looks.md` |

## Open ideas (start only when the owner asks)

- Celestia: the halo gap belongs at the upper left but moves or is missing (`portrait5`, `third`, `sanctuary`, others in `Design/celeste/celeste-art.md`).
- Celestia: the back view of the model sheet misses the halo gap.
- Celestia: the robe is bluer in the main picture than in the avatars.
- Celestia: leggings show through the robe slit (the owner did not choose it for fixing).

## Cards

The owner's words and every verdict: `Design/CARDS.md`. Flow card project "Hero Gacha - cards": https://flow.google.com/project/2f4ce340-0452-4911-a9e9-bd138ccdef12 (balance 204, read on 29 December 2026; never below 100; pictures cost 0; downloads do not arrive). Old projects stay as they are. All three cards are screen-size pictures, not full size. Lielle is approved as the standard; no name of skills or model for her (a new class is never filled in by guessing). Lin's and Lielle's still cards are in the project (28 December, coordinator's order). Lin's old moving card is taken out of `Assets/UI/Resources` and out of `Tools/moving.py` until a new loop is painted (the layers in `Assets/Art/lin/moving` stay). Celestia keeps her old card and loop until the owner decides.

## Also with others

- Lin's in-game fire on hands and steps: "too sharp", wanted soft like the dragon effect. Passed to the fight lead.

## Storage

Originals in `D:/AnimeArt/HeroGacha` (worktree of branch `art-storage`), copied with robocopy (never `/MIR`) to `I:/My Drive/HeroGacha/Art storage`. The owner's reference picture of Lielle stays out of Git (`rapier/ref/owner-ref.jpg`).

## Conventions

- Review pictures and films yourself before anything counts. A film: cut it with ffmpeg, a contact sheet of every fourth frame, then consecutive frames at turns and fast moves.
- ffmpeg `drawtext` crashes on this PC: write frame numbers with PIL.
- A new or changed hero model shows in Unity only after the live command `build`; `refresh` alone keeps the old fight body.
- Poses are data in `Poses.cs` and `PosesSkills.cs`; with the fight lead, agree one file split in one mail.
- Release lead: `orca_session_id:9143f8c0-7c8d-4fc0-89bd-8d21444bfaae`. Fight lead: above. Interface lead: `orca_session_id:b41847e2-bfb5-47ca-a371-837138d42bd8`. Main: `orca_session_id:7f390958-ba90-45a5-b8f7-7ea4dad754b5`.
- Worker worktrees of the two card videos remain under `E:/Project/HeroGacha/.claude/worktrees/` (nothing deleted).

## Stopped for the owner's wrap-up (29 December 2026, late evening, Claude Design lead)

Nothing is running or queued. The art to ship stays `e7211b34`; no file under `Assets/` changed after it. Next, in this order:

1. **Repaint, never run** (needs `heavy.lock`, about 5 minutes; from `D:\AnimeArt`): `paint_over.py HeroGacha/cards-xl/jobs/over5.json` (passive icon, Rally square, Celestia's short dress), then `paint_part.py HeroGacha/cards-xl/jobs/mor5.json` (Mor's upper body). The first pass (`out/ev4-over-*`, `passive-*`, `rally-*`, `celeste-short-*`) was too flat to ship.
2. **Evamor's card** (owner: black is a dual sword assassin, white a ranger, a spirit turning human): draft `out/ev4-a-crouch-s50-24-draft.png`, pass `ev4-over-45-24.png`. Then compare beside the other cards, send the owner, cut the game set, tell the Model lead (all four bodies are reworked from this card; it needs both faces clear and back views; angel and wolf from words).
3. **Celestia in less loose cloth** (owner): short close dress flaring from the hip, fitted sleeves, one closed hem, opaque white tights (Motion and Model agreed). `Design/cards/paint/celeste_short.py back <painted> <out>` puts her face and staff head back. Then old and new side by side to the owner, and for the Model lead a front view to the boots and a back view.
4. **Icons**: `Assets/UI/Resources/Cards/passive.png` (every class passive, owner) and `Cards/evamor/rally.png` (the angel's new spear skill, asked by Fight). The Interface lead has both names.

