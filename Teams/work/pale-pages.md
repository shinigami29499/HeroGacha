- **Task:** "refind UI, refine gameplay. make it better. add more option." and "our look spacious, empty. and boring", "ui screen is filled". The pale pages (shop, items, mail, missions, settings, level up, chapters, help, news) get art or a dark framed panel and larger tiles.
- **Held by:** pale-pages worker of the Interface lead (agent worktree agent-af2416d1b09671d11), since 30 December 2026
- **Status:** ready for the lead (not seen in Unity), since 30 December 2026
- **Plan:**
  1. [x] A shared dark stage with a dim picture of a place (new file `HudDeck.cs`).
  2. [x] Items and shop.
  3. [x] Missions and mail.
  4. [x] Settings (the Choice and Switch helpers keep their names; room for two more Fight rows) and level up.
  5. [x] Chapters, news and help.
  6. [x] Compile and comment checks, overlap by calculation, report.
- **Result:** all nine pages stand on a dark panel (`Assets/Game/HudDeck.cs`, new, no .meta yet) with larger tiles or cards. `Tools/compile.sh` passes; `Tools/comments.py` reports only lines of `BookCheck.cs`, which this task did not touch. Layout was worked out from the coordinates, not looked at.
- **Next step:** the lead runs the Unity turn (BookCheck and pictures at 2000x923 and 1529x860) and commits the `.meta` of `HudDeck.cs`.

## Steps

- 30 December: base merged, before pictures viewed, log made.
- 30 December: dark panel, items, shop, missions, mail, settings, level up, chapters, news and help done and committed; the Choice and Switch helpers are unchanged and the Fight group has room for two more rows.
