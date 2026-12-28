# Interface team

Held by: Claude `orca_session_id:b41847e2-bfb5-47ca-a371-837138d42bd8`, interface team lead (Orca workspace `Orca-HG-interface-lead`, branch `claude/interface-lead-2`), since 28 December 2026, from `orca_session_id:a1780360-6a37-43d8-a487-ee2827d5f74c` (retired). No worker open. In hand: the two tasks under "Now".

Less battery on the pages and the block "Stance" line (fight lead, 28 December 2026): passed with the fight's `a18197e` (unity-turn `dc121bd`, `touch "buttons and menus,teams"`, 0 WRONG), sent for 1.11. The camera draws nothing under a covering page; a still page is drawn about 30 times a second; a new movement on a page must be added to `Moving()` in `HudRest.cs`. Hero pages with moving cards stay at the full rate. Nothing measured on a phone. In the same turn an old fault of the hero page was found in a picture and mended (`d32bd06`, `Prose.cs`: a text showed another text's letters when the font sheet was made anew): look at the pictures, 0 WRONG does not show this. **Stop play (`live.sh stop`) before `refresh`**: a refresh during play fills the log with errors that are not the code's.

"Keep screen on" (owner, 28 December 2026): a switch under "Screen" on Settings, default on (`1cc4bdf`, joined). Passed its Unity turn (unity-turn `c483263`, 0 WRONG) and sent to the release lead for the version after 1.11. Not tried on a phone.

## Now (28 December 2026)

Player-facing words and `Design/WORDS.md` belong to the UI writer lead (`orca_session_id:854a1fdf-102d-42a3-98f7-6e25a376e9c9`, branch `claude/ui-writer`) since 28 December 2026 (owner). This team keeps layout, screen code and drawings, writes no player text, and asks the writer for every new label.

| Task | State | Next step |
| --- | --- | --- |
| Shared Unity turn with the fight (lead a hero removed, drag and pinch, help book layout A, counter) | run on `unity-turn` `d0a492d`, 28 December 2026: all touch parts 599 lines, 0 WRONG; film `side,launch` recorded | fight lead passed; Shipped in 1.17 (`main` `11676ad`). Pinch is not proven without the owner's phone. |
| Help book, layout A (owner: "A" to `help-from-pros.png`) | built and run in Unity. List rows 120 units high, not 144; list begins at 144, under the back button's area | show the owner on the phone |
| Story tab and all player texts in natural English (owner, 28 December 2026) | shipped in 1.19 (`21a0213`) | done |
| Better pause menu (owner, 28 December 2026, phone picture `work\ui\pause-menu-2026-12-28.jpg`: "Need better menu") | drawing `...\pictures\pause-menu-choices.png` (`interface\mock\menu.py`) sent to main; nothing built | wait for the owner's choice (my pick: A, full-height light card at the right) |
| Playground: "Common" on a plain base model, new button area (owner, 28 December 2026) | drawing `...\pictures\playground-common-choices.png` (`interface\mock\playground2.py`) sent to main; design and fight leads answered; nothing built | wait for the owner's pick (mine: A). Then: screen here; fight writes `Playground.cs`, `PlayMoves.cs`, `Orders.cs`, `PlayCheck.cs` from my key names and groups; design makes the model; labels from the UI writer |
| No chevrons anywhere; help without menus, fight screen, first fight, poses; class entries only class-wide (owner, 28 December 2026) | `69b2168` (joined main in `54382f0`) plus the UI writer's second pass `89322b36` (fast-forwarded here), compiles, not yet run in Unity | Unity turn (release lead calls): `touch "status,buttons and menus,playground,text,celeste,lin"`; look at the help pictures (Burn, Warrior are longest), the back button, skill cards on both hero pages (size 20), the pause button "Restart from round 1"; tell the UI writer what does not fit; then release |
| Screens for 5:7 cards (owner, 28 December 2026: "since card hsve ratio 5:7 now the ui might need lil redesign") | drawing `...\pictures\card-5x7-screens.png` (`interface\mock\card57.py`) sent to main; nothing built | wait for the owner's pick (mine: hero page A, head-and-shoulders fight blocks). Needs the new still art first; take a hero's old `moving.bytes`/`moving.png` out in the same change that puts its new card in |
| Fire Dome and Deflect words | `762cb78` and `6752649`, joined by the fight lead | ships with the fight's rules |

The playground drawing before this one (`playground-buttons-choices.png`) is out of date.

If a help choice: `HudHelp.cs`, `help.txt`, the "Help book" part of `Design/WORDS.md`; `Hud.HelpGaps` drops the need for every skill text (`skill:`) and fails on a missing field.

## Handoff to the next lead (28 December 2026)

Why: this lead's history passed about 150k tokens (`WORKING.md`, "Leads: how long they live", c). The main session starts the fresh lead. Work on branch `claude/interface-lead`. Sessions: main `7f390958-ba90-45a5-b8f7-7ea4dad754b5`, release lead `9143f8c0-7c8d-4fc0-89bd-8d21444bfaae` (since 28 December; `fed68bfb` retired), fight lead `89cba57f-d86f-4a27-baac-6b48d1243251` (branch `claude/fight-lead-2`; `005b64a7` retired) (all `orca_session_id:`).

Open points:

- `3710598` (help lines for the two-finger zoom, and "6 in round 1") shipped in 1.14: both entries looked right in Unity, `touch "buttons and menus"` 0 WRONG (release lead, 28 December 2026).
- Sound settings (owner: "Add settings . Allow sound setting, fps or hz change"): the game has no sound; waiting for the owner's answer. Do not build.
- Nothing is measured on a phone. 90 and 120 frames and "Keep screen on" are untried there.
- The closed worker chat's folder `HG-interface-help-status` is kept; nothing in it is still needed.

How this team works:

- Write the core work yourself. A worker is a temporary subagent (Agent tool, `isolation: "worktree"`, sonnet, high) that makes its own branch `claude/<task>`; its brief names goal, context, files, log and "done". Read its diff and its verdicts: a worker once passed a misleading line.
- Outside Unity: `bash Tools/compile.sh`, `D:/AnimeArt/env/Scripts/python.exe Tools/comments.py`, `bash Tools/sim/run.sh build`. The help book cannot be walked there.
- Unity turn: booked with the release lead. Take `D:/AnimeArt/HeroGacha/work/heavy.lock` (with `who.txt`). In `E:/Project/HeroGacha`: `git checkout -B unity-turn main`, `git merge --no-ff <commit>`, `bash Tools/live.sh stop` first, delete `Logs/live-errors.txt` and `Logs/demo/log.txt`, then `refresh`, `build`, `touch "buttons and menus"` (more parts: `teams`, `playground`). Wait for `touch: end of` in `Logs/demo/log.txt`; count `WRONG` there and `Exception` in `Logs/editor.log` after the line noted before. Look at the pictures. Then `stop`, `git checkout main`, remove your own lock, leave Unity open. Send `merge_ready` with the unity-turn commit and patch note lines (the release lead writes `notes.txt`).
- A new thing needs a help entry (`help.txt`, `Design/WORDS.md`). Saved settings live in `Saved.cs`. A new movement on a page goes into `Moving()` in `HudRest.cs`. A place to touch is at least 144 canvas units; pages are 1080 units high, and a size taken from the canvas before it has one is wrong (the playground panel once shrank that way).

The sections below the open task table are history.

## Open tasks and who holds them

| Task | Holder | Branch, log | State |
| --- | --- | --- | --- |
| Settings page with frame rate (owner, 28 December 2026: "Add settings . Allow sound setting, fps or hz change"): 30/60/90/120 as the screen can, default 60, the three switches move there, one place for saved settings; no sound settings until the owner answers. Drawing to the main session, build without waiting; fight lead agrees: `TouchPad.cs` is ours; 60 stays the preset in the fight; a lower rate only where nothing moves (still menus, pause, background), if at all | lead | joined (`83fde6d`), log removed | **passed** in Unity (unity-turn `26bede4`, with fight `a020c31`), sent READY; 90 and 120 untried on a phone |

Fourth turn, `21d9b6a` (on 1.7): **passed**, out as **1.8**. It holds the 48 dp help list and playground (a pushed list, dummies at the top, a hero shows only what they have), help for threat, search range, targets and the block stance, the Threat button, and the panel size mend (`Yard` had scaled the panel before the canvas had its size).
The dummy no longer stands behind the panel (`FollowCam.cs`; the camera had settled half way between two aims): out as **1.9** (`5d69e45`). `4683409` (one check line, no change to the game) goes with the next turn. Worker chat "help book" is done and can be reused.

The better help book and the new playground list are out in **1.5** (`2e145cd`). `a1cf89e` (check timing, one help word) goes with the next turn.

Unity turn of 28 December 2026 (`37e294d`, main `beb51d2` in): **failed, both faults in `BookCheck.cs`**, mended here. The help check did not push the list to reach entries below the fold, then stepped out of the book; so help chapters after "Fight screen" have never been walked yet. The playground check read the round before the new start had counted it up. Everything else in the playground passed. New turn asked: `touch "buttons and menus,playground"`. **Second turn (`2e145cd` on main `d6e177d`): passed**; every help page and playground panel looked at. One line WRONG, the same round timing in `PlayCheck.cs`, mended after the turn (`3e046bc`, not yet run in Unity). Sent to the release lead as ready. Old pictures of earlier runs stay in `Logs/demo` after a partial run: read the file dates.

Sessions of the earlier lead are retired. Their logs `ui-pages.md` and `ui-words.md` are finished work, joined and in 1.3.

## The owner's choices (27 December 2026)

- Heroes page: "I want better card . scale down height show can see full view. UI need redeisng with better ui placement". Then layout C (cards in a row, team dock below), "but need placeholder for un filled slot".
- What's new: "this ui not match outr project ui", "patch note is writen in horrible writing", "I want a checkde for update function", "a notification whenever there is new update". Chosen: layout A (installed version and button at the left, version list below, all changes of one version at the right, in groups).
- Corners: "re - design all current UI with sharp border in stead of round" (like the back button), "but also need to make sure they all not look too boring".
- Round again: the long buttons ("this button look actualy good", with ring sign and three dots), "What's new", the switches ("same go for toggle"). "keep those alike button rounded".
- Everything else stays cut straight: panels, cards, tiles, signs, back button, weather tiles.
- Earlier: fight tile without the READY text; keep the light card style; no glow, no blinking.

In code: `Slab.Round` cuts the corner, `Slab.Capsule` keeps it round. A new long button uses `Capsule`.

## Done (last READY: `6e51fab`)

- The above, built. `HudFade` NullReference cured (`7e4ae76`). Weaken, Barrier and `less` signs explain themselves.
- Lin's four square skill pictures (`f915680`).
- Words and apk branches joined (`c78d3bf`, `2e34f1a`).
- Celeste is Celestia (owner: "rename: celeste -> celestia"): everything the player reads. Code, file and folder names stay `celeste`; unmerged branches use them. Project notes still to change by their owners: START.md, ASSETS.md, STATE.md, Design/celeste, Teams/fight.md.
- Owner bug "celeste card not start animated instantly on menu open": the second moving card stood still up to 1.2 s to keep blinks apart; it now moves at once, slower until the gap is there (`HudFilm.cs`). Not run in Unity.
- Fire Dome text: no damage when the time runs out (owner: "lin fire dom now no longer aaply damage when time run out"). The rule itself is on `claude/rules-30db51`. For the notes of 1.3: "Lin, Fire Dome: no longer deals damage when its time runs out. Broken by hits, it still bursts into fire."
- Compiles outside Unity. Screens drawn outside Unity only. The main session is testing `6e51fab` in Unity now.

## Open

- Not played on a phone. "Check for updates" never tried against a real server.
- Google's star shows on Lin's Dome, Ember and Dragon skill pictures (designer's source; do not paint out).
- Lin's card picture ends above the knees; Celestia's halo tip, hem and staff end are cut off (design team).
- `Hud.Stick()` line for the camera is put in by the Fight team lead.

## Pictures and drawing screens without Unity

`D:\AnimeArt\HeroGacha\interface\pictures\` and `...\interface\mock\` (stand-in `Mock.cs`, `draw.py`, `run.sh`, compile lists `a.rsp`, `r.rsp`). The scripts name paths of the first session's temporary folder: change them before use.

## Demo playground (27 December 2026)
- Owner chose "Build A" (27 December 2026).
- Screen built (`HudPlay.cs`, menu button "Playground", page "play"), drawn outside Unity only (`pictures\playground-built-mock.png`). Contract for the fight side: `Drill` at the top of `HudPlay.cs`; the menu button shows only once `Drill.Enter` is set. Next: fight team fills it in; then run in Unity, READY to the test lead.
- Owner: "I want demo function Each hero have demo mode . put then in demo playground add dummy assest each hero in preview mode should be able to preview all their skill and move and mechanic"
- Drawing shown before building: `D:\AnimeArt\HeroGacha\interface\pictures\playground-layouts.png` (A: panel at the right, recommended; B: tabs at the bottom). Waiting for the owner's choice.
- Split proposed to the fight lead (message queued, no answer yet): screen, buttons and menu entry here; the mode, the dummies, reset and the list of actions per hero in a fight file of theirs.

## Small hero card in the fight (27 December 2026)
- Owner: "this card design can be better. no need number" (screenshot `D:\AnimeArt\HeroGacha\work\card-design\owner-card-2026-12-27.png`).
- Drawn: `D:\AnimeArt\HeroGacha\interface\pictures\card-choices.png`. A: class sign on a colour tab, name in the middle with a colour line (recommended; no element sign). B: light name bar. C: both signs small at the side. Waiting for the owner.

## Playground: the fight side's contract
- Done: merged the fight side (`0b1b2d7`), screen uses `Playground` (`Drill` is gone). Drawn outside Unity, not run in Unity. The panel scrolls: dummy switches are below the first view.

## Glass tooltips (27 December 2026)
- Owner: "add ui glorassy for skill tooltips". Only the tooltips; the rest keeps the light card style. No live blur: one soft picture taken when the tooltip opens.
- Drawn: `D:\AnimeArt\HeroGacha\interface\pictures\tooltip-glass-choices.png`. A: dark frosted (recommended, keeps the word colours). B: white frosted. Waiting for the owner. Code: `Pane` in `HudRow.cs`, used by the fight and the hero page.

## 27 December 2026: "pick A (my pick)"
- Owner answered while two choices were open (tooltip and card, A was recommended in both): built glass A and card A. Each can be taken back by itself.
- Card: no number, class sign on a tab, name in the middle. The bars over the heads still carry the numbers.

## Help book (27 December 2026)
- Owner: "need a help book for stuff like that. for now put class (movent logic, ...), state(combat, locked, target, ...), movement, status in it. can put more if u feel need to or redesign my suggestion as u see fit"
- Drawn: `D:\AnimeArt\HeroGacha\interface\pictures\help-book-choices.png`. A: chapters at the left (recommended). B: chapters along the top. Waiting for the owner.
- Chapters: Classes, Combat states, Movement, Status and hits, Defence. Menu button "Help", also from the hero page. Sources: Design/MOVEMENT.md, REACTIONS.md, glossary; only what is built. Asked the fight lead what differs (message queued).
- Fight lead on what is built (for the help book): Push, Throw, Stun (1.5 s), Slam built; Pull/Launch only in Dragon Flame. No separate Stun immunity; Move immunity only under Sanctuary / in Fire Dome. Giants are not knocked off their feet. No "one second without a new reaction". The "Status and hits" chapter waits for the fight lead's READY (`Design/REACTIONS.md`, "How the game does it").

## Workers (lead hands the building out, 27 December 2026)
- Owner: "i see some team leader is doing too much without assignig task to their member". This lead now plans, reviews, joins and reports only.
- Proposed as cards, waiting for the owner's click: `ui-pages` (help book page, log `Teams/work/ui-pages.md`), `ui-words` (help texts and patch notes, log `Teams/work/ui-words.md`). Model Sonnet.

## Rule for worker briefs
- CLAUDE.md, last rule (judge each ask of the owner first): in every new brief. The two waiting cards were made before it; their workers get it from CLAUDE.md, and the lead sends it when they start.

## 28 December 2026
- Both worker branches joined (09c0a52), compiles (`Tools/compile.sh`), `Tools/comments.py` clean. `help.txt` not yet readable by `HudHelp.cs` (old format).
- New rules: members test each other; Unity turns booked with the release lead; READY goes to the release lead; members are opened without asking the owner.
- 1.3 patch note lines from the words worker: in its READY (`claude/beautiful-kapitsa-fcae73`, 11024c5).
- Owner chose the help book layout (28 December 2026): "A but only 1 col". Sent to the pages worker (chapters left, one column of cards, scroll).
- Help book on (layout A, one column) with the shader clip fix (228f404). Tested outside Unity by the other worker: pass. Unity booking asked from the release lead. Not yet in `main`.
- 28 December: playground panel fixed (owner picture; 731407c) and list buttons act on finger up (6ce20c9), both joined. First Unity run failed on a one-frame flash in "menu to the notes", fix dbf5691 (unproven). Release lead has the turn for e66a22c / 6ce20c9. Screens not yet seen in Unity.
- Owner on the playground list drawing (28 December): "no need last ember / skill must be seen when swapping other tab / defense should only show base, block or evade / can stack tab under tab like current if can. just do not let it overflow. can combine pose and reaction? / add some fixed icon per common action, like action, defense, movement tab / pose and reaction can be fixed number of act for all char". Redraw with ui-pages; not built until approved.

## Where it stands, 28 December 05:35 (owner: stop at 6:00)
- Branch `claude/interface-e197ac`: help book (layout A, one column), Slab clipping, playground panel fix, list buttons on finger up, screen check for help and playground (a21c741). Compiles. NOT in `main`, not READY: help book and playground never opened in Unity. Next step: book a run of `touch "buttons and menus"` with the release lead, read the pictures, then READY.
- Playground list redesign: drawing only (`D:\AnimeArt\HeroGacha\interface\pictures\playground-draft-*.png`, 02:16). Owner's changes (above) being redrawn by ui-pages. Next step: owner approves the drawing, then build; missing moves go to the fight team.
- "Status and hits" help chapter: waits for the fight lead.
- Second drawing done (playground-draft2-*.png), sent to the owner, waiting for approval. Ask with it: Gentle Flame stays (under Actions) or goes like Last Ember; Push/Launch/Slam/Throw stand for "knocked back/down".

## Faults from the 1.3 run (log E:\Project\HeroGacha\Logs\live-9b8025d\touch.txt, a21c741 shipped); not fixed, stop at 6:00
- "help: no button: page pause": most likely the check only. `HudHelp.HelpButton` (hero page) and the pause menu pill both use `places["help"]`, so the hero page's takes the name (read in code, not proven). Fix: call the hero page's "herohelp". The help chapters are therefore still never pictured.
- "tap on Light hit: no button: it runs" (both heroes): not looked into; perhaps the button is hidden at that scroll place (check's fault) or a real tap fault. Open the playground and try.
- "before the buttons / before the menu: page play", tap0/tap1 "reacts": page "play" stayed up after the fight's playground part. Perhaps `Hud` does not close "play" when `Playground.Leave` is called without `Quit` (not checked).

## Plan: new playground list (approved 28 December 2026)

Drawing: `D:\AnimeArt\HeroGacha\interface\pictures\playground-draft2-*.png`. Owner's words: in STATE.md and above.

Decided: Gentle Flame stays under Actions; Push, Launch, Slam, Throw stand for "knocked back / down". The brief has the newer file split: `Playground.cs` and `PlayCheck.cs` ours for this job, `Orders.cs` and `PlayMoves.cs` fight's.

What it is: skill row stays above four tabs with fixed signs (Actions, Defense, Movement, Poses). A tapped skill opens one row under it (Once, variants, Over and over). Block and Evade open one row (Then counter, shot, only). No tab scrolls. A button that is not built is grey with "not built yet".

Steps and files:
1. Fight team first (or the same join): `Playground.cs` and `Orders.cs` are theirs. Needed: groups that match the tabs (Actions with sub-heads Close, Dash attack, From afar, Casting; Defense with parent and children; Movement; Poses); a flag "not built"; Last Ember out; `claude/lin-attacks` (Attack 1 and 2 in place of the chains) joined before.
2. Missing moves, each from the fight team or grey until then: Walk, Run, Dash as buttons; Idle, Victory, Get up as buttons; Lose, Draw, Injured (poses from design); Over and over (repeat one action until another is tapped); Only block, Block a shot, Only evade; Celestia's Block, Evade, second staff move.
3. Ours: `HudPlay.cs` (tabs, opened row, three-column poses, no scroll); tab signs in `HudParts.cs` / `Sign` if one is missing.
4. Ours: checks `BookCheck.cs` (Yard: every tab, every opened row, pictures, nothing cut, nothing over the panel's edge). Fight's: `PlayCheck.cs` presses by name and must follow the new names.
Checks: `bash Tools/compile.sh`, `Tools/comments.py`, drawing outside Unity (`interface\mock\playground.py`), then in Unity `touch "buttons and menus"` and `touch "playground"`, pictures looked at. Workers: one for the page (medium).

## 1.3 fault "before the buttons: page play" (looked into, 28 December)

Not a fault of the pages. In `Logs\live-9b8025d\touch.txt` the leap part (line 73) broke with a destroyed hero and the page already "play": the playground was switched on during that part, so every later menu check met it (`Hud.Update` opens "play" while `Playground.On`, as it should). What switched it on is not known; a click in the Unity window would explain it, not proven. The playground part later ends "back in round 1" ok. Nothing to mend unless it comes again.

## Owner, 28 December 2026: decide yourself

"Tell ur agen to not ask for obvious and to do when confident that it suit my style best, for now I dont want to baby sit too much". Obvious or confident: do it, name it in READY. Unsure between two: the nearest to their words, easy to change. Still theirs: money, sign-ins, downloads, installs, deleting for good, messages to people, a new class, what they said they want to see first. Tests stay.

## Help book: what has an entry (28 December 2026)

Owner: "Basically any thing ing should have some what help defined only exception is some complex deep logic. For now try go deep as much as u think i would alloe, then we fix from there". A new thing without an entry fails `Hud.HelpGaps` (run by `BookCheck`).

- Fight screen: Top line (round, enemies, best, dots), Top buttons (pause, AUTO, speed, new-version mark), Hero cards (face, numbers, barrier bar), Skill squares, Health bars, Signs, Numbers and words, Floor markers, Ultimate banner, Camera. Stick: First fight, Lead a hero.
- Rounds: Round (count, growth, giant, healing between), Defeat. Restart round: First fight, Team positions.
- Hero numbers: Health, Attack, Attack speed, Defense, Critical hit, Mana. Evade and block: Defense. Speeds: Movement.
- Menus: Pause menu, Settings, Weather (lightning), Heroes (list and page), Playground (tabs and buttons), What's new and updates.
- Left out: looks only (craters, scorch marks, flashes, clouds), keys of a PC, classes without a design.
- Gap check: `^` lines and `Hud.HelpGaps`, run by BookCheck. Drawn: 13 chapters, 0 cuts.

Typed into `help.txt` because the code has no named constant: enemies per round (6 in round 1, plus 2, up to 40), 8 at once, 12 % stronger, 25 % heal, lightning 28 %. Change the text when the rule changes.
