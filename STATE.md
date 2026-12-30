# State of the work

Written by the main session only (the coordinator). Last change: 30 December 2026. How to pick up: [WORKING.md](WORKING.md), "Picking up after a stop". Done and stale jobs are removed from this page; the last long copy is `git show 01e3bc1a:STATE.md`.

## Now

**Coordinator:** Claude session `orca 7f390958-ba90-45a5-b8f7-7ea4dad754b5`, since 30 December on "continue", before it `local_1269bfa5-8fc0-4a4b-aac2-a014d2d3417f` (another account).

**Account:** Pro (owner: "This is pro account so use lead wisely"), `.local/plan` says `20`: one lead at a time unless there is real need, Sonnet 5.6, medium. Start of the day: 1% of 5 hours, 51% of the week used (resets Sunday 17:00).

**Account swap** (owner, 30 December: "On credit 5h at 80 plz swap to the other hand4 gst team prem account and allow bit more budge. Wrapup b4 if needed"): at 80% of the 5-hour limit (the watch floor of 20% left also covers the week), the leads wrap up; then `orca account select --agent claude --account system` (hand4, team) and a new coordinator chat is launched with "continue". There: a bit more budget, `.local/plan` says `100`, hard leads may run Opus 5.6 high.

| At work | Where it stands |
| --- | --- |
| Interface lead | READY `claude/interface-lead-pro` `e60cbf29` (class words fit; the chapters exception was a check fault, mended). Stopped. Ships with the next release, gathered with Motion, Fight and skill art |
| Motion lead | READY and stopped, `claude/motion-lielle` `8f047d16` (holds Lin's cloth and the Model branch; Lielle's moves fit, the angel's wings beat; not seen in Unity) |
| Skill art worker (the coordinator's) | READY `claude/skill-art` `d9c8ea69` (12 squares and the class passive; not seen in Unity; Clean Cut is the weakest). Four Flow pictures lie unsaved in "Hero Gacha - cards": Orca's browser stopped loading. Ships with the next release |
| Fight lead | READY `claude/fight-story-plain` `882f3aa2`: no choice between rounds (the mode is gone), tanks keep a target, no enemy from behind, plain story fights, warnings only for named bosses. Not seen in Unity |
| Release lead | Started 30 December (`orca 56284858-3bee-4679-8d33-ce39973806d3`): 1.34 with APK and Windows zip from all the READY branches |
| Model lead | READY and stopped, `claude/model-twins-lielle` `75df99de`: angel, wolf, new Lielle (not seen in Unity; Lielle waits for Motion's check). Eva and Mor wait for the owner's art |
| Soldiers lead | READY `claude/soldiers-resize` `bb664052` (holds Fight's `893194b4`; not seen in Unity: needs `.meta` for `silverbow` and `goldcaster`, Game > Build the Unquiet, stances beside a hero). Ships after Fight |

**Out:** 1.30 (build 36), `main`, APK and Windows zip on the Drive. Not tried on a phone or on Windows. The download server stays on.

## Next (wrap up, 30 December)

The owner: "start wraping". Leads are stopped; no new release after 1.33. Their branches are pushed.

1. Small things left in 1.33: "Assassin"/"Twinsoul" overrun their cells; placeholder skill icons and draft skill texts for the new heroes; golden soldiers only in the Playground; the app label still says "Afterquiet" (change it only with saves carried over).
2. Owner tries the newest version on the phone and Windows self-update, listens to the soundtrack, and looks at Isveig, Severine, Nashira and the new soldiers.
3. Difficulty of chapters 67, 72, 81, 85, 88, 90, 94 and 98.
4. A fresh Interface session: end of `Teams/interface.md` (on `claude/gifted-lehmann-df5795`).
5. New heroes from `Design/ROSTER.md`, first Vesna, Aldith, Tova (cards and sheets ready).
6. `Teams/story.md` on `claude/upbeat-tereshkova-a85563` was cut short and clashes with `main`: the Story lead joins it next time.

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
- Story: the four bosses, and whether the Eldest and the Lantern Eater stay; who paid Lielle for Celestia's life?
- The newer line about the heroes' ages for CLAUDE.md (`claude/elastic-antonelli-8d5ed8`).
- Kept, not asked again unless space runs short (owner, 30 December, chose only the recycle bin): `Assets/UnityChan` (142 MB, only on this PC) and `C:\Users\hangu\.claude\old-chats-2026-12-28` (2.6 GB).

## Later, not started

- Old parked branch `claude/soldiers`: the Soldiers lead looks at it. Nothing is deleted.

## Limits and models

- **Standing yes:** commit, push, releases, closing old sessions.
- **Usage** (owner, 30 December, going to sleep): "Let all run". No lead is stopped for weekly usage (69% then).
- **Overnight** (owner: "okay i sleep . just work. do not ask anything more"): ask nothing, choose and go on. Queued: after 1.31, merge and push, tell the leads Unity is free, ship the next versions as batches come READY; first new heroes R1, T1, M1 (Design, then Model, Motion, Fight); soundtrack (`Teams/confirmed/soundtrack.md`, half the Flow credits at most).
- **1.32 is out** (build 38, `origin/main` `f2efd1b1`, 30 December): balance, 102 chapters, new pages, Flow Music soundtrack, clean-up. Old saves pass, the update downloads. Isveig and Severine not offered yet; no element signs. Not checked: phone, Windows self-update, menu pages with the new chapter list, sounds by ear. Someone who won the old 8 chapters sees new 1-8 as won and goes on at 9.
- **1.33 is out** (build 39, `origin/main` `4d0e1f26`, 30 December): Isveig, Severine and Nashira playable, element signs, new soldiers, hero sounds, new effects. Old saves pass, the update downloads. Not checked: phone, Windows self-update, balance of guard chapters with the new ranged soldiers.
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
