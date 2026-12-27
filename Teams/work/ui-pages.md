- **Task:** "need a help book for stuff like that. for now put class (movent logic, ...), state(combat, locked, target, ...), movement, status in it. can put more if u feel need to or redesign my suggestion as u see fit" (owner, 27 December 2026)
- **Held by:** Claude, worker ui-pages (worktree camera-0ddf8e, branch claude/nice-lovelace-f08325), since 27 December 2026
- **Status:** standing by (owner stops all work at 06:00, 28 December 2026). Playground list: second drawings ready (interface\pictures\playground-draft2-*.png), sent to the lead; no game code for them.
- **Plan:**
  1. [x] Merge claude/interface-e197ac, read HudPages, HudBook, HudFade, HudNews
  2. [x] Agree the format of Resources/help.txt with the lead
  3. [x] Loader, page, chapter switching, cards, menu and hero page buttons
  4. [x] Owner's layout: "A but only 1 col", switched on
  5. [x] READY to the lead
- **Result:** help page on. compile.sh and comments.py ok; four chapters drawn with the stand-in tool (`D:\AnimeArt\HeroGacha\work\ui-pages\help-1col-*.png`, tool in `tool\`). Not run in Unity: dragging, the mask and the fade between chapters are unseen.
- **Next step:** owner judges the draft2 pictures (open: Gentle Flame's place, the Poses set); only after approval build the list in HudPlay.cs. The new help/playground checks still need a Unity run.

## Log
- 27 Dec 2026: merged interface branch (935deae), read the UI code, made this log.
- 27 Dec 2026: parser and chapter choice in HudHelp.cs, checked outside Unity; waiting for the layout.
- Lead: the proposed format counts, not the words worker's; parser changed to it. The text after "|" is a sign name.
- 28 Dec 2026: page, switching, cards and buttons built; help.txt tested; drawings saved.
- 28 Dec 2026: retested help.txt after 1833d67: 22 cards, 60 lines, facts right, fits except layout A, Defence: Immune card ends below the screen (scrolls).
- 28 Dec 2026: card spacing closed (A Defence fits at first view), Playground button sign is fist; drawn outside Unity.
- 28 Dec 2026: one column, layout A on, B gone; drawn outside Unity.
- 28 Dec 2026: Slab.shader clips to RectMask2D (test fail); HLSL compiled with d3dcompiler and stand-in includes, not run in Unity.
- 28 Dec 2026: Playground panel: keys full height over a line, fade + "More below" at cut edges, off keys flat grey; faded hits were the shared Free() rule. Drawn outside Unity (work\ui-pages\playground-*.png), not run in Unity.
- 28 Dec 2026: lead: no half row, nothing on a button. List lines now show only whole (no edge fades), viewport ends higher with "More below" in its own place; drawn Lin and Celestia, top/mid/end and busy. Not run in Unity.
- 28 Dec 2026: Unity fail "menu to the notes" (one bright picture, 179): likely the editor's stand-in for the not yet compiled clip variant of Slab.shader (first mask use in the run). Added editor_sync_compilation; not run in Unity.
- 28 Dec 2026: tester: push starting on a Playground button ran it. Taps in that list are now late; help has none in its lists, What's new and gallery already were. Not run in Unity.
- 28 Dec 2026: "buttons and menus" now opens the help book and the playground (BookCheck Manual and Yard). Compiles; not run in Unity.
- 28 Dec 2026: drew the new Playground list for the owner (tabs by kind, choices under a picked skill/Block/Evade): interface\pictures\playground-draft-*.png. Drawing only, no game code.
- 28 Dec 2026: drawings redone with the fight lead's list of what is built; others greyed "not built yet".
- 28 Dec 2026: owner saw drafts; redrawn (playground-draft2-*.png): skills always on top, four tabs with signs, Block/Evade first, one Poses set of 21. Drawing only.
