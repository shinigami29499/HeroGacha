# Numbers typed by hand in the help book

- **Task:** check every hand-typed game number in `Assets/Game/Resources/help.txt` against `Assets/Game/*.cs`; correct the wrong ones with the smallest change of words.
- **Held by:** temporary worker of the interface team, since 28 December 2026
- **Status:** ready, 28 December 2026. No typed number is wrong, so `help.txt` is unchanged.
- **Checked:** merged `claude/interface-lead` (2b7dfe6). Matching in code: enemies 4 + 2 a round up to 40, 8 at once, 12 % a round, giant every 5th with 6 times the health, 25 % heal, lightning 28 %, assassin and knight from round 3, thrower from round 2, weak blows 33 %, every 3rd attack, red number below 30 %, five dots, five burn pieces, columns, x1/x2, playground 1/3/8 dummies and 1x, 1/2, 1/4, frame rates 30/60/90/120, start from round 1.
- **Result:** `compile.sh` "compiles"; `comments.py` no output; `sim/run.sh build` exit 0. The simulator has no help book (`Hud` is an empty twin there, `BookCheck.cs` needs Unity).
- **Open for the lead:** "4, and 2 more for each round" fits the formula, but round 1 has 6 enemies. "6 in round 1, 2 more each round, up to 40" would be clearer. Not changed.
- **Next step:** none.
