# Slide in the stance, feet on the crater ground

- **Task:** "I don't want char to slide on ground just be cause they got push by body blocking" (owner). Also: the live check `ground, standing` says now and then `feet 13 to 80 cm off`.
- **Held by:** fight worker `sliding` (Claude agent), since 28 December 2026
- **Status:** working, since 28 December 2026
- **Plan:**
  1. [ ] Baseline numbers in the simulator (crowd, chk, linc, react, locks, lin 8 400)
  2. [ ] Reproduce the slide (`crowd: ... at most 23 to 36 cm at once (stance) WRONG`)
  3. [ ] Reproduce the feet fault
  4. [ ] Fix game or check, say which was wrong
  5. [ ] Checks again, compare
- **Result:** nothing yet.
- **Next step:** build the simulator (`bash Tools/sim/run.sh build`) and take the baseline.

## Steps

- taken over, branch `claude/sliding` from `claude/lin-attacks` (22f6aa8).
