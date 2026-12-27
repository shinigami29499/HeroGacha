# ui-words: help book texts and patch notes

- **Task:** owner: "need a help book for stuff like that. for now put class (movent logic, ...), state(combat, locked, target, ...), movement, status in it". Plus patch note lines for the changes since 1.2.
- **Held by:** Claude, worker "Words and patch notes" (worktree `beautiful-kapitsa-fcae73`), since 2026-12-27
- **Status:** ready, since 2026-12-28
- **Plan:** 1. [x] format sent to lead. 2. [x] help.txt ("Status and hits" is a placeholder). 3. [x] patch note lines, sent to lead. 4. [x] READY.
- **Result:** `Assets/Game/Resources/help.txt` in the page's format with word marks; the parser of `HudHelp.cs` (c. 003014d) reads all 58 lines, 0 faults; `Tools/compile.sh` compiles, `Tools/comments.py` silent. Page not laid out yet, so fit and look not checked; not run in Unity; no .meta.
- **Next step:** test the help page once ui-pages has built it; add chapter "status" after REACTIONS.md "How the game does it" is filled. Patch notes: none added, `Tools/release.py` writes notes.txt.

## Steps
