# State of the work

Written by the main session only (the coordinator). Last change: 28 December 2026, about 20:15, picked up in Claude. **At work: the fight lead.** How to pick up: [WORKING.md](WORKING.md), "Picking up after a stop".

## Next step

The owner, 28 December: "start wraping up for claude session. delete all un use claude session", then "some left but keep it for tmr session. now wrap all update, and close so we work on claude". Read as: tomorrow's work starts in Claude, maybe without Orca; these notes and the team notes are enough to go on from "continue".

1. **1.21 (build 21) is out** (no chevrons, shorter help book, the UI writer's new texts, hero stories and Celestia's heal from before; not tried on a phone). `main` `50c55492`; all notes branches are joined except design's.
2. **Cards:** shown last: `D:\AnimeArt\HeroGacha\work\card-style\three-cards-3.jpg` (`claude/design-lead-2` `722822d3`, wrapped, not pushed, not on `main`). Celestia looks up, but in the main session's view her new face looks flat and pasted on; if the owner agrees, redo her head with the whole upper body, not the face alone.
3. **Celestia's own body and new light:** one Unity turn of about an hour, never run yet. `Teams/fight.md` on `claude/fight-lead-2` says how. Branches `claude/celestia-body` and `claude/body-and-light` exist only on this PC: keep them.
4. **The owner's picks** below.

1.20 made Third Light only heal; 1.19 brought the hero stories. None of 1.6 to 1.21 was tried on a phone by us; the owner has run the game and fetched an update on theirs.

## Waiting for the owner

- **Cards:** yes or no to Celestia in `three-cards-3.jpg`. Lin's pose is the one the owner picked, zoomed to the common scale; Lielle is approved.
- **5:7 screens** (`D:\AnimeArt\HeroGacha\interface\pictures\card-5x7-screens.png`): hero page A (recommended) or B; fight faces head and shoulders (recommended) or whole card.
- **Playground** (`playground-common-choices.png`, same folder): A (recommended), B or C; and should Idle, Heavy hit, Shot, Drag, Burn, Poison, Lightning, Low health, Threat stay?
- **Pause menu** (`pause-menu-choices.png`): A (recommended), B or C.
- **Lielle:** two basic attacks, skill, ultimate, two passives, what water does, movement, anything on reactions and look. Never guessed.
- **Story:** five plot holes (`Design/story/HOLES.md`). And did "tell love, story, god of creation" mean: write a love story of the gods now, or keep telling the legend with love?
- **Celestia:** should she attack when nobody is hurt? Smaller effects: the look only, or her reach too?
- **Older:** sound yes or no (free sounds need the yes to download); should Lin's ultimate lose its crater too; the knight's block and design, attacks of the knight and the draft heroes; pinch on a real phone.
- **Old chat histories:** 75 chats (2.6 GB) were moved, not erased, to `C:\Users\hangu\.claude\old-chats-2026-12-28`. Erase that folder only after the owner says they are fine losing them for good; a plain "yes" was not taken as that.

## Sessions

- **Coordinator** (the main session): this Claude session, `local_185ab84c-8d69-403f-807b-77fc9a211ecd`. The owner, 28 December: "Create 1 coordinator: then continue", then "sry . u are the cooridiantor". Its name: "Claude: Hero Gacha" (owner: "Rename: Claude: Game name").
- **Fight lead:** "Claude: Hero Gacha · Fight lead", `local_f7fcbbfb-7911-4f4e-953b-feddba4bcc00`, Opus 5.6 high, running the Unity turn of "Next step" 3. Films come to the coordinator, who shows the owner; nothing ships before that.
- The owner, 28 December: "also next time I dont want orca to create session all overthe place like that. at least group them up in 1 workspace". Rule in WORKING.md, "In Orca". The caveman plugin is off for the whole project so that one workspace serves the writers too (told to the owner, no objection).
- Kept for tomorrow, all wrapped up: main `7f390958`, release `9143f8c0`, interface `b41847e2`, design `45518e5c`, fight `89cba57f`, story `e5c12b98`, UI writer `854a1fdf` (Orca ids). Reopen one by message, or start a fresh one from its team note.
- The Orca project is named "Orca - HeroGacha". The Claude app takes its group name from the folder and has no rename that we found.

## Permissions and limits

- **Standing yes:** commit, push, closing old sessions, releases (owner, 28 December). Decide obvious things; name them.
- **Limits:** plan `100` (Team Premium): up to 3 workers and 3 leads at work at once (`WORKING.md`, "Account and usage").

## Models now

Tiers: [WORKING.md](WORKING.md), "Agent budget". Checked 28 December 2026, account **Team Premium** (take the Max column). Fight lead Opus 5.6 high, other leads and main Sonnet 5.6 high.

| Tool | Strong | Middle | Light |
| --- | --- | --- | --- |
| Claude Code | Opus 5.6 (`claude-opus-5-6`) | Sonnet 5.6 (`claude-sonnet-5-6`) | not used: the owner wants children on 5.6 |
| Codex on this PC | none in its list | none in its list | `gpt-6-luna` (effort medium): small work with a clear check |

## Teams

| Team | Branch | Where it stands |
| --- | --- | --- |
| Design | `claude/design-lead-2` | cards (above); then Celestia's sleeve and staff physics; card videos on hold |
| Fight | `claude/fight-lead-2` | Celestia's body, holy beam, Lin's soft fire: written, not run |
| Interface | `claude/interface-lead-2` | layout and code only; three drawings wait for picks |
| UI writer | `claude/ui-writer` (joined) | owns every interface word and patch note; texts out in 1.21 (`Teams/words.md`) |
| Story | `claude/story-lead` | story written; waits for the plot-hole answers |
| Release | `claude/release-lead-2` | 1.21 out; Unity closed |

Team notes are `Teams/<team>.md`, newest on the team's branch. Orca workspaces of the leads: `C:/Users/hangu/orca/workspaces/HeroGacha/`.

## Open wishes, in the owner's words

- Cards: "I want above art style. Model portion, etc , new ratio as ground rule" (`rapier\draft\rapier2-hush-24.png`, 5:7, simple ground in the hero's theme colour). "All portion for diff char should have same ratio with card so no one feel stand out". "If need to wait. Then use flow, otherwise use pc then refine it". "Advice creating new project then refine as we go": Flow project https://flow.google.com/project/2f4ce340-0452-4911-a9e9-bd138ccdef12 , 250 credits, keep above 190. The 2K download fails; screen-size copies carry Flow's sparkle mark.
- "Celestia vfx need rebuild to match current vfx style. Refer the dragon / From now the dragon is a perfect design"; "Reduce aoe of celestia vfx"; "No need a flower on projectile impact"; "Need better holy beam when doing 3rd lightf".
- "Some fire effect of lin is too sharp. Fire hand and step. Fire should be soft, like that dragon vfx" (to the design lead; the fight lead has it).
- "The physic on her sleeve and staf still bad. Do some resarch, throe in game for now. Refind after rseach".
- Playground: "For demo session. A blank model or base model can be use for common stuff that the same for all. So the ui dont get stacked"; "Also no need the once and over row / Those under pos ui is also unacceptablr / Button do not have to be round / And no chevron plz. Like never".
- "Also since card hsve ratio 5:7 now the ui might need lil redesign".
- "Need better menu" (pause menu, `D:\AnimeArt\HeroGacha\work\ui\pause-menu-2026-12-28.jpg`).
- Story: a plot twist the owner has in mind is **not to be written** until they say so: `D:\AnimeArt\HeroGacha\work\briefs\story-hidden-twist.md`. "A story teller should correct me for plot hole yeah. We gonna cook sth". Canon: `Design/story/OWNER.md`.
- New hero Lielle: "Personality, cunning, always smile but have dark personality, betrayal. Water type", assassin, one rapier; "this does not block u from putting it ingame".
- "Create new animated video for 2 animated card hero" with one common rule of motion and some wow effect: on hold until the still cards are good.

## For the notes at the next merge

- START.md and ASSETS.md: write "Celestia" in prose; code, file and folder names stay `celeste`. Older items of this list, not checked: `git show 1f6f72f7:STATE.md`, "For the notes at the next merge".
- `Assets/Moves/Lin Fast Run.fbx` (Mixamo) lies in the main folder only, never in Git.

## Good to know

- Seven old folders under `.claude/worktrees/` hold work that is not on `main` (`agent-a282…`, `agent-ae2d…`, `beautiful-kapitsa`, `camera`, `celeste-model`, `relaxed-driscoll`, `words-7033e2`): do not remove them. `D:/AnimeArt/HeroGacha` and `E:/Project/HeroGacha-Build` have unsaved files too.
- Uncommitted in the main folder and not ours to commit or throw away: `Fight.unity`, `Arena.asset`, `ProjectSettings`, `Packages`, `Assets/_Recovery*`, `CLAUDE_GLOBAL.md`.
- Heavy jobs take turns by the lock `D:/AnimeArt/HeroGacha/work/heavy.lock`.
- The general form of the working rules: `E:\Project\agent-workflow`, public, version 2.0 (`ce554a7`).
- Backup of the signing key, the address and `Assets/Moves`: `I:\My Drive\HeroGacha private`. A new PC: `RECOVERY.md`. Download address and key lie in `E:\Secrets\HeroGacha`.
- Do not touch: the old cloudflared service of this PC, existing DNS records, ShinigaCim, the signing key.
