- **Task:** "refind UI ... make it better. add more option" and "bad pause menu" (owner, 30 December 2026): pause, defeat and victory screens.
- **Held by:** worker of the Interface lead, branch `worktree-agent-aeb745cace1ce0640`, since 30 December 2026
- **Status:** working, since 30 December 2026
- **Plan:**
  1. [x] Pause: darkened fight behind, framed team panel, readable version and round, taller tiles (`HudPages.cs`)
  2. [ ] Defeat (endless "end" and lost story "result"): full screen, the team's cards, the advice line, "Level up" for the weakest (`HudDefeat.cs`)
  3. [ ] Victory: see why it says "Nothing this time"; `bash Tools/compile.sh`, `python Tools/comments.py`, layout by calculation
- **Result:** nothing built yet
- **Next step:** step 2.

## Steps

- Start: merged the lead branch (8e2a7cec), read the screens and the code.
- Step 1: pause darkened, framed team panel, version on a plate, taller tiles; compiles. Next: defeat.
