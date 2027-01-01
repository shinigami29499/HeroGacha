# Fight team

Written by the Fight team lead only (rules: "Teams" and "Write it down as you go" in WORKING.md). Older text was cut on 30 December 2026; Git keeps it (`git show 4cdec1ec:Teams/fight.md`).

- **Held by:** Claude Fight lead `orca_session_id:51637b1f-06b3-41c3-aa44-a6aee8f35d01`, worktree `fight-attack-tune`, branch `claude/fight-attack-tune`, since 30 December 2026. Coordinator: `orca_session_id:eacae95c-6600-42bb-b00d-581118090b53`.
- **Area:** rules, skills and numbers of the heroes, bodies in the fight, camera, playground, the systems behind the screens, their checks. Effects belong to VFX, blessings and the speed of play to the Gameplay lead (their balance to us), the story to the Story lead, screens to Interface lead 2.

## Now (1 January 2027): heroes place themselves, no position gives anything, the sisters are two heroes and have changed weapons (`claude/fight-154-6d73d8`)

- **Owner:** "remove drag drop. remove stat boos per position. hello picked now auto take best position / twin count as 2 hero. their stats is boosted and display separtedly" (`Teams/confirmed/team-and-monsters.md`).
- **Positions:** the rule and the calls for the pages are in `Design/COLUMNS.md`. Position bonuses are gone from the fight, the simulator, the saves and the glossary.
- **The sisters:** two places, each with her own health, mana, signs and card. What I chose where the old rules rested on one bar is in `Teams/confirmed/twins.md`, "Newest: two places".
- **Weapons:** they follow the owner's new art. Mor, white, fights by hand (scythe), Eva, black, shoots the bow. The first two skills went with the weapon; the ultimates and the true forms stayed with the sister. Details: `Teams/confirmed/twins.md`, `Design/EVAMOR.md`.
- **Their numbers:** Mor has 165 health and Eva 75, together as much as two heroes of their classes, and both have the full attack of their class (before: 85 by hand, 35 with the bow, attacks at 80 %). The wolf has 150 health (before 120), the angel 180 (before 150), both attack in full. Skills and ultimates are unchanged. With this split Eva falls first about as often as Mor (28 to 37), so both true forms are met.
- **Win rates** (simulator, AUTO, chapter strengths not changed; one value is give or take 15 to 20):

| Won, in % | 4 | 8 | 10 | 12 | 15 | 20 | 29 | 36 | 51 | 67 | 81 | 96 | endless, round |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| five heroes, before | 96 | 71 | 92 | 54 | 42 | 96 | 83 | 54 | 71 | 54 | 58 | 83 | 11.5 |
| five heroes, now | 88 | 4 | 67 | 33 | 8 | 92 | 33 | 38 | 29 | 38 | 29 | 75 | 11.4 |
| seven heroes, before | 100 | 96 | 100 | 92 | 71 | 100 | 100 | 100 | 100 | 100 | 100 | 100 | 16.2 |
| seven heroes, now | 100 | 58 | 100 | 88 | 50 | 100 | 100 | 100 | 100 | 100 | 100 | 100 | 14.9 |
| five with the sisters, before | 88 | 75 | 83 | 88 | 54 | 92 | 75 | 71 | 83 | 69 | | | 13.1 |
| five with the sisters, now | | 71 | | | 54 | | 58 | 71 | | | | | 12.9 |
| six with the sisters (seven places), before | | 79 | | 79 | 83 | | 100 | 100 | | | | | 14.2 |
| six with the sisters, now | | 88 | | 88 | 88 | | 100 | 96 | | | | | 14.2 |
| four with the sisters (five places), before | | | | 83 | 71 | | 12 | | | | | | 10.3 |
| four with the sisters, now | | | | 29 | 25 | | 0 | | | | | | 10.4 |

  Five is Lin, Severine, Lielle, Nashira, Tansy; seven adds Reinhart and Isveig; 24 fights a value, 32 for endless. **What it says:** without the position bonuses everybody is weaker, and a team of five feels it most, above all in chapters 8, 15, 29 and 51. A full team of seven still wins nearly everywhere except in chapters 8 and 15. The stronger sisters make up for the lost bonuses in a full team: she wins there as often as before. Chapters 8, 15 and 29 are the ones to look at if they shall be tuned again.

- **Seen in Unity** (silent, 1 January 2027, pictures in `D:/AnimeArt/HeroGacha/work/fight-154/`, parts "bottom row", "teams", "columns", "playground", "pages" together with the interface branch): both sisters with their own card, body and weapon, wolf and angel and their skills, team page with 5 / 7 and x2 for Evamor, saved teams, places at the start of a round; no shader or script error. The parts "playground" go through Lin and Tansy only; Evamor's playground ran in the simulator (`yard`). Not tried on a phone.
- **For Interface** (from "pages"): on Evamor's hero page "Movement speed" runs under its number "5.6 m/sec"; on the team page a pick tile reaches 57 past its edge, once; "home" is 6 too high; "mail" has no Back by this check.
- **Words:** the skill texts, the help and the playground are in (`04ac6837`, from a UI writer). **Still open: the two voice lines of Evamor and the patch lines below.**
- **Drafts for the UI writer** (as sent; see "Words" for what is in):
  - Patch lines: "Heroes now take the best place in the team by themselves." / "Places in the team no longer give stats." / "Evamor's two sisters now count as two heroes: each has more health, hits harder and has her own card in the fight."
  - Patch line: "Evamor's sisters have changed weapons: Mor now fights up close, and Eva shoots the bow."
  - `Kit.cs`, Follow My Arrow, last line: "[on:Eva:] break free of every state and dash to it." must name Mor.
  - `Kit.cs`, Black Veil: "Mor dashes to the enemy with the most others around it and holds it for [n:@veilhold s].\nEva is [safe:invulnerable] while she shoots [n:@veilvolleys] volleys there." The rest stays.
  - `Kit.cs`, Call Her Down: "Choose a place up to [range:@callfar m] away. Eva marks it with a dark arrow, takes the angel's shape, flies up and comes down there." The rest stays.
  - `playground.txt`: Black Veil "Mor holds an enemy in place while Eva rains black arrows around it."; Follow My Arrow "Mark an enemy with an arrow, and Mor dashes straight to it."
  - `voices.txt`, Evamor: the line "veil = I've got this one! Hurry! | I never hurry." is spoken the wrong way round now, because Mor holds the enemy and Eva shoots. It could be "Hold that one for me, Mor! | It is not going anywhere." "What are you aiming at?" could be "What are you pointing at?".
  - Help, card Twinsoul: "Eva goes for those who fight from afar. Mor shoots assassins first." could be "Mor goes for those who fight from afar. Eva shoots assassins first."
  - Help, card Round, two lines that are wrong now: "They go back to their columns." could be "They go back to their places."; "Tap Heroes in the pause menu to change their columns." could be "Tap Heroes in the pause menu to change the team."
  - Help, card Twinsoul: "Two sisters fight as one hero, in one place of the team." could be "Two sisters who are picked together and take two places in the team."; "Eva stands in column 1 or 2, and Mor in column 2 or 3." could be "Mor stands behind the front, and Eva at the back."
  - Help, three tips about places nobody can choose any more: Warrior "Starts in column 1 or 2." and "Put a warrior in column 1 to meet the enemies first."; Healer "Starts in column 2 or 3." and "Put your healer in column 3, behind the others."; the card with "Put a warrior in column 2 to guard your healer." They could be "Stands in front." with the tip "Take a warrior or a knight along, so that the enemies meet them first.", and "Stands at the back." without a tip.
  - `screens.txt`: nothing uses `team.hint`, `call`, `choose`, `full`, `wrong`, `gives`, `now`, `later` and `moved` any more (Interface lead 153).
  - The card "Columns", the four words about columns in the glossary and the line "In column 3 it fills ... faster." under Mana are taken out, because nothing of them is true any more.
- **For the Story lead:** `chapters.txt` line 667 has "Mor sat a little apart with her bow across her knees". With the new art the bow is Eva's and Mor has a scythe. The story is on hold, so nothing was changed.
- **For the Model and the Motion lead:** Eva's new body should bring a bone named `Bow`; until then the bow of smoke lies in her hand without one. Mor's scythe needs a bone, a shape and key poses of its own; until then she fights with two blades of light.
- **Follow-up, not from this change:** `stacks 4` in the simulator has 6 WRONG lines, the same ones as before it. Not looked into.

## Now (1 January 2027): teams of seven, packs of three, no limit on monsters (`claude/fight-153-2fa4dd`)

- **Owner:** `Teams/confirmed/team-and-monsters.md`.
- **Team size** is `Amounts.TeamMost` (7), the only place. A new player still starts with the five usual heroes, places 6 and 7 are empty. A column still takes three; the one team with seven bodies who fight close by (six melee heroes and Evamor) puts a fourth into one column.
- **Saves:** places 0 to 4 and Mor stay where they were, the new places come after them (`Formation.Filed`). Old saves and saved teams load as before. If somebody goes back to an older version and changes the team there, heroes 6 and 7 of it are lost.
- **No limit:** the 8 on the field and the 40 in a round are gone. The first eight (a pack counts as one) walk in as a team, the rest follow at once, one every .22 s. A squad of the Bright Guard keeps its size of 6 to 10, because its line is built for that.
- **Packs** (`FoePack.cs`): the plain fighter, the assassin and the thrower of the Gloam come as three. Each is 75 % as tall and has 45 % of the health and of the damage; it pushes and staggers less by the same share. Big and alone stay shield bearers, the warrior who breaks up dashes, giants, mini bosses and all soldiers.
- **Crushing blows:** small ones strike none. Where they are struck (endless from round 3, chapters whose giant has a name), one fighter in eight stays big for it. In endless they come less often: about 10 a run instead of 14.
- **At once on the field** (simulator): round 1 about 18, round 5 about 30, round 10 about 48, round 20 about 96.
- **Win rates** (simulator, AUTO, 18 fights each on 14 chapters; chapter strengths not changed; one chapter is give or take 20, the mean about 5):

| Chapter | 1 | 2 | 4 | 8 | 10 | 12 | 15 | 20 | 29 | 36 | 51 | 67 | 81 | 96 | mean |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| five, before | 100 | 100 | 72 | 78 | 78 | 78 | 61 | 94 | 78 | 83 | 72 | 83 | 56 | 83 | 80 |
| five, now | 100 | 100 | 100 | 78 | 100 | 78 | 61 | 94 | 78 | 56 | 78 | 56 | 39 | 67 | 78 |
| seven, now | 100 | 100 | 100 | 83 | 100 | 100 | 89 | 100 | 100 | 100 | 100 | 100 | 100 | 100 | 98 |

  With five the mean is as before, but early chapters are easier and those from about 36 on harder. **With seven (Lin, Severine, Lielle, Nashira, Tansy, Reinhart, Isveig) the story is won nearly always.** Endless on level 20: five fall in round 11.5 (before 11.8), seven in 15.9.
- **Cost of a picture** (Unity editor, 1920 x 1080, Ultra, RTX 3070, a fight full of effects in which nobody falls, middle value; other jobs ran on the PC at the same time):

| Fighters | ms a picture | triangles | draw calls |
| --- | --- | --- | --- |
| 5 heroes, 8 enemies (the old most) | 19.8 | 2.1 million | 441 |
| 5 heroes, 32 enemies (round 5) | 22.9 | 3.0 million | 564 |
| 7 heroes, 32 enemies (round 5) | 29.5 | 3.5 million | 713 |
| 5 heroes, 62 enemies (round 12) | 31.7 | 4.1 million | 776 |

  Two more heroes cost about as much as 30 more small monsters. Not measured on a phone and not in a finished build.
- **Seen in Unity** (pictures in `D:/AnimeArt/HeroGacha/work/fight-153/`): packs read well beside the big ones, seven hero blocks fit the bottom row, no shader error. From about 60 enemies on, their bars and signs lie over each other in the crowd.
- **Dark star before the round:** Nashira may cast it while both teams still walk in, and it draws the enemies away from their places. This was so before the packs. Open: whether heroes should wait for the round to begin.
- **Runs without sound** (owner, 1 January 2027): `Assets/Editor/QuietRuns.cs` holds `AudioListener.volume` at 0 in batch mode and leaves an editor with a window alone. Not `EditorUtility.audioMasterMute`: Unity keeps that in the settings all its editors on this PC share. A build started with `-demo` mutes itself (Autopilot.cs; not tried in a build). In a silent run Unity does not work the sources out, so the music check judges only their playing and volume and says so; whether a new track really gives a sound needs one run with sound.
- **Next, if the owner wants the story to stay a challenge with seven:** set the chapter strengths for seven heroes. Not done, as told.
- **Drafts for the UI writer** (nothing is in the game): patch lines "A team can now have up to 7 heroes.", "Small monsters now come in packs of three, each smaller and weaker.", "All monsters of a round now enter without waiting."; help card Round: "Small monsters come in packs of three."
- **For Interface:** `HudTeams.cs:14`, `:20` and `HudChapters.cs:176` still count five places.

## Now (1 January 2027): Tansy heals by the second and lowers damage (`claude/fight-152-8e7f94`)

- **Owner:** "focus on life per sec regeneration and damage reduction buff". Two of her skills are new, their names stay; passives and ultimate are unchanged.
  - **Third Remedy:** every third attack heals the ally with the lowest health 3.3 % of full health a second for 4 s (before: 8.8 % at once and a barrier). A new one on the same ally starts the time anew and never heals faster.
  - **Herb Screen:** cleanses all heroes and gives each 3 defense stacks (30 % less damage) for 5 s, every 10 s. When she uses it by herself is as before. It no longer pushes or stuns and gives no immunity. A crushing blow takes 30 % less under it (before: half).
- **Ground markers:** neither skill draws one. The leaf ring at the feet stays with her ultimate alone.
- **Kept for Celestia:** Third Light and Sanctuary are still in the code; a kit with `second = Second.Sanctuary` has them. No hero has it now, `HolyCheck` and `AreaCheck` switch it on for their part.
- **Balance** (simulator, AUTO, default team, chapters 10, 20, 36, 66, 96, 64 fights each): 71 % before, 73 % now. With 4 % and 6 s it was 82 %, with 3 % and 6 s 79 %.
- **Drafts for the UI writer:** the two texts in `Celeste.cs`, three lines under Tansy in `playground.txt`, the Herb Screen line under "Crushing blow" in `help.txt`; a patch line.
- **For Sound:** `CelestiaSanctuary` still has the low push in it, but Herb Screen pushes nobody now. **For VFX:** `HolyArt.Screen` (leaves round each hero, 1 s) is new, seen in `Tools/look/run.sh screen` only.

## Now (31 December, improvement round): skill texts, free-mode rewards, 16 chapters (`claude/fight-lead-20261231b`)

Fight lead of the brief `lead-fight-improve`, worktree `fight-lead-1231b`. Holds `claude/fight-lead-20261231`.
- **Skill texts** checked against code and simulator for every hero: they match. Mended: Suyin's ordinary hits now renew Measured Cut, as the text says. Four checks were out of date and are mended.
- **Rewards while upgrades are free:** daily gift 1 ticket; missions for rounds, giant, level up 30, 40, 30 gems (100 = 1 ticket). The missions page wallet does not show gems yet (Interface, `HudTasks.cs`).
- **Chapters:** survey of 3 to 102 with the default team (32 fights each), mean 65 %; the 16 outside 45 to 85 % set again. Tool: `D:/AnimeArt/HeroGacha/work/fight-retune-1231/retune.py <worktree>`.
- **Isveig and Suyin, not changed:** still about 12 under. More ice shell and a faster draw, then 20 to 30 % more damage, moved nothing beyond noise. Isveig lacks what Lin has in her dome and evade: the next try would be a new effect, which needs a text.
- **Not seen in Unity.**

## Now (31 December, morning): mini boss chapters, check mended, balance with the new heroes (`claude/fight-lead-20261231`)

Fight lead of the brief `lead-fight-2026-12-31b`, worktree `fight-lead-1231`. Coordinator: `orca_session_id:b86d1192-7577-4fd6-84d9-d7422caa7de6` (write to it with `orca orchestration send`; SendMessage does not reach that address).
- **Done, merge_ready sent** (`ba2f5d16`): starts of chapters 8 (11.25), 12 (12), 62 and 64 (14.5); chapter 15 left. The `evamor` check's two faults were the check's.
- **Balance done** (simulator, AUTO, chapters 10, 20, 36, 66, 96, 64 fights each, a value is give or take 12): mean of the team with Lin 75 %; with Isveig in her place 37 before, about 63 now (strike 2.2, might 1.6); with Suyin in Lielle's place 51 before, about 62 now (strike 1.8, might 1.5); Reinhart needed nothing. Base stats of the class are kept (Isveig's brief): 1.5 times the health gave about the same 63 and was dropped.
- **Left:** both are still about 12 under, most in chapters 66 and 96, and are the first to fall (lowest hero 0 %); a next step would be her own survival skills (Isveig's ice shell, Suyin's passive), not class stats. The team with a Ranger instead of the Mage is about 10 weaker (not touched). Chapter strengths are not retuned. Nothing seen in Unity.

## Now (31 December, after 1.47): the knights (`claude/priceless-dewdney-f5f41d`)

- **Rules** (`HeroOath.cs`, "the class"): Severine and Reinhart only walk; the class passive replaces Steady Shield for them (up to 50% less damage, full at 20% health; cleanse there, then 20 s rest). Reinhart answers a blocked blow (riposte damage, mini stun); Severine's riposte already did. His leap into a blow is a shoulder bash. Eva with the spear is unchanged.
- **For Model:** the bash is the strike with pose `shoulder` (recording `hit3` until a key pose of that name exists); the counter calls `Acts("counter", ...)` and moves nothing yet; the ghost trail is yours.
- **For the UI writer** (drafts, Kit `Own` of Severine and Reinhart, both still say "Steady Shield"):
  - Severine: `[on:As health drops:] take up to [n:@knightmost%] less damage, in full at [n:@knightlow%] health.\n[on:On falling to @knightlow% health:] [cleanse:cleanse] herself.\n[dim:Once every @knightrest s.]`
  - Reinhart: the same with "himself", and a last line `[on:After a block:] strike back and [mini:mini stun] the attacker.`
  - The passive needs a name. Severine's parry text already covers her counter; check that it names the mini stun.
- **Checked:** `compile.sh`, simulator `oath` (new knight rules) ok, `attacks` 0 WRONG; `parry` and `locks` WRONG lines also come on `main`. No saved key changed. Not seen in Unity; `katana` not run; balance not measured.

## Now (31 December): Tansy takes Celestia's place (`claude/fight-tansy`, holds `claude/fight-assassin` and `claude/story-tansy`)

- **Same saved key** `Job.Healer` (`healer`): teams and upgrades of Celestia are Tansy's with nothing converted.
- **Rules and numbers unchanged** (the class is still `Celeste.cs`, `HolyHero.cs`; only names in code). She still walks and stays back.
- **Not holy:** effects green (`Holy.shader`, new `Look.Herb`, plain ring in place of the light sign and feathers), her shot prints a plain number.
- **Gone:** Celestia's body, art, cards, staff code (`HealerBody`, `HealerFighter`, `HealerMoves`, `HolyDress`), her Blender scripts, sim `staff` and `sleeve`. `HealerCloth.cs` stays: a cape and long dress can use it.
- **For Model:** `Resources/Tansy` from `Assets/Tansy` (menu Game / Build Tansy), no staff. `Arena.Of` gives the plain body until then.
- **Drafts for the UI writer:** skill names Third Remedy, Herb Screen, Last Draught, Wake-Up Draught, Bitter Leaf and the texts in `Celeste.cs`; moves "Bottle shot", "Shove" in `playground.txt`; `role.Tansy`, `about`. A patch line. Old lines in `notes.txt` name Celestia as history.
- **For Sound:** she still plays the `Celestia*` cues (light chimes). **For VFX:** effects are only recoloured. **For Design:** her three story faces are one face; skill squares are details of her drawing; `Design/cards/backgrounds.py` still imports the removed `celeste_card`.
- **Story lead, files that name Celestia** (not changed): `Design/story/` OWNER, OWNER-2026-12-30 (the owner's words stay), IDEAS, SIDE-STORIES, worlds/PLAN, NAMES, KINGDOMS, MAGE, WORLDS, STUDY, STORYMODE, HOLES, WORLD-CATALOGUE, WORLD, DARKWORLD, ENEMIES, WORLDBOOK, BOSSES, OURS. No game text does, except old patch notes. List: `git grep -n "Celest" -- Design/story`.
- **Not done:** not seen in Unity (hero page, list, story scenes, her effects). Sim `holy` has one WRONG (Sanctuary "petals let through") that the branch before it has too.

## Now (31 December): Suyin, the second assassin (`claude/fight-assassin`, on `claude/fight-reinhart`)

- **Name:** "Suyin" is a working one (not found in `Design/`), "The Quiet Road" her title; the Story lead gives hers. Renaming: the texts may change freely; the saved key is `Job.Wanderer` (`wanderer`), which says nothing of her name; `Kit.hero`, `Resources/Suyin` and `Cards/suyin` follow the name.
- **In the game:** `HeroGourd.cs`, Assassin class, check mode `gourd`. Card from the owner's `card-2.webp` (`Design/cards/suyin_card.py`).
- **Kit:** Measured Cut (attack: last blow -1 defense stack 4 s, up to 3, target only); Still Water Draw (rest 8 s: 40 damage and 2 s silence within 1.4 m, invulnerable while drawing); Unwatched Blade (20% more damage on an enemy who fights another hero); Three Crossings (charge 40: into the thickest group, 3 x 35 damage within 1.9 m, last cut 1 s stun, invulnerable); class passive Gathering Tide as Lielle.
- **Stand-ins:** plain body and common moves until the Model lead builds `Resources/Suyin`; skill squares are details of her drawing; no sounds or effects of her own.
- **For Model:** the body is loaded as `Resources/Suyin` (`Arena.Of`); sheet `D:/AnimeArt/HeroGacha/work/assassin-owner-2026-12-31/sheet.webp`.
- **Drafts for the UI writer:** skill names and texts (`Kit.cs`), `role.Suyin`. **For Story:** `title.Suyin`, `spoken.Suyin`, `story.txt` and `voices.txt` under Suyin.
- **Not done:** not seen in Unity; balance not measured; chapter strengths not retuned.

## Now (31 December): Reinhart, the second knight (`claude/fight-reinhart`, on `claude/fight-no-elements`)

- **In the game:** `Job.Guard` (saved key `guard`), Knight class, `HeroOath.cs`, check mode `oath`. Card from the owner's drawing (`Design/cards/reinhart_card.py`).
- **Kit:** Iron Rim (last blow: -2 attack stacks 4 s, mini stun); Stand Fast (rest 10 s: him and the 2 worst hurt get a 10% barrier and +2 defense 4 s, enemies within 1.4 m fight him 3 s); Sworn Word (hero under 35%: 12% barrier 4 s, once per 12 s); Unbroken Wall (2.4 m: 45 damage, 1.5 s stun, taunt 4 s; all heroes 15% barrier and +2 defense 5 s). Barriers are parts of his health.
- **Stand-ins:** the plain body and common moves until `Assets/Reinhart` exists (`Arena.Of` loads `Resources/Reinhart`); skill squares are details of his drawing; no sounds or effects of his own.
- **Not done:** not seen in Unity; balance of the roster not measured; chapter strengths not retuned.

## Now (31 December, after 1.38): the elements are gone (`claude/fight-no-elements`)

Owner, 31 December: "remove elemental system".

- **Gone:** `Elements.cs`, `HudElements.cs`, `Design/ELEMENTS.md`, sim `elements`; the signs on enemy bars, the page before a fight, the hero book and its filter, the recruit page, the help card; the `element.*` screen texts and `heroes.none`.
- **Stand-in:** Deep Study (the mages' passive, only about elements) is now 5 % more damage with every hit, burn and bleed (`Fighter.StudyEdge`). Its text "+5% damage." is a draft.
- **Saves:** nothing a player holds was element-bound: no items, shards or chapter rules. The save value `shelf` keeps its three fields, the second stays empty; a saved sort "by element" shows sort by level.
- **Colours** of heroes stay as their theme (`Hud.Theme`). Chapter strengths are not retuned.
- **For the UI writer:** the text of Deep Study; a patch line; `Design/WORDS.md` lines on the six elements. **For Release:** `START.md` still says "role and element on every hero". **For Story:** `Design/story/FIGHT-ELEMENTS.md` has no use left.
- **Checked:** `compile.sh`, `comments.py`, `three.sh saves`, sim `squad 6`, `play 0 4`. Not seen in Unity: hero page, hero list (cards now start higher), page before a fight.

## Now (31 December): one hero of each (`claude/fight-one-of-each`), then smaller areas (`claude/fight-smaller-areas`)

- **One of each** `61b9fd84`: READY. Check run finished: mean AUTO share 65 % against 62 % before, 17 chapters more than 18 points off.
- **Smaller areas** (holds the branch above): sizes are in `Sizes.cs`. Small 1.4 m for every basic attack, passive and skill; medium 1.9 m for Call Her Down and the pull of Dark Star; large 2.4 m for Dragon Flame, Winter's Ring, Nightfall and Black Veil. The fans in front reach at most 2.35 m. The help of At Your Side still reaches 4 m, only its taunt shrank. Foes are unchanged. Chapter strengths are set again.
- Known: `evamor 3 3 armed` shows one WRONG (Made of Smoke, the enemy is not thrown down); the test picks its enemy by chance.
- **Free upgrades** (`claude/fight-free-upgrades`, holds the smaller areas): `Amounts.FreeUpgrades` makes levels and stars cost nothing; price lines are hidden. The owner stopped the retune (31 December); no win-share check of the smaller areas was finished.
- Not seen in Unity. After joining `claude/fight-captain-2`, check chapters 8, 12, 15, 62 and 64 again.

## Now (30 December, night): the mini bosses with the new models (`claude/fight-captain-2`)

- Holds `claude/fight-captain` `f3664c89`, `claude/model-captain-2` `0a8aa164` and `main` (1.36). The brute's great fist reaches farther: it lands 1.15 m ahead (was .9), the backhand 2.15 m (was 1.9). The captain is unchanged: his haft is as long, and the blade's 5 cm are inside the sweep.
- Simulator: `mini 16`, `play 0 4`, `squad 6` pass. Chapters 62 and 64 on AUTO with four Lins and Celestia: 57 and 66 % (before 60 and 59 %, 160 to 256 fights each, give or take 10), so no start was changed.
- Not seen in Unity. The captain's name comes from a Story lead. `claude/fight-one-of-each` changes the same `Trial.Tuned` list: after joining both, check chapters 8, 12, 15, 62 and 64 again.

## Now (30 December): the two mini bosses (`claude/fight-captain`)

Brief: `D:/AnimeArt/HeroGacha/work/briefs/fight-captain-2026-12-30.md`. Wrapped up on the owner's "wrap up".

**Done**
- `FoeMini.cs`: captain (`highcaptain`) and Kiln Brute (`kilnbrute`), stats, two basic attacks, two skills each. What each does, for the UI writer: end of `Design/CAPTAIN-AND-DEMON.md`.
- Captain in the last round of chapters 8, 12, 15; brute in round 3 of chapters 62, 64; both on buttons in the playground.
- Start strengths lowered so the chapters stay near before. AUTO wins, 64 fights each, before / now: 8: 50 / 50 %, 12: 52 / 56 %, 15: 79 / 72 %, 62: 56 / 45 %, 64: 58 / 64 % (before: 48 fights).
- Branch holds `origin/claude/fight-attack-tune` and `origin/claude/model-captain`.
- Checked: `compile.sh`, `comments.py`, simulator `mini 12` (skills come, can be stopped, hurt).

**Open**
- The rebuilt models (`claude/model-captain-2`, `d9adabd0`) are not merged and nothing is retuned for them: the brute's fist ends about 1.28 m from the shoulder (was 1 m), the halberd blade stands about .35 m to the side (was .30). See `Teams/model.md` there.
- `origin/main` is to be merged once 1.35 is on it.
- Chapter 62 may be a little hard (45 %, give or take 12).

**Not checked**
- Nothing seen in Unity: no model, pose, halberd grip, effect, sound or playground button. Unity still has to make the `.meta` files and build the two prefabs.
- Poses of both not drawn in the simulator either.
- Simulator `play` (playground buttons), `squad` and the other parts not run after the change.
- Never and well-played shares of the five chapters not measured.

**Next step:** merge `claude/model-captain-2` and `main`, run `play` and `squad`, then a Unity turn: build the Unquiet, film both, fix pose and reach.

## Before that (30 December): every basic attack has its own effect

Owner: "Rewrk 1 passive of all hero. Make it a normal attack desc which add some effect". One skill of each hero is tagged Attack and has a new effect. The list, the numbers and what the UI writer needs: `Design/ATTACKS.md`. Rules: `HeroAttack.cs`.

- **Gone:** Lielle's speed after an evade, Eva's attack stacks and speed after a dash. Nashira already had her Attack and gave nothing up.
- **Shots count as basic attacks now** (`Hero.Missile`).
- **The texts** are rewritten (`claude/words-attack`); it comes with this branch.
- **Checked:** `compile.sh`, `comments.py`, simulator `attacks`, `lielle`, `frost`, `evamor`, `holy`, `linc` (no new WRONG; `locks` and `dome` say the same as on `main`).
- **Balance:** simulator only.
- **Strengths retuned** (`claude/fight-attack-tune`, on top of the texts): 50 chapters in `Trial.cs`, then 6 and 85 again. On new seeds (32 fights for each of chapters 3 to 102) AUTO wins 61.7 % on average, aim 63.3 %. Single chapters are off by about 10 points at this count of fights. Tuner and stores: `D:/AnimeArt/HeroGacha/work/balance-attack-2026-12-30`, `Logs/balance` of the worktree.
- **Like Water button** shows her two blows (wave, bleed), then the evade. Seen in the simulator only (`play` with the hero swapped for Lielle by hand: the check has no Lielle).
- `claude/motion-weapons` (`d1620c2a`) merges with this branch without a conflict and the joined code compiles. Not played.
- **Not seen in Unity.** No film of any new effect. The water of Lielle and the fire of Lin's last blow use effects that exist; the VFX lead may give them own ones.
- **For VFX:** `SpiritShow.cs` no longer shows the speed aura after a dash of Eva.

## Before that (30 December, in 1.34): plain story fights

No blessings, no story rules, crushing blows only for giants with a name, the tank goes to enemies past the middle. Start strength of every chapter from 3 on was retuned (`git show 882f3aa2:Teams/fight.md`).

## A Unity turn, what worked

1. Outside Unity first: join `main` if it moved, `bash Tools/compile.sh`, `Tools/comments.py`, simulator (`holy` and `daze` need the team as an argument).
2. `bash Tools/turn.sh begin <branch> "fight lead: ..."`, start Unity if it is closed, wait for "playing False", `live.sh refresh`, `live.sh healer` (her prefab only). Stop the game before a refresh: a compile while it runs fills the log with thousands of NullReferenceExceptions that mean nothing.
3. Films: `bash Tools/film.sh 150 film/log.txt "film Attack 1,long dash"`. New words before the names: `healer` (Celestia, Lin as ally), `ally` (cut around the ally), `wide` (whole height). `bash Tools/movie.sh <folder>` turns them into mp4, `movie.sh beside <out> <a> <b> [slow]` puts two next to each other.
4. A WRONG line on the branch: run the same part again there **and** on `main` in the same turn (`git -C E:/Project/HeroGacha checkout -q -B unity-turn main`, refresh) before saying where it comes from.
5. `bash Tools/turn.sh end`, and **leave Unity running**, also when we opened it (owner, 28 December 2026: "no just don't close it"). Limits for effects: brightness changes by at most 8 % between two pictures, no new draws, faces and bars stay readable.

Outside Unity the drafts can be seen with `bash Tools/look/run.sh beam`, `steps` or `kick` and `Tools/look/near.py`. Pictures of today: `D:/AnimeArt/HeroGacha/work/soft-light`; the dragon from the real game: `D:/AnimeArt/HeroGacha/work/poses-skills/game-6daaf03`. Largest step of brightness in the preview: beam 1 %, steps and hands under .2 %.

Known in the simulator and no fault: `daze` "off the floor", one `dome mixed` distance of the knight, `holy` "called Healer 5".

## Decisions that hold

- **Player text is not ours to reword** (owner, 28 December 2026): the words of the UI writer (tooltips, help, menus) and of the Story lead (story) are final and go into the game unchanged. If a change of ours makes a text wrong or needs a new one, a writer writes it; we put in exactly what they send.
- Owner, 28 December: "not ask for obvious and to do when confident that it suit my style best, for now I dont want to baby sit too much". Decide, and name it in READY. Judge every ask first (CLAUDE.md).
- Performance: never less smooth, no lower frame rate in a fight, nothing may look or play differently. A gain that costs looks is listed, not taken. One change at a time, each with its number. No battery figure without a phone (none was ever connected).
- The hair job (first Burst job of the game) is out with 1.13; its proof: `perf fight sway`, furthest .89 mm from the old code, rounding. The performance job of the owner is done.
- Performance, tried and dropped: outlines and shadows drawn in one go (`74975e3`): set-pass calls 379 to 109, but graphics time 1.96 to 2.82 ms, each half about .4 ms, cause unknown. SMAA off: no gain measured, thin lines rougher. Flames in a job: `Teams/work/perf.md`.
- Performance, proposed to others: fight drawn behind opaque pages and 30 pictures a second on still pages (interface); pictures with mips and sides that are no powers of two are raw on Android, ASTC 4x4 would save about 36 MB (release).
- Only a knight raises the shield; everybody else blocks with the stance. Front angle: knight 180, warrior 150 degrees; only light blows (`Design/FIGHT.md`, `Design/TARGETS.md`, `Design/REACTIONS.md`, `Design/MOVEMENT.md`, `Design/MOTION.md` hold the rules).
- Lin stands in place while she strikes; the dash brings her to the enemy. Her dome leaves no crater, the slam of the ultimate does.
- Walking steps at 1.7 and 2.2 m/s are a person's, scaled (.94 and 1.06 legs), longer than the table in `MOTION.md`, and do not slide. Arms sink onto floor or body after the recorded fall (`Fighter.Sink`).

## Key files

`Fighter.cs` (body, blows, reactions), `Hero.cs`, `HeroCounter.cs`, `HolyHero.cs` and `Celeste.cs` (Celestia; code keeps the old name), `Foe.cs`, `Arena.cs` (rounds), `Targets.cs`, `Locks.cs`, `Ranked.cs`, `Runner.cs` (gait), `Footwork.cs` (feet), `Daze.cs`, `Poses.cs` and `PosesSkills.cs` (design's), `MoveSet.cs` (recordings), `Fx.cs`, `Blaze.cs`, `Flames.cs`, `Thrust.cs`, `Forge.cs` (fire), `Sway.cs` (hair, Burst job `Mane`), `FollowCam.cs`, `CamDrag.cs`, `Playground.cs`, `Orders.cs`, `PlayMoves.cs`. Checks: `Autopilot.cs` (parts of `touch`) and the files ending in `Check.cs`. What fire needs to look detailed: `Teams/work/fire-vfx.md`.

## How to check

1. **Outside Unity, always:** `bash Tools/compile.sh`, and `D:/AnimeArt/env/Scripts/python.exe Tools/comments.py </dev/null` before every commit: many files hold several statements in a line, a `//` in the middle switches off the rest and nothing warns of it.
2. **Simulator** (`Tools/sim`, README there): `bash Tools/sim/run.sh build`, copy `Logs/sim/out` away, run several at once. Expected rounds: `lin 8 400` 12.00, `mixed 8 400` 10.88. `posture 1 5 lin|mixed` needs `GAIT=E:/Project/HeroGacha/Assets/Generated/Moves.asset`. It holds neither hair nor materials nor the camera.
3. **Unity, only in our turn.** The release lead keeps the queue: ask with a `question`, wait for the window. Then `bash Tools/turn.sh begin <commit> "fight lead: ..."`, `bash Tools/live.sh refresh`, `bash Tools/touch.sh "<parts>" <copy>` (runs them, waits, shows every WRONG; `bash Tools/live.sh touch <parts>` with an unknown name lists the parts), `bash Tools/turn.sh end`, tell the release lead at once. If Unity is closed: `"C:/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Unity.exe" -projectPath E:/Project/HeroGacha -logFile E:/Project/HeroGacha/Logs/editor.log` in the background. Stop a run before the next one. After new key poses or recordings one `live.sh build` is needed.
4. **Films:** `bash Tools/live.sh "film side,A,B"`, result `Logs/film`. Films do not show afterimages.
5. **Performance:** `bash Tools/measure.sh <label> "fight"`; words `fight crowd pages where sway nosmaa nomsaa nohdr nopost`. Compare only runs with the same line "same fight"; the first run after a start of Unity may differ. `perf fight sway` compares the hair with the old code.
6. After joining code that was already tested, run only the parts it touches; the full `touch` before a big release.

A WRONG line is often the check and not the game: look at how it measures, compare with `Logs/live-*/progress.txt` of older runs, and say which one it was.

## Known, not looked into

- `playground`, "Healer, Shot: 0 against her": the heavy hit before it was critical and set off Unbroken Vow, which stuns the dummy; most likely the dummy then swallows the order to throw (`Orders.cs`, `Serve`). `main`'s own code does the same in 7 of 36 simulated runs. A player can meet it in the playground too.
- `buttons and menus` on plain `main`, one of two runs: the playground page was gone halfway and 30 lines said WRONG. The log is full of `Ranked.Help` reaching for an enemy that no longer exists (`Ranked.cs:169`, from `Targets.cs:73`); whether that closed the page is not proven.
- "her own body, second hand 0.0 cm off the staff" may measure nothing: `Gap` in `HealerBody.cs` is 0 whenever that hand does not hold the staff. In the film the grip looks right.
- Rare: "locks", 4 or 5 pictures of 45000 to 64000 in which a locked enemy fights somebody outside the lock. `holy` "Sanctuary: cleansed both" now and then in the simulator (another ally was covered).
- When Lin evades on her way to a blow, the way takes about .95 instead of .55 s.
- `touch` with "playground" after parts like "ball", "text" or "daze" runs in real time and not at the fixed step, so it needs longer than its 420 s, gives up at the healer, and "light hit" after it fails too (the healer is still on the field). Run "playground" alone (183 s). A run that gave up leaves its listeners: restart Unity or compile.
- The editor keeps static values between plays: after a hung test, compile or restart.
