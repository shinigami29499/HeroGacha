# Rules for the coordinator: handing out work, starting and naming sessions, usage, Orca, "continue" and "wrap up"

Part of [WORKING.md](../../WORKING.md), with the same weight. Read it when your task needs it, not at every start.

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
- Keeps [STATE.md](../../STATE.md) and these rules, commits them (notes only, never game files) and answers the owner from them.
- **Small work** (a question, one edit, a few tool calls) stays here (version 2.0). Other product work, merge of game code, the Unity window, tests and releases do not.
- A separate task that arrives while the main session is busy, and belongs to no lead, goes to a **contractor** (below).
- Sets direction, priorities and the bounds of each team, settles what two teams disagree on, and reviews what the leads report. It does not manage their workers.
- Retires leads that are no longer needed or too costly to resume ("Leads: how long they live") and tells the owner.
- Several wishes in one message are several tasks. Drop none.
- Taste, names and whether to commit are decided without asking. Ask only before spending money, signing in, downloading or installing, deleting for good, messages to people.

### Contractor

A separate task with a result of its own that arrives while the main session is busy, and is no lead's product work, goes to a contractor: a child session the owner can see and open, named as in "Session names". A small one, or a correction of the current task, the main session does itself and goes back. The brief is complete (task, files, what done looks like, what not to touch). A contractor that writes has its own worktree and branch; a task that needs uncommitted work or the same files waits. The main session checks its result before calling it done.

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
- **One silent watch, for any tool** (owner, 29 December 2026: "i want a silent watch even use claude, codex, orca will run when I continue"). `python -I .claude/scripts/watch.py start --tool claude|codex --credit <floor> --limit 5h`, the floor being the reserve plus 5 (the owner, 30 December 2026: "I want credit watch to wacth 5h instead of weak"; `--limit week` or `both` when the owner says so), leaves a hidden program that reads the tool's limits (through Orca) every five minutes and the free memory every minute. No model runs, so it costs nothing. It says nothing until something is low, then shows one silent Windows notification. The coordinator reads `watch.py status` when it is awake anyway, before starting a lead or a job; a tool that wakes a chat when a background command ends (Claude Code) also runs `watch.py wait` in the background.
- **Before a job** estimate its cost: a small fix 2%, a step with its test turn 8%, a whole feature 15%. A job that does not fit in what is left above the reserve is not started; a smaller one is.
- **Left under twice the reserve:** start nothing new.
- **Left under the reserve plus 5%:** critical. Wrap up now, then tell the owner what is saved, what is not finished and when the limit resets.

These figures are first estimates. At every wrap-up, write in STATE.md what was left before and after and what it cost, and correct the figures from that.

| Plan | Workers at work at once, over all teams | Leads at work at once |
| --- | --- | --- |
| 20 | Up to 1 for each lead | Up to 3 |
| 100 | Up to 3 | Up to 3 |
| 200 | Each unit with no shared files, up to 8 | One for each area |

An idle lead does not count; a contractor counts as a lead. Start as few as the work needs. On `20` a lead does its units itself and keeps its one worker for the second check or a separate unit.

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

## Picking up after a stop

**"continue" is a command.** The owner on 29 December 2026: "i want work flow to define continue func. which when said will start the whole circuit instead of me need to tell every time. include re-assig current chat into cooridnta".

When the owner writes "continue" (or plainly means it) in a chat, **that chat is the coordinator from then on**, whether it is new or has been doing something else. One exception: a chat that a brief started as a lead, contractor or worker keeps its role and goes on with its own task. The one word starts all of the following; ask the owner nothing that can be read here.

1. **Take the seat.** Rename the chat `<Tool> - HeroGacha - Coordinator` (a tool that cannot rename says the name once). Write this session's id and the date under "Coordinator" in [STATE.md](../../STATE.md), with the one before, and commit. An old coordinator that can be reached is told it has been replaced and stops directing: there are never two.
2. **Read.** STATE.md, this file, and `Teams/confirmed/owner-preferences.md`: what the owner likes, for every tool.
3. **Compare with what is there:** `git fetch`, `git -C E:/Project/HeroGacha status --short`, `git worktree list`, `git log --oneline -5 main`, and for each branch in STATE.md `git log --oneline main..<branch>` and `git -C <its folder> status --short`. Git wins over the note.
4. **Read each open branch's note:** `git show <branch>:Teams/<team>.md`, or the file in its folder, which may be newer. Then the logs of its open workers: `Teams/work/<task>.md` on their branches.
5. **Start the teams.** Leads that are there and answer go on as they are. Leads of another account or app are not there: start one for each open job ("Starting sessions"), with `Teams/<team>.md` and the branch in its brief, up to the plan's limit and as far as memory allows. It makes its own worktree from that branch. Uncommitted work in an old folder is committed there first as `WIP`, never thrown away. Make sure no old session still works on the same files.
6. **Take up what was in hand:** a release that was running, the order of the Unity and Blender turns, and work that was never tried live, which goes to its own team's tester first ("Testing").
7. **Start the watch** ("Account and usage"): `python -I .claude/scripts/watch.py start --tool <claude, codex or copilot>`; one already running is kept. The credit is read for Claude and Codex; for another tool only the memory is, so go by that tool's own warnings. Where the tool wakes a chat at the end of a background command, `watch.py wait` in the background too.
8. **Tell the owner** in a few lines where things stand, what is running now and what to look at. Then keep going: a free lead gets the next job, each tested step is shipped with its APK, a READY is passed on with pictures, and art is copied to the Drive, until the owner says stop or "wrap up".

**"wrap up" is the other half** (also "swap to ..."). Each lead finishes only the step in its hands, commits, pushes, writes its note and stops. A release that is running is finished; no other one is started. The coordinator gathers the notes, merges them into `main`, writes the next steps in STATE.md, stops the watch (`watch.py stop`), deletes the "Until wrap up" section of STATE.md (every rule the owner gave "for now", "for this session", "for this run" or the like ends here; owner, 1 January 2027: "Until I wrap up"), and only then tells the owner it is safe to switch.
