# UI writer team

**Wrapped up on 28 December 2026** on the owner's order. Nobody holds the team now. No worker, program or monitor is running. The work is on branch `claude/ui-writer`. The last holder was `orca_session_id:854a1fdf-102d-42a3-98f7-6e25a376e9c9` ("Orca · HG UI writer lead").

## The owner's words (28 December 2026)

- "I need đeicated ui wrtier that learrn and write ui with cavemen lifted. Diff from story teller. This guide go read chaos zero night mare, epic seven then do job. Interface now apply csvemnen rule"
- "Help ui and desc need to go learn from pro. Arknight or chaoszero nightmare or epicsevn 7"
- "Help and tool need rewriten as cavemen is lifted. Alsso help remove redundsnt like menu fight. Also ur tabe on class is wrong as not all char have those u defined"
- "ur wrtien sound like shit"
- "their word is final as in put in the game and do not change"
- "Desc need more detailed exaplination"
- "Each help category should define in same format. Csn put n/a or nothing special on detail dont have"
- "No need hero specific like this"
- "Change the write so all wording is in 1 format. Should write pushed or pushes. Just push is better"
- "Instead of knock away. Say pushed back and knockdown is better"
- Tooltips say only the effect, no looks and no durations. A rate reads "2 damage/sec for 6 s".
- No chevrons anywhere in the game.
- When wrapping up: "start wraping up for claude session. delete all un use claude session"

**Area:** every word a player reads in the interface (skill texts, explanations, help book, labels, words over the heads, messages, patch notes) and `Design/WORDS.md`. Not the story, not layout or screen code (Interface lead), not rules or numbers (Fight lead). First brief: `D:\AnimeArt\HeroGacha\work\briefs\ui-writer-1.md`.

## What is rewritten

- [x] Study, written in `Design/WORDS.md`, "What the other games do". The official Chaos Zero Nightmare and Epic Seven pages did not open: the company web proxy on this PC blocks the "Games" category in the browser. It was not worked around.
- [x] Texts taken over from the Interface lead (`claude/interface-lead-2`, `6abb4a97`).
- [x] Help entry for the camera, `08ac8127`.
- [x] Second pass, `1b24ad9e`: the help book (`help.txt`, 9 categories, checked against the code), the explanations (`Glossary.cs`), Lin's and Celestia's skill texts (`Kit.cs`, `Celeste.cs`), older patch notes (`notes.txt`) and one pause button, "Restart from round 1" (`HudPages.cs`).
- [x] Main 1.20 merged, `f88690de` (Third Light: "In place of every third attack"). Do not take `7b3a1505` alone: it lacks two of Celestia's skill texts.

## What has shipped

Nothing from this branch. `main` is at 1.20 (`1f6f72f7`), released without these texts.

The Interface lead has merged `f88690de` into `claude/interface-lead-2` (`2287a682`) and into `unity-turn` (`9ea951ab`, checked out in `E:\Project\HeroGacha`), to run them in their Unity turn. No result of that run had reached this team at wrap-up.

## What is left

- [ ] Get the texts seen in Unity (`Teams/interface.md` says how far the turn got). The run is `touch "buttons and menus,text,celeste,lin"`. Look at the help cards, both hero pages (the skill cards must fit at size 20: Rising Flame, Fire Dome, Third Light and Unbroken Vow are the ones to watch), the Burn and Warrior help cards and the pause menu.
- [ ] Shorten what does not fit, commit, and tell whoever ships.
- [ ] Ship: send the release lead READY with `claude/ui-writer` (or the Interface lead's branch, which holds it) and the two lines below.
- [ ] New labels for the playground, from the Interface lead, once the owner has picked a drawing.

**Next step:** read the result of the Unity run.

## Patch note lines for the next version

Put them under `## Screens`.

- Help: wrong tips and claims are corrected, and there is a new entry for the camera.
- Lin and Celestia: skill texts now say exactly when each effect happens.

## Waiting for the owner

Nothing about these texts. The playground drawing is the Interface lead's question; its labels follow from it.

## Known small points

- The Duel entry says "after a short while": the 4 s is a private constant (`Ranked.Together`, fight lead). Make it public to name it.
- The classes that are not in the game as heroes (knight, assassin, mage, ranger, supporter) still have their draft skill texts; nobody reads them.
