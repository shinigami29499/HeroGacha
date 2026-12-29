# Many worlds, kingdoms and side stories

- **Task:** The world pages and the chapter selection must hold any number of kingdoms and worlds, and side stories and world titles need a place (coordinator, through the Interface lead). No story or player text is written or copied.
- **Held by:** worker of the Interface lead, agent worktree `agent-a14e3be74daab8dd6`, since 30 December 2026.
- **Status:** working, since 30 December 2026.
- **Plan:**
  1. [ ] A scrolling tab row (`HudStrip.cs`) for the pages of "The world"; a page that is too long scrolls.
  2. [ ] The chapter list shows one world at a time, with a row of worlds, their one line, and scrolling columns.
  3. [ ] Side stories below the three parts of a hero's story, and a mark that hides a world page until a chapter is won.
  4. [ ] Checks (`Tools/compile.sh`, `Tools/comments.py`), measures by calculation, temporary test text thrown away.
- **Result:** nothing yet.
- **Next step:** write `Assets/Game/HudStrip.cs` and use it in `HudStory.cs`.
