# State of the work

Written by the main session only (the coordinator). Last change: 30 December 2026. How to pick up: [WORKING.md](WORKING.md), "Picking up after a stop". Done and stale jobs are removed from this page; the last long copy is `git show 01e3bc1a:STATE.md`.

## Now

**Coordinator:** Claude session `local_1269bfa5-8fc0-4a4b-aac2-a014d2d3417f` (branch `claude/heuristic-albattani-9b5380`), since 29 December 23:59, on "continue".

**Plan the owner agreed ("Start"):**

1. Release 1.30 first: the ready work, Unity runs without a window. The graphics levels and new faces go in only if they pass; Lin's new body stays out.
2. Then, with short-lived leads: Design (Evamor's card, Celestia with much less cloth); Model and Motion (Celestia's body, Evamor's bodies, Lin's movement, all motion once the owner confirms the new models); VFX (the crater style, soft swirls, Lielle's ultimate).

| At work | Where it stands |
| --- | --- |
| Motion lead `local_cd1fc153-95f3-49c2-84a6-9bb121f7a598` | READY, seen in Unity: the new moves with the new Lin and Lielle's rapier, `claude/cool-goldwasser-ec5584` `802ac3f9`. Ships in the next release. Handed over (`Teams/motion.md`): Motion lead 2 `local_8b48e01e-1804-4614-9792-fc0102ed0f25` does Isveig's moves |
| Soldiers lead `local_f514b5ab-0744-42a6-b42c-d8c5ff2f59a8` | Owner: "The silver soldiers: put in game plz". The whole job, from `claude/watch`; the Model lead recolours them bright silver. Brief: `Teams/confirmed/enemies.md`. Then the 12 story chapters (from `claude/lucid-chatelet-20cec9` and the story branch), or a fresh lead if its chat is over half full |
| Nashira (owner: "model and put ingame", art closer to Lielle) | Card and body sheet done (`01a88d26`, branch `claude/bold-bhaskara-504148`), then Model lead, then Fight lead after Isveig and Severine. Brief: `Teams/confirmed/mage.md` |
| Interface lead `local_fbccf8f7-f405-418a-9952-7915e0ea3220` | Saved teams built (`claude/admiring-cannon-b15af6` `5e3b020d`, for after 1.31). Its chat is past half full: the playground tab overlap and the CZN list go to a fresh Interface session or worker after 1.31 (handover: end of `Teams/interface.md`) |
| Sound lead (redesign) | Owner: "cherry pick sfx. tell re-design", "combat, menu, game start, game pace, background". Picked points: `Design/sound/PICKED.md`. Unity only after 1.31 |
| Gamer review lead `local_a1ad63d1-ac54-4f28-bb15-784f079a720e` | Owner: "I want a gamer to review stuff". Studies the owner's taste, grades what players see; under 7 goes back. Brief: `Teams/confirmed/gamer-review.md` |
| Story lead 2 `local_57599e85-6176-48e0-a7f6-165387b0b3ce` | Owner: "create dark world. rise after first awoken. story for it"; then (owner: "make around 2-3 world. each wordl 7-12 chap. from first awoken on ward") 2 or 3 worlds of 7 to 12 chapters, the 12 planned ones among them; each world goes to building as it is written. All 3 written (30 chapters); owner: "that too lilter. do more", so at least 90 chapters in about nine worlds. Design lead also owes the golden kingdom soldier sheet (`Teams/confirmed/enemies.md`) |
| Hero roster lead `local_bf12e590-b3fd-43dd-83d5-c89ab68946a7` | Owner: "build me around 20 more hero" (tank, range, mage): roles, kits, looks in `Design/ROSTER.md`; names and stories by Story lead 2. In the game later, three at a time |
| Chapter code worker (coordinator's) | READY for 1.32: 102 chapters `5544684b` (`worktree-agent-a79473a4ae2330df9`), join `claude/bright-guard` `4a37cdba` with it; seen in Unity (pages, one soldier fight). After the Fight lead's balance commit: re-measure chapter strength. Stand-in foes |
| House chore lead `local_04f7e6cd-67c7-4980-b3ee-0ee7e3919f0a` | Owner: "check and retire retirable lead". Archives the old Motion, VFX, Story, UI writer and Interface leads now, the Release lead after 1.31; copies what Git lacks first (`D:/AnimeArt/HeroGacha/work/retired-leads/`). Their branches stay. Then speeds up the development process (owner: "start speed up developement process"); top job: faster and fewer tokens at the same quality, more scripts and agents, better division |
| Code clean-up lead `local_232f4149-a9ab-4df0-91ee-6dbfeb3347d6` | Owner: "remove dead code, remove stpid code but not break the game". Brief: `Teams/confirmed/improve.md` |
| Interface lead 2 `local_65e325a8-93e7-4c09-806c-cc8a6a885453` | Screens: the gamer review's findings, the CZN list, saved teams, more options. Brief: `Teams/confirmed/improve.md` |
| Gameplay lead `local_be924120-afc2-4011-a5b7-0c8663727677` | Fights: feel of hits, pace, choices, options. Brief: `Teams/confirmed/improve.md` |
| VFX lead `local_9ae1229a-4a2f-499f-baf8-0cfcc2e244d1` | READY for a Unity turn after 1.30: `claude/reverent-edison-d1e9cf` `85b602e7` (soft swirls, crater style, Lielle's ultimate, angel effects; holds Fight's `7c82de61`). Turn list: top of `Teams/vfx.md` on that branch |
| Fight lead `local_6bbbcd39-8b08-49f0-b13b-bf7b19bed76a` | READY for after 1.30: `claude/lucid-chatelet-20cec9` `c2f4e85a` (end of fight, check repairs; not seen in Unity). Now: Evamor's balance (chapter 8: 88 % against 65 % with a Lin) |
| Model lead `local_88c3671c-d1d7-4ce1-a74d-2e5e3547ef73` | READY: new Lin (face after the owner's drawing, accepted by Design) and Lielle's rapier, `claude/great-jepsen-5dbf3f` `8a2f596a`. Ships only together with the Motion batch (her coat cuts into her leg with the old attacks). Not seen in Unity. Celestia and Evamor wait for their cards. Isveig's body and axes READY (`09bc7598`, `Assets/Isveig`, not seen in Unity; needs her fighter, `Setup.cs` line, tail and hip cloth). Severine NOT ready: the owner rejects her face; `fc7eacc1` is withdrawn (`abde7bb1`) and must not be merged. New face after the Design lead's comparison. Soldiers recoloured for the Soldiers lead (`claude/silver-soldiers-model`). That chat is full: Nashira's body is with a model worker of the coordinator, plan in `Teams/work/nashira-model.md` |
| Story lead `local_209d991d-5015-41c0-a676-f52bd5e35156` | Isveig's texts `d3db2b1e` on `claude/cranky-gould-fc1df7` (brings in the older unmerged `claude/story-lead-5-166120`; see what that one waits for before release). Severine's (the tank) `13b9c527` on the same branch. Done |
| Design lead (owner: "Start Design lead"), started 30 December, from `claude/design-lead-5-d3b089` | First: Lin's card redrawn in the other cards' line style (owner: "should match"; `D:/AnimeArt/HeroGacha/work/lin-style-owner-2026-12-30`), her face sheet, then Evamor's card, Celestia's with much less cloth; in Google Flow; not in 1.30. Lin's and Evamor's new cards READY (`ffac20ba`), not in Unity; Severine's card (as her sheets) done too; next Isveig's card, Celestia |
| House chore lead, `local_04f7e6cd-67c7-4980-b3ee-0ee7e3919f0a` (owner: "he handle workflow update, watcher bg job, task cleanup and stuff") | Rules, watcher, clean-up after each job (`clean.py --delete`), stale entries; then faster checks. Deletes temporary data and remakeable caches without asking (owner, 30 December: "let him decide and delete. no need to ask me") |

**Out:** 1.30 (build 36), `main`, APK and Windows zip on the Drive. Not tried on a phone or on Windows. The download server stays on.

## Branches and what waits

In 1.30: Fight `7c82de61` (with Interface), Design art `e7211b34`, Sound `e4ccab97`, graphics levels `c71b7751`, patch lines `ddf910e6`. Each team's note is `Teams/<team>.md` on its branch. Story waits on `claude/story-lead-5-166120` for the owner. Before starting a lead: `Teams/confirmed/owner-preferences.md`, "Sessions".

**New hero** (owner, 30 December: "new model . + weaspon. warrior. cook a hero"): second warrior, twin chained ice axes. Brief `Teams/confirmed/frost-warrior.md`. Model builds her now; Fight (kit, and hero apart from class) after Evamor's balance; Design, Motion after their current jobs; VFX, UI writer, Interface once the kit is settled.
**Second new hero** (owner: "cook a hero . tank. block convert to parried. remove uniqe tag on twin parri"): katana tank, first Knight hero, `Teams/confirmed/katana-tank.md`; named Severine; after Isveig (the warrior's name).

## Story (the most important part of the game)

**New canon (owner, 30 December)**, `Design/story/OWNER-2026-12-30.md`: the man who saved Lin loved a goddess, beat the other gods by wit, carries their darkness, is remembered only as the betrayer and has no known name; Lin is the goddess reborn. Story lead 2 fits everything to it, adds kingdoms, side stories and hero stories.

- **Canon:** the owner's words: `Design/story/OWNER.md`, and the newer lore update `Design/story/OWNER-2026-12-30.md` (30 December), which wins where they differ. The coordinator keeps this section current.
- **The update, short:** Lin is born weak, dies saving her brother from a house fire and is revived by the spirit of the first flame. Her family dies in an attack of the Unquiet (to be renamed); a cult takes her for sacrifice; an unnamed man saves and trains her, then leaves. She never ages, never kills. She saves young Celestia's village; years later Celestia, of the yellow kingdom, travels with her; Lielle of the silver kingdom joins under pretence and takes Celestia; Lin goes after. The story stops there for now.
- **In the game:** still the old eight chapters and hero stories.
- **Written, not in the game:** `claude/cranky-gould-fc1df7` (`f36e50a6`, `40ab5d05`): the lore folded in, story mode rebuilt as 12 chapters, the enemy renamed **the Gloam**. Needs Fight (4 more fights, people as enemies, beaten ones flee), Design (cult, silver soldiers, places), UI writer (chapter lines). The Story lead's readings: `Design/story/OURS.md` 97 to 112.
- **Owner's answers, 30 December:** Lielle's mission is unknown ("lielle's mission is unknow"), so no text says what it was. The game gets a new name that fits the Gloam (the Story lead picks it and it ships; package id and signing stay).

## Waiting for the owner

- **Away (30 December):** "until i am back . choose what u recommend, do not ask for anything. Just do it". The coordinator and leads take the recommended choice, release what is READY and checked, and report when the owner is back. Money, sign-ins, downloads and deleting what Git does not hold are not taken as agreed; those wait.
- **To tell the owner when back:** Severine does not wear the sheet's revealing parts (her in-game figure looks young): closed top, shorts, opaque leggings, model and card (`Teams/confirmed/katana-tank.md`, D5). Said in chat on 30 December.
- The `nanobanana` picture tool has no key (`GEMINI_API_KEY` is not set). Not urgent: card art and face sheets are made in Google Flow (owner: "use google flow built in or cic").
- "Unquiet motion": the monsters or the plain grey body?
- A try of 1.30 on the phone, the new healing sound included.
- Story: the four bosses, and whether the Eldest and the Lantern Eater stay; who paid Lielle for Celestia's life?
- The newer line about the heroes' ages for CLAUDE.md (`claude/elastic-antonelli-8d5ed8`).
- Kept, not asked again unless space runs short (owner, 30 December, chose only the recycle bin): `Assets/UnityChan` (142 MB, only on this PC) and `C:\Users\hangu\.claude\old-chats-2026-12-28` (2.6 GB).

## Later, not started

- Nashira as a hero (`Design/MAGE.md` on the fight branch, `Design/story/MAGE.md` on the story branch).
- Old parked branch `claude/soldiers`: the Soldiers lead looks at it. Nothing is deleted.
- Code clean-up (`claude/release-cleanup`): held back for a fault; whether it was mended is not checked.

## Limits and models

- **Standing yes:** commit, push, releases, closing old sessions.
- **Usage** (owner, 30 December, going to sleep): "Let all run". No lead is stopped for weekly usage (69% then).
- **Overnight** (owner: "okay i sleep . just work. do not ask anything more"): ask nothing, choose and go on. Queued: after 1.31, merge and push, tell the leads Unity is free, ship the next versions as batches come READY; first new heroes R1, T1, M1 (Design, then Model, Motion, Fight); soundtrack (`Teams/confirmed/soundtrack.md`, half the Flow credits at most).
- **For the morning:** the soundtrack needs the owner to sign in at https://www.flowmusic.app/ in the built-in browser of the Sound lead's session (the connected Chrome is the company machine, which blocks the site). Nothing spent; licence allows game use; track plan in `Teams/sound.md` (`8ab2869c`).
- **Balance pass** (owner, 30 December): `Teams/confirmed/balance.md`, Fight lead. Skills, movement, class passives, base stats and new counter elements may change; signature mechanics stay.
- **1.31 is out** (build 37, 30 December, `d3c83417`): download answers; not checked on a phone or the Windows self-update; a few minor WRONG lines shipped (`Teams/release.md`). Left out: story, Isveig, Severine, Nashira, saved teams. Unity is free: one heavy job at a time while memory is near 5 GB. House chore merges its rules branch.
- **1.32:** a release worker (coordinator's subagent) is joining Interface `346fedf2`, Fight `9ea088eb`, Motion `911b920a`, Sound `8e35a5a4`, clean-up `5010c7db`, then the chapters when their worker reports. Isveig and Severine stay hidden in 1.32 (no card pictures in the game); Design lead makes the cards of all three next. Next after it: VFX for the three new heroes, golden and new soldiers, Interface batch 2 with the name Gloamfire, Nashira's moves (Motion lead 2).
- **For 1.33 (ready):** soldiers `61126a0c` (`claude/ranged-guard`: silver, golden, mage and ranged; `ASSETS.md` lines and `Assets/Nashira.meta`, see its report); hero cards `6e6ba038`, `88fc55e7` (`claude/hero-cards-in-game`); hero sounds `ce8fc039` (`claude/zealous-gagarin-4da7b3`); Interface `5a9843e3` if 1.32 did not take it. Coming: VFX `5aa2cc75` (Unity turn), Nashira's moves (`a249c711`, film). Left for a fresh Interface session: end of `Teams/interface.md`.
- **New bodies:** Isveig, Severine and Nashira, all accepted by the Design lead, in one commit `5de7f1fd` (`claude/great-jepsen-5dbf3f`). Ship these three folders only from it or later; older copies on other branches hold rejected or uncovered versions, and `worktree-agent-a1986594e33fedbe9` is never merged. Not yet opened in Unity; fighters (Fight) and moves (Motion lead 2) to do.
- **Release checks** (owner, 30 December: "do it"): from the version after 1.31 only three stand before a release: it builds, starts and plays one fight; old saves load; the update downloads. All others run after. House chore changes the rules and scripts.
- **The coordinator stays until the owner signs off**, however full its chat is (owner, 30 December). Rule changes also go to `E:\Project\agent-workflow` without asking (owner: "plz also update agent work flow as well").
- **Usage does not cut leads or workers by itself** (owner, 30 December: "rmove that rule ... I should decide it").
- **Account:** Team plan, `.local/plan` says `100`. 60% of the week used on 30 December, 00:00; it resets 4 January, 06:00. The watch cannot read Claude's credit here, so the usage tool is read by hand.
- **Models:** Fight, Motion and Model leads on Opus 5.6 high; other leads Sonnet 5.6 medium. Strong: `claude-opus-5-6`. Middle: `claude-sonnet-5-6`. Light: not used. Codex on this PC: `gpt-6-luna` for small work with a clear check.

## Good to know

- **Before the Motion batch is merged:** 1.30 reverted `claude/motion-lin` (`1911e875`). Revert that revert first, or its changes stay missing although Git counts them as merged. The same holds for Lin's body (`1af859a1`) if its files are wanted again.
- Old folders under `.claude/worktrees/` hold work that is not on `main` (`agent-a282…`, `agent-ae2d…`, `beautiful-kapitsa`, `camera`, `celeste-model`, `relaxed-driscoll`, `words-7033e2`): do not remove them. `D:/AnimeArt/HeroGacha` and `E:/Project/HeroGacha-Build` have unsaved files too.
- Uncommitted files in the main folder are not ours to commit or throw away. `Assets/Moves/Lin Fast Run.fbx` lies there only.
- Up to three heavy jobs, 15 GB together: `WORKING.md`, "The computer". Pushing: `Teams/release.md`.
- Backup of the signing key, the address and `Assets/Moves`: `I:\My Drive\HeroGacha private`. New PC: `RECOVERY.md`. Download address and key: `E:\Secrets\HeroGacha`.
- The general rules, `E:\Project\agent-workflow` (public), are in step up to 4.1 (the project's 5.0).
- Do not touch: the old cloudflared service, existing DNS records, ShinigaCim, the signing key.
- Next merge: write "Celestia" in prose in START.md and ASSETS.md; names in code stay `celeste`.
