# State of the work

Written by the main session only (the coordinator). Last change: 30 December 2026. How to pick up: [WORKING.md](WORKING.md), "Picking up after a stop". Done and stale jobs are removed from this page; the last long copy is `git show 01e3bc1a:STATE.md`.

## Now

**Coordinator:** Claude session `local_1269bfa5-8fc0-4a4b-aac2-a014d2d3417f` (branch `claude/heuristic-albattani-9b5380`), since 29 December 23:59, on "continue".

**Plan the owner agreed ("Start"):**

1. Release 1.30 first: the ready work, Unity runs without a window. Lin's new body, the new faces and the graphics levels go in only if they pass.
2. Then, with short-lived leads: Design (Evamor's card, Celestia with much less cloth); Model and Motion (Celestia's body, Evamor's bodies, Lin's movement, all motion once the owner confirms the new models); VFX (the crater style, soft swirls, Lielle's ultimate).

| At work | Where it stands |
| --- | --- |
| Release lead for 1.30, `local_cb47cea1-99f5-49a8-b8c8-bb6713f937f6`, branch `claude/release-lead-130-6b7a19` | Join compiled; Unity checks next. At most two editors |
| Motion lead `local_cd1fc153-95f3-49c2-84a6-9bb121f7a598` | READY, offline checks only: `claude/cool-goldwasser-ec5584` `aff7a224` (stances, punches, hit and lying poses). Ships on today's Lin after one Unity turn after 1.30; the new Lin follows later (her coat needs a `Cloth.cs` change). `13aea0ea` is not wanted: the owner dislikes that face. Left: daze off the floor, Lielle's victory pose, Celestia's defeat robe, `lielle 8` |
| Interface lead `local_fbccf8f7-f405-418a-9952-7915e0ea3220` | First: the summon screen after the owner's sample ("summon ui like this better", `D:/AnimeArt/HeroGacha/work/ui/summon-owner-2026-12-30/banner.png`). Done: five sample fixes and the enemy tiles on `claude/admiring-cannon-b15af6` `649ca7e9`, not seen in Unity, not for 1.30. The summon screen is written too (`d32e80a2`). Needs a Unity turn after 1.30; the UI writer's words and the "View hero" button are on that branch too (`2b855514`, `7156aca0`; do not take the writer's own `a7024b5c`) |
| VFX lead `local_9ae1229a-4a2f-499f-baf8-0cfcc2e244d1` | READY for a Unity turn after 1.30: `claude/reverent-edison-d1e9cf` `85b602e7` (soft swirls, crater style, Lielle's ultimate, angel effects; holds Fight's `7c82de61`). Turn list: top of `Teams/vfx.md` on that branch |
| Fight lead `local_6bbbcd39-8b08-49f0-b13b-bf7b19bed76a` | Repairs done on `claude/lucid-chatelet-20cec9` `1959bfac` (not seen in Unity); balance measurements running, READY when in |
| Model lead `local_88c3671c-d1d7-4ce1-a74d-2e5e3547ef73` | Lin's fringe and outfit, Lielle's rapier; Celestia and Evamor wait for their cards |
| Design lead (owner: "Start Design lead"), started 30 December, from `claude/design-lead-5-d3b089` | First: Lin's card redrawn in the other cards' line style (owner: "should match"; `D:/AnimeArt/HeroGacha/work/lin-style-owner-2026-12-30`), her face sheet, then Evamor's card, Celestia's with much less cloth; in Google Flow; not in 1.30 |
| Outline 1.4x (owner: "Use 1.4x"), branch `worktree-agent-a031b340bcd050975`, `54a2755e` | Sent to the Release lead: into 1.30 if not yet built, else the next one |
| House chore lead, `local_04f7e6cd-67c7-4980-b3ee-0ee7e3919f0a` (owner: "he handle workflow update, watcher bg job, task cleanup and stuff") | Rules, watcher, clean-up after each job (`clean.py --delete`), stale entries; then faster checks. Deletes temporary data and remakeable caches without asking (owner, 30 December: "let him decide and delete. no need to ask me") |

**Out:** 1.29 (build 35), `main`, APK and Windows zip on the Drive. Not tried on a phone or on Windows. The download server stays on.

## Branches and what waits

Before starting a lead: `Teams/confirmed/owner-preferences.md`, "Sessions" (release what is ready first, few short-lived leads, wishes in batches). Each team's note is `Teams/<team>.md` on its branch. No older lead can be reached.

| Team | Branch | In 1.30 | Left for later |
| --- | --- | --- | --- |
| Fight | `claude/fight-lead-5-cd9f04` (`7c82de61`, holds Interface and part of Motion) | Evamor's skills, wider field, balance repair | Effects for the angel's new skills (VFX) |
| Interface | `claude/interface-lead-5-dc7086` | The redone screens, through Fight's branch | |
| Design | `claude/design-lead-5-d3b089` | Art at `e7211b34` | Evamor's card, Celestia's cloth, six item pictures |
| Sound | `claude/sound-lead-5-cc7eeb` | `e4ccab97` | |
| VFX | `claude/vfx-lead-5-c2d9de`, `claude/vfx-soft-swirls` | Graphics levels `c71b7751` | Crater style, soft swirls, Lielle's ultimate, slam, markers |
| Motion | `claude/motion-lin` (never compiled) | Only with Lin's new body | Redesign of all motion, Lin first |
| Model | `claude/model-ready`; `claude/model-lead-5-df2c8d` must not ship whole | Faces, Lin's body, if they pass | Celestia's body, Evamor's bodies |
| UI writer | `claude/ui-writer-lead-5-a32025` | Patch lines `ddf910e6` | |
| Story | `claude/story-lead-5-166120` | | Four bosses, waiting for the owner |

## Story (the most important part of the game)

- **Canon:** the owner's words, `Design/story/OWNER.md`. The coordinator keeps this section current.
- **In the game:** the world legend, the hero stories, eight chapters.
- **Open:** chapter 1 (100 years ago, the first human awakens power) waits for the owner's own draft, and nobody writes it. The village night (50 years ago) is a middle chapter, and Lin's age after 50 years must be explained. The hidden twist is not written. The four final bosses (`Design/story/BOSSES.md` on the story branch). Plot holes: `Design/story/HOLES.md`.
- **Name:** Afterquiet, the coordinator's pick, open to a "no".

## Waiting for the owner

- The `nanobanana` picture tool has no key (`GEMINI_API_KEY` is not set). Not urgent: card art and face sheets are made in Google Flow (owner: "use google flow built in or cic").
- "Unquiet motion": the monsters or the plain grey body?
- A try of 1.29 on the phone, the new healing sound included.
- Story: the four bosses, and whether the Eldest and the Lantern Eater stay; who paid Lielle for Celestia's life; was the war that took Lin's family between the two kingdoms?
- The newer line about the heroes' ages for CLAUDE.md (`claude/elastic-antonelli-8d5ed8`).
- May `Assets/UnityChan` (142 MB, only on this PC) be deleted? May `C:\Users\hangu\.claude\old-chats-2026-12-28` (2.6 GB) be erased? Neither can be undone.

## Later, not started

- Nashira as a hero (`Design/MAGE.md` on the fight branch, `Design/story/MAGE.md` on the story branch).
- Soldiers (`claude/soldiers`): parked until the owner gives them a job. Nothing is deleted.
- Code clean-up (`claude/release-cleanup`): held back for a fault; whether it was mended is not checked.

## Limits and models

- **Standing yes:** commit, push, releases, closing old sessions.
- **The coordinator stays until the owner signs off**, however full its chat is (owner, 30 December). Rule changes also go to `E:\Project\agent-workflow` without asking (owner: "plz also update agent work flow as well").
- **Usage does not cut leads or workers by itself** (owner, 30 December: "rmove that rule ... I should decide it"). The House chore lead is taking the table out of `WORKING.md`.
- **Account:** Team plan, `.local/plan` says `100`. 60% of the week used on 30 December, 00:00; it resets 4 January, 06:00. The watch cannot read Claude's credit here, so the usage tool is read by hand.
- **Models:** Fight, Motion and Model leads on Opus 5.6 high; other leads Sonnet 5.6 medium. Strong: `claude-opus-5-6`. Middle: `claude-sonnet-5-6`. Light: not used. Codex on this PC: `gpt-6-luna` for small work with a clear check.

## Good to know

- Old folders under `.claude/worktrees/` hold work that is not on `main` (`agent-a282…`, `agent-ae2d…`, `beautiful-kapitsa`, `camera`, `celeste-model`, `relaxed-driscoll`, `words-7033e2`): do not remove them. `D:/AnimeArt/HeroGacha` and `E:/Project/HeroGacha-Build` have unsaved files too.
- Uncommitted files in the main folder are not ours to commit or throw away. `Assets/Moves/Lin Fast Run.fbx` lies there only.
- Up to three heavy jobs, 15 GB together: `WORKING.md`, "The computer". Pushing: `Teams/release.md`.
- Backup of the signing key, the address and `Assets/Moves`: `I:\My Drive\HeroGacha private`. New PC: `RECOVERY.md`. Download address and key: `E:\Secrets\HeroGacha`.
- The general rules, `E:\Project\agent-workflow` (public), are in step up to 3.12.
- Do not touch: the old cloudflared service, existing DNS records, ShinigaCim, the signing key.
- Next merge: write "Celestia" in prose in START.md and ASSETS.md; names in code stay `celeste`.
