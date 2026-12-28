# AI workflow change log

What changed in the way AI sessions work in this project: `WORKING.md`, `CLAUDE.md`, `AGENTS.md`, skills, hooks, `Teams/`.
How to write an entry: `WORKING.md`, "Change logs". After a pull, the next prompt shows new entries to the session.

Show the entries again: delete `.local/workflow-version`.

## Entries (newest first)

### 2.0 · 2026-12-28 · Short prompts, contractor, parallel work, sizing by plan, change logs

- **Before:** the main session did no work however small; two workers for each team; a usage limit was no reason to do less; no log of rule changes.
- **After:** small work stays in the main session; a separate task while it is busy goes to a contractor; shared parts first, then units in parallel, then the lead joins them; on this plan up to 3 workers and up to 3 leads at work at once, half from 60% used, nothing new over 85%; no invented game rules; a second check for costly work; confirmed decisions in `Teams/confirmed/`; this log, a sync hook and `GUIDE.md`.
- **Why:** the owner's version 2.0 of the general flow.
- **Read:** `WORKING.md` "When to use what", "Starting sessions", "Account and usage".
- **On the next request:** merge `main` into your branch first.
- **Ask first:** nothing.
