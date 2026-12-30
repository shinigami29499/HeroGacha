# State of the work

Written by the main session only (the coordinator). Last change: 30 December 2026. How to pick up: [WORKING.md](WORKING.md), "Picking up after a stop". Done and stale jobs are removed from this page; the last long copy is `git show 01e3bc1a:STATE.md`.

## Tonight (31 December, owner asleep)

Owner: "at 98% weekly then start wrap up. otherwise exhaust credit. I go to sleep now. I allow bypass perms. U can do what u need". Every session: commit and push after each step; check the weekly limit (`get_usage`) between steps; at 98% commit, push, write what is left in your team note, and stop. 1.39 is released as soon as its finished parts pass, without waiting for late ones.

## For 1.39

- **Lin card** (owner, 31 December: "new lin art"): `D:/AnimeArt/HeroGacha/work/lin-owner-2026-12-31/card.webp`, with the Design lead.
- **Tansy and Suyin (the assassin):** `claude/fight-tansy` `36b8dffc` holds both and the story texts; not seen in Unity, stand-in bodies.
- **Lielle card:** the newest is `card-3.webp` (same folder; detailed lily rapier guard).
- **Reinhart model:** `claude/model-reinhart` `cf6811e0`, 6.5/6.5, stills only. **Story:** `claude/story-tansy` `d4b65b97`, the healer is Tansy.
- **New healer replaces Celestia** (owner, 31 December): `Teams/confirmed/new-healer.md`. Celestia's new model is not used. The owner: she takes Celestia's part in the story too (Story lead).
- **The assassin:** Fight `local_f93a92bb-bd1a-4042-aa51-c2cd9a727bcc`, Model `local_ed0e0ba6-a4a5-46cf-a82e-9770d76d11c9`.
- **Reinhart:** playable, `claude/fight-reinhart` `8e275f92` (on `fight-no-elements`), stand-in body, not seen in Unity. Drafts for UI writer and Story in `Teams/fight.md`.
- **Lielle, newer art again** (owner, 31 December: "lielle model and art update"): `D:/AnimeArt/HeroGacha/work/lielle-owner-2026-12-31/card-2.webp` and `sheet-2.webp` replace the earlier card and sheet; the model follows `sheet-2`.
- **Lielle's new card** (Design; owner, 31 December: "change lielle art style"): `D:/AnimeArt/HeroGacha/work/lielle-owner-2026-12-31/card.webp`.
- **Elements removed:** `claude/fight-no-elements` `67c166e5`, not seen in Unity (hero page, hero list and pre-fight page need a look). Before release, UI writer: Deep Study text (draft "+5% damage."), a patch line, element words out of `Design/WORDS.md`. Release: `START.md` still says "role and element on every hero".

## Next release (1.38; 1.37 build 43 is out, its leads are archived)

- **Celestia card:** ready, `claude/design-celestia-138` `b223aae6`. Her glad and worried faces still show the calm smile; Story checks "golden child" and "golden banner" against her new look.
- **New hero Reinhart, a Knight** (after 1.38): `Teams/confirmed/reinhart.md`.
- **New hero, an Assassin** (after Reinhart): `Teams/confirmed/new-assassin.md`.
- **Celestia's new model** (Model, after Lielle): `sheet.webp` in the same folder, staff included, 400 to 500 bones.
- **1.38 is out** and `origin/main` holds it (`a4e1e1e1`). Its leads are archived.
- **Free upgrades, no retune** (Fight lead 138; owner, 31 December): levels and stars cost nothing; chapter strengths stay as they are.
- **Lielle and Lin models:** both go into 1.38, `claude/model-lielle-sheet` (`65783157` 431 bones, `a5a1787d` 414 bones). Lin's hair is still separate locks: a later polish. After joining Lin's new moves, run `coat` again. Phone cost untested.
- **Lin's captured kicks and punches** (Motion): `claude/motion-capture` `360e98af`, ready to join. Not checked: a whole fight, a phone.
- **One hero of each in a team** (Fight): READY, `claude/fight-one-of-each` `61b9fd84`; 17 chapters are more than 18 points off their aim. Smaller areas: `2358e7c5`, local to Fight lead 138, being retuned.
- **Patch notes** (UI writer): 1.37 names nothing for the runs, cards, Lielle's ultimate or the mini bosses.
- **Isveig and Severine cards:** wait for the owner's drawings.
- **DLSS:** the terms ask for a notice to NVIDIA, which only the owner can send; not tried in a built game.

## Now

**Coordinator:** Claude session `64e47172-63ef-41f7-83d1-9d06a84fc8e8` (branch `claude/wonderful-jones-648e01`), since 30 December 21:00 ("continue"), from `orca eacae95c-6600-42bb-b00d-581118090b53`, which wrapped up. Running (owner: "work ur ass off"; four at once): Release `local_735c4d84-273d-4c49-ab0f-59de6f5304d3` (1.36), Design `local_6fda58cb-3705-4742-9c01-6a2558f20c24` (grade captain and demon), Motion `local_304d23bf-d107-4b2e-910f-b4d1e6b5aa08` (plainly different run), Interface `local_1d10fbb9-e322-4c48-a4a3-f5fb6bd2bd6a` (1.35 page faults). All Sonnet 5.6 medium; wrap at 80% of the 5 hours.

**Account:** Pro (owner: "This is pro account so use lead wisely"), `.local/plan` says `20`: one lead at a time unless there is real need, Sonnet 5.6, medium. Start of the day: 1% of 5 hours, 51% of the week used (resets Sunday 17:00).

**Account swap** (owner, 30 December: "On credit 5h at 80 plz swap to the other hand4 gst team prem account and allow bit more budge. Wrapup b4 if needed"): at 80% of the 5-hour limit (the watch floor of 20% left also covers the week), the leads wrap up; then `orca account select --agent claude --account system` (hand4, team) and a new coordinator chat is launched with "continue". There: a bit more budget, `.local/plan` says `100`, hard leads may run Opus 5.6 high.

**Next, in order:**
1. Release 1.36: `claude/lin-line` `575192c6` with `claude/motion-lively-3` `19a86a68` (where `Assets/Design/Hero.fbx` clashes, take `lin-line`'s); look at Lin in Unity before building, above all her eyes at fight size (hard to see in 1.35). Brief to start from: `D:/AnimeArt/HeroGacha/work/briefs/release-135-2026-12-30.md`.
2. Captain and Kiln Brute: Design grades `claude/model-captain-2` `d9adabd0` (`Design/models/`); Fight merges it into `claude/fight-captain` `f3664c89`, merges `main`, retunes for the brute's longer reach (1.28 m, was 1 m) and the wider halberd blade; a Story lead names the captain; the UI writer writes the texts; release.
3. Then: a run that differs plainly (Motion), bones to about 400 for the other heroes (Model; `ears_back()` also reaches Lielle, Nashira and Severine at their next rebuild, look at their jaws), the monsters of the worlds.
4. Interface: the home button on skill pages is 1 under the tap size, three page fades jump (both shipped in 1.35).

Credit at the wrap-up (Pro): 38% of the 5 hours and 68% of the week used; the week stood at 51% at the start of the day.

| Job | Where it stands |
| --- | --- |
| Normal attacks (owner: "Rewrk 1 passive of all hero. Make it a normal attack desc which add some effect") | **Out in 1.35.** Balance not seen in Unity |
| Weapons (owner, 30 December: "Fix some model with sword. Rapier, weapon is attack by their hand instead of using the wepon") and "Dueling weapon posture is very bad" | **Out in 1.35** |
| Liveliness (owner, 30 December: "Some char motion is too simple. Lack of liviness. Please treat this as triple a or fighting gsme like tekken expect but diff view"; then "Now u have to research and apply new motiom for me") | First layer and Lin's new poses **out in 1.35**. For 1.36: `claude/motion-lively-3` `19a86a68` (own idle and run per hero, own first-attack poses; plain for Severine, Eva, Celestia, small for Mor and Nashira). Not done: a plainly different run |
| Bones and faces (owner, 30 December: "the current model is okay but like lack bone, and face not detailed enough"; "match each or at leasst clossely around 400. Try to make the motion best as u can"; then "the bone change yet model image the same") | Lin's 390 bones **out in 1.35** (frame cost not measured). New look accepted by the Design lead (7/10, 7/10), `claude/lin-line` `575192c6`, seen in Blender only, for 1.36. The other heroes' bones after that |
| Mini boss and monster (owner, 30 December: "can u draft male art captain. this one u can decide. creat an model character forr it with skill but weaker than hero have class. like mino boss. also add demo foe monster as well"; "demo" read as demon) | Models `claude/model-captain-2` `d9adabd0` (not yet graded), kits `claude/fight-captain` `f3664c89` (chapters 8, 12, 15, 62, 64 and the playground; not seen in Unity) |
| Monsters of the worlds (owner's earlier wish: monsters and lore on different kingdoms and worlds) | Lore written and in the game (102 chapters, ten worlds). `Design/story/BESTIARY.md`: beasts, spirits, demons, embodiments not built, stand-ins fight. Queued: Design, then Model, then Fight, after the captain and demon |
| Lin's sleeve and coat flaps, the bigger wolf (owner: "The woft model look slim and weak") | **Out in 1.35** |

**Out:** 1.35 (build 41), `origin/main` `091c2c94`, APK and Windows zip on the Drive (`HeroGacha/Latest`); small update from 1.34 is 8.7 MB. Not tried: a phone, the Windows self-update, balance in Unity (`Teams/release.md`). The main folder is pulled up to it.

## Next

Waiting: the owner tries 1.35. Eva and Mor's base bodies wait for the owner's new art, Celestia for the owner's new card. Open question: are the T-pose sheets still the owner's (none started until answered)?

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
