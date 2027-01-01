# UI writer log (1.55), branch claude/words-155

- **Task:** brief `words-155-2027-01-01.md` (role lines, name swap, knight passive, skill texts, 1.55 patch notes). Story is on hold; no story text written.
- **Status: BLOCKED on the Fight lead, nothing written into the game yet.** `claude/fight-155b` (`a6a866c8`) holds only the models of Amarante and Solenne and the join commit; it has no kit, no skill names and no `Teams/log/fight-155b.md` (origin/main has none either). Kits for Solenne, Amarante, Celestia and Anselm do not exist in `Kit.cs` or `Celeste.cs` anywhere. A role line or skill text written now would describe a game that does not exist yet, against rule 1 of `Design/WORDS.md`.
- **Brief item 3 is already done:** the passive of the knights is named **Unbowed**, with text, in `Kit.cs` on `origin/main` (from `claude/words-152-d098de`; `STATE.md` still calls it a stand-in). Reinhart's text has the riposte line. Amarante and Anselm need the same text ("herself"/"himself") once the Fight lead says they share the rule in `HeroOath.cs`, and whether Anselm's spear gives him a line of his own.
- **Item 4, Tansy: done already** (`Celeste.cs` on main: Third Remedy, Herb Screen, both over-time healing and defense stacks, as the owner asked). Celestia: needs her kit from Fight.
- **Item 2 held on purpose:** `Severine`/`Nashira` rows in `playground.txt` and `role.`/`title.`/`spoken.` lines in `screens.txt` stay until the code swaps the heroes in the same release; removed earlier, a game that still has Severine shows a blank. `giant.20 = Nashira` and `spoken.`/`title.` lines are story text (Story lead's, on hold). Old patch lines in `notes.txt` (1.4x, 1.53) are history of what was true then and stay as they are; only a new line may name Amarante and Solenne.
- **Next, when `Teams/log/fight-155b.md` has the kits:**
  1. `role.Amarante`, `role.Solenne`, `role.Celestia`, `role.Anselm` in `screens.txt`; remove `role.Severine` and `role.Nashira` in the same commit as the code swap.
  2. Kit texts (Amarante, Solenne's fire spells, Celestia, Anselm) in `Kit.cs`/`Celeste.cs` and one `WordCheck.cs` example each.
  3. `playground.txt`: rows for the four heroes; Severine and Nashira rows out with the swap. Mirror in `Design/PLAYGROUND_LINES.md`.
  4. Patch notes 1.55, six lines at most (new heroines Amarante and Solenne in place of Severine and Nashira, Celestia back, Anselm new, Tansy's skills if not yet told).
- **How to go on:** read the Fight lead's log first; if still absent, wake it, do not guess the kits.
- **Checked:** `origin/main` and `claude/fight-155b` for kits, passives and Tansy's texts. Nothing run in Unity.
