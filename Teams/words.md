# UI writer team

Held by: Claude `orca_session_id:854a1fdf-102d-42a3-98f7-6e25a376e9c9`, UI writer lead ("Orca · HG UI writer lead"), branch `claude/ui-writer`, since 28 December 2026. No worker open.

The owner's words (28 December 2026): "I need đeicated ui wrtier that learrn and write ui with cavemen lifted. Diff from story teller. This guide go read chaos zero night mare, epic seven then do job."

**Area:** every word a player reads in the interface (skill texts, explanations, help book, labels, words over the heads, messages, patch notes) and `Design/WORDS.md`. Not the story, not layout or screen code (Interface lead), not rules or numbers (Fight lead).

## Where it stands (28 December 2026)

- [x] Study: written in `Design/WORDS.md`, "What the other games do". The official Chaos Zero Nightmare and Epic Seven pages did not open: the company web proxy on this PC blocks the "Games" category in the browser. Not worked around.
- [x] Took the texts over from the Interface lead (`claude/interface-lead-2`, `6abb4a97`).
- [x] Camera help entry (main session's order), `08ac8127`.
- [x] Second pass over help, explanations, skill texts, patch notes and one menu label, `1b24ad9e`. Compiles; comments check clean; the example phrases of `WordCheck.cs` checked by script. **Not run in Unity.**
- [x] Main 1.20 merged, `f88690de` (Third Light: "In place of every third attack"). Told the Interface lead to take it, not `7b3a1505`, which lacks two of Celestia's skill texts.
- [ ] Unity: with the Interface lead's next turn: `touch "buttons and menus,text,celeste,lin"`, look at the help cards, both hero pages (the skill cards must fit at size 20) and the pause menu.

**Next step:** read the result of that run; shorten what does not fit; READY to the release lead with the lines below.

## Patch note lines for the next version

- Help: wrong tips and claims are corrected, and there is a new entry for the camera.
- Lin and Celestia: skill texts now say exactly when each effect happens.

## Open

- New labels for the playground come from the Interface lead once the owner has picked a drawing.
- The Duel entry says "after a short while": the 4 s is a private constant (`Ranked.Together`, fight lead). Make it public to name it.
- The classes that are not in the game (knight, assassin, mage, ranger, supporter as heroes) still have their draft skill texts; nobody reads them.
