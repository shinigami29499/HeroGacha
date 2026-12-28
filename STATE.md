# State of the work

Written by the main session only, kept true all the time. Last change: 28 December 2026. Five leads work in Orca: see "Teams". How to pick up: [WORKING.md](WORKING.md), "Picking up after a stop".

## Next step

**Go** (owner, 28 December, in the Orca session: "can u work from here. continue the project", "Yes go all in", "Start working on all other issues in parralel as well", then "Start build a heirachy like in project instruction", in Orca). The Orca main session (`orca_session_id:7f390958-ba90-45a5-b8f7-7ea4dad754b5`) only divides the work again; the leads stand under it in Orca (WORKING.md, "In Orca").

**1.4 (build 4) is out** (28 December, about 08:30; Drive and download route, `main` pushed). In it: Lin's attack 1 and 2, boxing posture, fire threads on her blows, class stats, smaller dome blast (1.9 m), burn and poison and Dragon Flame fixes. Not tried on a phone. Films: `D:\AnimeArt\HeroGacha\work\lin-attacks\unity-ee10b0f\`.

Next:
- **1.18 (build 18) is out** (every burn level keeps its own 8 s, only stacks restart, the sign shows the longest; not tried on a phone).
- **1.17 (build 17) is out** (no leading a hero, help book rebuilt, drag and pinch in the playground and low on the screen, critical hits 15 % and double damage, softer landing; not tried on a phone, pinch not proven on a device). **1.16 (build 16) is out** (Lin's new kicks and flying knee, both arms up on block, Fire Dome pushes back and is immune to crowd control, fire and holy light keep their colour).
- **1.6 (build 6) is out** (boxing poses, threat and targets, light-hit hold, 1.4 m dome blast, thin burning, no sliding; not tried on a phone). **1.7 (build 7) is out** (block stance, block angle, Lin's new fire; not tried on a phone); films shown to the owner (`work/lin-attacks/unity-30f4297`). Only warriors and knights block now (before: every enemy 40 %).
- **1.15 (build 15) is out** (Lin's rounder chin, mouth a little higher; not tried on a phone). Pictures: `work/lin-guard-chin/unity/before-faces.png`, `after-faces.png`; the owner has not judged it.
- **1.14 (build 14) is out** (two-finger zoom, Lin's guard with hands clear of her body, two help lines; not tried on a phone or with two real fingers).
- **1.13 (build 13) is out** (the fight works the hair out more cheaply: a little less power; not tried on a phone).
- **1.12 (build 12) is out** (Settings: Keep screen on, on by default; not tried on a phone). The fight's second performance package is not in it: its proof did not hold; fight has the window next.
- **1.11 (build 11) is out** (less battery use on pages and in fights, hero page text no longer overlaps, block stance help line, Lin's hand when knocked down; not tried on a phone).
- **1.10 (build 10) is out** (Lin's lower guard, common walk and run, arms after a knockdown; Settings page with 30/60/90/120 and the switches; not tried on a phone, and 90/120 only a phone can try). Before and now films: `work/lin-posture/before-now-side.mp4`, `before-now-game.mp4`. Performance: measured only; next Unity turns: fight measures seven changes, then interface's battery work (`4088c07`).
- **1.9 (build 9) is out** (Lin's smaller shoulders, dummies no longer behind the panel; not tried on a phone).
- **1.5 (build 5) is out** (help book, new playground list, "push back and knockdown" texts; not tried on a phone). Interface next: taller, scrolling help rows, help and playground for threat.
- Design: Lin's shoulders in 1.9, Celestia's staff: film shown to the owner (`D:\AnimeArt\HeroGacha\celeste\model\celeste-moves-dd5a374.mp4`, `claude/angry-moser-adf22d` `becfdfa`), waiting for their yes before the model goes into the game.

No background worker of the main session is left. Heavy jobs take turns by the lock `D:/AnimeArt/HeroGacha/work/heavy.lock` (`worker-rules.md` beside it).

Decided by us (owner, 28 December: "not ask for obvious and to do when confident that it suit my style best"): each lead names its decisions in READY; the leads' notes hold them. Waiting for the owner: the knight's block and design, attacks of the knight and the draft heroes (new class: ask, never guess); the film of Celestia's model; yes or no to adding sound (free ones, download needs the yes); whether Lin's ultimate should lose its crater too.

## Permissions and limits

- **Standing yes:** commit, push, closing old sessions, releases (owner, 28 December).
- **Limits:** plan `100` (Team Premium): up to 3 workers and 3 leads at work at once (`WORKING.md`, "Account and usage").

## Models now

Tiers and who gets which: [WORKING.md](WORKING.md), "Agent budget". Checked on 28 December 2026. This account is a **Team Premium** seat (`claude auth status`: team; rate limit tier max 5x): take the **Max** column. Fight lead Opus 5.6 high, other leads and main Sonnet 5.6 high.

| Tool | Strong | Middle | Light |
| --- | --- | --- | --- |
| Claude Code | Opus 5.6 (`claude-opus-5-6`) | Sonnet 5.6 (`claude-sonnet-5-6`) | not used: the owner wants children on 5.6 |
| Codex on this PC | none in its list | none in its list | `gpt-6-luna` (set, effort medium): only small work with a clear check |
| Copilot | not checked: read its model picker first | | |

## Teams

| Team | Session | Branch (base) | State |
| --- | --- | --- | --- |
| Main | orca_session_id:7f390958-ba90-45a5-b8f7-7ea4dad754b5 | `main` (main folder) | divides the work, keeps the notes |
| Fight | orca_session_id:89cba57f-d86f-4a27-baac-6b48d1243251 | `claude/fight-lead-2` | kicks, block, Fire Dome, light in 1.16; critical hits in 1.17 |
| Interface | orca_session_id:b41847e2-bfb5-47ca-a371-837138d42bd8 | `claude/interface-lead-2` | help book, pinch, no leading a hero in 1.17; playground buttons wait for the pick |
| Design | orca_session_id:45518e5c-5a75-43e3-82ed-96650d40f5ce | `claude/design-lead-2` | repaints Lin's and Celestia's cards, Nano Banana after the sign-in; Celestia's model waits for a yes |
| Release | orca_session_id:9143f8c0-7c8d-4fc0-89bd-8d21444bfaae | `claude/release-lead-2` | 1.17 out |
| Story | orca_session_id:e5c12b98-efe2-4da5-8f1b-c8349dbd76b2 | `claude/story-lead` | story written from the owner's text; waits for their yes |

Workspaces: `C:/Users/hangu/orca/workspaces/HeroGacha/`. Older lead sessions (Orca `194897b1`, `385643b8`, `8fefd2d2`, `461d3576`, and those of the Claude app) are retired: give them nothing.

Closed on 27 December, work joined into the leads' branches: Celestia and effects (`holy-2cc73f`), Ground markers (`markers-e0b62e`), Free camera (`camera-0ddf8e`), Words (`words-7033e2`), Celestia's art (`celeste-art-2abe3f`). Older `claude/*` branches are history.

## Open wishes of the owner

- 28 December, the story (the owner's words in full: [Design/story/OWNER.md](Design/story/OWNER.md)), then "1. Yes. Her firre burned down her house, all the village turn their back on her". It is the canon; the earlier world and lores give way. Story lead: written (`Design/story/WORLD.md` on `claude/story-lead`, additions in italic), being shown to the owner.
- 28 December, new hero and story team: "I gave u the art i pick but u should have re drawn it with common rule ratio yeh"; "Close to lily but with some wording. Ah i think we need a story team lead, create 1, go read story, fantasy, ancenit myth, stuff"; "Also have ui added some interesting background lore for them"; "This is hard job as it blow the life inside the game"; "Pick A for story" (Story tab: on main `ae206b6`, hidden until the text is approved); "Lielle is good. Recommend other name for other 2. World build u study for now, lett me though on it first"; "Keep current name" (**the new hero is Lielle**; Lin and Celestia keep their names).
- 28 December, card art: "For lin need better flame on hand"; "1. Yes but some thing in middle 2. Yes Note that my flow using old rule, u might qwant to update it" (Lin test right, shading in between; 2K download of this card allowed; Flow projects get the new rule). "Tell designer to report back". Flow is reached through Claude in Chrome; 250 credits. Design lead.
- 28 December, on the first repainted Lin draft: "Lin art is nice but the lower part clothing not match our model"; "Also keep in mind. All portion for diff char should have same ratio with card so no one feel stand out" (same figure scale on every card). And "Okay use cic then": Flow is reached through Claude in Chrome (`claude -p --chrome`, browser tools only) instead of a sign-in in the Orca tab; one test Lin card first. Design lead.
- 28 December: "Change game logic. Burn stack reset duratuon when reapply. Burn dot not, but now burn longer to make up for lost dps, each burn now have it own duation. Ui show the longest". Fight lead, texts with the interface lead: stacks restart on reapply; each burn level has its own longer time (found in the simulator so damage stays about as now); the screen shows the longest. Said to the owner: burn no longer piles up without limit, so long fights against one tough enemy do less.
- 28 December, card art: "Go for it. Also i like this. better / Go for this one, re background rule now will be simple art, bg color following char main theme theme" (picture `D:\AnimeArt\HeroGacha\rapier\draft\rapier2-hush-24.png`, the new hero's card in place of A; shape read as 5:7); "Start fixing other char card art first and sent me approvr"; "I want above art style. Model portion, etc , new ratio as ground rule" (every hero card: that style, proportions and framing, 5:7, simple ground in the theme colour; Lin and Celestia are repainted and shown before the game changes; card art only, not the 3D models). Design lead.
- 28 December, who paints: "Suprisingly thst model fit my taste more"; "Can slip some to google if they produce good art? I dont want my pc burned to the ground"; "Hmm better to use banana then". Card painting moves to Google Nano Banana with that picture as the style guide, one test card first; no more big local batches. Waits for the owner's Google sign-in in the Orca tab.
- 28 December: "For main card art can u find out curent game chao zerro nightmore and epic7 their card width height ratio. I feel our ratio is a bit tall idk go pending card task do research on report back". All card work is on hold. Found on fan sites (their copies of the cards, not an official rule): Chaos Zero Nightmare about 3:4 (262x358 prydwen.gg, 384x512 gacha.gg), Epic Seven 5:7 (280x392 gacha.gg), ours 9:16 (1152x2048). Recommended 5:7.
- 28 December: "A is good. Also the background of 2 prev need to commonlize . The level of detail. Current 3rd is good prev should follow it. Hold up the animated background for now until we have good card first. But then use credit to pratice. Keep above 190 is gud". New hero card A picked (`D:\AnimeArt\HeroGacha\rapier\card\draft-a.png`). Lin and Celestia backgrounds follow its level of detail (drafts in `D:\AnimeArt\HeroGacha\work\card-bg`, rule `Design/CARDS.md` on the design branch); card videos on hold; Flow credits for practice only, balance above 190. Where the card work stands: `Teams/design.md` on `claude/design-lead-2`.
- 28 December: new hero. "From this. U can check our flow, it lie somewhere, cook a new hero following our model art style. Assasin, 1 rapier / Personality, cunning, always smile but have dark personality, betrayal. Water type / Gen art card first no need to animated. We will animated wehn all is good, but this does not block u from putting it ingame". Design lead: still card first, a clearly adult hero in our proportions (the reference picture is chibi), `D:\AnimeArt\HeroGacha\rapier\ref\owner-ref.jpg`. Nothing of the kit is guessed. Waiting for the owner: name, two basic attacks, skill, ultimate, two passives, what water does, movement, anything special for reactions and look.
- 28 December: "Create new animated video for 2 animated card hero. Expect same art style. Same base art, expect common rule for the ammount of motion in card, expect some wow effect". Design lead: one common motion rule, then a video each for Lin and Celestia; into the game only after a yes. Then "Allow to use credit until hit 100", "Keep 100 left": Flow credits may be spent until 100 are left, never below.
- 28 December, help book: "Help left col is really bad. Should be more compact"; "2nd layer detail when click on card should expand and show ful detail. Always 1 main card as main detail tske highlight spot"; "Desc need more detailed exaplination"; (picture of a hero card in Warrior) "No need hero specific like this"; "Each help category should define in same format. Csn put n/a or nothing special on detail dont have"; "Help ui and desc need to go learn from pro. Arknight or chaoszero nightmare or epicsevn 7"; then "A" (layout: words explained beside the card). Interface lead: built on `claude/interface-lead-2`, not run in Unity; ships after the fight lead's work.
- 28 December: "Remove lead a hero function. Pin zoom in out still missing" (pinch is off in the playground, which is a page). Interface lead.
- 28 December: "Critchance base set to 15% critdame base set to +100% currnet dâmge" (the assassin keeps 25 %). Fight lead.
- 28 December: "Counter is counter. Does not neccesarry come from evade or block" (its own group and entry). Interface and fight leads.
- 28 December: "Lin block posture is same with combat. She should raise hand to block the attack if it is triggered as default block". Fight lead: a visible block when it triggers, lower than the old raised pose removed this morning; guard, walk and run stay.
- 28 December: "Demo ui is good but then button to select under the tab is extremtly bad. Also pose contain too much". Interface lead: drawing of new buttons and a shorter Pose list first.
- 28 December: "Fix light source. Fire and holy beam is light source. Them before tint by battle ground color is bad. Plz fix this". Fight lead: fire and holy light keep their own colour on any ground.
- 28 December: "Lin dom now pushed back attacker only instead of stun / Add tooltip for deflect / Dom now immune to crowd control". Fight lead, texts with the interface lead. Read as: Lin's dome only; push instead of stun; immune to all crowd control; a Deflect keyword.
- 28 December: "Lin need better flying knee / Airborn need better motion / Lin attack 2 convert to 2 kick 1 punch chain instead of current / Change current kick to be more like karate round house kick for attack 1. Do some research on it". Fight lead, `lin-kicks-knee-air.md`.
- 28 December: "This is updated work for the floe. Update to current project and then push this on git" (version 2.0 of the flow). Done.
- 28 December: "I see celestia designer is struggling. Plz tell her to seek support from some game. Allow some level of art tolerance". Design lead: learn the staff technique from games (no copying); small overlaps seen only up close are fine.
- 28 December: "Celestia's film": staff passed the lead's review (`celeste/model/celeste-moves-469556f-game.mp4`, code `claude/staff-swing` `2d99f55`, not joined, not seen in Unity). Asked the owner: may the model go into the game?
- 28 December: "I want old unneed session to close". Done; four retired chats under Main can only be closed by hand (no command closes a chat).
- 28 December: "Lin posture hand too close to body which hide it something and from thí angle look bad / Hand posture should form a triangle would be better". Design lead.
- 28 December: "Also fix common combat face model. Viewing shoul see more rounded chin (add more polygon for curveness?) and chin and mouth feature should not look too close". Design lead.
- 28 December: "Add pinch and zoom". Fight lead (camera), with the interface lead for touch.
- 28 December: "Add do not turn off screen for settings". A switch "Keep screen on" on the Settings page: interface lead.
- 28 December: "Add settings . Allow sound setting, fps or hz change". Settings page with frame rate: interface lead, `settings.md`. Sound: the game has none; waiting for the owner (add sounds: free ones need their yes to download).
- 28 December: "Optimzed perf and battery consumption without breaking the game or make it less smooth". Fight lead with one worker, `performance.md`; measure first, no lower frame rate in fights.
- 28 December: "Also fix lin down posture with weird hand". Read as: her knocked-down and lying poses. Design lead.
- 28 December: "Posture fix...": the raised block pose goes (rule stays), Lin's combat guard a bit lower, common walk and run without a guard, research so that they fit each default speed. Design lead with fight, `lin-guard-and-common-motion.md`. Movement types confirmed ("Good. Now do it"); speeds and types stay, the warrior keeps running.
- 28 December (typed to the release lead): block stance for warrior and knight, and a front block angle (knight 180, warrior 150 degrees; a hit from outside passes the default block, not a dome). Fight lead, design for the look; the owner's words in `block-stance.md`.
- 28 December: "Lin posture in some move is bad. Plz go study some boxing motion then apply". Design lead with the fight lead, brief `lin-boxing-motion.md`. Mended and seen in Unity (`7705b57`), before and after shown to the owner (`work/lin-posture/boxing-study/`); in 1.6.
- 28 December: threat, search range and new target rules (knight 8000, assassin searches everywhere, search only out of combat, warrior and assassin dash on each new lock, a free warrior dashes to a knight first). Fight lead; the owner's words are in `threat-and-targets.md` and `threat-and-targets-2.md`.
- 28 December: "Fix issue where a model start walking when being hit by mele...". Fight lead, `light-hit-plant.md`. (Briefs named here lie in `D:\AnimeArt\HeroGacha\work\briefs`.)
- 28 December, 05:30: "on session restart. start doing task. stop doing task at 6:00am . logur work publish apk and stand by for further instruction". After 6:00: logs written, APK out, no new work until the owner says.
- (picture) "lin model fix. this is more like good posture for boxing also apply to her running motion as well . also I want current detoild of her model to be slightlt smaller and have more curveness". Picture: `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-guard-2026-12-28.webp`. With the design lead.
- (picture of the playground list) "fix this list each char will have cate name u choose 1 cate -> skills pick only 2 main: (range 1, range 2) (optional), mele 1, mele 2, dash (optional), casting healing (optional), casting buff (optional) 3 cate (optional) -> block (optional), evade (optional) 4 cate (no need - will be put with skill by looping animation or even better, let chose when pick, i let u design first then we fix) special -> block and counter, evade and counter, counter, return projectile, block projectile 5. movement: (some is optional), walk, run, dash, teleport, 6. pose: victory, lose, draw, down, defeated, injured... 7. ... sth else i miss". Picture: `D:\AnimeArt\HeroGacha\work\ui\playground-list-2026-12-28.png`. With the interface lead: drawing first.
- "lin need redesign basic attack not punch chain or kick chain. instead -> attack 1, attack 2 both is 3 combo combined / 1: front hand hook, back hand hook, then mma med kick / 2: front hand jab, back hand liver shot then mma round house kick". Pictures: `D:\AnimeArt\HeroGacha\work\lin-attacks\`. Read as: two basic attacks of three hits each, replacing punch chain and kick chain; same total time and damage as each other, picked at random; same hit beats. With the fight lead.
- "remove all current check defined movement, stat stuff for all sub class , only keep ass , warrior, healer or their class I will defined as we go . so touch does not test work that will be reworked". Read as: checks only, the game unchanged; keep the movement and stat checks of assassin, warrior and healer/support. With the fight lead.
- "lin dom lin body animation change: refer this motion. like from standing then like that. dom should be smaller ulti mate remove the swirling and pull up effect. dom spear should not create cradle and lower ground". Motion: `D:\AnimeArt\HeroGacha\work\lin-dome\` (Mixamo, never in Git). Read as: dome pose from standing into that crouch block, smaller dome; ultimate loses both the swirl and the pulling up of enemies; the spear strike leaves no crater. With the fight lead (design helps). The earlier pull-up place bug and marker are dropped with it.
- Standing rule: ship an APK for every completed, tested feature, never asking (WORKING.md, "Taking over and shipping").
- 28 December, to the design lead: "Lin dom break aoe need reduce to match it size when aoe scale dơn so should the vfx". Read as: the blast of the broken Fire Dome from 2.4 m to 1.9 m, like her smaller dome, its effect with it. With the fight lead: 1.9 m in 1.4, still twice the dome, now 1.4 m (`e398e74`), run in Unity, for the next version.
- 28 December: "instead of knock away. Say pushed back and knockdown is better". Read as: in every text the player reads, "Knock away" becomes "push back" and "knockdown" (names everywhere: Push back, Knockdown, Drag, Launch, Stun, Mini stun). With the interface lead, brief `no-knock-away.md` in `D:\AnimeArt\HeroGacha\work\briefs`. Then: "change write so all wording is in 1 format. Should write pushed or pushes. Just push is better" (read as: action words always in the plain form, everywhere), brief `one-verb-form.md`.
- 28 December: "Need better help menu ui, need best way to write help as well. Also current category and sorting need to be work as well". Read as: the help book gets a new screen, one pattern for writing entries, new categories and order. With the interface lead; drawings are shown to the owner while it goes on. Then: "Also u missed all common movement type help should defined by common, then in each common, define others" (read as: every common movement type gets an entry, and inside each stand the differences of classes and heroes; the whole book from common to special). Then: "Add action, pose, reaction, ... to help" (categories; same names as in the playground list). Then: "Basically any thing ing should have some what help defined only exception is some complex deep logic. For now try go deep as much as u think i would alloe, then we fix from there". Briefs: `D:\AnimeArt\HeroGacha\work\briefs\help-redesign.md`, `help-common-movement.md`, `help-more-categories.md`, `help-everything.md`.
- "need a help book for stuff like that. for now put class (movent logic, ...), state(combat, locked, target, ...), movement, status in it. can put more if u feel need to". In 1.3 without the chapter "Status and hits": interface lead, `claude/help-status`.
- "fix issue that lin pull up char at end location instead or around her on start" (read: the pull-up should take those around her where she starts, not at where she ends). With the fight lead.
- "movement animation shared same for all all character . animation fall into defined type I mention some special charac with diff animation will be defined as we developing the game, if not mention then use common". Design lead (animations) and fight lead (movement rules).
- "each model should have . 2 basic attack animation. which both should share same keyfram timmer (like lin for now) each other skill should have 1 animation". With the design lead, code with the fight lead.
- Knock and stun rules (six reactions, two immunities, gaps to close): [Design/REACTIONS.md](Design/REACTIONS.md). With the fight lead.
- "return to light, the reviving need to channel longer 1s fix problem the the model fly too high above ground. hero landing need to last longer. some hero will have diff reviving animation, but time added up should be around 0.75 for landing all her defensive trigger skill. sangutay, unbroken vow will knock away enemy when triggered". With the fight lead.
- "lin move. punch chain and kck chain -> fall under rising flame skill. should have same total time to finish animation, same damage. randomzied when doing rising flame. each movement keyframe should be same, so when being interrupt or attack would not cause balance, flying nee is animation for dash". With the fight lead.
- "added lin ground marker for pull up phase. add small pull up aoe add aoe type: small, med, large". With the fight lead.
- "celestia healing effet just need a holy vertical beam on target. no need a flower effect". With the fight lead.
- "need better squirl instead of just 2d" (the fire swirl looks flat; picture `D:\AnimeArt\HeroGacha\work\fire-vfx\owner-swirl-flat-2026-12-27.png`). With the fight lead, part of the fire effects.
- "fix lin running motion. head tit down a bit like a boxing master. need to kee head down" (reference, never into Git: `D:\AnimeArt\HeroGacha\work\lin-run\owner-head-down-2026-12-27.png`). With the design lead. In 1.3 (`2c5c9ea`), picture `Logs/live-f0c4a06/lin-run-before-after.png` in the main folder; shown together with the posture, which changes the run again.
- Role movement and locking (speeds, warrior and assassin dashes): the owner's words in [Design/MOVEMENT.md](Design/MOVEMENT.md). With the fight lead.
- "remove counter text when counter is triggered" (the word "Counter" over the fighter). With the fight lead.
- "lin ulti update ground mark should have 2 area .cradle area (take more damage) get knocked down outer are will take less dmage and get knocked away" (cradle read as central). With the fight lead. Then: "reduce lin ulti outer area."
- "counter should be triggered by projectile only when the enemy is in hit range". With the fight lead.
- "fix by doing research. I don't want char to slide on ground just be cause they got push by body blocking". With the fight lead.
- "she still using lin model": owner chose "After staff fix": design finishes the staff, the owner sees the film, then her model goes into the game. With the design lead. After the yes (`Design/celeste/model/PLAN.md` on `claude/celeste-model-9471d5`): export by design; `Setup.cs`, `Joints.cs`, `Fighter.cs`, `Hero.cs`, `HolyHero.cs` by the fight lead; the test lead runs it in Unity.
- "the 3rd heal basic attack of her will through a holy beam" (read as: will throw a holy beam). With the fight lead.
- Fire effects: "I want all fire vfx better. can u cook sth like this https://www.youtube.com/shorts/T1U6ZH0RpDk like that just an example of my detail for vfx. not that I want to change our current skill". Picture of today: `D:\AnimeArt\HeroGacha\work\fire-vfx\owner-now-2026-12-27.png`. With the fight lead: one effect first, shown to the owner, then the rest.
- Fire Dome: "lin fire dom now no longer aaply damage when time run out". Time over: no punch, no damage, it closes softly. Broken by hits: the blast with 2 burn stacks stays. Rounds reached before and after are measured. With the fight lead.
- Free camera: "allow screen drag to tempori disabled auto camera and move by user wannted direction". Built, untested.
- Download of the APK with check and notice: `hero.shinigami.id.vn` works from outside; not tried after a restart of Windows. Address and key lie in `E:\Secrets\HeroGacha`, the server in `E:\Project\HeroGacha-Releases`. Nothing is offered there yet.
- Celestia's new model, after the first film (`D:\AnimeArt\HeroGacha\celeste\model\celeste-moves-fc07d78.mp4`): "Fix staff first. The staff no longer crosses the face; then you see a new film". With the design lead. The film is rendered only when Unity is not testing. Into the game only after a yes.

## Waiting for the owner

- Story: yes or no to the written story and backgrounds (settled: quiet and peaceful for millennia, until 100 years ago).
- Yes or no to the repainted cards of Lin and Celestia, when the design lead has them.
- Lielle: two basic attacks, skill, ultimate, two passives, what water does, movement, anything else on reactions and look.
- Playground buttons: A (recommended), B or C, and may Launch stay (`D:\AnimeArt\HeroGacha\interface\pictures\playground-buttons-choices.png`).
- Attack 2 is punch, low kick, side kick: does the owner want the spinning kick back? Films: `D:\AnimeArt\HeroGacha\work\fight-turn-2026-12-28\films`.
- The open points are listed under "Next step".
- Fire effects: the cyclone that waited for a yes was removed with Lin's dome work, so the wish needs a new first effect (fight lead).

## For the notes at the next merge

- START.md and ASSETS.md: write "Celestia" wherever the prose names her; code, file and folder names (`Celeste.cs`, `Assets/Art/celeste`, `celeste.png`) stay.
- START.md: art style since 27 December (thin lines, flat muted colours, light from behind); the art lies in `D:\AnimeArt\HeroGacha` and Google Drive, not in `Storage` (lines 1 to 5 are old). A far blow is a run first: crouch, low run, braking step, hit. The 1 s rest of the passive counter begins when the counter hits, is evaded or is blocked. Every stun lasts 1.5 s. Sanctuary: 50 % less damage for 5 s. Camera drag (`CamDrag.cs`): one finger moves the view, the automatic camera returns after 2.5 s; stick area `TouchPad.Zone`; check `CamCheck.cs`.
- ASSETS.md: Lin's four squares, Google Flow, Nano Banana 2.1, from our own cards and prompt, 0 credits, Google's star stays. `Lin Fast Run.fbx`: Mixamo "Fast Run", from the owner, free in games, the raw file is not passed on.
- `Assets/Moves/Lin Fast Run.fbx` (Mixamo) lies in the main folder only, never in Git.

## Good to know

- Do not delete or clean these folders under `.claude/worktrees/`: `lock-range-75cac2` and `reverent-cray-313000` hold 7 unsaved files each. `D:/AnimeArt/HeroGacha` (11) and `E:/Project/HeroGacha-Build` (12) have unsaved files too (checked 28 December, 29 folders, 14 with something unsaved or held only there).
- The general form of these working rules lies in `E:\Project\agent-workflow`, public: https://github.com/shinigami29499/agent-workflow. **Rules in step with its CHANGELOG.md version 2.0** (`ce554a7`). `gh` is signed in on this PC.
- Backup of the signing key, the address and `Assets/Moves`: `I:\My Drive\HeroGacha private`, 42 files compared on 27 December. A new PC: `RECOVERY.md`.
- Uncommitted in the main folder and not ours to commit: `Fight.unity`, `Arena.asset`, two `loop.mp4.meta`, `ProjectSettings`, `Packages` (written by Unity and the owner's AI assistant package), `CLAUDE_GLOBAL.md`, `SESSIONS_HANDOVER.md` (older handover, replaced by this file). `AGENTS.md` is in Git now and only points to these rules; the older agent files with their own process were moved to `D:\AnimeArt\HeroGacha\work\old-agent-files\`.
- Google Flow of the owner: Lin https://flow.google.com/project/b0e369c4-da02-4686-861a-f22f0532fd7b, Celestia https://flow.google.com/project/c134984d-1c1c-4865-9231-81080d6e3440. 245 credits on 27 December; yes given on 28 December: practice only, the balance stays above 190.
- Do not touch: the old cloudflared service of this PC, existing DNS records, ShinigaCim, the signing key.
