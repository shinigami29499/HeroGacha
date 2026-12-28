# Change of the agent org chart

- **Task:** "Change the agent org chart only" (owner, 28 December 2026): three levels, then "apply to current work flow" and "update the agent work flow generic and push to git". Approved with "Okay do what u think best".
- **Held by:** orca_session_id:7f390958-ba90-45a5-b8f7-7ea4dad754b5 (main session), since 28 December 2026
- **Status:** working, since 28 December 2026
- **Plan:** [x] read, [x] test that a lead can spawn a worker, [x] show plan and get approval, [x] save originals, [x] edit, [x] one real task through all three levels, [x] general rules pushed, [ ] replace the large leads, one at a time
- **Result:** rules changed in `7c41e1e`; general repository pushed (`f87ab7b`, patch notes `edb7955`); test passed
- **Next step:** when the design lead reports its handoff, start its fresh lead from the team note, then close the old one

This note is kept: it is not removed like a worker's log.

## What changed (before -> after)

| Before | After |
| --- | --- |
| Main session only divides the work | It also sets priorities, settles disagreements, reviews leads and retires them; it does not manage workers |
| A lead writes no code and makes no art | A lead does the core and hard work itself and hands out only clear, separate tasks |
| Workers are Orca child sessions, up to two standing ones per team | Workers are temporary subagents of the lead, one task each, at most two at once |
| Leads stay until the owner says otherwise | Leads are retired or replaced by three rules; the third has a number (history over about 150k tokens at a milestone) |
| Up to ten sessions besides the main one | One lead per area |

Work logging, project code, tools and permissions are unchanged.

## Why

The owner ordered it. The 150k number is the main session's estimate (owner: "do what u think best"); a fresh lead starts near 50k.

## Sessions

- Kept: main; the four leads for now.
- To be replaced under rule c, each when its work in hand is finished: design (about 301k), fight (303k), release (348k), interface (158k). Replaced, with their old workspaces removed and branches kept: interface by orca_session_id:b41847e2-bfb5-47ca-a371-837138d42bd8, release by orca_session_id:9143f8c0-7c8d-4fc0-89bd-8d21444bfaae, fight by orca_session_id:89cba57f-d86f-4a27-baac-6b48d1243251. Seven finished worker workspaces removed too (owner: "I want old unneed session to close"). Design is still to be replaced.
- Old worker sessions: each lead closes its own once their current task is done. The interface lead closed one.

## Test

Interface lead, one temporary worker: checked the numbers typed by hand in `help.txt` against the code. The worker found none wrong; the lead caught one (round 1 has 6 enemies, not 4) and fixed it (`b39702d`). `compile.sh`, `comments.py` and the sim build passed; nothing ran in Unity. About 2 minutes and 144k subagent tokens.

## Known limits

- Workers do not appear in Orca's list.
- A subagent's worktree lies under `.claude/worktrees/` of the main folder, on a branch named `worktree-agent-<id>` until it makes `claude/<task>`.
- A subagent stops if its lead's session stops; its log and branch stay.
- Orca has no command to archive a chat: an old worker session is marked completed.
- Lead histories grow again, maybe faster now that leads write code.
- The general repository is public (owner: "Keep public").

## How to restore the originals

Copies from before the change are in `D:\AnimeArt\HeroGacha\work\org-before\`.

- Rules: `git revert 7c41e1e` and any later rule commit, or copy back `WORKING.md` (as of `1fa7691`).
- Brief and worker rules: copy `briefs\common.md` to `D:\AnimeArt\HeroGacha\work\briefs\`, `worker-rules.md` to `D:\AnimeArt\HeroGacha\work\`.
- Memory notes: copy `memory\*` to `C:\Users\hangu\.claude\projects\E--Project-HeroGacha\memory\`.
- General rules: in `E:\Project\agent-workflow`, revert back to `555eb78` and push.
- Tell the running leads.
