# How we work together

The owner on 26 December 2026: work as ShinigaCim does. "u the orchestrator. any sub task please create child flow. child flow then do work and report back, then u delete it." On 28 December 2026 the owner gave version 2.0 of the general flow: "Update to current project". For people: [GUIDE.md](GUIDE.md).

**Order of authority:** the owner's words, then [CLAUDE.md](CLAUDE.md), then the project's own skills and procedures, then this file. Where this file and a skill disagree, follow the skill and report it. Never edit a skill to make it fit this file.

**Read only what your task needs** (rules 6.0). This page is for every session. The rest, same weight: [coordinator](Teams/rules/coordinator.md) for the coordinator: handing out work, starting and naming sessions, usage, Orca, "continue" and "wrap up"; [setup](Teams/rules/setup.md) for whoever starts a session or changes a rule: models and effort, change logs, the public copy; [testing](Teams/rules/testing.md) for whoever tests, releases or closes work: the three checks, what runs after a release, shipping.

## When to use what

| Situation | Use |
| --- | --- |
| A question, a review, one small edit | Do it. No team, no worker |
| One unit that finishes in one session | The area's lead. A note if it may stop |
| Several units, several agents, or work over more than a session | Leads, workers and notes |
| "continue" (in any chat), a new account, after a stop; "wrap up" | "Picking up after a stop" |

The owner does not have to name a team or a skill: the session chooses from what they ask. "do A and B match?", "is it ready?" and "does the code match the design?" are read only; "recheck" redoes the failed points only; "we decided: ..." goes to `Teams/confirmed/`. With no target named, take it from the open wishes in STATE.md, then the conversation, and say which was taken. Nothing fits or several do: one question.

## Main session (the coordinator): it directs and divides the work

In [Teams/rules/coordinator.md](Teams/rules/coordinator.md).

## Teams

Since 27 December 2026 (owner, after the design lead worked well: "re organzied our agent"). The main session gives each wish to one lead; the lead gets it done and reports one READY for the whole wish.

Three levels since 28 December 2026 (owner's order, "Change the agent org chart only"):

```
Main session (persistent)
  Team leads (persistent, one for each real area, as few as possible)
    Workers (temporary subagents, one task each)
```

Questions go up one level at a time: worker, lead, main session, owner. The owner is asked only about things that cannot be undone, a change of scope, or an unclear need of the game.

| Lead | Area | Usual workers |
| --- | --- | --- |
| Design team lead | card art, character design, model sheets, skill pictures, moving cards, Google Flow; judges the look of everything, models and motion too | one for each character and kind of art; the one who did not make it tests it |
| Fight team lead | rules, skills, damage, stats, classes, targeting, enemy behaviour, balance, camera, saved progress and the systems behind the screens, their checks; sets **when** a blow counts | rules; systems; each tests the other's work |
| Model lead | 3D bodies: shape, face, hair, clothes, skeleton, weights, weapons that are solid, export into Unity; built from the design lead's drawings (owner, 29 December 2026: "Yes, split it") | one for each body |
| Motion lead | how every body in the fight moves: stance, walk and run, turning, blows, block, dodge, being hit, falling; hands on weapons; hair, robe and cape; the code and checks of it (owner, 29 December 2026: "Yes, start one"). Builds each move to the moment the fight lead sets, and never changes that moment, a reach or a number | one for each hero |
| VFX lead | how every effect looks and is built: fire, smoke, light, beam, crater, ground marks, hit marks; their code, shaders and checks (owner, 28 December 2026). The design lead judges the look | one for each effect |
| Gamer review lead | judges what a player sees, as a player with the owner's taste: grades, faults, what goes back; makes nothing (owner, 30 December 2026: "I want a gamer to review stuff"; `Teams/confirmed/gamer-review.md`) | one for each thing to review |
| Interface team lead | layout, screen code and drawings of menus, pages and the blocks in the fight; no player text | pages; each tests the other's work |
| UI writer lead | every interface word a player reads: skill texts, tooltips, help, menus, patch notes, `Design/WORDS.md`; studies how good games write | none usually |
| Sound lead | sound effects, sounds of the surroundings, the soundtrack, how they are mixed and played, the code and checks of it; studies how good games do it, `Design/sound/` (owner, 29 December 2026: "maybe I need a sfx department for it. Create, invest let them go learn how to do sfx, soundtrack and stuff") | one for each kind of sound |
| Story team lead | world, story, names and lore; reads classic fiction, fantasy and myths, writes in our own words (`Design/story/`); the owner's story is the canon; no game code, no game rules | none usually |
| House chore lead | how the project is worked on: rule changes, the watch, clearing up after jobs, stale entries, disk and memory, `.claude/scripts`, speed and cost of checks (owner, 30 December 2026: "clean up job put to improvement lead . maybe rename him house chore. he handle workflow update, watcher bg job, task cleanup and stuff"); no game code, art or story | none usually |
| Release lead | joins the teams' tested work, checks that it runs together, pushes, `START.md` and `ASSETS.md`, builds, download server, tunnel, updates; works alone | none |

A lead:
- **Takes the responsibility** (owner: "team lead need to take more responsible. don't ask my perms for obvious stuff anymore. like no need to ask me to create a member for their task"). Anything obvious or easy to undo is decided and done: members, splitting, order of work, file and name choices, tests, joining, releases. Only these go to the owner: money, signing in, downloading or installing, deleting for good, messages to people, a new class and the owner's story.
- **Writes the core and hard code itself** (art lead: the hard art), and hands out only what is worth it: a task that stands alone, is clearly defined and repays the context, coordination and review it costs (owner, 28 December 2026; replaces "the lead writes no code" of 27 December).
- **A worker is a temporary subagent** of the lead, started for one task, gone after it: never a session of its own. The lead starts it with the Agent tool in its own worktree (`isolation: "worktree"`), with the model and effort of "Agent budget". It never asks the owner whether to (the owner's standing yes).
- **Each brief states** the goal, the context needed, the files it may change, the name of its log and what "done" means. No two workers write the same file.
- **A worker returns** the files it changed, the real test results and what blocks it. It does not speak to the owner and starts no agents. The lead checks all of it before taking it over.
- Owns the quality of the team: reads every diff, joins the workers' branches into its own, compiles outside Unity, and reports READY to the main session: one branch, one commit.
- **Parallel is the default.** First the lead builds what the units share (interfaces, contracts, registrations, shared files); then every unit that shares no file runs at the same time, up to the limit; last it joins them and checks that they fit: names, inputs, outputs, errors, links.
- **Never invents a requirement or a game rule.** A gap or a contradiction is reported.
- Settles files and names with the other leads directly. A wish that touches two teams has one lead in charge; the main session says who.
- Stands under the main session in the list. The app cannot move a session under another one: a lead that stands in the wrong place hands its work over and is retired.
- A worker ends with its task. The next task gets a new worker.
- Does not stop for a question of taste: it takes the most likely reading, names it in READY, and sends the picture or film with it.

Children decide open points themselves and go on ("predict and go"). The owner on 28 December 2026: "not ask for obvious and to do when confident that it suit my style best, for now I dont want to baby sit too much". So: confident means do it and name the decision in READY; unsure means take what is nearest to their words, easy to change. Still asked, once and with a recommendation, while other work goes on: money, signing in, downloads and installs, deleting for good, messages to people, a new class and the owner's story. They may look things up on the web with Claude in Chrome.

Only the release lead merges game code into `main` and pushes. The Unity window is used in turns ("Testing"). Everything under "Workers and their files" counts for leads and workers alike; where it says "main session" for reports, a worker reports to its lead.

### Leads: how long they live

- A lead is a long-lived child session: started once, resumed for later tasks. A fitting lead is reused before a new one is made.
- Do not ping, poll or ask an idle lead for its state.
- The main session looks over the leads at each milestone (a version out, or a lead's READY taken) and before starting a new one. A lead is retired when one of these holds:
  - a. It has had no task for one active working day (a day with agent work on the project) and none is planned.
  - b. Its area is finished or fits inside another lead's.
  - c. Resuming it costs more than starting fresh from a short handoff: at a milestone its history is over about 150k tokens (input, cache read and cache write of its last reply, in its transcript under `~/.claude/projects/`). The number is an estimate; a fresh lead starts near 50k.
- **The version that goes out next comes first.** A lead with an open part in it does that part before anything for a later version (29 December 2026: 1.24 waited while its fix lay behind work for 1.26).
- **One owner for every open job.** Work that the owner turned down or that failed gets a lead by name the same hour, in STATE.md, "Now" (Celestia's own body lay a day without one).
- Never retire a lead with unfinished or unchecked work: finish it or give it to another first.
- To retire: the lead writes a short handoff into its team note (decisions, conventions, open points, key files), the reason is written down there, and the session is not used again. Its history is not deleted.
- For c, a fresh lead starts from the handoff. For a and b, a new lead is made only when real work needs one.
- The main session may retire a lead without asking the owner, and says afterwards that it did.

## One process for every tool

The owner on 27 December 2026: "I don't want any diff in process. So make sure if need then write. otherwise, all their input should be refered to our". Claude Code, Codex, Copilot and any other tool work by these files and no others.

- A tool's own instruction file (`AGENTS.md`, `.github/copilot-instructions.md` and the like) only points here. It is written only when the tool does not read what is already there, and holds no rule of its own.
- A rule that a tool or the owner brings goes into this file or `CLAUDE.md`, never into a file only one tool reads, and never only into a private memory.
- Where a rule names a tool's feature that another tool lacks, that role is done by hand, with the same notes, tests and limits.

## Starting sessions

In [Teams/rules/coordinator.md](Teams/rules/coordinator.md).

## Agent budget

In [Teams/rules/setup.md](Teams/rules/setup.md).

## Write it down as you go

The owner on 27 December 2026: "add rule to document work as we go, so whenever an account credit die out. The next one can pick off from just 1 request. without needing to set up any thing". A session can stop at any moment, in the middle of a sentence. Whatever is only in a chat is then lost: another account cannot read it. So everything needed to go on is in Git, all the time.

| File | Who writes it | Where |
| --- | --- | --- |
| [STATE.md](STATE.md) | main session only | on `main`, pushed at once |
| `Teams/<team>.md` (`design`, `fight`, `interface`, `release`, `vfx`) | that lead only | on the lead's branch |
| `Teams/work/<task>.md` | that worker only | on the worker's branch; the lead deletes it when joining |

- Main session: a new wish goes into STATE.md with the owner's words before the order goes out. Update it again after each READY, merge, test, build and decision of the owner. It says what is true now, not what happened: finished things leave it, lasting rules move to this file, lasting facts about the game to START.md. At most about 100 lines.
- **A done or stale job leaves STATE.md, as a worker's log is removed** (owner, 30 December 2026): in the same turn it is finished, replaced or dropped. What stays true goes first into the team's note, `Teams/confirmed/`, this file or START.md. Git keeps the old text.
- Lead and worker: the note has the task with the owner's words, what is done (commits), what is next as a step someone else could do at once, what was tried and failed, open questions, programs that run and how to start them again. Write it when you take the task, after every step, and before every long job.
- Commit work in progress after every step that stands alone, and never sit on more than about 20 minutes of work. Start the message with `WIP` when it does not compile or was not checked.
- No fact lives only in a chat, a temporary folder or a private memory. Pictures and plans others need go into the project or `D:\AnimeArt\HeroGacha`, with the path in the note. Never write keys, passwords or the secret download address into a note; name the place where they lie.

### Every worker keeps a temporary work copy

The owner on 27 December 2026: "each sub member under lead should have a temporary copy of their work [...] when done they can remove it. but when working, they need to log their work so if I switch account. other ppl can pick up where they left off".

While a task is open, everything the worker has made and knows lies where another account can take it over:

- **Log:** `Teams/work/<task>.md` on the worker's branch. It is made and committed before the first change. Its top says where things stand (layout below) and is rewritten at every step. After every step it also gets one line: time, what was done, commit, result, next step. It also has what is half done right now, and in which file.
- **Work:** every step is committed on the worker's branch, unfinished ones as `WIP`. Files Git does not take (large pictures, films, models, results) are copied to `D:\AnimeArt\HeroGacha\work\<task>\`, with the path in the log.
- **Lead:** starts no worker without the name of its log in the brief, and lists each open worker with branch and log in its own note. It does not accept READY when the log is missing or old.
- **Done:** when the lead has joined the work, the log and the temporary copy are removed, so old logs do not pile up; a new task gets a new log. What stays true goes into the team's note first, and files that are still needed get a lasting place. Nobody removes the copy of a task that is still open, or files they did not make.

The top of every log, so that another account or tool can go on the same way (owner, 27 December 2026):

```
- **Task:** <in the owner's words>
- **Held by:** <session id, or tool and name>, since <date, time>
- **Status:** <working / waiting for ... / blocked by ... / ready>, since <date, time>
- **Plan:** <numbered steps, done ones marked [x]>
- **Result:** <what has come out, commit, checked how or not checked>
- **Next step:** <a step someone else could do at once>
```

Decisions the owner confirmed go, with their source and date, into `Teams/confirmed/<subject>.md`, written by the main session from the owner's words, and are kept.

## One task per session

The owner, 30 December 2026 ("update workflow"). For every tool.

- **One session, one task, one delivered commit.** A lead's batch is one task: one READY, one branch, one commit; `WIP` commits on the way are fine. An unrelated task gets a fresh session, which takes nothing over but the notes. The coordinator is the exception: it runs on through many tasks and commits its notes as it goes.
- **Planning apart from building.** For work of more than one unit, looking around and planning end with the plan in the task's log. A fresh worker or lead builds it from that log. The one above starts it at once; nobody waits for the owner. A small task is planned and built in one.
- **Subagents take the noisy work:** searching the code, reading many files, running check suites and linters and reading their logs, independent reviews of code and security. They return the result, not the output. The session keeps its context for core edits and decisions. The limits of "Account and usage" still count.
- **The log is the plan and the handoff.** `PLAN` is its Plan part; `HANDOFF` is its top (Status, Result, Next step, the blocker). No separate `PLAN.md` or `HANDOFF.md`. Under 100 lines. Removed when the work is joined ("Every worker keeps a temporary work copy").
- **Stop and hand over** at any of these. Write the log, commit, tell the level above. Only this task stops; the others go on.
  1. The plan of a work of more than one unit is written.
  2. The context is 40 to 50% full. **Not the coordinator** (owner, 30 December 2026: "u as coordiator u can by pass 86% full. a coordinator stay with me until I sign off"): it stays until the owner signs off, keeps STATE.md true, and the app shortens its history.
  3. **Two strikes:** the same compile, lint or test error twice in a row. No third try and no guessing: write the exact lines and what was tried. A failure already recorded as known does not count.

## Read the log before going on

The owner on 27 December 2026: "also as instruction when resume task . each agent should go read the log before continuing. incase s1 already takeover. all upper level session should know what is going on . so they can like control the work".

Every session, main, lead and worker, does this before it goes on after any break: a stop, used-up credits, a restart, a shortened history, "continue", or a message about a task it has not touched for a while. What it remembers may be old.

1. Read the newest copy of its note, on whatever branch it is: `git log --all -3 --format="%h %ar %D" -- <file>`, then `git show <commit>:<file>`, and the file in the other session's folder if it has one. Main: [STATE.md](STATE.md) and the team notes. Lead: its team note and its workers' logs. Worker: its log. Then `git status` and the newest commits of its branch.
2. Read the **Held by** line. If it names another session, the task was taken over: change nothing, stop the programs you started, tell the level above in one line and end. Only the level above can give it back. A log that is gone means the task is finished: ask before doing anything.
3. Where the note and Git differ from memory, the note and Git are right.

Taking over a task: before the first change, write `Held by: <your session id, or tool and name>, since <date, time>, from <the one before>` at the top of the log, commit it at once, and tell the level above.

**The levels above always know who does what**, so that they can pause, move or stop it:

- A worker tells its lead, and a lead tells the main session, when it starts, takes over, hands over, is blocked or finishes a task.
- A lead's team note lists every open task of the team: holder, branch, log, status. The main session keeps the leads and their tasks in [STATE.md](STATE.md).
- A level above that pauses, moves or stops a task writes it into the log or note and tells the holder.

## Change logs

In [Teams/rules/setup.md](Teams/rules/setup.md).

## The general rules repository

In [Teams/rules/setup.md](Teams/rules/setup.md).

## Picking up after a stop

In [Teams/rules/coordinator.md](Teams/rules/coordinator.md).

## Workers and their files

- One worker per task, in its own worktree and branch. No two own the same file. If two tasks need the same file, they go one after the other.
- Only the release lead changes `Assets/Scenes/`, prefabs, `Assets/Stage/Arena.asset` (built by `Setup.cs`), `ProjectSettings/`, `Packages/`, `START.md`, `ASSETS.md`. A worker sends the text for the notes in its report.
- A worker has the Unity window only during its team's turn ("Testing"). Outside it, it says plainly what was not compiled or played. Never open a second Unity window.
- A fresh worktree does not hold what Git ignores, such as `Library`, `Assets/Guest` and `Assets/Moves`. Read those in the main folder, change nothing there, commit none of it, and make no junctions.
- `.meta` files are committed together with their files.
- A worker commits on its own branch. It never merges into `main` and never pushes.

### The designer

One standing session leads all art: "Hero Gacha · Design team lead" (owner, 27 December 2026: "This one leads"). It takes art orders from the main session, does the hard art itself, hands a separate task for one character or kind of art to a temporary worker, reviews the work and reports READY. The art is made in the owner's Google Flow project of that hero or on this PC. Other workers may use placeholder art; the redesign goes to the design lead through the main session. The design team owns `Assets/Art/` and writes no code: the interface team puts the pictures into the interface. Credits: only when really needed, less than 200 in total, and at least 50 stay with the owner.

### Brief

The owner's words verbatim; what done looks like; files it owns; files it must not touch; order of the work; known traps (no flashing, see START.md); how to check; "decide taste yourself".

### Report

One message that starts with READY: branch, commit, what changed, what was checked on that commit, what was not, licence of every new asset, text for the notes. Nothing is taken over without READY. If blocked, say so at once.

## Testing

In [Teams/rules/testing.md](Teams/rules/testing.md).

## Taking over and shipping

In [Teams/rules/testing.md](Teams/rules/testing.md).

## Closing a worker

In [Teams/rules/testing.md](Teams/rules/testing.md).

## Fast and cheap

The owner on 30 December 2026: "speed up all processs ... write more script, spawn more agent, find better way to divide task. consume less token but keep same perfect out put". The checks, the reviews and the owner's rules stay.

- **A chore done twice gets a script.** There are: `.claude/scripts/join.sh` (join READY branches, look for borrowed or secret files), `retire.py` (keep a lead's files before archiving), `heavy.py` (wait for memory and a slot, run, give it back), `clean.py`, `watch.py`, `Tools/three.sh` (the checks before a release).
- **Never wait by hand** for memory or a slot: `python -I .claude/scripts/heavy.py "<who: what>" -- <command>` in the background.
- **Cheap models do the fetching:** searches, log reading and check runs go to a subagent on the light or middle tier; judgement and hard code stay on the strong one. Independent parts go to subagents side by side.
- **Divide by files.** Two tasks that need one file are one task, or run one after the other. Merge `main` into an open branch after every release, so that clashes show early and small.
- **One Unity turn serves many:** whoever is in Unity takes the queued picture runs of others on the joined commit.
- **A team note starts with a `Now` part under 40 lines.** A session reads that part; the rest only when its task needs it. A note over 300 lines is cut down by its lead at the next task (Git keeps the old text).
- **Reports are a few lines:** result, commit, what was not checked. No history.

## The computer

It is shared with the ShinigaCim sessions and has crashed from too many heavy jobs. The owner, 30 December 2026: "allow up to 3. count same with heavy job ... I will allow up to 15gb".

- **Up to three heavy jobs at once** over all teams. A Unity editor, Blender, a render and a build each count as one.
- **Together at most 15 GB of memory.** Count about 4 GB for an editor or Blender, and measure where it matters.
- **The free memory still decides.** Start a job only with about 5 GB free, a release build with 6 GB.
- **A slot for each job:** make the folder `D:/AnimeArt/HeroGacha/work/heavy.lock`, `heavy-2.lock` or `heavy-3.lock`, with `who.txt` in it, and remove it at the end. All three taken: wait.
- One job on a project folder or a model file at a time. Two renders share one graphics card and slow each other.
- Stop only programs you started.
- **Clear up after each finished job** (owner, 30 December 2026: "I want it auto delete and u supervise every task done. then u decide what to remove"). The coordinator runs `python -I .claude/scripts/clean.py`, reads the list, then runs it with `--delete`. It removes only what can be made again or was temporary: test output, caches of idle worktrees, finished project copies without a build in them, old temp folders of this project's sessions, and browser leftovers and random-id `.tmp` files older than two days in the temp folder. It does not follow folder links and keeps hand-written scripts in `Logs/`. Anything else that takes space is asked first: chat histories, installed programs, downloaded models, release builds, art.
- **The House chore lead does this** and may also remove other temporary data and caches that programs make again, without asking (owner, 30 December 2026: "let him decide and delete. no need to ask me"). It leaves what changed in the last two days, never follows a folder link, and reports what went, with sizes. Never: chat histories, `Claude-Data`, downloaded models, installed programs, release builds, art, files of a running program.
- **The House chore lead's round:** after each finished job, `clean.py` report, then `--delete`; keep `.claude/scripts/watch.py` running and tell the lead concerned about a low memory warning; tell the coordinator what should leave STATE.md; retire finished worktrees as in "Closing a worker".

## After a release

The coordinator does this as soon as a release is out, without asking (owner, 30 December 2026: "don't ask"):

1. Write every plan, open job and unfinished piece of that phase into `STATE.md`, "Next release", with its branch. New leads of the next release take them from there; old leads are not carried on.
2. For each lead of the released phase: commit and push what its worktree still holds, then `python -I .claude/scripts/retire.py <folder> <name>`.
3. Archive those leads (never one that is still working).
4. `python -I .claude/scripts/clean.py`, read the list, then `--delete`.

## The interface

The Interface team lead has the whole interface (owner, 27 December 2026: "pass the ui design and creating job to 1 session"): menus, hero pages, team positions, the blocks in the fight. Designs are shown to the owner as drawings before anything is built. The look must be our own, clearly different from Chaos Zero Nightmare and other games (owner: "so we don't get copy right issued").

**No chevron arrows anywhere in the game, ever** (owner, 28 December 2026: "And no chevron plz. Like never"). This covers list arrows, "more below" plates, open and closed marks, "go there" marks on rows and cards, the back button and stacked up or down signs. A list that goes on shows it with a row that is half cut. A word that can be tapped is underlined. A back button shows an arrow with a shaft.

## Step log, so the account can be swapped at any moment (owner, 31 December)

Owner: "exhaust account weekly credit. add log on each step just like waiting to wrapup at 98% so we can smoothly swap account".

- Every lead keeps `Teams/log/<lead name>.md` on its own branch. After each step it adds three short lines (done, next, how to go on: files, commands, commit) and commits and pushes the log with the work, `WIP` commits included. Unpushed work does not exist.
- The main session lists each running lead and its branch in `STATE.md`, "Running now".
- Credit is used up: nobody holds back. At 98% of the week a lead writes its last entry, pushes and stops.
- The next chat ("continue") reads `STATE.md`, then each listed log, and goes on from the "next" lines.

