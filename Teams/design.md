# Design team (lead note)

Held by: orca_session_id:45518e5c-5a75-43e3-82ed-96650d40f5ce, since 28 December 2026, from orca_session_id:048a749e-9539-4ffd-b560-b759a7e164bd (retired: long history)

Lead: "Orca · HG design lead", branch `claude/design-lead-2`, folder `C:/Users/hangu/orca/workspaces/HeroGacha/Orca-HG-design-lead`. Area: card and character art, 3D models, their moves and cloth. Write Celestia in prose; file, folder, session and code names stay. Picking up: read this, WORKING.md (Teams, designer) and `D:/AnimeArt/HeroGacha/README.md`.

## Open tasks

| Task | Holder | Branch | Log | Status |
| --- | --- | --- | --- | --- |
| Lin's boxing posture | lead (worker done) | `claude/lin-posture-join` `dec8b0b` | `Teams/work/lin-posture-join.md` | joined here (`a2719cd`, compiles, comments silent, not seen in Unity); the diff also brings the fight stack of `claude/lin-attacks`; ran in Unity on `d066a23` and passed the lead's picture review (28 December); ships with the fight lead's READY. Knees a little less deep than the owner's picture, left so. Comparison: `D:\AnimeArt\HeroGacha\work\lin-posture\game-vs-picture-d066a23.png`; the owner has not judged it |
| Lin's shoulders | done | `main` | - | out in 1.9. Pictures: `D:\AnimeArt\HeroGacha\work\lin-shoulders\unity-db46cfa`; the owner has not judged it |
| Celestia's staff and film | done (worker closed) | `claude/staff-swing` `2d99f55` (holds `becfdfa` too), not joined | `Teams/work/staff-swing.md` there | passed the lead's frame review (28 December) under the owner's looser bar; film for the owner `D:/AnimeArt/HeroGacha/celeste/model/celeste-moves-469556f-game.mp4`, with main; waits for their yes. Then join and put the model into the game |
| Lin's guard hands as a triangle; rounder chin and more room under the mouth (owner, 28 December) | done (worker closed) | `claude/design-lead` `16b16a5` (chin); guard with `claude/fight-lead-2` | - | guard passed in the fight films (`D:/AnimeArt/HeroGacha/work/lin-posture/unity-triangle-50db466`), fight ships it; chin passed in Unity (28 December, `D:/AnimeArt/HeroGacha/work/lin-guard-chin/unity`), shipped in 1.15 (main `54cfb11`); the owner has not judged either |
| Lin's lower guard, no raised block pose, common walk and run, gait per speed, weird hands when down (owner, 28 December) | done; out in 1.10, the lying hand with the fight's next build | `claude/fight-lead` | - | poses, `Design/MOTION.md`, `Design/BOXING.md` done; fight's films passed the lead's review, the raised hand while lying mended (`69b2074`, picture `D:/AnimeArt/HeroGacha/work/lin-posture/lying-hand-5ed3ff5.jpg`). Films before and after: `before-now-side.mp4`, `before-now-game.mp4` there |
| Boxing study, then mend Lin's poses (owner: "Lin posture in some move is bad. Plz go study some boxing motion then apply") | done (worker closed) | `main` | - | out in 1.6. Study and fault table: `Design/BOXING.md`. Before and after: `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-study\before-after.mp4` and `before-after-hits.png`; the owner has not judged it |
| Block stance look (owner: "Mele char that csn block should have block stance ... lin walk with two arm raise"; the fight lead is in charge of the wish) | done for Lin | `claude/fight-lead` | - | look passed the lead's picture review on `30f4297` (28 December): both arms up before the face, standing and on the run, both facings. READY is with the release lead, films shown to the owner: `D:\AnimeArt\HeroGacha\work\lin-attacks\unity-30f4297`. Knight's stance not filmed. Enemy warriors bend up to 32 degrees at the back over a run (Lin 27), left so |
| Judge the look of Lin's new kicks, flying knee and motion in the air (owner, 28 December; `D:/AnimeArt/HeroGacha/work/briefs/lin-kicks-knee-air.md`; the fight lead is in charge) | lead (done) | fight lead's branch | - | stick films judged 28 December (`D:/AnimeArt/HeroGacha/work/lin-attacks/sticks-2026-12-28/`): fail low kick height, stiff launch, two last kicks alike; sent to the fight lead. Mended films (`3a53bc9`) pass on sticks; chamber of attack 1 (frames 118-122) still nearly held, not blocking. Unity films passed 28 December (`D:/AnimeArt/HeroGacha/work/fight-turn-2026-12-28/`), with the light pictures (fire and holy keep their colour, Last Ember glow kept); launched body filmed in Unity and passed 28 December (`after/film-launch`; arms drop in one picture 021-022, not blocking). The owner has not judged it |
| Card videos with a common motion rule and a wow effect (owner, 28 December: "Create new animated video for 2 animated card hero. Expect same art style. Same base art, expect common rule for the ammount of motion in card, expect some wow effect"). Rule `Design/CARDS.md`, shared code `Design/cards/card_kit.py`. Show the videos; nothing into the game before the owner's yes | lead | `claude/design-lead-2` | - | rule and kit done; two workers on the cards |
| Lin's card to the rule | worker | `claude/card-lin` | `Teams/work/card-lin.md` there | first film passed except one fault (dragon crosses her hips and thighs, reads as hands), sent back 28 December to fly behind her |
| Celestia's card to the rule | done (worker closed) | joined here (`ddc2c21`) | - | passed the lead's frame review (28 December), not watched moving: `D:/AnimeArt/HeroGacha/work/card-celeste/celeste-card.mp4`, sheets beside it. In game: the loop by today's player with a new function in `Tools/moving.py`; the entrance needs a player change and about 1 million more sheet points (fits 2048 x 2048, tight) |
| Flow video for a stronger wow (owner: "Allow to use credit until hit 100", then "Keep 100 left": the balance never goes below 100; no buying, no paid plan; report balance before and after; say for each video what the game can do by code and what is video only) | lead only (workers never touch Flow) | - | - | balance not read, 0 spent: no browser here is signed in to Google (28 December); main told |
| New hero, water assassin with one rapier, no name yet (owner, 28 December, with a reference picture kept out of Git: `D:/AnimeArt/HeroGacha/rapier/ref/owner-ref.jpg`; "cunning, always smile but have dark personality, betrayal"; "Gen art card first no need to animated"). Still card only: pale blue-white long hair, white lily, white dress with blue ribbons, closed or smiling eyes, water; a clearly adult woman, modest, own design. Not now: model, moving card, skills (owner is asked; guess nothing). After approval the card may go into the game | lead | `claude/design-lead-2` | - | nanobanana tool has no valid API key (nothing painted or charged); drafts painted with the local Animagine XL 4.0 (jobs `D:/AnimeArt/HeroGacha/rapier/jobs`, all pictures `rapier/draft`); two cards sent to main 28 December (`rapier/card/draft-a.png`, the lead's pick, and `draft-b.png`, `board.png`), waiting for the owner |

Start no second worker for a task that has one.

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

Bar since 28 December (owner: "Allow some level of art tolerance"): brief touches and small overlaps seen only frame by frame or close up are fine. Not fine: the staff through her face, anything a player sees at the game camera in normal play, a jump to the other side in one frame, the staff leaving the hand (lying down excepted, it rests beside her). Hit times unchanged; only the Blender tools and `Healer*.cs` changed. The model goes into the game only after the owner's yes to the film (`Design/celeste/model/PLAN.md` on `claude/celeste-model-9471d5`).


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

Owner, 28 December 2026: "Tell ur agen to not ask for obvious and to do when confident that it suit my style best, for now I dont want to baby sit too much". Decide and name it in one line in READY. Still the owner's: money, sign-ins, downloads, installs, permanent deletion, messages to people, a new class, and Celestia's model going into the game (their yes to the film first). Tests stay as they are.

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

## Flow and credits

- Lin: https://flow.google.com/project/b0e369c4-da02-4686-861a-f22f0532fd7b
- Celestia: https://flow.google.com/project/c134984d-1c1c-4865-9231-81080d6e3440
- 245 credits on 27 December, reset shown as 26 January. Credits need the owner's yes. Nano Banana 2.1 pictures have cost 0.
- Claude in Chrome was not connected; the built-in browser is signed in to Flow. Each download there opened a save dialog.

## What the owner said about pictures

- "use nano banana whenever possible" (card and character art).
- "plz don't ask me save location every time". Downloading needs the owner's yes first.
- Art rule: `Design/CARDS.md` (since 28 December; replaces "thin lines, flat muted colours"). Heroes adults, never sexualised. Own designs.
- Lin: always serious lone warrior, loves small things, smaller head, slightly muscular.
- Lin's red set: "Yes, looks good".

## Storage

Originals in `D:/AnimeArt/HeroGacha`, copied with robocopy (never `/MIR`) to `I:/My Drive/HeroGacha/Art storage`. Prompts in `recipes/` there and in `Design/celeste/`.

## Handoff to a fresh lead

Ready (28 December 2026). The main session asked for it (WORKING.md: workers are subagents, this lead's history is over 150k). No worker of this team is open.

Conventions and decisions that are not written elsewhere:
- Review pictures and films yourself before anything counts. A film: cut it with ffmpeg, a contact sheet of every fourth frame, then consecutive frames at turns and fast moves.
- ffmpeg `drawtext` crashes on this PC (no font config): write frame numbers with PIL. Crop around the hero, the game camera shows her small.
- A new or changed `Assets/Design/Hero.fbx` shows in Unity only after the live command `build`; `refresh` alone keeps the old fight body. Shoulder turn that worked: main folder `git checkout -B unity-turn main`, `bones front` and `bones front full` (copy `Logs/bones.png` after each), merge the commit, `build`, the same pictures, one `demo`, `stop`, back to `main`, `build`, `quit`, remove the heavy lock. The demo is done when `Logs/demo/end.png` is new, not when play mode ends.
- With the fight lead, name one file split in one mail and do not accept theirs in the same hour you send yours: two splits crossed once. Poses are data in `Poses.cs` and `PosesSkills.cs`; `Fighter.cs`, `Stance.cs`, `Runner.cs`, `RunCheck.cs`, `Daze.cs`, `Tumble.cs` are usually the fight lead's.
- Release lead since 28 December 2026: `orca_session_id:9143f8c0-7c8d-4fc0-89bd-8d21444bfaae` (READY, window done, queue bookings).
- Fight lead since 28 December 2026: `orca_session_id:89cba57f-d86f-4a27-baac-6b48d1243251` (branch `claude/fight-lead-2`).
- Design READY for code or model goes to the release lead; pictures and one line to the main session. Workers' briefs live in `D:/AnimeArt/HeroGacha/work/briefs/` and name the lead's session id: a fresh lead must mail running workers its own id.

Open points:
- Celestia's staff: waits for the owner's answer on the film (task table). Yes: join `claude/staff-swing`, export the model by `Design/celeste/model/PLAN.md` on `claude/celeste-model-9471d5` (export by design, code by the fight lead), then see it in Unity (`HealerBody.cs` is not called by anything yet). Let through, so they are not found again as new: the robe flap crosses the staff in the ranged attack; small touches in side views; the sash tassel shows as a dark spot through the flap (frames 363, 388).
- Guard triangle and chin: done; see the task table.
- Not judged by the owner: posture, boxing moves, shoulders, guard and motion films.
- Knight's block and design wait for the owner (`Teams/work/block-looks.md`).


## Cards after the owner's look at the board (28 December)

- "A is good": card A of the water assassin is approved. Finish the grip fingers, add as a still card with its ASSETS.md line; no name or skills.
- Background rule in `Design/CARDS.md`. Drafts, figures unchanged: `D:/AnimeArt/HeroGacha/work/card-bg/lin-old-new.png` and `celestia-old-new.png`. Nothing in the game changes before the owner's yes. Drawn by scripts that reuse `Design/cards/lin_card.py` and `celeste_card.py` with a plain ground.
- Card videos on hold. Celestia's is joined. Lin's is joined with its last mend (dragon behind her) not rendered; next step in `Teams/work/card-lin.md`. The film on disk `work/card-lin/lin-card.mp4` is the old one and must not be shown.
- Flow: practice only, balance must stay above 190. Not read: no browser is signed in.

## Card work pending: card shape first (28 December)

Owner: "For main card art can u find out curent game chao zerro nightmore and epic7 their card width height ratio. I feel our ratio is a bit tall idk go pending card task do research on report back". Main does the research; the lead holds all card work until the owner has decided the shape. Nothing changed in the game.

Held, everything kept:

- Water assassin card A: approved, not finished, not in the game. Finger fix not run; script `D:/AnimeArt/HeroGacha/rapier/jobs/fix_hand.py` (run from `D:/AnimeArt`, heavy lock), source `rapier/draft/rapier2-hush-22.png`, card `rapier/card/draft-a.png` (1152 x 2048). Then ASSETS.md line (Animagine XL 4.0); showing it in the game needs a hero page entry without name or skills (interface lead).
- Lin and Celestia backgrounds: drafts `D:/AnimeArt/HeroGacha/work/card-bg/`, script `Design/cards/backgrounds.py`; owner's choice open (Lin 1 or 2, Celestia yes or no).
- Current shape everywhere: 9:16 (moving card 720 x 1280, main pictures 1152 x 2048, hero page cut 668 x 1156). A new shape means new crops in `Tools/cards.py`, `CARDS.md` sizes, `card_kit.py` W and H, and the drafts again.

## Painting: spare the PC (28 December)

Owner: they like the local model's style; "Can slip some to google if they produce good art? I dont want my pc burned to the ground". Local painting in small batches, one heavy job at a time with pauses, nothing overnight. When the Google sign-in is there: one card in Flow with Nano Banana, `rapier2-hush-24.png` as the style picture, shown beside the local one (credits stay above 190). The local model stays until that test is approved.

Running: Lin and Celestia in the look of `Design/CARDS.md`, `D:/AnimeArt/HeroGacha/work/card-style/` (`paint-small.json`, `one.sh`, 7 pictures). Then the new hero to 5:7 (`D:/AnimeArt/HeroGacha/rapier/jobs/widen.py`, make it 2 seeds first).

## Card painting goes to Nano Banana (28 December)

Owner: "Hmm better to use banana then". No more local painting batches; the graphics card recording is dropped. Stopped after the first group: `D:/AnimeArt/HeroGacha/work/card-style/lin-front-31.png`, `-32.png` (kept, the local ones to compare with). Not painted: Lin from behind, Celestia, the 5:7 widening of the new hero (`rapier/jobs/widen.py`, not run).

Waiting for the owner to sign in to Google in the open Orca tab (the nanobanana key was tried again and is refused, nothing charged). Then: one test card, Lin, with `rapier2-hush-24.png` as the style picture, shown beside `lin-front`, before the rest. Credits stay above 190.

Flow is reached through Claude in Chrome (owner: "Okay use cic then"): from the scratch folder, `claude -p --chrome --model claude-sonnet-5-6 --allowedTools "mcp__claude-in-chrome__*,ToolSearch" --disallowedTools "mcp__claude-in-chrome__javascript_tool"`, brief on stdin. Limits in the brief: own new tab, only the two Flow projects, no sign-in, buy nothing, credits above 190. First test started 28 December: Lin, pose of lin-front-31, hush-24 as style picture, lower clothing from her present card. Show main, then stop.
Owner, 28 December: the new hero card is redrawn to the ground rule too (hush-24 is the pick for look, not the finished card): 5:7, same scale and guide lines, keep pose, face, dress, water, pale ground. Same Flow route, after the Lin test. Show all three side by side with guide lines; nothing into the game before the owner has seen that.
Lin Flow test made (Nano Banana 3, 3:4, 2K, 0 credits, balance 250): `D:/AnimeArt/HeroGacha/work/card-style/flow-test-1-compare.jpg`. Sent to main. Open: visible sparkle watermark (region rule, not removed), softer shading than hush-24, full 2K download needs the owner's yes. New hero redraw started; Celestia waits for the word on the test.
28 December, evening. The owner's browser for Flow is Edge (downloads go to F:\, no save prompt). Redraw of the new hero: `D:/AnimeArt/HeroGacha/rapier/draft/flow-test-2-screen.png`. Owner said yes to Lin, shading in between flat and glossy, stronger hand flames, 2K download of the Lin card. First mend left the flames weak and its downloads did not reach disk; run `flow-brief-4` redoes both, paints Celestia and adds the new rule to both projects' agent memory (no old rule was saved there; Celestia project's default shape was 9:16). Then: show all three with guide lines to main, the new hero to the same shading level.
Three cards with guide lines: `D:/AnimeArt/HeroGacha/work/card-style/three-cards-lines.jpg`. New rule saved in both Flow projects' agent memory, Celestia project default 3:4, credits 250. Run `flow-brief-5` moves Celestia down and brings the third card's shading in between. 2K download fails twice (Flow says done, no file in F:\); asked main to have the owner press Download. Pictures on disk are screen-size screenshots only.
Owner verdict, 28 December: Lielle (the new hero) is good, she is the standard; do not repaint her. Lin's hand fire and Celestia's flower must be drawn like the rest of the card; Lin and Celestia must look made by the same anime model as Lielle (local Animagine XL 4.0; Nano Banana has not matched); less blank ground, figure and hair, cloth, fire, light fill the card; poses may change; same scale and guide lines. Send main only what is as good as Lielle. Painting: jobs `D:/AnimeArt/HeroGacha/work/card-style/lin2.json`, `cel2.json` (from `make2.py`), small batches, heavy lock. Lielle = `D:/AnimeArt/HeroGacha/rapier/draft/flow-test-2-screen.png` (Flow, screen size) from `rapier2-hush-24.png`.
Celestia's 3D model goes into the game (owner's yes, 28 December, "throe in game for now. Refind after rseach"). Mine: export to `Assets/Celeste` (`Tools/make_celeste.py` with the lantern bone from `claude/staff-swing`, then `paint_eyes.py`, `paint_face.py celeste`; log `D:/AnimeArt/HeroGacha/work/celeste-export/`). Fight lead: code from `claude/staff-swing`, plan `Design/celeste/model/PLAN.md` there, conflicts `Poses.cs`, `Sway.cs` (mailed). Release lead ships. After it is in: look up how games move loose sleeves and a carried staff (looking only), refine, before and after film to main.
New Flow project "Hero Gacha - cards" (all new card pictures go here): https://flow.google.com/project/2f4ce340-0452-4911-a9e9-bd138ccdef12 . Round one: `D:/AnimeArt/HeroGacha/work/card-style/round-1-three.jpg`; Lin's flames still pointed, being refined (`flow-brief-8`).
Interface lead asked for a blank mannequin for the playground (build nothing until the owner picks a drawing): answered yes, smooth grey doll on the shared skeleton (`Tools/hero_base.py`), same fight build, one new script and export.
Owner, 28 December evening: "Lin art is okay now. Celes need rework." Lin stays `D:/AnimeArt/HeroGacha/work/card-style/round-1-lin.png` (screen size; the Flow picture in "Hero Gacha - cards" is the first Lin there, not the later edits). Do not change it. Celestia being repainted (`flow-brief-10`). Then the three side by side without guide lines to main.
Sent to main: `D:/AnimeArt/HeroGacha/work/card-style/three-cards.jpg` (Lin `round-1-lin.png`, Celestia `round-2-celestia-margin.png`, Lielle). Waiting for the owner's word on Celestia. All three are screen-size only; full size still needs a working download from Flow.
Every Chrome run carries `--disallowedTools "mcp__claude-in-chrome__javascript_tool"` (main, 28 December, after a helper ran page scripts outside its limits). So a brief allows no scripts; files are attached with the upload tools only.
Sent `three-cards-2.jpg` (owner's Lin pose zoomed 15 %, `linzoom` result `round-3-lin.png`; old Celestia). Flow cannot lift Celestia's head (2 edits, 3 redraws). Local repaint of the face only: `D:/AnimeArt/HeroGacha/work/card-style/lookup/head.py`, queued on the heavy lock; pick from `lookup/sheet.jpg`, rebuild the three, mail main.
