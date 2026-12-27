- **Task:** "need a help book for stuff like that. for now put class (movent logic, ...), state(combat, locked, target, ...), movement, status in it. can put more if u feel need to or redesign my suggestion as u see fit" (owner, 27 December 2026)
- **Held by:** Claude, worker ui-pages (worktree camera-0ddf8e, branch claude/nice-lovelace-f08325), since 27 December 2026
- **Status:** working: code read; layout waits for the owner's choice (A or B), text format waits for the lead, since 27 December 2026
- **Plan:**
  1. [x] Merge claude/interface-e197ac, read HudPages, HudBook, HudFade, HudNews
  2. [ ] Agree the format of Resources/help.txt with the lead
  3. [ ] Loader and layout-free parts of HudHelp.cs
  4. [ ] Layout the lead names, "Help" button in the pause menu, way from the hero page
  5. [ ] Roslyn compile, mock drawing, Tools/comments.py, READY
- **Result:** nothing built yet.
- **Next step:** get the lead's answer on the format; wait for the layout.

## Log
- 27 Dec 2026: merged interface branch (935deae), read the UI code, made this log.
