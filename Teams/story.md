# Story team

## The wider order of 30 December, morning (read this first)

Branch `claude/upbeat-tereshkova-a85563`, worktree `admiring-cannon-b15af6`. Nothing pushed, nothing seen in the game. `python -I Design/story/check_story.py` ends with "bad 0".

- [x] The owner's truth (the man who took down the gods; Lin the goddess reborn) fitted everywhere: `Design/story/WORLDBOOK.md`. The old "secret, do not write" rule is over; the player learns it in chapter 29.
- [x] Three worlds, 30 chapters: `WORLDS.md`; texts in `chapters.txt`, `scenes.txt` (1 to 12) and `worlds/` (13 to 30).
- [x] `DARKWORLD.md`, `BESTIARY.md`, `KINGDOMS.md`, `SIDE-STORIES.md`, `HEROES-NEW.md` (the twenty heroes of `Design/ROSTER.md`).
- [ ] To ship without code: `world.txt`, `story.txt`. With the Soldiers lead's chapter code: `chapters.txt`, `scenes.txt`, then `worlds/`.
- [ ] No page in the game yet for side stories, the four new kingdoms or a world's title (Interface).
- [ ] When a new hero is built: move its texts from `HEROES-NEW.md` into the game files; voice lines are written for the first three (Vesna, Aldith, Tova); the others when they are built.
- [ ] UI writer: `rule.N` lines for the new chapters.

## The dark world and the twelve chapters in the game (30 December 2026, early morning)

Held by: the Story lead session of worktree `admiring-cannon-b15af6`, branch `claude/upbeat-tereshkova-a85563`, which holds `claude/cranky-gould-fc1df7` merged in. Go on from this branch.

- [x] The owner: "create dark world. rise after first awoken. story for it". Written: **the Lampless** (`Design/story/DARKWORLD.md`, commit `eb8cfe2e`), a new world page, Argenmere and Orisande as the owner described the two kingdoms, and the dark world through the twelve chapters. `check_story.py` "bad 0". Nothing seen in the game. Look note sent to the Design lead.
- [ ] `world.txt` and `story.txt` need no code and can ship; `chapters.txt` and `scenes.txt` only with the code for twelve fights.
- [ ] UI writer: new `rule.N` lines for the new chapters. Design: the cult, grey ground, the places (`STORYMODE.md`).
- **Three worlds** (owner: "make around 2-3 world. each wordl 7-12 chap"; `Design/story/WORLDS.md`): [x] World 1, chapters 1 to 12; [x] World 2, 13 to 21; [x] World 3, 22 to 30 (`Design/story/worlds/`). `check_story.py` checks all three and says "bad 0". None seen in the game.
- **No fight code from this team** (coordinator): the Soldiers lead builds the chapters after the golden soldiers. The stopped worker's merged base, without chapter code, is `claude/twelve-chapters` `10211b8c`.

Held by: Claude session "Story lead", since 29 December 2026, 21:40, from nobody (the Orca story lead wrapped up in the evening, when the owner moved the work to Claude). Coordinator: `local_a4b52b19-3a37-4872-af5c-d1177acc397a`. Branch `claude/story-lead-5-166120`, cut from `claude/story-lead-2-d89135`; the newest commit of text before the takeover is `b05276e1`. No worker, program or monitor is running.

## Lielle's mission and the game's name (30 December 2026)

- [x] The owner: "lielle's mission is unknow". Taken out of chapters 10 and 12, Lielle's long version, `OWNER.md`, `OURS.md`, `HOLES.md`. **Never write what it is.**
- [x] The game is **Gloamfire** (`NAMES.md`). The name in code and screens is for Interface, the UI writer and Release.

## The silver soldiers (30 December 2026)

- [x] Named for the Soldiers lead: the Bright Guard (Mirror Shield, Lake Spear, Silver Captain); `ENEMIES.md` corrected, the Old Watch retired. Chapters 8 and 12 only; none of the old eight.

## The owner's lore update (30 December 2026)

First priority of the story. Branch `claude/cranky-gould-fc1df7`.

- [x] Folded into `OWNER.md`; world pages (Orisande, the border village, the first dawn) and `world.txt`; Lin's and Celestia's hero pages; long versions; the enemy is **the Gloam** (commit `f36e50a6`).
- [x] Story mode rebuilt: 12 chapters in `chapters.txt` and `scenes.txt`, plan in `STORYMODE.md`. `check_story.py` "bad 0". Nothing seen in the game.
- [ ] **The two files go in only with fight code for twelve chapters.** The game has eight. Do not release them before.
- [ ] UI writer: `rule.1` to `rule.8` and `giant.8` in `screens.txt` belong to the old chapters; new ones needed for 9 to 12. The old patch note in `notes.txt` says "Unquiet" and may stay as history.
- [ ] Design: faces and places (`STORYMODE.md`), the cult and the soldiers (`ENEMIES.md`).
- [ ] When the owner answers `HOLES.md` 49 to 51, correct the texts named in `OURS.md`.

## Severine, the new tank (30 December 2026)

Same holder and branch as Isveig below.

- [x] Written and final: **Severine** (SEV-er-een), **The Patient Blade**, hero page in `story.txt`, lines in `voices.txt` (enter, ultimate, low, win, lose), `spoken.Severine` and `title.Severine` in `screens.txt`, the same and the long version in `WORLD.md`. Ours: `OURS.md`, 91 to 96. Holes: `HOLES.md`, 48. Lengths checked by script; `check_story.py` "bad 0". Nothing seen in the game.
- [ ] Goes in with her code: the hero name in code is exactly `Severine`.
- [ ] For the UI writer: `role.Severine` and her skill names.

## Isveig, the new warrior (30 December 2026)

Held by: Claude session "Story lead" (`local_` child of the coordinator `local_1269bfa5-8fc0-4a4b-aac2-a014d2d3417f`), branch `claude/cranky-gould-fc1df7`, which holds `claude/story-lead-5-166120` merged in. Go on from this branch.

- [x] Written and final: her name **Isveig** (EES-vay), title **The Waking Frost**, hero page in `story.txt`, lines in `voices.txt` (enter, ultimate, low, win, lose), `spoken.Isveig` and `title.Isveig` in `screens.txt`, the same and the long version in `WORLD.md`. Ours: `OURS.md`, 84 to 90. Holes: `HOLES.md`, 45 to 47. Name: `NAMES.md`. Lengths checked by script; `check_story.py` ends with "bad 0". Nothing seen in the game.
- [ ] Goes in with her code: the texts are keyed by the hero name `Isveig`, so Fight's hero identity (decision D5) must use exactly that.
- [ ] For the UI writer: `role.Isveig` in `screens.txt` and the names of her skills.
- [ ] When she is in a build: look at her hero page (Story tab, spoken line, title) and hear her five moments.

## Where it stands (read this first)

**Done:** every order of the owner that this team has been given is written and final. `python Design/story/check_story.py`, started from the top folder, checks chapters and scenes: the length of each line, the names and the moods. It has to end with "bad 0".

**On `main`** (`f203a165`): the world pages, the hero pages, and story mode in the order of time with its code. This team has not seen any of it running.

**Pushed, not on `main`:**

| Text | Goes in with | Where it is now |
| --- | --- | --- |
| The moods in `scenes.txt` | the talk page with face cards, `HudScene.cs` | `claude/interface-talk`, `claude/evamor-2` and `claude/interface-evamor-2` have both |
| Evamor's true forms: `voices.txt`, `story.txt`, `world.txt` | the fight lead's new rules | `claude/evamor-2` `cfd1e494` has all of them, the same as here |

Neither may go into a build without its code.

**Next steps:**

1. Nothing has to be written until someone asks. The next big text is the first chapters, 100 years ago, and **it waits for the owner's own draft.** When it comes: write the three places "Not Yet Told" in `chapters.txt` from it, and read the texts named in `HOLES.md`, 37, again.
2. When a build has the talk page and Evamor's second design, look at them in the game: chapter 4 (Lin, sad and angry), chapter 10 (Lielle, "Stay behind me"), and the world page "The child in the snow", which fills its page to the last line. If something does not fit, this team shortens it; nobody else does.
3. Two faces are still to be drawn, Celestia soft and Lielle sad. The other five of the seven are on `claude/design-lead-4`. If one cannot be drawn, this team gives its lines another mood.
4. Check in the running game that Evamor's four new moments in `voices.txt` are really spoken: `veil`, `call`, `angel` and `ultimate2`. The line at `angel` must be heard even right after another line.

**Easy to get wrong:**

- Mor never lies. She may only leave something out.
- "Mor" sounds like "more", so her name never stands where "more" would make sense.
- No text says where Eva's light comes from, connects Nashira with the legend, or lets Celestia know who she is. The reason is in the brief of the secret (below), which is on D: and not in Git.
- `D:/AnimeArt/HeroGacha/work/story/world.txt` and `Assets/Game/Resources/world.txt` are both made from `WORLD.md`. If one changes, change all three.
- The rules about lengths: parts of a hero page 160 letters, one-line texts 84, spoken line on the hero page two rows of 38, call-outs in a fight 34 for each half, lines in a scene 72, a world page about 1,660.

## A final boss on each chapter (owner, 29 December 2026, night)

- The owner: "I want a final boss on each chapter. but then let me decide the story first", and to the question what "chapter" means: "The four parts". So there are four final bosses, one at the end of each part. **Nothing about these bosses is written into the game, designed or modelled until the owner has told the story.**
- [x] The page for them: `Design/story/BOSSES.md` (each chapter, an empty place for the boss of each part, five questions, our ideas apart). Sent to the coordinator.

## Celestia is human (owner, 29 December 2026, night)

- "she is a human after all" (`Design/story/OWNER.md`, "Celestia and the first dawn"). She stays the avatar of the spirit of the first dawn: a human being in whom it was born. No text gives her a halo or calls her anything but human, so no player text changed. Keep it so in new texts.

## Newest work (29 December 2026, night): the talk scenes and Evamor's lines checked (Claude)

- [x] Read against `Design/story/OWNER.md`: all eight scenes in `scenes.txt`, the chapters, Evamor's page and every line in `voices.txt`. No scene or spoken line goes against the owner's words. `check_story.py` ends with "bad 0", and no half of a voice line is over 34 letters.
- [x] One thing was missing and is mended: the owner says the sisters are "looking to **protect** those who share the same faith", and our texts only said that they "look for" them. Changed in `story.txt`, `world.txt`, `WORLD.md` (three places) and `D:/AnimeArt/HeroGacha/work/story/world.txt`. The world page is one letter shorter than before.
- [ ] To go in: `story.txt` and `world.txt` from this branch, over the ones on `claude/interface-evamor-2`. Its other story texts are the same as here.
- Read in the code of `claude/interface-evamor-2` (not run): `veil`, `call`, `angel`, `ultimate2` and `back` are all called, under the right headings, and the line at `angel` is heard even right after another line. Seeing it in the game is still open (next step 4).

## Newest work (29 December 2026, evening): faces with moods

- The owner: "I think ingamr dialog. Throw in the face card better, u csn create diff emotion if needd".
- [x] Every spoken line in `Assets/Game/Resources/scenes.txt` has its mood behind the name, `Lin (sad): ...`; the words are the same. Which hero needs which face: `Design/story/STORYMODE.md`, "The faces".
- [ ] To go in **with the Interface lead's code that reads the mood**, because the code before it takes "Lin (sad)" for a stranger. Where it is: above.

## Evamor in truth (29 December 2026, evening)

- The owner's second design: two swords for Eva, a bow for Mor, and a true form for each when the other falls, an angel and a dark wolf (`Design/story/OWNER.md`, the end; the fight lead is in charge of the whole wish).
- [x] Written and final: the world page "The child in the snow" (1,648 letters, full), "Heart" on the hero page, the long version, and the lines in `voices.txt` with four new moments, `veil`, `call`, `angel` and `ultimate2`, since each sister has an ultimate now and each true form has two (the owner's correction, `Design/EVAMOR.md` on `claude/evamor-2`). What is ours: `OURS.md`, 79 to 83. Plot holes: `HOLES.md`, 39 to 44. The likeness to Kindred is settled: the owner wants their idea as it is, without limits (40).
- [ ] To go in **together with the fight lead's new rules and not before,** because the game of today has neither the wolf nor the angel, and it still uses the old ultimate lines. The four new moments need the fight lead (`Voice.cs`).

## Story mode (29 December 2026, afternoon): story mode follows time

- The owner: the first chapters begin 100 years ago with the first human who awakens, **and the owner drafts them. Nothing about the first awakening or the first human is written until that draft is here.** The night of Lin's village, 50 years ago, is a chapter in the middle (`Design/story/OWNER.md`, the end).
- [x] Written and final: `Assets/Game/Resources/chapters.txt` and `scenes.txt`, eleven places, eight of them with a fight. The plan and why it is so: `Design/story/STORYMODE.md`. Lin has not aged since that night (`OURS.md`, 69 to 78; `HOLES.md`, 32 to 38). One paragraph on the world page "The border village" and one sentence on Lin's hero page are new with it. `D:/AnimeArt/HeroGacha/work/story/world.txt` is up to date.
- [x] Texts and code are on `main`. The Design lead's village street at night (`Places/village`) is on `claude/design-lead-4` and `claude/evamor-2`.
- [ ] When the owner's draft comes: write the first chapters from it, and read the texts named in `HOLES.md`, 37, again.

- [x] Lin fights alone in the night of the ember (Fight lead, `claude/lin-alone` `cfe8f3cf`), so one line of chapter 9 is new. The Interface lead has been told.

## Before that (29 December 2026): the world's story and the spirits

- **The owner reviews in the game** (29 December 2026: "Put ingame dont ask me, i review ig"). Finished texts go straight to the lead who builds them in.
- [x] The owner's words: `Design/story/OWNER.md`, from "The silver kingdom" on.
- [x] Written and final in `Design/story/WORLD.md`, "The realms", seven pages with the legend: The world, **Argenmere** (Lielle and Nashira in the palace), **Orisande** (the Holy Council, Celestia), **The border village** (Lin and the ember spirit), **The first dawn** (Celestia), **Kindness and the lie** (Lielle and Nashira), **The child in the snow** (Evamor). What is ours: `OURS.md`, 21 to 37 and 43 to 68. Plot holes 6 to 31: `HOLES.md`. The names: `NAMES.md`.
- [x] The hero pages, `Assets/Game/Resources/story.txt`: one sentence each for Lin and Celestia; Lielle written again; Evamor and Nashira added. Three sentences on Lielle changed in `chapters.txt` (chapter 7). `voices.txt` has the lines of Evamor, Eva, Mor and Nashira.
- [x] On `main`: seven pages, hero pages, chapter 7 and lines (`a46607c0`). By the Interface lead's measurement everything fits. The row of titles is full with seven, so an eighth page needs shorter titles or another way to choose. **A page holds about 1,660 letters:** "The child in the snow" fills its page to the last line and must not grow. The file ready for it is `D:/AnimeArt/HeroGacha/work/story/world.txt`, made from `WORLD.md`; if one changes, make the other again.
- [ ] Open for the owner: who paid Lielle, and whether the war between the two kingdoms is the one that took Lin's family.

- [x] **Evamor's story written again** after the owner's newest words (29 December 2026): short and long background in `WORLD.md`. Titles, spoken line, skill names and all lines in `voices.txt` were read again and stay. Her short background is in `story.txt`.
- [ ] Wrong now outside this team: `Teams/confirmed/twins.md` (the sentences on "ageless spirits" and "world spirit", main session).

## Now (28 December 2026, evening)

The owner: "plz keep track of story as this is most importance think of the game". The same day they asked for the whole interface, with Story as the only game mode.

- [x] The name **Afterquiet** checked against the story and recorded (`Design/story/NAMES.md`).
- [x] Story mode planned (`Design/story/STORYMODE.md`), chapter titles and lines written (below).
- [x] Open points for the owner listed; since answered by us for now (below).
- [x] New order, passed on by the coordinator: "make my game 1000 more better", open questions decided by us until the owner says otherwise. All our answers and additions: `Design/story/OURS.md`.
- [x] Scenes before and after the fight for all eight chapters: `Assets/Game/Resources/scenes.txt`. What happens in each, and how a scene plays: `Design/story/STORYMODE.md`. The coordinator accepted chapters 1 to 3 as they stand; 4, 7 and 8 were reworked on its word (a named giant at 4 and 8, Lielle's betrayal left as a choice, an open and hopeful end).
- [x] Lines in the fight, two for each hero and moment: `Assets/Game/Resources/voices.txt`.
- [x] Lielle's skill names agreed with the UI writer (`2faac0cc`): Like Water, Silent Current, Broken Trust, Parting Smile, Gathering Tide.
- [ ] See the scenes on the screen once the interface lead has built them. The two files have no `.meta` yet; Unity writes them.
- [x] The owner's next hero, two spirits in one (29 December 2026): **Evamor** while both stand, **Eva** (black, life, the older sister) and **Mor** (white, death, the younger sister) alone. Final since 29 December 2026; the rule is the owner's, the pick the coordinator's; before it they were Evyn and Nyve. Names with two other sets (`NAMES.md`), background short and long and the spoken line (`WORLD.md`), voices together, alone and when one falls (`voices.txt`), what is ours (`OURS.md`, 21 to 26, 28 and 29). The short background goes into `story.txt` when the hero is built, not before.
- [x] Their eight skill names agreed with the UI writer (`0d8ee75c`, `NAMES.md`).
- **Who they are, newest word of the owner (29 December 2026):** Eva was an abandoned child with a pure soul. The white spirit of death chose her and took the shape of the sister she dreamed of; Mor is that spirit, still becoming a person. The black one is the older sister, grown up in the spirit realm, and looks about as old as Lin; Mor is the younger and the cunning one. No text calls them little or children as they are today, and no line of theirs is ever romantic, flirting or about their looks. What holds them together is the devotion of two sisters. All of it: `OURS.md`, 21 to 29, 58 and 59; `HOLES.md`, 16 to 21.
- How they speak: Eva begins and Mor ends the sentence in another way than Eva meant. Eva is loud, short and takes everything at its word. Mor is polite, dry and never lies. Neither ever speaks of the gods. Lielle lies sweetly and Mor tells the truth, which keeps the two apart.
- [x] The first mage, dark element: **Nashira, The Brightest Night**, final since 29 December 2026. Texts in `WORLD.md` and `voices.txt`, personality and the rest in `MAGE.md`. **Written again on 29 December 2026:** she is the first lie, who taught Lielle and betrayed her.
- [ ] New enemies (29 December 2026): soldiers of the Old Watch, four beasts and a boss are on one page, `Design/story/ENEMIES.md`, final since 29 December 2026; each goes in when it is built. The sentences on how to beat them match the fight lead's rules on paper.
- The mage's marks in a fight are called **stars** (coordinator, 29 December 2026), because Mor has marks of her own.
- [x] A title for each hero (`WORLD.md`, "Heroes, the title"). Celestia is "The Unfading Light", not "Dawn", because Leona of League of Legends is "the Radiant Dawn".
- Follow-up outside this team: `CLAUDE.md` still calls "Hero Gacha" the working name.

## Story mode: what the screen shows

The words stand in `Assets/Game/Resources/chapters.txt`, which is their source now; the table with the order is in `Design/story/STORYMODE.md`. The longest title has 22 letters and the longest line 80. A waiting place shows its title **Not Yet Told** and its line **This part of the story is still waiting to be told.** Button words, numbers and the name of the mode are interface words and belong to the UI writer.

## For a fresh session

1. Merge `main` into the branch, then read `CLAUDE.md`, `WORKING.md`, `STATE.md` and this note.
2. Read `Design/story/OWNER.md` (the owner's story as typed), `Design/story/WORLD.md` (our telling of it) and `Design/story/HOLES.md` (the open questions).
3. Before writing anything about the gods or the one who challenged them, read `D:\AnimeArt\HeroGacha\work\briefs\story-hidden-twist.md`.
4. Then "Now" above. The owner's words come through the coordinator.

The area is world, story, names and lore. The team changes no game code and never makes up skills, attacks or game rules. The first brief is `D:\AnimeArt\HeroGacha\work\briefs\story-1.md`.

## Spoken lines (hero page)

Asked by the interface lead on 28 December 2026 for the new hero page (the owner's order, passed on by the coordinator). Text: `Design/story/WORLD.md`, "Heroes, the spoken line". Lin and Celestia are wanted now; Lielle's is kept for later.

## The secret: not to be written yet

The owner has a plot twist for later chapters, kept in the brief named in step 3. **Do not write it until the owner says so**, and let nothing a player reads give it away. The public story stays the legend as people tell it. A love story of the gods also waits for the main session's word; the main session has asked the owner whether it is wanted now.

## Open plot holes

All have our own answer for now, open to the owner's change: `Design/story/OURS.md`. The reasons are in `Design/story/HOLES.md`. What happens after chapter 8, who paid Lielle and who walks on the road at the end stay the owner's.

No contradiction was found in the three heroes' backgrounds.

## The owner's words on this work, 28 December 2026

- "Ah i think we need a story team lead, create 1, go read story, fantasy, ancenit myth, stuff"
- World: fantasy, with angels, a goddess, monsters and knights. Lin is always a serious lone warrior who loves small things. Celestia is naive, soft and hopeful, with a staff and a flower spell of white light.
- Of Celestia, said of her card: "celes tia is represnet of hope. she should look up in her pose card". She stands for hope. Her texts already say so, so none changed; the upward look is for the card (design lead).
- The new hero: "Personality, cunning, always smile but have dark personality, betrayal", water, assassin, one rapier. "Lielle is good". For Lin and Celestia: "Keep current name".
- The story itself, with two later answers: `Design/story/OWNER.md`.
- "Removed added as detail I shall decide. Then again ur wrtien sound like shit." The story holds only what the owner said.
- "For story i want beatiful word". Images and a slow rhythm, easy words, no new facts, people or events.
- "their word is final as in put in the game and do not change"
- "some one awoken or sth like that better" (magic awakens)
- "World gone quiet but peacful . Like some thing beatiful but gentl sth like that"
- "Era of god, the wolrd iss more vibrant"
- "A story teller should correct me for plot hole yeah. We gonna cook sth"

## Standing duty

Whenever the owner adds to the story, check it against the public legend, the secret and the three backgrounds. Say honestly what does not hold, why, and one or two ways to mend each. The owner decides, and nothing is mended silently.

## How this team writes

- Whole, natural, flowing sentences, never clipped chat style. The caveman plugin is off in this folder (`.claude/settings.local.json`, not in Git); a fresh story lead in another folder needs it set again.
- The story lead's text is final and goes into the game without asking, and nobody else rewords it. A text that no longer matches the game is corrected by its writer.
- Ideas of our own never go into the story. They are kept one line each in `Design/story/IDEAS.md` and listed only when the owner asks.
- On the web the team only looks, at classic fiction, fantasy and myths: our own words, no copied text, no characters or settings of modern works. Reading notes are in `Design/story/SOURCES.md`; they come from search summaries, not full texts. `STUDY.md` holds older study notes, which give way to the owner's story.

## What is done

| Work | Result | Commits |
| --- | --- | --- |
| Names | **Lielle** is the new hero; Lin and Celestia keep their names (`NAMES.md`) | `da06df3`, `c7fe918` |
| The three backgrounds for the Story tab | final, in `Assets/Game/Resources/story.txt` on `main` word for word, part of version 1.19. Not seen running by this team | `5911103`, `a92f0fc` |
| The world text (not shown in the game) | final wording in `WORLD.md`, with "awakened", the peaceful quiet and the vibrant age of the gods | `a92f0fc`, `5c70ec1`, `f02e711` |
| First pass on plot holes | `HOLES.md`, sent to the main session | `da3d6ce` |

All of them are on `main` since 28 December 2026. If the Story tab text ever changes, send the changed parts to the interface lead, who puts them in word for word.

## Chapters 31 to 102 are written (30 December 2026)

One writer per world, checked by the Story lead. `python -I Design/story/check_story.py` covers all 102 and must end "bad 0". New speakers in `!` lines and many new foes come with them; the game still has only the first eight fights. Worlds 1 to 3 are sharpened too, with the plants: the gold thread (chapters 1, 25), a finger short (3), the promise he would not make (2), the man who asked not to be found (5), the pale hood who knows her name (7), the burnt letter (11), one house and the song (13), the flower in the coat (24). Change one of these only together with the chapter that pays it off.
