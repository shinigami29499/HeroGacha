- **Task:** "need a help book for stuff like that. for now put class (movent logic, ...), state(combat, locked, target, ...), movement, status in it. can put more if u feel need to or redesign my suggestion as u see fit" (owner, 27 December 2026)
- **Held by:** Claude, worker ui-pages (worktree camera-0ddf8e, branch claude/nice-lovelace-f08325), since 27 December 2026
- **Status:** waiting: parser done; layout waits for the owner's choice (A or B), help.txt format given by the lead, since 27 December 2026
- **Plan:**
  1. [x] Merge claude/interface-e197ac, read HudPages, HudBook, HudFade, HudNews
  2. [x] Agree the format of Resources/help.txt with the lead
  3. [x] Loader and layout-free parts of HudHelp.cs
  4. [ ] Layout the lead names, "Help" button in the pause menu, way from the hero page
  5. [ ] Roslyn compile, mock drawing, Tools/comments.py, READY
- **Result:** `Assets/Game/HudHelp.cs`: loader, parser, chapter choice. Parser run outside Unity on a sample, compile and comments.py ok. No `.meta` yet (Unity makes it). Nothing drawn.
- **Next step:** when the lead names layout A or B: page "help" in HudHelp.cs (add to `Order` in HudFade.cs, `Open`/`Back` in Hud.cs), "Help" button in the pause menu and hero page, only if `HelpBook.Count > 0`.

## Log
- 27 Dec 2026: merged interface branch (935deae), read the UI code, made this log.
- 27 Dec 2026: parser and chapter choice in HudHelp.cs, checked outside Unity; waiting for the layout.
- Lead: the proposed format counts, not the words worker's; parser changed to it. The text after "|" is a sign name.
