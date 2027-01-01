# AI workflow change log

What changed in the way AI sessions work in this project: `WORKING.md`, `CLAUDE.md`, `AGENTS.md`, skills, hooks, `Teams/`.
How to write an entry: `WORKING.md`, "Change logs". After a pull, the next prompt shows new entries to the session.

Show the entries again: delete `.local/workflow-version`.

## Entries (newest first)

### 9.0 · 2027-01-02 · Unity checks do not require a live owner demo

A major change: Unity editor turns no longer require the owner to watch live.

- **Before:** an assigned Unity turn had to show the scene live to the owner; automated checks only supplemented it.
- **After:** use the Unity editor for selected checks; a live owner-visible demo or review is not required. Unity turn and lock rules stay.
- **Why:** the owner asked to remove the Unity demo gate and use the editor normally.
- **Read:** `Teams/rules/testing.md`, "Blender work visibility".
- **On the next request:** run selected Unity checks without waiting for an owner-visible review.
- **Ask first:** nothing.

### 8.0 · 2027-01-02 · Install missing free tools and continue

A major change: required tooling no longer blocks a task when it can be installed for free.

- **Before:** a task stopped when the required MCP or tool was unavailable.
- **After:** install and configure missing free tooling, then continue; record the installation. Paid tools or services and sign-ins still need the owner's approval.
- **Why:** the owner: "when attempt to do task guide by workflow but missing mcp ... Plz go ahead and install missing mcp or missing stuff needed for the job".
- **Read:** `WORKING.md`, "One process for every tool"; `Teams/rules/setup.md`, "Agent budget".
- **On the next request:** install required free tools that are missing, then proceed.
- **Ask first:** paid tools or services and sign-ins.

### 7.7 · 2027-01-02 · 3D modeling requires Claude or Blender MCP

- **Before:** no shared gate checked whether the session could carry out modeling work.
- **After:** modeling proceeds only with a Claude model or working Blender MCP access; otherwise the session stops modeling and records the blocker.
- **Why:** the owner: "If model is not claude nor can use blender mcp then do not attempt to do modeling task".
- **Read:** `WORKING.md`, "One process for every tool"; `Teams/rules/setup.md`, "Agent budget".
- **On the next request:** check the model or Blender MCP access before modeling.
- **Ask first:** nothing.

### 7.6 · 2027-01-01 · The proportion standard holds body features only; one face for men and women

- **Before:** the standard also set collision sizes and a camera angle, and gave men a narrower jaw only in words.
- **After:** collision, capsule and camera lines are gone. Men and women share head and face size; only the jaw and chin may differ, by 1 unit at most.
- **Why:** the owner: "some of my instruction was ai generated ... only focus on those that specify model body feature" and "male face and female should look with same size".
- **Read:** `Design/MODEL_RULES.md`, "Proportion standard" and "Faces".
- **On the next request:** build the male base from the female head and face; drop footprint checks.
- **Ask first:** nothing new.

### 7.5 · 2027-01-01 · The proportion standard's five points are settled

- **Before:** torso 42 and 48, male capsule radius 25, a camera of 50 degrees, and the scope open.
- **After:** neck 8, torso 49 (female) and 52 (male), male radius 22.5, camera and fight spacing unchanged; every human-like model is rebuilt, heroes and enemies.
- **Why:** the owner: "U decide what best" and "We rebuild all human like model include hero and enemy".
- **Read:** `Design/MODEL_RULES.md`, "Proportion standard".
- **On the next request:** use the new torso numbers, also in a base already being built.
- **Ask first:** nothing new.

### 7.4 · 2027-01-01 · One proportion standard for all combat models

- **Before:** body proportions came from each hero's own sheet.
- **After:** every combat model has the owner's fixed proportions; the sheet gives only features, outfit, hair and face. The models there are will be rebuilt.
- **Why:** the owner sent the standard: "Please document this as project standard. Make plan to re model all current comat model."
- **Read:** `Design/MODEL_RULES.md`, "Proportion standard"; `Design/MODEL_REMODEL_PLAN.md`.
- **On the next request:** build and check models against the standard; do not build a new one to the old proportions.
- **Ask first:** the five open points in the standard are the owner's.

### 7.3 · 2027-01-01 · One shared scale for the interface

- **Before:** screens set their own text, icon and button sizes.
- **After:** all sizes, the font and colours come from one shared place, described in `Design/UI.md` (written by the Interface lead).
- **Why:** the owner: "add rule for project global font. ui icon size, button size ... improve ui consistency".
- **Read:** `CLAUDE.md`, "One interface scale".
- **On the next request:** take sizes from the shared place.
- **Ask first:** nothing new.

### 7.2 · 2027-01-01 · Backgrounds come from the ComfyUI flow; a lead for 3D scenery

- **Before:** no fixed way to make backgrounds; the battle scenery had no lead of its own.
- **After:** story backgrounds, theme art, menu backgrounds and battle grounds are always made with the ComfyUI flow and really run; 2D is the Design lead's, 3D scenery an Environment lead's.
- **Why:** the owner: "add rule for background, game ground, menu art generation to use comfyUI flow just now built always" and "model background need another lead".
- **Read:** `CLAUDE.md`, "Background art"; `Design/BACKGROUNDS.md`.
- **On the next request:** use the flow for any background.
- **Ask first:** downloads and paid plans, as before.

### 7.1 · 2026-12-31 · Test only what is complex; a test list and a bug list

- **Before:** checks were picked by what a change touches, and old behaviour was looked at again.
- **After:** no test for easy cases or for what already worked; tests only for complex work, listed in `Teams/test-list.md`; bugs found after a release go into `Teams/bugs.md`.
- **Why:** the owner: "don't test easy case. don't test for degrade. keep test only for complex stuff".
- **Read:** `Teams/rules/testing.md`, "Test only what is complex".
- **On the next request:** a release lead reads it before testing.
- **Ask first:** nothing.

### 7.0 · 2026-12-30 · A release ends its leads

A major number: leads are no longer kept into the next release.

- **Before:** leads stayed until retired or idle for long.
- **After:** after every release the next release's plans go into `STATE.md`, the leads of that phase are archived without asking, and temporary files are cleared.
- **Why:** the owner: "when a release is done all lead of that phase then archived. don't ask".
- **Read:** `WORKING.md`, "After a release".
- **On the next request:** nothing.
- **Ask first:** nothing.

### 6.2 · 2026-12-30 · One worker for each lead on the small plan

- **Before:** on the smallest plan, one worker at a time over all teams.
- **After:** up to one worker for each lead at work.
- **Why:** the owner: "Allow upto 1 worker per lead".
- **Read:** `Teams/rules/coordinator.md`, "Account and usage".
- **On the next request:** nothing.
- **Ask first:** nothing.

### 6.1 · 2026-12-30 · The credit watch follows the 5-hour limit

- **Before:** the watch warned on whichever of the 5-hour and weekly limits was fuller.
- **After:** `watch.py --limit 5h|week|both`; this project starts it with `5h`, so the week is not watched.
- **Why:** the owner: "I want credit watch to wacth 5h instead of weak".
- **Read:** `Teams/rules/coordinator.md`, "Account and usage".
- **On the next request:** a coordinator restarts its watch with `--limit 5h`.
- **Ask first:** nothing.

### 6.0 · 2026-12-30 · Three checks before a release; faster and cheaper work

A major number: testing before a release is cut to three checks.

- **Before:** teams' Unity checks, page and `touch` runs and the release lead's own steps all stood before a release; `WORKING.md` was 54 KB, read by every session; waiting for memory, joining branches and keeping a lead's files were done by hand.
- **After:** only build with one fight, old saves, and the update download hold a release; every other check runs after it. `WORKING.md` is half as long, the rest is in `Teams/rules/`. Scripts: `Tools/three.sh`, `.claude/scripts/heavy.py`, `join.sh`, `retire.py`. New part "Fast and cheap". Model rows for Gameplay, Code clean-up, Gamer review and House chore.
- **Why:** the owner: "do it" (three checks); "speed up all processs".
- **Read:** `WORKING.md` "Fast and cheap"; `Teams/rules/testing.md` "Before a release".
- **On the next request:** merge `main`; give your team note a `Now` part.
- **Ask first:** nothing.

### 5.0 · 2026-12-30 · Teams close the Unity editor they started

A major number: "Unity stays open" is reversed.

- **Before:** no team quit or restarted a Unity editor.
- **After:** a team closes the editor it started when its job is done; one the owner opened, or one another job uses, is left alone.
- **Why:** the owner: "Yes, close them".
- **Read:** `WORKING.md` "Testing"; `Teams/release.md`.
- **On the next request:** close an editor of yours that no job needs.
- **Ask first:** closing the owner's editor.

### 4.0 · 2026-12-30 · The owner decides how many work at once; the House chore lead

A major number: the table that cut workers and leads by usage is removed.

- **Before:** over 60% of a limit half the workers and leads, over 85% nothing new; the coordinator handed over at a half-full context; the Improvement lead had disk, scripts, checks and rule drafts.
- **After:** usage alone cuts nothing, the owner decides; the coordinator stays until the owner signs off; rule changes go to the public copy without asking; the Improvement lead is now the House chore lead (also the watch, clearing up and stale entries) and may delete temporary data; `clean.py` also takes old browser leftovers and random-id `.tmp` files from the temp folder.
- **Why:** the owner: "rmove that rule ... I should decide it", "a coordinator stay with me until I sign off", "when update ur rule. plz also update agent work flow as well", "maybe rename him house chore", "let him decide and delete. no need to ask me".
- **Read:** `WORKING.md` "Account and usage", "One task per session", "The general rules repository", "The computer".
- **On the next request:** nothing.
- **Ask first:** nothing new.

### 3.14 · 2026-12-30 · An Improvement lead, and a safer cleanup script

- **Before:** the coordinator did the housekeeping itself; `clean.py` followed folder links and took temp folders of every project on the PC.
- **After:** an Improvement lead looks after how the project is worked on. `clean.py` follows no link, takes only this project's temp folders, and keeps builds, hand-written files and the cache of a project Unity has open.
- **Why:** the owner: "Can u assign a project improvement lead . I don't want u to fall too much to this matter".
- **Read:** `WORKING.md` "Teams" and "The computer".
- **On the next request:** nothing.
- **Ask first:** nothing.

### 3.13 · 2026-12-30 · The coordinator clears up after each finished job

- **Before:** test output, caches and temp folders piled up until the drives were nearly full.
- **After:** after each finished job the coordinator runs `.claude/scripts/clean.py` (report first, then `--delete`).
- **Why:** the owner: "I want it auto delete and u supervise every task done. then u decide what to remove".
- **Read:** `WORKING.md` "The computer".
- **On the next request:** nothing.
- **Ask first:** deleting anything the script does not list.

### 3.12 · 2026-12-30 · Up to three heavy jobs at once

- **Before:** one heavy job at a time over all teams; three Unity editors were allowed beside that rule.
- **After:** up to three heavy jobs together (editors, Blender, renders, builds), at most 15 GB of memory, a lock folder for each; free memory still decides.
- **Why:** the owner: "allow up to 3 . count same with heavy job", "I will allow upt o 15gb".
- **Read:** `WORKING.md` "The computer".
- **On the next request:** nothing.
- **Ask first:** nothing.

### 3.11 · 2026-12-30 · One task per session, then hand over

- **Before:** a session could plan, build and go on into the next task; an error could be tried again and again.
- **After:** one task and one delivered commit per session; big work is planned first and built by a fresh one; noisy work goes to subagents; stop and hand over at a finished plan, a context 40 to 50% full, or the same error twice. The task's log is the plan and the handoff. Exceptions: the coordinator is not held to one task, and known failures are no strike.
- **Why:** the owner: "update workflow", with rules against context rot.
- **Read:** `WORKING.md` "One task per session".
- **On the next request:** nothing.
- **Ask first:** nothing.

### 3.10 · 2026-12-30 · Done and stale jobs leave STATE.md

- **Before:** "finished things leave it" was one clause, and STATE.md grew to over 400 lines.
- **After:** a done or stale job is removed in the same turn, like a worker's log. What stays true is moved first.
- **Why:** the owner: "done stale job in state should be remove. just like how we remove worker log".
- **Read:** `WORKING.md` "Write it down as you go".
- **On the next request:** nothing.
- **Ask first:** nothing.

### 3.9 · 2026-12-29 · No owner lock on the rules

- **Before:** a hook ran before every file edit and the rules could be locked to one person. The hook command failed under Copilot on Windows, so every edit there was denied.
- **After:** no edit hook and no owner lock.
- **Why:** the owner: "remove the blocking logic as well as the block hook".
- **Read:** `.claude/SKILL_RULES.md`.
- **On the next request:** nothing.
- **Ask first:** nothing.

### 3.8 · 2026-12-29 · The owner's preferences are in the project, for any tool

- **Before:** what the owner likes was partly kept only in Claude's own memory.
- **After:** `Teams/confirmed/owner-preferences.md` holds it, and picking up reads it. The watch also starts under Copilot (memory only).
- **Why:** the owner: "if I ask copilot to continue now from blank . do they know what to do".
- **Read:** that file; `WORKING.md` "Picking up after a stop".
- **On the next request:** read it once.
- **Ask first:** nothing.

### 3.7 · 2026-12-29 · One silent watch for any tool

- **Before:** two watchers that lived only as long as the chat's background command, and read only Claude's limits.
- **After:** one hidden program, `.claude/scripts/watch.py`, started by "continue" in any tool; it reads Claude's or Codex's limits and the free memory, and warns with a silent notification.
- **Why:** the owner: "i want a silent watch even use claude, codex, orca will run when I continue".
- **Read:** `WORKING.md` "Account and usage", "Picking up after a stop".
- **On the next request:** a coordinator runs `watch.py start`.
- **Ask first:** nothing.

### 3.6 · 2026-12-29 · "continue" starts the two watchers

- **Before:** the watchers for credit and memory were described, but picking up did not start them.
- **After:** every coordinator starts both when it takes the seat.
- **Why:** the owner: "i mean watch for ram": it is to be watching, not only written down.
- **Read:** `WORKING.md` "Picking up after a stop".
- **On the next request:** a coordinator with no watcher running starts both.
- **Ask first:** nothing.

### 3.5 · 2026-12-29 · A script watches the free memory

- **Before:** memory was looked at by hand, before a release or after something had gone wrong.
- **After:** `.claude/scripts/ram-watch.py` waits in the background and wakes the coordinator when memory gets low.
- **Why:** the owner: "can u add 1 for ram watcher?".
- **Read:** `WORKING.md` "In Orca".
- **On the next request:** nothing.
- **Ask first:** nothing.

### 3.4 · 2026-12-29 · The limits are watched by a script, free

- **Before:** the coordinator was to look at the limits every half hour, and each look cost credit.
- **After:** `.claude/scripts/credit-watch.py` waits in the background and wakes it only when the floor is reached.
- **Why:** the owner: "is the watch cost credit?".
- **Read:** `WORKING.md` "Account and usage".
- **On the next request:** nothing.
- **Ask first:** nothing.

### 3.3 · 2026-12-29 · Hand over before the credit runs out

- **Before:** over 85% used, nothing new was started; nobody saved and stopped in time on purpose.
- **After:** the coordinator reads the limits, keeps a reserve for saving everything, and starts "wrap up" by itself when what is left gets close to it.
- **Why:** the owner: "add rule to start handoff if remining credit is critical. est base on task and account left over".
- **Read:** `WORKING.md` "Account and usage".
- **On the next request:** nothing.
- **Ask first:** nothing.

### 3.2 · 2026-12-29 · "continue" and "wrap up"; names are tool, game, role

- **Before:** "continue" made a chat the main session only as its first message; session names ended with the tool.
- **After:** "continue" in any chat not briefed as lead or worker makes it the coordinator and starts the whole circuit; "wrap up" saves everything for a switch. Names are `Orca - HeroGacha - <role>`, `Claude - HeroGacha - <role>`.
- **Why:** the owner: "define continue func ... instead of me need to tell every time. include re-assig current chat into cooridnta"; "change rule on naming -> orca - gamename - role".
- **Read:** `WORKING.md` "Picking up after a stop", "Session names".
- **On the next request:** rename your session.
- **Ask first:** nothing.

### 3.1 · 2026-12-28 · Session names end with the tool; the story comes first

- **Before:** Orca sessions started with `Orca · `; no rule for other tools; the story had no place of its own in the state note.
- **After:** every session name ends with the tool (`… · Claude`, `… · Orca`); the coordinator keeps a "Story" section in `STATE.md`.
- **Why:** the owner: "add rule to add sufix to the session base on what using"; "plz keep track of story as this is most importance".
- **Read:** `WORKING.md` "Session names"; `CLAUDE.md`, the story rule.
- **On the next request:** end your session's name with your tool.
- **Ask first:** nothing.

### 3.0 · 2026-12-28 · The coordinator hands out the work without asking

A major number: two rules are reversed (one session when picking up; asking about taste that needs a look).

- **Before:** picking up started at most one lead; open picks waited for the owner.
- **After:** the main session, called the coordinator, gives every open job that does not wait for the owner to its lead, up to the plan's limit; a pick with a recommendation is taken and shown; only money, sign-in, downloads, deletion, messages, a new class and the owner's story wait. From the general rules 2.1: a new account is asked for its plan again.
- **Why:** the owner: "tell them to do their job. instead of asking me. u r the coordinator".
- **Read:** `WORKING.md` "Main session (the coordinator)", "Starting sessions", "Account and usage".
- **On the next request:** merge `main` into your branch first; do not stop for a question of taste.
- **Ask first:** only what the list above names.

### 2.0 · 2026-12-28 · Short prompts, contractor, parallel work, sizing by plan, change logs

- **Before:** the main session did no work however small; two workers for each team; a usage limit was no reason to do less; no log of rule changes.
- **After:** small work stays in the main session; a separate task while it is busy goes to a contractor; shared parts first, then units in parallel, then the lead joins them; on this plan up to 3 workers and up to 3 leads at work at once, half from 60% used, nothing new over 85%; no invented game rules; a second check for costly work; confirmed decisions in `Teams/confirmed/`; this log, a sync hook and `GUIDE.md`.
- **Why:** the owner's version 2.0 of the general flow.
- **Read:** `WORKING.md` "When to use what", "Starting sessions", "Account and usage".
- **On the next request:** merge `main` into your branch first.
- **Ask first:** nothing.
