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

| Lead | Area | Usual workers |
| --- | --- | --- |
| Design team lead | card and character art, 3D models, their moves and cloth | one for each character and kind of art |
| Fight team lead | rules, skills, effects, ground markers, camera, their checks | rules; effects; one for a single task |
| Interface team lead | menus, pages, blocks in the fight, texts, patch notes | pages; words and patch notes |
| Release lead | builds, download server, tunnel, updates; works alone | none |

A lead:
- Splits the wish, starts one worker for each task that stands alone, answers its questions, reads its diff, joins its branch into the lead's own branch, compiles outside Unity, and reports READY to the main session: one branch, one commit. It writes no code or art itself, except to solve conflicts.
- Settles files and names with the other leads directly. A wish that touches two teams has one lead in charge; the main session says who.
- Starts its workers itself, so that they stand under it in the list. The app cannot move a session under another one: a session that stands in the wrong place hands its work over and is closed, and the right lead starts a new one when there is work.
- Starts a worker only when there is work, and gives a new job to a worker it still has before starting another. Models, effort and numbers: "Agent budget".
- Closes a worker as soon as its work is joined into the lead's branch: idle, nothing uncommitted, no unanswered message of the owner, no program running from its folder. Archive, never delete. Leads stay until the owner says otherwise.
- Asks the owner about taste only when there is something to look at. Otherwise it takes the most likely reading and names it in READY.

Children decide open points themselves and go on ("predict and go"). They may look things up on the web with Claude in Chrome.

Only the main session merges into `main`, uses the Unity window, pushes and gives the order for a build. Everything under "Child sessions" counts for leads and workers alike; where it says "main session" for reports, a worker reports to its lead.

## Agent budget

Decided by the owner on 27 December 2026 ("okay go for ur best suggestion. no need to look for limit reset").

| Who | Model | Effort |
| --- | --- | --- |
| Fight team lead | Opus 5.6 (`claude-opus-5-6`): joins the most code, faults there break fights | high |
| Interface team lead | Sonnet 5.6 (`claude-sonnet-5-6`) | medium |
| Design team lead | Sonnet 5.6 | medium |
| Release lead | Sonnet 5.6 | high |
| Every worker | Sonnet 5.6 | low for texts and small fixes, medium as a rule, high for hard code; never more |

- Opus 5.6 is the most a lead may get, and only the main session gives it. A lead that fails twice at the same problem gets it for that job and goes back afterwards. Workers never get it.
- The main session's own model is the owner's choice.
- At most two workers of a team at work at once, and a worker only when there is work. No worker for a job of a few minutes that an open one can do.
- One heavy job on this PC at a time (see "The computer").
- A plan limit is no reason to wait or to do less. It can stop everything at any moment, so the notes must always be true.
- No money: only what the plan and free tools give. Google Flow credits: see "The designer".

## Write it down as you go

The owner on 27 December 2026: "add rule to document work as we go, so whenever an account credit die out. The next one can pick off from just 1 request. without needing to set up any thing". A session can stop at any moment, in the middle of a sentence. Whatever is only in a chat is then lost: another account cannot read it. So everything needed to go on is in Git, all the time.

| File | Who writes it | Where |
| --- | --- | --- |
| [STATE.md](STATE.md) | main session only | on `main`, pushed at once |
| `Teams/<team>.md` (`design`, `fight`, `interface`, `release`) | that lead only | on the lead's branch |
| `Teams/work/<task>.md` | that worker only | on the worker's branch; the lead deletes it when joining |

- Main session: a new wish goes into STATE.md with the owner's words before the order goes out. Update it again after each READY, merge, test, build and decision of the owner. It says what is true now, not what happened: finished things leave it, lasting rules move to this file, lasting facts about the game to START.md. At most about 100 lines.
- Lead and worker: the note has the task with the owner's words, what is done (commits), what is next as a step someone else could do at once, what was tried and failed, open questions, programs that run and how to start them again. Write it when you take the task, after every step, and before every long job.
- Commit work in progress after every step that stands alone, and never sit on more than about 20 minutes of work. Start the message with `WIP` when it does not compile or was not checked.
- No fact lives only in a chat, a temporary folder or a private memory. Pictures and plans others need go into the project or `D:\AnimeArt\HeroGacha`, with the path in the note. Never write keys, passwords or the secret download address into a note; name the place where they lie.

### Every worker keeps a temporary work copy

The owner on 27 December 2026: "each sub member under lead should have a temporary copy of their work [...] when done they can remove it. but when working, they need to log their work so if I switch account. other ppl can pick up where they left off".

While a task is open, everything the worker has made and knows lies where another account can take it over:

- **Log:** `Teams/work/<task>.md` on the worker's branch. It is made and committed before the first change. After every step it gets one line: time, what was done, commit, result, next step. It also has what is half done right now, and in which file.
- **Work:** every step is committed on the worker's branch, unfinished ones as `WIP`. Files Git does not take (large pictures, films, models, results) are copied to `D:\AnimeArt\HeroGacha\work\<task>\`, with the path in the log.
- **Lead:** starts no worker without the name of its log in the brief, and lists each open worker with branch and log in its own note. It does not accept READY when the log is missing or old.
- **Done:** when the lead has joined the work, the log and the temporary copy are removed. What stays true goes into the team's note first, and files that are still needed get a lasting place. Nobody removes the copy of a task that is still open, or files they did not make.

## Picking up after a stop

For a new account or a new session. One request such as "continue" is enough; ask the owner nothing that can be read here.

1. Read [STATE.md](STATE.md), then this file. You are the main session now, unless your first message is a brief from another session.
2. Compare it with what is there: `git -C E:/Project/HeroGacha status --short`, `git worktree list`, `git log --oneline -5 main`, and for each branch in STATE.md `git log --oneline main..<branch>` and `git -C <its folder> status --short`. Git wins over the note.
3. Read each open branch's note: `git show <branch>:Teams/<team>.md`, or the file in its folder, which may be newer. Then the logs of its open workers: `Teams/work/<task>.md` on their branches.
4. Look at the session list. Leads that are there and answer go on as they are. Leads of another account are not there: start a new one for each team with open work, with `Teams/<team>.md` and the branch in its brief. It makes its own worktree from that branch. Uncommitted work in the old folder is committed there first as `WIP`, never thrown away.
5. Make sure no old session still works on the same files.
6. Build and test live as in "Taking over and shipping".
7. Write the new session ids and the test result into STATE.md, go on with its first open step, and tell the owner in a few lines where things stand.

## Child sessions

- One per task or area, in its own worktree and branch. No two children own the same file. If two tasks need the same file, they go one after the other.
- Only the main session changes `Assets/Scenes/`, prefabs, `Assets/Stage/Arena.asset` (built by `Setup.cs`), `ProjectSettings/`, `Packages/`, `START.md`, `ASSETS.md`. A child sends the text for the notes in its report.
- A child has no Unity window. It writes scripts, shaders, art and data, reads its own diff again, and says plainly that nothing was compiled or played. Never open a second Unity window.
- A fresh worktree does not hold what Git ignores, such as `Library`, `Assets/Guest` and `Assets/Moves`. Read those in the main folder, change nothing there, commit none of it, and make no junctions.
- `.meta` files are committed together with their files.
- A child commits on its own branch. It never merges into `main` and never pushes.

### The designer

One standing session leads all art: "Hero Gacha · Design team lead" (owner, 27 December 2026: "This one leads"). It takes art orders from the main session, starts one child for each character and kind of art, reviews their work and reports READY. It paints nothing itself. Its children work in the owner's Google Flow project of that hero or paint on this PC. Other children may use placeholder art; the redesign goes to the lead through the main session. The design team owns `Assets/Art/` and writes no code: another child puts the pictures into the interface. Credits: only when really needed, less than 200 in total, and at least 50 stay with the owner. The lead is not archived after a task, only when the owner says so.

### Brief

The owner's words verbatim; what done looks like; files it owns; files it must not touch; order of the work; known traps (no flashing, see START.md); how to check; "decide taste yourself".

### Report

One message that starts with READY: branch, commit, what changed, what was checked on that commit, what was not, licence of every new asset, text for the notes. Nothing is taken over without READY. If blocked, say so at once.

## Taking over and shipping

The owner on 27 December 2026: "it is importance for any work to be build and tested live on start up". So:
- A main session begins by building `main` in the Unity window, starting the game and running `touch`. Only then does it know what works. The result goes into STATE.md. If `main` has not changed since the last test that ran to its end, build and start are enough.
- Work that is READY is built and tested in the running game at once, one branch after the other. It does not wait for other teams.
- Nothing counts as done, is pushed as game code or goes into an APK before it ran live. "Compiles outside Unity" is not a test.
- Leads and workers have no Unity window. They say in READY what to look at in the running game, and the main session does it.
- After every build the game is left running for the owner.


1. Read the diff, merge into the main folder, build in the Unity window.
2. Run `touch`, `demo`, `show` and `combo` one after the other on exactly that state. Read the log, not the exit code. Measure brightness jumps when effects or light changed. Look at the pictures.
3. If it fails, send the exact error lines back to the child.
4. If it passes, commit, push `main`, update START.md, leave the game running for the owner.
5. One small delivery at a time. Never let finished work wait; look at every lead's last report now and then, messages can get lost.
6. After every good tested update also build and ship an APK with a new version, its notes and the update notice, by the release lead (`RELEASE.md`). Pushing tested updates and shipping them needs no question.

## Closing a child

As soon as its work is joined into its lead's branch or `main`, without asking. Check first: idle, no unanswered message of the owner in it, no uncommitted or ignored files that are needed, every commit in the other branch, no program running from its folder. Then archive it: it leaves the list and can still be reopened. Deleting for good only when the owner says so for that session.

## The computer

It is shared with the ShinigaCim sessions and has crashed from too many heavy jobs. At most one heavy job at a time over all teams (Blender, renders, builds). No heavy job beside a test in the Unity window. Stop only programs you started.

## The interface

The Interface team lead has the whole interface (owner, 27 December 2026: "pass the ui design and creating job to 1 session"): menus, hero pages, team positions, the blocks in the fight. Designs are shown to the owner as drawings before anything is built. The look must be our own, clearly different from Chaos Zero Nightmare and other games (owner: "so we don't get copy right issued").
