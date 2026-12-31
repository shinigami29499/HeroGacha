# UI writer log (after 1.50), branch claude/words-152-d098de

- **Task:** final words for Tansy's two new skills (from `claude/fight-152-8e7f94` `45c34f40`) and for the passive of Severine and Reinhart. No story text, Nashira's lines untouched.
- **Held by:** Claude UI writer lead, a side session of the coordinator `local_6e43f630-bc7d-41a1-acfa-fea484de1c7a`, since 1 January 2027.
- **Done:** step 1, Tansy: the two texts in `Celeste.cs`, the Herb Screen line in `help.txt`, two rows in `Design/WORDS.md`. The three playground lines of Fight's draft are read against the code and are final as they stand. Patch lines: below.
- **Next:** name and text of the knights' passive (`Kit.cs`), `WordCheck.cs` examples.

## Patch lines for the next release (no heading)

- Tansy, Third Remedy: the weakest ally now gets health over 4 s, no longer at once with a barrier.
- Tansy, Herb Screen: now cleanses all heroes and gives them +3 defense stacks for 5 s.
- Tansy, Herb Screen: it no longer has a push back, knockdown or stun on enemies nearby.
- Tansy, Herb Screen: a crushing blow under it now takes 30% less, no longer half.
