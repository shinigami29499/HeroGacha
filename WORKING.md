# How we work together

The owner on 26 December 2026: work as ShinigaCim does. "u the orchestrator. any sub task please create child flow. child flow then do work and report back, then u delete it." [CLAUDE.md](CLAUDE.md) wins over this file.

## Main session: the orchestrator

- Takes the owner's wishes, splits them into tasks, gives each to a child session, takes the finished work over, tests it, ships it, tells the owner. It never writes game code, however small the change (owner, reminded on 26 December 2026: "never work, only act as orchestrator").
- Does itself only: merging, conflicts, running the tests in the Unity window, notes, answers to questions. Bugs, one-line repairs and number changes go to a child, too; a failed test goes back to the child with the exact lines.
- A bug that shows only in play: a child writes the measuring code, the main session runs it and sends the log back.
- Is the only one that uses the Unity window and `Tools/live.sh`, edits the main folder `E:\Project\HeroGacha`, and pushes `main`.
- A search or review whose answer is needed at once goes to a subagent, not to a child session.
- Taste, names and whether to commit are decided without asking. Ask only before spending money, signing in, downloading or installing, deleting for good, messages to people.
- Several wishes in one message are several tasks. Drop none. A new wish for an area goes to the child that already knows it.

## Teams

Since 27 December 2026 (owner, after the design lead worked well: "re organzied our agent"). The main session gives each wish to one lead; the lead gets it done and reports one READY for the whole wish.

| Lead | Area | Standing workers |
| --- | --- | --- |
| Design team lead | card and character art, 3D models, their moves and cloth | Celeste's 3D model |
| Fight team lead | rules, skills, effects, ground markers, camera, their checks | Celeste and effects |
| Interface team lead | menus, pages, blocks in the fight, texts, patch notes | Words and patch notes |
| Release lead | builds, download server, tunnel, updates; works alone | none |

A lead:
- Splits the wish, starts one worker for each task that stands alone, answers its questions, reads its diff, joins its branch into the lead's own branch, compiles outside Unity, and reports READY to the main session: one branch, one commit. It writes no code or art itself, except to solve conflicts.
- Settles files and names with the other leads directly. A wish that touches two teams has one lead in charge; the main session says who.
- Sends a job to the standing worker who knows the area before starting a new one. At most two workers of a team at work at once. Workers run on Sonnet 5.6, effort as the task needs, at most high.
- Closes its own short workers when their work is in `main`: idle, nothing uncommitted, no unanswered message of the owner. Archive, never delete. Leads and standing workers stay until the owner says otherwise.
- Asks the owner about taste only when there is something to look at. Otherwise it takes the most likely reading and names it in READY.

Only the main session merges into `main`, uses the Unity window, pushes and gives the order for a build. Everything under "Child sessions" counts for leads and workers alike; where it says "main session" for reports, a worker reports to its lead.

## Child sessions

- One per task or area, in its own worktree and branch. No two children own the same file. If two tasks need the same file, they go one after the other.
- Only the main session changes `Assets/Scenes/`, prefabs, `Assets/Stage/Arena.asset` (built by `Setup.cs`), `ProjectSettings/`, `Packages/`, `START.md`, `ASSETS.md`. A child sends the text for the notes in its report.
- A child has no Unity window. It writes scripts, shaders, art and data, reads its own diff again, and says plainly that nothing was compiled or played. Never open a second Unity window.
- A fresh worktree does not hold what Git ignores, such as `Library`, `Assets/Guest` and `Assets/Moves`. Read those in the main folder, change nothing there, commit none of it, and make no junctions.
- `.meta` files are committed together with their files.
- A child commits on its own branch. It never merges into `main` and never pushes.

### The designer

One standing session leads all art: "Hero Gacha · Design team lead" (owner, 27 December 2026: "This one leads"). It takes art orders from the main session, starts one child for each character and kind of art, reviews their work and reports READY. It paints nothing itself. Its children work in the owner's Google Flow project of that hero or paint on this PC. Other children may use placeholder art; the redesign goes to the lead through the main session. The design team owns `Assets/Art/` and writes no code: another child puts the pictures into the interface. Credits: only when really needed, less than 200 in total, and at least 50 stay with the owner. The lead is not archived after a task, only when the owner says so; its children are closed when their pictures are in `main`.

### Brief

The owner's words verbatim; what done looks like; files it owns; files it must not touch; order of the work; known traps (no flashing, see START.md); how to check; "decide taste yourself".

### Report

One message that starts with READY: branch, commit, what changed, what was checked on that commit, what was not, licence of every new asset, text for the notes. Nothing is taken over without READY. If blocked, say so at once.

## Taking over and shipping

1. Read the diff, merge into the main folder, build in the Unity window.
2. Run `touch`, `demo`, `show` and `combo` one after the other on exactly that state. Read the log, not the exit code. Measure brightness jumps when effects or light changed. Look at the pictures.
3. If it fails, send the exact error lines back to the child.
4. If it passes, commit, push `main`, update START.md, leave the game running for the owner.
5. One small delivery at a time. Never let finished work wait; look at every child's last report now and then, messages can get lost.

## Closing a child

As soon as its work is in `main`, without asking. Check first: idle, no unanswered message of the owner in it, no uncommitted files, every commit in `main`, no program running from its folder. Then archive it: it leaves the list and can still be reopened. Deleting for good only when the owner says so for that session.

## The computer

It is shared with the ShinigaCim sessions and has crashed from too many heavy jobs. At most one heavy job at a time over all teams (Blender, renders, builds). No heavy job beside a test in the Unity window. Stop only programs you started.

## The interface

One standing child session designs and builds the whole interface (owner, 27 December 2026: "pass the ui design and creating job to 1 session"): menus, hero pages, team positions, the blocks in the fight. Designs are shown to the owner as drawings before anything is built. The look must be our own, clearly different from Chaos Zero Nightmare and other games (owner: "so we don't get copy right issued").
