# How we work together

The owner on 26 December 2026: work as ShinigaCim does. "u the orchestrator. any sub task please create child flow. child flow then do work and report back, then u delete it." On 28 December 2026 the owner gave version 2.0 of the general flow: "Update to current project". For people: [GUIDE.md](GUIDE.md).

**Order of authority:** the owner's words, then [CLAUDE.md](CLAUDE.md), then the project's own skills and procedures, then this file. Where this file and a skill disagree, follow the skill and report it. Never edit a skill to make it fit this file.

## When to use what

| Situation | Use |
| --- | --- |
| A question, a review, one small edit | Do it. No team, no worker |
| One unit that finishes in one session | The area's lead. A note if it may stop |
| Several units, several agents, or work over more than a session | Leads, workers and notes |
| "continue" (in any chat), a new account, after a stop; "wrap up" | "Picking up after a stop" |

The owner does not have to name a team or a skill: the session chooses from what they ask. "do A and B match?", "is it ready?" and "does the code match the design?" are read only; "recheck" redoes the failed points only; "we decided: ..." goes to `Teams/confirmed/`. With no target named, take it from the open wishes in STATE.md, then the conversation, and say which was taken. Nothing fits or several do: one question.

## Main session (the coordinator): it directs and divides the work

The owner on 27 December 2026: "Since I want ur only job is the divinding task [...] if a new request come to u, u should assign task or create another team that suit for that job".

### It keeps the teams at work without asking

The owner on 28 December 2026: "tell them to do their job. instead of asking me. u r the coordinator".

- On "continue", after a READY and whenever a lead's place is free, **every open job that does not wait for the owner goes to its lead at once**, in the order of the next step, up to the plan's limit ("Account and usage"). No "shall I", no list of choices first.
- **Open picks are taken, not asked.** Where a choice has a recommendation or can be judged (a drawing, a card, a layout), the coordinator takes it, names it in one line and the work goes on. It is shown to the owner, and a "no" sends it back.
- **Only these wait for the owner:** money, signing in, downloads and installs, deleting for good, messages to people, what a new class is, and the owner's own story. Each is asked once, with a recommendation, while other work goes on.
- With no release lead at work, the coordinator keeps the order of the Unity window.

### Its other duties

- Takes each wish, gives it to the lead whose area it is, and passes on what comes back: a team's tested READY to the release lead, a failed final check to the area's lead (if the release lead has not sent it itself).
- A wish that fits no team gets a new team: a new lead under the main session, with its area in the table below. Say so to the owner in one line, within "Starting sessions".
- Keeps [STATE.md](STATE.md) and these rules, commits them (notes only, never game files) and answers the owner from them.
- **Small work** (a question, one edit, a few tool calls) stays here (version 2.0). Other product work, merge of game code, the Unity window, tests and releases do not.
- A separate task that arrives while the main session is busy, and belongs to no lead, goes to a **contractor** (below).
- Sets direction, priorities and the bounds of each team, settles what two teams disagree on, and reviews what the leads report. It does not manage their workers.
- Retires leads that are no longer needed or too costly to resume ("Leads: how long they live") and tells the owner.
- Several wishes in one message are several tasks. Drop none.
- Taste, names and whether to commit are decided without asking. Ask only before spending money, signing in, downloading or installing, deleting for good, messages to people.

### Contractor

A separate task with a result of its own that arrives while the main session is busy, and is no lead's product work, goes to a contractor: a child session the owner can see and open, named as in "Session names". A small one, or a correction of the current task, the main session does itself and goes back. The brief is complete (task, files, what done looks like, what not to touch). A contractor that writes has its own worktree and branch; a task that needs uncommitted work or the same files waits. The main session checks its result before calling it done.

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

These limits come before every other rule about sessions.

1. **Picking up starts a lead for each open job** that does not wait for the owner, up to the plan's limit: read the notes, then hand the jobs out in the order of the next step (work not tested: its team's lead; tested but not shipped: the release lead).
2. **Start one only for real work** that no open session can do.
3. **Look first.** A session that is open, or archived and fit to reopen, gets the job by message. There is never a second lead for one area.
4. **Always under the one who starts it.** The main session is the only top-level session: leads stand under it, and workers are subagents inside their lead. A tool that cannot do that starts none and does the roles itself, one after another.
5. **Never more than the plan allows** ("Account and usage"), and one lead for each area. More needs the owner's yes.
6. **Say it** in one line before starting: which session, for what.
7. **Close what is finished** ("Closing a worker") at once after its work is joined, and look through the list again when picking up and before starting another.

### Session names

The owner on 29 December 2026: "change rule on naming -> orca - gamename - role. instead of current. apply to all session". Every session name is the tool it runs in, the game and the role: `Orca - HeroGacha - Coordinator`, `Orca - HeroGacha - Fight lead`, `Orca - HeroGacha - Contractor <task>`. A session in another tool starts with that tool's name instead (`Claude - HeroGacha - Fight lead`, `Codex`, `Copilot`), so that nobody mistakes one for another. Name or rename the session right after its start. This replaces the names with the tool at the end.

### Account and usage

Work at the same time spends the plan limit faster. Read plan and usage before starting a lead or a group of workers.

- **Plan:** `.local/plan` (ignored by Git, each person their own) holds `20`, `100` or `200`. A Team Standard seat counts as `20`, a Team Premium seat as `100`. The file also names the account: another account, or one that cannot be told, is asked again. Missing and not named by the tool: ask once; no answer: `20`.
- **Usage:** read it with `"$ORCA_CLI_COMMAND" account list --json`, without `--agent`, which leaves the limits out (`rateLimits.claude.session` is the 5-hour limit, `.weekly` the week; `usedPercent` and the reset time). The answer also holds account names, so take only those fields. Where the tool shows it, the fuller of the short and weekly limit counts. Elsewhere go by the plan and stop at the first limit warning.

**Handing over before the credit runs out.** The owner on 29 December 2026: "add rule to start handoff if remining credit is critical. est base on task and account left over". The coordinator starts "wrap up" by itself, without being asked.

- **Left** is 100 minus the fuller of the two limits.
- **Reserve** is what saving everything still needs: 5% for the coordinator, 2% for each lead with unsaved work, and what the step in hand still needs (a release: 5%).
- **One silent watch, for any tool** (owner, 29 December 2026: "i want a silent watch even use claude, codex, orca will run when I continue"). `python -I .claude/scripts/watch.py start --tool claude|codex --credit <floor>`, the floor being the reserve plus 5, leaves a hidden program that reads the tool's limits (through Orca) every five minutes and the free memory every minute. No model runs, so it costs nothing. It says nothing until something is low, then shows one silent Windows notification. The coordinator reads `watch.py status` when it is awake anyway, before starting a lead or a job; a tool that wakes a chat when a background command ends (Claude Code) also runs `watch.py wait` in the background.
- **Before a job** estimate its cost: a small fix 2%, a step with its test turn 8%, a whole feature 15%. A job that does not fit in what is left above the reserve is not started; a smaller one is.
- **Left under twice the reserve:** start nothing new.
- **Left under the reserve plus 5%:** critical. Wrap up now, then tell the owner what is saved, what is not finished and when the limit resets.

These figures are first estimates. At every wrap-up, write in STATE.md what was left before and after and what it cost, and correct the figures from that.

| Plan | Workers at work at once, over all teams | Leads at work at once |
| --- | --- | --- |
| 20 | 1 | Up to 3 |
| 100 | Up to 3 | Up to 3 |
| 200 | Each unit with no shared files, up to 8 | One for each area |

An idle lead does not count; a contractor counts as a lead. Start as few as the work needs. On `20` a lead does its units itself and keeps the worker for the second check.

**The owner decides how many work at once** (30 December 2026: "rmove that rule. That for 5h limit but I test and think I should decide it"). Usage alone cuts no worker and no lead. The owner sets another number in words or in STATE.md. The plan table above and "Handing over before the credit runs out" stay.

### In Orca

The owner on 28 December 2026: "also next time I dont want orca to create session all overthe place like that. at least group them up in 1 workspace". So every lead is a chat in the one workspace of the project (the main folder), never a workspace of its own. This replaces the tree of lead workspaces shown in Orca before.

```
"$ORCA_CLI_COMMAND" agent launch --agent claude --worktree path:E:/Project/HeroGacha --model <id> --effort <level> --surface chat --prompt '<read the brief at this path>' --json
```

- A lead does **not** work in the main folder. It makes a plain `git worktree` of its own for its files (under `.claude/worktrees/`, which Orca keeps hidden) and works there by path. The main folder stays the release lead's and the Unity window's.
- A helper run of Claude Code (`claude -p`, for example with Chrome) takes `--no-session-persistence`, so that it leaves no chat behind. With Chrome also `--disallowedTools "mcp__claude-in-chrome__javascript_tool"`.
- Names: as in "Session names" (`Orca - HeroGacha - <role>`); the chat is renamed right after the start with `chat rename --session orca_session_id:<id> --name 'Orca - HeroGacha - <role>'`. Branches: `claude/<team>-lead`, and `claude/<task>` for a worker. Put a longer brief into a file and name its path.
- Reports and questions go by Orca mail, never typed into another session: `orchestration send --to orca_session_id:<id> --type merge_ready|question|status --subject '...' --body-file <file>`. A `status` wakes nobody: READY is `merge_ready`, BLOCKED and everything that needs an answer is `question`, work passed on is `handoff`.
- Keep the card true: `worktree set --worktree active --comment '<status>'`.
- Memory: each open lead holds about 700 MB and a release build needs 6 GB free. Orca cannot close a chat from the command line, so the process of a lead that is idle and has saved its work is ended by its session id (`D:/AnimeArt/HeroGacha/work/mem/close-idle.ps1`); the chat stays and the lead comes back when it gets a message. Unity's two asset import workers (`-name AssetImportWorkerHW...`, 1.8 GB each) may be stopped as well; the editor starts them again.
- **Memory is in the same watch** ("Account and usage"; floor 3 GiB, `--ram`). `watch.py status` reads both Windows available RAM (including reclaimable standby cache) and commit headroom live. Use the lower of the two, not the free-only counter or the usage percentage. Before a release build both must be above 6 GiB. When memory is low: end the processes of idle leads that have saved their work, then Unity's asset import workers, never an editor the owner opened or a job still uses; start no lead and no heavy job until there is room again.
- The caveman plugin stays on for the project; the Story lead and the UI writer lead are launched with "stop caveman" at the start of their prompt.
- Close: after the checks of "Closing a worker", `git worktree remove` for a folder you made: everything joined, nothing unsaved, never with `--force`.

## Agent budget

Decided by the owner on 27 December 2026. No model is named here, because models change ("just define ground rule for general logic on choosing model"). Which model stands for which tier now: [STATE.md](STATE.md), "Models now". This holds for Claude Code, Codex, Copilot and any other tool.

| Tier | What it is in the tool | For |
| --- | --- | --- |
| Strong | its most capable model for coding | hard judgement, costly mistakes |
| Middle | its balanced everyday model | the default for almost everything |
| Light | its cheap, fast model | mechanical work that a check can verify |

Find the tiers in the tool's own model list, never from memory, and take the newest model of a tier. A model that costs several times as much as Strong needs the owner's yes. The main session checks "Models now" when it takes over and when a list changes, and dates it.

**The account's plan decides the column.** Find the plan at the start (Claude Code: the usage tool; other tools: the account page) and write it into STATE.md, "Models now". A Team Standard seat counts as Pro, a Team Premium seat as Max. A change of plan changes the running sessions too, not only new ones.

| Who | Pro, Team Standard | Max (5x or 20x), Team Premium |
| --- | --- | --- |
| Main session: reads short requests right, decides, passes on | Middle, medium | Strong, medium |
| Fight team lead: a fault breaks fights | Middle, high | Strong, high |
| Motion lead: hard code, turned down before | Middle, high | Strong, high |
| VFX lead, design team lead, model lead: the owner's eye judges, hard to get right | Middle, medium | Strong, high |
| Sound lead: the owner's ear judges, much to learn | Middle, medium | Strong, high |
| Gamer review lead: taste is the whole job | Middle, medium | Strong, high |
| Story team lead: the most important part of the game | Middle, medium | Strong, high |
| Interface team lead: screens are drawn first and checks exist | Middle, medium | Strong, medium |
| UI writer lead: short texts with written rules | Middle, medium | Middle, high |
| Release lead: fixed steps with checks | Middle, medium | Middle, high |
| Worker: texts, renames, searches, a small fix with a clear check | Middle, low | Middle, low |
| Worker: a usual task | Middle, medium | Middle, medium |
| Worker: hard code | Middle, high | Middle, high |

The column for Max was set anew on 29 December 2026 (owner: "retrace model effect even this one coor / set it to their correct model suggestion"). Before that nearly every session ran on Strong, high, whatever its work. **The main session looks at model and effort of every session when it starts one and when a version is out,** and sets them back to this table. **Never after each task:** a change of model makes the new one read the whole history again without the cache, so it is done once, at a version or with a fresh session.

**No waiting for a yes** (29 December 2026, later than and replacing "Sketch first"): a new hero or a new look is formed by the team and put into the game; the owner reviews it there (`CLAUDE.md`, "Form the idea, put it in the game").

On Pro, Strong is only for one job that a lead failed twice, then it goes back. Light only if the owner allows it for that tool. Never above high.

For a new task ask four things: what does a mistake cost, would a check catch it, how unclear is it, how much must be held in mind at once. Raise the effort one step before raising the tier. If facts are missing, neither helps: give the files and notes.

- Strong is the most a lead may get, and only the main session gives it. A lead on Middle that fails twice at the same problem gets it for that job and goes back afterwards. Workers never get it.
- Nothing above high effort, and no mode that starts its own helpers.
- A long history costs more with every turn: when the notes are true, a fresh session is cheaper. Keep a session on one model for its whole task.
- Workers and running leads: "Account and usage". A job of a few minutes the lead does itself.
- Read a change log from the last version seen, never whole ("Change logs").
- A tool that cannot choose a model for each session, or cannot start sessions, does the roles itself one after another, with the same notes and tests.
- One heavy job on this PC at a time (see "The computer").
- A plan limit can stop everything at any moment, so the notes must always be true.
- No money: only what the plan and free tools give. Google Flow credits: see "The designer".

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

A change of the rules reaches other sessions and people through [WORKFLOW_CHANGELOG.md](WORKFLOW_CHANGELOG.md).

1. Every change to the rules, scripts or hooks adds an entry in the same commit. Without it the change is not done.
2. Heading, exactly: `### <major>.<minor> · <yyyy-mm-dd> · <title>`; a script reads it. No other heading inside an entry.
3. Newest first. Add `0.1` for a change; raise the major number when a rule others rely on is reversed or removed.
4. Never rewrite or delete an old entry. A correction is a new entry.
5. Short and plain: what a person notices first.
6. Fields: **Before**, **After**, **Why**, **Read** (the file and section to open, or "nothing now"), **On the next request**, **Ask first**.
7. Read it from the last version seen: `sh .claude/scripts/log-since.sh WORKFLOW_CHANGELOG.md <version>`.
8. A sync informs. It never commits, pushes or rewrites existing work.

The hook `.claude/hooks/workflow-sync.sh` shows each checkout the entries it has not seen, on its next prompt. A tool without the hook runs it once before its first task. How scripts are written: `.claude/SKILL_RULES.md`.

## The general rules repository

The general form of these rules, without anything of this project, lies in `E:\Project\agent-workflow`, the private repository https://github.com/shinigami29499/agent-workflow. On another PC: `git clone` it first.

- Every change to how sessions work (this file, `CLAUDE.md`, `AGENTS.md`) is carried there in the same turn: no project name, path, person or secret. Add an entry to its `CHANGELOG.md`, read the whole diff for names, paths, people and secrets (it is public), then commit and push.
- **Standing yes** (owner, 30 December 2026: "when update ur rule. plz also update agent work flow as well"): every rule change goes to the public copy without asking again. A refused push is told to the coordinator, not got round.
- This project's own rule files go to its GitHub at once as well, without game code that has not passed.
- STATE.md says up to which version of its `CHANGELOG.md` the rules are in step. On picking up, compare and carry over what is general before other work.

## Picking up after a stop

**"continue" is a command.** The owner on 29 December 2026: "i want work flow to define continue func. which when said will start the whole circuit instead of me need to tell every time. include re-assig current chat into cooridnta".

When the owner writes "continue" (or plainly means it) in a chat, **that chat is the coordinator from then on**, whether it is new or has been doing something else. One exception: a chat that a brief started as a lead, contractor or worker keeps its role and goes on with its own task. The one word starts all of the following; ask the owner nothing that can be read here.

1. **Take the seat.** Rename the chat `<Tool> - HeroGacha - Coordinator` (a tool that cannot rename says the name once). Write this session's id and the date under "Coordinator" in [STATE.md](STATE.md), with the one before, and commit. An old coordinator that can be reached is told it has been replaced and stops directing: there are never two.
2. **Read.** STATE.md, this file, and `Teams/confirmed/owner-preferences.md`: what the owner likes, for every tool.
3. **Compare with what is there:** `git fetch`, `git -C E:/Project/HeroGacha status --short`, `git worktree list`, `git log --oneline -5 main`, and for each branch in STATE.md `git log --oneline main..<branch>` and `git -C <its folder> status --short`. Git wins over the note.
4. **Read each open branch's note:** `git show <branch>:Teams/<team>.md`, or the file in its folder, which may be newer. Then the logs of its open workers: `Teams/work/<task>.md` on their branches.
5. **Start the teams.** Leads that are there and answer go on as they are. Leads of another account or app are not there: start one for each open job ("Starting sessions"), with `Teams/<team>.md` and the branch in its brief, up to the plan's limit and as far as memory allows. It makes its own worktree from that branch. Uncommitted work in an old folder is committed there first as `WIP`, never thrown away. Make sure no old session still works on the same files.
6. **Take up what was in hand:** a release that was running, the order of the Unity and Blender turns, and work that was never tried live, which goes to its own team's tester first ("Testing").
7. **Start the watch** ("Account and usage"): `python -I .claude/scripts/watch.py start --tool <claude, codex or copilot>`; one already running is kept. The credit is read for Claude and Codex; for another tool only the memory is, so go by that tool's own warnings. Where the tool wakes a chat at the end of a background command, `watch.py wait` in the background too.
8. **Tell the owner** in a few lines where things stand, what is running now and what to look at. Then keep going: a free lead gets the next job, each tested step is shipped with its APK, a READY is passed on with pictures, and art is copied to the Drive, until the owner says stop or "wrap up".

**"wrap up" is the other half** (also "swap to ..."). Each lead finishes only the step in its hands, commits, pushes, writes its note and stops. A release that is running is finished; no other one is started. The coordinator gathers the notes, merges them into `main`, writes the next steps in STATE.md, stops the watch (`watch.py stop`), and only then tells the owner it is safe to switch.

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

**Close the editor after the job** (owner, 30 December 2026: "Yes, close them"). A team closes the Unity editor it started when its job is done. An editor the owner opened is left alone, and so is one another job still uses. This replaces "Unity stays open" of 28 December. If a release build has too little memory while the owner's editor is open, say so to the owner and ask.

**Make editor work visible** (owner, 29 December 2026). During an assigned Unity or Blender turn, show the scene or model in the editor so the owner can watch the work live. Automated checks and exports can supplement the visible session, but do not replace it. Keep the existing turn and lock rules, and report if the editor cannot be opened or reused safely.

The owner on 27 December 2026: "it is importance for any work to be build and tested live on start up", "each core team should have their own tester [...] if problem can affect other team they they go ask that team", "each test should only test what actually might be affected", "in this case they should book a testing session", and on 28 December: "for testing base on my req, u define what the best flow and apply".

No separate tester session. In each team the member who did not make a thing tests it; a lead with one member or none tests itself.

- A check that did not run is reported as "not run", with the reason.
- **Second check:** work where a mistake costs most (saved settings and progress, updates, the download server, signing) is checked by a worker that did not write it, on every plan.
- **Review before approval:** a document others will build from (a design, a specification) is reviewed by a session that did not write it, before the owner approves it.

### The flow

1. **Name what is touched:** the main change and what else uses the changed code (Graphify, below). Pick the checks from the table. Nothing else is run.
2. **Test outside Unity first**, any time, all teams at once: `bash Tools/compile.sh`, `Tools/comments.py`, for fight rules `Tools/sim`. Do not join the queue before these pass.
3. **Another team's area touched?** The lead asks that team's lead now, not after a fail.
4. **Join the queue for the Unity window** with the release lead, only when the commit is ready to run (with `main` already merged in): team, commit, checks.
5. **In its turn:** the game starts, then the picked checks. Read the log, not the exit code; look at the pictures. No repair work: on a fail give the window back.
6. **Pass** (owner, 28 December 2026: "build if no broken app or obvious bug. if minor bug just build then sent bug back"): the app works and there is no obvious bug. A broken app (will not start, exception, hang, something a player cannot get past) or an obvious bug (anyone playing sees it) stops the build and goes to its team. A minor bug does not: merge, push, build and ship, then send the failing lines to their team. Unsure which: treat it as obvious. A team's READY still needs its own checks run. The release lead keeps the open minor bugs in `Teams/release.md`.
7. **Fail:** fix in the team, then run again only what failed and what the fix touches.
8. **READY** to the release lead: commit, checks run with results, what was not tested.
9. **Release lead:** it does not test features again. It only checks that different work runs together: join the READY commits, build, start, one fight with no exception, and checks only where two branches meet in the same code; all four only when shared core changed. A single branch that already holds the latest `main` and was tested by its team needs no second run: build, start, push. A fail goes to its team; if one branch keeps the batch failing, it comes out and the rest ships.

### What to run

| What changed | What to run |
| --- | --- |
| notes, rules | nothing |
| words, pages, menus | compile; open that screen and look |
| one skill or fight rule | compile; its `Tools/sim` check; in Unity the combat checks of that hero |
| an effect, a look, an animation | compile; `demo`, `combo` or `show` of that hero, pictures |
| builds, server, updates | the build and that part; no fight checks |
| shared core: code every fighter or screen runs on | all four (`touch`, `demo`, `show`, `combo`) |

Never the whole `touch` for a small change: name the parts the change can break, the changed one and whatever may get worse from it: `bash Tools/live.sh touch <part>,<part>` (an unknown name lists the parts). The whole of it only for shared core. Until this partial run is in `main` (first in the queue, owner: "okay prio apply that rule first"), run `touch` only when fight code changed.

### The window

One Unity window on this PC (our own set-up, not a limit of Unity), so one team at a time. **A queue, not time slots** (owner, 28 December 2026: "it not like book a time slot. it should be book the order to use the 1 unity slot to test. when that one done then call next one"). The release lead keeps the queue in `Teams/release.md` (order, team, commit, done) and calls the first at once when the window is free. The one in the window says "done" as soon as it is, pass or fail, and the release lead calls the next in the same turn. A team that is not ready when called, or does not answer, loses its place to the next and joins again.

**Combine runs that overlap** (owner, 28 December 2026: yes to combining, "to prevent duplicated test func on 2 team"). When teams waiting in the queue need the same check, the release lead joins their ready commits and they are tested in one turn: each needed check once, each team reads its own lines. A combined pass also counts as the check that the work runs together, so it can ship at once. A fail with no clear owner: split them and run again one by one. Teams with no check in common take their own turns.

- The one called makes the main folder `git checkout -B unity-turn main`, merges its commit there, builds and tests, then `git checkout main` and tells the release lead. Files already uncommitted there stay untouched. New `.meta` files Unity wrote are committed on `unity-turn` and taken into the team's branch.
- While the main folder is not on `main`, nobody joins anything into `main`; the main session waits with its notes and does not edit `STATE.md` in that folder either (an edit there stopped Git from going back to `main`, 28 December).

**Finding what a change touches: Graphify** (owner's yes, 28 December 2026; installed on this PC). In your own folder: `GRAPHIFY_NO_AUTO_REFRESH=1 graphify update .` (about 10 seconds, reads code on this PC, no model, no plan use), then `graphify callers <Name>` or `graphify affected "<file>::<Name>"`. Its folder `graphify-out/` stays out of Git. It does not see scenes, prefabs or shaders, and can miss calls: a help, not proof. Do not run `graphify install` (it adds instructions of its own) and do not let it read documents or pictures (that uses the model) without the owner's yes.

## Taking over and shipping

This is the release lead's work.

- After a stop it begins by building `main` and starting the game, then runs the checks for what changed since the last test that ran to its end ("Testing"). The result goes into STATE.md.
- It checks only that the teams' work runs together. A team's work without its own test result goes back.

1. Merge the tested READY commits into the main folder, build.
2. Run only what step 9 of "Testing" asks for, on exactly that state.
3. A fail: send the exact lines to the lead of the area. If one branch keeps the set failing, take it out and ship the rest.
4. A pass: commit, push `main`, update START.md, leave the game running for the owner.
5. Never let finished work wait; look at every lead's last report now and then, messages can get lost.
6. **Ship an APK whenever possible** (owner, 27 December 2026: "apk should ship whenever possible. always picked up for each completed feature. can grouped some within 1 release if can finished together. otherwise ship it always. tell the agent to not ask me on every release"). Each completed feature that passed goes out with a new version, notes and the update notice (`RELEASE.md`); features that finish together may share one release. **Never ask the owner whether to release.** Say afterwards which version is out and what is in it.

Nothing counts as done, is pushed as game code or goes into an APK before it ran live. "Compiles outside Unity" is not a test. "Passed" everywhere here means rule 6 of "Testing": minor bugs ship and go back to their team.

## Closing a worker

A subagent ends by itself. Its worktree and branch are removed only after its work is joined, and only when nothing uncommitted or ignored in it is still needed and no program runs from it. An older worker that is a session of its own is archived after the same checks: it leaves the list and can still be reopened. Deleting for good only when the owner says so.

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

## The interface

The Interface team lead has the whole interface (owner, 27 December 2026: "pass the ui design and creating job to 1 session"): menus, hero pages, team positions, the blocks in the fight. Designs are shown to the owner as drawings before anything is built. The look must be our own, clearly different from Chaos Zero Nightmare and other games (owner: "so we don't get copy right issued").

**No chevron arrows anywhere in the game, ever** (owner, 28 December 2026: "And no chevron plz. Like never"). This covers list arrows, "more below" plates, open and closed marks, "go there" marks on rows and cards, the back button and stacked up or down signs. A list that goes on shows it with a row that is half cut. A word that can be tapped is underlined. A back button shows an arrow with a shaft.
