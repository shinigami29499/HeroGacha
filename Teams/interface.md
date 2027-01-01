# Interface team

**Held by:** Claude Interface lead (side session of the coordinator `local_1269bfa5-8fc0-4a4b-aac2-a014d2d3417f`), branch `claude/admiring-cannon-b15af6`, since 30 December 2026.

## Now (1 January 2027, Interface lead 152, branch `claude/interface-152-5e4616`, not released): READY

- **Seven heroes** fit the fight row, the pause page, the saved teams, the page before a fight and the team page. What changed, what was checked and what was not: `Teams/log/interface-152.md`.
- Pictures: `D:/AnimeArt/HeroGacha/work/interface-152-2027-01-01/`.

## Now (31 December 2026, Interface lead, branch `claude/awesome-kare-ba5155`, not released)

- **Mail** is one framed window after the owner's sample; a claimed letter has "Delete" (`Progress.Delete`); UI writer's words `mail.to`, `mail.remove`. Seen in batch Unity at 1920x1080 and 2000x923. "buttons and menus" and `pages` not run.
- **Tall hero cards** (narrower than 0.65): cut at the waist by the face (`HudBook.cs`, `Faces`, `Waist`). A new hero needs a line there. The team page before a fight was not pictured in Unity (the check showed the fight); checked by the same arithmetic in a drawing.
- **Story faces:** `Tools/face_cut.py` cuts them from commit `4565e896` (do not rerun `talk_faces.py` or `face_sheet.py` over them without it). A new face needs its measure there, and `alphaUsage: 1` in its meta. Evamor unchanged.
- Pictures: `D:/AnimeArt/HeroGacha/work/interface-lead-2026-12-31/`.

## Now (30 December 2026, Claude Interface lead, branch `claude/interface-lead-pro`): READY

**Held by:** Claude Interface lead (coordinator `7f390958-ba90-45a5-b8f7-7ea4dad754b5`), since 30 December 2026. This replaces the holder named further down.

- **1.33 leftovers, done.** At 16:9 the list column of Heroes was too narrow for six class chips. The field now gives way there (`FieldW`, at most `PageW - 130 - 1174`), the sorting chip is 170 wide, and the bonus boxes hold a title of two lines. The phone shape keeps its field width. Severine, Nashira and Isveig show with their cards on Heroes.
- **Playground tab overlap:** not reproduced. `touch playground` at 16:9 ran through without a `WRONG`. Nothing changed for it.
- **Checked** (batch mode, `E:/Project/HeroGacha-UI`, `ce317768`): `pages` 85 of 85 at 1920x1080 and at 2000x923; the "screens, heroes" line of "buttons and menus" ok at 16:9. Not tried on a phone.
- **Open, not this batch:**
  1. Design: the skills of Severine, Nashira and Isveig all show Lin's fire fist as their picture (the class passive has its star). "buttons and menus" reads `WRONG` on those skill pages and on their hero pages for this.
  2. "buttons and menus" now runs to its end at 16:9 (946 s, `66f521c2`). The `NullReferenceException` in `Screens` and the `0 x 0` skip button were one fault of the check, not of the game: an earlier step left the chapter list on the last world, so the check tapped a chapter card that was not there. Mended in `BookCheck.cs`. Five page fades still read `WRONG` (10.7 to 13.8, 8 is allowed).
  - In a freshly started batch editor, run `build` before `touch`, or "buttons and menus" breaks off at once in `Touch`.
  3. Item 3 of the brief, the weak pages, was not started.

## Help book (owner, 30 December 2026, with a screenshot: "canbe better")

Before: `D:/AnimeArt/HeroGacha/work/ui/help-owner-2026-12-30/help.webp`. Written in `55b2891b` (tabs on top, entries at the left, a filled card with two fields, smaller letters, no dashes on the page ground), compiles, **not seen in Unity, no after picture yet**: all three heavy slots were taken. In the Unity turn run `touch` for the help book (`BookCheck`, part "Manual": every entry, nothing cut, finger sizes) and take `help-*` pictures.

## Summon screen (owner, 30 December 2026: "summon ui like this better"), sample `D:/AnimeArt/HeroGacha/work/ui/summon-owner-2026-12-30/banner.png`

| Picture | Wanted | Built |
|---|---|---|
| `banner.png` | banners as tabs with art at the left, a large panel with tag, title, rules and guarantee count, full art at the right, currencies and home on top, shop lower left, details buttons, draw once and ten times lower right | written (`HudGoods.cs`, `RecruitPage`), compiles, **not seen in Unity** |

Left out because the game has no such rule: time left, a rate that rises for a limited time, rarity stars of a hero, small cards of other featured heroes, several banners of different kinds, a menu button, a "hero info" button (needs a word). Unity turn: `ready`-like look at `recruit`, `recruit-chances`, `recruit-past`, and BookCheck's recruit part (`bash Tools/touch.sh`).

## Batch for the release after 1.30: the owner's UI samples, finished

All four sample screens were already built by the last lead and are in the 1.30 join; the release lead's pictures (`D:/AnimeArt/HeroGacha/work/release-130/after-pages`, 30 December 00:19) show them for the first time. The table below is older than the code. What still falls short, one commit each:

All five are written, committed one by one and compile with `bash Tools/compile.sh`. **None has been seen in Unity** (3.7 GB of memory free on 30 December, the release lead at work).

1. [x] Team screen before a fight: the cards take the whole drawing, not the face tile; the giant is named under the rounds.
2. [x] Home: the Recruit banner shows face and shoulders.
3. [x] Hero page: larger numbers and skills, "... PASSIVE" in two rows, the title plate inside the margin.
4. [x] Heroes and team: the field is looked at 0.5 m lower, so the lanes end above the bonus boxes.
5. [x] Shop, Items, Mail on framed panels; shop cards as high as the page.

**Next step, one Unity turn** (free heavy slot, 6 GB free, not during a release build): `glass phone`, `touch pages`, look at home, ready, hero-Lin, hero-Lielle, hero-note, heroes (nobody's head cut at the top of the field), shop, items, mail; `bottom row` is not needed; end with `glass wide`.

Enemy tiles are on the team screen too (Design's `4e3ab338`, cherry-picked; `Arena.Kinds`): look at `ready` in the same turn and commit the `.meta` files Unity makes for `Assets/UI/Resources/Foes/`. Not done: a heading over the tiles (UI writer); round icon buttons and row text were not measured one by one against the owner's least sizes.

## The owner's UI samples (29 December 2026): the look wanted. Do not ask for them again

All in `D:/AnimeArt/HeroGacha/work/ui/size-owner-2026-12-29/`. Our own design, nothing copied from the game in them. Sizes and the flat main button: `Teams/confirmed/owner-preferences.md`.

| Picture | Wanted | Built |
|---|---|---|
| `czn-home.png` | least size of buttons and letters | part: letters 24, Back 80, main button in `7bf8135b`, not seen in Unity; round icon buttons and row text not gone through |
| `czn-build-preset.png` | pages fill the screen | no |
| `czn-details.png` | the hero detail page: heroes in a rail at the left, sections as a list, the hero large in the middle, a dense panel at the right with level, stats, skills and the two buttons below | no: our hero page has the art at the left and the rest at the right |
| `czn-banners.png` | banners: wide rows with art and a short coloured title | no |
| `czn-pregame.png` | the team screen before a fight: the team as tall cards, the fight's enemies and rewards at the right, one button to enter | no: Fight starts at once |

The owner also said "hero art look stretched": `144ab970` holds `ce666f2d` (portraits keep 1336 x 1872, not scaled to a power of two), and the Unity turn ran on it.

## Unity turn finished, 29 December 2026, 22:10 (Claude lead): pass, with minor bugs

- **Ship:** `144ab970` on `claude/interface-lead-5-dc7086` (= `e23b5b70`, the .meta files Unity made, and two mended checks). Later commits on this branch are not tested: do not take them with it.
- **Ran in the visible editor:** simulator `build`, `progress`, `places`, `evamor`, `cues 6`, `yard 2` ok; "pages" at glass phone and glass wide, no WRONG; "bottom row" all ok (both of Evamor's squares for the sisters, the wolf and the angel); "music" alone all ok, no changed `.meta` in `Assets/Sounds`; "buttons and menus".
- **Left from "buttons and menus" (minor):** "soft, help book to menu" changes 8.3 where 8 is allowed; "home" reports homenews over homestory and the playground reports playtab0/1 and 1/2 overlapping on two boards of "Everyone". The pictures show nothing on top of anything; most likely the checks, not proven (the run of 21:20 had neither). Celestia has no soft face: not judged, the calm face is shown.
- **Not done:** Evamor's playground and one ordinary fight with her watched by eye (Fight lead); nothing tried on a phone.
- Check output: `D:/AnimeArt/HeroGacha/interface/turn-2026-12-29-night/` (before pictures: `interface/phone-pages/`). Test frames removed by the owner's storage rule; a few for review are in the shared notes folder of the sessions, `interface-turn/`.
- The main folder is back on `main` (`e1de17ff`), its uncommitted files as before; lock off; Unity left open.
- **Next:** the owner's words of 21:14 to 21:25. A flat main button, letters at least 24, Back 80 units high: written and compiling outside Unity in the newest commit, not seen in Unity; needs a turn ("pages" in both shapes, "buttons and menus"). "Fill the screen" (large panels, no empty ground) is not begun.

## Copilot Unity turn, 29 December 2026, 21:00 (branch `hand4-fsocp-interface-unity-turn`, on `c4619eb5`): short, cut off by low memory

- **Done:** simulator `build` clean; `progress`, `places`, `evamor` (seeds 1 and 2, every rule ok), `cues 6` (all ok), `yard 2` (ok). Unity compiled the branch (`Csc ... Assembly-CSharp.dll` ran, domain reloaded). A first compile in the log showed `error CS0103/0117` for `Hud.Size`, `PageH`, `Finger`, `RowOf`; it came from the checkout moving files under Unity and the next compile passed. If it comes again, look at the last compile in `Logs/editor.log`, not the first.
- **Fixed:** `Tools/sim/Twins.cs`, Turned Blade: `First()` threw "Sequence contains no elements" when no foe was free; now it waits half a second and tries again.
- **Not run (the coordinator reported 0.7 GB free RAM, floor 3 GB, so no more Unity work):** "pages" at `glass phone` and `glass wide`, "buttons and menus", "bottom row", the story scenes with moods, Evamor's playground and fight, "music", the settings page and hero page seen in the game. **No new pictures exist**, so no before and after for the three pages. The turn was ended (`turn.sh end`, lock off, main folder on `main`). Unity was never closed.
- **Next:** a turn with enough free memory, exactly the steps of the handover below from step 2 on.
- **Owner, 29 December, 21:07 (via the coordinator): live work in a visible editor, so the owner can watch.** The only editor is the owner's, open on the main folder `E:/Project/HeroGacha`. The live checks (`live.sh`, `touch.sh`) talk to that window, and `turn.sh begin` puts that same folder on the branch under test. The coordinator's rules for this run are to leave that editor open, start no second editor and not touch the main folder. Under those rules a visible run cannot be done, so it is blocked, and no headless run replaces it. A visible run needs a change of those rules, and only the coordinator can make it.
- **Coordinator, 21:15: the owner may switch their editor to this worktree by hand.** Read-only check of what this worktree lacks for the live checks:
  - Ignored files the fights need, present only in the main folder: `Assets/Moves/*.fbx` with their `.meta` (20 files, 19 MB), `Assets/Guest/` (the stand-in hero), `Assets/UnityChan/` (141 MB) and `Assets/Generated/` (the built bodies: Eva, Mor, Celestia, Lielle, Common, six Unquiet, with controllers and materials). Without them `Arena` loads no body ("The body of ... is missing"), and `Game / Build ...` cannot rebuild them without the moves and a hero. They are not ours to hand out, so they are never committed; the owner copies them in or says we may.
  - No `Library/`: the first open imports the whole project, which is heavy and needs the free memory the coordinator asks for.
  - The tools assume the main folder: `live.sh`, `touch.sh`, `film.sh`, `turn.sh`, `interface/go.sh`, `sheet.py`, `window.ps1` all name `/e/Project/HeroGacha`. The editor side (`Live.cs`, `Autopilot.cs`) uses `Logs/` inside the open project, so only the scripts need to follow the project folder. `turn.sh` is not used in such a run.
  - UI writer, 21:15: the two Evamor tabs in `Forms_` (`HudBook.cs`) both say "Angel"; the writer's words are "Angel, spear" and "Angel, bow", or "Spear" and "Bow" if those do not fit. Their lines are in their commit `bc653776`. Look at it in the hero-page check.
- The Design lead set `nPOTScale` to ToLarger in five `Assets/UI/Resources/Cards/*/*.meta` files against the raw 13 MB pictures: do not touch those, check `contents.txt` after the next build.

## Handover, 29 December 2026, evening: start here

The owner moves from Orca to Claude sessions ("time to swap to claude. wrap ur work all now"). The Orca session of this team has stopped. Its branch is **`claude/interface-evamor-2`**; the newest commit is the one that holds this note. Nothing of it is in the game yet, nothing runs, no lock is held.

**In the game:** the mended pages (`claude/interface-pages` `05ef46c2`) are in `main` and in 1.28, if the release lead has published it.

**Pushed, not in the game, all on `claude/interface-evamor-2`.** It compiles against Unity's libraries. **Nobody has seen it in Unity, and the simulator has not run on it** (one build failed at `Tools/sim/Crush.cs`, which is mended; the "ok" lines after it came from an older build and count for nothing).
1. Story talk with face cards and moods.
2. The right side of the hero page.
3. The settings page.
4. Evamor's second design: her two ultimate buttons, health and mana of each sister, the angel's role with its seconds, the thread, five tabs on her page. It holds the Fight lead's `cfd1e494` (rules, moves, bodies, effects, sounds, texts) and `main` of 1.28's evening.

`claude/interface-talk` holds 1 to 3 alone, with the first nine faces only. It can ship without Evamor if she is not ready; take `9dfb94c3` along.

**Next step, one Unity turn of about 45 minutes** (place in the queue: the release lead knows it):
1. First the simulator under the heavy lock, about 2 minutes: `bash Tools/sim/run.sh build`, **look whether it says "error"**, then `progress`, `places`, `evamor`, `cues 6`, `yard 2`.
2. `bash Tools/turn.sh begin <commit> "<who: what for>"` in the main folder. Put new `.meta` files into the branch.
3. `Tools/live.sh "glass phone"`, then `bash Tools/touch.sh "pages" <copy>`; the same with `glass wide`. Look at every picture yourself.
4. "bottom row" (presses both squares for the sisters, the wolf and the angel), "buttons and menus" (five minutes, nobody else may use the computer), the scenes with their moods.
5. For the Fight lead: Evamor's playground, Call Her Down and Falling Star sent by hand, one ordinary fight with her. Does the change into wolf and angel look right, does Eva's thrust after a parry meet the enemy, does the card follow the one who still stands? Every WRONG goes to the Fight lead.
6. For the Sound lead: no changed `.meta` in `Assets/Sounds`; `music` run by itself, only its WRONG lines; no audio error in the console.
7. End with `glass wide`, then `turn.sh end` until it says "lock off".
8. Pictures of the hero page, the settings and the story talk at 2000 x 923 to the main session, beside the old ones in `D:/AnimeArt/HeroGacha/interface/phone-pages/`. Then hand the commit to the release lead.

**Waiting for others:**
- Design: two faces (Celestia soft, Lielle sad), as single commits of `claude/design-lead-4`. Never merge that branch: it holds the flat skill squares the owner refused. The new painted squares; Evamor's go to `Cards/evamor/<name>.png` and need no code. Six item pictures and the place behind the draw.
- VFX: the graphics levels. The row in the settings is built and hidden (`Hud.Levels`); join their newest commit, keep their `Quality.cs`, set it to true.

**Open:** nothing was tried on a real phone and the speed was not measured there. "buttons and menus" last had two WRONG: "moving row, after closing" 0.6 MB (old), and "menu to the notes" 8.1 where 8 is allowed (the fade was made slower afterwards, not run again). Help cards for "Ultimate" and stacks are wished for (words: UI writer).

**Good to know:**
- `Tools/interface/`: `ed.py` changes the long lines of the `Hud*.cs` files safely, `sheet.py <out.jpg> <width> <pictures>` lays pictures side by side, `go.sh <commit>` brings the main folder to a newer commit inside a turn.
- A check that measures fades gives false WRONGs while something else compiles or runs. "music" is only right when it runs alone.
- `row-aim` and the barrier check in `RowCheck.cs` count blocks (`Hud.RowOf_`), not places in `Hero.Team`, because Mor has no block of her own.

## Before the handover (Orca, 29 December): details

- **Counts before everything below: the screen pass (owner, 29 December, evening).** Their words: "This look pretty bad ... Plz check all"; "combine with team"; "Some can be bigger, some shoul same, some small"; "Back button not consitent location. Also some ui too close to edge"; "add setting for graphic". All of it is on `claude/interface-team` and goes out with it as one.
  - **Seen in Unity on 29 December, 17:00, every page at 2000 x 923 and at 16:9, each also with a camera hole:** boards as wide as the glass; the hero page and recruiting with the hero on half of the glass; Heroes and Team as one page (`Gallery` in `HudBook.cs`, field in `HudTeam.cs`; the page "team" is only another name for "heroes"); one Back button (`BackOn`); one margin (`EdgeL` and so on, for the fight too); larger portraits of the Design lead; the rule in `Design/UI.md`, "Every size by its worth".
  - **The check "pages"** (`HudEdges.cs`, `bash Tools/touch.sh "pages" <copy>`, 46 s for one shape): every page and popup, WRONG for a Back elsewhere, something to read or touch over the margin, words out of their place. It cannot judge beauty or things lying on each other: look at the pictures `Logs/demo/page-<size>-<name>.png`.
  - **What ships is `claude/interface-pages`:** the same pages without the graphics levels, whose row is hidden (`Hud.Levels`). `claude/interface-team` also holds `claude/vfx-graphics` `701020f0`, which nobody has seen in Unity. When the VFX lead says the levels are ready: join their newest commit, take their `Quality.cs`, set `Levels` to true.
  - **Next:** the graphics levels, then the new Evamor. **No standing figures and none of the skill squares of `1ad4974c`** (owner, 29 December, evening: "Whole stamind figurre is forr what. I only need the art to fit the frame . Nothing more"): `Standing` stays off, the card pictures fill the frames; all lines below about cut-outs are over. The squares are being painted anew. Not tried on a phone, frames not measured there.
  - A Unity turn must end with `glass wide`, so that the owner's window is as before.
- **On `claude/interface-talk` (made of `05ef46c2`, compiled, not seen in Unity), after three wishes of the owner on 29 December, evening:**
  1. "Throw in the face card better, u csn create diff emotion if needd": the story talk shows the speaker on a face card at the left of the words; the large figures are gone (`HudScene.cs`, `Cast`, `Mood`). Moods stand in `scenes.txt` ("Lin (sad): ..."), marked by the Story lead (`b05276e1`, only that file taken). Files: `Cards/<folder>/face-<mood>.png`, 1024 x 1024; nine are in (`9331d732`); for the others the sheet `faces.png` serves, or the calm face. Missing: Celestia soft, Lielle sad.
  2. "Hero detil look better. But still can imprvoed, focus on the rright bar": three large numbers on one plate and four small ones below, the ultimate larger with a golden edge, passives round, the kind under each name, the cost beside Level up; the three small faces beside the tabs are gone (`Book` in `HudBook.cs`).
  3. "Setting ui is bad": three groups at the left, one panel with plain rows at the right (`HudSettings.cs`). The frame times of the last fight are hidden; a tap on the name "Frame rate" shows them. The UI writer has confirmed the group names.
  - **In the Unity turn:** "pages" at `glass phone` and `glass wide`, "buttons and menus", scenes with each mood; send the main session before and after at 2000 x 923 (before: `D:/AnimeArt/HeroGacha/interface/phone-pages/`).
- **Evamor, second design: built on `claude/interface-evamor-2`, compiled, not seen in Unity.** Holds `claude/interface-talk` and the Fight lead's `cfd1e494` (rules, moves, bodies, effects, sounds and texts, main 1.28). The Fight lead is in charge; words of the owner: `D:/AnimeArt/HeroGacha/work/briefs/evamor-2-words.md`, `Teams/confirmed/twins.md`.
  - In the fight (`Built` in `HudRow.cs`): no skill with a waiting time. While both sisters stand Eva's ultimate is at the left and Mor's at the right, each below her own health and mana; in a true form the two ultimates of the form, over one bar. A small sign on Eva's face shows the angel's role and the seconds until she changes it. The thread `Bond` lies on her bars.
  - Aiming, hints, banner and lines know which of two ultimates is meant (`n`, 0 or 1).
  - The hero page has five tabs (`Forms_` in `HudBook.cs`): Eva, Mor, Wolf, Angel with the spear, Angel with the bow, each with its numbers and skills; the skill page follows. The picture stays that of the two sisters.
  - Skill squares: `Cards/evamor/<name>.png`, names in `SpiritTile` (`HudSkill.cs`), the same as in the Design lead's `squares.py`. As long as one is missing its sign stands on a dark plate. `skill0..3.png` of Evamor are used nowhere any more.
  - Checks: "row" presses both squares for the sisters, the wolf and the angel; "pages" of the heroes go through all five tabs. Neither has run yet. In the Unity turn also: Evamor's playground, Call Her Down and Falling Star sent by hand, one ordinary fight with her; for the Sound lead "music" alone, no changed `.meta` in `Assets/Sounds`, no audio error. Every WRONG goes to the Fight lead.
- **"music" is judged only when it runs by itself.** After other parts the clock of the sounds has jumped (`Sound.Now` changes with `captureFramerate`), and the music stays at 60 %. That happens only in checks.
- **Nothing else may work on the computer while "buttons and menus" runs:** the "soft" lines count pictures, and a compile beside it makes them WRONG.

- **New wishes of the owner, 29 December, in the order they are built** (after the Unity turn of `claude/interface-realms`, which goes first as soon as the release lead hands over). All on `claude/interface-alive`, made of `claude/interface-gacha`. Nothing waits for a look first; each step is checked, shipped, and then the main session hears what to look at.
  1. **"Make the ui more alive. Onlick, bg motion stuff..."** (msg_2f9cd20cc0fc). Shared pieces in `Assets/Game/HudLife.cs`, so that every page has them: what is tapped gives way, springs back and lights up; the parts of a page arrive one after the other; numbers count up; a calm motion behind the pages. Nothing delays a tap. Only what is on the screen moves, the frame cap stays, and it is measured.
  2. **Heroes page: "show list with filtered calss elemenetal system"** (msg_2b5ec55bbc92): a grid of cards that holds many heroes, filters by class and by element; a tap opens the page of the hero.
  3. **Team page:** the five places and the heroes to choose from on one screen. "Team anrage is plsce and drag model intead of current", "Sllow max 3 per col only" (msg_da5098c26a78): the battle models stand on a field and are dragged; a mark shows where one will land; a fourth in a column is refused with a clear sign (words from the UI writer); a hero dropped on another changes places. The separate page "members" goes.
  4. **"Need better ui for hero detail"** (msg_768c734bcc7b): the page of one hero anew: large and alive, class, element, level and power at a glance, skills as icons with a short tooltip that grows, raising shows before and after, story and lines in a quiet place, a push goes to the next hero.
  5. **"Improve gacha system, interface"** (msg_2bb777f6e209): `Design/RECRUIT.md`. The light of the draw is ready: `claude/vfx-recruit-light` `9e48e291`, component `Omen` (`Wait`, `Gather(rank)`, `Open`, `Clear`, fields `card`, `Ready`, `Card`); not run in Unity; tell the VFX lead what is wrong with it.
  6. **"Beytet item ui. Not all stuff need to be sharp border box check all uu"** (msg_b15465275ab4): items with character and a rarity one can see, in items, shop and wherever a reward shows; and every screen, popup, tooltip, bar and button, the fight included, without needless boxes. The set of shapes: `Design/UI.md`, "Shapes and motion". Keep a list of all screens, before and after.
  - Order set by the main session (msg_a23a9a665e17): shared pieces, heroes list and hero page, team page, recruiting, items and shop, then missions and mail. Up to two workers on pages that share no file. Each step ships by itself.
  - **29 December 13:40, counts before the lines below:** `claude/interface-realms` `21540d3b` ran in Unity ("buttons and menus", "bottom row": 420 ok, only the old "moving row" WRONG) and is with the release lead for 1.26.4. Alive, recruit and team compile. Everything goes out as one: `claude/interface-team` `045839dc` (compiled at `e48aebb0`; joined after that and not compiled: the sound branch, the music check, `d2e34ccf` with main 1.26.4), with `claude/gacha-rules` `8f4151ef`. "progress" and "places" were right in the simulator before that last join; run both and "cues 6" again. Unity: we wait for the release lead's handoff (queue: 1.26.4, Motion lead, Design lead, then us).
  - **For the Sound lead in that Unity turn (msg_2db22f5bac5b; the check `efe354f0` is joined):** after the import no `.meta` in `Assets/Sounds` may be changed; `bash Tools/live.sh touch music` (about two minutes, read the lines that begin with "music" in the progress file; a WRONG may be a fault of the new check); the settings page with "Music", moving it changes the loudness at once; by hand one draw with a great result and one skipped, after the skip neither `DrawWait` nor `DrawGather` sounds on; no "sound without a place" and no audio error in the console. Send them ALL "music" lines, also the ok ones. In the build: the five files of `Assets/Sounds/Resources/Music` in `contents.txt`, budget 8 MB (tell the release lead).
  - After the first import of new sounds look at `git diff --stat -- Assets/Sounds`: Unity rewrites the `.meta` files with the old import rule. Put them back, or `turn.sh end` refuses.
  - **Story mode in the order of time (Story lead, msg_746df21a523a, texts `4d7ca9aa`, joined):** in the same branch, not compiled. `Tale` holds all places of `chapters.txt`, `Chapters` only those with a fight (index 0 to 7 as in the saves); the player reads `Shown(fight)`, the place in the file. Places with "~ pending" are quiet tiles without a touch. In a scene only those who speak in the chapter stand; words of nobody between spoken ones keep the heroes there, unlit; Lin's coming in belongs to fight 2. Fight 1 looks for `Places/village` and else shows the court in the dark, on the result page too. To look at in Unity: the list with four columns and four rows, `first-start`, `scene-first`, `scene-between`, `scene-chapter2`, every page of a chapter (which one does not fit goes to the Story lead). Asked for: the village at night (Design lead), "Appears from chapter 2" in help.txt (UI writer, fact `secondfight`).
  - **The village (`Places/village`) and Lielle's clean standing figure are joined (design lead `64fd8178`).** `Standing` stays off until all have one. The loops of Lielle and Celestia are gone with their old pictures. Lines for ASSETS.md came with that commit.
  - **Lin fights alone in fight 1 (Fight lead, `cfe8f3cf`, msg_7d80c37879db) and the new line of fight 6 (`956e908c`):** joined, head `1a6ba118`, not compiled. `Lone` in `HudBook.cs` leaves out the team tile of the pause menu and "positions" on the heroes pages while that fight runs. Evamor `5b4b61db` came with it (weapons of light and smoke, VFX note). To look at: the row in the fight with one block, `pause-story`, the figures of Eva and Mor on the team page. **Waiting places, story texts and the lone fight go to the release lead as one commit.**
  - **State, 29 December 13:00: all six steps are written, nothing of them is compiled, checked in the simulator or seen in Unity.** Each branch holds the one before it:
    1. `claude/interface-alive` `fcb74b26`: steps 1, 2, 4, and items, shop, missions, mail and result of step 6.
    2. `claude/interface-recruit`: plus step 5 with the rules (`c3a3bc45`) and the light (`9e48e291`), and the soft shapes on chapters, pause menu, end, patch notes, settings, help, playground and hints.
    3. `claude/interface-team`: plus step 3 with the Fight lead's `8eaa8015` and `4d193708` (columns, `Exhibit.Make`, Evamor, `main` up to `d89a50e1`) and the UI writer's final words (`claude/words-recruit`, `claude/words-columns`).
  - **When the lock is ours:** compile all three, simulator `build` and `cues 6` in full, `Tools/comments.py`. In Unity: "Game/Build Evamor" once in the folder, "buttons and menus", "teams", "columns", "playground"; look at every picture; measure pictures a second and overdraw on home, hero page, recruiting and team.
  - **To look at first:** the standing models have never run in Unity (first picture, hair and cloth while dragged, Celestia's staff), tell the Fight lead what is wrong; the light of the draw, tell the VFX lead.
  - **Still open:** the sheet of every screen before and after; painted item pictures (msg_b7532bbc2894) and the place behind the draw from the Design lead.
- **The rules behind them, from the Fight lead (msg_bd8942018ae3).** Recruiting (`claude/gacha-rules`, commit follows): great 5 % (a hero, or 40 shards of one the player has), rare 35 % (10 shards), common 60 % (250 coins 40 %, 3 books 20 %); the 30th draw after the last great one is great; one hero can be looked for (`Progress.Wish`, half of all hero results); one free draw a day; ten cost ten tickets. Stars 0 to 5 cost 20, 40, 60, 80, 100 shards, 4 % attack and health each (read it from the rules). `Drawn { rank 1-3, hero, fresh, shards, gives, sure, at }`, `Progress.Recruit(count, free)`, `FreeDraw`, `UntilSure`, `Chances`, `Drawings` (50), `Stars`, `StarCost`, `RaiseStar`, `Amounts.SureAfter`, `DrawCost`, `StarsMost`, `StarGain`. Team: `claude/balance-126` `dd537eee` (msg_ba02f8207b19): `Formation.Most` = 3, `Fits(place, job, column)`, `Put(place, job, column)`, `Swap(a, b)`, `Of(place, job)`; place = 0 to 4 in `Progress.Team`, empty ones counted, the same as in `Progress.Seat`. In the field ask `Arena.Stands(hero.Slot)`. `team.full` in screens.txt is provisional (UI writer). Autopilot "columns" must be written anew with the new page.
- **Asked for:** the light of the draw (VFX lead), a place behind the draw (Design lead), sounds of the draw and of taps, pages, picking up and counting (Sound lead, msg_8c3f8ec5b889, msg_3592f169e301).
- **Task 1, the owner:** "Also the ui is better. But i am the kind of guy who dknt like big ui, big font". Everything smaller, one place to tune it (`Hud.Size` in `Assets/Game/HudSize.cs`), the places a finger touches stay large enough. The rule: `Design/UI.md`, "Small interface".
- **Task 2, the owner:** "Even maded stuff. Ex the story chat ui not very emersive and some model is bugged or qweird". The story talk screen (`HudScene.cs`) becomes a scene one stands in. After it, the other finished screens with the same eye.
- **The owner is away for the day** ("U work, dont ask me shit"): decide everything here.
- **dotnet build, simulator and Unity only while `D:/AnimeArt/HeroGacha/work/heavy.lock` is free or ours.** Never take it from others.
- **READY sent on 29 December** (msg_c5da33e9673e): `68556c7f`, code as run in Unity `037b7027`. The Unity turn is over, the lock is free, main folder on `main`. Run: "buttons and menus", "bottom row", "status", "camera drag", a demo fight. Not run: "teams" and "playground" on their own, anything on a phone; no new picture of the team page yet.
- **Built and run in Unity on 29 December:** the small interface, the story scene in the painted temple court, title and result, the hero page. Pictures: `D:/AnimeArt/HeroGacha/interface/small/before/` and `after/`. Checks and what they said: the READY mail to the main session, log in `after/`. Known and older than this work: "moving row, after closing" keeps 0.6 MB. "glass: a drag low at the left" failed once in five runs and passed without a change, as on 28 December. Not tried on a phone.
- **Cut-outs come back when the clean drawings are there, not before** (owner, 29 December, after seeing the whole-card panel: "Hmmm cutout still better than put a hold card in. But u need to refine the edge poly yeh?"; msg_2554dcd2cf0c). The panel stays until then (`Standing = false`). Hero page, team, result, recruiting and story talk switch together.
  - **Checked in the files:** Unity cuts nothing off. The heroes are plain textures drawn in a full rectangle (`textureType: 0`, no sprite outline), and alpha-is-transparency is on. The ragged edge is in the old drawings.
  - **How the new ones go in:** the drawing (1100 x 2300, eyes 550/332, head 270) is scaled by 2048/2300 and centred on 1024 x 2048, eyes then at 512/296, head 240. Sides that are powers of two let Unity compress with mipmaps (ASTC); 1100 x 2300 would be stored raw, about 13 MB each. Scale with premultiplied alpha, as `Tools/stand.py` does. Rewrite that tool for it, put the numbers into `Measures`, remove Celestia's fade in `Staged`, set `Standing = true`.
  - **To look at in Unity, enlarged, on a dark and on a light page:** hair, staff, blade, boots. If ASTC 5x5 shows at the edge, use 4x4; if the edge flickers, take `mipBias` from -0.6 to 0.
- **Sound (owner, 29 December: "i want sth more clear, beautifully. Also add environment sfx"):** the worker is done (`7843fe77`), its code was read, and the interface branch is merged in: `claude/sound-surroundings`, `.claude/worktrees/sound-surroundings`. Film: `D:/AnimeArt/HeroGacha/sound/listening-clip-surroundings-2026-12-29.mp4`. Nobody has listened to it yet, and nothing of it has run in Unity. Lines for ASSETS.md: end of `Design/sounds-sources.txt`.
- **Pictures stored raw (main session, 29 December, msg_7e15560fa43e):** `court.png` and `home.png` took 10 MB each in 1.26.2 although both ask for ASTC 5x5. Unity stores a picture raw when it has mipmaps and its sides are not powers of two (`E:/Project/HeroGacha-Build/Build/contents.txt`). Mipmaps are now off for both, which should give about 1.2 MB each. To check in the Unity turn: the format Unity reports, the look on the home, title, story and result screens; after the next build, `contents.txt`. The same fault: the `stand.png` of the three heroes (17 MB together), `portrait.png` and `still.png` (3.2 MB each). These are drawn smaller than they are, so they need another cure, together with the new drawings.
- **The lock: not before the release lead's handoff** (msg_4f14c454ad89; the design lead draws first). No waiting job is running. Then in this order: compile `claude/interface-realms` and `claude/interface-music-row`, `Tools/sim/run.sh build` and `cues 6` (read all of it), `Tools/comments.py`, then the Unity turn.
- **Final story texts are in (msg_59bcbe575aa2, `a46607c0`; replaces `a164a1e9`):** seven pages of the world (the row of tabs has room for seven, not for eight), `story.txt`, `voices.txt`, `chapters.txt` (chapter 7); Evamor's paired lines come one after the other as Eva and Mor, on the banner of the ultimate in two rows. "The child in the snow" fills its page to the last line.
- **Evamor's card (main session, msg_b0e75d95bd4c):** branch `claude/interface-evamor` in `.claude/worktrees/interface-lead-4`, made of `claude/interface-realms` and the Fight lead's `0fbef388`. Not compiled, not seen in Unity. One block for two bodies (`HudRow.cs`, `Built`): both faces in one card, Eva above with a black strip, Mor below with a white one, the fallen one grey; the health bar in two halves while `Joined`, one full bar when one is alone; `Current` builds the block anew when `Standing_` or her kit changes. The signs in the block are those of the one who is shown; Mor's stand over her head.
  - Joined with the Fight lead's `e2c5cb58`. Provisional pictures in `Cards/evamor/` (portrait, fight sheet, four skills, faces, and `eva.png`, `mor.png` for the card in the fight), cut by `Tools/evamor_art.py` from the design lead's draft `card-evamor.png`; to be swapped with the finished set. There is no `stand.png`: nothing shows it while `Standing = false`. ASSETS.md needs a line. The skills a sister has only when she is alone show their sign on a dark plate.
  - Her element is "Spirit" (UI writer, msg_540ed7c236f2). Order, agreed with the Fight lead: the Unity turn of `claude/interface-realms` first; then they join this branch, check her with her card and hand her over as one piece. They wait for the commit that compiles. Open: the design lead's finished set.
- **World page with a page for each part (main session, 29 December, msg_2c27e2300629):** branch `claude/interface-realms`, worktree `.claude/worktrees/interface-realms`, on top of `claude/sound-surroundings`. `world.txt` holds four parts, word for word from `a110cc4c` (replaces `f54f61ee`, msg_77bf253c4c53): "The world", "Argenmere, the Silver Kingdom", "Orisande and the Holy Council", "The village on the border"; each "# " is a page with a tab, "## " its one line. Tabs are as wide as their names, so a fifth part has room (Evamor's text is coming from the Story lead). To do: compile (waits for the lock), Unity "buttons and menus" with the pictures `legend`, `legend-1` to `legend-6`, in ONE Unity turn together with the sounds, which this branch contains; then READY to the release lead. The owner, 29 December: "Put ingame dont ask me, i review ig": nothing waits for a look first (msg_feb30083e8cf).
- **Volume of the music:** branch `claude/interface-music-row` on top of `claude/sound-lead`, label "Music" is final; not compiled yet. When it compiles, send the commit to the Sound lead (msg_d877b4dca3c0), who joins it.
- **Next step:** compile, simulator build and comments check passed on the joined sound branch (`db00c759`); the UI writer's labels are in (`b3c43118`). Do not take the lock before the release lead says that 1.26.2 is out. Then: `Tools/sim/run.sh cues 6` once more, reading all of it (only its last lines were seen), and the Unity turn, which comes after the design lead and the VFX lead: settings page, "buttons and menus", a fight; then READY with the film. Then the pages that still have the plain paper look: team, members, shop, missions, mail, items.

## Sound: handover to the Sound lead (29 December)

The Sound lead (`orca_session_id:0d970703-0afb-469c-8775-73166c9c3f47`) owns effects, surroundings, music and the sound code from now on. The Interface lead only runs the one Unity turn this batch waits for and keeps the layout of the volume rows.

- **Branch:** `claude/sound-surroundings`, worktree `.claude/worktrees/sound-surroundings`. It contains the interface work, `main` 1.26.2, and the two place pictures without mipmaps (interface, not sound). Start your own branch from its result once the Unity turn has passed; before that, faults found in the turn may still change it.
- **What is in it:** all 38 effects (94 files) cut again; nine loops of the surroundings, two temple bells, two thunders; their own volume (`Saved.Around`, first value 0.7); six sounds at once instead of eight; repeated small sounds up to 6 dB quieter; small sounds and loops step back under the great ones.
- **Code:** `Assets/Game/Cues.cs` (which sound for what, `Beds`: which loop where), `Sound.cs` (plays effects), `Surroundings.cs` (loops, bells, thunder), `Assets/Editor/SoundFiles.cs` (import settings). `HudSettings.cs` is the settings page.
- **Tools:** `Tools/sounds.py` cuts the effects, `Tools/surroundings.py` makes the loops (`seams` checks them). Texts: `Design/sound.md`, `Design/sounds-list.md`, `Design/sounds.txt`.
- **Sources:** `Design/sounds-sources.txt`, with the lines for `ASSETS.md` at its end. Recordings are from the Sonniss GDC 2024 bundle; the bells are calculated by our scripts. The originals stay outside Git.
- **Labels are final (UI writer):** `set.volume` "Main volume", `set.surround` "Background sounds".
- **Film, old then new:** `D:/AnimeArt/HeroGacha/sound/listening-clip-surroundings-2026-12-29.mp4`. It is not in `D:/AnimeArt/HeroGacha/listen/` yet.
- **Passed:** compile, simulator build and `Tools/comments.py` on `db00c759`; the worker reports that `run.sh cues 6` and the loop seams passed on `7843fe77`.
- **Not known yet:** `cues 6` ran again on `db00c759`, but only its last lines were read, so it is repeated before the turn. Nothing has run in Unity: import, settings page, menu check, a fight. Nothing on a phone. Crackle, or a stutter at the first sound, has never been listened for.
- **Nobody has listened to any of it.** All judgement rests on measurements.
- **Weak spots:** some hits, the critical hit and the button press are 1 to 2 dB under the common loudness, because their peaks are turned down. What the batch adds to the APK is not measured (2.15 MB of loops as source files), nor is the memory of the decoders.

## Stopped here, 29 December, 08:27 (the Claude app lead; older than "Now")

The coordinator asked every lead to write its note and stop after 1.26: the Orca main session takes over (`STATE.md` on `main`, "Handover"). Nothing of this team is running and nothing is uncommitted.

- **In 1.26 (main `e087aeef`):** the new look, aiming by hand, Lielle's skill pictures, Lielle as water, the longer rows of the help list, the recorded sounds.
- **Last commit: `claude/sound-126` `c89938c1`**, directly on top of `e087aeef`, sent to the release lead; when this was written they had not answered. It silences the ten sounds the owner has not heard. An APK built without it plays them. Compiled, moment check ok, not run in Unity.
- **When the owner says yes to the ten:** set `Cues.TenNew = true` in `Assets/Game/Cues.cs`, change the state lines in `Design/sound.md` and `Design/sounds-list.md`, run `Tools/sim/run.sh build` and `run.sh cues 6`. If only some are wanted, take those names out of `Cues.Silent`; the check in `Tools/sim/Cues.cs` lists the ten too.

**Waits for the owner:** the ten sounds, clip `D:/AnimeArt/HeroGacha/sound/listening-clip-lielle-2026-12-29.mp4`.

**Open, not started:**
- Listen to the running game for crackle and for a stutter at the first sound (Play mode or phone). The clips are mixed by a script and cannot show either.
- Celestia's four new skill pictures (`D:/AnimeArt/HeroGacha/celeste/skills-new/`, plain names, in the order Third Light, Sanctuary, Unbroken Vow, Return to Light) go in only after the coordinator's word, as a commit of their own.
- Not looked at yet: the help card "Ultimate", the hint for aiming, and the new look with Celestia's moving card.
- "buttons and menus" still marks the moving row as WRONG for 0.6 MB; it did so before these changes.

## Start here (a fresh interface lead)

This team keeps layout, screen code and drawings. It writes no player text: every word the player reads, and `Design/WORDS.md`, belong to the UI writer (owner, 28 December 2026; branch `claude/ui-writer`). Ask the writer for every new label.

### The big job (28 December 2026, from the owner, ahead of the rest)

Owner's words to the coordinator: "i want interface lead to go learn how to make good ui and actually make a good UI . now we start design whole thing . take chaos for example. add all ui like that, except game mode current have story mode? got it. go go amazed me". The coordinator's reading: study first (note in `Design/`), then a screen map and a drawing of every screen such a game has, our own look and art; only one game mode, Story (not built yet); no real money; game rules that are missing are marked stand-ins and listed for the owner; words from the UI writer. Screen map and home screen go to the coordinator first, then build screen by screen without waiting, and say what art the design lead must make.

Where it is kept: the study and the screen map in `Design/UI.md`, the drawing scripts in `Design/ui/`, the pictures in `D:\AnimeArt\HeroGacha\interface\pictures\ui2\`.

State: study written; all 22 screens drawn and their paths sent to the coordinator with the rules the owner has to decide and the art the design lead has to make (both at the end of `Design/UI.md`); title and home written in code. Next: heroes and hero page with the 5:7 cards, settings, records, then Story (chapters, stages, team, results). Screens that need rules wait.

### 1.23 and after (28 December 2026, 23:20)

**READY sent.** `claude/interface-fit` `19ec6b4c` (5:7 screens, Lin's card, Celestia's card B, Lielle's still card) and, on top of it, `claude/interface-faces` `e8c5500a` (face cards in the fight, closer crops, skill pictures at 512, Fire Dome without angle marks). The release lead takes one of them. Both ran in Unity ("buttons and menus", "bottom row", "columns", "camera drag").

- "nets 2" in the menu checks: probably meshes left in the open editor from older moving cards; not proven, needs a fresh start of Unity.
- The finger checks ("glass: ...") failed three times between 23:01 and 23:04 and passed on the same commits from 23:11 on. Cause not found. Asked for: zoom and drag on the phone build. When they fail, run them again before blaming a commit.
- Lielle's picture shows on chapter 7; the release lead decides.
- Fight picture: `D:/AnimeArt/HeroGacha/interface/ui3/pictures/fight-face-cards-unity.png`.

Lielle's picture on chapter 7 stays (coordinator). The release lead builds 1.23 from 23:19 on.

### Two branches since 23:35 (coordinator's order after `Design/REVIEW.md`)

- **1.24: `claude/interface-124` `9b025c77`: out on main as `b4837250`, 29 December.** Run in Unity: refresh, build, "buttons and menus" twice, one demo fight, pictures of all screens looked at. Not tested: a phone, Celestia's own body. In the window: `live.sh stop` before `live.sh demo`, else the demo does not start; `build` changes two .meta files in Assets/Base, put them back before `turn.sh end`. First Unity run by the fight lead (29 December, on `d66dca8a`, his fix for lost targets): the fight parts clean; "buttons and menus" had the touch place of the home button named by its picture, the members button 12 above the edge of the screen, and an old skill name in `WordCheck.cs`: fixed in `7121c694`. The Go buttons of the items page stand inside their rows since `9b025c77`. Still WRONG on purpose: "page Assassin, Gathering Tide needs 96 of 80" (nobody can open that page; to fix before Lielle can be chosen, 1.26) and "moving row, after closing: nets 2" (known, also on main). A touch place in `places` is always what takes the finger, 144 at least and wholly on the screen. Face cards, playground list, skill page, saved progress. New: the defeat page has Home beside "Fight again" and the back key leads home; a story fight shows its own rounds ("Round 1 of 3") and nothing names an endless fight or a best round any more; frame times of the last fight in the settings (`FrameLog.cs`: middle, and the time that 95 of 100 stay under).
- **1.25: `claude/interface-buttons-join` `fb3c2ac4`.** 1.24 joined in, and the table below. A new player starts in chapter 1 and gets the home screen after the first win (`Newcomer` in `HudHome.cs`); no Skip on the last line.
- **Recruiting and the gem shop wait for Lielle** (coordinator; planned for 1.26): one switch, `Amounts.Recruiting`. Until then gems, tickets and shards are kept but not shown, and the shop page is the daily gift alone. Missions, mail and the gift are there, as the owner's rules say.
- **No way to the endless fight** for the player: "Story mode is the only game mode" (owner, `Teams/confirmed/game-rules.md`). A tile for it was built on 28 December and taken out the same evening; it was my mistake. The endless fight stays for the checks only.
- **Both have only compiled.** Order of the window: VFX (since 23:34), fight, then we.
- **All words are in** (1.24 and 1.25). Do not merge `claude/ui-writer-2-3c9048` whole: it carries Lielle's rules from `claude/lielle`, which have only run in the simulator. Take only its word files.
- **Amounts** are listed for the owner in `Design/AMOUNTS.md`; the check "the story alone raises three heroes in step with its chapters" (`ProgressCheck.Pace_`) fails if they no longer reach. Still open with the fight lead: which level each chapter needs.
- **Checked on 29 December, 00:25:** all three branches compile, all 121 save checks pass on 1.24 and 1.25. Nothing after 1.23 has run in Unity. `Tools/sim/run.sh progress` runs the last build: always `run.sh build` first, else it checks old code. Next: the Unity window, 1.24 first.
- **1.24 is one candidate now:** main with 1.23, `claude/lielle`, the VFX branch and the fight lead's small fixes (`e496feee`) are in it. `claude/next-124` was NOT merged whole: through the words branch it carries a state of 1.25 from the evening (scenes, hints, old home and hero page).
- **1.24 also holds the VFX lead's READY** `e9ae616d` (29 December). In the Unity run watch the `celeste` line "the enemy beside her is stunned" after Unbroken Vow (`HolyCheck.cs`): it failed once for the VFX team and then passed twice. The fight lead found the cause in the check itself (an enemy just stunned cannot be stunned again at once) and corrected it in `6bb34793`; it compiles, but only the Unity run shows whether the line is right.
- **Stacks of attack and defense** (owner, 29 December; `Teams/confirmed/stacks.md`; for 1.26): the four signs are drawn (`Tools/ui.py`, on `claude/interface-look`): sword and shield, whole on a rounded plate for more (gold, blue), broken on a red plate with cut corners for less. `Weaken` and `Break` use the broken ones already. **Open:** the fight lead's counts through `States`; then the number on the sign (`Gather` in `HudRow.cs`), the signs in the block and over the head, and the UI writer's words. The fields of the sheet are all taken: "stick" and "speed" went for the new ones.
- **Colours of the damage numbers** (owner, 29 December, in 1.25 `c7c1803d`): no colours of elements. All damage to enemies is white, that of burn, bleed and poison small and a little fainter; every critical hit is orange (`Texts.Struck`) and larger with a stronger dark edge, else it is lost in Lin's fire; healing green, damage to heroes red. The digits beside the bars over the heroes are gone; the hero the player leads has the white edge of the card around the bar. To look at in a filmed fight: white in Celestia's light, orange in fire.
- **Quiet gradients** (owner, 29 December, on `claude/interface-look` `dfc07e2a`): two shades of one colour, the lighter one above, only on the main orange button, the bars (`Healthy`, `Manaful`, `Hostile` in `HudParts.cs`) and the ground of home and hero page (`Dusk`: the hero's colour at the left into dark at the right, one layer, no picture). Small orange buttons are plain. `Slab.shader` adds a grain of less than one step, so that long dark fades show no stripes: look at it on the phone. The other pages still have the pale ground; they follow if the owner likes it. Before and after: `D:/AnimeArt/HeroGacha/interface/fades/`, drawn by `fades.py` there; home and hero page are drawings, the fight is a real picture with the bars painted over.
- **1.26: `claude/interface-126` `fd2c2b71`** (29 December): `claude/interface-look` with the fight lead's `claude/stacks` `a556cd83`. The four signs show the number that is left: `power`, `snapped`, `guard`, `cracked`. Each bonus stands there once: Rising Flame, Last Ember, Sanctuary and Dragon Blessing have no sign of their own any more. Over a head no more defense (owner's older word). The barrier has the dome sign, as in the word list, because the plain shield is defense now. The UI writer's words (`claude/words-126` `9bbf22e7`) are joined in: skills, explanations, help, playground. To look at in Unity: the help card about the stacks has seven effect lines; tell the UI writer if it is too long. Compiles, 121 checks and `stacks 4` pass; not run in Unity.
- **Eva and Mor, together Evamor: the names are final** (the owner's word, through the UI writer, 29 December; Eva is the big sister, Mor the little one, both she). Titles: The First Breath, The Last Breath, The Unbroken Circle, in `screens.txt` on 1.26. In the code of 1.27 the heroes must be called exactly "Eva", "Mor" and "Evamor", because the title is found by the name.
- **Home as a place** (owner through the coordinator, 29 December: "more emersive", "for now no need hero in middle"), for `claude/interface-look` after 1.25: one painted scene in two or three layers fills the screen (design lead), slim menu at the right edge without boxes, Story largest with the current chapter, coins, books, mail, help, settings at the top right, The world and News at the top left, one banner at the lower left for the daily gift, news when it is claimed. No hero, plate, line or "Change". Still picture drawn, not built: `D:/AnimeArt/HeroGacha/interface/place/home-place.png` (`place.py` draws it; background is a stand-in). Build only after the owner has seen it. Reference pictures in `work/ui/` for the arrangement only, never into the repository.
- **Hero page with three faces** (owner, same day), same branch: spoken line and three face cards beside the hero, one plate with title, element, class and one sentence, the other heroes move into the head of the page. Drawn: `place/hero-Lin-faces.png`, `hero-Celestia-faces.png`, with stand-in faces. Faces cannot be pressed. When the calm face is there: compare it with the cut from the card as the small portrait and show both.
- **Lin's new card** (owner picked version B, the dragon as a ring, `Design/cards/waiting/lin-three.jpg`): into 1.25 and the new look everywhere the old card is used, 1.24 does not have it. **In since 29 December** (1.25.1 `claude/interface-1251` `030feb56`, new look `54102b31`): card, portrait, fight faces (design lead's `e2c06783`); white words on it checked on a drawing, readable. Open: the large cut-out `stand.png` is still her old card, asked of the design lead. Her card does not move; there is no clip of her in the game.
- **Joined into 1.25**: main with 1.24 and `claude/celestia-staff` `929e6e48` (enemy models, staff, sleeves). `claude/stacks` is the base for further 1.26 work (holds `claude/interface-126` `4c92100d`; Last Ember in steps of 5).
- **1.25 is split** (coordinator, 29 December). 1.25 = story scenes, eight chapters, crushing blow, the Unquiet, sound, number colours, no 1 2 3 on the fighters: `claude/interface-buttons-join`, nothing else goes in. 1.25.1 = Lin's round fire, new Fire Dome, Lin's card B, Celestia's own body: `claude/interface-1251`, which is 1.25 plus the card; join later 1.25 fixes into it. 1.25.2 = the clean-up alone. 1.26 = Lielle, recruiting, stacks. Each part ships when its own checks pass.
- **Sound** (coordinator, 29 December: the owner calls the calculated sounds really bad; the interface lead owns the sound now). 1.25 (`fb3c2ac4`) ships silent: `Sound.Ready` is false, no Sound switch and no Volume in the settings, Vibration stands under "In the fight". No more work on the calculated tones. Recordings: branch `claude/sound` (`bdcb32c9`), list in `Design/sound.md` (37 sounds, 93 files), numbers in `Cues.cs`, check `Tools/sim/run.sh cues 6`. It is silent as long as `Assets/Sounds/Resources/Sounds` is empty and switches itself on with the first file. **Download nothing before the coordinator has the owner's yes.** With the recordings in: delete `Assets/Game/Tones.cs` and `Tools/sim/Tones.cs`, note the licences in ASSETS.md, replace its line about calculated sounds, and have a person listen.
- **1.25 has the fire and the Fire Dome of 1.24** (owner, 29 December): `fb3c2ac4`, one commit of the release lead, joined on into 1.25.1, the new look and the sound branch. The new dome goes on beside it at the VFX lead. Never join the VFX branch whole: it holds the rejected round fire. In the Unity run look at one Fire Dome.
- **Night of 29 December, state after the Unity turn of the morning of 29 December** (owner asleep until 07:00; no Unity turn after 06:15, all pushed by 06:30).
  - 1.25 is out. **1.25.1 is out** (05:21, `main` `d7541538`, the game files of `8c12c89e`; `claude/interface-1251`: its newest commit `da34a761` switches Celestia's own body on, which does not ship: she looks as if she sat on a chair, mostly from the perspective of the camera, the motion lead has it), with the motion lead's and VFX lead's part joined in. In it: Lin's card B, her new cut-out, new face cards, her four new skill pictures, the home screen as a place with the golden river. "Buttons and menus": 383 lines ok, one not ("moving row, after closing" keeps 0.6 MB, since 1.24). Not tried on a phone. Results and copies: `D:/AnimeArt/HeroGacha/work/fight/1.25.1`.
  - New look: `claude/interface-look` `65385dde`, all of 1.25.1 is joined in; Celestia's card moves with the clip the owner accepted (`still.png` is its first picture). Compiles, not seen in Unity.
  - 1.26: `claude/interface-126` (`837aa745`; with Lielle's four skill pictures, which are seen only once `Amounts.Lielle` is on): the new look, the fight lead's `claude/stacks` and `claude/clean-126`, the VFX lead's `claude/vfx-126`, and **ultimates sent by hand** (`HudAim.cs`; rules in `HeroAim.cs`, mark on the ground in `Aim.cs`, hint `hint.aim` from chapter 2 on). Aiming ran in Unity on `claude/stacks` `775e5d45` (same code): all "row" lines ok, the blow lands where it was shown (picture `D:/AnimeArt/HeroGacha/work/motion/unity-126/row-aim.png`). The VFX lead was asked for a lighter edge on the mark, since its orange is that of Lin's fire, and about a corner in the circle. To look at in a turn of our own: the help card "Ultimate" (nine lines), the hint, the card page with Celestia's clip.
  - The new look and 1.26 still have Celestia's own body switched on (`Celeste.OwnBody`). Before one of them ships: the motion lead's fix, or off.
  - **Sound: approved by the owner on 29 December ("Yes, put them in") and in 1.26**, joined into `claude/stacks` (`225955de`). On by default, rows in the settings are back, whoever switched it off keeps that, `Tones.cs` is gone. All 38 sounds have recordings (94 files). Seen in Unity: no error, settings right, all five of Lielle's sounds come. **Open:** (1) the owner has not heard the ten new ones: `D:/AnimeArt/HeroGacha/sound/listening-clip-lielle-2026-12-29.mp4` (33 s, names and then a fight with Lielle); (2) somebody has to listen for crackle and for a stutter at the first sound, in Play mode or on the phone, before 1.26 goes out. What is silent on purpose: `Design/sounds-list.md`.
  - **Lielle is water** (drop, blue) and long names in the help list take two lines: `claude/pages-126` `2e75f5af`, joined into `claude/stacks` (`6d277c15`); right in Unity. 1.26 went to the release lead as `claude/stacks` `b85f011a`.
- **A title behind each name** (owner, 29 December: as in "Kindred, The Eternal Hunters"; on `claude/interface-look`, after 1.25): a smaller line under the name on the hero page, the card page and where a hero is drawn; not in the fight, not on small tiles. The words come from the story lead and go into `screens.txt` as `title.Lin`, `title.Celestia`, `title.Lielle` and so on (`TitleOf` in `HudBook.cs`). The story lead's final words are in (WORLD.md, "Heroes, the title", `b9254c19`). A hero without words has no line. Planned for about 22 characters; a longer title becomes smaller. Not seen in Unity.
- **The whole card of a hero** (29 December, after 1.25, on `claude/interface-look` `dfc07e2a`, `HudCard.cs`): a tap on the hero, or on the small sign beside the name, opens the card 1016 high on dark ground, from the hero page and from the page of a chapter. A clip `Cards/<hero>/loop.mp4` beside `portrait.png` plays over the drawing; a hero without one keeps the drawing. Only Lielle has one. A new clip needs nothing but the file. Compiles, **not seen in Unity, not tried on a phone**. To look at there: "card" lines of "buttons and menus", colours of the clip against the drawing, whether it runs from the APK on the phone, battery.
- Clip of Lielle: the design lead's cut of the first 2 s (owner: "only loop the first 2 sec"). Since 29 December, 01:25, a better cut is in (sha1 705f3c80, `dfc07e2a`): hair and sleeves come to rest towards both edges, so no lock breaks off any more. The step from the last picture to the first is about twice a usual one (2.4 against 1.15): look at it in Unity. Lin's loop follows when the owner has saved the new clip. Celestia's 4 s loop is in; its light differs from her card, and the page's own fade of 0.4 s covers that. A new cut only replaces the file. Celestia's was saved again without the pulse on 29 December (sha1 787cafc6, `5612e102`); the owner has not judged it yet. The small star low on the right of Lin's cut-out is Google's mark for pictures made with its model: it stays, never paint it out or crop it away. Celestia's left side and Lin's skill pictures get new drawings from the design lead; the skill pictures only after the owner's yes.
- **1.25 goes on from the fight lead's `claude/next-125` `c1f98327`** (now `fb3c2ac4`, 29 December; chapter 7 shows `rule.7.other` unless the enemies really hunt the healer): 1.24, all screens and words, the newest effects, the six bodies of the Unquiet. Compiles, 121 save checks pass, not run in Unity. To look at there: in chapter 6 the camera goes to the lanterns when an enemy comes near them, in chapter 8 when a light is lost; the five lights at the top must count the same, and no hint or strip may lie over the lanterns then.
- **The balance bar** (coordinator, 29 December, for 1.25): `HudBalance.cs`, top middle of the fight, replaces the enemy count. It shows `Arena.TeamHealth` against `Arena.FoeHealth`. To look at in Unity: it must not lie under the sign of a new round, and a lost fight must show early (the fight lead has not measured how well the bar tells who wins; look at it together in the first film). It stands still between rounds.
- **After 1.25: `claude/interface-look`** (`de513fd1`, begun from 1.25): the new look for the pages that are still old. Written: the chapter list (next chapter large at the left with one button, all chapters as cards in three columns) and the chapter page (hero of the chapter at the left, or its number; text on a white panel under its name). **Compiles, not seen in Unity.** Next there: team, pause, the rest of the fight.
- **Also in 1.25 now:** a story fight says "Round 1 of 3" once; "The Eldest" and "The Lantern Eater" stand over their health bars and in the headline (`giant.4`, `giant.8`); the chapter page shows `rule.1` to `rule.8` as soon as these keys have words; sound, volume and vibration in the settings, hidden by `Hud.Sounding` until the first sound is in (`Saved.Sound`, `.Volume`, `.Vibration`).
- **From the fight lead's 1.25** (`claude/next-125` `89d9960f` is joined in): a magenta bar under the health of whoever prepares a crushing blow; the hint `hint.crush`, for which the fight stands still until a tap, 20 s at most; five golden lights under the balance bar in chapter 6, one goes out for each enemy who gets through; the heroes' lines (`HudVoice.cs`), on the banner with an ultimate, else on a small strip above the cards; the settings use `Sound.On`, `Volume` and `Vibration`.
- **The UI writer's words for 1.25 are in** (`2d350ec5`): `rule.1` to `rule.8` on the chapter page; `result.passed` in the head of the result page when chapter 6 is lost because all lights went out, `fight.passed` under the lights and `hint.pass` at them. To look at in Unity: the help cards "Crushing blow" and "Giant", the fullest ones, and "Round", which has a longer line.
- **Planned, after 1.25: the moving cards** (design lead, `Design/cards/MOVING.md` on `claude/design-lead-3-396d51`). The hero page of 1.25 shows the hero cut out and no card, so a loop has no place on the page itself. Place: a tap on the hero opens her whole card, 5:7, about 1000 high, on a dark ground; a tap or the back key closes it. The still stands there first, the loop comes softly over it when its first picture is ready. One `VideoPlayer`, one buffer of 720 x 1008, released on closing, on another hero, and when the app goes to the background; nothing plays while the phone saves its battery. The clear pane and the soft change are already in `HudFilm.cs` (`Film`), only the player is new. No version waits for it: the files are not saved yet, and the owner has not seen the clips.
- **Open for 1.25:** the sounds themselves (fight lead), limits for words and numbers in the fight (with the VFX lead). **1.26:** hold and drag to aim an ultimate, the temple court behind title and home, no white office pages.

### The version after 1.23: what is in 1.25 besides

Compiles, main with 1.23 is joined in. **Nothing of it has run in Unity.** The release lead was asked for the window (after the build and the VFX lead) and writes when it is ours. Do not take the lock before that.

The coordinator's order (the owner is away, nothing waits for them): the CZN hero page sets the look; hero page first, then story scene, home, team, chapters, result, pause, the rest of the fight. No waiting for more CZN pictures. Each screen as a picture beside the old one, READY when it has run and passed.

| Written | Where | Look at in the run |
| --- | --- | --- |
| Story scenes before and after a chapter's fight | `HudScene.cs`, words `Resources/scenes.txt`, figures `Cards/<hero>/stand.png` (`Tools/stand.py`) | tap, whole line, Skip, Lielle in front from chapter 7, the way into the fight and to the result |
| Hero page with the cut-out hero, numbers, five skills | `Book()` and `Staged()` in `HudBook.cs` | text sizes, the names under the skills, story tab |
| Home and result on the same stage | `HudHome.cs`, `HudResult.cs` | the tiles over Lin's cape, narrow glass |
| Eight hints | `HudTips.cs` (place and moment: `Design/HINTS.md`) | place of the note, frame, that it goes with a tap |
| Round line of a story fight, AUTO, the writer's new words | `Hud.cs`, `HudTeam.cs` | three points in chapter 1, five later |
| Playground list, skill page, saved progress | as before | the way back from the playground to the skill page, by hand |

Press and hold on a word of the hero page is gone: the skill page explains every marked word. Hold in the fight stays.

**Google's star stays** in every picture (`ASSETS.md`): never cut a figure off above it or paint it out.

Parts to run: "buttons and menus", "bottom row", "columns", "progress", "playground", "camera drag", then `live.sh common`; never `live.sh healer`. The help card "Round" is the fullest one, look whether it fits.

Open: team, chapters, pause and the rest of the fight in the new look.

### Then: CZN screen by screen (28 December 2026, night)

The owner's new order replaces A, B and C (`Design/UI.md`, "CZN screen by screen"). Hero page drawn beside the owner's picture (`D:/AnimeArt/HeroGacha/interface/ui3/pictures/czn-hero-beside.png`), sent to the coordinator; **not built, waits for the owner's word**. Asked for: the whole screen and the other screens (owner, through the coordinator), the layers (design lead), the spoken lines (story lead), the role lines (UI writer). No polishing of the present look; the playground list and the skill page go on as structure.

### Before that: the new look (28 December 2026, 21:45; stopped)

The owner wants the look designed again from CZN with a free hand (`Teams/confirmed/ui.md`). Three directions of home, hero page and story chapters are drawn, see "Second round" in `Design/UI.md`; sheet: `D:/AnimeArt/HeroGacha/interface/ui3/pictures/three-directions.jpg`. **Waiting for the owner's pick.** Then: those three screens in the picked look on `claude/interface-screens`, keeping their wiring, then the others. No Unity turn for the old look. Asked from the design lead, no answer yet: large cut-outs of the heroes, painted backgrounds.

**Orange buttons (owner, 28 December):** `claude/interface-buttons` on 1.22, two sizes in one place (`Orange` in `HudParts.cs`). `claude/interface-buttons-join` (`7e694a1f`) is the same on `claude/next-join`, conflicts solved, and there the saved-progress screens follow too (recruit, level up, team choice, claim, gift, results). **Take the join for the next version**; the first one only if 1.22 gets a small fix of its own. Both compile, neither has run in Unity.

**Next Unity turn** (third in line; the release lead writes when it is ours): the head of `claude/interface-buttons-join` (`317195a3`: every card place 5:7 with Lin's approved card, orange buttons, the writer's line of Unbroken Vow, the fight lead's `f29ec660`, the playground list, the skill page). Look whether Celestia's card for Unbroken Vow still fits (it was one of the longest; if not, the UI writer shortens it). Patch notes of the version: `Teams/words.md` on `claude/ui-writer-2-3c9048` (`5421e33e`). Run `live.sh touch "buttons and menus"`, then `"progress"` (WRONG lines go to the fight lead), then, if there is time, `live.sh common`, which builds the plain grey body (new, never run; an error goes to the fight lead). It makes new meta files in `Assets/Base`: leave them there and tell the fight lead. Unity stays open. Then: results, tested commit and the writer's patch note line to the release lead, and a line to the fight lead, who comes next.

**Cut-outs of the heroes** (design lead, 28 December): `D:/AnimeArt/HeroGacha/interface-art/lin.png`, `celestia.png`, `lielle.png`, transparent, 2016 high, real detail about 700 to 1000. Lin's is approved and stands in the three drawings (the old file is `ui3/art/lin-old.png`); Celestia's is being reworked, so the old one stays. Asked for: Lin's fire dragon as a layer of its own, cleaner hair edges on Celestia. Backgrounds follow from the design lead when the heavy lock is free.

**Skill part (owner, 28 December: "lin good. start buildinng other ui skill"):** the playground list (`HudPlay.cs`, `Resources/playground.txt`) and the skill page (`HudSkill.cs`) are built on `claude/interface-buttons-join` (`fe82b38b`), in the present look. Both compile; **neither has run in Unity**. New checks are in `BookCheck.cs` (`Skills`, and every tab of the list). Look in the run at: rows and lines, the thin list mark, a tap on a card of the hero page, the orange button that plays the skill, and the way back from there (the checks do not cover that way back: try it by hand). Open: larger pictures of Lin's skills from the design lead.

### Now (28 December 2026, evening)

The coordinator took the three picks (the owner told it not to ask): pause menu A, playground A with Idle, Heavy hit, Shot, Drag, Burn, Poison, Lightning, Low health and Threat kept, 5:7 screens hero page A and fight faces head and shoulders. No workers are open.

| Task | Branch | State | Next step |
| --- | --- | --- | --- |
| Title, home, pause menu, the world's story, the chapter list and reading page (`HudHome.cs`, `HudPages.cs`, `HudStory.cs`, `HudChapters.cs`, `Resources/chapters.txt`, the `.meta` files) | `claude/interface-home` (`370eb3db`) | **passed in Unity** (28 December, two runs at `59a348a2`, 0 WRONG, 0 errors, pictures looked at). After the runs only the word "Records" (two places) and the `.meta` files; compiled, not run again. Merges cleanly with `main` `cdba5ce7` | READY given to the coordinator. Patch note lines: `Teams/words.md` on `claude/ui-writer-2-3c9048`, "Patch note lines for the next version" |
| 5:7 cards of Lin and Lielle (design lead's `e7db13bd`) with the screens laid out for them | `claude/interface-cards` (`4aae4a5f`), on top of `claude/interface-home` | compiles; **not run in Unity**. Celestia's old tall card is cut at the foot in the 5:7 frames | the next Unity turn, after the fight lead's: `touch "buttons and menus"`, then look at hero list, hero page, home, title, chapters, fight faces |
| Screens for the approved rules (recruit, items, missions, mail, shop, raising), locks and results for Story | nothing yet | rules approved (`Teams/confirmed/game-rules.md` on `claude/elastic-antonelli-8d5ed8`); the fight lead agreed to the data (`progress-contract.md` and `progress-contract-answer.md` in the side-session notes: `Progress`, `Reward`, `Progress.Problem`, `StoryRun`) | build them when the fight lead sends the commit of `claude/progress`; new words go to the UI writer screen by screen, with what each button does |
| Playground A, screen and check (`HudPlay.cs`, `BookCheck.cs`) with the fight lead's side | `claude/interface-playground` (`c12e3820`): the fight lead's `b1732c3f` + `claude/interface-home` + the screen | compiles (game, editor, simulator); **not run in Unity**. Not for `main` on its own: it stands on `claude/body-and-light` with the Celestia body the owner turned down | tell the fight lead; they join their `claude/owner-fixes` to it. Unity turn: `touch "buttons and menus,playground"` |
| Screens for the saved progress (recruit, items, shop, missions, mail, raising, team choice, home hero, story locks and results) | `claude/interface-screens` (`889e566f`), on `claude/next-join` | compiles; their checks are written; **not run in Unity** (the fight lead has the turn). The UI writer's words are in (`Assets/Game/Resources/screens.txt`) | next Unity turn: `touch "buttons and menus"`, look at the pictures, then READY |

Playground: the contract sent to the fight lead is in the session notes (`playground-contract.md`: `Group.Moves`, `Plain`, `EnterPlain()`, `Repeat`, the boards and head words); the plain grey model is asked of the design lead. The panel stands 40 from the right and is 600 wide: `FollowCam.cs` counts with 650. On glass narrower than about 19:9 the dummies stand in a second row.

Words from the UI writer (28 December 2026, final, in the code): under Heroes the count ("2 heroes", "1 hero"), under Playground "Try a hero", "Restart" stays; the plain model is "Everyone" with the board title "Everyone  ·  Shared moves", the loop key "Repeat", the small notes "after a block" and "after an evade" under the two counters. In the fight lead's `Playground.cs` (words sent to them): the head "Reactions" (not "Take a hit"), the heads "Counter", "Her own way" and "Fall", the counter labels "All in front" and "Weak point" (their names stay). Look at both counters when the two sides are merged.

### Done
- Out in 1.19: the story tab, natural-English texts, passive cards that share their height (`8213f8b`).
- Handed to the release lead on 28 December 2026 (the last Unity turn, READY sent): no arrow marks anywhere (`e9772b7`), a shorter help book (`69b2168`, `6abb4a97`, `08ac8127`), the UI writer's second pass over all player texts (`89322b36`, `f88690de`), and the playground list ending in the middle of a row (`d82661e0`). Check that it is in `main`.
- Unity results: 0 failed checks in "buttons and menus" after the last change; status, playground, text and celeste parts passed in the two runs before it (poison bar and Third Light each failed once in the first run and passed in the second; neither is this team's code).

### The drawings (picked on 28 December; see "Now")
| What | Drawing (`D:\AnimeArt\HeroGacha\interface\pictures\`) | My pick and the next step |
| --- | --- | --- |
| Screens for 5:7 cards. Owner: "Also since card hsve ratio 5:7 now the ui might need lil redesign" | `card-5x7-screens.png` (`..\mock\card57.py`) | Hero page A, fight blocks as head and shoulders. Build only after the new still art is in the project (see below) |
| Playground: "Common" on a plain base model, new button area | `playground-common-choices.png` (`..\mock\playground2.py`) | A. Also ask whether to keep Idle, Heavy hit, Shot, Drag, Burn, Poison, Lightning, Low health, Threat |
| Pause menu. Owner: "Need better menu" (`D:\AnimeArt\HeroGacha\work\ui\pause-menu-2026-12-28.jpg`) | `pause-menu-choices.png` (`..\mock\menu.py`) | A, a full-height light card at the right |

`playground-buttons-choices.png` is out of date; `STATE.md` may still name it.

After the card pick: hero list `Row()`/`Stand()`/`Vacant()` and many heroes `Wall()`/`Tile` in `HudBook.cs` (art 340 x 476 plus the label of 110), hero page `Book()` (A: card 530 x 742, white name plate 530 x 124 under it), fight faces in `HudRow.cs` (122 x 172, already near 5:7), team cards `HudTeam.cs`, cuts in `Tools/cards.py` (`PORTRAIT` 668 x 1156 becomes about 668 x 936; new face and eye places). Each new card takes its hero's old `moving.bytes` and `moving.png` out in the same change; new loops are 720 x 1008 (`FilmW`, `FilmH` in `HudFilm.cs`), card videos are on hold (design lead).

After the playground pick: get labels from the UI writer; send the fight lead the key names, order and group heads (it writes `Playground.cs`, `PlayMoves.cs`, `Orders.cs`, `PlayCheck.cs`; the screen `HudPlay.cs` is ours); the design lead makes the plain grey base model, which must be a `Hero` in code. The fight lead: Knockdown, Down, Get up, Launch, Slam and Defeated are the same on every hero; Celestia has her own Walk, Light hit, Push back and Stun and never runs; Lin has her own Light hit; "Common" plays the base versions and a hero lists a move only where theirs differs.

Small fault left: with a skill row open in the playground the list can end well above the foot (it is cut at the last row that fits half), leaving an empty band.

### How to work
- **Never close or restart Unity** (owner, 28 December 2026: "no just don't close it"): no `live.sh quit`, not at the end of a turn either. Start it only when `turn.sh begin` says "Unity is closed".
- Outside Unity: `bash Tools/compile.sh`, `D:/AnimeArt/env/Scripts/python.exe Tools/comments.py`, `bash Tools/sim/run.sh build`.
- Unity turn, booked with the release lead: take `D:/AnimeArt/HeroGacha/work/heavy.lock` with `who.txt`; in `E:/Project/HeroGacha` `git checkout -B unity-turn main`, merge your branch; start Unity and wait until `bash Tools/live.sh state` answers before any other command; `live.sh stop` before `refresh`; `live.sh touch "buttons and menus"` (more parts: `status`, `playground`, `text`, `celeste`, `lin`, `teams`); wait for `touch: end of` in `Logs/demo/log.txt`; count `WRONG` there and `Exception|error CS` in `Logs/editor.log`; look at the pictures. Then `stop`, `git checkout main`, remove your own lock, send the release lead READY with the commit and patch note lines. Never commit or throw away what lies uncommitted in the main folder.
- Many touch places "WRONG" at once (such as `tab 187 x 120`) means the Unity window is too narrow (it was snapped to half the screen on 28 December): make it wide and run again.
- A new thing needs a help entry (ask the writer). Saved settings live in `Saved.cs`. A new movement on a page goes into `Moving()` in `HudRest.cs`. A place to touch is at least `Finger` (a row `RowOf`), pages are `PageH` units high (`Assets/Game/HudSize.cs`).

The sections below are history.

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

## Hero page panel and still drawings (30 December 2026)

- Owner on the skills panel: "can be better". The seven numbers stand on the panel as equal rows in two columns, without the grey slab; all skills are rounded squares, the ultimate larger with gold edge and name; Evamor's five forms sit in one dark track.
- The specks behind the hero pages (Dusk) are gone: they read as dirt.
- Owner: "Stop it everywhere". No hero drawing breathes (Staged). The painted views of home and of the summon reveal still drift.
- Compiles outside Unity; not yet seen in Unity.

## The whole hero page (30 December 2026), before this the panel notes above

- Owner: "missing 3 emotion card and very bad design"; pictures in `D:/AnimeArt/HeroGacha/work/ui/heropage-owner-2026-12-30/`.
- Written: the three faces (`faces.png`) in a row at the foot of the drawing; Skills and Story as two tabs at the top of the panel; skills two beside each other with picture left, name and kind beside it; no empty gap under the description; the card button at the drawing's upper right.
- Compiles outside Unity; not yet seen in Unity.

## Heroes and team screen (30 December 2026)

- Owner: "overlap ui. bad filter."; picture `D:/AnimeArt/HeroGacha/work/ui/team-owner-2026-12-30/team.webp`.
- Written: the three column bonus cards under the field; more room between heroes (names no longer over the next one); elements and classes as two bars, the first part (heroes sign, no word) showing everybody and filled when nothing is chosen.
- Home and summon reveal views drift sideways only, no zoom (owner: "Stop it everywhere").
- Not seen in Unity. In the turn: `pages` at `glass wide` (owner's shape) and `glass phone`, mend every WRONG (release 1.30 shipped 9 of 68), then the drag checks of the team field.

## Waiting: the second warrior on the screens (from the Fight lead, 30 December 2026)

On `claude/lucid-chatelet-20cec9` (`ac3280b6` key apart from class, `3b755cad` kit; `Design/FROST.md` there), not on `main`. After the owner's screen jobs, once that is joined:
- Class filter (`HudBook.Roster`): each class once, compare `Kit.Of(job).Class`.
- Element frost (sign, word, ice blue): `HudBook.Element`, `HudHome.Theirs`, `HudParts.Own`, `HudScene.Cast`; by `Kit.hero` ("Frost warrior" until Story names her). The word is the UI writer's.
- Severine (`Job.Knight`, `Design/SEVERINE.md`): two signs beside her, `Hero.Resolve` (0 to 3) and `Hero.StanceLeft` (seconds).
- A chill sign over an enemy: `Fighter.ChillStacks` (0 to 5), `ChillTime` of `ChillLasts`.

## Next after the screen mends: saved teams (30 December 2026)

- Owner: "should add saved team selection"; picture `D:/AnimeArt/HeroGacha/work/ui/saved-teams-owner-2026-12-30/chapter.webp`.
- Three saved teams, one tap on the Heroes screen and on the chapter page before a fight; a change writes the chosen one; the current team is the first; columns saved with each.
- Save, proposed to the Fight lead: `team` unchanged; new `teams` (three of hero keys and column numbers) and `teamat`.
- Chapter page: a fight Lin takes alone shows only Lin, not the whole team. New words only from the UI writer.

## AUTO button in the fight (30 December 2026)

- Owner: "fix miss place and not rotate". The arrow ring and the word stand on one line with "x1"; the ring turns while AUTO is on, the play mark stays.
- In the Unity turn: two pictures a moment apart in a fight with AUTO on, and one with it off.

## Saved teams: the save agreed with the Fight lead (30 December 2026)

- `progress.json`: `team` unchanged (always the team that fights); `teams`: list of `{heroes: five hero keys or null, columns: six numbers (five places, then Mor; 0 = usual)}` or null; `teamat`: chosen slot. `Amounts.TeamsMost = 3`; no names. A hero unknown or not owned shows as an empty place, not deleted. Version stays 1.
- Interface writes `Assets/Game/ProgressTeams.cs`; Fight adds the checks in `ProgressCheck`.

## Pause menu (30 December 2026)

- Owner: "bad pause menu"; picture `D:/AnimeArt/HeroGacha/work/ui/pause-owner-2026-12-30/pause.webp`.
- Written: left the fight that waits (rounds of the chapter, the team with health, the enemies), right one column of dark tiles, two beside each other, Resume below, news and home above them.
- Not seen in Unity. In the turn: `pause` in a story fight and in the endless fight, the weather tiles, and the notice at the lower left against the team.

## 30 December 2026: the Unity turn for the screen mends

Seen in Unity at both shapes: the page check finds no fault on 68 pages, on the phone shape and on the owner's window. Pictures: `D:\AnimeArt\HeroGacha\work\ui\screens-2026-12-30\` (`after-wide`, `after-phone`, `auto-turning.png`). Before pictures are the owner's own, in `work\ui\*-owner-2026-12-30\`.

Not checked:
- The last change to the AUTO button (a slightly smaller arrow, commit 1c7afb75) compiles but was not seen in Unity.
- "buttons and menus" (`menus.txt`) ran before the last mends and was not run again. It reported: brightness steps on the way from pause to heroes, news and help; the playground tabs lying over each other; skill tiles too low (mended since).

Saved teams are agreed with the Fight lead (above) and not started. The unknown `Assets/Game/WindowsUpdate.cs.meta` Unity made in the main folder is left there.

Saved teams, the Fight lead's request (30 December 2026, also `Teams/fight.md` point 5 on their branch): when a change of the team is written back into a slot holding a hero this build does not know, keep that hero's key in every place the player did not touch, so that an older build does not erase her. The Fight lead adds the checks once `Assets/Game/ProgressTeams.cs` exists. Their branch `claude/lucid-chatelet-20cec9` now also holds the Motion branch (63fe7585) and the new Lin with Isveig's body (09bc7598): a join brings those too.

## 30 December 2026: saved teams built

- `Assets/Game/ProgressTeams.cs` (store) and `HudTeams.cs` (three boards in the head of the Heroes screen and of the pre-fight page; numbers and faces only, no new words). Hidden where Lin fights alone.
- Seen in Unity: the page check finds no fault (68 pages, owner's shape; the phone shape was not run again), the "teams" touch check passes, pictures `work\ui\screens-2026-12-30\after-wide\page-1529x860-heroes.png` and `ready-with-teams.png`.
- A review found ways an unknown hero's key could be lost; mended in 1b0a60ed. The Fight lead's `ProgressCheck` checks are still to come.
- Unity deleted the `.meta` files of the two new scripts when the turn ended; the next Unity turn makes them, commit them then.

## Handover (30 December 2026)

1. Playground tabs: "buttons and menus" reported `playtab0 over playtab1` on the Common board, Movement tab only, though the picture shows them apart. The check now prints both places; run it once in a Unity turn and mend from the numbers. The run started for this was stopped to give memory to release 1.31.
2. `Teams/confirmed/ui-czn.md`, A items in order: not started. Start them in a fresh session.
3. No new Unity job until the coordinator says 1.31 is out.

## Handover after batches 1 and 2 (30 December 2026)

Both batches are READY on `claude/gifted-lehmann-df5795`: menus rebuilt, home hero, world pages for any number of entries, blessings, element signs, the name Gloamfire. Seen in Unity: `pages` 75 of 75 at both shapes, `teams` ok, BookCheck help "Element" ok. Pictures: `D:\AnimeArt\HeroGacha\work\ui\screens-batch1-2026-12-30\` and `screens-batch2-2026-12-30\`.

Open:
1. Five page fades read WRONG in BookCheck (10.0 to 12.7): pause to heroes (two weathers), menu to notes, menu to help, help to menu. Likely the pale page heads against the new dark panels (not proven).
2. Weak pages: before a fight (mostly empty), chapter reading (pale), world pages (pale), help book (empty side columns); the home button on Recruit vanishes on Evamor's white art.
3. Isveig, Severine and Nashira are not on the Heroes screen: their `Kit.art` is not set (Fight team).
4. Words still placeholders: the two blessing settings rows and the blessing cards; the element sort has no word.
5. Dead code in Hud files: `Teams/cleanup.md`, "Left for the owners of the files" (`claude/angry-kowalevski-1e7606`).
6. `Teams/confirmed/ui-czn.md`: A1 (home hero) is built; the rest of A and most of B are not. Several need words from a writer.
7. The project copy `E:/Project/HeroGacha-UI` is finished with and may be removed.
8. Playground tab overlap (handover above, point 1): not looked at again.

## 30 December 2026: three faults shipped in 1.35

- Home button of the light pages: its touch place no longer shrinks with the board on narrow glass (was 127, needs 132).
- Fades of heroes, news and help over the pause menu: their own curve (`SeenOnDark`), fitted to the logged brightness of every picture; by that fit at most 7.6 of 255, where 8 is allowed.
- Class bar on Heroes: each chip as wide as its word needs, so "Assassin" and "Twinsoul" stay inside.
- Compiles outside Unity; not run in Unity. To run: `touch.sh "pages"` and `touch.sh "buttons and menus"`, and look for `skillhome`, `soft,` and the class bar.

## 30 December 2026: the Windows window and DLSS (ships after 1.36)

Owner: "allow .exe game to snap to window. allow change resolution. full screen window, borderless mod", then "add dlss for window".

- Settings has a fourth group, on Windows only: display mode (window, borderless, full screen), resolution (720p to the screen's own), DLSS (off, quality, balanced, performance; only where the card can). Kept in PlayerPrefs `window mode`, `window wide`, `window high`, `dlss`. A resized window builds its pages anew (`HudWindow.cs`).
- DLSS: `Dlss.cs`, module `com.unity.modules.nvidia`, a motion pass in `Toon.shader`. While it is on there is no MSAA or SMAA and the level's render scale does not apply.
- Seen in a throwaway Windows player on the RTX 3070 (Direct3D 12): DLSS off, quality and performance at High and Ultra, the three modes, 720p, a 960 x 1040 window. Pictures: `D:/AnimeArt/HeroGacha/work/ui/window-dlss-2026-12-30/`. No clear smearing in single pictures; motion was not watched as film, and speed was not measured.
- Not tried: dragging to an edge and Win + arrows by hand, a PC without an NVIDIA card, a phone build with these changes. Full screen may look the same as borderless on Direct3D 12.

For the Release lead:
- Run `Setup.Upscaling` once on the main folder (`-executeMethod Setup.Upscaling`) and commit the line it writes into `ProjectSettings.asset` (`Standalone: ENABLE_UPSCALER_FRAMEWORK`). Without it DLSS is left out and its row does not show.
- `Release.cs` now sets `resizableWindow` for the Windows build.
- With that symbol the Windows game upscales with "Bilinear" where it had "Auto".
- Read the DLSS entry at the end of `ASSETS.md`: credits, notice to NVIDIA and player terms are open. Notice to NVIDIA is a message to people, so it is the owner's.

For the UI writer (keys in `screens.txt`; until then the keys themselves show):
- `set.group.3` (name of the tab for the window)
- `set.window`, `set.window.0` to `.2` (window, borderless, full screen), `set.window.line.0` to `.2`
- `set.resolution`
- `set.dlss`, `set.dlss.0` to `.3` (off, quality, balanced, performance), `set.dlss.line.0` to `.3`
- NVIDIA attribution for wherever credits come to stand.

## 30 December 2026: labels in, new back button, two jobs handed over

- The UI writer's labels are in `screens.txt`. The window modes have no sub line, DLSS has no "Ultra performance". A Windows PC without the card shows the DLSS row with `set.dlss.none`. The tab is named "PC" (`set.group.3`).
- Back button (owner: "change all back button to look like this", `work/ui/back-button-owner-2026-12-30/back.png`): dark plate, white outlined triangle, in the one piece `BackOn`. The owner's word is newer than the arrow with a shaft in WORKING.md, "The interface".
- Seen in a throwaway Windows player at 1280 x 720: settings and heroes. The other pages use the same piece and were not looked at one by one.

**Main menu and mail, built (30 December, Interface lead, branch `claude/interface-menu-mail`).**
- Menu (`HudHome.cs`): `Menu/menu-bg`, six ways at the right (Story chosen), signs at the top (shop, world story, news, mail, help, settings), face and name top left (tap: change hero, the hero says a line), banner to the chapters. The standing hero and the two large banners are gone. Nothing on the menu is locked in the game, so no lock is drawn.
- Mail (`HudTasks.cs`, `Progress.cs`): the daily gift is a letter, one a day, kept 7 days (`Amounts.GiftStays`); claim all; delete removes claimed letters only. The shop sells only; an old save that claimed today's gift gets none for that day.
- Words: UI writer (`b42e2244`). A patch line is still owed by the writer.
- Shade and outline (Settings, Display; `Saved.Shade`, `_Soften` in `Toon.shader`): 100, 75, 50, 25 %, PC and phone.
- Checked in batch mode: simulator `progress` all ok; `pages` 85 of 85 at 2000x923 and 1920x1080; "buttons and menus" had two WRONG: menu places touching (fixed, that part not run again) and the help book entry "Attack and defense stacks" 6 too high (not this batch). Not tried on a phone or in a Windows build. Pictures: `D:/AnimeArt/HeroGacha/work/ui/menu-mail-shade-2026-12-30/`.
- The Design lead's art is in `Assets/UI/Resources/Menu/` (signs with alpha on). `icon-gift` is not used.

## 31 December 2026: four leftovers (Interface lead, branch `claude/interface-lead-1231`): READY

- Home button of the skill pages and the three page fades: the mend `2a950744` came after 1.35 and is now seen in Unity. Menu to the notes was still 8.3, now 6.4.
- Help entry "Attack and defense stacks": fits (nine lines).
- Playground: with nine heroes the row ran under the panel. It is now pushed sideways, the last face in sight half cut.
- Hero list, hero page and the page before a fight at both shapes: nothing left over from the removed elements. `pages` has no WRONG at 1920x1080 or 2000x923.
- "buttons and menus" still reads WRONG, none of it layout:
  1. UI writer: "examples against the rules" 17 of 38 (Sanctuary, Unbroken Vow, Return to Light, Gentle Flame), "action words" Third Remedy.
  2. Design or the owner: Lin's `faces.png` is one face three times since her new card (`13796a06`), so her hero page shows three equal cards. Tansy, Reinhart and Suyin were already so.
  3. Check out of date: "raisedo" expects coins to be taken, upgrades are free.
- Not tried on a phone. Pictures: `D:/AnimeArt/HeroGacha/work/ui/leftovers-2026-12-31/`.

## 31 December 2026: improvement round (Interface lead, branch `claude/interface-lead-2026-12-31c`): READY

- Defeat screen, nearly square window: Level up stands above "Fight again", clear of Heroes. Narrow hero cards show the level alone.
- Upgrades are free: no coin or book wallet on home, Level up, missions and shop; the shop sells no books; "Where to get them" of books names no shop. The bag keeps everything (the writer's texts say they are not needed).
- Level up is one panel; the chapter reading page stands on the dark ground (the hero was pale); recruit's wallet and home button use the white plates.
- "raisedo" check expects the price `Progress.RaiseCost` gives (nothing now).
- Seen in batch Unity: `pages` without a WRONG at 1920x1080 and 2000x923. Pictures: `D:/AnimeArt/HeroGacha/work/ui/improve-2026-12-31/`. "buttons and menus" not run. No phone.

Coins and books still shown as rewards, left because they are what is really given: story result, defeat ("got"), before a fight, missions, mail, the recruit's common results (250 coins, 3 books: 60 of 60 common parts, so a common draw gives nothing of use; Fight or Design to decide), bag tiles.

Open:
- UI writer: `item.coins.text` still says coins buy books in the shop, which now sells none. `help.txt` line 16 counts coins per round. "examples against the rules" 17 of 38 (Sanctuary, Unbroken Vow, Return to Light, Gentle Flame) and "action words" Third Remedy still WRONG.
- At 1200x1080 only (26 of 91 pages): pause team names spill their tiles, home hero picker 46 units off both sides, "Movement speed" 3 units wide on hero pages, fight HUD 16 to 83 units off the edge.
