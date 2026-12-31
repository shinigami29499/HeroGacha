# Model 152: Tansy (owner, 1 January 2027)

- **Task:** Tansy only: model from `D:/AnimeArt/HeroGacha/work/tansy-owner-2027-01-01/sheet.webp` (`Design/MODEL_RULES.md`, 90%), her skills "life per sec regeneration and damage reduction buff" (`Design/story/OWNER.md`), her markers, a film.
- **Held by:** Model lead 152 (session started by local_6e43f630), since 2027-01-01.
- **Status:** working. Stop at 90% of the week (81% at the start and after the model).
- **Orders of the coordinator, 1 January 2027 (they replace the brief where they differ):**
  - The owner lifted the 90% week stop for this session, its leads and their workers ("I lift weekly limit stop at 90% for this session coor and all it lead and their sub").
  - Tansy's two skills and markers belong to Fight lead 152 (`claude/fight-152-8e7f94`, `45c34f40`). The skill files here are those of `main` again; what was written here about skills below is history. That branch merges with this one without a clash.
  - Queue, never more than two heroes in flight, each with its own READY: Tansy, Lin, Reinhart (`work/reinhart-owner-2027-01-01/`; greatsword and round shield at real scale), Solenne (red kingdom, fire sorcerer), Suyin, Celestia, the new knight (`work/knight-owner-2027-01-01/`, name from the Story lead). Lore: `Design/story/OWNER.md`, last parts. Card and faces may go in earlier; never repaint a card.
  - **Queue as it stands now (coordinator, 1 January, later messages):** Tansy, Lin, Reinhart, Solenne, **Amarante**, Suyin, Celestia, the new knight Anselm, **Eva's true form**, **Mor's true form (the wolf)**.
    - Tansy's ribbons: filmed at idle, walk, run and attack before READY; the READY says how they move.
    - Amarante, "The Red Ribbon", hero key `Amarante` (`work/redblade-owner-2027-01-01/`): takes Severine's place. Card and faces may go in early under that key, never repainted, without breaking the build. Model: long sword at real scale, stockings are not trousers, bones for every tassel, ribbon, braid and the fur-edged coat tail, all filmed moving. Severine's model and pictures leave in the same release, not before.
    - Eva's true form (`work/twin-black-owner-2027-01-01/sheet.webp`, `Teams/confirmed/twins.md`, top): exactly as drawn, bones in the long wavy hair and the long dress, bare legs. She keeps her weapons. **Working wings**, white and gold, with feather bones (more than 550 bones allowed for them): fold, open, beat; at idle, moving, in the leap and in the slam. The wing animation is ours too. Film before READY.
    - Mor's true form, the wolf (`work/twin-wolf-owner-2027-01-01/sheet.webp`, `Teams/confirmed/twins.md`, top): as drawn, at the wolf's present size in the game, no thinner than the sheet (the owner found the old one "slim and weak"). The smoke mane and the fire move as effects, with bones in mane and tail, no stiff solid shapes. Film it moving.
  - **Amarante's card is in** (`work/redblade-owner-2027-01-01/make_card.py`; `Assets/Art/amarante`, `Cards/amarante`): card, faces, fight pictures, not repainted, on the muted red ground of Severine's card. Her four skill squares are Severine's until her own are painted (`Tools/cards.py`). Whoever adds the hero key also adds her to `Faces` in `HudBook.cs`. Not seen in Unity.
- **Owner, 1 January, "this part still stif"**, then named: "tansy. In the image I capture, 2 floating ribbon b2 her still stiff" (crop `D:/AnimeArt/HeroGacha/work/owner-feedback-2027-01-01/stiff.png`): the two teal halves of her cloak. They have 54 bones (9 chains of 6). Since `7f1721e7` they hang more loosely, stream when she goes and stir when she stands (`Cloth.cs`, `light`; only her cloak has that many rows, Nashira's stays as it was).
- **First Unity turn, 04:00:** build, stand, walk, run there and back, heal: seen, good. Unity took 3.7 GB. "Holy shot" and "Sanctuary" are not names of the playground any more: use "Bottle shot". Second turn: `turn2.sh`, results `run2.txt`, `side2/`.
- **Game checks of the first turn** (`touch celeste,areas,pages`, results `work/model-152/checks/`): 119 lines ok, 5 WRONG: the team columns after the test, the mail page without Back (twice, and the sum line), Sanctuary lets 38 % through to the ally. This branch changes none of that code; not compared with a run of `main`. The pages of Tansy, Reinhart and Suyin with the new cards: seen, good. The three faces at the foot of the page (fierce, calm, smiling) show one and the same face on every new card, because a card is never repainted: open for whoever makes card art.
- **Second Unity turn, 04:12** (`side2/`; pictures `unity4.jpg`, `unity5.jpg`): stand, walk, run there and back, bottle shot, fall. Good, but the ribbons moved too little when she stands (about 6 cm at the tip), and the dress of a lying Tansy stood open like a barrel. Both mended: `e10.py` (more air, about 19 cm) and `e11.py` (`Cloth.cs`, `sunk`: what lies above her legs comes down onto them). Simulator afterwards: skirt 0 of 12 WRONG, attacks 0 WRONG, vow ok, coat 4 WRONG as before (a sleeve up to 7 cm in the trunk for a moment in a throw or a fall). `next.sh` puts them in and starts the third film (`turn3.sh`, `run3.txt`, `side3/`).
- **Lin:** worker on `claude/model-152-lin`, third round seen (`work/model-152-lin/c.jpg`), close to the sheet; told: free eye in profile, rounder braids, side hem, commit its log.
- **Third Unity turn, 04:20** (`side3/`; pictures `last-side.jpg`, `last-game.jpg`), with both cloth changes (`bc36dcd4`): stand, walk, run there and back, bottle shot, fall, from the game camera and from the side. The ribbons: standing they drift back and forth and lift at the tips; walking they swing behind her; running they stream back and wave, each half by itself; in the throw they swing out and settle. The dress of a lying Tansy lies on her legs, a small opening at the boots stays. **Tansy is READY.** Not done: a run of the whole game check list, the phone, frame time in Unity (the simulator says about .6 to .8 ms a picture for her cloth, about three times Lielle's).
- **Unity runs without sound** (owner, 1 January): use `work/model-152/turnx.sh <name> "<film words>"` through `heavy.py`. It takes `Assets/Editor/QuietRuns.cs` from `claude/fight-153-2fa4dd` once it is there, else a temporary mute of its own. **Reinhart's model begun** after Tansy's READY.
- **Cards done, not repainted:** Reinhart (`0f2844c4`) and Suyin: card, story faces, small faces and fight pictures, cut by `make_card.py` in their `work/<hero>-owner-2027-01-01/` folder, `Tools/cards.py` and `Tools/face_cut.py`. Every mood has the same face until the owner draws moods. For whoever makes skill art: Reinhart's skill squares still show the old wooden shield; his new one is steel.
- **Lin:** a worker builds her on `claude/model-152-lin`, log `Teams/log/model-152-lin.md`, pictures `D:/AnimeArt/HeroGacha/work/model-152-lin/`.
- **Plan:** 1 [x] compare with the sheet; 2 [x] model, build `g` in `Assets/Tansy` (475 bones); 3 [x] orange eyes; 4 [x] skills, two markers, checks changed; 5 [x] moves drawn and checked in `Tools/sim`; 6 [ ] Unity turn, waiting for 5 GB of free memory; 7 [ ] READY.
- **Seen in Unity:** see below.
- **Next step:** `python -I .claude/scripts/heavy.py "model-152: Unity Tansy" -- bash D:/AnimeArt/HeroGacha/work/model-152/turn.sh`, then read `run.txt`, `side/`, `wide/`, `checks/` in that folder. It stands, walks, runs 6 m and back, shoots, heals.
- **Score against the sheet: about 90 of 100.** An estimate by eye, piece by piece, from `D:/AnimeArt/HeroGacha/work/model-152/g.jpg` (sheet above, model below) and `g-heads.jpg`; nothing measures it.

| Piece | Score | Difference from the sheet |
|---|---|---|
| Hood | 88 | rounder at the back, without the soft folds there; a small notch in the rim over the forehead; the lace is a plain toothed band |
| Face and eyes | 90 | rounder chin and cheeks, as with our other heroes; in profile more hair lies over the cheek and the ear is hidden |
| Fringe, side hair | 90 | parting and turned-out ends are there, fewer single strands |
| Braids | 85 | simpler lobes and ends. The sheet contradicts itself: behind her in the back view, in front of her in the three others; built in front |
| Short cape, cowl | 90 | front edges shorter, fewer folds |
| Shoulder diamonds | 92 | less engraving |
| Brooch | 92 | simpler gold |
| Sleeves | 90 | simpler gold pattern |
| Gloves | 93 | the cut-out is smaller |
| Belt, strap, ring | 93 | no stitching |
| Satchel, flask | 90 | satchel boxier, flask stands further out |
| Chain, tassels, green drop | 90 | bigger links |
| Dress | 94 | fewer painted folds |
| Gold on the dress | 92 | simpler curls |
| Torn cloak | 86 | the ends are straighter, no holes |
| Boots | 88 | no seams, no notch in the cuff |
| Colours | 94 | |

- **Moves** (`moves-run-turn.png`, `moves-heal.png`, `moves-fall.png` in the same folder, drawn by the simulator with the game's own cloth and hair code): skirt 0 of 12 WRONG (5 of 12 before), Lielle 0 of 16, Eva 0 of 20 and Mor 0 of 20 (these two before the last two changes to `Cloth.cs`, which only touch dresses below the shin), attacks 0 WRONG, vow ok. **Still WRONG:** `coat` 4 of 8, in "thrown up" and "knocked down": a sleeve goes up to 7 cm into her side for a moment (the old body: 8 WRONG).
- **Changed on the way:** `Cloth.cs`: a closed dress down to the shins is laid round her legs in a fall, and its front no longer flies up in a run. `PosesSkills.cs`, "rebirth": her raised arms went through the hood, now they are held wide.
- **Cost:** her cloth takes about .6 ms a picture in the simulator, Lielle's .2.
- **Skill plan (draft words, the UI writer replaces them):**
  - Third Remedy (every third attack): the ally with the lowest health is healed 3% of full health a second for 5 s, in place of 8% at once and a 6% barrier. No ground marker.
  - Herb Screen: the damage reduction buff, 4 defense stacks for 5 s on every ally within reach (was 5 stacks on two). Cleanse stays; the push and stun stay around Tansy only. Own marker: a ring of herb leaves (new `Areas.Add`), used by nobody else; the petals stay for Celestia, who comes back. Unbroken Vow uses the petals too today.
  - Code: `Celeste.cs` (numbers, texts), `HolyHero.cs` (Gleam, Cover, Hallow), `HeroAreas.cs:28`, `Areas.cs`, `Area.shader`, `Glossary.cs:130`, checks `HolyCheck.cs`, `AreaCheck.cs:34`, `WordCheck.cs:15`, `PlayCheck.cs`, `Crush.cs:97` (reads SanctuaryStacks), sims `Tools/sim/Game.cs:33`, `Attacks.cs:10`.
- **How:** quick build and turnaround, 38 s, 1.1 GB: `python -I .claude/scripts/heavy.py "model-152: Blender" --need 2.5 -- sh D:/AnimeArt/HeroGacha/work/model-152/quick.sh <name>`, then `heads.py <name>`. `build.sh` also draws the posed pictures (110 s, run it in the background). Unity turn: copy `work/lielle-151/turn.sh`, change hero words to `healer`. ComfyUI on port 8188 belongs to somebody who is using it: leave it.
- **Known differences from the sheet:** the sheet's back view shows the braids behind her, its front and both sides show them in front; built in front. The hood is rounder at the back.

## Reinhart (1 January 2027)

- **Sheet:** `D:/AnimeArt/HeroGacha/work/reinhart-owner-2027-01-01/sheet.webp`. Builder: `Tools/make_reinhart.py`, `Tools/reinhart_parts.py` (written anew, everything in places read off the sheet). Build and compare in one minute: `bash D:/AnimeArt/HeroGacha/work/model-152/go.sh <name>`, result `r-<name>.jpg` (sheet above, model below), `r-<name>-heads.jpg`. The build in the game is `g`: 389 bones, fight body 49,226 triangles, close body 91,944, no open edges.
- **Decided where the sheet contradicts itself:** knee plate and greave only on his right leg (front view and card; the side views show them on both). The satchel hangs on his right although the right side view leaves it out. On his left the small bag and, from the card, the knife in its sheath.
- **The coat is open over his right leg.** Its eighteen chains go from one front edge round to the other; `Cloth.cs` (`parted`) lets it swing and lie on the legs like a closed skirt, without joining the two edges. `coat who=reinhart` now plays his own moves (before, it played Lin's): 0 of 12 WRONG, the old body 3 of 12. In the stance the hem moves at most 1.6 m/s; as loose strips it twitched at up to 12.7 m/s.
- **The sword** is as long as on the sheet (1.42 m in the grown file, tip 1.227 from the grip); `RapierHand.cs` knows the new length.
- **Checks:** compile clean; `oath` ok; `blade` plays only Lielle: 10 of 94 WRONG, the same runs as before the change of his sword; `coat` ok.

- **First Unity film, 05:23** (`run-rein-g.txt`, `rein-g/`, pictures `rg1.jpg` to `rg3.jpg`): coat, sword and shield good in all moves. Faults: single tufts stood up like horns in blows and falls, steel and coat came out as one white, the fist came through the shield, Stand Fast and Unbroken Wall had no pose at all. The owner said the same of the stance: "fix weird hand and sword carrying. fix poor out" (`STATE.md`).
- **Mended in `2fb71931` (build `h`, 407 bones):** the sword hangs low at his side, clear of the shield (`ReinhartMoves.cs`, `Stance`, `Guard`); the shield turns about his fist (`HeroOath.cs`, `ShieldGap_`); steel, coat, leather and red darker, measured on the film; short hair stands by itself (`Sway.cs`, `cropped`); a pose for each of his two skills (`ReinhartMoves.Casts`: shield up and down, sword up and into the ground); the simulator gives him sword and shield (`Tools/sim/Unity.cs`, `Draw.cs`). Checks: compile, `attacks` 0 WRONG, `oath` ok, `coat` 1 of 18 WRONG (the first picture of a throw to the left, 5 cm, gone at once).
- **Score against the sheet, about 90 of 100** (by eye, `r-h.jpg`, sheet above, model below):

| Piece | Score | Difference from the sheet |
|---|---|---|
| Hair | 90 | the dark shaved part is a little higher at the sides |
| Face | 89 | chin a little rounder, ears about 6 mm too wide |
| Collar, shirt | 92 | fewer folds |
| Breast and back plate | 91 | softer lights, fewer scratches |
| Shoulders, arms, gloves | 91 | elbow plates a little smaller |
| Belts and bags | 90 | the low belts stand off a little at the hips; the satchel is also seen in the left side view |
| Coat | 90 | the ornaments in the corners are simpler |
| Trousers, boots, greave | 91 | the knee plate is mostly hidden from the side |
| Greatsword | 93 | |
| Shield | 92 | the owner's sheet shows deeper scratches |
| Colours | 90 | steel and coat darker than drawn on purpose, because the light of the game makes them bright again |

- **Cards, 1 January:** Solenne, Celestia, Anselm and Isveig, from the owner's pictures, not repainted. Scripts: `D:/AnimeArt/HeroGacha/work/mage-owner-2027-01-01/make_card.py` and `D:/AnimeArt/HeroGacha/work/place_card.py` (they take scraps of the old background out of the see-through mask, and Anselm's spear, cut off in the drawing, fades at its top). Solenne's skill squares are Nashira's until fire pictures are painted; Celestia and Anselm have none. The twins' card followed, see below.
- **Lin, version j** (`e7511b49`, joined): fringe off her eyes, 438 bones. Film with Reinhart's second one.
- **Solenne:** worker on `claude/model-152-solenne`, log `Teams/log/model-152-solenne.md`, pictures `D:/AnimeArt/HeroGacha/work/model-152-solenne/`. Still mine: her key in place of Nashira's in the code, together with the story branch.
- **Waiting:** version 1.51 is being released, other heavy jobs are held until then. `after151.sh` waits for it and films Reinhart (`rein-h/`) and Lin (`rein-h-1/`) in one silent turn.
- **Reinhart, colours once more (build `i`, not built yet when this was written):** steel a little greyer with brighter lights, coat a little warmer (`Tools/make_reinhart.py`). `after151.sh` builds it first, puts it in, then films; if the build fails, `h` stays in and is filmed.
- **Swap of a hero in the code:** `python Tools/swap_hero.py . Nashira Solenne` (add `dry` to only count: 96 words in 43 files), later `Severine Amarante` (105 words in 46 files). It renames in game, editor, simulator and tools, moves the skill squares and takes the old body and card away. It never touches the text files; those are the writers'. Tried only as `dry` so far. Run it when the new body is in `Assets/<Name>` and works, never while a film is waiting in this folder.
- **Reinhart's hands once more, seen close in the simulator** (pictures `hand/all.jpg`, `hand/run.jpg`): the fist behind the shield was open with its fingers up, now it is closed (`RapierHand.Close`); facing left the blade ran behind the shield, now it points up past it (`ReinhartMoves`, `Stance` and `Guard`, west); running with the guard up the blade pointed straight ahead behind the shield, because `Fighter.Carry` dropped where a guard points the blade (`Shielded_`). The knee plate hung in the air before a bent knee: its lower end now stays on the greave (`Tools/reinhart_parts.py`); this needs the Blender build `i` and has not been seen yet. Checks on body `h`: compile, `attacks` 0 WRONG, `oath` ok, `coat` 1 WRONG and `blade` 10 of 94 WRONG, both as before. Not seen in Unity. When he is done: send the coordinator a picture from the game camera.
- **1.51 takes `b02630a6`** (told Release lead 151, 1 January): Tansy, Lin `j` (not seen in Unity by us, Release lead asked to look at her eyes), cards of Reinhart, Suyin, Amarante. Everything later goes into the next version. No Blender or Unity from us until 1.51 is out; the worker on Solenne has the same order.
- **New at the end of the queue** (coordinator, 1 January):
  - **Twins**, `D:/AnimeArt/HeroGacha/work/twins-owner-2027-01-01/`, `Teams/confirmed/twins.md` top: new bodies for both at the proportions of the sheets, white with scythe and halo, black with horns and bow, built together with the angel and the wolf. Card and faces may go in early, card never repainted. Which sister fights how is open with the owner: build looks and weapons, do not change the kit.
  - **Isveig**, after the twins, `D:/AnimeArt/HeroGacha/work/isveig-owner-2027-01-01/`: as drawn (barefoot, bandages, chains, horns, ears, tail, hair of two colours, two chained ice axes at real scale). Under the open sides of the dress plain dark briefs or short wraps, solid cloth, so that nothing shows in any move or from any camera; no body physics beyond hair, cloth, chain and tail. Her card is in already (`3f16e8e9`).
- **The twins' card is in** (`Assets/Art/evamor/card.png`, by `place_card.py evamor`, not repainted; the maker's star and black drops of the old background taken out of the see-through mask). Faces, fight sheet and hero page cut anew (`Tools/evamor_art.py`: Eva is the black sister, Mor the white one). `HudBook.Faces`: new places for Evamor (both sisters in the narrow card) and Isveig; compiles, not seen in Unity. Until the new bodies are built the fight shows the old ones. Old cards: `card-old.png` in the two work folders and Git.
- **Solenne, 06:20:** scripts ready (`2b992349` on `claude/model-152-solenne`), seen only in a plain preview, scores there 75 to 90 (`mock/h-all.jpg`, `h-head.jpg`). Not built in Blender. The worker is on a second preview round (side locks, braids, curls, flower, folds, sandals, `NightHands.Fits`). Then `go.sh a` once 1.51 is out.
- **1.51 is out and merged here** (`2387554d`, 1 January 06:24). `main` has Reinhart's old model; this branch keeps the new one and blade length 1.227 in `RapierHand.cs`. A trial merge into `main` keeps both, so a plain merge of this branch is enough.
- **Old Reinhart body with the new `Cloth.cs`:** 3 of 12 WRONG in `coat` (Attack 2 right 6.3 cm, knocked down right 2.8 cm, left 2.5 cm). With the `Cloth.cs` of 1.50 exactly the same 3, so they are not new. Gone when the new model ships.
- **Reinhart, build `i` is in the game folder** (`5a7c33e8`): 1 of 12 WRONG in `coat` (thrown up left, 5.1 cm). Film of him and Lin in one silent turn: `rein-i/` and `rein-i-1/`, result `run-rein-i.txt`, waiting for a heavy slot.
- **Reinhart's outfit, builds `j`, `k`, `l`** (`r-<name>.jpg`), not in the game folder: `j` folds hardly seen; `k` corner knot good as one flat piece, but the short folds under the belt and on the shirt looked like stains; `l` keeps the knot, takes those two away and makes the long folds softer. Put `l` in only if it looks better than `i`, then run `coat`, `attacks 4`, `oath` and film again.
