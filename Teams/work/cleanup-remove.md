# Clean-up: removal worker

- **Task:** remove dead code and dead files from the scan list, and mend a little clumsy code. The game must behave exactly as before. No push, no merge into main, no Unity.
- **Held by:** a worker of the Code clean-up lead, since 30 December 2026.
- **Status:** working.
- **Plan:**
  1. [ ] A. Unused C# members in the files that may be edited
  2. [ ] B. Whole files
  3. [ ] C. Borrowed-model fallbacks (one commit of its own)
  4. [ ] D. Clumsy code: `Say(bool)`, the shared arm code of the two hands, the "Full" skin toggle
  5. [ ] Simulator set against the baseline
  6. [ ] Merge conflicts against the other branches
- **Result:** nothing changed yet.
- **Next step:** A.
