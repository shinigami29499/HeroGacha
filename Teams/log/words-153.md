# UI writer log (1.53), branch claude/release-153-491b25

- **Task:** playground lines for Nashira, Isveig and Severine, and the patch lines for 1.53. Side job for the coordinator, 1 January 2027.
- **Done:** 36 lines in `Assets/Game/Resources/playground.txt` (Nashira 11, Isveig 13, Severine 12), and the same rows in `Design/PLAYGROUND_LINES.md`. No other line reworded.
- **No line for the team screen:** the 1.52 line already says what the player does there, and nothing true and useful was found to add.
- **Seen in the code, for the Interface or Fight lead:** Nashira's Attack 1 and Attack 2 buttons do not pick one of her two attacks, because her shot counter decides which comes next. Her two lines are worded to be true either way.
- **Checked:** every line against `Playground.cs`, `HeroNight.cs`, `HeroFrost.cs`, `HeroBlade.cs`, the blow lists and `Kit.cs`; separators, move names and line lengths by script; `Tools/compile.sh`.
- **Not checked:** nothing seen in Unity, so `BookCheck` was not run and the fit of the lines on the board is unseen. The new places, Lin's model and the new cards in the patch lines are as the coordinator named them.
- **Next:** the release script puts the patch lines into `notes.txt`.

## Patch lines for 1.53 (no heading)

- New battle places in the story: the far glade (chapters 74 to 80) and the pale shore (81 to 84).
- Also new: the ice valley of the sleepers (chapters 44 to 47) and the Gale Pass (41 and 48 to 50).
- The white vault under the throne (36 to 39) and the Kiln (64, 65, 68 and 69) are new places too.
- Lin's model is closer to her card now, in her ornaments, boots, harness and hair.
- Evamor's two sisters and Isveig have new cards.
- The playground now tells you what each move of Nashira, Isveig and Severine does.
