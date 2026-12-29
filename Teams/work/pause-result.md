- **Task:** "refind UI ... make it better. add more option" and "bad pause menu" (owner, 30 December 2026): pause, defeat and victory screens.
- **Held by:** worker of the Interface lead, branch `worktree-agent-aeb745cace1ce0640`, since 30 December 2026
- **Status:** ready, since 30 December 2026
- **Plan:**
  1. [x] Pause: darkened fight behind, framed team panel, readable version and round, taller tiles (`HudPages.cs`)
  2. [x] Defeat (endless "end" and lost story "result"): full screen, the team's cards, the advice line, "Level up" for the weakest (`HudDefeat.cs`)
  3. [x] Victory: see why it says "Nothing this time"; `bash Tools/compile.sh`, `python Tools/comments.py`, layout by calculation
- **Result:** built; `Tools/compile.sh` and `Tools/comments.py` pass; layout checked by calculation at 2000x923 and 1529x860; not seen in Unity
- **Next step:** the lead joins the branch and runs the Unity turn (`PageCheck`, pictures of pause, end, result won and lost).

## Steps

- Start: merged the lead branch (8e2a7cec), read the screens and the code.
- Step 1: pause darkened, framed team panel, version on a plate, taller tiles; compiles. Next: defeat.
- Step 2: defeat fills the glass with the team's cards, the advice line and Level up for the weakest (`HudDefeat.cs`); compiles.
- Step 3: a real won fight always pays coins (Amounts.RoundCoins = 50 a round). "Nothing this time" in the pictures comes from HudEdges.cs, which opens the result with an empty reward list; the line is unchanged.
