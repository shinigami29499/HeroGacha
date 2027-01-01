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

## Second round (Fight lead READY, `claude/fight-155b` e80f6fdc merged into this branch)

- **Done:** `screens.txt`: `role.Amarante`, `role.Solenne`, `role.Celestia`, `role.Anselm` written; `role.Severine` and `role.Nashira` removed (the code swap is already in the branch); `role.Tansy` rewritten (she no longer heals outright or revives). `spoken.`/`title.` lines of Severine and Nashira left: story text, on hold.
- `playground.txt` and `Design/PLAYGROUND_LINES.md`: Solenne's fire rows, Amarante rows (were Severine), Tansy's three moves that changed; Tansy rows added to the mirror.
- `Kit.cs`: the Fight lead's texts for Amarante, Solenne, Anselm checked against its log and taken as final ("drafts" comments removed). Anselm's ultimate lost the golden-soldier lines (no bodies in the game: rule 1); only the buff, the barrier and its growth after the third use stay. **Restore the soldier line when `Hero.SoldierBodies` is on.** Celestia's (`PriestTexts`) and Tansy's (`Texts`) match the log and stay. Glossary `rejuv` reworded to the plain forms.
- Knights' passive: already Unbowed (see above); Anselm's has no riposte line because he does not counter.
- `notes.txt`: patch notes 1.55, 5 lines. Celestia and Anselm are **not** in them: `Amounts.Celestia` and `Amounts.Anselm` are false. Add one line each when the flags turn true.
- **For the coordinator / Interface / Fight lead:** Tansy's class label is still Healer in code; the owner calls her a Supporter. Class text for it must be written when the code decides (her own class page would otherwise be Evamor's). Fire look for Solenne's effects and skill icons are not words.
- **Not done:** `WordCheck.cs` examples for the new heroes and anything in Unity (not run here).
