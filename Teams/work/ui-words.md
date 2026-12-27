# ui-words: help book texts and patch notes

- **Task:** owner: "need a help book for stuff like that. for now put class (movent logic, ...), state(combat, locked, target, ...), movement, status in it". Plus patch note lines for the changes since 1.2.
- **Held by:** Claude, worker "Words and patch notes" (worktree `beautiful-kapitsa-fcae73`), since 2026-12-27
- **Status:** ready, since 2026-12-28
- **Plan:** 1. [x] format sent to lead. 2. [x] help.txt ("Status and hits" is a placeholder). 3. [x] patch note lines, sent to lead. 4. [x] READY.
- **Result:** `Assets/Game/Resources/help.txt` in the page's format with word marks; the parser of `HudHelp.cs` (c. 003014d) reads all 58 lines, 0 faults; `Tools/compile.sh` compiles, `Tools/comments.py` silent. Page not laid out yet, so fit and look not checked; not run in Unity; no .meta.
- **Next step:** lead takes the test report; add chapter "status" after REACTIONS.md "How the game does it" is filled.

## Steps
- 28 Dec: tested the help page at 4078f38 (compile, comments.py, both layouts drawn, menu and hero entries): pass.
- 28 Dec: tested the one-column help book at c98c062: fit, compile, comments pass; FAIL: Slab.shader has no UI clipping, so scrolled card plates are not cut by RectMask2D (read in code, not seen in Unity).
- 28 Dec: Unity turn (db2b0fc) not finished: stopped by the user, then held by the lead; main folder left on main. Playground panel fix 731407c tested outside Unity: pass (compile, comments, mock drawings with the stub button list, code read). Not seen in Unity. Old behaviour noted: a button fires on finger down, so pushing the list from a button also runs it.
