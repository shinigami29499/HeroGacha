# State of the work

Written by the main session only, kept true all the time. Last change: 28 December 2026. The four leads were started anew in Orca on the owner's ask ("start building work env first") and stand by. How to pick up: [WORKING.md](WORKING.md), "Picking up after a stop".

## Next step

**Stand by** (owner, 28 December 05:30: stop at 06:00, log, publish the APK, wait for further instruction). Start no work until the owner says.

When the owner says go:

1. Fight: fix the 1.3 fails, then class stats (`claude/class-stats`, `591d483`), then Lin's attack 1 and 2 (`claude/lin-attacks`, `a39c887`). `Teams/fight.md` on that branch.
2. Interface: 1.3 fails (help, playground lines; `Teams/interface.md`), then the new playground list once the owner approves the drawing.
3. Design: Lin's boxing posture (`d9e56a5`, needs new run limits, not joined), shoulders (Blender rebuild), Celestia's staff (`f0eac16`, unfinished, no film).

Waiting for the owner: the playground list drawing (`D:\AnimeArt\HeroGacha\interface\pictures\playground-draft2-*.png`); six class-stat points (passives on top? enemy archers 5 m? 10 % healing only heals? giants and knights have defense? dome holds 55? stars roll dodge once?); the knight's block and design; Lin's block look; Lin's step while attacking; knight and assassin attacks too?; did "no crater" include the ultimate, and is the fire dragon part of the swirl?; six new pose pictures.

## Game

- **1.3 (build 3) is out** since 28 December 05:37 (Drive and download route), `main` pushed. Known minor bugs: `Teams/release.md`, "1.3 is out". Not tried on a phone.
- The main folder is on `main` with uncommitted files Unity changed (scene, settings, packages, `.meta`): the release lead's to sort out, do not throw away unseen.

- `Assets/_Recovery/` in the main folder is untracked (Unity's scene recovery): look before touching.

## Models now

Tiers and who gets which: [WORKING.md](WORKING.md), "Agent budget". Checked on 28 December 2026. This account is a **Team Premium** seat (`claude auth status`: team; rate limit tier max 5x): take the **Max** column. Fight lead Opus 5.6 high, other leads and main Sonnet 5.6 high. The Orca leads started on the Pro column: the owner switches them in their tabs (Orca has no command for it).

| Tool | Strong | Middle | Light |
| --- | --- | --- | --- |
| Claude Code | Opus 5.6 (`claude-opus-5-6`) | Sonnet 5.6 (`claude-sonnet-5-6`) | not used: the owner wants children on 5.6 |
| Codex on this PC | none in its list | none in its list | `gpt-6-luna` (set, effort medium): only small work with a clear check |
| Copilot | not checked: read its model picker first | | |

## Teams

| Team | Session | Branch, folder under `.claude/worktrees/` | State |
| --- | --- | --- | --- |
| Main | orca_session_id:7f390958-ba90-45a5-b8f7-7ea4dad754b5 | `main` (main folder) | only divides the work, keeps the notes |
| Fight | orca_session_id:194897b1-39f8-40e5-bd19-e6e23c6d0166 | `claude/lin-attacks` (folder `rules-30db51`) | stands by; holds the newest work |
| Interface | orca_session_id:8fefd2d2-bce5-4c7e-ab5a-5834ff579170 | `claude/interface-e197ac` | stands by; playground drawing waits for the owner |
| Design | orca_session_id:385643b8-cb76-454d-81ce-ba9746e3a5b9 | `claude/lin-art-5c379c`, `claude/celeste-model-9471d5` (`7ce3b72`) | stands by; posture, shoulders, staff open |
| Release | orca_session_id:461d3576-d55e-4083-ae17-dacbd91b8e96 | `claude/apk-63ff67` | stands by; 1.3 out |
| Test | local_7a698b2b-ecad-45ca-8cbc-7bb147924780 | retired | handed over to Release; archive it when the app lets it |

Closed on 27 December, work joined into the leads' branches: Celestia and effects (`holy-2cc73f`), Ground markers (`markers-e0b62e`), Free camera (`camera-0ddf8e`), Words (`words-7033e2`), Celestia's art (`celeste-art-2abe3f`). Older `claude/*` branches are history.

## Open wishes of the owner

- 28 December: "I dont see any child session from my view in pc". Orca does not list folders under `.claude/worktrees/`, so the four lead chats are hidden there. A visible example child is in `C:/Users/hangu/orca/workspaces/HeroGacha/hg-example-child` (branch of the same name, no work in it): remove it once the owner has seen it. Open: move the lead folders where Orca shows them, after the owner confirms.
- 28 December: "Name the main session to its correct job. Try create 1 child session from it as example pl" (done: sessions are named "Hero Gacha · Main session" and "Hero Gacha · <team> lead"; example child reported; its chat stays open until the owner has seen it, then close it (dispatch `ctx_5b416483a38c`)).
- 28 December, main session in Orca: "start building work env first like the child session and stuff then report back" (done: four leads stand by). "There is an open Saga: Path to origin. In the mean while u close them up. No not just the child session" (not done: the request was held between the sessions; the owner has the text to paste there). "U need to apply the work flow as every body else" (the main session follows these rules like any lead).
- 28 December, 05:30: "on session restart. start doing task. stop doing task at 6:00am . logur work publish apk and stand by for further instruction". After 6:00: logs written, APK out, no new work until the owner says.
- (picture) "lin model fix. this is more like good posture for boxing also apply to her running motion as well . also I want current detoild of her model to be slightlt smaller and have more curveness". Picture: `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-guard-2026-12-28.webp`. With the design lead.
- (picture of the playground list) "fix this list each char will have cate name u choose 1 cate -> skills pick only 2 main: (range 1, range 2) (optional), mele 1, mele 2, dash (optional), casting healing (optional), casting buff (optional) 3 cate (optional) -> block (optional), evade (optional) 4 cate (no need - will be put with skill by looping animation or even better, let chose when pick, i let u design first then we fix) special -> block and counter, evade and counter, counter, return projectile, block projectile 5. movement: (some is optional), walk, run, dash, teleport, 6. pose: victory, lose, draw, down, defeated, injured... 7. ... sth else i miss". Picture: `D:\AnimeArt\HeroGacha\work\ui\playground-list-2026-12-28.png`. With the interface lead: drawing first.
- "lin need redesign basic attack not punch chain or kick chain. instead -> attack 1, attack 2 both is 3 combo combined / 1: front hand hook, back hand hook, then mma med kick / 2: front hand jab, back hand liver shot then mma round house kick". Pictures: `D:\AnimeArt\HeroGacha\work\lin-attacks\`. Read as: two basic attacks of three hits each, replacing punch chain and kick chain; same total time and damage as each other, picked at random; same hit beats. With the fight lead.
- (picture of the playground buttons) "fix this UI": `D:\AnimeArt\HeroGacha\work\ui\playground-buttons-2026-12-28.png`. With the interface lead.
- "remove all current check defined movement, stat stuff for all sub class , only keep ass , warrior, healer or their class I will defined as we go . so touch does not test work that will be reworked". Read as: checks only, the game unchanged; keep the movement and stat checks of assassin, warrior and healer/support. With the fight lead.
- "lin dom lin body animation change: refer this motion. like from standing then like that. dom should be smaller ulti mate remove the swirling and pull up effect. dom spear should not create cradle and lower ground". Motion: `D:\AnimeArt\HeroGacha\work\lin-dome\` (Mixamo, never in Git). Read as: dome pose from standing into that crouch block, smaller dome; ultimate loses both the swirl and the pulling up of enemies; the spear strike leaves no crater. With the fight lead (design helps). The earlier pull-up place bug and marker are dropped with it.
- "i see some team leader is doing too much without assignig task to their member": fight and interface leads told to put up cards for two standing workers each; the owner clicks them in the lead's session.
- Standing rule: ship an APK for every completed, tested feature, never asking (WORKING.md, "Taking over and shipping"). Nothing has shipped since 1.2: the tests still fail.
- "need a help book for stuff like that. for now put class (movent logic, ...), state(combat, locked, target, ...), movement, status in it. can put more if u feel need to or redesign my suggestion as u see fit". With the interface lead; drawing first.
- "fix issue that lin pull up char at end location instead or around her on start" (read: the pull-up should take those around her where she starts, not at where she ends). With the fight lead.
- "movement animation shared same for all all character . animation fall into defined type I mention some special charac with diff animation will be defined as we developing the game, if not mention then use common". Design lead (animations) and fight lead (movement rules).
- "each model should have . 2 basic attack animation. which both should share same keyfram timmer (like lin for now) each other skill should have 1 animation". With the design lead, code with the fight lead.
- Knock and stun rules (six reactions, two immunities, gaps to close): [Design/REACTIONS.md](Design/REACTIONS.md). With the fight lead.
- "return to light, the reviving need to channel longer 1s fix problem the the model fly too high above ground. hero landing need to last longer. some hero will have diff reviving animation, but time added up should be around 0.75 for landing all her defensive trigger skill. sangutay, unbroken vow will knock away enemy when triggered". With the fight lead.
- "lin move. punch chain and kck chain -> fall under rising flame skill. should have same total time to finish animation, same damage. randomzied when doing rising flame. each movement keyframe should be same, so when being interrupt or attack would not cause balance, flying nee is animation for dash". With the fight lead.
- "added lin ground marker for pull up phase. add small pull up aoe add aoe type: small, med, large". With the fight lead.
- "celestia healing effet just need a holy vertical beam on target. no need a flower effect". With the fight lead.
- "need better squirl instead of just 2d" (the fire swirl looks flat; picture `D:\AnimeArt\HeroGacha\work\fire-vfx\owner-swirl-flat-2026-12-27.png`). With the fight lead, part of the fire effects.
- "fix lin running motion. head tit down a bit like a boxing master. need to kee head down" (reference, never into Git: `D:\AnimeArt\HeroGacha\work\lin-run\owner-head-down-2026-12-27.png`). With the design lead. READY `2c5c9ea` (`claude/dazzling-noyce-362a2c`), untested; the owner still needs a picture or film.
- Role movement and locking (speeds, warrior and assassin dashes): the owner's words in [Design/MOVEMENT.md](Design/MOVEMENT.md). With the fight lead.
- Demo playground, glass tooltips, small card: owner picked A; READY `76573f3` (holds fight `0b1b2d7`), with the test lead, untested.
- "remove counter text when counter is triggered" (the word "Counter" over the fighter). With the fight lead.
- "add ui glorassy for skill tooltips" (glassy look, skill tooltips only). With the interface lead; drawing first.
- "lin ulti update ground mark should have 2 area .cradle area (take more damage) get knocked down outer are will take less dmage and get knocked away" (cradle read as central). With the fight lead. Then: "reduce lin ulti outer area."
- "counter should be triggered by projectile only when the enemy is in hit range". With the fight lead.
- "fix by doing research. I don't want char to slide on ground just be cause they got push by body blocking". With the fight lead.
- "this card design can be better. no need number" (picture: `D:\AnimeArt\HeroGacha\work\card-design\owner-card-2026-12-27.png`). With the interface lead.
- "I want demo function Each hero have demo mode . put then in demo playground add dummy assest each hero in preview mode should be able to preview all their skill and move and mechanic". With the interface lead in charge, together with the fight lead. Owner chose layout A; screen built (`357253c`), its button hidden until the fight lead fills `class Drill` in `HudPlay.cs`.
- "she still using lin model": owner chose "After staff fix": design finishes the staff, the owner sees the film, then her model goes into the game. With the design lead. After the yes (`Design/celeste/model/PLAN.md` on `claude/celeste-model-9471d5`): export by design; `Setup.cs`, `Joints.cs`, `Fighter.cs`, `Hero.cs`, `HolyHero.cs` by the fight lead; the test lead runs it in Unity.
- "rename: celeste -> celestia". Done by the interface lead (`5b0e1a6`, READY with the test lead), untested; file and folder names stay.
- "the 3rd heal basic attack of her will through a holy beam" (read as: will throw a holy beam). With the fight lead.
- Fire effects: "I want all fire vfx better. can u cook sth like this https://www.youtube.com/shorts/T1U6ZH0RpDk like that just an example of my detail for vfx. not that I want to change our current skill". Picture of today: `D:\AnimeArt\HeroGacha\work\fire-vfx\owner-now-2026-12-27.png`. With the fight lead: one effect first, shown to the owner, then the rest.
- Bug: "celeste card not start animated instantly on menu open". With the interface lead, being fixed (`HudFilm.cs`).
- Fire Dome: "lin fire dom now no longer aaply damage when time run out". Time over: no punch, no damage, it closes softly. Broken by hits: the blast with 2 burn stacks stays. Rounds reached before and after are measured. With the fight lead.
- Free camera: "allow screen drag to tempori disabled auto camera and move by user wannted direction". Built, untested.
- Heroes page and What's new: layouts chosen by the owner (C and A), built, untested.
- Download of the APK with check and notice: `hero.shinigami.id.vn` works from outside; not tried after a restart of Windows. Address and key lie in `E:\Secrets\HeroGacha`, the server in `E:\Project\HeroGacha-Releases`. Nothing is offered there yet.
- Celestia's new model, after the first film (`D:\AnimeArt\HeroGacha\celeste\model\celeste-moves-fc07d78.mp4`): "Fix staff first. The staff no longer crosses the face; then you see a new film". With the design lead. The film is rendered only when Unity is not testing. Into the game only after a yes.

## Waiting for the owner

- The go to start work again. The open points are listed under "Next step".
- Fire effects: the cyclone that waited for a yes was removed with Lin's dome work, so the wish needs a new first effect (fight lead).

## For the notes at the next merge

- START.md and ASSETS.md: write "Celestia" wherever the prose names her; code, file and folder names (`Celeste.cs`, `Assets/Art/celeste`, `celeste.png`) stay.
- START.md: art style since 27 December (thin lines, flat muted colours, light from behind); the art lies in `D:\AnimeArt\HeroGacha` and Google Drive, not in `Storage` (lines 1 to 5 are old). A far blow is a run first: crouch, low run, braking step, hit. The 1 s rest of the passive counter begins when the counter hits, is evaded or is blocked. Dragon Flame pulls enemies within 2.8 m off the ground, slam 2.5 m. Every stun lasts 1.5 s. Sanctuary: 50 % less damage for 5 s. Camera drag (`CamDrag.cs`): one finger moves the view, the automatic camera returns after 2.5 s; stick area `TouchPad.Zone`; check `CamCheck.cs`.
- ASSETS.md: Lin's four squares, Google Flow, Nano Banana 2.1, from our own cards and prompt, 0 credits, Google's star stays. `Lin Fast Run.fbx`: Mixamo "Fast Run", from the owner, free in games, the raw file is not passed on.
- `Assets/Moves/Lin Fast Run.fbx` (Mixamo) lies in the main folder only, never in Git.

## Good to know

- Do not delete or clean these folders under `.claude/worktrees/`: `lock-range-75cac2` and `reverent-cray-313000` hold 7 unsaved files each. `D:/AnimeArt/HeroGacha` (11) and `E:/Project/HeroGacha-Build` (12) have unsaved files too (checked 28 December, 29 folders, 14 with something unsaved or held only there).
- The general form of these working rules lies in `E:\Project\agent-workflow`, private: https://github.com/shinigami29499/agent-workflow (`a53316d`). **General rules in step up to `0416e46`** of this repository (WORKING.md, "The general rules repository"). `gh` is signed in on this PC.
- Backup of the signing key, the address and `Assets/Moves`: `I:\My Drive\HeroGacha private`, 42 files compared on 27 December. A new PC: `RECOVERY.md`.
- Uncommitted in the main folder and not ours to commit: `Fight.unity`, `Arena.asset`, two `loop.mp4.meta`, `ProjectSettings`, `Packages` (written by Unity and the owner's AI assistant package), `CLAUDE_GLOBAL.md`, `SESSIONS_HANDOVER.md` (older handover, replaced by this file). `AGENTS.md` is in Git now and only points to these rules; the older agent files with their own process were moved to `D:\AnimeArt\HeroGacha\work\old-agent-files\`.
- Google Flow of the owner: Lin https://flow.google.com/project/b0e369c4-da02-4686-861a-f22f0532fd7b, Celestia https://flow.google.com/project/c134984d-1c1c-4865-9231-81080d6e3440. 245 credits left; using them needs the owner's yes.
- Do not touch: the old cloudflared service of this PC, existing DNS records, ShinigaCim, the signing key.
