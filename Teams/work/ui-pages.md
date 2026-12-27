- **Task:** "need a help book for stuff like that. for now put class (movent logic, ...), state(combat, locked, target, ...), movement, status in it. can put more if u feel need to or redesign my suggestion as u see fit" (owner, 27 December 2026)
- **Held by:** Claude, worker ui-pages (worktree camera-0ddf8e, branch claude/nice-lovelace-f08325), since 27 December 2026
- **Status:** waiting for the owner's layout choice (A or B), since 28 December 2026
- **Plan:**
  1. [x] Merge claude/interface-e197ac, read HudPages, HudBook, HudFade, HudNews
  2. [x] Agree the format of Resources/help.txt with the lead
  3. [x] Loader, page, chapter switching, cards, menu and hero page buttons
  4. [ ] Layout the lead names: set `helpPlan` in HudHelp.cs
  5. [ ] READY to the lead
- **Result:** built, hidden in the game while `helpPlan` is null. compile.sh and comments.py ok; drawn with the stand-in tool for A and B (`D:\AnimeArt\HeroGacha\work\ui-pages\`, tool in `tool\`). Not run in Unity. help.txt tested: parses, 58 of 58 lines; three fact gaps sent to the lead.
- **Next step:** when the lead names the layout, set `helpPlan` in HudHelp.cs:
  A: `(i => new Rect(70, 160 + i * 104, 380, 84), new Rect(476, 136, 1400, 930), 2)`
  B: `(i => new Rect(560 + i * 300, 22, 282, 76), new Rect(46, 136, 1828, 930), 3)`
  (B's five chapters end at x 2042, off the board: with a fifth chapter use step 262 and width 248.)

## Log
- 27 Dec 2026: merged interface branch (935deae), read the UI code, made this log.
- 27 Dec 2026: parser and chapter choice in HudHelp.cs, checked outside Unity; waiting for the layout.
- Lead: the proposed format counts, not the words worker's; parser changed to it. The text after "|" is a sign name.
- 28 Dec 2026: page, switching, cards and buttons built; help.txt tested; drawings saved.
- 28 Dec 2026: retested help.txt after 1833d67: 22 cards, 60 lines, facts right, fits except layout A, Defence: Immune card ends below the screen (scrolls).
- 28 Dec 2026: card spacing closed (A Defence fits at first view), Playground button sign is fist; drawn outside Unity.
