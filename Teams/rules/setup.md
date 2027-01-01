# Rules for whoever starts a session or changes a rule: models and effort, change logs, the public copy

Part of [WORKING.md](../../WORKING.md), with the same weight. Read it when your task needs it, not at every start.

## Agent budget

Decided by the owner on 27 December 2026. No model is named here, because models change ("just define ground rule for general logic on choosing model"). Which model stands for which tier now: [STATE.md](../../STATE.md), "Models now". This holds for Claude Code, Codex, Copilot and any other tool.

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
| Story team lead: the most important part of the game | Middle, medium | Strong, high |
| Interface team lead: screens are drawn first and checks exist | Middle, medium | Strong, medium |
| UI writer lead: short texts with written rules | Middle, medium | Middle, high |
| Gameplay lead: feel and balance, the owner plays it | Middle, high | Strong, high |
| Code clean-up lead: a fault breaks what worked | Middle, medium | Middle, high |
| Gamer review lead: taste is the whole job | Middle, medium | Strong, high |
| House chore lead: rules and scripts | Middle, medium | Middle, high |
| Release lead: fixed steps with checks | Middle, medium | Middle, high |
| Worker: texts, renames, searches, a small fix with a clear check | Middle, low | Middle, low |
| Worker: a usual task | Middle, medium | Middle, medium |
| Worker: hard code | Middle, high | Middle, high |

The column for Max was set anew on 29 December 2026 (owner: "retrace model effect even this one coor / set it to their correct model suggestion"). Before that nearly every session ran on Strong, high, whatever its work. **The main session looks at model and effort of every session when it starts one and when a version is out,** and sets them back to this table. **Never after each task:** a change of model makes the new one read the whole history again without the cache, so it is done once, at a version or with a fresh session.

**No waiting for a yes** (29 December 2026, later than and replacing "Sketch first"): a new hero or a new look is formed by the team and put into the game; the owner reviews it there (`CLAUDE.md`, "Form the idea, put it in the game").

On Pro, Strong is only for one job that a lead failed twice, then it goes back. Light only if the owner allows it for that tool. Never above high.

If a workflow-required MCP or tool is missing, install and configure the required free tools and continue the task; record what was installed. Paid tools or services and sign-ins still need the owner's approval.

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

## Change logs

A change of the rules reaches other sessions and people through [WORKFLOW_CHANGELOG.md](../../WORKFLOW_CHANGELOG.md).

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
