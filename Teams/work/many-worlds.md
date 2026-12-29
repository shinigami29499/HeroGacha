# Many worlds, kingdoms and side stories

- **Task:** The world pages and the chapter selection must hold any number of kingdoms and worlds, and side stories and world titles need a place (coordinator, through the Interface lead). No story or player text is written or copied.
- **Held by:** worker of the Interface lead, agent worktree `agent-a14e3be74daab8dd6`, since 30 December 2026.
- **Status:** ready, since 30 December 2026. Not seen in Unity.
- **Plan:**
  1. [x] A row of tabs that scrolls when it is full (`HudStrip.cs`) for the pages of "The world"; a page too long for the book scrolls.
  2. [x] The chapter list shows one world at a time, with a row of worlds and the chosen world's one line; columns and rows scroll when there are too many.
  3. [x] Side stories below the three parts of a hero's story; a mark that hides a world page until a chapter is won.
  4. [x] `bash Tools/compile.sh` and `python Tools/comments.py` pass; sizes checked by calculation with estimated letter widths.
- **Result:** built, compiled, not looked at in Unity and not tried with made-up text.
- **Next step:** the Interface lead looks at the three screens in Unity. `BookCheck.cs` must push the row or the board before it taps an entry that is out of sight, once there are more entries than fit.

## Shape of the story files

- `Resources/world.txt`: `# ` a page (tab), `## ` its one line, `? 29` only there once chapter 29 is won, then one paragraph a line. New kingdoms and the tales of the man are further `# ` pages. Markdown stars are not turned into bold.
- `Resources/chapters.txt`: all worlds in this one file. `@ ` starts a world (its title), `~> ` its one line, then `# ` parts and `## ` chapters as before. Put `@ ` and `~> ` for World 1 at the top, otherwise its tab shows the name of its first part. `Design/story/worlds/*-chapters.txt` must be appended here, and `*-scenes.txt` to `scenes.txt`.
- `Resources/story.txt`: after a hero's three `## ` parts, `### ` starts a side story (its title), then one paragraph a line. Any number.
- Chapters beyond `Amounts.Chapters` (12) show as locked; their fights belong to another team.
