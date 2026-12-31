# UI writer log (after 1.50), branch claude/words-152-d098de

- **Task:** final words for Tansy's two new skills (from `claude/fight-152-8e7f94` `45c34f40`) and for the passive of Severine and Reinhart. No story text, Nashira's lines untouched.
- **Held by:** Claude UI writer lead, a side session of the coordinator `local_6e43f630-bc7d-41a1-acfa-fea484de1c7a`, since 1 January 2027.
- **Done:** step 1, Tansy: the two texts in `Celeste.cs`, the Herb Screen line in `help.txt`, two rows in `Design/WORDS.md`. The three playground lines of Fight's draft are read against the code and are final as they stand. Patch lines: below.
- **Done:** step 2, knights: the passive of Severine and Reinhart is named **Unbowed** (Eva keeps Steady Shield); both texts in `Kit.cs`, three examples in `WordCheck.cs`. Severine's parry text already names the mini stun, as the code does it.
- **Status:** ready. No patch line for the new name: 1.49 already told what the passive does.
- **Checked:** every line against the code; `Tools/compile.sh`; the new texts rendered by a script, with no banned word form and every example string present.
- **Not checked:** nothing seen in Unity: `WordCheck` and `BookCheck` not run, so card and help page fit are unseen.
- **Done:** step 3 (asked by the coordinator): the help cards Walk and Run in `help.txt` name the knight heroes as walkers. Enemy knights still run, so the cards say "knight heroes". Page fit not seen; no patch line, 1.49 already told that the two knights only walk.
- **Next:** nothing for the writer.

## Patch lines for the next release (no heading)

- Tansy, Third Remedy: the weakest ally now gets health over 4 s, no longer at once with a barrier.
- Tansy, Herb Screen: now cleanses all heroes and gives them +3 defense stacks for 5 s.
- Tansy, Herb Screen: it no longer has a push back, knockdown or stun on enemies nearby.
- Tansy, Herb Screen: a crushing blow under it now takes 30% less, no longer half.
